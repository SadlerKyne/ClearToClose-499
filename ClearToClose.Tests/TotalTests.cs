using ClearToClose.Data;
using ClearToClose.Services;

namespace ClearToClose.Tests;

public class TotalTests
{
    [Fact]
    public void IncomeTotal_AddsMonthlyAmounts()
    {
        var incomes = new[]
        {
            new Income { Name = "Paycheck", MonthlyAmount = 4200m },
            new Income { Name = "Side job", MonthlyAmount = 350.50m }
        };
        Assert.Equal(4550.50m, IncomeService.MonthlyTotal(incomes));
    }

    [Fact]
    public void IncomeTotal_IsZeroWithNoIncome()
    {
        Assert.Equal(0m, IncomeService.MonthlyTotal([]));
    }

    [Fact]
    public void BillTotal_AddsEveryBill()
    {
        var bills = new[]
        {
            new Bill { Name = "Rent", Amount = 1500m },
            new Bill { Name = "Phone", Amount = 85.25m }
        };
        Assert.Equal(1585.25m, BillService.MonthlyTotal(bills));
    }

    [Fact]
    public void StillDue_LeavesOutBillsPaidThisMonth()
    {
        var bills = new[]
        {
            new Bill { Name = "Rent", Amount = 1500m, PaidMonth = BillService.CurrentMonth() },
            new Bill { Name = "Phone", Amount = 85m },
            new Bill { Name = "Power", Amount = 120m, PaidMonth = "2000-01" }
        };
        // A bill paid in an old month is due again this month.
        Assert.Equal(205m, BillService.StillDue(bills));
    }

    [Fact]
    public void DebtTotals_AddPaymentsAndBalances()
    {
        var debts = new[]
        {
            new Debt { Name = "Car loan", Balance = 12000m, MonthlyPayment = 400m },
            new Debt { Name = "Credit card", Balance = 3000m, MonthlyPayment = 100m }
        };
        Assert.Equal(500m, DebtService.MonthlyPaymentTotal(debts));
        Assert.Equal(15000m, DebtService.BalanceTotal(debts));
    }

    [Fact]
    public void Summary_MoneyLeftSubtractsBillsAndDebts()
    {
        var summary = new DashboardSummary { Income = 5000m, Bills = 1600m, DebtPayments = 500m };
        Assert.Equal(2900m, summary.MoneyLeft);
        Assert.Equal(10.0m, summary.DtiPercent);
    }

    [Fact]
    public void Summary_MoneyLeftCanBeNegative()
    {
        var summary = new DashboardSummary { Income = 1000m, Bills = 1200m };
        Assert.Equal(-200m, summary.MoneyLeft);
    }

    [Fact]
    public void Summary_IsEmptyOnlyWithNothingAdded()
    {
        Assert.True(new DashboardSummary().IsEmpty);
        Assert.False(new DashboardSummary { DebtCount = 1 }.IsEmpty);
    }

    [Fact]
    public void TotalsByCategory_GroupsAndSortsBiggestFirst()
    {
        var bills = new[]
        {
            new Bill { Name = "Phone", Amount = 80m, Category = "Phone and Internet" },
            new Bill { Name = "Rent", Amount = 1500m, Category = "Housing" },
            new Bill { Name = "Internet", Amount = 70m, Category = "Phone and Internet" },
            new Bill { Name = "Power", Amount = 120m, Category = "Utilities" }
        };

        var totals = BillService.TotalsByCategory(bills);

        Assert.Equal(
            [new CategoryTotal("Housing", 1500m), new CategoryTotal("Phone and Internet", 150m), new CategoryTotal("Utilities", 120m)],
            totals);
    }

    [Fact]
    public void TotalsByCategory_IsEmptyWithNoBills()
    {
        Assert.Empty(BillService.TotalsByCategory([]));
    }
}
