using Infrastructure.DTOs;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountController : BaseController
{
    private readonly IAccountService _account;

    public AccountController(IAccountService account)
    {
        _account = account;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var res = await _account.CreateAsync(dto);

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var res = await _account.GetAllAsync();

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var res = await _account.GetByIdAsync(id);

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet("client/{clientId}")]
    public async Task<IActionResult> GetByClientId(Guid clientId)
    {
        var res = await _account.GetByClientIdAsync(clientId);

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpPut("{id}/close")]
    public async Task<IActionResult> Close(Guid id)
    {
        var res = await _account.UpadteAsync(id);
        
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }
}