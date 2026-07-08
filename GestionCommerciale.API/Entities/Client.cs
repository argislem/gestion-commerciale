using System.ComponentModel.DataAnnotations;

namespace GestionCommerciale.API.Entities;

public class Client
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Adresse { get; set; } = string.Empty;

    public DateTime DateCreation { get; set; } = DateTime.Now;

    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    
}