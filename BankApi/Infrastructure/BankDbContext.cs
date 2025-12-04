using BankApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(c => c.Gender)
                  .IsRequired()
                  .HasMaxLength(20);
        });

        // Account
        modelBuilder.Entity<Account>(entity =>
        {
            entity.Property(a => a.AccountNumber)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.HasIndex(a => a.AccountNumber)
                  .IsUnique();

            entity.Property(a => a.Balance)
                  .HasColumnType("decimal(18,2)");
        });

        // Transaction
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(t => t.Amount)
                  .HasColumnType("decimal(18,2)");

            entity.Property(t => t.BalanceAfterTransaction)
                  .HasColumnType("decimal(18,2)");
        });
    }
}
