using System.Net;
using GeoVerio;

var fixture = new Fixture();
using var http = new HttpClient(fixture);
var client = new GeoVerioClient("demo", TimeSpan.FromSeconds(2), http);
await client.IpAsync("8.8.8.8");
await client.AutocompleteAsync("A & B");
await client.TaxAsync("12345");
await client.PaycheckAsync(2000, "TX");
if (!fixture.Calls.SequenceEqual(new[] {
    "https://ip.geoverio.com/v1/ip/8.8.8.8",
    "https://autocomplete.geoverio.com/v1/autocomplete?q=A%20%26%20B",
    "https://tax.geoverio.com/v1/tax?address=12345",
    "https://payroll.geoverio.com/v1/paycheck/quick?gross=2000&state=TX&frequency=biweekly"
})) throw new Exception("Unexpected endpoints");
try
{
    await client.TaxAsync("12345");
    throw new Exception("Expected HTTP error");
}
catch (HttpRequestException e) when (e.StatusCode == HttpStatusCode.TooManyRequests) {}
Console.WriteLine("Offline checks passed");

class Fixture : HttpMessageHandler
{
    public List<string> Calls = new();
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
    {
        if (req.Headers.Authorization?.ToString() != "Bearer demo") throw new Exception("Auth");
        Calls.Add(req.RequestUri.AbsoluteUri);
        var code = Calls.Count == 5 ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK;
        return Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent("{}") });
    }
}
