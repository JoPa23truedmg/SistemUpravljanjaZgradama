using BuildingManager.Shared.Models;

namespace BuildingManager.Client.Services; 

public interface IVlasnikService
{
    List<Vlasnik> Vlasnici { get; set; }


    Task GetVlasnike();


    Task<Vlasnik> GetVlasnikById(int id);

    Task CreateVlasnik(Vlasnik vlasnik);

    
    Task UpdateVlasnik(Vlasnik vlasnik);

    Task DeleteVlasnik(int id);
}