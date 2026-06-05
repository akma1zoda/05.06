using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Account
{
    public Guid Id { get; set; }

    [Required]
    public Guid ClientId { get; set; }

    [Required]
    [MaxLength(20)]
    public string AccountNumber { get; set; } = "";

    [Required]
    public decimal Balance { get; set; } = 0;

    [MaxLength(3)]
    public string Currency { get; set; } = "USD";

    public int Type { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Client Client { get; set; } = null!;
    public ICollection<Transaction> OutgoingTransactions { get; set; } = null!;
    public ICollection<Transaction> IncomingTransactions { get; set; } = null!;
}
