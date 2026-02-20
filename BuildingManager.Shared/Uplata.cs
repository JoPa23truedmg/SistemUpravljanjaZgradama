using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingManager.Shared.Models;

public class Uplata
{
    [Key]
    public int IdUplate { get; set; }

    [Required]
    public int IdUgovora { get; set; }
  
    [Required]
    public DateTime DatumUplate { get; set; } = DateTime.Now; 

    [Required]
    public decimal Iznos { get; set; }
   

    public string Svrha { get; set; } = string.Empty; 
    public string NacinPlacanja { get; set; } = "Uplatnica";
    [ForeignKey("IdUgovora")]
    public Ugovor? Ugovor { get; set; }
}