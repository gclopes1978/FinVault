import json
import re
import sys
from pathlib import Path

import pdfplumber

from parsers.trading212_statement import Trading212StatementParser


# ---------------------------------------------------------
# Configuration
# ---------------------------------------------------------

BASE_DIR = Path(r"C:\Projects\FinVault\Data")

INPUT_DIR = BASE_DIR / "input" / "Trading212"

OUTPUT_DIR = BASE_DIR / "output" / "trading212-diagnostics"


# ---------------------------------------------------------
# Helpers
# ---------------------------------------------------------

def safe_filename(name: str) -> str:
    name = re.sub(r'[<>:"/\\|?*]', "_", name)
    return name.strip(" .")


def count_records(result: dict) -> dict:
    summary = {}

    for table_type, tables in result.items():
        summary[table_type] = {
            "tables": len(tables),
            "records": sum(
                len(table.get("records", []))
                for table in tables
            ),
        }

    return summary


def save_json(file_path: Path, data: dict):
    with file_path.open("w", encoding="utf-8") as file:
        json.dump(
            data,
            file,
            ensure_ascii=False,
            indent=4,
        )


# ---------------------------------------------------------
# Main test
# ---------------------------------------------------------

def main() -> int:
    if not INPUT_DIR.exists():
        print(f"Input directory not found: {INPUT_DIR}")
        return 1

    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

    pdf_files = sorted(
        file for file in INPUT_DIR.iterdir()
        if file.is_file() and file.suffix.lower() == ".pdf"
    )

    if not pdf_files:
        print(f"No PDF files found in: {INPUT_DIR}")
        return 0

    successful = 0
    failed = 0

    print(f"\nFound {len(pdf_files)} PDF file(s).")
    print(f"Output directory: {OUTPUT_DIR}\n")

    for pdf_path in pdf_files:
        document_name = safe_filename(pdf_path.stem)
        document_output = OUTPUT_DIR / document_name

        document_output.mkdir(
            parents=True,
            exist_ok=True,
        )

        print("=" * 70)
        print(f"Processing: {pdf_path.name}")

        try:
            with pdfplumber.open(pdf_path) as pdf:
                if not pdf.pages:
                    raise ValueError("PDF contains no pages.")

                result = Trading212StatementParser.parse(pdf)

            json_path = document_output / "_parsed.json"
            save_json(json_path, result)

            summary = count_records(result)

            print(f"Pages: {len(pdf.pages)}")
            print(f"JSON saved: {json_path}")
            print("\nExtracted tables:")

            total_tables = 0
            total_records = 0

            for table_type, stats in summary.items():
                tables = stats["tables"]
                records = stats["records"]

                total_tables += tables
                total_records += records

                print(
                    f"  {table_type}: "
                    f"{tables} table(s), "
                    f"{records} record(s)"
                )

            print(f"\nTotal tables: {total_tables}")
            print(f"Total records: {total_records}")

            successful += 1

        except Exception as exception:
            failed += 1

            error_path = document_output / "_error.txt"

            error_path.write_text(
                f"Error type: {type(exception).__name__}\n",
                encoding="utf-8",
            )

            print(f"FAILED: {type(exception).__name__}")
            print(f"Error report saved: {error_path}")

    print("\n" + "=" * 70)
    print("BATCH TEST SUMMARY")
    print("=" * 70)
    print(f"Total PDFs: {len(pdf_files)}")
    print(f"Successful: {successful}")
    print(f"Failed: {failed}")
    print(f"Results: {OUTPUT_DIR}")

    return 0 if failed == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
