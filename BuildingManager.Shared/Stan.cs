using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BuildingManager.Shared.Models;

public class Stan
{
    [Key]
    public int IdStana { get; set; }

    [Required]
    public int IdZgrade { get; set; }

    public int? IdVlasnika { get; set; }

    [Required]
    public string OznakaStana { get; set; } = string.Empty;

    public int Sprat { get; set; }

    public double PovrsinaM2 { get; set; }

    public int BrojSoba { get; set; }

    public string Status { get; set; } = "Slobodan";

    [ForeignKey("IdZgrade")]
    [JsonIgnore] 
    public Zgrada? Zgrada { get; set; }

    [ForeignKey("IdVlasnika")]
    [JsonIgnore] 
    public Vlasnik? Vlasnik { get; set; }
}