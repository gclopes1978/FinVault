using System.Text.Json;
using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Services;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Services;

public sealed class SyntheticDataSanitizerTests
{
    [Fact]
    public void SanitizeBankStatement_ReplacesValuesAndKeepsRunningBalanceConsistent()
    {
        const string input = """
            {
              "initialBalance": 12345.67,
              "finalBalance": 12395.67,
              "transactions": [
                {
                  "date": "01-03-2024",
                  "valueDate": "02-03-2024",
                  "description": "REAL EMPLOYER PAYMENT",
                  "amount": 90123.45,
                  "type": "C",
                  "balance": 102469.12
                },
                {
                  "date": "03-03-2024",
                  "valueDate": "04-03-2024",
                  "description": "REAL MERCHANT NAME",
                  "amount": 2500.00,
                  "type": "D",
                  "balance": 99969.12
                }
              ]
            }
            """;

        var result = SyntheticDataSanitizer.SanitizeBankStatement(input, "demo-user|march");

        result.InitialBalance.Should().NotBe(12345.67m);
        result.Transactions.Should().HaveCount(2);
        result.Transactions[0].Description.Should().NotContain("REAL EMPLOYER PAYMENT");
        result.Transactions[1].Description.Should().NotContain("REAL MERCHANT NAME");
        result.Transactions[0].Date.Should().Be(new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Unspecified));
        result.Transactions[0].Amount.Should().NotBe(90123.45m);
        result.Transactions[1].Amount.Should().NotBe(2500.00m);
        result.FinalBalance.Should().Be(
            result.InitialBalance + result.Transactions[0].Amount - result.Transactions[1].Amount);
        result.Transactions[1].Balance.Should().Be(result.FinalBalance);
    }

    [Fact]
    public void SanitizeBankStatement_IsDeterministicForSameSeed()
    {
        const string input = """
            {
              "initialBalance": 0,
              "finalBalance": 0,
              "transactions": [
                {
                  "date": "01-03-2024",
                  "valueDate": "01-03-2024",
                  "description": "Private text",
                  "amount": 12,
                  "type": "C",
                  "balance": 12
                }
              ]
            }
            """;

        var first = SyntheticDataSanitizer.SanitizeBankStatement(input, "stable-seed");
        var second = SyntheticDataSanitizer.SanitizeBankStatement(input, "stable-seed");

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void SanitizePensionFund_ReplacesFinancialValuesAndRecalculatesValuation()
    {
        const string input = """
            { "Date": "2024-03-31", "Quantity": 123456.789, "UnitPrice": 314.15, "Valuation": 38785.22 }
            """;

        var result = SyntheticDataSanitizer.SanitizePensionFund(input, "pension-fund-seed");

        result.Date.Should().Be(new DateTime(2024, 3, 31,0, 0, 0, DateTimeKind.Unspecified));
        result.Quantity.Should().NotBe(123456.789m);
        result.UnitPrice.Should().NotBe(314.15m);
        result.Valuation.Should().Be(decimal.Round(result.Quantity * result.UnitPrice, 2));
    }

    [Fact]
    public void SanitizePensionInsurance_ReplacesMovementDetailsAndRecalculatesBalance()
    {
        const string input = """
            [
              {
                "movement": "REAL POLICY HOLDER PAYMENT",
                "receipt": "999999999",
                "date": "2024-03-31",
                "debit": 99999.99,
                "credit": 0,
                "balance": 99999.99
              }
            ]
            """;

        var result = SyntheticDataSanitizer.SanitizePensionInsurance(input, "insurance-seed");
        var movement = Assert.Single(result);

        movement.Movement.Should().StartWith("Demo movement");
        movement.Movement.Should().NotContain("REAL POLICY HOLDER PAYMENT");
        movement.Receipt.Should().NotBe("999999999");
        movement.Date.Should().Be(new DateTime(2024, 3, 31, 0, 0, 0, DateTimeKind.Unspecified));
        movement.Debit.Should().NotBe(99999.99m);
        movement.Balance.Should().NotBe(99999.99m);
    }

    [Fact]
    public void SanitizeTrading212Statement_ReplacesSensitiveValuesAndPreservesDateAndDirection()
    {
        const string input = """
            {
              "investTransactions": [
                {
                  "page": 1,
                  "tableIndex": 0,
                  "columns": ["execution_date", "instrument", "direction", "quantity"],
                  "records": [
                    {
                      "execution_date": "2024-03-01 10:00:00",
                      "instrument": "REAL COMPANY LTD",
                      "isin": "REAL-ISIN",
                      "order_id": "REAL-ORDER-ID",
                      "direction": "Buy",
                      "quantity": "12.5",
                      "execution_price": "123.45"
                    }
                  ]
                }
              ],
              "investPositions": [],
              "investCashTransactions": [],
              "dividends": [],
              "cryptoTransactions": [],
              "cryptoPositions": [],
              "cryptoCashTransactions": []
            }
            """;

        var sanitized = SyntheticDataSanitizer.SanitizeTrading212Statement(
            input,
            "trading212-seed");
        using var document = JsonDocument.Parse(sanitized);
        var record = document.RootElement
            .GetProperty("investTransactions")[0]
            .GetProperty("records")[0];

        sanitized.Should().NotContain("REAL COMPANY LTD");
        sanitized.Should().NotContain("REAL-ISIN");
        sanitized.Should().NotContain("REAL-ORDER-ID");
        record.GetProperty("execution_date").GetString().Should().Be("2024-03-01 10:00:00");
        record.GetProperty("direction").GetString().Should().Be("Buy");
        record.GetProperty("instrument").GetString().Should().StartWith("Demo asset");
        record.GetProperty("quantity").GetString().Should().NotBe("12.5");
    }
}
