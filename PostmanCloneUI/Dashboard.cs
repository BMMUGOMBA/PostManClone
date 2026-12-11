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
            //validate the API URL
        resultsText.Text = "";
        
        if(api.IsValidUrl(apiText.Text) == false)
        {
            resultsText.Text = "Invalid URL";
            return;
        }
        callApiButton.Enabled = false;
        statusLabel.Text = "Calling API...";
        try
        {
            resultsText.Text = await api.CallApiAsync(apiText.Text.Trim());
            statusLabel.Text = "Response received";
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
