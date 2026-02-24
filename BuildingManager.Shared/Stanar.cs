using System.ComponentModel.DataAnnotations;

namespace BuildingManager.Shared.Models; 

public class Stanar
{
    [Key]
    public int IdStanara { get; set; } 

    [Required]
    public string Ime { get; set; } = string.Empty; 

    [Required]
    public string Prezime { get; set; } = string.Empty;

    [RegularExpression(@"^[0-9]{13}$", ErrorMessage = "JMBG mora imati 13 cifara")]
    public string Jmbg { get; set; } = string.Empty; 

    public string? Telefon { get; set; } 

    [EmailAddress]
    public string? Email { get; set; } 

    public string? AdresaPrebivalista { get; set; } 
}