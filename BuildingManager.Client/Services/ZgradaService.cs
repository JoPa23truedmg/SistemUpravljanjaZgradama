using BuildingManager.Shared.Models;
using System.Net.Http.Json;

namespace BuildingManager.Client.Services;

public class ZgradaService : IZgradaService
{
    private readonly HttpClient _http;

    public ZgradaService(HttpClient http)
    {
        _http = http;
    }

    
    public List<Zgrada> Zgrade { get; set; } = new List<Zgrada>();

    public async Task GetZgrade()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<Zgrada>>("api/Zgradas");
            if (result != null)
            {
                Zgrade = result;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greška pri učitavanju zgrada: {ex.Message}");
        }
    }

    public async Task CreateZgrada(Zgrada zgrada)
    {
        await _http.PostAsJsonAsync("api/Zgradas", zgrada);
    }

    public async Task DeleteZgrada(int id)
    {
        await _http.DeleteAsync($"api/Zgradas/{id}");
    }
    public async Task<DashboardStats> GetDashboardStats()
    {
        var result = await _http.GetFromJsonAsync<DashboardStats>("api/Zgradas/stats");
        return result ?? new DashboardStats();
    }
}