using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace BuildingManager.Shared.Models;

public class Ugovor
{
    [Key]
    public int IdUgovora { get; set; } // [cite: 31]

    [Required]
    public int IdStana { get; set; } // [cite: 32]

    [Required]
    public int IdStanara { get; set; } // [cite: 33]

    [Required]
    public DateTime DatumPocetka { get; set; } // [cite: 34]

    public DateTime? DatumZavrsetka { get; set; } // [cite: 34]

    public decimal Depozit { get; set; } // [cite: 34]

    public decimal MesecnaNaknada { get; set; } // [cite: 34]

    public string Status { get; set; } = "Aktivan"; // [cite: 34]

    
    [ForeignKey("IdStana")]
    public Stan? Stan { get; set; } // OVO DODAJ

    
    [ForeignKey("IdStanara")]
    public Stanar? Stanar { get; set; } // OVO DODAJ
}