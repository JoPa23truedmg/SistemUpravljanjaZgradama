using BuildingManager.Shared.Models;

namespace BuildingManager.Client.Services;

public interface IZgradaService
{
    List<Zgrada> Zgrade { get; set; }
    Task GetZgrade();
    Task CreateZgrada(Zgrada zgrada);
    Task DeleteZgrada(int id);
    Task<DashboardStats> GetDashboardStats();
}