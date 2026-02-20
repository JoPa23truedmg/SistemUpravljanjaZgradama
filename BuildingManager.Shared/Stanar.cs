using System.ComponentModel.DataAnnotations;

namespace BuildingManager.Shared.Models; // Koristimo file-scoped namespace za .NET 10

public class Stanar
{
    [Key]
    public int IdStanara { get; set; } // [cite: 25]

    [Required]
    public string Ime { get; set; } = string.Empty; // [cite: 25]

    [Required]
    public string Prezime { get; set; } = string.Empty; // [cite: 26]

    [RegularExpression(@"^[0-9]{13}$", ErrorMessage = "JMBG mora imati 13 cifara")]
    public string Jmbg { get; set; } = string.Empty; // [cite: 27]

    public string? Telefon { get; set; } // [cite: 27]

    [EmailAddress]
    public string? Email { get; set; } // [cite: 27]

    public string? AdresaPrebivalista { get; set; } // [cite: 28]
}