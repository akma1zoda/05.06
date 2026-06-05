using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interface;
using Infrastructure.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class Transactionervice : ITransactionervice
{
    private readonly AppDbContext _context;
    private readonly ILogger<Transactionervice> _logger;

    public Transactionervice(AppDbContext context, ILogger<Transactionervice> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetTransactionDto>> CreateAsync(CreateTransactionDto dto)
    {
       throw new NotImplementedException();
    }

    public async Task<Result<List<GetTransactionDto>>> GetAllAsync()
    {
        try
        {
            var transaction = await _context.Transaction
                .Select(t => new GetTransactionDto
                {
                    Id = t.Id,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Amount = t.Amount,
                    Fee = t.Fee,
                    Status = t.Status,
                    Description = t.Description,
                    Timestamp = t.Timestamp
                }).ToListAsync();

            return Result<List<GetTransactionDto>>.Ok(transaction);
        }
        catch (Exception)
        {
            _logger.LogError("An error while getting transaction.");
            return Result<List<GetTransactionDto>>.Fail("An error while getting transaction");
        }
    }

    public async Task<Result<GetTransactionDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var transaction = await _context.Transaction
                .Where(t => t.Id == id)
                .Select(t => new GetTransactionDto
                {
                    Id = t.Id,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Amount = t.Amount,
                    Fee = t.Fee,
                    Status = t.Status,
                    Description = t.Description,
                    Timestamp = t.Timestamp
                }).FirstOrDefaultAsync();

            if (transaction == null)
            {
                _logger.LogWarning("Transaction not found.");
                return Result<GetTransactionDto>.Fail("Transaction not found", ErrorType.NotFound);
            }

            return Result<GetTransactionDto>.Ok(transaction);
        }
        catch (Exception)
        {
            _logger.LogError("An error while getting transaction.");
            return Result<GetTransactionDto>.Fail("An error while getting transaction", ErrorType.Unknown);
        }
    }

    public async Task<Result<List<GetTransactionDto>>> GetByAccountIdAsync(Guid accountId)
    {
        try
        {
            var accountCheck = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == accountId);
            if (accountCheck == null)
            {
                _logger.LogWarning("Account not found.");
                return Result<List<GetTransactionDto>>.Fail("Account not found", ErrorType.NotFound);
            }

            var transaction = await _context.Transaction
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .Select(t => new GetTransactionDto
                {
                    Id = t.Id,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Amount = t.Amount,
                    Fee = t.Fee,
                    Status = t.Status,
                    Description = t.Description,
                    Timestamp = t.Timestamp
                }).ToListAsync();

            return Result<List<GetTransactionDto>>.Ok(transaction);
        }
        catch (Exception)
        {
            _logger.LogError("An error while getting transaction by account.");
            return Result<List<GetTransactionDto>>.Fail("An error while getting transaction by account", ErrorType.Unknown);
        }
    }
}