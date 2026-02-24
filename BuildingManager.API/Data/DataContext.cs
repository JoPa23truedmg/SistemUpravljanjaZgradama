using Microsoft.EntityFrameworkCore;
using BuildingManager.Shared.Models;

namespace BuildingManager.API.Data; 

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Korisnik> Korisnici { get; set; }
    public DbSet<Zgrada> Zgrade { get; set; }
    public DbSet<Stan> Stanovi { get; set; }
    public DbSet<Stanar> Stanari { get; set; }
    public DbSet<Ugovor> Ugovori { get; set; }
    public DbSet<Uplata> Uplate { get; set; }
    public DbSet<Vlasnik> Vlasnici { get; set; }

}