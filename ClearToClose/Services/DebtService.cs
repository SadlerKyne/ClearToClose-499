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
}
