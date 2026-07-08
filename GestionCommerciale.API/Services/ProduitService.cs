using GestionCommerciale.API.Data;
using GestionCommerciale.API.DTOs;
using GestionCommerciale.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCommerciale.API.Services;

public class ProduitService : IProduitService
{
    private readonly AppDbContext _context;

    public ProduitService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProduitDto>> GetAllAsync()
    {
        return await _context.Produits
            .Select(p => new ProduitDto
            {
                Id = p.Id,
                Reference = p.Reference,
                Nom = p.Nom,
                Description = p.Description,
                PrixHT = p.PrixHT,
                Stock = p.Stock,
                DateCreation = p.DateCreation
            })
            .ToListAsync();
    }

    public async Task<ProduitDto?> GetByIdAsync(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit is null) return null;

        return new ProduitDto
        {
            Id = produit.Id,
            Reference = produit.Reference,
            Nom = produit.Nom,
            Description = produit.Description,
            PrixHT = produit.PrixHT,
            Stock = produit.Stock,
            DateCreation = produit.DateCreation
        };
    }

    public async Task<ProduitDto> CreateAsync(ProduitDto dto)
    {
        var produit = new Produit
        {
            Reference = dto.Reference,
            Nom = dto.Nom,
            Description = dto.Description,
            PrixHT = dto.PrixHT,
            Stock = dto.Stock,
            DateCreation = DateTime.Now
        };

        _context.Produits.Add(produit);
        await _context.SaveChangesAsync();

        dto.Id = produit.Id;
        dto.DateCreation = produit.DateCreation;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, ProduitDto dto)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit is null) return false;

        produit.Reference = dto.Reference;
        produit.Nom = dto.Nom;
        produit.Description = dto.Description;
        produit.PrixHT = dto.PrixHT;
        produit.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit is null) return false;

        _context.Produits.Remove(produit);
        await _context.SaveChangesAsync();
        return true;
    }
}