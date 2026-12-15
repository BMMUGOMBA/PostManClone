#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace PostmanCloneUI;

partial class Dashboard
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private Label headerLabel = null!;
    private Label apiLabel = null!;
    private TextBox apiText = null!;
    private Button callApiButton = null!;
    private Label resultsLabel = null!;
    private TextBox resultsText = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;
    private TableLayoutPanel mainLayout = null!;
    private TableLayoutPanel apiLayout = null!;
    private ComboBox methodCombo = null;

    /// <summary>
    /// Initializes the form and its controls.
    /// This layout is maintained manually in VS Code.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerLabel = new Label();
        apiLabel = new Label();
        apiText = new TextBox();
        callApiButton = new Button();
        resultsLabel = new Label();
        resultsText = new TextBox();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        mainLayout = new TableLayoutPanel();
        apiLayout = new TableLayoutPanel();
        methodCombo = new ComboBox();

        SuspendLayout();
        mainLayout.SuspendLayout();
        apiLayout.SuspendLayout();
        statusStrip.SuspendLayout();

        // Form settings: logical dimensions at 96 DPI.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 11F);
        ClientSize = new Size(580, 445);
        MinimumSize = new Size(460, 340);
        BackColor = SystemColors.Control;
        StartPosition = FormStartPosition.CenterScreen;
        Name = "Dashboard";
        Text = "Postman Clone By Batsirai Mugomba";

        // Main layout: heading, API row, results label, results area.
        mainLayout.Name = "mainLayout";
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Padding = new Padding(32, 18, 32, 18);
        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 4;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.TabIndex = 0;

        // Heading.
        headerLabel.Name = "headerLabel";
        headerLabel.AutoSize = true;
        headerLabel.Font = new Font("Segoe UI", 18F);
        headerLabel.Anchor = AnchorStyles.Left;
        headerLabel.Margin = new Padding(0, 0, 0, 16);
        headerLabel.Text = "Postman Clone";

        // API row: label | flexible textbox | auto-sized button.
        apiLayout.Name = "apiLayout";
        apiLayout.AutoSize = true;
        apiLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        apiLayout.Dock = DockStyle.Fill;
        apiLayout.Margin = new Padding(0);
        apiLayout.ColumnCount = 3;
        apiLayout.RowCount = 1;
        apiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        apiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        apiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        apiLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        apiLayout.TabIndex = 1;

        apiLabel.Name = "apiLabel";
        apiLabel.AutoSize = true;
        apiLabel.Anchor = AnchorStyles.Left;
        apiLabel.Margin = new Padding(0, 0, 8, 0);
        apiLabel.Text = "API:";

        apiText.Name = "apiText";
        apiText.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        apiText.Margin = new Padding(0, 0, 8, 0);
        apiText.TabIndex = 0;

        callApiButton.Name = "callApiButton";
        callApiButton.AutoSize = true;
        callApiButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        callApiButton.MinimumSize = new Size(64, 32);
        callApiButton.Padding = new Padding(8, 2, 8, 2);
        callApiButton.Margin = new Padding(0);
        callApiButton.Anchor = AnchorStyles.Right;
        callApiButton.Text = "Go";
        callApiButton.TabIndex = 1;
        callApiButton.UseVisualStyleBackColor = true;
        // Wire the event when implementing the API call:
        callApiButton.Click += callApiButton_Click;

        //apiLayout.Controls.Add(apiLabel, 0, 0);
        apiLayout.Controls.Add(methodCombo,0,0);
        apiLayout.Controls.Add(apiText, 1, 0);
        apiLayout.Controls.Add(callApiButton, 2, 0);

        // Results label.
        resultsLabel.Name = "resultsLabel";
        resultsLabel.AutoSize = true;
        resultsLabel.Anchor = AnchorStyles.Left;
        resultsLabel.Margin = new Padding(0, 16, 0, 6);
        resultsLabel.Text = "Results";

        // Results area: fills remaining available space.
        resultsText.Name = "resultsText";
        resultsText.Dock = DockStyle.Fill;
        resultsText.Margin = new Padding(0);
        resultsText.Multiline = true;
        resultsText.ReadOnly = true;
        resultsText.BackColor = SystemColors.Control;
        resultsText.ScrollBars = ScrollBars.Both;
        resultsText.WordWrap = false;
        resultsText.TabIndex = 2;

        mainLayout.Controls.Add(headerLabel, 0, 0);
        mainLayout.Controls.Add(apiLayout, 0, 1);
        mainLayout.Controls.Add(resultsLabel, 0, 2);
        mainLayout.Controls.Add(resultsText, 0, 3);

        // Status bar.
        statusStrip.Name = "statusStrip";
        statusStrip.Dock = DockStyle.Bottom;
        statusStrip.Font = new Font("Segoe UI", 9F);
        statusLabel.Name = "statusLabel";
        statusLabel.Text = "Ready";
        statusStrip.Items.Add(statusLabel);

        //Configure combo box
        methodCombo.Name = "methodCombo";
        methodCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        methodCombo.DataSource = Enum.GetValues<PostmanCloneLibrary.HttpAction>();
        methodCombo.SelectedItem = PostmanCloneLibrary.HttpAction.GET;
        methodCombo.MinimumSize = new Size(92, 0);
        methodCombo.Anchor = AnchorStyles.Left;
        methodCombo.Margin = new Padding(0, 0, 8, 0);
        methodCombo.TabIndex = 0;
        apiText.TabIndex = 1;
        callApiButton.TabIndex = 2;

        Controls.Add(mainLayout);
        Controls.Add(statusStrip);
        AcceptButton = callApiButton;
        ActiveControl = apiText;

        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        apiLayout.ResumeLayout(false);
        apiLayout.PerformLayout();
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
