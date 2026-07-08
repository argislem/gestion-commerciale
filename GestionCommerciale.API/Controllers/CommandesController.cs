using GestionCommerciale.API.DTOs;
using GestionCommerciale.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.API.Controllers;

[ApiController]
[Route("api/orders")]
public class CommandesController : ControllerBase
{
    private readonly ICommandeService _commandeService;

    public CommandesController(ICommandeService commandeService)
    {
        _commandeService = commandeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CommandeDto>>> GetAll()
        => Ok(await _commandeService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<CommandeDto>> GetById(int id)
    {
        var commande = await _commandeService.GetByIdAsync(id);
        if (commande is null) return NotFound($"Commande avec l'id {id} introuvable.");
        return Ok(commande);
    }

    [HttpPost]
    public async Task<ActionResult<CommandeDto>> Create(CommandeDto dto)
    {
        var (success, erreur, resultat) = await _commandeService.CreateAsync(dto);
        if (!success) return BadRequest(erreur);
        return CreatedAtAction(nameof(GetById), new { id = resultat!.Id }, resultat);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CommandeDto dto)
    {
        var (success, erreur) = await _commandeService.UpdateAsync(id, dto);
        if (!success) return BadRequest(erreur);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _commandeService.DeleteAsync(id);
        if (!deleted) return NotFound($"Commande avec l'id {id} introuvable.");
        return NoContent();
    }

    [HttpPost("{id}/validate")]
    public async Task<ActionResult<CommandeDto>> Validate(int id)
    {
        var (success, erreur, resultat) = await _commandeService.ValidateAsync(id);
        if (!success) return BadRequest(erreur);
        return Ok(resultat);
    }
}