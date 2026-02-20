using System.ComponentModel.DataAnnotations;

namespace BuildingManager.Shared.Models;

public class Korisnik
{
    [Key]
    public int IdKorisnika { get; set; }

    [Required(ErrorMessage = "Ime je obavezno")]
    public string Ime { get; set; } = string.Empty;

    [Required(ErrorMessage = "Prezime je obavezno")]
    public string Prezime { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Lozinka { get; set; } = string.Empty;

    public string Uloga { get; set; } = "Stanar";
}