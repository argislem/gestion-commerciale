using GestionCommerciale.API.DTOs;
using GestionCommerciale.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    // GET api/clients
    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> GetAll()
    {
        var clients = await _clientService.GetAllAsync();
        return Ok(clients);
    }

    // GET api/clients/id
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        var client = await _clientService.GetByIdAsync(id);

        if (client is null)
            return NotFound($"Client avec l'id {id} introuvable.");

        return Ok(client);
    }

    // POST api/clients
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(ClientDto dto)
    {
        var created = await _clientService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/clients/id
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ClientDto dto)
    {
        var updated = await _clientService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound($"Client avec l'id {id} introuvable.");

        return NoContent();
    }

    // DELETE api/clients/id
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _clientService.DeleteAsync(id);

        if (!deleted)
            return NotFound($"Client avec l'id {id} introuvable.");

        return NoContent();
    }
}