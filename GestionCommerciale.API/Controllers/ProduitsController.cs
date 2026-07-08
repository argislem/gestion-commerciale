using GestionCommerciale.API.DTOs;
using GestionCommerciale.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProduitsController : ControllerBase
{
    private readonly IProduitService _produitService;

    public ProduitsController(IProduitService produitService)
    {
        _produitService = produitService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProduitDto>>> GetAll()
        => Ok(await _produitService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<ProduitDto>> GetById(int id)
    {
        var produit = await _produitService.GetByIdAsync(id);
        if (produit is null) return NotFound($"Produit avec l'id {id} introuvable.");
        return Ok(produit);
    }

    [HttpPost]
    public async Task<ActionResult<ProduitDto>> Create(ProduitDto dto)
    {
        var created = await _produitService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProduitDto dto)
    {
        var updated = await _produitService.UpdateAsync(id, dto);
        if (!updated) return NotFound($"Produit avec l'id {id} introuvable.");
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _produitService.DeleteAsync(id);
        if (!deleted) return NotFound($"Produit avec l'id {id} introuvable.");
        return NoContent();
    }
}