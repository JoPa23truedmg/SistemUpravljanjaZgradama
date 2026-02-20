using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingManager.Shared.Models;

public class Stan
{
    [Key]
    public int IdStana { get; set; }
    
    [Required]
    public int IdZgrade { get; set; }
    

    [Required]
    public string OznakaStana { get; set; } = string.Empty;

    public int Sprat { get; set; }
    
    public double PovrsinaM2 { get; set; }
    
    public int BrojSoba { get; set; }
     
    public string Status { get; set; } = "Slobodan";
    [ForeignKey("IdZgrade")]
    public Zgrada? Zgrada { get; set; }
}