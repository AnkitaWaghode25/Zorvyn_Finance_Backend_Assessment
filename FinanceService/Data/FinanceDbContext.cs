using FinanceService.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Data;

public class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    public DbSet<FinancialRecord> FinancialRecords => Set<FinancialRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FinancialRecord>()
            .HasQueryFilter(r => !r.IsDeleted);

        modelBuilder.Entity<FinancialRecord>()
            .Property(r => r.Amount)
            .HasColumnType("decimal(18,2)");
    }
}
