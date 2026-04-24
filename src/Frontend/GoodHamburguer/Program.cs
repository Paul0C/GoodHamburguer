using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using GoodHamburguer;
using GoodHamburguer.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

using var configResponse = await new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) }
    .GetAsync("appsettings.json");

var apiBaseUrl = "https://localhost:7029";
if (configResponse.IsSuccessStatusCode)
{
    var config = await configResponse.Content.ReadFromJsonAsync<AppSettings>();
    if (!string.IsNullOrWhiteSpace(config?.Api?.BaseUrl))
        apiBaseUrl = config.Api.BaseUrl;
}

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<OrderService>();

await builder.Build().RunAsync();

internal class AppSettings
{
    public ApiSection? Api { get; set; }
}

internal class ApiSection
{
    public string? BaseUrl { get; set; }
}
