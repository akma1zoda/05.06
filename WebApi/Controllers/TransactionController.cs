using Infrastructure.DTOs;
using Infrastructure.Interface;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api")]
public class TransactionController : BaseController
{
    private readonly ITransactionervice _transaction;

    public TransactionController(ITransactionervice transaction)
    {
        _transaction = transaction;
    }

    [HttpPost("transfers")]
    public async Task<IActionResult> Transfer([FromBody] CreateTransactionDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var res = await _transaction.CreateAsync(dto);
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetAll()
    {
        var res = await _transaction.GetAllAsync();
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet("transactions/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var res = await _transaction.GetByIdAsync(id);
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet("transactions/account/{accountId}")]
    public async Task<IActionResult> GetByAccountId(Guid accountId)
    {
        var res = await _transaction.GetByAccountIdAsync(accountId);
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }
}