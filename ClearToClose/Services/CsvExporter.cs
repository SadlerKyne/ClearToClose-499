using System.Globalization;
using System.Text;
using ClearToClose.Data;

namespace ClearToClose.Services;

// Builds a CSV file of a user's bills and debts that opens in any spreadsheet.
public static class CsvExporter
{
    public const string Header = "Type,Name,Category,Due day,Monthly amount,Balance owed";

    public static string Build(IEnumerable<Bill> bills, IEnumerable<Debt> debts)
    {
        var csv = new StringBuilder();
        csv.AppendLine(Header);

        foreach (var bill in bills)
            csv.AppendLine(Row("Bill", bill.Name, bill.Category, bill.DueDay.ToString(CultureInfo.InvariantCulture), Money(bill.Amount), ""));

        foreach (var debt in debts)
            csv.AppendLine(Row("Debt", debt.Name, "", "", Money(debt.MonthlyPayment), Money(debt.Balance)));

        return csv.ToString();
    }

    private static string Row(params string[] fields) => string.Join(",", fields.Select(Escape));

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    // Quotes fields with commas, quotes or line breaks. Text that starts with
    // =, +, - or @ gets a leading ' so a spreadsheet won't run it as a formula.
    public static string Escape(string value)
    {
        if (value.Length > 0 && "=+-@".Contains(value[0]))
            value = "'" + value;

        if (value.IndexOfAny([',', '"', '\n', '\r']) >= 0)
            value = "\"" + value.Replace("\"", "\"\"") + "\"";

        return value;
    }
}
