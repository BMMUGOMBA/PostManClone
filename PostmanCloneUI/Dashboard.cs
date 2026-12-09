namespace PostmanCloneUI;

public partial class Dashboard : Form
{
    public Dashboard()
    {
        InitializeComponent();

       
    }

     private void callApiButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Button clicked!");
        }
}
