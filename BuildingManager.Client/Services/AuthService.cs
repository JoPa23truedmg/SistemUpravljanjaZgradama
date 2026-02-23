using Blazored.LocalStorage;
using BuildingManager.Shared.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;

namespace BuildingManager.Client.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider; // 1. DODATO

        // 2. IZMENJEN KONSTRUKTOR (dodat authStateProvider)
        public AuthService(HttpClient httpClient, ILocalStorageService localStorage, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
        }

        public async Task<string?> Login(LoginDto loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginDto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResult>();

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    // Čuvamo token
                    await _localStorage.SetItemAsync("authToken", result.Token);

                    // 3. OBAVEŠTAVAMO SISTEM DA SE KORISNIK ULOGOVAO
                    // Ovim se pokreće GetAuthenticationStateAsync u CustomAuthStateProvider-u
                    await _authStateProvider.GetAuthenticationStateAsync();

                    return null;
                }
            }

            return "Pogrešan email ili lozinka.";
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");

            // 4. OBAVEŠTAVAMO SISTEM DA JE KORISNIK ODLOGOVAN
            await _authStateProvider.GetAuthenticationStateAsync();
        }
    }

    public class LoginResult
    {
        public string Token { get; set; } = string.Empty;
    }
}