using System.ComponentModel.DataAnnotations;

namespace GestionCommerciale.API.Entities;

public class Commande
{
    public int Id { get; set; }

    [Required]
    public string NumeroCommande { get; set; } = string.Empty;

    public DateTime DateCommande { get; set; } = DateTime.Now;

    public string Statut { get; set; } = "Brouillon";

    public decimal TotalHT { get; set; }

    public decimal TotalTTC { get; set; }

    public int ClientId { get; set; }

    public Client Client { get; set; } = null!;

    public ICollection<LigneCommande> LigneCommandes { get; set; } = new List<LigneCommande>();
}