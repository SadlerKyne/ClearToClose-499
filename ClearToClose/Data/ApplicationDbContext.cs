using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClearToClose.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<Debt> Debts => Set<Debt>();
}
