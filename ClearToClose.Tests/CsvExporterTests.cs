using ClearToClose.Data;
using ClearToClose.Services;

namespace ClearToClose.Tests;

public class CsvExporterTests
{
    [Fact]
    public void Build_WritesHeaderBillsAndDebts()
    {
        var bills = new[] { new Bill { Name = "Rent", Amount = 1500m, DueDay = 1, Category = "Housing" } };
        var debts = new[] { new Debt { Name = "Car loan", Balance = 12000m, MonthlyPayment = 400.5m } };

        var lines = CsvExporter.Build(bills, debts).TrimEnd().Split(Environment.NewLine);

        Assert.Equal(
            [CsvExporter.Header, "Bill,Rent,Housing,1,1500.00,", "Debt,Car loan,,,400.50,12000.00"],
            lines);
    }

    [Fact]
    public void Build_WithNoData_IsJustTheHeader()
    {
        Assert.Equal(CsvExporter.Header, CsvExporter.Build([], []).TrimEnd());
    }

    [Theory]
    [InlineData("Rent", "Rent")]
    [InlineData("Phone, Internet", "\"Phone, Internet\"")]
    [InlineData("The \"Big\" Loan", "\"The \"\"Big\"\" Loan\"")]
    [InlineData("=SUM(A1)", "'=SUM(A1)")]
    [InlineData("+1", "'+1")]
    [InlineData("-5", "'-5")]
    [InlineData("@cmd", "'@cmd")]
    [InlineData("", "")]
    public void Escape_QuotesAndBlocksFormulas(string value, string expected)
    {
        Assert.Equal(expected, CsvExporter.Escape(value));
    }
}
