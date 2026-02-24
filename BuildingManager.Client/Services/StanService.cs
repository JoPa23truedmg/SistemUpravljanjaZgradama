using BuildingManager.Shared.Models;
using System.Net.Http.Json;

namespace BuildingManager.Client.Services;

public class StanService : IStanService
{
    private readonly HttpClient _http;

    public StanService(HttpClient http)
    {
        _http = http;
    }

    public List<Stan> Stanovi { get; set; } = new List<Stan>();

    
    public async Task GetStanovi()
    {
        
        var result = await _http.GetFromJsonAsync<List<Stan>>("api/Stans");
        if (result != null)
        {
            Stanovi = result;
        }
    }

    public async Task GetStanoviPoZgradi(int zgradaId)
    {
        var result = await _http.GetFromJsonAsync<List<Stan>>($"api/Stans/Zgrada/{zgradaId}");
        if (result != null)
        {
            Stanovi = result;
        }
    }

    public async Task CreateStan(Stan stan)
    {
        await _http.PostAsJsonAsync("api/Stans", stan);
    }

    public async Task DeleteStan(int id)
    {
        await _http.DeleteAsync($"api/Stans/{id}");
    }

    public async Task<Stan> GetStanById(int id)
    {
        // Povlači pojedinačan stan, uključujući podatke o zgradi i vlasniku
        return await _http.GetFromJsonAsync<Stan>($"api/Stans/{id}");
    }

    public async Task UpdateStan(Stan stan)
    {
        await _http.PutAsJsonAsync($"api/Stans/{stan.IdStana}", stan);
    }
}