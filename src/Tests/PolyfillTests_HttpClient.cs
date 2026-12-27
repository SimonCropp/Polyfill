// These tests cover HttpContent polyfills as well

using System.Net;
using System.Net.Http;

partial class PolyfillTests
{
    class FakeHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            Cancel cancellation)
        {
            cancellation.ThrowIfCancellationRequested();

            return Task.FromResult(CreateResponse(request));
        }

#if NET5_0_OR_GREATER
        protected override HttpResponseMessage Send(
            HttpRequestMessage request,
            Cancel cancellation)
        {
            cancellation.ThrowIfCancellationRequested();

            return CreateResponse(request);
        }
#endif

        static HttpResponseMessage CreateResponse(HttpRequestMessage request) =>
            new(HttpStatusCode.OK)
            {
                RequestMessage = request,
                Content = new StringContent("Fake Content")
            };
    }

    [Test]
    public async Task HttpClientSend()
    {
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

        using var response = httpClient.Send(request);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientSendWithCompletionOption()
    {
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

        using var response = httpClient.Send(request, HttpCompletionOption.ResponseHeadersRead);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientSendWithCancellationToken()
    {
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

        using var response = httpClient.Send(request, cancel);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientSendWithCancellationToken_Cancelled()
    {
        var cancel = new Cancel(true);
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

        try
        {
            httpClient.Send(request, cancel);
            Assert.Fail("Test failed");
        }
        catch (OperationCanceledException exception)
        {
            await Assert.That(exception.CancellationToken.IsCancellationRequested).IsTrue();
        }
    }

    [Test]
    public async Task HttpClientSendWithCompletionOptionAndCancellationToken()
    {
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

        using var response = httpClient.Send(request, HttpCompletionOption.ResponseContentRead, cancel);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientSendWithCompletionOptionAndCancellationToken_Cancelled()
    {
        var cancel = new Cancel(true);
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

        try
        {
            httpClient.Send(request, HttpCompletionOption.ResponseContentRead, cancel);
            Assert.Fail("Test failed");
        }
        catch (OperationCanceledException exception)
        {
            await Assert.That(exception.CancellationToken.IsCancellationRequested).IsTrue();
        }
    }

    [Test]
    public async Task HttpClientPatchAsync_String()
    {
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var content = new StringContent("patch data");

        using var response = await httpClient.PatchAsync("https://example.com", content);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }

    [Test]
    public async Task HttpClientPatchAsync_Uri()
    {
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var content = new StringContent("patch data");

        using var response = await httpClient.PatchAsync(new Uri("https://example.com"), content);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }

    [Test]
    public async Task HttpClientPatchAsync_String_WithCancellationToken()
    {
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var content = new StringContent("patch data");

        using var response = await httpClient.PatchAsync("https://example.com", content, cancel);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }

    [Test]
    public async Task HttpClientPatchAsync_Uri_WithCancellationToken()
    {
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var content = new StringContent("patch data");

        using var response = await httpClient.PatchAsync(new Uri("https://example.com"), content, cancel);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }

    static HttpClient QueryClient(List<HttpRequestMessage> requests) =>
        new(new ResponseHandler((request, _) =>
        {
            requests.Add(request);
            return new(HttpStatusCode.OK);
        }));

    static async Task AssertQueryRequest(List<HttpRequestMessage> requests, HttpContent content)
    {
        await Assert.That(requests.Count).IsEqualTo(1);
        var request = requests[0];
        await Assert.That(request.Method).IsEqualTo(HttpMethod.Query);
        await Assert.That(request.RequestUri).IsEqualTo(new Uri("https://example.com/path"));
        await Assert.That(ReferenceEquals(request.Content, content)).IsTrue();
    }

    [Test]
    public async Task HttpClientQueryAsync_String()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        using var content = new StringContent("query data");

        using var response = await httpClient.QueryAsync("https://example.com/path", content);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await AssertQueryRequest(requests, content);
    }

    [Test]
    public async Task HttpClientQueryAsync_Uri()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        using var content = new StringContent("query data");

        using var response = await httpClient.QueryAsync(new Uri("https://example.com/path"), content);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await AssertQueryRequest(requests, content);
    }

    [Test]
    public async Task HttpClientQueryAsync_String_WithCancellationToken()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        using var content = new StringContent("query data");

        using var response = await httpClient.QueryAsync("https://example.com/path", content, Cancel.None);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await AssertQueryRequest(requests, content);
    }

    [Test]
    public async Task HttpClientQueryAsync_Uri_WithCancellationToken()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        using var content = new StringContent("query data");

        using var response = await httpClient.QueryAsync(new Uri("https://example.com/path"), content, Cancel.None);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await AssertQueryRequest(requests, content);
    }

    [Test]
    public async Task HttpClientQueryAsync_RelativeToBaseAddress()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        httpClient.BaseAddress = new("https://example.com");
        using var content = new StringContent("query data");

        using var response = await httpClient.QueryAsync("path", content);

        await AssertQueryRequest(requests, content);
    }

    [Test]
    public async Task HttpClientQueryAsync_NullUriAndContent()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        httpClient.BaseAddress = new("https://example.com/");

        using var fromString = await httpClient.QueryAsync((string?) null, null);
        using var fromUri = await httpClient.QueryAsync((Uri?) null, null);

        await Assert.That(requests.Count).IsEqualTo(2);
        await Assert.That(requests[0].RequestUri).IsEqualTo(httpClient.BaseAddress);
        await Assert.That(requests[1].RequestUri).IsEqualTo(httpClient.BaseAddress);
    }

    [Test]
    public async Task HttpClientQueryAsync_NoAddress()
    {
        using var httpClient = QueryClient([]);

        var exception = await CatchWithin(
            Task.Run(() => httpClient.QueryAsync((string?) null, null)),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is InvalidOperationException).IsTrue();
    }

    [Test]
    public async Task HttpClientQueryAsync_Cancelled()
    {
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);
        using var content = new StringContent("query data");
        var cancel = new Cancel(true);

        var exception = await CatchWithin(
            Task.Run(() => httpClient.QueryAsync("https://example.com", content, cancel)),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is OperationCanceledException).IsTrue();
    }

    // DefaultRequestVersion was added in netcoreapp3.0, and DefaultVersionPolicy in net5
#if NETCOREAPP3_0_OR_GREATER
    [Test]
    public async Task HttpClientQueryAsync_AppliesClientVersionDefaults()
    {
        var requests = new List<HttpRequestMessage>();
        using var httpClient = QueryClient(requests);
        httpClient.DefaultRequestVersion = HttpVersion.Version20;
#if NET5_0_OR_GREATER
        httpClient.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact;
#endif

        using var fromString = await httpClient.QueryAsync("https://example.com", null);
        using var fromUri = await httpClient.QueryAsync(new Uri("https://example.com"), null);

        await Assert.That(requests.Count).IsEqualTo(2);
        foreach (var request in requests)
        {
            await Assert.That(request.Version).IsEqualTo(HttpVersion.Version20);
#if NET5_0_OR_GREATER
            await Assert.That(request.VersionPolicy).IsEqualTo(HttpVersionPolicy.RequestVersionExact);
#endif
        }
    }
#endif

    [Test]
    public async Task HttpClientGetStreamAsync_Positive()
    {
        // Arrange
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);

        // Act
        using var stream = await httpClient.GetStreamAsync("https://example.com", cancel);
        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync(cancel);

        // Assert
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientGetStreamAsync_Negative()
    {
        // Arrange
        var cancel = new Cancel(true);
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);

        // Act
        try
        {
            await httpClient.GetStreamAsync("https://example.com", cancel);
            Assert.Fail("Test failed");
        }
        catch (OperationCanceledException exception)
        {
            // Assert
            await Assert.That(exception.CancellationToken.IsCancellationRequested).IsTrue();
        }
    }

    [Test]
    public async Task HttpClientGetByteArrayAsync_Positive()
    {
        // Arrange
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);

        // Act
        var bytes = await httpClient.GetByteArrayAsync("https://example.com", cancel);
        var content = Encoding.UTF8.GetString(bytes);

        // Assert
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientGetByteArrayAsync_Negative()
    {
        // Arrange
        var cancel = new Cancel(true);
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);

        // Act
        try
        {
            await httpClient.GetByteArrayAsync("https://example.com", cancel);
            Assert.Fail("Test failed");
        }
        catch (OperationCanceledException exception)
        {
            // Assert
            await Assert.That(exception.CancellationToken.IsCancellationRequested).IsTrue();
        }
    }

    [Test]
    public async Task HttpClientGetStringAsync_Positive()
    {
        // Arrange
        var cancel = new Cancel();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);

        // Act
        var content = await httpClient.GetStringAsync("https://example.com", cancel);

        // Assert
        await Assert.That(content).IsEqualTo("Fake Content");
    }

    [Test]
    public async Task HttpClientGetStringAsync_Negative()
    {
        // Arrange
        var cancel = new Cancel(true);
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(), true);

        // Act
        try
        {
            await httpClient.GetStringAsync("https://example.com", cancel);
            Assert.Fail("Test failed");
        }
        catch (OperationCanceledException exception)
        {
            // Assert
            await Assert.That(exception.CancellationToken.IsCancellationRequested).IsTrue();
        }
    }

    class ResponseHandler(Func<HttpRequestMessage, Cancel, HttpResponseMessage> createResponse) :
        HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, Cancel cancel) =>
            Task.FromResult(createResponse(request, cancel));
    }

    // A body that never arrives. As with a real transport, reading it is aborted when the send is cancelled.
    class StalledContent(Cancel sendCancel) :
        HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            Task.Delay(Timeout.Infinite, sendCancel);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }

    // A body of unknown length, written to the stream the client supplies. As with a response read from the network.
    class StreamedContent(int length) :
        HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            stream.WriteAsync(new byte[length], 0, length);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }

    class TrackingResponse(HttpStatusCode statusCode) :
        HttpResponseMessage(statusCode)
    {
        public bool Disposed { get; private set; }

        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }
    }

    static async Task<Exception?> CatchWithin(Task task, TimeSpan timeout)
    {
        var completed = await Task.WhenAny(task, Task.Delay(timeout));
        if (completed != task)
        {
            return new TimeoutException("The task did not complete.");
        }

        try
        {
            await task;
            return null;
        }
        catch (Exception exception)
        {
            return exception;
        }
    }

    // The real .NET 5 GetStringAsync and GetByteArrayAsync stop applying the timeout once the headers arrive,
    // and its GetStreamAsync does not dispose a failed response. Both were fixed in .NET 6.
    static bool IsNet5Runtime => Environment.Version.Major == 5;

    [Test]
    public async Task HttpClientGetStringAsync_AppliesTimeoutToBody()
    {
        if (IsNet5Runtime)
        {
            return;
        }
        using var httpClient = new HttpClient(
            new ResponseHandler((_, cancel) => new(HttpStatusCode.OK) {Content = new StalledContent(cancel)}));
        httpClient.Timeout = TimeSpan.FromMilliseconds(200);

        var exception = await CatchWithin(
            httpClient.GetStringAsync("https://example.com", Cancel.None),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is OperationCanceledException).IsTrue();
    }

    [Test]
    public async Task HttpClientGetByteArrayAsync_AppliesTimeoutToBody()
    {
        if (IsNet5Runtime)
        {
            return;
        }

        using var httpClient = new HttpClient(
            new ResponseHandler((_, cancel) => new(HttpStatusCode.OK) {Content = new StalledContent(cancel)}));
        httpClient.Timeout = TimeSpan.FromMilliseconds(200);

        var exception = await CatchWithin(
            httpClient.GetByteArrayAsync("https://example.com", Cancel.None),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is OperationCanceledException).IsTrue();
    }

    [Test]
    public async Task HttpClientGetStringAsync_AppliesMaxResponseContentBufferSize()
    {
        using var httpClient = new HttpClient(
            new ResponseHandler((_, _) => new(HttpStatusCode.OK) {Content = new StreamedContent(100)}));
        httpClient.MaxResponseContentBufferSize = 10;

        var exception = await CatchWithin(
            httpClient.GetStringAsync("https://example.com", Cancel.None),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is HttpRequestException).IsTrue();
    }

    [Test]
    public async Task HttpClientGetByteArrayAsync_AppliesMaxResponseContentBufferSize()
    {
        using var httpClient = new HttpClient(
            new ResponseHandler((_, _) => new(HttpStatusCode.OK) {Content = new StreamedContent(100)}));
        httpClient.MaxResponseContentBufferSize = 10;

        var exception = await CatchWithin(
            httpClient.GetByteArrayAsync("https://example.com", Cancel.None),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is HttpRequestException).IsTrue();
    }

    [Test]
    public async Task HttpClientGetAsync_NullContent()
    {
        using var httpClient = new HttpClient(
            new ResponseHandler((_, _) => new(HttpStatusCode.OK) {Content = null}));

        var text = await httpClient.GetStringAsync("https://example.com", Cancel.None);
        await Assert.That(text).IsEqualTo(string.Empty);

        var bytes = await httpClient.GetByteArrayAsync("https://example.com", Cancel.None);
        await Assert.That(bytes.Length).IsEqualTo(0);

        using var stream = await httpClient.GetStreamAsync("https://example.com", Cancel.None);
        await Assert.That(stream.ReadByte()).IsEqualTo(-1);
    }

    [Test]
    public async Task HttpClientGetStreamAsync_DisposesResponseOnFailure()
    {
        var response = new TrackingResponse(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("error")
        };
        using var httpClient = new HttpClient(new ResponseHandler((_, _) => response));

        var exception = await CatchWithin(
            httpClient.GetStreamAsync("https://example.com", Cancel.None),
            TimeSpan.FromSeconds(30));

        await Assert.That(exception is HttpRequestException).IsTrue();
        if (IsNet5Runtime)
        {
            return;
        }

        await Assert.That(response.Disposed).IsTrue();
    }
}