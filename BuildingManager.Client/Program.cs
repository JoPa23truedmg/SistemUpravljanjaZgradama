using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BuildingManager.Client;
using Blazored.LocalStorage;
using BuildingManager.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<IZgradaService, ZgradaService>();
builder.Services.AddScoped<ZgradaService>();


// 1. Registracija LocalStorage-a
builder.Services.AddBlazoredLocalStorage();

// 2. Registracija Autorizacije (OVO MORA BITI PRE AUTH SERVICE-A)
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

// 3. Registracija tvog AuthService-a 
// On sada može uspešno da povuče AuthenticationStateProvider u svoj konstruktor
builder.Services.AddScoped<AuthService>();

// 4. Konfiguracija HttpClient-a
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7145/")
});
builder.Build().RunAsync();
// SVE REGISTRACIJE MORAJU BITI IZNAD OVE LINIJE:
await builder.Build().RunAsync();