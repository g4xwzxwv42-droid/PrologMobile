# PrologMobile

A small ASP.NET Core API that reads records from an upstream records API and returns inventory totals grouped by category.

## Configure the upstream API

The application requires an API key in the `APIKey` environment variable. It sends this value to the upstream service in the `x-api-key` request header. The app will fail to start if the variable is missing or blank. Do not commit the key to source control.

PowerShell:

```powershell
$env:APIKey = "your-api-key"
```

Bash:

```bash
export APIKey="your-api-key"
```

The upstream base URL is configured as `RecordsApi:BaseUrl` in `appsettings.json` (currently the staging URL). To override it using an environment variable:

```powershell
$env:RecordsApi__BaseUrl = "https://your-records-api.example/"
```

The upstream API is expected to accept `GET /api/records?page={page}&pageSize={pageSize}` and return either a JSON array or an object containing a `records` array. The API key is sent with every upstream request.

## Run the application

From the repository root, set `APIKey` as above, then run:

```powershell
dotnet run --project .\PrologMobile.csproj
```

Use the local address printed by `dotnet run` (or set one explicitly with `dotnet run --project .\PrologMobile.csproj --urls http://localhost:5062`). In Development, OpenAPI and Swagger UI are enabled.

### Endpoint

```http
GET /api/records/aggregation?pageSize=20
```

`pageSize` is optional and defaults to `20`; it must be greater than zero. Example:

```powershell
curl.exe "http://localhost:5062/api/records/aggregation?pageSize=20"
```

A successful response contains categories sorted by name, each with its inventory value, count of records whose quantity is positive, most recently updated record, and items sorted by ID. Upstream non-success HTTP statuses are forwarded; invalid upstream data or aggregation overflow returns `502 Bad Gateway`.

## Run the tests

From the repository root:

```powershell
dotnet test .\tests\TestProject1\TestProject1.csproj
```

The MSTest project references the application and covers aggregation transformations and overflow, as well as API response parsing, upstream error responses, malformed JSON, and cancellation behavior. No live upstream API or API key is needed to run the tests; the HTTP client is exercised with a stub message handler.

## Architecture

The HTTP boundary is isolated in `RecordsService`, which constructs upstream requests, parses either supported JSON response shape, validates records, and represents HTTP and payload failures as `RecordsResponse`. `RecordsProvider` handles pagination separately: it gathers pages, detects duplicate IDs between pages, and stops when the upstream returns a short page. `InventoryAggregationService` works on the collected, validated records and maps them into category summaries, keeping the business transformation independent of HTTP details. `RecordsController` exposes that operation over HTTP and translates service outcomes into API status codes and response bodies. Interfaces between these layers make the aggregation and client behavior testable without network calls. Models define the upstream records and output shapes; dependency injection wires the services and configured `HttpClient` in `Program.cs`.

## Assumptions and known limitations

- The upstream route, query parameter names, `x-api-key` header, and response field names follow the contract described above. Only a top-level array or an object with a `records` property is accepted.
- `lastUpdated` timestamps must be UTC (zero offset). Category matching and ordering are ordinal and case-sensitive.
- Inventory value is calculated as `price × quantity`; the available-record count counts records with quantity greater than zero, not the sum of their quantities. The most recently updated record is selected per category; timestamp ties are resolved by the lowest ID.
- Pagination assumes a final page contains fewer records than the requested page size. Duplicate IDs within a page or across pages are treated as invalid data.
- The client preserves upstream HTTP errors and handles invalid JSON/data, but does not retry transient failures. No live upstream integration tests are included, so the actual upstream contract should be confirmed against the deployed service.
- `APIKey` is required at startup even when only exercising application routes that do not need upstream data. In production, supply it through the hosting platform's secret/environment configuration rather than a checked-in settings file.
