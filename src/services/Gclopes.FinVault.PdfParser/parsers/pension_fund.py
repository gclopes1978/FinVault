import pdfplumber
import re
from decimal import Decimal, ROUND_HALF_UP


class PensionFundParser:
    """Parses AR Banco Invest Fund-based Pension Plan (PPR) statement."""

    @staticmethod
    def parse(pdf: pdfplumber.PDF) -> dict:
        full_text = "\n".join(
            page.extract_text() or ""
            for page in pdf.pages
        )

        # Accept both comma and dot as decimal separators.
        number = r"\d{1,3}(?:\.\d{3})*(?:,\d+)|\d+(?:\.\d+)?"

        pattern = (
            rf"(\d{{4}}-\d{{2}}-\d{{2}})\s+"
            rf"({number})\s+({number})\s+({number})"
        )

        match = re.search(pattern, full_text)

        if not match:
            raise ValueError(
                "No valid pension fund movement was found in the PDF."
            )

        date_str, qty_str, price_str, val_str = match.groups()

        def to_decimal(value_str: str) -> Decimal:
            if "," in value_str:
                value_str = value_str.replace(".", "").replace(",", ".")
            return Decimal(value_str)

        quantity = to_decimal(qty_str)
        unit_price = to_decimal(price_str)
        valuation = to_decimal(val_str)

        expected_valuation = (
            quantity * unit_price
        ).quantize(Decimal("0.01"), rounding=ROUND_HALF_UP)

        if quantity > 0 and abs(expected_valuation - valuation) > Decimal("0.05"):
            raise ValueError(
                f"Validation failed: Qty({quantity}) * Price({unit_price}) "
                f"= {expected_valuation}, but Valuation in PDF is {valuation}."
            )

        return {
            "Date": date_str,
            "Quantity": float(quantity),
            "UnitPrice": float(unit_price),
            "Valuation": float(valuation)
        }
