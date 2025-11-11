using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Data.Entities;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data;

public class SyleniumDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    
    public DbSet<Transaction> Transactions => Set<Transaction>();
    
    public DbSet<Entry> Entries => Set<Entry>();
    
    public DbSet<BudgetMonth> BudgetMonths => Set<BudgetMonth>();
    
    public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Precision and checks
        b.Entity<Entry>().Property(x => x.Amount).HasColumnType("numeric(18,2)");
        b.Entity<Entry>()
            .ToTable(tb => tb.HasCheckConstraint(
                "CK_Entry_Amount_NonZero",
                "\"Amount\" <> 0"));


        // Delete behaviors you actually want
        b.Entity<Entry>()
            .HasOne(e => e.Transaction)
            .WithMany()                        // or WithMany(t => t.Entries)
            .HasForeignKey(e => e.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<Entry>()
            .HasOne(e => e.Account)
            .WithMany()
            .HasForeignKey(e => e.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<BudgetItem>()
            .HasOne(x => x.BudgetMonth)
            .WithMany()
            .HasForeignKey(x => x.BudgetMonthId)
            .OnDelete(DeleteBehavior.Cascade);

        // Optional: enum as smallint
        b.Entity<Account>().Property(x => x.Type).HasConversion<int>();
        b.Entity<Category>().Property(x => x.Type).HasConversion<int>();
    }
}