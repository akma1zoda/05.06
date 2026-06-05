using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Client
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = "";

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = "";

    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = "";

    [Required]
    [MaxLength(500)]
    public string PasswordHash { get; set; } = "";

    [Required]
    public DateTime BirthDate { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Account> Accounts { get; set; } = null!;
}
