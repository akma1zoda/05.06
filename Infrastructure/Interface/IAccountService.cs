using Infrastructure.DTOs;
using Infrastructure.Results;

namespace Infrastructure.Interface;

public interface IAccountService
{
    Task<Result<List<GetAccountDto>>> GetAllAsync();
    Task<Result<GetAccountDto>> GetByIdAsync(Guid id);
    Task<Result<List<GetAccountDto>>> GetByClientIdAsync(Guid clientId);
    Task<Result<GetAccountDto>> CreateAsync(CreateAccountDto dto);
    Task<Result<bool>> UpadteAsync(Guid id);
}
