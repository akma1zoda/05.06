using Infrastructure.Results;

namespace Infrastructure.DTOs;

public class GetClientFilterDto : PagedRequest
{
    public string? FirstName { get; set; }
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";

}
