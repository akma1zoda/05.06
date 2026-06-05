namespace Infrastructure.DTOs;

public class AccountWithOwnerDto
{
    public string AccountNumber { get; set; } = "";
    public string OwnerFirstName { get; set; } = "";
    public string OwnerLastName { get; set; } = "";
    public decimal Balance { get; set; }
}

public class TopOutgoingAccountDto
{
    public string AccountNumber { get; set; } = "";
    public int OutgoingCount { get; set; }
}

public class ClientStatsDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int AccountCount { get; set; }
    public decimal TotalBalance { get; set; }
}

public class BusiestDayDto
{
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
}
