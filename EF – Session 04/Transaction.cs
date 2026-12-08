using System.ComponentModel.DataAnnotations;
using NationalBank.Enums;

namespace NationalBank.Models;

public class Transaction
{
    [Key]
    public int TransactionNumber { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    [MaxLength(300)]
    public string? Note { get; set; }        
    [Required, MaxLength(20)]
    public string AccountNumber { get; set; } = string.Empty;
    public Account Account { get; set; } = null!;
}
