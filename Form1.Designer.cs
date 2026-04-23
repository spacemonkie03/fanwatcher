namespace FanWatcher;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerLabel = new Label();
        hintLabel = new Label();
        refreshButton = new Button();
        dashboardTabs = new TabControl();
        fansTab = new TabPage();
        fanGrid = new DataGridView();
        temperaturesTab = new TabPage();
        temperatureGrid = new DataGridView();
        voltagesTab = new TabPage();
        voltageGrid = new DataGridView();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        refreshTimer = new System.Windows.Forms.Timer(components);
        dashboardTabs.SuspendLayout();
        fansTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)fanGrid).BeginInit();
        temperaturesTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)temperatureGrid).BeginInit();
        voltagesTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)voltageGrid).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // headerLabel
        // 
        headerLabel.AutoSize = true;
        headerLabel.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        headerLabel.Location = new Point(16, 14);
        headerLabel.Name = "headerLabel";
        headerLabel.Size = new Size(271, 30);
        headerLabel.TabIndex = 0;
        headerLabel.Text = "FanWatcher Board View";
        // 
        // hintLabel
        // 
        hintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hintLabel.Location = new Point(18, 52);
        hintLabel.Name = "hintLabel";
        hintLabel.Size = new Size(1044, 36);
        hintLabel.TabIndex = 1;
        hintLabel.Text = "Shows active motherboard fan headers, plus any motherboard temperatures and voltages your hardware exposes.";
        // 
        // refreshButton
        // 
        refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshButton.Location = new Point(943, 17);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(119, 32);
        refreshButton.TabIndex = 2;
        refreshButton.Text = "Refresh Now";
        refreshButton.UseVisualStyleBackColor = true;
        refreshButton.Click += refreshButton_Click;
        // 
        // dashboardTabs
        // 
        dashboardTabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dashboardTabs.Controls.Add(fansTab);
        dashboardTabs.Controls.Add(temperaturesTab);
        dashboardTabs.Controls.Add(voltagesTab);
        dashboardTabs.Location = new Point(18, 95);
        dashboardTabs.Name = "dashboardTabs";
        dashboardTabs.SelectedIndex = 0;
        dashboardTabs.Size = new Size(1044, 493);
        dashboardTabs.TabIndex = 3;
        // 
        // fansTab
        // 
        fansTab.Controls.Add(fanGrid);
        fansTab.Location = new Point(4, 24);
        fansTab.Name = "fansTab";
        fansTab.Padding = new Padding(3);
        fansTab.Size = new Size(1036, 465);
        fansTab.TabIndex = 0;
        fansTab.Text = "Active Fans";
        fansTab.UseVisualStyleBackColor = true;
        // 
        // fanGrid
        // 
        fanGrid.AllowUserToAddRows = false;
        fanGrid.AllowUserToDeleteRows = false;
        fanGrid.AllowUserToResizeRows = false;
        fanGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        fanGrid.BackgroundColor = SystemColors.Window;
        fanGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        fanGrid.Dock = DockStyle.Fill;
        fanGrid.Location = new Point(3, 3);
        fanGrid.MultiSelect = false;
        fanGrid.Name = "fanGrid";
        fanGrid.ReadOnly = true;
        fanGrid.RowHeadersVisible = false;
        fanGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        fanGrid.Size = new Size(1030, 459);
        fanGrid.TabIndex = 0;
        // 
        // temperaturesTab
        // 
        temperaturesTab.Controls.Add(temperatureGrid);
        temperaturesTab.Location = new Point(4, 24);
        temperaturesTab.Name = "temperaturesTab";
        temperaturesTab.Padding = new Padding(3);
        temperaturesTab.Size = new Size(1036, 465);
        temperaturesTab.TabIndex = 1;
        temperaturesTab.Text = "Board Temps";
        temperaturesTab.UseVisualStyleBackColor = true;
        // 
        // temperatureGrid
        // 
        temperatureGrid.AllowUserToAddRows = false;
        temperatureGrid.AllowUserToDeleteRows = false;
        temperatureGrid.AllowUserToResizeRows = false;
        temperatureGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        temperatureGrid.BackgroundColor = SystemColors.Window;
        temperatureGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        temperatureGrid.Dock = DockStyle.Fill;
        temperatureGrid.Location = new Point(3, 3);
        temperatureGrid.MultiSelect = false;
        temperatureGrid.Name = "temperatureGrid";
        temperatureGrid.ReadOnly = true;
        temperatureGrid.RowHeadersVisible = false;
        temperatureGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        temperatureGrid.Size = new Size(1030, 459);
        temperatureGrid.TabIndex = 0;
        // 
        // voltagesTab
        // 
        voltagesTab.Controls.Add(voltageGrid);
        voltagesTab.Location = new Point(4, 24);
        voltagesTab.Name = "voltagesTab";
        voltagesTab.Padding = new Padding(3);
        voltagesTab.Size = new Size(1036, 465);
        voltagesTab.TabIndex = 2;
        voltagesTab.Text = "Board Voltages";
        voltagesTab.UseVisualStyleBackColor = true;
        // 
        // voltageGrid
        // 
        voltageGrid.AllowUserToAddRows = false;
        voltageGrid.AllowUserToDeleteRows = false;
        voltageGrid.AllowUserToResizeRows = false;
        voltageGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        voltageGrid.BackgroundColor = SystemColors.Window;
        voltageGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        voltageGrid.Dock = DockStyle.Fill;
        voltageGrid.Location = new Point(3, 3);
        voltageGrid.MultiSelect = false;
        voltageGrid.Name = "voltageGrid";
        voltageGrid.ReadOnly = true;
        voltageGrid.RowHeadersVisible = false;
        voltageGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        voltageGrid.Size = new Size(1030, 459);
        voltageGrid.TabIndex = 0;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 598);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1082, 22);
        statusStrip.TabIndex = 4;
        statusStrip.Text = "statusStrip1";
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(143, 17);
        statusLabel.Text = "Waiting for first refresh...";
        // 
        // refreshTimer
        // 
        refreshTimer.Interval = 1500;
        refreshTimer.Tick += refreshTimer_Tick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1082, 620);
        Controls.Add(statusStrip);
        Controls.Add(dashboardTabs);
        Controls.Add(refreshButton);
        Controls.Add(hintLabel);
        Controls.Add(headerLabel);
        MinimumSize = new Size(980, 500);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FanWatcher";
        dashboardTabs.ResumeLayout(false);
        fansTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)fanGrid).EndInit();
        temperaturesTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)temperatureGrid).EndInit();
        voltagesTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)voltageGrid).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label headerLabel;
    private Label hintLabel;
    private Button refreshButton;
    private TabControl dashboardTabs;
    private TabPage fansTab;
    private DataGridView fanGrid;
    private TabPage temperaturesTab;
    private DataGridView temperatureGrid;
    private TabPage voltagesTab;
    private DataGridView voltageGrid;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private System.Windows.Forms.Timer refreshTimer;
}
