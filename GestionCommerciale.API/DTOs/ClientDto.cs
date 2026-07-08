using System.ComponentModel.DataAnnotations;

namespace GestionCommerciale.API.DTOs;

public class ClientDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom ou la raison sociale est obligatoire.")]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'email invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [MaxLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Adresse { get; set; } = string.Empty;

    public DateTime DateCreation { get; set; }
}