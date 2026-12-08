
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using OrvosiRendelo.Client;
using OrvosiRendelo.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5189/")
    });
builder.Services.AddScoped<ApiNotificationService>();
builder.Services.AddScoped<ApiClient>();

await builder.Build().RunAsync();
