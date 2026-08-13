using FundInvestmentTransactionSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FundInvestmentTransactionSystem.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Fund> Funds => Set<Fund>();
    public DbSet<Investor> Investors => Set<Investor>();
    public DbSet<Investment> Investments => Set<Investment>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fund>().HasData(
            new Fund { Id = 1, FundName = "Global Equity Fund", FundType = "Equity", StartDate = new DateTime(2024, 1, 1), TotalValue = 5000000 },
            new Fund { Id = 2, FundName = "Global Credit Fund", FundType = "Credit", StartDate = new DateTime(2024, 6, 1), TotalValue = 3000000 }
        );

        modelBuilder.Entity<Fund>()
            .HasMany(f => f.Investments)
            .WithOne(i => i.Fund)
            .HasForeignKey(i => i.FundId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Investor>()
            .HasMany(i => i.Investments)
            .WithOne(i => i.Investor)
            .HasForeignKey(i => i.InvestorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Investment>()
            .HasMany(i => i.Transactions)
            .WithOne(t => t.Investment)
            .HasForeignKey(t => t.InvestmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
