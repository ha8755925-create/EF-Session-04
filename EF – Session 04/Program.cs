using System.Text;
using Microsoft.EntityFrameworkCore;
using NationalBank.Data;
using NationalBank.Enums;
using NationalBank.Helpers;
using NationalBank.Models;

namespace NationalBank;
public class Program
{
    private static readonly BankContext _context = new BankContext();


    #region Part 03: Interactive Menu Loop
    //public static void Main()
    //{
    //    Console.OutputEncoding = Encoding.UTF8;    

    //    while (true)
    //    {
    //        ShowMenu();
    //        var choice = Console.ReadLine()?.Trim();

    //        try
    //        {
    //            switch (choice)
    //            {
    //                case "1": AddCustomer(); break;
    //                case "2": OpenAccount(); break;
    //                case "3": UpdateAccountStatus(); break;
    //                case "4": RemoveAccount(); break;
    //                case "5": ListCustomers(); break;

    //                case "0":                                   
    //                    ConsoleHelper.Info("Closing connection... Goodbye!");
    //                    _context.Dispose();                     
    //                    return;

    //                default:
    //                    ConsoleHelper.Error("  Invalid choice. Please pick a number from the menu.");
    //                    break;
    //            }
    //        }
    //        catch (DbUpdateException ex)
    //        {
    //            ConsoleHelper.Error($"  Database error: {ex.InnerException?.Message ?? ex.Message}");
    //        }
    //        catch (Exception ex)
    //        {
    //            ConsoleHelper.Error($"  Unexpected error: {ex.Message}");
    //        }

    //        ConsoleHelper.Pause();      
    //    }
    //}

    //private static void ShowMenu()
    //{
    //    Console.Clear();
    //    Console.WriteLine("========================================");
    //    Console.WriteLine("    National Bank — Management");
    //    Console.WriteLine("========================================");
    //    Console.WriteLine("  1) Add a new Customer");
    //    Console.WriteLine("  2) Open a new Account for a Customer");
    //    Console.WriteLine("  3) Update Account Status (Active / Closed)");
    //    Console.WriteLine("  4) Remove an Account from a Customer");
    //    Console.WriteLine("  5) List all Customers (with accounts)");
    //    Console.WriteLine("  0) Exit");
    //    Console.WriteLine("----------------------------------------");
    //    Console.Write("  Enter choice: ");
    //}

    #endregion

    #region Option 1: Add a new Customer

    //private static void AddCustomer()
    //{
    //    Console.WriteLine("\n Add New Customer ");

    //    var fullName = ConsoleHelper.ReadString("Full Name");
    //    var nationalId = ConsoleHelper.ReadDigits("National ID", 10, 14);

    //    if (_context.Customers.Any(c => c.NationalId == nationalId))
    //    {
    //        ConsoleHelper.Error("  A customer with this National ID already exists.");
    //        return;
    //    }

    //    var dob = ConsoleHelper.ReadDate("Date of Birth");
    //    var email = ConsoleHelper.ReadEmail("Email");
    //    var phone = ConsoleHelper.ReadPhone("Phone");
    //    var address = ConsoleHelper.ReadString("Address", 200);
    //    var type = ConsoleHelper.ReadEnum<CustomerType>("Customer Type");

    //    var customer = new Customer
    //    {
    //        FullName = fullName,
    //        NationalId = nationalId,
    //        DateOfBirth = dob,
    //        Email = email,
    //        PhoneNumber = phone,
    //        Address = address,
    //        CustomerType = type
    //    };

    //    _context.Customers.Add(customer);
    //    _context.SaveChanges();

    //    ConsoleHelper.Success($"\nCustomer created successfully. CustomerId = {customer.Id}");
    //}

    #endregion

    #region Option 2: Open a new Account for a Customer
    //private static void OpenAccount()
    //{
    //    Console.WriteLine("\n--- Open New Account ---");

    //    var accountNumber = ConsoleHelper.ReadString("Account Number", 20);
    //    var accountType = ConsoleHelper.ReadEnum<AccountType>("Account Type");
    //    var branchCode = ConsoleHelper.ReadString("Branch Code", 10).ToUpper();
    //    var customerId = ConsoleHelper.ReadInt("Customer Id");
    //    var ownership = ConsoleHelper.ReadEnum<OwnershipType>("Ownership Role");

    //    ConsoleHelper.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

    //    if (!_context.Branches.Any(b => b.Code == branchCode))
    //    {
    //        ConsoleHelper.Error($"  Branch '{branchCode}' does not exist.");
    //        return;
    //    }
    //    if (!_context.Customers.Any(c => c.Id == customerId))
    //    {
    //        ConsoleHelper.Error($"  Customer #{customerId} does not exist.");
    //        return;
    //    }
    //    if (_context.Accounts.Any(a => a.AccountNumber == accountNumber))
    //    {
    //        ConsoleHelper.Error($"  Account '{accountNumber}' already exists.");
    //        return;
    //    }

    //    var account = new Account
    //    {
    //        AccountNumber = accountNumber,
    //        AccountType = accountType,
    //        BranchCode = branchCode,
    //        CurrentBalance = 0,
    //        OpeningDate = DateTime.Now
    //    };

    //    account.CustomerAccounts.Add(new CustomerAccount
    //    {
    //        CustomerId = customerId,
    //        OwnershipType = ownership,
    //        OwnershipStartDate = DateTime.Now,
    //        AccountStatus = AccountStatus.Active
    //    });

    //    _context.Accounts.Add(account);
    //    _context.SaveChanges();

    //    ConsoleHelper.Success($"Account '{accountNumber}' created and linked to customer {customerId} as {ownership} owner.");
    //}

    #endregion

    #region Option 3: Update Account Status

    //private static void UpdateAccountStatus()
    //{
    //    Console.WriteLine("\n Update Account Status ");

    //    var accountNumber = ConsoleHelper.ReadString("Account Number", 20);
    //    var customerId = ConsoleHelper.ReadInt("Customer Id");

    //    var link = _context.CustomerAccounts
    //        .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

    //    if (link is null)
    //    {
    //        ConsoleHelper.Error("  No account found for this customer with that account number.");
    //        return;
    //    }

    //    var newStatus = ConsoleHelper.ReadEnum<AccountStatus>("New Status");

    //    if (link.AccountStatus == newStatus)
    //    {
    //        ConsoleHelper.Info($"Status is already {newStatus}. Nothing changed.");
    //        return;
    //    }

    //    link.AccountStatus = newStatus;     
    //    _context.SaveChanges();

    //    ConsoleHelper.Success($"Status updated to {newStatus}.");
    //}

    #endregion

    #region Option 4: Remove an Account from a Customer (Eager Loading)

    //private static void RemoveAccount()
    //{
    //    Console.WriteLine("\n Remove Account From Customer ");

    //    var accountNumber = ConsoleHelper.ReadString("Account Number", 20);
    //    var customerId = ConsoleHelper.ReadInt("Customer Id");

        
    //    var link = _context.CustomerAccounts
    //        .Include(ca => ca.Account)
    //            .ThenInclude(a => a.CustomerAccounts)       
    //        .Include(ca => ca.Account)
    //            .ThenInclude(a => a.Transactions)           
    //        .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

    //    if (link is null)
    //    {
    //        ConsoleHelper.Error("  No account found for this customer with that account number.");
    //        return;
    //    }

    //    var account = link.Account;
    //    var hasOtherOwners = account.CustomerAccounts.Any(ca => ca.CustomerId != customerId);

    //    _context.CustomerAccounts.Remove(link);            
    //    var removedAccount = false;
    //    var keptBecauseTransactions = false;

    //    if (!hasOtherOwners)                               
    //    {
    //        if (account.Transactions.Count > 0)
    //            keptBecauseTransactions = true;             
    //        else
    //        {
    //            _context.Accounts.Remove(account);
    //            removedAccount = true;
    //        }
    //    }

    //    _context.SaveChanges();

    //    ConsoleHelper.Success("  Ownership link deleted.");
    //    if (removedAccount)
    //        ConsoleHelper.Info($"      That was the last owner — account '{accountNumber}' was also removed.");
    //    else if (keptBecauseTransactions)
    //        ConsoleHelper.Info($"      That was the last owner, but account '{accountNumber}' has transactions so it was kept.");
    //}

    #endregion

    #region Option 5: List all Customers (with accounts) (Eager Loading)

    //private static void ListCustomers()
    //{
    //    Console.WriteLine("\n--- All Customers ---\n");

        
    //    var customers = _context.Customers
    //        .Include(c => c.CustomerAccounts)           
    //            .ThenInclude(ca => ca.Account)          
    //                .ThenInclude(a => a.Branch)         
    //        .AsNoTracking()                            
    //        .OrderBy(c => c.Id)
    //        .ToList();

    //    if (customers.Count == 0)
    //    {
    //        ConsoleHelper.Info("  (no customers yet)");
    //        return;
    //    }

    //    foreach (var c in customers)
    //    {
    //        Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

    //        if (c.CustomerAccounts.Count == 0)
    //        {
    //            Console.WriteLine("      (no accounts)");
    //            continue;
    //        }

    //        foreach (var ca in c.CustomerAccounts)
    //        {
    //            var a = ca.Account;
    //            Console.WriteLine(
    //                $"      {a.AccountNumber,-10} {a.AccountType,-9} " +
    //                $"Balance: {a.CurrentBalance,12:N2}   " +
    //                $"{ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {a.Branch.Name}");
    //        }
    //    }
    //}

    #endregion
}

