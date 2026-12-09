
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using OrvosiRendelo.Client;
using OrvosiRendelo.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

var apiBaseUrl = builder.Configuration["ApiBaseUrl"];

if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var apiBaseAddress) ||
    apiBaseAddress is null)
{
    throw new InvalidOperationException(
        "Configure ApiBaseUrl as an absolute HTTP or HTTPS URL.");
}

if ((apiBaseAddress.Scheme != Uri.UriSchemeHttp &&
     apiBaseAddress.Scheme != Uri.UriSchemeHttps) ||
    !apiBaseAddress.AbsolutePath.EndsWith("/", StringComparison.Ordinal) ||
    !string.IsNullOrEmpty(apiBaseAddress.Query) ||
    !string.IsNullOrEmpty(apiBaseAddress.Fragment))
{
    throw new InvalidOperationException(
        "ApiBaseUrl must use HTTP or HTTPS, end with '/', and have no query or fragment.");
}

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = apiBaseAddress
    });
builder.Services.AddScoped<ApiNotificationService>();
builder.Services.AddScoped<ApiClient>();

await builder.Build().RunAsync();
