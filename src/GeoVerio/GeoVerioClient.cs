using System.Globalization;
using System.Net.Http.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GeoVerio;

public sealed class GeoVerioClient
{
    private static readonly HttpClient Shared = new(new HttpClientHandler { AllowAutoRedirect = false })
        { Timeout = Timeout.InfiniteTimeSpan };
    private readonly string key;
    private readonly HttpClient http;
    private readonly TimeSpan timeout;

    public GeoVerioClient(string? apiKey = null, TimeSpan? timeout = null)
        : this(apiKey ?? Environment.GetEnvironmentVariable("GEOVERIO_API_KEY"),
               timeout ?? TimeSpan.FromSeconds(8), Shared) {}

    internal GeoVerioClient(string? apiKey, TimeSpan timeout, HttpClient http)
    {
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains('\n') || apiKey.Contains('\r'))
            throw new ArgumentException("Invalid GeoVerio key");
        if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout));
        this.key = apiKey.Trim();
        this.timeout = timeout;
        this.http = http;
    }

    private async Task<JsonElement> Request(string url, CancellationToken token)
    {
        using var source = CancellationTokenSource.CreateLinkedTokenSource(token);
        source.CancelAfter(timeout);
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        using var res = await http.SendAsync(req, source.Token).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
        var result = await res.Content.ReadFromJsonAsync<JsonElement>(source.Token).ConfigureAwait(false);
        if (result.ValueKind != JsonValueKind.Object) throw new JsonException("Expected object");
        return result;
    }

    public Task<JsonElement> IpAsync(string address, CancellationToken token = default)
    {
        if (!IPAddress.TryParse(address, out var parsed)) throw new ArgumentException("Invalid IP");
        return Request("https://ip.geoverio.com/v1/ip/" + Uri.EscapeDataString(parsed.ToString()), token);
    }

    public Task<JsonElement> AutocompleteAsync(string q, CancellationToken token = default) =>
        Request("https://autocomplete.geoverio.com/v1/autocomplete?q=" + Uri.EscapeDataString(q), token);

    public Task<JsonElement> TaxAsync(string address, CancellationToken token = default) =>
        Request("https://tax.geoverio.com/v1/tax?address=" + Uri.EscapeDataString(address), token);

    public Task<JsonElement> PaycheckAsync(decimal gross, string state, CancellationToken token = default) =>
        Request("https://payroll.geoverio.com/v1/paycheck/quick?gross=" +
            gross.ToString(CultureInfo.InvariantCulture) + "&state=" + Uri.EscapeDataString(state) +
            "&frequency=biweekly", token);
}
