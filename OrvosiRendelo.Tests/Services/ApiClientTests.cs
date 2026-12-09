using System.Net;
using System.Text;
using OrvosiRendelo.Client.Services;

namespace OrvosiRendelo.Tests.Services;

public class ApiClientTests
{
    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task GetAsync_WhenApiReturnsError_PreservesStatusCode(
        HttpStatusCode statusCode)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                "{\"title\":\"Request failed\"}",
                Encoding.UTF8,
                "application/problem+json")
        };
        var (apiClient, notifications, httpClient) =
            CreateApiClient(RespondWith(response));
        using (httpClient)
        {
            var exception = await Assert.ThrowsAsync<ApiException>(
                () => apiClient.GetAsync<string>("resource"));

            Assert.Equal(statusCode, exception.StatusCode);
            Assert.Equal(exception.Message, notifications.ErrorMessage);
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.Conflict)]
    public async Task GetAsync_WhenResponseJsonIsMalformed_PreservesStatusCode(
        HttpStatusCode statusCode)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                "{ malformed json",
                Encoding.UTF8,
                "application/json")
        };
        var (apiClient, _, httpClient) =
            CreateApiClient(RespondWith(response));
        using (httpClient)
        {
            var exception = await Assert.ThrowsAsync<ApiException>(
                () => apiClient.GetAsync<string>("resource"));

            Assert.Equal(statusCode, exception.StatusCode);
        }
    }

    [Fact]
    public async Task GetAsync_WhenErrorResponseBodyCannotBeRead_PreservesStatusCode()
    {
        var response = new HttpResponseMessage(HttpStatusCode.Conflict)
        {
            Content = new StreamContent(new FailingReadStream())
        };
        var (apiClient, _, httpClient) =
            CreateApiClient(RespondWith(response));
        using (httpClient)
        {
            var exception = await Assert.ThrowsAsync<ApiException>(
                () => apiClient.GetAsync<string>("resource"));

            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Contains("HTTP 409", exception.Message);
        }
    }

    [Fact]
    public async Task GetAsync_WhenConnectionFails_ThrowsWithoutStatusCode()
    {
        var handler = new StubHttpMessageHandler(
            (_, _) => Task.FromException<HttpResponseMessage>(
                new HttpRequestException("Connection failed.")));
        var (apiClient, notifications, httpClient) = CreateApiClient(handler);
        using (httpClient)
        {
            var exception = await Assert.ThrowsAsync<ApiException>(
                () => apiClient.GetAsync<string>("resource"));

            Assert.Null(exception.StatusCode);
            Assert.Equal(exception.Message, notifications.ErrorMessage);
        }
    }

    private static (ApiClient ApiClient, ApiNotificationService Notifications, HttpClient HttpClient)
        CreateApiClient(HttpMessageHandler handler)
    {
        var notifications = new ApiNotificationService();
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.test/")
        };

        return (new ApiClient(httpClient, notifications), notifications, httpClient);
    }

    private static HttpMessageHandler RespondWith(HttpResponseMessage response) =>
        new StubHttpMessageHandler((_, _) => Task.FromResult(response));

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            sendAsync(request, cancellationToken);
    }

    private sealed class FailingReadStream : Stream
    {
        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            throw new IOException("Response body read failed.");

        public override int Read(Span<byte> buffer) =>
            throw new IOException("Response body read failed.");

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default) =>
            ValueTask.FromException<int>(
                new IOException("Response body read failed."));

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken) =>
            Task.FromException<int>(
                new IOException("Response body read failed."));

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) =>
            throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }
}
