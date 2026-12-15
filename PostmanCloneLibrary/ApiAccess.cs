using System.Diagnostics;
using System.Text;

namespace PostmanCloneLibrary;

public class ApiAccess : IApiAccess
{
    private static readonly HttpClient SharedClient = new(
        new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false
        })
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    private readonly HttpClient client;

    public ApiAccess() : this(SharedClient) { }

    public ApiAccess(HttpClient client) => this.client = client;

    public async Task<string> CallApiAsync(
        string url,
        bool formatOutput = true,
        HttpAction action = HttpAction.GET)
    {
        var response = await SendAsync(new ApiRequest(url, action));

        return formatOutput
            ? ResponseFormatter.PrettyJsonOrRaw(response.Body)
            : response.Body;
    }

    public bool IsValidUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp
                || uri.Scheme == Uri.UriSchemeHttps)
            && !string.IsNullOrEmpty(uri.Host);
    }

    public async Task<ApiResponse> SendAsync(
        ApiRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate the URL
        if (!IsValidUrl(request.Url))
        {
            throw new ArgumentException("Invalid HTTP(S) URL.");
        }

        // 2. Construct the HTTP request
        using var message = new HttpRequestMessage(
            new HttpMethod(request.Action.ToString()),
            request.Url.Trim());

        // 3. Attach the request body
        if (request.Body is not null)
        {
            message.Content = new StringContent(
                request.Body,
                Encoding.UTF8,
                request.ContentType);
        }

        // 4. Validate and apply request headers
        foreach (var header in request.Headers ?? Array.Empty<HeaderEntry>())
        {
            // Reject transport-managed headers
            if (header.Name.Equals(
                    "Content-Length",
                    StringComparison.OrdinalIgnoreCase)
                || header.Name.Equals(
                    "Transfer-Encoding",
                    StringComparison.OrdinalIgnoreCase)
                || header.Name.Equals(
                    "Host",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Transport-managed header: " + header.Name);
            }

            // Reject CR/LF characters
            if (header.Value.Contains('\r') ||
                header.Value.Contains('\n'))
            {
                throw new ArgumentException(
                    "Invalid header value.");
            }

            // Content-Type must be configured in the Body tab
            if (header.Name.Equals(
                "Content-Type",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Set Content-Type in the Body tab.");
            }

            // Apply request headers or content headers
            if (!message.Headers.TryAddWithoutValidation(
                    header.Name, header.Value)
                && (message.Content is null
                    || !message.Content.Headers.TryAddWithoutValidation(
                        header.Name, header.Value)))
            {
                throw new ArgumentException(
                    "Invalid header: " + header.Name);
            }
        }

        // 5. Start measuring execution time
        var timer = Stopwatch.StartNew();

        // 6. Send the HTTP request
        using var response = await client.SendAsync(
            message,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken);

        // 7. Read the response content
        var bytes = await response.Content
            .ReadAsByteArrayAsync(cancellationToken);

        string body = await response.Content
            .ReadAsStringAsync(cancellationToken);

        timer.Stop();

        // 8. Extract response headers
        var headers = response.Headers
            .Concat(response.Content.Headers)
            .SelectMany(h => h.Value.Select(
                v => new HeaderEntry(h.Key, v)))
            .ToList();

        // 9. Construct and return the API response
        return new ApiResponse(
            (int)response.StatusCode,
            response.ReasonPhrase ?? "",
            body,
            timer.ElapsedMilliseconds,
            bytes.Length,
            headers,
            response.Content.Headers.ContentType?.MediaType);
    }
}