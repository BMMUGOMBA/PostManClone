namespace PostmanCloneLibrary;

public sealed record HeaderEntry(string Name , string Value);

public sealed record ApiRequest(
    string Url,
    HttpAction Action = HttpAction.GET,
    string? Body = null,
    string ContentType = "application/json",
    IReadOnlyList<HeaderEntry>? Headers = null);
public sealed record ApiResponse(
    int StatusCode,
    string ReasonPhrase,
    string Body,
    long ElapsedMilliseconds,
    int BodyBytes,
    IReadOnlyList<HeaderEntry> Headers,
    string? ContentType)
{
    public bool IsSuccess => StatusCode is >= 200 and <= 299;
}