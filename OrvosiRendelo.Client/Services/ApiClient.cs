using System.IO;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OrvosiRendelo.Client.Services;

public sealed class ApiClient(
    HttpClient httpClient,
    ApiNotificationService notifications)
{
    public Task<TResponse> GetAsync<TResponse>(string requestUri) =>
        NotifyOnFailureAsync(
            () => SendForBodyAsync<TResponse>(
                new HttpRequestMessage(HttpMethod.Get, requestUri)));

    public Task<TResponse> PostAsync<TRequest, TResponse>(
        string requestUri,
        TRequest content) =>
        NotifyOnFailureAsync(
            () => SendForBodyAsync<TResponse>(
                new HttpRequestMessage(HttpMethod.Post, requestUri)
                {
                    Content = JsonContent.Create(content)
                }));

    public Task<TResponse> PutAsync<TRequest, TResponse>(
        string requestUri,
        TRequest content) =>
        NotifyOnFailureAsync(
            () => SendForBodyAsync<TResponse>(
                new HttpRequestMessage(HttpMethod.Put, requestUri)
                {
                    Content = JsonContent.Create(content)
                }));

    public Task PatchAsync<TRequest>(string requestUri, TRequest content) =>
        NotifyOnFailureAsync(
            () => SendWithoutBodyAsync(
                new HttpRequestMessage(HttpMethod.Patch, requestUri)
                {
                    Content = JsonContent.Create(content)
                }));

    public Task DeleteAsync(string requestUri) =>
        NotifyOnFailureAsync(
            () => SendWithoutBodyAsync(
                new HttpRequestMessage(HttpMethod.Delete, requestUri)));

    private async Task<TResponse> NotifyOnFailureAsync<TResponse>(
        Func<Task<TResponse>> request)
    {
        try
        {
            return await request();
        }
        catch (ApiException exception)
        {
            notifications.ShowError(exception.Message);
            throw;
        }
    }

    private async Task NotifyOnFailureAsync(Func<Task> request)
    {
        try
        {
            await request();
        }
        catch (ApiException exception)
        {
            notifications.ShowError(exception.Message);
            throw;
        }
    }

    private async Task SendWithoutBodyAsync(HttpRequestMessage request)
    {
        using (request)
        using (var response = await SendRequestAsync(request))
        {
            if (!response.IsSuccessStatusCode)
            {
                throw await CreateApiExceptionAsync(response);
            }
        }
    }

    private async Task<TResponse> SendForBodyAsync<TResponse>(
        HttpRequestMessage request)
    {
        using (request)
        using (var response = await SendRequestAsync(request))
        {
            if (!response.IsSuccessStatusCode)
            {
                throw await CreateApiExceptionAsync(response);
            }

            try
            {
                var result =
                    await response.Content.ReadFromJsonAsync<TResponse>();

                if (result is null)
                {
                    throw ApiException.InvalidResponse(response.StatusCode);
                }

                return result;
            }
            catch (JsonException)
            {
                throw ApiException.InvalidResponse(response.StatusCode);
            }
            catch (NotSupportedException)
            {
                throw ApiException.InvalidResponse(response.StatusCode);
            }
            catch (HttpRequestException exception)
            {
                throw ApiException.ConnectionFailed(exception);
            }
            catch (TaskCanceledException exception)
            {
                throw ApiException.TimedOut(exception);
            }
            catch (IOException exception)
            {
                throw ApiException.ConnectionFailed(exception);
            }
        }
    }

    private async Task<HttpResponseMessage> SendRequestAsync(
        HttpRequestMessage request)
    {
        try
        {
            return await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead);
        }
        catch (HttpRequestException exception)
        {
            throw ApiException.ConnectionFailed(exception);
        }
        catch (TaskCanceledException exception)
        {
            throw ApiException.TimedOut(exception);
        }
        catch (JsonException exception)
        {
            throw ApiException.InvalidRequest(exception);
        }
        catch (NotSupportedException exception)
        {
            throw ApiException.InvalidRequest(exception);
        }
    }

    private static async Task<ApiException> CreateApiExceptionAsync(
        HttpResponseMessage response)
    {
        ApiProblemDetails? problemDetails = null;

        try
        {
            problemDetails =
                await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        }
        catch (JsonException)
        {
        }
        catch (NotSupportedException)
        {
        }
        catch (HttpRequestException exception)
        {
            return ApiException.FromResponse(
                response.StatusCode,
                problemDetails,
                exception);
        }
        catch (TaskCanceledException exception)
        {
            return ApiException.FromResponse(
                response.StatusCode,
                problemDetails,
                exception);
        }
        catch (IOException exception)
        {
            return ApiException.FromResponse(
                response.StatusCode,
                problemDetails,
                exception);
        }

        return ApiException.FromResponse(response.StatusCode, problemDetails);
    }

    internal sealed class ApiProblemDetails
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("detail")]
        public string? Detail { get; set; }

        [JsonPropertyName("errors")]
        public Dictionary<string, string[]?>? Errors { get; set; }
    }
}

public sealed class ApiException : Exception
{
    private ApiException(
        string message,
        HttpStatusCode? statusCode,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode? StatusCode { get; }

    internal static ApiException FromResponse(
        HttpStatusCode statusCode,
        ApiClient.ApiProblemDetails? problemDetails,
        Exception? innerException = null)
    {
        var messages = new List<string>();

        if (!string.IsNullOrWhiteSpace(problemDetails?.Title))
        {
            messages.Add(problemDetails.Title);
        }

        if (!string.IsNullOrWhiteSpace(problemDetails?.Detail) &&
            !string.Equals(
                problemDetails.Title,
                problemDetails.Detail,
                StringComparison.Ordinal))
        {
            messages.Add(problemDetails.Detail);
        }

        if (problemDetails?.Errors is not null)
        {
            messages.AddRange(
                problemDetails.Errors
                    .Where(error => error.Value is not null)
                    .Select(error =>
                        $"{error.Key}: {string.Join(" ", error.Value!)}"));
        }

        if (messages.Count == 0)
        {
            messages.Add(
                "Az API nem küldött részletes hibaüzenetet.");
        }

        return new ApiException(
            $"HTTP {(int)statusCode} {statusCode}: {string.Join(" ", messages)}",
            statusCode,
            innerException);
    }

    internal static ApiException ConnectionFailed(Exception exception) =>
        new(
            "Nem sikerült kapcsolódni az API-hoz. Ellenőrizd a szerver és a hálózati kapcsolat állapotát.",
            null,
            exception);

    internal static ApiException TimedOut(Exception exception) =>
        new("Az API-kérés időtúllépés miatt megszakadt.", null, exception);

    internal static ApiException InvalidRequest(Exception exception) =>
        new("Az API-kérés adatai nem alakíthatók JSON-ná.", null, exception);

    internal static ApiException InvalidResponse(HttpStatusCode statusCode) =>
        new(
            $"Az API hibás vagy üres választ adott (HTTP {(int)statusCode}).",
            statusCode);
}
