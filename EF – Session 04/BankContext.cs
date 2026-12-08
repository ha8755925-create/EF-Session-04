using Microsoft.EntityFrameworkCore;
using NationalBank.Enums;
using NationalBank.Models;

namespace NationalBank.Data;
public class BankContext : DbContext
{
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(
            "Server=.;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder mb)
    {
        //  Branch 1 --- 1 Manager 
        mb.Entity<Manager>()
            .HasOne(m => m.Branch)
            .WithOne(b => b.Manager)
            .HasForeignKey<Manager>(m => m.BranchCode)
            .OnDelete(DeleteBehavior.Restrict);

        //  Branch 1 --- M Account 
        mb.Entity<Account>()
            .HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchCode)
            .OnDelete(DeleteBehavior.Restrict);

        //  Account 1 --- M Transaction 
        mb.Entity<Transaction>()
            .HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountNumber)
            .OnDelete(DeleteBehavior.Restrict);

        //  Customer M --- M Account (CustomerAccount) 
        mb.Entity<CustomerAccount>(e =>
        {
            e.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

            e.HasOne(ca => ca.Customer)
             .WithMany(c => c.CustomerAccounts)
             .HasForeignKey(ca => ca.CustomerId);

            e.HasOne(ca => ca.Account)
             .WithMany(a => a.CustomerAccounts)
             .HasForeignKey(ca => ca.AccountNumber);

            e.Property(ca => ca.OwnershipType).HasConversion<string>().HasMaxLength(20);
            e.Property(ca => ca.AccountStatus).HasConversion<string>().HasMaxLength(20);
        });

        //  Property configuration 
        mb.Entity<Customer>(e =>
        {
            e.HasIndex(c => c.NationalId).IsUnique();
            e.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);
        });

        mb.Entity<Account>(e =>
        {
            e.Property(a => a.CurrentBalance).HasPrecision(18, 2);
            e.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
        });

        mb.Entity<Transaction>(e =>
        {
            e.Property(t => t.Amount).HasPrecision(18, 2);
            e.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20);
        });

        //  Seeding 

        // 1) Branches
        mb.Entity<Branch>().HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "10 Tahrir Square, Cairo", PhoneNumber = "0225550101" },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "25 Corniche Road, Alexandria", PhoneNumber = "0335550202" },
            new Branch { Code = "GIZ-01", Name = "Giza Branch", Address = "5 Pyramids Street, Giza", PhoneNumber = "0235550303" });

        // 2) Managers
        mb.Entity<Manager>().HasData(
            new Manager { Id = 1, FullName = "Omar Hassan", Email = "omar.hassan@nationalbank.com", PhoneNumber = "01011111111", HireDate = new DateTime(2018, 3, 1), BranchCode = "CAI-01" },
            new Manager { Id = 2, FullName = "Salma Adel", Email = "salma.adel@nationalbank.com", PhoneNumber = "01022222222", HireDate = new DateTime(2019, 7, 15), BranchCode = "ALX-01" },
            new Manager { Id = 3, FullName = "Khaled Samir", Email = "khaled.samir@nationalbank.com", PhoneNumber = "01033333333", HireDate = new DateTime(2020, 1, 10), BranchCode = "GIZ-01" });

        // 3) Customers 
        mb.Entity<Customer>().HasData(
            new Customer
            {
                Id = 1,
                FullName = "Ahmed Ali",
                NationalId = "29001011234567",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "ahmed.ali@mail.com",
                PhoneNumber = "01012345678",
                Address = "12 Nasr City, Cairo",
                CustomerType = CustomerType.Individual
            },
            new Customer
            {
                Id = 2,
                FullName = "Nile Trading LLC",
                NationalId = "30001019876543",
                DateOfBirth = new DateTime(2000, 1, 1),
                Email = "info@niletrading.com",
                PhoneNumber = "01098765432",
                Address = "8 Corniche, Alexandria",
                CustomerType = CustomerType.Business
            });

        // 4) Accounts
        mb.Entity<Account>().HasData(
            new Account
            {
                AccountNumber = "2001-CUR",
                AccountType = AccountType.Current,
                CurrentBalance = 15400m,
                OpeningDate = new DateTime(2022, 5, 1),
                BranchCode = "CAI-01"
            },
            new Account
            {
                AccountNumber = "3000-BUS",
                AccountType = AccountType.Business,
                CurrentBalance = 120000m,
                OpeningDate = new DateTime(2021, 9, 1),
                BranchCode = "ALX-01"
            });

        // 5) CustomerAccounts 
        mb.Entity<CustomerAccount>().HasData(
            new CustomerAccount
            {
                CustomerId = 1,
                AccountNumber = "2001-CUR",
                OwnershipType = OwnershipType.Primary,
                OwnershipStartDate = new DateTime(2022, 5, 1),
                AccountStatus = AccountStatus.Active
            },
            new CustomerAccount
            {
                CustomerId = 2,
                AccountNumber = "3000-BUS",
                OwnershipType = OwnershipType.Primary,
                OwnershipStartDate = new DateTime(2021, 9, 1),
                AccountStatus = AccountStatus.Active
            });
    }
}
