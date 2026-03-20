using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using CyberNet.Client;
using CyberNet.Client.Auth;
using CyberNet.Application.Interfaces;
using CyberNet.Application.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configuração base
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5075") });
builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();

// Serviços da Aplicação
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IRadioService, RadioService>();

// Configuração de Autenticação
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

await builder.Build().RunAsync();
