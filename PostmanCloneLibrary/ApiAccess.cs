using System.Text.Json;

namespace PostmanCloneLibrary;

public class ApiAccess : IApiAccess
{
    private readonly HttpClient client = new();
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

  

}
