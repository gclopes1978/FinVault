import os
import io
import json
import asyncio
import base64
import uuid
from datetime import datetime, timedelta, timezone
import pdfplumber
import httpx
import jwt
from contextlib import asynccontextmanager
from fastapi import Depends, FastAPI, UploadFile, File, HTTPException
from fastapi.security import HTTPAuthorizationCredentials, HTTPBearer
import aio_pika
from classifier import DocumentClassifier
from parsers.bank_statement import BankStatementParser
from parsers.pension_insurance import PensionInsuranceParser
from parsers.pension_fund import PensionFundParser
from parsers.trading212_statement import Trading212StatementParser

# Base URL of the DocumentIngestion service's completion callback, e.g.
# "http://document-ingestion:8080/api/document". Called directly over the internal Docker
# network (not through the Gateway) once a document has finished processing, successfully or not,
# so the PDF Upload Centre's import history reflects the real outcome.
DOCUMENT_INGESTION_URL = os.getenv("DOCUMENT_INGESTION_SERVICE_URL")

# Sentinel used by the /parse HTTP endpoint when no queue-originated document is being tracked;
# there is nothing to report back to DocumentIngestion in that case.
_MANUAL_UPLOAD_SENTINEL = "manual-upload"
_bearer_auth = HTTPBearer()


async def notify_document_ingestion(
    source_document_id: str,
    owner_user_id: str,
    success: bool,
    document_type: str | None,
    error_message: str | None,
) -> None:
    if not DOCUMENT_INGESTION_URL:
        print("[DocumentIngestion] DOCUMENT_INGESTION_SERVICE_URL not configured, skipping completion callback.")
        return

    if source_document_id == _MANUAL_UPLOAD_SENTINEL:
        return

    try:
        async with httpx.AsyncClient() as client:
            response = await client.post(
                f"{DOCUMENT_INGESTION_URL}/{source_document_id}/completed",
                json={"success": success, "documentType": document_type, "errorMessage": error_message},
                headers={
                    "Authorization": f"Bearer {create_internal_service_token(owner_user_id)}"
                },
                timeout=10.0
            )
            response.raise_for_status()
    except Exception as e:
        # Reporting the outcome is best-effort: a failure to notify DocumentIngestion should
        # never mask the original processing result, so it's only logged here.
        print(f"[DocumentIngestion] Failed to report completion for {source_document_id}: {e}")


def create_internal_service_token(owner_user_id: str) -> str:
    secret = os.getenv("JWT_SECRET")
    issuer = os.getenv("JWT_ISSUER")
    audience = os.getenv("JWT_AUDIENCE")
    if not secret or not issuer or not audience:
        raise RuntimeError("JWT_SECRET, JWT_ISSUER, and JWT_AUDIENCE must be configured.")
    if len(secret.encode("utf-8")) < 32:
        raise RuntimeError("JWT_SECRET must be at least 32 bytes long for HS256.")

    now = datetime.now(timezone.utc)
    return jwt.encode(
        {
            "iss": issuer,
            "aud": audience,
            "sub": "finvault-pdf-parser",
            "finvault:service": "pdf-parser",
            "finvault:user_id": owner_user_id,
            "iat": now,
            "exp": now + timedelta(minutes=5),
        },
        secret,
        algorithm="HS256",
    )


async def get_authenticated_user_id(
    credentials: HTTPAuthorizationCredentials = Depends(_bearer_auth),
) -> str:
    secret = os.getenv("JWT_SECRET")
    issuer = os.getenv("JWT_ISSUER")
    audience = os.getenv("JWT_AUDIENCE")
    if not secret or not issuer or not audience:
        raise HTTPException(status_code=503, detail="JWT validation is not configured.")

    try:
        claims = jwt.decode(
            credentials.credentials,
            secret,
            algorithms=["HS256"],
            issuer=issuer,
            audience=audience,
        )
    except jwt.InvalidTokenError as error:
        raise HTTPException(status_code=401, detail="Invalid access token.") from error

    user_id = claims.get("sub")
    if not user_id or claims.get("finvault:service") == "pdf-parser":
        raise HTTPException(status_code=401, detail="A user access token is required.")

    return user_id


class PDFProcessorService:
    def __init__(self, service_urls: dict):
        self.service_urls = service_urls

    async def process_pdf(
        self,
        file_bytes: bytes,
        filename: str,
        source_document_id: str,
        owner_user_id: str,
        report_completion: bool = True,
    ) -> dict:
        doc_type = None
        try:
            if not filename.endswith('.pdf'):
                raise ValueError("Only PDF files are supported.")

            with pdfplumber.open(io.BytesIO(file_bytes)) as pdf:
                first_page_text = pdf.pages[0].extract_text() or ""
                doc_type = DocumentClassifier.classify(first_page_text)

                if doc_type == "unknown":
                    raise ValueError("Document type could not be classified.")

                payload = self._delegate_to_parser(doc_type, pdf)
                envelope = {"sourceDocumentId": source_document_id, "data": payload}
                # The downstream .NET services expect the full envelope
                # ({ sourceDocumentId, data }), not the bare parser payload.
                await self._forward_to_dotnet_service(
                    doc_type,
                    envelope,
                    owner_user_id,
                )

            if report_completion:
                await notify_document_ingestion(
                    source_document_id,
                    owner_user_id,
                    True,
                    doc_type,
                    None,
                )
            return {"status": "success", "documentType": doc_type, "data": envelope}
        except Exception as e:
            if report_completion:
                await notify_document_ingestion(
                    source_document_id,
                    owner_user_id,
                    False,
                    doc_type,
                    str(e),
                )
            raise

    def _delegate_to_parser(self, doc_type: str, pdf: pdfplumber.PDF) -> dict:
        parsers = {
            "bank_statement": BankStatementParser.parse,
            "pension_insurance": PensionInsuranceParser.parse,
            "pension_fund": PensionFundParser.parse,
            "trading212_statement": Trading212StatementParser.parse,
        }
        if doc_type not in parsers:
            raise ValueError(f"Parser for {doc_type} not implemented.")
        return parsers[doc_type](pdf)

    async def _forward_to_dotnet_service(
        self,
        doc_type: str,
        payload: dict,
        owner_user_id: str,
    ):
        target_url = self.service_urls.get(doc_type)
        if not target_url:
            raise Exception(f"Target URL for {doc_type} configuration missing.")
        
        async with httpx.AsyncClient() as client:
            response = await client.post(
                target_url,
                json=payload,
                headers={
                    "Authorization": f"Bearer {create_internal_service_token(owner_user_id)}"
                },
                timeout=30.0,
            )
            response.raise_for_status()

# Configuration
processor = PDFProcessorService({
    "bank_statement": os.getenv("CURRENTACCOUNT_SERVICE_URL"),
    "pension_insurance": os.getenv("PENSION_INSURANCE_SERVICE_URL"),
    "pension_fund": os.getenv("PENSION_FUND_SERVICE_URL"),
    "trading212_statement": os.getenv("INVESTMENTS_SERVICE_URL"),
})

async def consume_rabbitmq():
    rabbit_host = os.getenv("RABBITMQ_HOST", "finvault-rabbitmq")
    rabbit_user = os.getenv("RABBITMQ_USER", "guest")
    rabbit_pass = os.getenv("RABBITMQ_PASS", "guest")
    rabbit_port = int(os.getenv("RABBITMQ_PORT", 5672))

    print(f"[RabbitMQ] Attempting to connect to {rabbit_host}:{rabbit_port}...")
    
    for attempt in range(1, 11):
        try:
            # Using parameter-based connection for maximum stability
            connection = await aio_pika.connect_robust(
                host=rabbit_host,
                port=rabbit_port,
                login=rabbit_user,
                password=rabbit_pass,
                virtualhost="/"
            )
            print("[RabbitMQ] Connection established successfully!")
            
            channel = await connection.channel()
            queue = await channel.declare_queue("pdf_processing_queue", durable=True)
            
            async with queue.iterator() as queue_iter:
                async for message in queue_iter:
                    async with message.process():
                        try:
                            data = json.loads(message.body)
                            await processor.process_pdf(
                                base64.b64decode(data["bytes"]),
                                data["filename"],
                                data["sourceDocumentId"],
                                data["userId"],
                            )
                        except Exception as e:
                            print(f"Error processing message: {e}")
            break
        except Exception as e:
            print(f"[RabbitMQ] Attempt {attempt} failed: {e}")
            await asyncio.sleep(10)

@asynccontextmanager
async def lifespan(_: FastAPI):
    print("--- LIFESPAN STARTUP ---")
    enabled = os.getenv("RABBITMQ_ENABLED", "false").lower()
    task = None
    
    if enabled == "true":
        task = asyncio.create_task(consume_rabbitmq())
    else:
        print("--- RABBITMQ IS DISABLED ---")
        
    yield 
    
    if task:
        task.cancel()

app = FastAPI(title="FinVault PDF Parser", lifespan=lifespan)

@app.post("/parse")
async def parse_http(
    file: UploadFile = File(...),
    sourceDocumentId: str = _MANUAL_UPLOAD_SENTINEL,
    owner_user_id: str = Depends(get_authenticated_user_id),
):
    try:
        content = await file.read()
        is_manual_upload = sourceDocumentId == _MANUAL_UPLOAD_SENTINEL
        if is_manual_upload:
            sourceDocumentId = str(uuid.uuid4())
        return await processor.process_pdf(
            content,
            file.filename,
            sourceDocumentId,
            owner_user_id,
            report_completion=False,
        )
    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=400, detail=str(e))