namespace PostmanCloneLibrary.Tests;
using Xunit;

public class ResponseFormatterTests
{
    [Theory]
    [InlineData("")]
    [InlineData("<html>Hello</html>")]
    [InlineData("not json")]
    public void NonJsonIsUnchanged(string text)
    {
        Assert.Equal(text, ResponseFormatter.PrettyJsonOrRaw(text));
    }
    [Fact]
    public void JsonIsIndented()
    {
        var result = ResponseFormatter.PrettyJsonOrRaw("{\"id\":1}");
        Assert.Contains("\n", result);
        Assert.Contains("\"id\": 1", result);
    }
    [Theory]
    [InlineData("https://example.com", true)]
    [InlineData("http://localhost:5000", true)]
    [InlineData("Error", false)]
    [InlineData("file:///tmp/data", false)]
    [InlineData("", false)]
    public void ValidatesUrl(string url, bool expected)
    {
        Assert.Equal(expected, new ApiAccess().IsValidUrl(url));
    }
}