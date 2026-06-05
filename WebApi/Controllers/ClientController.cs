using Infrastructure.DTOs;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientController : BaseController
{
    private readonly IClientService _client;

    public ClientController(IClientService client)
    {
        _client = client;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var res = await _client.CreateAsync(dto);

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery]GetClientFilterDto dto)
    {
        var res = await _client.GetAllAsync(dto);

        return Ok(res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var res = await _client.GetByIdAsync(id);

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClientDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var res = await _client.UpdateAsync(id, dto);

        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var res = await _client.DeleteAsync(id);
        
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);
    }

    [HttpGet("active-clients")]
    public async Task<IActionResult> GetActiveClientAsync()
    {

        var res = await _client.GetActiveClientsDto();
        return res.IsSuccess ? Ok(res.Data) : HandleError(res);

    }
}