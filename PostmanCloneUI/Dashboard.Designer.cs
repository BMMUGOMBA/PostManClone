#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace PostmanCloneUI;

partial class Dashboard
{
    private System.ComponentModel.IContainer? components = null;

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
    private ComboBox methodCombo = null!;

    // Request editor controls
    private TabControl requestTabs = null!;
    private TextBox bodyText = null!;
    private ComboBox bodyTypeCombo = null!;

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

        // Instantiate request editor controls
        requestTabs = new TabControl();
        bodyText = new TextBox();
        bodyTypeCombo = new ComboBox();

        SuspendLayout();
        mainLayout.SuspendLayout();
        apiLayout.SuspendLayout();
        statusStrip.SuspendLayout();
        requestTabs.SuspendLayout();

        // =====================================
        // FORM SETTINGS
        // =====================================

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 11F);

        ClientSize = new Size(950, 700);
        MinimumSize = new Size(640, 550);

        BackColor = SystemColors.Control;
        StartPosition = FormStartPosition.CenterScreen;
        Name = "Dashboard";
        Text = "Postman Clone By Batsirai Mugomba";

        // =====================================
        // MAIN LAYOUT
        // =====================================

        mainLayout.Name = "mainLayout";
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Padding = new Padding(32, 18, 32, 18);

        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 5;

        mainLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100F));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 180F));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100F));

        mainLayout.TabIndex = 0;

        // =====================================
        // HEADER
        // =====================================

        headerLabel.Name = "headerLabel";
        headerLabel.AutoSize = true;
        headerLabel.Font = new Font("Segoe UI", 18F);
        headerLabel.Anchor = AnchorStyles.Left;
        headerLabel.Margin = new Padding(0, 0, 0, 16);
        headerLabel.Text = "Postman Clone";

        // =====================================
        // API REQUEST ROW
        // =====================================

        apiLayout.Name = "apiLayout";
        apiLayout.AutoSize = true;
        apiLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        apiLayout.Dock = DockStyle.Fill;
        apiLayout.Margin = new Padding(0);
        apiLayout.ColumnCount = 3;
        apiLayout.RowCount = 1;

        apiLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.AutoSize));

        apiLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100F));

        apiLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.AutoSize));

        apiLayout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        apiLayout.TabIndex = 1;

        // API label (retained but not displayed)

        apiLabel.Name = "apiLabel";
        apiLabel.AutoSize = true;
        apiLabel.Anchor = AnchorStyles.Left;
        apiLabel.Margin = new Padding(0, 0, 8, 0);
        apiLabel.Text = "API:";

        // HTTP method selector

        methodCombo.Name = "methodCombo";
        methodCombo.DropDownStyle = ComboBoxStyle.DropDownList;

        methodCombo.DataSource =
            Enum.GetValues<PostmanCloneLibrary.HttpAction>();

        methodCombo.SelectedItem =
            PostmanCloneLibrary.HttpAction.GET;

        methodCombo.MinimumSize = new Size(92, 0);
        methodCombo.Anchor = AnchorStyles.Left;
        methodCombo.Margin = new Padding(0, 0, 8, 0);
        methodCombo.TabIndex = 0;

        // API URL textbox

        apiText.Name = "apiText";
        apiText.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        apiText.Margin = new Padding(0, 0, 8, 0);
        apiText.TabIndex = 1;

        // Send button

        callApiButton.Name = "callApiButton";
        callApiButton.AutoSize = true;
        callApiButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        callApiButton.MinimumSize = new Size(64, 32);
        callApiButton.Padding = new Padding(8, 2, 8, 2);
        callApiButton.Margin = new Padding(0);
        callApiButton.Anchor = AnchorStyles.Right;
        callApiButton.Text = "Go";
        callApiButton.TabIndex = 2;
        callApiButton.UseVisualStyleBackColor = true;

        callApiButton.Click += callApiButton_Click;

        apiLayout.Controls.Add(methodCombo, 0, 0);
        apiLayout.Controls.Add(apiText, 1, 0);
        apiLayout.Controls.Add(callApiButton, 2, 0);

        // =====================================
        // REQUEST EDITOR
        // =====================================

        requestTabs.Name = "requestTabs";
        requestTabs.Dock = DockStyle.Fill;
        requestTabs.Margin = new Padding(0, 12, 0, 0);
        requestTabs.TabIndex = 2;

        // Create Body tab

        TabPage bodyTab = new TabPage("Body");

        bodyTab.Name = "bodyTab";
        bodyTab.Padding = new Padding(8);
        bodyTab.UseVisualStyleBackColor = true;

        // Body layout

        TableLayoutPanel bodyLayout = new TableLayoutPanel();

        bodyLayout.Name = "bodyLayout";
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.ColumnCount = 1;
        bodyLayout.RowCount = 2;

        bodyLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100F));

        bodyLayout.RowStyles.Add(
            new RowStyle(SizeType.AutoSize));

        bodyLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100F));

        // Body format selector

        bodyTypeCombo.Name = "bodyTypeCombo";
        bodyTypeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        bodyTypeCombo.Anchor = AnchorStyles.Left;
        bodyTypeCombo.Width = 150;
        bodyTypeCombo.Margin = new Padding(0, 0, 0, 8);

        bodyTypeCombo.Items.AddRange(new object[]
        {
            "None",
            "JSON",
            "Text",
            "XML",
            "HTML"
        });

        bodyTypeCombo.SelectedIndex = 1;
        bodyTypeCombo.TabIndex = 0;

        // Request body textbox

        bodyText.Name = "bodyText";
        bodyText.Dock = DockStyle.Fill;
        bodyText.Multiline = true;
        bodyText.AcceptsReturn = true;
        bodyText.AcceptsTab = true;
        bodyText.ScrollBars = ScrollBars.Both;
        bodyText.WordWrap = false;
        bodyText.Font = new Font("Consolas", 11F);
        bodyText.Margin = new Padding(0);
        bodyText.TabIndex = 1;

        // Assemble body editor

        bodyLayout.Controls.Add(bodyTypeCombo, 0, 0);
        bodyLayout.Controls.Add(bodyText, 0, 1);

        bodyTab.Controls.Add(bodyLayout);

        requestTabs.TabPages.Add(bodyTab);

        // =====================================
        // RESULTS LABEL
        // =====================================

        resultsLabel.Name = "resultsLabel";
        resultsLabel.AutoSize = true;
        resultsLabel.Anchor = AnchorStyles.Left;
        resultsLabel.Margin = new Padding(0, 16, 0, 6);
        resultsLabel.Text = "Results";

        // =====================================
        // RESULTS TEXTBOX
        // =====================================

        resultsText.Name = "resultsText";
        resultsText.Dock = DockStyle.Fill;
        resultsText.Margin = new Padding(0);
        resultsText.Multiline = true;
        resultsText.ReadOnly = true;
        resultsText.BackColor = SystemColors.Control;
        resultsText.ScrollBars = ScrollBars.Both;
        resultsText.WordWrap = false;
        resultsText.Font = new Font("Consolas", 11F);
        resultsText.TabIndex = 3;

        // =====================================
        // ASSEMBLE MAIN LAYOUT
        // =====================================

        mainLayout.Controls.Add(headerLabel, 0, 0);
        mainLayout.Controls.Add(apiLayout, 0, 1);
        mainLayout.Controls.Add(requestTabs, 0, 2);
        mainLayout.Controls.Add(resultsLabel, 0, 3);
        mainLayout.Controls.Add(resultsText, 0, 4);

        // =====================================
        // STATUS BAR
        // =====================================

        statusStrip.Name = "statusStrip";
        statusStrip.Dock = DockStyle.Bottom;
        statusStrip.Font = new Font("Segoe UI", 9F);

        statusLabel.Name = "statusLabel";
        statusLabel.Text = "Ready";

        statusStrip.Items.Add(statusLabel);

        // =====================================
        // ASSEMBLE FORM
        // =====================================

        Controls.Add(mainLayout);
        Controls.Add(statusStrip);

        AcceptButton = callApiButton;
        ActiveControl = apiText;

        requestTabs.ResumeLayout(false);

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