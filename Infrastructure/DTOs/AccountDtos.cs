namespace Infrastructure.DTOs;

public class CreateAccountDto
{
    public Guid ClientId { get; set; }
    public string AccountNumber { get; set; } = "";
    public string Currency { get; set; } = "USD";
    public int Type { get; set; } = 0;
}

public class GetAccountDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string AccountNumber { get; set; } = "";
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "";
    public int Type { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
