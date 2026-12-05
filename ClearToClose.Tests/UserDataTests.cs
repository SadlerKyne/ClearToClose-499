using ClearToClose.Data;
using ClearToClose.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClearToClose.Tests;

// Runs the real services against an in-memory SQLite database to check
// that one user can never see or change another user's rows.
public class UserDataTests : IDisposable
{
    private const string UserA = "user-a";
    private const string UserB = "user-b";

    private readonly SqliteConnection connection;
    private readonly TestDbFactory factory;

    public UserDataTests()
    {
        // The database lives as long as this connection stays open.
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        factory = new TestDbFactory(options);
        using var db = factory.CreateDbContext();
        db.Database.EnsureCreated();
    }

    public void Dispose() => connection.Dispose();

    [Fact]
    public async Task Income_EachUserSeesOnlyTheirOwn()
    {
        var service = new IncomeService(factory);
        await service.AddAsync(UserA, "Paycheck A", 5000m);
        await service.AddAsync(UserB, "Paycheck B", 3000m);

        var incomes = await service.GetAllAsync(UserA);

        Assert.Equal("Paycheck A", Assert.Single(incomes).Name);
    }

    [Fact]
    public async Task Bills_UserCantEditOrDeleteAnotherUsersBill()
    {
        var service = new BillService(factory);
        await service.AddAsync(UserA, new Bill { Name = "Rent", Amount = 1500m, DueDay = 1, Category = "Housing" });
        var billId = (await service.GetAllAsync(UserA))[0].Id;

        Assert.False(await service.UpdateAsync(UserB, billId, new Bill { Name = "Hacked", Amount = 1m, Category = "Other" }));
        Assert.False(await service.SetPaidAsync(UserB, billId, true));
        Assert.False(await service.DeleteAsync(UserB, billId));

        var bill = Assert.Single(await service.GetAllAsync(UserA));
        Assert.Equal("Rent", bill.Name);
        Assert.Null(bill.PaidMonth);
    }

    [Fact]
    public async Task Debts_AddEditDeleteForOneUser()
    {
        var service = new DebtService(factory);
        await service.AddAsync(UserA, new Debt { Name = " Car loan ", Balance = 12000m, MonthlyPayment = 400m });
        await service.AddAsync(UserA, new Debt { Name = "Credit card", Balance = 3000m, MonthlyPayment = 100m });

        var debts = await service.GetAllAsync(UserA);
        Assert.Equal(["Car loan", "Credit card"], debts.Select(d => d.Name));

        var card = debts[1];
        Assert.True(await service.UpdateAsync(UserA, card.Id, new Debt { Name = "Credit card", Balance = 2500m, MonthlyPayment = 150m }));
        Assert.True(await service.DeleteAsync(UserA, debts[0].Id));

        var left = Assert.Single(await service.GetAllAsync(UserA));
        Assert.Equal(2500m, left.Balance);
        Assert.Equal(150m, left.MonthlyPayment);
    }

    [Fact]
    public async Task Debts_UserCantSeeEditOrDeleteAnotherUsersDebt()
    {
        var service = new DebtService(factory);
        await service.AddAsync(UserA, new Debt { Name = "Car loan", Balance = 12000m, MonthlyPayment = 400m });
        var debtId = (await service.GetAllAsync(UserA))[0].Id;

        Assert.Empty(await service.GetAllAsync(UserB));
        Assert.False(await service.UpdateAsync(UserB, debtId, new Debt { Name = "Hacked", MonthlyPayment = 1m }));
        Assert.False(await service.DeleteAsync(UserB, debtId));
        Assert.Equal("Car loan", Assert.Single(await service.GetAllAsync(UserA)).Name);
    }

    [Fact]
    public async Task Dashboard_UsesOnlyTheUsersOwnNumbers()
    {
        await new IncomeService(factory).AddAsync(UserA, "Paycheck A", 5000m);
        await new IncomeService(factory).AddAsync(UserB, "Paycheck B", 3000m);
        await new BillService(factory).AddAsync(UserA, new Bill { Name = "Rent", Amount = 1600m, DueDay = 1, Category = "Housing" });
        await new DebtService(factory).AddAsync(UserA, new Debt { Name = "Car loan", Balance = 12000m, MonthlyPayment = 500m });
        await new DebtService(factory).AddAsync(UserB, new Debt { Name = "Loan B", Balance = 20000m, MonthlyPayment = 1500m });

        var summary = await new DashboardService(factory).GetSummaryAsync(UserA);

        Assert.Equal(5000m, summary.Income);
        Assert.Equal(1600m, summary.Bills);
        Assert.Equal(500m, summary.DebtPayments);
        Assert.Equal(2900m, summary.MoneyLeft);
        Assert.Equal("Ready", DtiCalculator.Status(summary.DtiPercent));
    }

    [Fact]
    public async Task Dashboard_IsEmptyForANewUser()
    {
        var summary = await new DashboardService(factory).GetSummaryAsync("new-user");
        Assert.True(summary.IsEmpty);
        Assert.Null(summary.DtiPercent);
    }

    private class TestDbFactory(DbContextOptions<ApplicationDbContext> options) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => new(options);
    }
}
