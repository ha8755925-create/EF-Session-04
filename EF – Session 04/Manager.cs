using System.ComponentModel.DataAnnotations;

namespace NationalBank.Models;

public class Manager
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime HireDate { get; set; }

    // Foreign Key + Navigation
    [Required, MaxLength(10)]
    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;
}
