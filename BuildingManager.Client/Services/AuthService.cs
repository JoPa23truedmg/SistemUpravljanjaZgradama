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
        private readonly AuthenticationStateProvider _authStateProvider; 

        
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
                    
                    await _localStorage.SetItemAsync("authToken", result.Token);

                    
                    await _authStateProvider.GetAuthenticationStateAsync();

                    return null;
                }
            }

            return "Pogrešan email ili lozinka.";
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");

            
            await _authStateProvider.GetAuthenticationStateAsync();
        }
    }

    public class LoginResult
    {
        public string Token { get; set; } = string.Empty;
    }
}