namespace GestionCommerciale.API.Entities;

public class LigneCommande
{
    public int Id { get; set; }

    public int ProduitId { get; set; }

    public Produit Produit { get; set; } = null!;

    public int CommandeId { get; set; }

    public Commande Commande { get; set; } = null!;

    public int Quantite { get; set; }

    public decimal PrixUnitaire { get; set; }

    public decimal TotalLigne { get; set; }
}