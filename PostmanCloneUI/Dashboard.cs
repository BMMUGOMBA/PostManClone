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
        try
        {
            //MessageBox.Show("Button clicked!");
            //apiText.Text = "Calling API";

             resultsText.Text = "Calling API ....";

            resultsText.Text = await api.CallApiAsync(apiText.Text);

            apiText.Text = "Ready";
        }
        catch(Exception ex)
        {
            resultsText.Text = "Error: " + ex.Message;
            //MessageBox.Show("System Failed!");\
            apiText.Text = "Error";

        }
            
        }

         
}
