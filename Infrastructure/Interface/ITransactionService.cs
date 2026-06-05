using Infrastructure.DTOs;
using Infrastructure.Results;

namespace Infrastructure.Interface;

public interface ITransactionervice
{
    Task<Result<List<GetTransactionDto>>> GetAllAsync();
    Task<Result<GetTransactionDto>> GetByIdAsync(Guid id);
    Task<Result<List<GetTransactionDto>>> GetByAccountIdAsync(Guid accountId);
    Task<Result<GetTransactionDto>> CreateAsync(CreateTransactionDto dto);
}
