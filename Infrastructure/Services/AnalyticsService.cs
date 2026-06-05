using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interface;
using Infrastructure.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(AppDbContext context, ILogger<AnalyticsService> logger)
    {
        _context = context;
        _logger = logger;
    }
    public Task<Result<List<AccountWithOwnerDto>>> GetAccountsWithOwnersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<GetTransactionDto>>> GetAccountTransfersAsync(Guid accountId)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<List<GetClientDto>>> GetActiveClientsAsync()
    {
        var res = await _context.Clients
                .Where(c => c.IsActive == true)
                .Select(c => new GetClientDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsActive = c.IsActive,
                    BirthDate = c.BirthDate,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

        return Result<List<GetClientDto>>.Ok(res);
    }

    public Task<Result<decimal>> GetAverageTransferAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<BusiestDayDto>> GetBusiestDayAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Result<List<GetAccountDto>>> GetClientAccountsByEmailAsync(string email)
    {
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == email);
        if(client == null)
        {
            _logger.LogWarning("Client doesn't found");
            return Result<List<GetAccountDto>>.Fail("Client doesn't found",ErrorType.NotFound);
        }

        var acc = await _context.Accounts
            .Where(a => a.ClientId == client.Id)
            .Select(a => new GetAccountDto
            {
                Id = a.Id,
                AccountNumber = a.AccountNumber,
                Balance = a.Balance,
                CreatedAt = a.CreatedAt,
                IsActive = a.IsActive,
                ClientId = a.ClientId,
                Currency = a.Currency,
                Type = a.Type
            }).ToListAsync();

        return Result<List<GetAccountDto>>.Ok(acc);
    }

    public Task<Result<decimal>> GetClientBalanceAsync(string email)
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<ClientStatsDto>>> GetClientStatsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<GetAccountDto>>> GetDepositOnlyAccountsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<GetAccountDto>>> GetHighOutgoingAccountsAsync(decimal amount)
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<GetAccountDto>>> GetLowBalanceAccountsAsync(decimal threshold)
    {
        throw new NotImplementedException();
    }

    public Task<Result<GetClientDto>> GetRichestClientAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<GetClientDto>>> GetSelfTransferClientsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<TopOutgoingAccountDto>>> GetTopOutgoingAccountsAsync(int limit)
    {
        throw new NotImplementedException();
    }

    public Task<Result<decimal>> GetTotalFeesAsync()
    {
        throw new NotImplementedException();
    }

}
