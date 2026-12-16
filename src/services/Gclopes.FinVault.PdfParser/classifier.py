import re


class DocumentClassifier:
    """Classifies financial documents using rule-based keyword matching."""

    @staticmethod
    def classify(text: str) -> str:
        text_lower = re.sub(r"\s+", " ", text.lower())

        # ActivoBank statements — check bank identity before transaction descriptions.
        if "activobank" in text_lower and "extrato" in text_lower:
            return "bank_statement"

        # Trading 212 statements — require statement-specific indicators.
        trading212_indicators = (
            "activity statement",
            "account statement",
            "investment account",
            "conta invest",
        )

        if (
            re.search(r"\btrading\s*212\b", text_lower)
            and any(indicator in text_lower for indicator in trading212_indicators)
        ):
            return "trading212_statement"

        # Lusitânia Vida pension insurance
        if "movimento recibo data movimento débito crédito saldo" in text_lower:
            return "pension_insurance"

        # Banco Invest pension fund
        if "bancoinvest" in text_lower:
            return "pension_fund"

        return "unknown"