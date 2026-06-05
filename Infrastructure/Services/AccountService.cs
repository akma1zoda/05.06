using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interface;
using Infrastructure.Results;
using Microsoft.Extensions.Logging;
using Domain.Entities;

namespace Infrastructure.Services;

public class AccountService : IAccountService
{
    private readonly AppDbContext _context;
    private readonly ILogger<AccountService> _logger;
    public AccountService(AppDbContext context, ILogger<AccountService> logger)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<Result<bool>> UpadteAsync(Guid id)
    {
        try
        {
            var acc = await _context.Accounts.FindAsync(id);
            if (acc == null)
            {
                _logger.LogWarning("Not found");
                return Result<bool>.Fail("Not found", ErrorType.NotFound);
            }
            acc.IsActive = false;
            acc.Balance = 0;

            await _context.SaveChangesAsync();
            return Result<bool>.Ok(true);
        }
        catch (System.Exception)
        {
            _logger.LogError("An error while updating account");
            return Result<bool>.Fail("An error while updating account");
        }
    }

    public async Task<Result<GetAccountDto>> CreateAsync(CreateAccountDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.AccountNumber))
            {
                _logger.LogWarning("Account number is required.");
                return Result<GetAccountDto>.Fail("Account number is required", ErrorType.Validation);
            }

            if (dto.AccountNumber.Length > 20)
            {
                _logger.LogWarning("Account number must not exceed 20 characters.");
                return Result<GetAccountDto>.Fail("Account number must not exceed 20 characters", ErrorType.Validation);
            }

            if (string.IsNullOrWhiteSpace(dto.Currency))
            {
                _logger.LogWarning("Currency is required.");
                return Result<GetAccountDto>.Fail("Currency is required", ErrorType.Validation);
            }

            if (dto.Type < 0 || dto.Type > 2)
            {
                _logger.LogWarning("Type must be 0, 1 or 2.");
                return Result<GetAccountDto>.Fail("Type must be 0, 1 or 2", ErrorType.Validation);
            }

            var clientCheck = await _context.Clients.FirstOrDefaultAsync(x => x.Id == dto.ClientId);
            if (clientCheck == null)
            {
                _logger.LogWarning("Client not found.");
                return Result<GetAccountDto>.Fail("Client not found", ErrorType.NotFound);
            }

            if (!clientCheck.IsActive)
            {
                _logger.LogWarning("Client is not active.");
                return Result<GetAccountDto>.Fail("Client is not active", ErrorType.Validation);
            }

            var accountCheck = await _context.Accounts.FirstOrDefaultAsync(x => x.AccountNumber == dto.AccountNumber);
            if (accountCheck != null)
            {
                _logger.LogWarning("Account number already exists.");
                return Result<GetAccountDto>.Fail("Account number already exists", ErrorType.Conflict);
            }
            var account = new Account
            {
                ClientId = dto.ClientId,
                AccountNumber = dto.AccountNumber,
                Currency = dto.Currency,
                Type = dto.Type
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return Result<GetAccountDto>.Ok(new GetAccountDto
            {
                Id = account.Id,
                ClientId = account.ClientId,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                Currency = account.Currency,
                Type = account.Type,
                IsActive = account.IsActive,
                CreatedAt = account.CreatedAt
            });

        }
        catch (System.Exception)
        {
            _logger.LogError("An eror while creating account");
            return Result<GetAccountDto>.Fail("An error while creating account");
        }
    }

    public async Task<Result<List<GetAccountDto>>> GetAllAsync()
    {
        try
        {
            var acc = await _context.Accounts
                .Select(a => new GetAccountDto
                {
                    Id = a.Id,
                    AccountNumber = a.AccountNumber,
                    Balance = a.Balance,
                    ClientId = a.ClientId,
                    CreatedAt = a.CreatedAt,
                    IsActive = a.IsActive,
                    Type = a.Type,
                    Currency = a.Currency
                }).ToListAsync();

            return Result<List<GetAccountDto>>.Ok(acc);
        }
        catch (System.Exception)
        {
            _logger.LogError("An eror while getting account");
            return Result<List<GetAccountDto>>.Fail("An error while getting account");
        }
    }

    public async Task<Result<List<GetAccountDto>>> GetByClientIdAsync(Guid clientId)
    {
        try
        {
            var clientCheck = await _context.Clients.FirstOrDefaultAsync(x => x.Id == clientId);
            if (clientCheck == null)
            {
                _logger.LogWarning("Client not found.");
                return Result<List<GetAccountDto>>.Fail("Client not found", ErrorType.NotFound);
            }
            var acc = await _context.Accounts
                .Where(a => a.ClientId == clientId)
                .Select(a => new GetAccountDto
                {
                    Id = a.Id,
                    AccountNumber = a.AccountNumber,
                    Balance = a.Balance,
                    ClientId = a.ClientId,
                    CreatedAt = a.CreatedAt,
                    Currency = a.Currency,
                    IsActive = a.IsActive,
                    Type = a.Type
                }).ToListAsync();

            return Result<List<GetAccountDto>>.Ok(acc);
        }
        catch (System.Exception)
        {
            _logger.LogError("An error while getting with clientId");
            return Result<List<GetAccountDto>>.Fail("An error while getting with clientId");
        }
    }

    public async Task<Result<GetAccountDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var acc = await _context.Accounts
                .Where(a => a.Id == id)
                .Select(a => new GetAccountDto
                {
                    Id = a.Id,
                    AccountNumber = a.AccountNumber,
                    Balance = a.Balance,
                    ClientId = a.ClientId,
                    CreatedAt = a.CreatedAt,
                    Currency = a.Currency,
                    IsActive = a.IsActive,
                    Type = a.Type
                }).FirstOrDefaultAsync();

            if (acc == null)
            {
                _logger.LogWarning("Account not found.");
                return Result<GetAccountDto>.Fail("Account not found", ErrorType.NotFound);
            }
            
            return Result<GetAccountDto>.Ok(acc);
        }
        catch (System.Exception)
        {
            _logger.LogError("An error while getting with id");
            return Result<GetAccountDto>.Fail("An error while getting with id");
        }
    }

}
