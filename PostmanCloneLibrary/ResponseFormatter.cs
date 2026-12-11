using System.Text.Json;

namespace PostmanCloneLibrary;

public static class ResponseFormatter
{
    public static string PrettyJsonOrRaw(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            return JsonSerializer.Serialize(doc.RootElement,
                new JsonSerializerOptions{WriteIndented = true});
        }
        catch (JsonException)
        {
            return body;
        }
    }
}