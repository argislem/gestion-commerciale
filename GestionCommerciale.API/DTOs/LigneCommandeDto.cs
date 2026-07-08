namespace GestionCommerciale.API.DTOs;

public class LigneCommandeDto
{
    public int ProduitId { get; set; }

    public string ProduitNom { get; set; } = string.Empty;

    public int Quantite { get; set; }

    public decimal PrixUnitaire { get; set; }

    public decimal TotalLigne { get; set; }
}