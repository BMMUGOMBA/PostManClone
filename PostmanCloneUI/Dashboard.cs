using PostmanCloneLibrary;

namespace PostmanCloneUI;

public partial class Dashboard : Form
{
    private readonly IApiAccess api = new ApiAccess();

    public Dashboard()
    {
        InitializeComponent();

        AddEditorTab("Headers", headersGrid);
        AddEditorTab("Params", queryGrid);
    }

    private async void callApiButton_Click(object? sender, EventArgs e)
    {
        resultsText.Text = "";

        // Validate the original URL
        if (api.IsValidUrl(apiText.Text) == false)
        {
            resultsText.Text = "Invalid URL";
            return;
        }

        callApiButton.Enabled = false;
        statusLabel.Text = "Calling API...";

        try
        {
            // Retrieve HTTP method
            var action = (HttpAction)methodCombo.SelectedItem!;

            // Retrieve content type
            string type = bodyTypeCombo.Text;

            // Retrieve request body
            string? body = type == "None"
                ? null
                : bodyText.Text;

            // Construct URL with query parameters
            var url = UrlBuilder.AddQuery(
                apiText.Text.Trim(),
                ReadEntries(queryGrid));

            // Construct the API request
            var request = new ApiRequest(
                url,
                action,
                body,
                body is null ? "application/json" : type,
                ReadEntries(headersGrid)
            );

            // Execute request
            var response = await api.SendAsync(request);

            // Display response
            resultsText.Text =
                ResponseFormatter.PrettyJsonOrRaw(response.Body);

            // Display response metadata
            statusLabel.Text =
                $"{response.StatusCode} {response.ReasonPhrase} | "
                + $"{response.ElapsedMilliseconds} ms | "
                + $"{response.BodyBytes} bytes";
        }
        catch (Exception ex)
        {
            resultsText.Text = "Error: " + ex.Message;
            statusLabel.Text = "Error";
        }
        finally
        {
            callApiButton.Enabled = true;
        }
    }
}