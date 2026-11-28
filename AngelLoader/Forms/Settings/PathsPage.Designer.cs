#define FenGen_DesignerSource

namespace AngelLoader.Forms;

sealed partial class PathsPage
{
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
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

    #region Component Designer generated code

#if DEBUG
    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
            this.PagePanel = new AngelLoader.Forms.CustomControls.PanelCustom();
            this.ActualPathsPanel = new AngelLoader.Forms.CustomControls.PanelCustom();
            this.FMArchivePathsGroupBox = new AngelLoader.Forms.CustomControls.DarkGroupBox();
            this.IncludeSubfoldersCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.AddFMArchivePathButton = new AngelLoader.Forms.CustomControls.DarkButton();
            this.RemoveFMArchivePathButton = new AngelLoader.Forms.CustomControls.DarkButton();
            this.FMArchivePathsListBox = new AngelLoader.Forms.CustomControls.DarkListBox();
            this.LayoutFLP = new AngelLoader.Forms.CustomControls.FlowLayoutPanelCustom();
            this.BackupGroupBox = new AngelLoader.Forms.CustomControls.DarkGroupBox();
            this.BackupPathPanel = new AngelLoader.Forms.CustomControls.PanelCustom();
            this.BackupPathTDMHelpLabel = new AngelLoader.Forms.CustomControls.DarkLabel();
            this.BackupPathHelpLabel = new AngelLoader.Forms.CustomControls.DarkLabel();
            this.BackupPathTextBox = new AngelLoader.Forms.CustomControls.DarkTextBox();
            this.BackupPathBrowseButton = new AngelLoader.Forms.CustomControls.DarkButton();
            this.SteamOptionsGroupBox = new AngelLoader.Forms.CustomControls.DarkGroupBox();
            this.LaunchTheseGamesThroughSteamPanel = new AngelLoader.Forms.CustomControls.PanelCustom();
            this.LaunchTheseGamesThroughSteamCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.Thief1UseSteamCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.T1RUseSteamCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.SS2UseSteamCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.Thief3UseSteamCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.Thief2UseSteamCheckBox = new AngelLoader.Forms.CustomControls.DarkCheckBox();
            this.SteamExeLabel = new AngelLoader.Forms.CustomControls.DarkLabel();
            this.SteamExeTextBox = new AngelLoader.Forms.CustomControls.DarkTextBox();
            this.SteamExeBrowseButton = new AngelLoader.Forms.CustomControls.StandardButton();
            this.PathsToGameExesGroupBox = new AngelLoader.Forms.CustomControls.DarkGroupBox();
            this.GameRequirementsPanel = new AngelLoader.Forms.CustomControls.PanelCustom();
            this.GameRequirementsLabel = new AngelLoader.Forms.CustomControls.DarkLabel();
            this.BackupHelpTDMPictureBox = new System.Windows.Forms.PictureBox();
            this.BackupHelpPictureBox = new System.Windows.Forms.PictureBox();
            this.PagePanel.SuspendLayout();
            this.ActualPathsPanel.SuspendLayout();
            this.FMArchivePathsGroupBox.SuspendLayout();
            this.LayoutFLP.SuspendLayout();
            this.BackupGroupBox.SuspendLayout();
            this.BackupPathPanel.SuspendLayout();
            this.SteamOptionsGroupBox.SuspendLayout();
            this.LaunchTheseGamesThroughSteamPanel.SuspendLayout();
            this.PathsToGameExesGroupBox.SuspendLayout();
            this.GameRequirementsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BackupHelpTDMPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackupHelpPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // PagePanel
            // 
            this.PagePanel.AutoScroll = true;
            this.PagePanel.AutoScrollMinSize = new System.Drawing.Size(432, 0);
            this.PagePanel.Controls.Add(this.ActualPathsPanel);
            this.PagePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PagePanel.Location = new System.Drawing.Point(0, 0);
            this.PagePanel.Name = "PagePanel";
            this.PagePanel.Size = new System.Drawing.Size(440, 959);
            this.PagePanel.TabIndex = 3;
            // 
            // ActualPathsPanel
            // 
            this.ActualPathsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ActualPathsPanel.Controls.Add(this.FMArchivePathsGroupBox);
            this.ActualPathsPanel.Controls.Add(this.LayoutFLP);
            this.ActualPathsPanel.Controls.Add(this.PathsToGameExesGroupBox);
            this.ActualPathsPanel.Location = new System.Drawing.Point(0, 0);
            this.ActualPathsPanel.MinimumSize = new System.Drawing.Size(440, 0);
            this.ActualPathsPanel.Name = "ActualPathsPanel";
            this.ActualPathsPanel.Size = new System.Drawing.Size(440, 952);
            this.ActualPathsPanel.TabIndex = 4;
            // 
            // FMArchivePathsGroupBox
            // 
            this.FMArchivePathsGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FMArchivePathsGroupBox.Controls.Add(this.IncludeSubfoldersCheckBox);
            this.FMArchivePathsGroupBox.Controls.Add(this.AddFMArchivePathButton);
            this.FMArchivePathsGroupBox.Controls.Add(this.RemoveFMArchivePathButton);
            this.FMArchivePathsGroupBox.Controls.Add(this.FMArchivePathsListBox);
            this.FMArchivePathsGroupBox.Location = new System.Drawing.Point(8, 92);
            this.FMArchivePathsGroupBox.MinimumSize = new System.Drawing.Size(424, 0);
            this.FMArchivePathsGroupBox.Name = "FMArchivePathsGroupBox";
            this.FMArchivePathsGroupBox.Size = new System.Drawing.Size(424, 258);
            this.FMArchivePathsGroupBox.TabIndex = 3;
            this.FMArchivePathsGroupBox.TabStop = false;
            this.FMArchivePathsGroupBox.Text = "FM archive paths";
            // 
            // IncludeSubfoldersCheckBox
            // 
            this.IncludeSubfoldersCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.IncludeSubfoldersCheckBox.AutoSize = true;
            this.IncludeSubfoldersCheckBox.Location = new System.Drawing.Point(16, 224);
            this.IncludeSubfoldersCheckBox.Name = "IncludeSubfoldersCheckBox";
            this.IncludeSubfoldersCheckBox.Size = new System.Drawing.Size(112, 17);
            this.IncludeSubfoldersCheckBox.TabIndex = 1;
            this.IncludeSubfoldersCheckBox.Text = "Include subfolders";
            // 
            // AddFMArchivePathButton
            // 
            this.AddFMArchivePathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.AddFMArchivePathButton.Location = new System.Drawing.Point(386, 224);
            this.AddFMArchivePathButton.Name = "AddFMArchivePathButton";
            this.AddFMArchivePathButton.Size = new System.Drawing.Size(23, 23);
            this.AddFMArchivePathButton.TabIndex = 3;
            this.AddFMArchivePathButton.PaintCustom += new System.EventHandler<System.Windows.Forms.PaintEventArgs>(this.AddFMArchivePathButton_Paint);
            // 
            // RemoveFMArchivePathButton
            // 
            this.RemoveFMArchivePathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.RemoveFMArchivePathButton.Location = new System.Drawing.Point(362, 224);
            this.RemoveFMArchivePathButton.Name = "RemoveFMArchivePathButton";
            this.RemoveFMArchivePathButton.Size = new System.Drawing.Size(23, 23);
            this.RemoveFMArchivePathButton.TabIndex = 2;
            this.RemoveFMArchivePathButton.PaintCustom += new System.EventHandler<System.Windows.Forms.PaintEventArgs>(this.RemoveFMArchivePathButton_Paint);
            // 
            // FMArchivePathsListBox
            // 
            this.FMArchivePathsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FMArchivePathsListBox.Location = new System.Drawing.Point(16, 24);
            this.FMArchivePathsListBox.MultiSelect = false;
            this.FMArchivePathsListBox.Name = "FMArchivePathsListBox";
            this.FMArchivePathsListBox.Size = new System.Drawing.Size(392, 199);
            this.FMArchivePathsListBox.TabIndex = 0;
            // 
            // LayoutFLP
            // 
            this.LayoutFLP.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LayoutFLP.Controls.Add(this.BackupGroupBox);
            this.LayoutFLP.Controls.Add(this.SteamOptionsGroupBox);
            this.LayoutFLP.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.LayoutFLP.Location = new System.Drawing.Point(0, 359);
            this.LayoutFLP.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.LayoutFLP.Name = "LayoutFLP";
            this.LayoutFLP.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.LayoutFLP.Size = new System.Drawing.Size(440, 329);
            this.LayoutFLP.TabIndex = 4;
            this.LayoutFLP.WrapContents = false;
            this.LayoutFLP.Layout += new System.Windows.Forms.LayoutEventHandler(this.LayoutFLP_Layout);
            // 
            // BackupGroupBox
            // 
            this.BackupGroupBox.Controls.Add(this.BackupPathPanel);
            this.BackupGroupBox.Location = new System.Drawing.Point(8, 3);
            this.BackupGroupBox.MinimumSize = new System.Drawing.Size(424, 0);
            this.BackupGroupBox.Name = "BackupGroupBox";
            this.BackupGroupBox.Size = new System.Drawing.Size(424, 109);
            this.BackupGroupBox.TabIndex = 2;
            this.BackupGroupBox.TabStop = false;
            this.BackupGroupBox.Text = "Backup path";
            // 
            // BackupPathPanel
            // 
            this.BackupPathPanel.AutoScroll = true;
            this.BackupPathPanel.Controls.Add(this.BackupHelpTDMPictureBox);
            this.BackupPathPanel.Controls.Add(this.BackupPathTDMHelpLabel);
            this.BackupPathPanel.Controls.Add(this.BackupHelpPictureBox);
            this.BackupPathPanel.Controls.Add(this.BackupPathHelpLabel);
            this.BackupPathPanel.Controls.Add(this.BackupPathTextBox);
            this.BackupPathPanel.Controls.Add(this.BackupPathBrowseButton);
            this.BackupPathPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BackupPathPanel.Location = new System.Drawing.Point(3, 16);
            this.BackupPathPanel.Margin = new System.Windows.Forms.Padding(0);
            this.BackupPathPanel.Name = "BackupPathPanel";
            this.BackupPathPanel.Size = new System.Drawing.Size(418, 90);
            this.BackupPathPanel.TabIndex = 4;
            // 
            // BackupPathTDMHelpLabel
            // 
            this.BackupPathTDMHelpLabel.AutoSize = true;
            this.BackupPathTDMHelpLabel.Location = new System.Drawing.Point(32, 64);
            this.BackupPathTDMHelpLabel.MaximumSize = new System.Drawing.Size(380, 0);
            this.BackupPathTDMHelpLabel.Name = "BackupPathTDMHelpLabel";
            this.BackupPathTDMHelpLabel.Size = new System.Drawing.Size(121, 13);
            this.BackupPathTDMHelpLabel.TabIndex = 6;
            this.BackupPathTDMHelpLabel.Text = "[multi line help message]";
            this.BackupPathTDMHelpLabel.TextChanged += new System.EventHandler(this.BackupPathHelpLabel_TextChanged);
            // 
            // BackupPathHelpLabel
            // 
            this.BackupPathHelpLabel.AutoSize = true;
            this.BackupPathHelpLabel.Location = new System.Drawing.Point(32, 40);
            this.BackupPathHelpLabel.MaximumSize = new System.Drawing.Size(380, 0);
            this.BackupPathHelpLabel.Name = "BackupPathHelpLabel";
            this.BackupPathHelpLabel.Size = new System.Drawing.Size(121, 13);
            this.BackupPathHelpLabel.TabIndex = 6;
            this.BackupPathHelpLabel.Text = "[multi line help message]";
            this.BackupPathHelpLabel.TextChanged += new System.EventHandler(this.BackupPathHelpLabel_TextChanged);
            // 
            // BackupPathTextBox
            // 
            this.BackupPathTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BackupPathTextBox.Location = new System.Drawing.Point(13, 8);
            this.BackupPathTextBox.Name = "BackupPathTextBox";
            this.BackupPathTextBox.Size = new System.Drawing.Size(321, 20);
            this.BackupPathTextBox.TabIndex = 1;
            // 
            // BackupPathBrowseButton
            // 
            this.BackupPathBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BackupPathBrowseButton.Location = new System.Drawing.Point(333, 7);
            this.BackupPathBrowseButton.Name = "BackupPathBrowseButton";
            this.BackupPathBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.BackupPathBrowseButton.TabIndex = 2;
            this.BackupPathBrowseButton.Text = "Browse...";
            // 
            // SteamOptionsGroupBox
            // 
            this.SteamOptionsGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SteamOptionsGroupBox.Controls.Add(this.LaunchTheseGamesThroughSteamPanel);
            this.SteamOptionsGroupBox.Controls.Add(this.SteamExeLabel);
            this.SteamOptionsGroupBox.Controls.Add(this.SteamExeTextBox);
            this.SteamOptionsGroupBox.Controls.Add(this.SteamExeBrowseButton);
            this.SteamOptionsGroupBox.Location = new System.Drawing.Point(8, 124);
            this.SteamOptionsGroupBox.Margin = new System.Windows.Forms.Padding(3, 9, 3, 3);
            this.SteamOptionsGroupBox.Name = "SteamOptionsGroupBox";
            this.SteamOptionsGroupBox.Size = new System.Drawing.Size(424, 188);
            this.SteamOptionsGroupBox.TabIndex = 5;
            this.SteamOptionsGroupBox.TabStop = false;
            this.SteamOptionsGroupBox.Text = "Steam options";
            // 
            // LaunchTheseGamesThroughSteamPanel
            // 
            this.LaunchTheseGamesThroughSteamPanel.Controls.Add(this.LaunchTheseGamesThroughSteamCheckBox);
            this.LaunchTheseGamesThroughSteamPanel.Controls.Add(this.Thief1UseSteamCheckBox);
            this.LaunchTheseGamesThroughSteamPanel.Controls.Add(this.T1RUseSteamCheckBox);
            this.LaunchTheseGamesThroughSteamPanel.Controls.Add(this.SS2UseSteamCheckBox);
            this.LaunchTheseGamesThroughSteamPanel.Controls.Add(this.Thief3UseSteamCheckBox);
            this.LaunchTheseGamesThroughSteamPanel.Controls.Add(this.Thief2UseSteamCheckBox);
            this.LaunchTheseGamesThroughSteamPanel.Enabled = false;
            this.LaunchTheseGamesThroughSteamPanel.Location = new System.Drawing.Point(16, 72);
            this.LaunchTheseGamesThroughSteamPanel.Name = "LaunchTheseGamesThroughSteamPanel";
            this.LaunchTheseGamesThroughSteamPanel.Size = new System.Drawing.Size(392, 112);
            this.LaunchTheseGamesThroughSteamPanel.TabIndex = 7;
            // 
            // LaunchTheseGamesThroughSteamCheckBox
            // 
            this.LaunchTheseGamesThroughSteamCheckBox.AutoSize = true;
            this.LaunchTheseGamesThroughSteamCheckBox.Checked = true;
            this.LaunchTheseGamesThroughSteamCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LaunchTheseGamesThroughSteamCheckBox.Location = new System.Drawing.Point(0, 0);
            this.LaunchTheseGamesThroughSteamCheckBox.Name = "LaunchTheseGamesThroughSteamCheckBox";
            this.LaunchTheseGamesThroughSteamCheckBox.Size = new System.Drawing.Size(238, 17);
            this.LaunchTheseGamesThroughSteamCheckBox.TabIndex = 0;
            this.LaunchTheseGamesThroughSteamCheckBox.Text = "If Steam exists, use it to launch these games:";
            // 
            // Thief1UseSteamCheckBox
            // 
            this.Thief1UseSteamCheckBox.AutoSize = true;
            this.Thief1UseSteamCheckBox.Checked = true;
            this.Thief1UseSteamCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Thief1UseSteamCheckBox.Location = new System.Drawing.Point(8, 24);
            this.Thief1UseSteamCheckBox.Name = "Thief1UseSteamCheckBox";
            this.Thief1UseSteamCheckBox.Size = new System.Drawing.Size(59, 17);
            this.Thief1UseSteamCheckBox.TabIndex = 1;
            this.Thief1UseSteamCheckBox.Text = "Thief 1";
            // 
            // T1RUseSteamCheckBox
            // 
            this.T1RUseSteamCheckBox.AutoSize = true;
            this.T1RUseSteamCheckBox.Checked = true;
            this.T1RUseSteamCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.T1RUseSteamCheckBox.Location = new System.Drawing.Point(8, 88);
            this.T1RUseSteamCheckBox.Name = "T1RUseSteamCheckBox";
            this.T1RUseSteamCheckBox.Size = new System.Drawing.Size(119, 17);
            this.T1RUseSteamCheckBox.TabIndex = 5;
            this.T1RUseSteamCheckBox.Text = "Thief 1 Remastered";
            // 
            // SS2UseSteamCheckBox
            // 
            this.SS2UseSteamCheckBox.AutoSize = true;
            this.SS2UseSteamCheckBox.Checked = true;
            this.SS2UseSteamCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.SS2UseSteamCheckBox.Location = new System.Drawing.Point(8, 72);
            this.SS2UseSteamCheckBox.Name = "SS2UseSteamCheckBox";
            this.SS2UseSteamCheckBox.Size = new System.Drawing.Size(103, 17);
            this.SS2UseSteamCheckBox.TabIndex = 4;
            this.SS2UseSteamCheckBox.Text = "System Shock 2";
            // 
            // Thief3UseSteamCheckBox
            // 
            this.Thief3UseSteamCheckBox.AutoSize = true;
            this.Thief3UseSteamCheckBox.Checked = true;
            this.Thief3UseSteamCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Thief3UseSteamCheckBox.Location = new System.Drawing.Point(8, 56);
            this.Thief3UseSteamCheckBox.Name = "Thief3UseSteamCheckBox";
            this.Thief3UseSteamCheckBox.Size = new System.Drawing.Size(59, 17);
            this.Thief3UseSteamCheckBox.TabIndex = 3;
            this.Thief3UseSteamCheckBox.Text = "Thief 3";
            // 
            // Thief2UseSteamCheckBox
            // 
            this.Thief2UseSteamCheckBox.AutoSize = true;
            this.Thief2UseSteamCheckBox.Checked = true;
            this.Thief2UseSteamCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Thief2UseSteamCheckBox.Location = new System.Drawing.Point(8, 40);
            this.Thief2UseSteamCheckBox.Name = "Thief2UseSteamCheckBox";
            this.Thief2UseSteamCheckBox.Size = new System.Drawing.Size(59, 17);
            this.Thief2UseSteamCheckBox.TabIndex = 2;
            this.Thief2UseSteamCheckBox.Text = "Thief 2";
            // 
            // SteamExeLabel
            // 
            this.SteamExeLabel.AutoSize = true;
            this.SteamExeLabel.Location = new System.Drawing.Point(16, 24);
            this.SteamExeLabel.Name = "SteamExeLabel";
            this.SteamExeLabel.Size = new System.Drawing.Size(178, 13);
            this.SteamExeLabel.TabIndex = 0;
            this.SteamExeLabel.Text = "Path to Steam executable (optional):";
            // 
            // SteamExeTextBox
            // 
            this.SteamExeTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SteamExeTextBox.Location = new System.Drawing.Point(16, 40);
            this.SteamExeTextBox.Name = "SteamExeTextBox";
            this.SteamExeTextBox.Size = new System.Drawing.Size(320, 20);
            this.SteamExeTextBox.TabIndex = 1;
            // 
            // SteamExeBrowseButton
            // 
            this.SteamExeBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.SteamExeBrowseButton.Location = new System.Drawing.Point(336, 39);
            this.SteamExeBrowseButton.Name = "SteamExeBrowseButton";
            this.SteamExeBrowseButton.TabIndex = 2;
            this.SteamExeBrowseButton.Text = "Browse...";
            // 
            // PathsToGameExesGroupBox
            // 
            this.PathsToGameExesGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PathsToGameExesGroupBox.Controls.Add(this.GameRequirementsPanel);
            this.PathsToGameExesGroupBox.Location = new System.Drawing.Point(8, 8);
            this.PathsToGameExesGroupBox.MinimumSize = new System.Drawing.Size(424, 0);
            this.PathsToGameExesGroupBox.Name = "PathsToGameExesGroupBox";
            this.PathsToGameExesGroupBox.Size = new System.Drawing.Size(424, 72);
            this.PathsToGameExesGroupBox.TabIndex = 0;
            this.PathsToGameExesGroupBox.TabStop = false;
            this.PathsToGameExesGroupBox.Text = "Paths to game executables";
            // 
            // GameRequirementsPanel
            // 
            this.GameRequirementsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GameRequirementsPanel.AutoScroll = true;
            this.GameRequirementsPanel.Controls.Add(this.GameRequirementsLabel);
            this.GameRequirementsPanel.Location = new System.Drawing.Point(16, 24);
            this.GameRequirementsPanel.Name = "GameRequirementsPanel";
            this.GameRequirementsPanel.Size = new System.Drawing.Size(392, 32);
            this.GameRequirementsPanel.TabIndex = 12;
            // 
            // GameRequirementsLabel
            // 
            this.GameRequirementsLabel.AutoSize = true;
            this.GameRequirementsLabel.Location = new System.Drawing.Point(0, 0);
            this.GameRequirementsLabel.Name = "GameRequirementsLabel";
            this.GameRequirementsLabel.Size = new System.Drawing.Size(273, 26);
            this.GameRequirementsLabel.TabIndex = 0;
            this.GameRequirementsLabel.Text = "* Thief 1, Thief 2 and System Shock 2 require NewDark.\r\n* Thief 3 requires the Sn" +
    "eaky Upgrade 1.1.9.1 or above.";
            this.GameRequirementsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BackupHelpTDMPictureBox
            // 
            this.BackupHelpTDMPictureBox.Location = new System.Drawing.Point(13, 64);
            this.BackupHelpTDMPictureBox.Name = "BackupHelpTDMPictureBox";
            this.BackupHelpTDMPictureBox.Size = new System.Drawing.Size(16, 16);
            this.BackupHelpTDMPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.BackupHelpTDMPictureBox.TabIndex = 7;
            this.BackupHelpTDMPictureBox.TabStop = false;
            // 
            // BackupHelpPictureBox
            // 
            this.BackupHelpPictureBox.Location = new System.Drawing.Point(13, 40);
            this.BackupHelpPictureBox.Name = "BackupHelpPictureBox";
            this.BackupHelpPictureBox.Size = new System.Drawing.Size(16, 16);
            this.BackupHelpPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.BackupHelpPictureBox.TabIndex = 7;
            this.BackupHelpPictureBox.TabStop = false;
            // 
            // PathsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PagePanel);
            this.Name = "PathsPage";
            this.Size = new System.Drawing.Size(440, 959);
            this.PagePanel.ResumeLayout(false);
            this.ActualPathsPanel.ResumeLayout(false);
            this.FMArchivePathsGroupBox.ResumeLayout(false);
            this.FMArchivePathsGroupBox.PerformLayout();
            this.LayoutFLP.ResumeLayout(false);
            this.BackupGroupBox.ResumeLayout(false);
            this.BackupPathPanel.ResumeLayout(false);
            this.BackupPathPanel.PerformLayout();
            this.SteamOptionsGroupBox.ResumeLayout(false);
            this.SteamOptionsGroupBox.PerformLayout();
            this.LaunchTheseGamesThroughSteamPanel.ResumeLayout(false);
            this.LaunchTheseGamesThroughSteamPanel.PerformLayout();
            this.PathsToGameExesGroupBox.ResumeLayout(false);
            this.GameRequirementsPanel.ResumeLayout(false);
            this.GameRequirementsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BackupHelpTDMPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackupHelpPictureBox)).EndInit();
            this.ResumeLayout(false);

    }
#endif

    #endregion

    internal AngelLoader.Forms.CustomControls.PanelCustom PagePanel;
    internal AngelLoader.Forms.CustomControls.DarkGroupBox BackupGroupBox;
    internal AngelLoader.Forms.CustomControls.DarkButton BackupPathBrowseButton;
    internal AngelLoader.Forms.CustomControls.DarkTextBox BackupPathTextBox;
    internal AngelLoader.Forms.CustomControls.DarkGroupBox PathsToGameExesGroupBox;
    internal AngelLoader.Forms.CustomControls.PanelCustom GameRequirementsPanel;
    internal AngelLoader.Forms.CustomControls.DarkLabel GameRequirementsLabel;
    internal AngelLoader.Forms.CustomControls.DarkGroupBox FMArchivePathsGroupBox;
    internal AngelLoader.Forms.CustomControls.DarkCheckBox IncludeSubfoldersCheckBox;
    internal AngelLoader.Forms.CustomControls.DarkButton AddFMArchivePathButton;
    internal AngelLoader.Forms.CustomControls.DarkButton RemoveFMArchivePathButton;
    internal AngelLoader.Forms.CustomControls.DarkListBox FMArchivePathsListBox;
    internal AngelLoader.Forms.CustomControls.PanelCustom ActualPathsPanel;
    internal AngelLoader.Forms.CustomControls.DarkLabel SteamExeLabel;
    internal AngelLoader.Forms.CustomControls.DarkTextBox SteamExeTextBox;
    internal AngelLoader.Forms.CustomControls.StandardButton SteamExeBrowseButton;
    internal AngelLoader.Forms.CustomControls.DarkGroupBox SteamOptionsGroupBox;
    internal AngelLoader.Forms.CustomControls.DarkCheckBox Thief3UseSteamCheckBox;
    internal AngelLoader.Forms.CustomControls.DarkCheckBox Thief2UseSteamCheckBox;
    internal AngelLoader.Forms.CustomControls.DarkCheckBox Thief1UseSteamCheckBox;
    internal AngelLoader.Forms.CustomControls.PanelCustom LaunchTheseGamesThroughSteamPanel;
    internal AngelLoader.Forms.CustomControls.DarkCheckBox LaunchTheseGamesThroughSteamCheckBox;
    internal AngelLoader.Forms.CustomControls.DarkCheckBox SS2UseSteamCheckBox;
    internal AngelLoader.Forms.CustomControls.PanelCustom BackupPathPanel;
    internal AngelLoader.Forms.CustomControls.FlowLayoutPanelCustom LayoutFLP;
    internal AngelLoader.Forms.CustomControls.DarkLabel BackupPathHelpLabel;
    private System.Windows.Forms.PictureBox BackupHelpPictureBox;
    private System.Windows.Forms.PictureBox BackupHelpTDMPictureBox;
    internal CustomControls.DarkLabel BackupPathTDMHelpLabel;
    internal CustomControls.DarkCheckBox T1RUseSteamCheckBox;
}
