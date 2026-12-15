using PostmanCloneLibrary;

namespace PostmanCloneUI;

partial class Dashboard
{
    private readonly DataGridView headersGrid = CreateKeyValueGrid();

    private readonly DataGridView queryGrid = CreateKeyValueGrid();

    private static DataGridView CreateKeyValueGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            AllowUserToAddRows = true,
            AllowUserToDeleteRows = true
        };

        grid.Columns.Add("key", "Key");
        grid.Columns.Add("value", "Value");

        return grid;
    }

    private static List<HeaderEntry> ReadEntries(DataGridView grid)
    {
        grid.EndEdit();

        return grid.Rows.Cast<DataGridViewRow>()
            .Where(row => !row.IsNewRow)
            .Select(row => new HeaderEntry(
                Convert.ToString(row.Cells[0].Value)?.Trim() ?? "",
                Convert.ToString(row.Cells[1].Value) ?? ""))
            .Where(entry => entry.Name.Length > 0)
            .ToList();
    }

    private void AddEditorTab(string title, Control control)
    {
        var page = new TabPage(title);

        page.Controls.Add(control);

        requestTabs.TabPages.Add(page);
    }
}