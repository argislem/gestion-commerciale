namespace GestionCommerciale.API.DTOs;

public class CommandeDto
{
    public int Id { get; set; }

    public string NumeroCommande { get; set; } = string.Empty;

    public DateTime DateCommande { get; set; }

    public string Statut { get; set; } = string.Empty;


    public int ClientId { get; set; }

    public string ClientNom { get; set; } = string.Empty;


    public decimal TotalHT { get; set; }

    public decimal TotalTTC { get; set; }


    public List<LigneCommandeDto> Lignes { get; set; }
        = new List<LigneCommandeDto>();
}