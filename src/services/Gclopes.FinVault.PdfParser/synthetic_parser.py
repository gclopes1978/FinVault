import argparse
import json
import sys

import pdfplumber

from classifier import DocumentClassifier
from parsers.bank_statement import BankStatementParser
from parsers.pension_insurance import PensionInsuranceParser
from parsers.pension_fund import PensionFundParser
from parsers.trading212_statement import Trading212StatementParser


def classify_document(text: str) -> str:
    return DocumentClassifier.classify(text)


def extract_document(file_path: str) -> dict:
    with pdfplumber.open(file_path) as pdf:
        if not pdf.pages:
            raise ValueError("The PDF contains no pages.")

        document_text = "\n".join(
            page.extract_text() or ""
            for page in pdf.pages[:3]
        )

        document_type = classify_document(document_text)

        parsers = {
            "trading212_statement": Trading212StatementParser.parse,
            "bank_statement": BankStatementParser.parse,
            "pension_insurance": PensionInsuranceParser.parse,
            "pension_fund": PensionFundParser.parse,
        }

        parser = parsers.get(document_type)

        if parser is None:
            raise ValueError(
                f"The PDF document type '{document_type}' is not supported."
            )

        return {
            "documentType": document_type,
            "data": parser(pdf),
        }


def main() -> int:
    argument_parser = argparse.ArgumentParser()
    argument_parser.add_argument("file", help="Path to the local PDF document")
    args = argument_parser.parse_args()

    try:
        result = extract_document(args.file)
        print(json.dumps(result, ensure_ascii=False))
        return 0
    except Exception as exception:
        print(str(exception), file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())