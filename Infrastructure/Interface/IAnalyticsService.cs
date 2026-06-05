using Infrastructure.DTOs;
using Infrastructure.Results;

namespace Infrastructure.Interface;

public interface IAnalyticsService
{
    Task<Result<List<GetClientDto>>> GetActiveClientsAsync();
     Task<Result<List<GetAccountDto>>> GetClientAccountsByEmailAsync(string email);
    Task<Result<List<GetTransactionDto>>> GetAccountTransfersAsync(Guid accountId);
    Task<Result<decimal>> GetClientBalanceAsync(string email);
    Task<Result<List<GetAccountDto>>> GetLowBalanceAccountsAsync(decimal threshold);
    Task<Result<List<AccountWithOwnerDto>>> GetAccountsWithOwnersAsync();
    Task<Result<GetClientDto>> GetRichestClientAsync();
    Task<Result<List<TopOutgoingAccountDto>>> GetTopOutgoingAccountsAsync(int limit);
    Task<Result<List<ClientStatsDto>>> GetClientStatsAsync();
    Task<Result<List<GetAccountDto>>> GetHighOutgoingAccountsAsync(decimal amount);
    Task<Result<decimal>> GetTotalFeesAsync();
    Task<Result<decimal>> GetAverageTransferAsync();
    Task<Result<List<GetClientDto>>> GetSelfTransferClientsAsync();
    Task<Result<BusiestDayDto>> GetBusiestDayAsync();
    Task<Result<List<GetAccountDto>>> GetDepositOnlyAccountsAsync();
}
