using ClearToClose.Data;
using Microsoft.EntityFrameworkCore;

namespace ClearToClose.Services;

// Add, edit, delete and list debts. Every method takes the logged-in user's id
// and only touches that user's rows.
public class DebtService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    // Debts sorted with the biggest balance first.
    public async Task<List<Debt>> GetAllAsync(string userId)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var debts = await db.Debts.Where(d => d.UserId == userId).ToListAsync();
        // SQLite can't sort decimals, so sort in memory.
        return debts.OrderByDescending(d => d.Balance).ThenBy(d => d.Name).ToList();
    }

    public async Task AddAsync(string userId, Debt debt)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        db.Debts.Add(new Debt
        {
            UserId = userId,
            Name = debt.Name.Trim(),
            Balance = debt.Balance,
            MonthlyPayment = debt.MonthlyPayment
        });
        await db.SaveChangesAsync();
    }

    // Returns false if the debt doesn't exist or belongs to another user.
    public async Task<bool> UpdateAsync(string userId, int id, Debt changes)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var debt = await db.Debts.FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
        if (debt is null) return false;

        debt.Name = changes.Name.Trim();
        debt.Balance = changes.Balance;
        debt.MonthlyPayment = changes.MonthlyPayment;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(string userId, int id)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var debt = await db.Debts.FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
        if (debt is null) return false;

        db.Debts.Remove(debt);
        await db.SaveChangesAsync();
        return true;
    }

    // Total of the minimum monthly payments. This is the debt side of DTI.
    public static decimal MonthlyPaymentTotal(IEnumerable<Debt> debts) => debts.Sum(d => d.MonthlyPayment);

    // Total still owed across all debts.
    public static decimal BalanceTotal(IEnumerable<Debt> debts) => debts.Sum(d => d.Balance);
}
