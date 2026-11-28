namespace AngelLoader.Forms;

sealed partial class PathsPage
{
    /// <summary>
    /// Custom generated component initializer with cruft removed.
    /// </summary>
    private void InitSlim()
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
        this.ActualPathsPanel.MinimumSize = new System.Drawing.Size(440, 0);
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
        this.FMArchivePathsGroupBox.Size = new System.Drawing.Size(424, 258);
        this.FMArchivePathsGroupBox.TabIndex = 3;
        this.FMArchivePathsGroupBox.TabStop = false;
        // 
        // IncludeSubfoldersCheckBox
        // 
        this.IncludeSubfoldersCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.IncludeSubfoldersCheckBox.AutoSize = true;
        this.IncludeSubfoldersCheckBox.Location = new System.Drawing.Point(16, 224);
        this.IncludeSubfoldersCheckBox.Size = new System.Drawing.Size(112, 17);
        this.IncludeSubfoldersCheckBox.TabIndex = 1;
        // 
        // AddFMArchivePathButton
        // 
        this.AddFMArchivePathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.AddFMArchivePathButton.Location = new System.Drawing.Point(386, 224);
        this.AddFMArchivePathButton.Size = new System.Drawing.Size(23, 23);
        this.AddFMArchivePathButton.TabIndex = 3;
        this.AddFMArchivePathButton.PaintCustom += new System.EventHandler<System.Windows.Forms.PaintEventArgs>(this.AddFMArchivePathButton_Paint);
        // 
        // RemoveFMArchivePathButton
        // 
        this.RemoveFMArchivePathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.RemoveFMArchivePathButton.Location = new System.Drawing.Point(362, 224);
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
        this.LayoutFLP.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
        this.LayoutFLP.Size = new System.Drawing.Size(440, 329);
        this.LayoutFLP.TabIndex = 4;
        this.LayoutFLP.WrapContents = false;
        this.LayoutFLP.Layout += new System.Windows.Forms.LayoutEventHandler(this.LayoutFLP_Layout);
        // 
        // BackupGroupBox
        // 
        this.BackupGroupBox.Controls.Add(this.BackupPathPanel);
        this.BackupGroupBox.MinimumSize = new System.Drawing.Size(424, 0);
        this.BackupGroupBox.Size = new System.Drawing.Size(424, 109);
        this.BackupGroupBox.TabIndex = 2;
        this.BackupGroupBox.TabStop = false;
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
        this.BackupPathPanel.Margin = new System.Windows.Forms.Padding(0);
        this.BackupPathPanel.Size = new System.Drawing.Size(418, 90);
        this.BackupPathPanel.TabIndex = 4;
        // 
        // BackupPathTDMHelpLabel
        // 
        this.BackupPathTDMHelpLabel.AutoSize = true;
        this.BackupPathTDMHelpLabel.Location = new System.Drawing.Point(32, 64);
        this.BackupPathTDMHelpLabel.MaximumSize = new System.Drawing.Size(380, 0);
        this.BackupPathTDMHelpLabel.TextChanged += new System.EventHandler(this.BackupPathHelpLabel_TextChanged);
        // 
        // BackupPathHelpLabel
        // 
        this.BackupPathHelpLabel.AutoSize = true;
        this.BackupPathHelpLabel.Location = new System.Drawing.Point(32, 40);
        this.BackupPathHelpLabel.MaximumSize = new System.Drawing.Size(380, 0);
        this.BackupPathHelpLabel.TextChanged += new System.EventHandler(this.BackupPathHelpLabel_TextChanged);
        // 
        // BackupPathTextBox
        // 
        this.BackupPathTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.BackupPathTextBox.Location = new System.Drawing.Point(13, 8);
        this.BackupPathTextBox.Size = new System.Drawing.Size(321, 20);
        this.BackupPathTextBox.TabIndex = 1;
        // 
        // BackupPathBrowseButton
        // 
        this.BackupPathBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.BackupPathBrowseButton.Location = new System.Drawing.Point(333, 7);
        this.BackupPathBrowseButton.Size = new System.Drawing.Size(75, 23);
        this.BackupPathBrowseButton.TabIndex = 2;
        // 
        // SteamOptionsGroupBox
        // 
        this.SteamOptionsGroupBox.Controls.Add(this.LaunchTheseGamesThroughSteamPanel);
        this.SteamOptionsGroupBox.Controls.Add(this.SteamExeLabel);
        this.SteamOptionsGroupBox.Controls.Add(this.SteamExeTextBox);
        this.SteamOptionsGroupBox.Controls.Add(this.SteamExeBrowseButton);
        this.SteamOptionsGroupBox.Margin = new System.Windows.Forms.Padding(3, 9, 3, 3);
        this.SteamOptionsGroupBox.Size = new System.Drawing.Size(424, 188);
        this.SteamOptionsGroupBox.TabIndex = 5;
        this.SteamOptionsGroupBox.TabStop = false;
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
        this.LaunchTheseGamesThroughSteamPanel.Size = new System.Drawing.Size(392, 112);
        this.LaunchTheseGamesThroughSteamPanel.TabIndex = 7;
        // 
        // LaunchTheseGamesThroughSteamCheckBox
        // 
        this.LaunchTheseGamesThroughSteamCheckBox.AutoSize = true;
        this.LaunchTheseGamesThroughSteamCheckBox.Checked = true;
        this.LaunchTheseGamesThroughSteamCheckBox.TabIndex = 0;
        // 
        // Thief1UseSteamCheckBox
        // 
        this.Thief1UseSteamCheckBox.AutoSize = true;
        this.Thief1UseSteamCheckBox.Checked = true;
        this.Thief1UseSteamCheckBox.Location = new System.Drawing.Point(8, 24);
        this.Thief1UseSteamCheckBox.TabIndex = 1;
        // 
        // T1RUseSteamCheckBox
        // 
        this.T1RUseSteamCheckBox.AutoSize = true;
        this.T1RUseSteamCheckBox.Checked = true;
        this.T1RUseSteamCheckBox.Location = new System.Drawing.Point(8, 88);
        this.T1RUseSteamCheckBox.TabIndex = 5;
        // 
        // SS2UseSteamCheckBox
        // 
        this.SS2UseSteamCheckBox.AutoSize = true;
        this.SS2UseSteamCheckBox.Checked = true;
        this.SS2UseSteamCheckBox.Location = new System.Drawing.Point(8, 72);
        this.SS2UseSteamCheckBox.TabIndex = 4;
        // 
        // Thief3UseSteamCheckBox
        // 
        this.Thief3UseSteamCheckBox.AutoSize = true;
        this.Thief3UseSteamCheckBox.Checked = true;
        this.Thief3UseSteamCheckBox.Location = new System.Drawing.Point(8, 56);
        this.Thief3UseSteamCheckBox.TabIndex = 3;
        // 
        // Thief2UseSteamCheckBox
        // 
        this.Thief2UseSteamCheckBox.AutoSize = true;
        this.Thief2UseSteamCheckBox.Checked = true;
        this.Thief2UseSteamCheckBox.Location = new System.Drawing.Point(8, 40);
        this.Thief2UseSteamCheckBox.TabIndex = 2;
        // 
        // SteamExeLabel
        // 
        this.SteamExeLabel.AutoSize = true;
        this.SteamExeLabel.Location = new System.Drawing.Point(16, 24);
        // 
        // SteamExeTextBox
        // 
        this.SteamExeTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.SteamExeTextBox.Location = new System.Drawing.Point(16, 40);
        this.SteamExeTextBox.Size = new System.Drawing.Size(320, 20);
        this.SteamExeTextBox.TabIndex = 1;
        // 
        // SteamExeBrowseButton
        // 
        this.SteamExeBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.SteamExeBrowseButton.Location = new System.Drawing.Point(336, 39);
        this.SteamExeBrowseButton.TabIndex = 2;
        // 
        // PathsToGameExesGroupBox
        // 
        this.PathsToGameExesGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.PathsToGameExesGroupBox.Controls.Add(this.GameRequirementsPanel);
        this.PathsToGameExesGroupBox.Location = new System.Drawing.Point(8, 8);
        this.PathsToGameExesGroupBox.MinimumSize = new System.Drawing.Size(424, 0);
        this.PathsToGameExesGroupBox.Size = new System.Drawing.Size(424, 72);
        this.PathsToGameExesGroupBox.TabIndex = 0;
        this.PathsToGameExesGroupBox.TabStop = false;
        // 
        // GameRequirementsPanel
        // 
        this.GameRequirementsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.GameRequirementsPanel.AutoScroll = true;
        this.GameRequirementsPanel.Controls.Add(this.GameRequirementsLabel);
        this.GameRequirementsPanel.Location = new System.Drawing.Point(16, 24);
        this.GameRequirementsPanel.Size = new System.Drawing.Size(392, 32);
        this.GameRequirementsPanel.TabIndex = 12;
        // 
        // GameRequirementsLabel
        // 
        this.GameRequirementsLabel.AutoSize = true;
        this.GameRequirementsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // BackupHelpTDMPictureBox
        // 
        this.BackupHelpTDMPictureBox.Location = new System.Drawing.Point(13, 64);
        this.BackupHelpTDMPictureBox.Size = new System.Drawing.Size(16, 16);
        this.BackupHelpTDMPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        // 
        // BackupHelpPictureBox
        // 
        this.BackupHelpPictureBox.Location = new System.Drawing.Point(13, 40);
        this.BackupHelpPictureBox.Size = new System.Drawing.Size(16, 16);
        this.BackupHelpPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        // 
        // PathsPage
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.PagePanel);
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
}
