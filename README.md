# GeoVerio for .NET

Use the .NET 8 SDK. Set GEOVERIO_API_KEY in the server environment. Run `dotnet run --project tests` for offline checks and `dotnet pack src/GeoVerio -c Release -o packages` to build GeoVerio 0.1.1. Reference the project or use the built package in your local NuGet feed.

```csharp
using GeoVerio;

var client = new GeoVerioClient();
var report = await client.IpAsync("8.8.8.8");
var matches = await client.AutocompleteAsync("100 Main St");
var rate = await client.TaxAsync("95928");
var estimate = await client.PaycheckAsync(2000m, "TX");
```

Each response is a JsonElement. PaycheckAsync assumes biweekly gross pay. Optional constructor parameters apiKey and timeout override the environment key and eight-second default. Pass a CancellationToken to any method. Inspect HttpRequestException.StatusCode for HTTP failures and handle cancellation and JsonException separately.

[API documentation](https://www.geoverio.com/docs)

## License

Version 0.1.1 is distributed under the [MIT License](LICENSE).
