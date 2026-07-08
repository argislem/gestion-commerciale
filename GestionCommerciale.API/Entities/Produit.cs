using System.ComponentModel.DataAnnotations;

namespace GestionCommerciale.API.Entities;

public class Produit
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Reference { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal PrixHT { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.Now;

    public ICollection<LigneCommande> LigneCommandes { get; set; } = new List<LigneCommande>();
}