using GestionCommerciale.API.Data;
using GestionCommerciale.API.DTOs;
using GestionCommerciale.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCommerciale.API.Services;

public class CommandeService : ICommandeService
{
    private const decimal TAUX_TVA = 0.19m;
    private readonly AppDbContext _context;

    public CommandeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CommandeDto>> GetAllAsync()
    {
        var commandes = await _context.Commandes
            .Include(c => c.Client)
            .Include(c => c.LigneCommandes)
                .ThenInclude(l => l.Produit)
            .ToListAsync();

        return commandes.Select(MapToDto).ToList();
    }

    public async Task<CommandeDto?> GetByIdAsync(int id)
    {
        var commande = await _context.Commandes
            .Include(c => c.Client)
            .Include(c => c.LigneCommandes)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == id);

        return commande is null ? null : MapToDto(commande);
    }

    public async Task<(bool Success, string? Erreur, CommandeDto? Resultat)> CreateAsync(CommandeDto dto)
    {
        // Règle : impossible de créer une commande sans client
        var client = await _context.Clients.FindAsync(dto.ClientId);
        if (client is null)
            return (false, "Client invalide : impossible de créer une commande sans client.", null);

        if (dto.Lignes is null || dto.Lignes.Count == 0)
            return (false, "La commande doit contenir au moins un produit.", null);

        var commande = new Commande
        {
            ClientId = dto.ClientId,
            NumeroCommande = $"CMD-{DateTime.Now:yyyyMMddHHmmss}",
            DateCommande = DateTime.Now,
            Statut = "Brouillon"
        };

        foreach (var ligneDto in dto.Lignes)
        {
            // Règle : quantité doit être > 0
            if (ligneDto.Quantite <= 0)
                return (false, "La quantité d'une ligne doit être supérieure à zéro.", null);

            var produit = await _context.Produits.FindAsync(ligneDto.ProduitId);
            if (produit is null)
                return (false, $"Produit avec l'id {ligneDto.ProduitId} introuvable.", null);

            // Règle : quantité ne doit pas dépasser le stock disponible
            if (ligneDto.Quantite > produit.Stock)
                return (false, $"Stock insuffisant pour '{produit.Nom}' (disponible : {produit.Stock}).", null);

            commande.LigneCommandes.Add(new LigneCommande
            {
                ProduitId = produit.Id,
                Quantite = ligneDto.Quantite,
                PrixUnitaire = produit.PrixHT,
                TotalLigne = ligneDto.Quantite * produit.PrixHT
            });
        }

        commande.TotalHT = commande.LigneCommandes.Sum(l => l.TotalLigne);
        commande.TotalTTC = Math.Round(commande.TotalHT * (1 + TAUX_TVA), 2);

        _context.Commandes.Add(commande);
        await _context.SaveChangesAsync();

        var commandeComplete = await GetByIdAsync(commande.Id);
        return (true, null, commandeComplete);
    }

    public async Task<(bool Success, string? Erreur)> UpdateAsync(int id, CommandeDto dto)
    {
        var commande = await _context.Commandes
            .Include(c => c.LigneCommandes)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (commande is null) return (false, "Commande introuvable.");

        if (commande.Statut == "Validée")
            return (false, "Impossible de modifier une commande déjà validée.");

        var client = await _context.Clients.FindAsync(dto.ClientId);
        if (client is null) return (false, "Client invalide.");

        commande.ClientId = dto.ClientId;

        // On supprime les anciennes lignes et on reconstruit (plus simple pour ce mini projet)
        _context.LigneCommandes.RemoveRange(commande.LigneCommandes);
        commande.LigneCommandes.Clear();

        foreach (var ligneDto in dto.Lignes)
        {
            if (ligneDto.Quantite <= 0)
                return (false, "La quantité d'une ligne doit être supérieure à zéro.");

            var produit = await _context.Produits.FindAsync(ligneDto.ProduitId);
            if (produit is null)
                return (false, $"Produit avec l'id {ligneDto.ProduitId} introuvable.");

            if (ligneDto.Quantite > produit.Stock)
                return (false, $"Stock insuffisant pour '{produit.Nom}'.");

            commande.LigneCommandes.Add(new LigneCommande
            {
                ProduitId = produit.Id,
                Quantite = ligneDto.Quantite,
                PrixUnitaire = produit.PrixHT,
                TotalLigne = ligneDto.Quantite * produit.PrixHT
            });
        }

        commande.TotalHT = commande.LigneCommandes.Sum(l => l.TotalLigne);
        commande.TotalTTC = Math.Round(commande.TotalHT * (1 + TAUX_TVA), 2);

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var commande = await _context.Commandes.FindAsync(id);
        if (commande is null) return false;

        _context.Commandes.Remove(commande);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string? Erreur, CommandeDto? Resultat)> ValidateAsync(int id)
    {
        var commande = await _context.Commandes
            .Include(c => c.Client)
            .Include(c => c.LigneCommandes)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (commande is null) return (false, "Commande introuvable.", null);

        if (commande.Statut == "Validée")
            return (false, "Cette commande est déjà validée.", null);

        // Revérification du stock au moment de la validation (il a pu changer depuis la création)
        foreach (var ligne in commande.LigneCommandes)
        {
            if (ligne.Quantite > ligne.Produit.Stock)
                return (false, $"Stock insuffisant pour '{ligne.Produit.Nom}'.", null);
        }

        // Mise à jour du stock
        foreach (var ligne in commande.LigneCommandes)
        {
            ligne.Produit.Stock -= ligne.Quantite;
        }

        commande.Statut = "Validée";
        await _context.SaveChangesAsync();

        return (true, null, MapToDto(commande));
    }

    private static CommandeDto MapToDto(Commande c) => new()
    {
        Id = c.Id,
        NumeroCommande = c.NumeroCommande,
        DateCommande = c.DateCommande,
        Statut = c.Statut,
        ClientId = c.ClientId,
        ClientNom = c.Client is not null ? $"{c.Client.Prenom} {c.Client.Nom}" : "",
        TotalHT = c.TotalHT,
        TotalTTC = c.TotalTTC,
        Lignes = c.LigneCommandes.Select(l => new LigneCommandeDto
        {
            ProduitId = l.ProduitId,
            ProduitNom = l.Produit?.Nom ?? "",
            Quantite = l.Quantite,
            PrixUnitaire = l.PrixUnitaire,
            TotalLigne = l.TotalLigne
        }).ToList()
    };
}