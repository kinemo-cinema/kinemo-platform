using System.Text.Json;
using KinemoPlatform.API.Movies.Application.Internal.OutboundServices;

namespace KinemoPlatform.API.Movies.Infrastructure.External.Catalog;

public sealed class ItunesMovieCatalogClient(HttpClient http) : IMovieCatalogClient
{
    public async Task<IReadOnlyList<MovieCatalogSuggestion>> SearchAsync(string term, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(
            $"search?media=movie&entity=movie&country=US&limit=8&term={Uri.EscapeDataString(term)}", cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var suggestions = new List<MovieCatalogSuggestion>();
        if (!document.RootElement.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
            throw new JsonException("The movie catalog returned an invalid result.");
        foreach (var item in results.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("trackName", out var title) ||
                title.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(title.GetString()))
                continue;
            int? duration = item.TryGetProperty("trackTimeMillis", out var time) &&
                time.ValueKind == JsonValueKind.Number && time.TryGetInt64(out var millis)
                && millis is > 0 and <= 36000000 ? (int)Math.Ceiling(millis / 60000d) : null;
            var source = item.TryGetProperty("trackViewUrl", out var url) &&
                url.ValueKind == JsonValueKind.String ? url.GetString() : null;
            var trustedSource = Uri.TryCreate(source, UriKind.Absolute, out var uri) &&
                uri.Scheme == "https" && uri.Host == "itunes.apple.com" ? uri.AbsoluteUri : null;
            suggestions.Add(new MovieCatalogSuggestion(title.GetString()!, duration, trustedSource));
        }
        return suggestions;
    }
}
