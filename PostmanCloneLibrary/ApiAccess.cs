using System.Text.Json;
using System.Diagnostics;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace PostmanCloneLibrary;

public class ApiAccess : IApiAccess
{
    private static readonly HttpClient SharedClient = new(
        new HttpClientHandler {AllowAutoRedirect = false, UseCookies = false})
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    private readonly HttpClient client;
    public ApiAccess() : this(SharedClient) { }
    public ApiAccess(HttpClient client) => this.client = client;
    public async Task<string> CallApiAsync(string url, bool formatOutput = true, HttpAction action = HttpAction.GET)
    {
        var response = await client.GetAsync(url);

        if(response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync();

            

            if(formatOutput)
                 json = ResponseFormatter.PrettyJsonOrRaw(json);

            return json;
        }
        else
        {
            return $"Error: {response.StatusCode}";
        }
    }

     public bool IsValidUrl(string url)
    {
        if(string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        return Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp
                    || uri.Scheme == Uri.UriSchemeHttps)
                && !string.IsNullOrEmpty(uri.Host);
    }

    public async Task<ApiResponse> SendAsync (ApiRequest request, CancellationToken cancellationToken = default)
    {
         if (!IsValidUrl(request.Url))
        throw new ArgumentException("Invalid HTTP(S) URL.");
    using var message = new HttpRequestMessage(
        new HttpMethod(request.Action.ToString()), request.Url.Trim());
    if (request.Body is not null)
        message.Content = new StringContent(request.Body, Encoding.UTF8,
            request.ContentType);
    var timer = Stopwatch.StartNew();
    using var response = await client.SendAsync(message,
        HttpCompletionOption.ResponseContentRead, cancellationToken);
    var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
    string body = await response.Content.ReadAsStringAsync(cancellationToken);
    timer.Stop();
    var headers = response.Headers.Concat(response.Content.Headers)
        .SelectMany(h => h.Value.Select(v => new HeaderEntry(h.Key, v)))
        .ToList();
    return new ApiResponse((int)response.StatusCode,
        response.ReasonPhrase ?? "", body, timer.ElapsedMilliseconds,
        bytes.Length, headers, response.Content.Headers.ContentType?.MediaType);
    }
    

  

}
