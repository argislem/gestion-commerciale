using System.ComponentModel.DataAnnotations;

namespace GestionCommerciale.API.DTOs;

public class ProduitDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La référence est obligatoire.")]
    [MaxLength(50)]
    public string Reference { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être positif.")]
    public decimal PrixHT { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Le stock doit être positif ou nul.")]
    public int Stock { get; set; }

    public DateTime DateCreation { get; set; }
}