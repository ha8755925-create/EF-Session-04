using System.ComponentModel.DataAnnotations;
using NationalBank.Enums;

namespace NationalBank.Models;

public class Customer
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Address { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
}
