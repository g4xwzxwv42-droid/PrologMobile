using System.Net;
using System.Text;
using PrologMobile.Services;

namespace TestProject1;

[TestClass]
public sealed class RecordsServiceTests
{
    [TestMethod]
    public async Task GetRecordsAsync_DeserializesWrappedPayloadAndBuildsPagedRequest()
    {
        const string responseBody = """
            {"records":[{"id":7,"name":"Widget","category":"Tools","price":2.50,"quantity":3,"lastUpdated":"2025-01-02T03:00:00Z"}]}
            """;
        string? requestPathAndQuery = null;
        using var client = CreateClient((request, _) =>
        {
            requestPathAndQuery = request.RequestUri!.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            });
        });
        var service = new RecordsService(client);

        var result = await service.GetRecordsAsync(page: 2, pageSize: 5);

        Assert.IsTrue(result.IsSuccessful);
        Assert.AreEqual("/api/records?page=2&pageSize=5", requestPathAndQuery);
        Assert.IsNotNull(result.Records);
        Assert.AreEqual(1, result.Records.Count);
        Assert.AreEqual(7, result.Records[0].Id);
        Assert.AreEqual("Widget", result.Records[0].Name);
        Assert.AreEqual(2.50m, result.Records[0].Price);
        Assert.AreEqual(DateTimeOffset.Parse("2025-01-02T03:00:00Z"), result.Records[0].LastUpdated);
        Assert.IsNull(result.ResponseBody);
        Assert.AreEqual(0, result.ValidationErrors.Count);
    }

    [TestMethod]
    public async Task GetRecordsAsync_WhenServerReturnsError_PreservesStatusAndBodyWithoutThrowing()
    {
        const string responseBody = "upstream unavailable";
        using var client = CreateClient((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            Content = new StringContent(responseBody)
        }));
        var service = new RecordsService(client);

        var result = await service.GetRecordsAsync();

        Assert.IsFalse(result.IsSuccessful);
        Assert.AreEqual(HttpStatusCode.ServiceUnavailable, result.StatusCode);
        Assert.IsNull(result.Records);
        Assert.AreEqual(responseBody, result.ResponseBody);
        Assert.AreEqual(0, result.ValidationErrors.Count);
    }

    [TestMethod]
    public async Task GetRecordsAsync_WhenSuccessfulResponseIsMalformed_ReturnsValidationError()
    {
        const string responseBody = "{not-json";
        using var client = CreateClient((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(responseBody)
        }));
        var service = new RecordsService(client);

        var result = await service.GetRecordsAsync();

        Assert.IsFalse(result.IsSuccessful);
        Assert.AreEqual(HttpStatusCode.OK, result.StatusCode);
        Assert.IsNull(result.Records);
        Assert.AreEqual(responseBody, result.ResponseBody);
        Assert.AreEqual(1, result.ValidationErrors.Count);
        Assert.IsTrue(result.ValidationErrors[0].StartsWith(
            "The successful response did not contain a valid records array:",
            StringComparison.Ordinal));
    }

    [TestMethod]
    public async Task GetRecordsAsync_WhenRequestIsCancelled_PropagatesCancellation()
    {
        using var client = CreateClient((_, cancellationToken) =>
            Task.FromCanceled<HttpResponseMessage>(cancellationToken));
        var service = new RecordsService(client);
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await service.GetRecordsAsync(cancellationToken: cancellationSource.Token));
    }

    private static HttpClient CreateClient(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync) =>
        new(new DelegateHttpMessageHandler(sendAsync))
        {
            BaseAddress = new Uri("https://records.test/")
        };

    private sealed class DelegateHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) => sendAsync(request, cancellationToken);
    }
}
