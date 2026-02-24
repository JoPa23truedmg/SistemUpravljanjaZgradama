using System.ComponentModel.DataAnnotations;

namespace BuildingManager.Shared.Models;

public class Zgrada
{
    [Key]
    public int IdZgrade { get; set; }

    [Required]
    public string Naziv { get; set; } = string.Empty;

    [Required]
    public string Adresa { get; set; } = string.Empty;

    public int BrojSpratova { get; set; }
    public int GodinaIzgradnje { get; set; }
    public string TipZgrade { get; set; } = string.Empty;
    public List<Stan> Stanovi { get; set; } = new List<Stan>();
}