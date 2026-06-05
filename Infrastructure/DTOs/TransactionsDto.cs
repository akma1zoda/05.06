namespace Infrastructure.DTOs;

public class CreateTransactionDto
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

public class GetTransactionDto
{
    public Guid Id { get; set; }
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public int Status { get; set; }
    public string? Description { get; set; }
    public DateTime Timestamp { get; set; }
}
