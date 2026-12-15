var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Health check
app.MapGet("/", () => Results.Ok(new
{
    status = "Running",
    service = "Postman Clone Test Server"
}));

// Echo endpoint
app.MapMethods("/echo", new[]
{
    "GET",
    "POST",
    "PUT",
    "PATCH",
    "DELETE",
    "HEAD",
    "OPTIONS"
},
async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);

    string body = await reader.ReadToEndAsync();

    var query = request.Query.ToDictionary(
        p => p.Key,
        p => p.Value.ToArray());

    // Only echo known, non-sensitive test headers
    var allowedHeaders = new[]
    {
        "Accept",
        "X-Lab",
        "Content-Type",
        "User-Agent"
    };

    var headers = request.Headers
        .Where(h => allowedHeaders.Contains(
            h.Key,
            StringComparer.OrdinalIgnoreCase))
        .ToDictionary(
            h => h.Key,
            h => h.Value.ToArray());

    return Results.Ok(new
    {
        method = request.Method,
        path = request.Path.Value,
        rawQuery = request.QueryString.Value,
        query,
        headers,
        contentType = request.ContentType,
        body
    });
});

app.Run();