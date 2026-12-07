import json
import pdfplumber
from pathlib import Path
from datetime import datetime, timezone

from parsers.pension_insurance import PensionInsuranceParser


# ============================================================
# CONFIGURATION
# ============================================================

INPUT_DIR = Path(r"C:\Projects\FinVault\Data\input\Seguro PPR")

OUTPUT_DIR = Path(
    r"C:\Projects\FinVault\Data\output\pension-insurance-diagnostics"
)


# ============================================================
# PDF PROCESSING
# ============================================================

def process_pdf(pdf_path: Path) -> bool:

    print("\n" + "=" * 80)
    print(f"PROCESSING: {pdf_path.name}")
    print("=" * 80)

    document_output_dir = OUTPUT_DIR / pdf_path.stem
    document_output_dir.mkdir(parents=True, exist_ok=True)

    raw_txt_path = document_output_dir / f"{pdf_path.stem}_raw.txt"
    json_path = document_output_dir / f"{pdf_path.stem}_parsed.json"

    try:

        with pdfplumber.open(pdf_path) as pdf:

            if not pdf.pages:
                raise ValueError("PDF contains no pages.")

            # ------------------------------------------------
            # 1. EXTRACT RAW TEXT
            # ------------------------------------------------

            full_text = ""

            for page_number, page in enumerate(pdf.pages, start=1):

                page_text = page.extract_text() or ""

                full_text += (
                    f"\n--- PAGE {page_number} ---\n"
                    f"{page_text}\n"
                )

            with open(raw_txt_path, "w", encoding="utf-8") as file:
                file.write(full_text)

            print(f"[OK] Raw text saved: {raw_txt_path}")

            # ------------------------------------------------
            # 2. EXECUTE PENSION INSURANCE PARSER
            # ------------------------------------------------

            result = PensionInsuranceParser.parse(pdf)

            # ------------------------------------------------
            # 3. GENERATE JSON
            # ------------------------------------------------

            json_output = json.dumps(
                result,
                indent=4,
                ensure_ascii=False
            )

            with open(json_path, "w", encoding="utf-8") as file:
                file.write(json_output)

            # ------------------------------------------------
            # 4. DISPLAY RESULTS
            # ------------------------------------------------

            print("\nEXTRACTION SUMMARY")
            print("-" * 50)

            print(f"Document:      {pdf_path.name}")
            print(f"Pages:         {len(pdf.pages)}")
            print(f"Movements:     {len(result)}")

            print("\nEXTRACTED MOVEMENTS")
            print("-" * 50)

            for index, movement in enumerate(result, start=1):

                print(f"\nMovement #{index}")
                print(f"  Description: {movement.get('movement')}")
                print(f"  Receipt:     {movement.get('receipt')}")
                print(f"  Date:        {movement.get('date')}")
                print(f"  Debit:       {movement.get('debit')}")
                print(f"  Credit:      {movement.get('credit')}")
                print(f"  Balance:     {movement.get('balance')}")

            print("\nEXTRACTED JSON")
            print("-" * 50)
            print(json_output)

            print(f"\n[OK] JSON saved: {json_path}")

        return True

    except Exception as error:

        print(f"\n[ERROR] Failed to process: {pdf_path.name}")
        print(f"Reason: {error}")

        error_path = document_output_dir / f"{pdf_path.stem}_error.txt"

        with open(error_path, "w", encoding="utf-8") as file:
            file.write(str(error))

        return False


# ============================================================
# MAIN
# ============================================================

def main():

    print("=" * 80)
    print("FINVAULT - PENSION INSURANCE PDF EXTRACTION")
    print("=" * 80)

    print(f"\nInput directory:  {INPUT_DIR}")
    print(f"Output directory: {OUTPUT_DIR}")

    if not INPUT_DIR.exists():
        print(f"\n[ERROR] Directory does not exist: {INPUT_DIR}")
        return

    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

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

    for pdf_path in pdf_files:

        if process_pdf(pdf_path):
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

    print(f"\nResults saved in:\n{OUTPUT_DIR}")

    print("\nProcessing completed.")


if __name__ == "__main__":
    main()