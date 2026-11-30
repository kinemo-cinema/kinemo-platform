using System.Net;
using System.Text.Json;
using KinemoPlatform.API.Movies.Infrastructure.External.Catalog;
using Xunit;

namespace KinemoPlatform.API.Tests;

public sealed class MovieCatalogTests
{
    [Fact]
    public async Task CatalogEncodesTermsAndRestrictsMetadata()
    {
        using var handler = new CatalogHandler("""
            {"results":[
              {"trackName":"Example","trackTimeMillis":60001,"trackViewUrl":"https://itunes.apple.com/us/movie/id1"},
              {"trackName":"Other","trackTimeMillis":-1,"trackViewUrl":"https://untrusted.example/movie"},
              {"trackName":""}
            ]}
            """);
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://itunes.apple.com/") };
        var results = await new ItunesMovieCatalogClient(http).SearchAsync("A & B", CancellationToken.None);
        Assert.Equal(2, results.Count);
        Assert.Equal(2, results[0].DurationMinutes);
        Assert.NotNull(results[0].SourceUrl);
        Assert.Null(results[1].DurationMinutes);
        Assert.Null(results[1].SourceUrl);
        Assert.Contains("term=A%20%26%20B", handler.Request!.AbsoluteUri);
        Assert.Contains("entity=movie", handler.Request.AbsoluteUri);
    }

    [Fact]
    public async Task CatalogRejectsMalformedProviderResponse()
    {
        using var handler = new CatalogHandler("{}");
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://itunes.apple.com/") };
        await Assert.ThrowsAsync<JsonException>(() =>
            new ItunesMovieCatalogClient(http).SearchAsync("Example", CancellationToken.None));
    }

    private sealed class CatalogHandler(string body) : HttpMessageHandler
    {
        public Uri? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
        }
    }
}
