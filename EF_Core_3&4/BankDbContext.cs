using EF_Core_3_4.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_3_4
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            "Server=.;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True;"
                    );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(entity =>
            {
                entity.HasKey(b => b.BranchId);

                entity.HasIndex(b => b.Code)
                                  .IsUnique();

                entity.HasOne(b => b.Manager)
                                  .WithOne(m => m.Branch)
                                  .HasForeignKey<Branch>(b => b.ManagerId)
                                  .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Manager>(entity =>
            {
                entity.HasKey(m => m.ManagerId);

                entity.HasIndex(m => m.Email)
                                  .IsUnique();
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.CustomerId);

                entity.HasIndex(c => c.NationalId)
                                  .IsUnique();

                entity.HasIndex(c => c.Email)
                                  .IsUnique();
            });

           modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(a => a.AccountId);

                entity.HasIndex(a => a.AccountNumber)
                                  .IsUnique();

                entity.Property(a => a.CurrentBalance)
                                  .HasColumnType("decimal(18,2)");

                entity.HasOne(a => a.Branch)
                                  .WithMany(b => b.Accounts)
                                  .HasForeignKey(a => a.BranchId)
                                  .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CustomerAccount>(entity =>
            {
                entity.HasKey(ca => new { ca.CustomerId, ca.AccountId });

                entity.HasOne(ca => ca.Customer)
                                  .WithMany(c => c.CustomerAccounts)
                                  .HasForeignKey(ca => ca.CustomerId);

                entity.HasOne(ca => ca.Account)
                                  .WithMany(a => a.CustomerAccounts)
                                  .HasForeignKey(ca => ca.AccountId);

                entity.Property(ca => ca.OwnershipStartDate)
                                  .HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.TransactionId);

                entity.HasIndex(t => t.TransactionNumber)
                                  .IsUnique();

                entity.Property(t => t.Amount)
                                  .HasColumnType("decimal(18,2)");

                entity.HasOne(t => t.Account)
                                  .WithMany(a => a.Transactions)
                                  .HasForeignKey(t => t.AccountId);
            });

            modelBuilder.Entity<Manager>().HasData(
            new Manager
            {
                ManagerId = 1,
                FullName = "Ahmed Hassan",
                Email = "ahmed.hassan@nationalbank.com",
                PhoneNumber = "01011112222",
                HireDate = new DateTime(2020, 1, 15)
            },
            new Manager
            {
                ManagerId = 2,
                FullName = "Sara Mohamed",
                Email = "sara.mohamed@nationalbank.com",
                PhoneNumber = "01033334444",
                HireDate = new DateTime(2021, 5, 10)
            }
                    );

            modelBuilder.Entity<Branch>().HasData(
            new Branch
            {
                BranchId = 1,
                Name = "Cairo Main Branch",
                Code = "CAI-01",
                Address = "Nasr City, Cairo",
                PhoneNumber = "022222222",
                ManagerId = 1
            },
            new Branch
            {
                BranchId = 2,
                Name = "Alexandria Branch",
                Code = "ALX-01",
                Address = "Stanley, Alexandria",
                PhoneNumber = "033333333",
                ManagerId = 2
            }
                    );
        }
    }
}
