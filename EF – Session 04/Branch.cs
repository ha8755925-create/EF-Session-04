using Microsoft.Identity.Client.NativeInterop;
using System.ComponentModel.DataAnnotations;

namespace NationalBank.Models;

public class Branch
{
    [Key, MaxLength(10)]
    public string Code { get; set; } = string.Empty;       // مثال: CAI-01

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    // Navigation: Branch 1 --- 1 Manager
    public Manager? Manager { get; set; }

    // Navigation: Branch 1 --- M Accounts
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
