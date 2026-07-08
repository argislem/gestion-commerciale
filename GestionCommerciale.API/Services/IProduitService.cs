using GestionCommerciale.API.DTOs;

namespace GestionCommerciale.API.Services;

public interface IProduitService
{
    Task<List<ProduitDto>> GetAllAsync();
    Task<ProduitDto?> GetByIdAsync(int id);
    Task<ProduitDto> CreateAsync(ProduitDto dto);
    Task<bool> UpdateAsync(int id, ProduitDto dto);
    Task<bool> DeleteAsync(int id);
}