using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace BuildingManager.Shared.Models;

public class Ugovor
{
    [Key]
    public int IdUgovora { get; set; } 

    [Required]
    public int IdStana { get; set; } 

    [Required]
    public int IdStanara { get; set; } 

    [Required]
    public DateTime DatumPocetka { get; set; } 

    public DateTime? DatumZavrsetka { get; set; } 

    public decimal Depozit { get; set; } 

    public decimal MesecnaNaknada { get; set; } 

    public string Status { get; set; } = "Aktivan"; 

    
    [ForeignKey("IdStana")]
    public Stan? Stan { get; set; } 

    
    [ForeignKey("IdStanara")]
    public Stanar? Stanar { get; set; } 
}
