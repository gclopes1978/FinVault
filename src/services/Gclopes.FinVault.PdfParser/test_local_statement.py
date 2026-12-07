import os
import json
import re
import pdfplumber
from pathlib import Path

from parsers.bank_statement import BankStatementParser


# ============================================================
# CONFIGURATION
# ============================================================

INPUT_DIR = Path(r"C:\Projects\FinVault\Data\input\current-account")

OUTPUT_DIR = Path(r"C:\Projects\FinVault\Data\output\current-account-diagnostics")


# ============================================================
# HELPERS
# ============================================================

def normalize_json_decimals(json_output: str) -> str:
    """
    Ensures monetary values have at least two decimal places.
    """
    return re.sub(
        r'(:\s*-?\d+\.\d)(?!\d)',
        r'\g<1>0',
        json_output
    )


def process_pdf(pdf_path: Path) -> bool:

    print("\n" + "=" * 80)
    print(f"Processing: {pdf_path.name}")
    print("=" * 80)

    try:
        # Create individual output directory
        document_output_dir = OUTPUT_DIR / pdf_path.stem
        document_output_dir.mkdir(parents=True, exist_ok=True)

        raw_txt_path = document_output_dir / f"{pdf_path.stem}_raw.txt"
        json_path = document_output_dir / f"{pdf_path.stem}_parsed.json"

        with pdfplumber.open(pdf_path) as pdf:

            if not pdf.pages:
                raise ValueError("PDF contains no pages.")

            # ------------------------------------------------
            # 1. Extract raw PDF text
            # ------------------------------------------------

            full_text = ""

            for page_number, page in enumerate(pdf.pages, start=1):

                page_text = page.extract_text() or ""

                full_text += (
                    f"\n--- PAGE {page_number} ---\n"
                    f"{page_text}\n"
                )

            with open(raw_txt_path, "w", encoding="utf-8") as raw_file:
                raw_file.write(full_text)

            print(f"[OK] Raw text saved: {raw_txt_path}")

            # ------------------------------------------------
            # 2. Execute existing BankStatementParser
            # ------------------------------------------------

            payload = BankStatementParser.parse(pdf)

            # ------------------------------------------------
            # 3. Generate JSON
            # ------------------------------------------------

            json_output = json.dumps(
                payload,
                indent=4,
                ensure_ascii=False
            )

            json_output = normalize_json_decimals(json_output)

            with open(json_path, "w", encoding="utf-8") as json_file:
                json_file.write(json_output)

            print(f"[OK] JSON saved: {json_path}")

            # ------------------------------------------------
            # 4. Display extraction summary
            # ------------------------------------------------

            transactions = payload.get("transactions", [])

            print("\nEXTRACTION SUMMARY")
            print("-" * 40)

            print(f"Document:          {pdf_path.name}")
            print(f"Pages:             {len(pdf.pages)}")
            print(f"Transactions:      {len(transactions)}")
            print(f"Initial balance:   {payload.get('initialBalance')}")
            print(f"Final balance:     {payload.get('finalBalance')}")

            print("\nEXTRACTED JSON")
            print("-" * 40)
            print(json_output)

        return True

    except Exception as e:

        print(f"\n[ERROR] Failed to process {pdf_path.name}")
        print(f"Reason: {str(e)}")

        return False


# ============================================================
# MAIN
# ============================================================

def generate_statement_test_output():

    print("=" * 80)
    print("CURRENT ACCOUNT - BANK STATEMENT PARSER DIAGNOSTICS")
    print("=" * 80)

    print(f"\nInput directory:  {INPUT_DIR}")
    print(f"Output directory: {OUTPUT_DIR}")

    if not INPUT_DIR.exists():

        print(f"\n[ERROR] Input directory does not exist: {INPUT_DIR}")
        return

    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

    # Find all PDF files
    pdf_files = sorted(
        file for file in INPUT_DIR.iterdir()
        if file.is_file() and file.suffix.lower() == ".pdf"
    )

    if not pdf_files:

        print("\n[WARNING] No PDF documents found.")
        return

    print(f"\nFound {len(pdf_files)} PDF document(s).")

    successful = 0
    failed = 0

    # Process every PDF independently
    for pdf_path in pdf_files:

        result = process_pdf(pdf_path)

        if result:
            successful += 1
        else:
            failed += 1

    # --------------------------------------------------------
    # FINAL SUMMARY
    # --------------------------------------------------------

    print("\n" + "=" * 80)
    print("FINAL PROCESSING SUMMARY")
    print("=" * 80)

    print(f"Total PDFs:  {len(pdf_files)}")
    print(f"Successful:  {successful}")
    print(f"Failed:      {failed}")

    print(f"\nResults directory:\n{OUTPUT_DIR}")

    print("\nProcessing completed.")


if __name__ == "__main__":
    generate_statement_test_output()
