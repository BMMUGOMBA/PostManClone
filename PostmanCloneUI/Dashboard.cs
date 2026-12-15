using PostmanCloneLibrary;

namespace PostmanCloneUI;

public partial class Dashboard : Form
{
    private readonly IApiAccess api = new ApiAccess();

    public Dashboard()
    {
        InitializeComponent();
    }

    private async void callApiButton_Click(object? sender, EventArgs e)
    {
        // Validate the API URL
        resultsText.Text = "";

        if (api.IsValidUrl(apiText.Text) == false)
        {
            resultsText.Text = "Invalid URL";
            return;
        }

        callApiButton.Enabled = false;
        statusLabel.Text = "Calling API...";

        try
        {
            // Retrieve the selected HTTP action
            var action = (HttpAction)methodCombo.SelectedItem!;

            // Construct and execute the API request
            var response = await api.SendAsync(
                new ApiRequest(apiText.Text.Trim(), action));

            resultsText.Text = ResponseFormatter.PrettyJsonOrRaw(response.Body);

            statusLabel.Text = $"{response.StatusCode} {response.ReasonPhrase} | "
                + $"{response.ElapsedMilliseconds} ms | {response.BodyBytes} bytes";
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