using Infrastructure.DTOs;
using Infrastructure.Results;

namespace Infrastructure.Interface;

public interface IClientService
{
    Task<PagedResult<GetClientDto>> GetAllAsync(GetClientFilterDto dto);
    Task<Result<GetClientDto>> GetByIdAsync(Guid id);
    Task<Result<GetClientDto>> CreateAsync(CreateClientDto dto);
    Task<Result<GetClientDto>> UpdateAsync(Guid id, UpdateClientDto dto);
    Task<Result<bool>> DeleteAsync(Guid id);
    Task<Result<List<GetClientDto>>> GetActiveClientsDto();
}
