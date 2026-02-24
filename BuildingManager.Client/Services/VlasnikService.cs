using BuildingManager.Shared.Models;
using System.Net.Http.Json;

namespace BuildingManager.Client.Services;

public class VlasnikService : IVlasnikService
{
    private readonly HttpClient _http;
    public VlasnikService(HttpClient http) => _http = http;

    public List<Vlasnik> Vlasnici { get; set; } = new List<Vlasnik>();

    public async Task GetVlasnike() 
    {
        var result = await _http.GetFromJsonAsync<List<Vlasnik>>("api/Vlasniks");
        Vlasnici = result ?? new List<Vlasnik>();
    }

    public async Task<Vlasnik> GetVlasnikById(int id)
    {
        var result = await _http.GetFromJsonAsync<Vlasnik>($"api/Vlasniks/{id}");
        return result ?? new Vlasnik();
    }

    public async Task CreateVlasnik(Vlasnik vlasnik) =>
        await _http.PostAsJsonAsync("api/Vlasniks", vlasnik);

    public async Task UpdateVlasnik(Vlasnik vlasnik)
    {
        
        await _http.PutAsJsonAsync($"api/Vlasniks/{vlasnik.IdVlasnika}", vlasnik);
    }

    public async Task DeleteVlasnik(int id) =>
        await _http.DeleteAsync($"api/Vlasniks/{id}");
}