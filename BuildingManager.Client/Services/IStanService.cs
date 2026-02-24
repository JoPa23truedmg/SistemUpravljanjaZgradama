using BuildingManager.Shared.Models;

namespace BuildingManager.Client.Services;

public interface IStanService
{
    
    List<Stan> Stanovi { get; set; }

    
    Task GetStanovi();

    
    Task GetStanoviPoZgradi(int zgradaId);
    Task CreateStan(Stan stan);
    Task DeleteStan(int id);
    Task UpdateStan(Stan stan);
    Task<Stan> GetStanById(int id);
}