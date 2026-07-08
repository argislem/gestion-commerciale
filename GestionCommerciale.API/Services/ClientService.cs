using GestionCommerciale.API.Data;
using GestionCommerciale.API.DTOs;
using GestionCommerciale.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCommerciale.API.Services;

public class ClientService : IClientService
{
    private readonly AppDbContext _context;

    public ClientService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClientDto>> GetAllAsync()
    {
        return await _context.Clients
            .Select(c => new ClientDto
            {
                Id = c.Id,
                Nom = c.Nom,
                Prenom = c.Prenom,
                Email = c.Email,
                Telephone = c.Telephone,
                Adresse = c.Adresse,
                DateCreation = c.DateCreation
            })
            .ToListAsync();
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client is null)
            return null;

        return new ClientDto
        {
            Id = client.Id,
            Nom = client.Nom,
            Prenom = client.Prenom,
            Email = client.Email,
            Telephone = client.Telephone,
            Adresse = client.Adresse,
            DateCreation = client.DateCreation
        };
    }

    public async Task<ClientDto> CreateAsync(ClientDto dto)
    {
        var client = new Client
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            Telephone = dto.Telephone,
            Adresse = dto.Adresse,
            DateCreation = DateTime.Now
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        dto.Id = client.Id;
        dto.DateCreation = client.DateCreation;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, ClientDto dto)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client is null)
            return false;

        client.Nom = dto.Nom;
        client.Prenom = dto.Prenom;
        client.Email = dto.Email;
        client.Telephone = dto.Telephone;
        client.Adresse = dto.Adresse;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client is null)
            return false;

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return true;
    }
}