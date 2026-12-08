using System.ComponentModel.DataAnnotations;
using NationalBank.Enums;

namespace NationalBank.Models;

public class Account
{
    [Key, MaxLength(20)]
    public string AccountNumber { get; set; } = string.Empty;

    public AccountType AccountType { get; set; }

    public decimal CurrentBalance { get; set; }

    public DateTime OpeningDate { get; set; }

    // FK -> Branch
    [Required, MaxLength(10)]
    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
