namespace PostmanCloneLibrary;

public static class UrlBuilder
{
    public static string AddQuery(
        string url,
        IEnumerable<HeaderEntry> pairs)
    {
        var builder = new UriBuilder(url);

        var existing = builder.Query.TrimStart('?');

        var extra = string.Join("&", pairs.Select(p =>
            Uri.EscapeDataString(p.Name) + "=" +
            Uri.EscapeDataString(p.Value)));

        builder.Query = string.Join("&",
            new[] { existing, extra }
                .Where(s => s.Length > 0));

        return builder.Uri.AbsoluteUri;
    }
}