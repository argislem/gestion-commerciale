using GestionCommerciale.API.DTOs;

namespace GestionCommerciale.API.Services;

public interface ICommandeService
{
    Task<List<CommandeDto>> GetAllAsync();
    Task<CommandeDto?> GetByIdAsync(int id);
    Task<(bool Success, string? Erreur, CommandeDto? Resultat)> CreateAsync(CommandeDto dto);
    Task<(bool Success, string? Erreur)> UpdateAsync(int id, CommandeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<(bool Success, string? Erreur, CommandeDto? Resultat)> ValidateAsync(int id);
}