using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace BuildingManager.Shared.Models;

public class Vlasnik
{
    [Key]
    public int IdVlasnika { get; set; }

    [Required]
    public string Ime { get; set; } = string.Empty;

    [Required]
    public string Prezime { get; set; } = string.Empty;

    
    [Required]
    

    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    
    [NotMapped]
    public string ImePrezime => $"{Ime} {Prezime}";

    
    public List<Stan>? Stanovi { get; set; }
}