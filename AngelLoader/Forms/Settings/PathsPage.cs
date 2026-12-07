using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AngelLoader.Forms.CustomControls;
using static AngelLoader.GameSupport;

namespace AngelLoader.Forms;

public sealed partial class PathsPage : UserControlCustom, Interfaces.ISettingsPage
{
    /// <summary>
    /// Horrible hack, just set it to true when you want it to start doing the layout crap
    /// </summary>
    public bool DoLayout;

    internal readonly DarkLabel[] GameExeLabels = new DarkLabel[SupportedGameCount];
    internal readonly DarkTextBox[] GameExeTextBoxes = new DarkTextBox[SupportedGameCount];
    internal readonly StandardButton[] GameExeBrowseButtons = new StandardButton[SupportedGameCount];
    internal readonly DarkCheckBox[] GameUseSteamCheckBoxes = new DarkCheckBox[SupportedGameCount];

#if false
    internal sealed class GameDefinitionControlSet
    {
        internal readonly DarkTextBox ExeTextBox;
        internal readonly DarkButton BrowseButton;

        public GameDefinitionControlSet(DarkTextBox exeTextBox, DarkButton browseButton)
        {
            ExeTextBox = exeTextBox;
            BrowseButton = browseButton;
        }
    }

    internal sealed class GameDefinition
    {
        internal readonly DarkLabel GameSectionLabel;
        internal readonly DarkButton AddGameButton;
        internal readonly List<GameDefinitionControlSet> ControlSets = new();

        public GameDefinition(DarkLabel gameSectionLabel, DarkButton addGameButton)
        {
            GameSectionLabel = gameSectionLabel;
            AddGameButton = addGameButton;
        }
    }
#endif

    private readonly Dictionary<Type, IDisposable> _dummyDisposables = new();

    public PathsPage()
    {
#if DEBUG
        InitializeComponent();
#else
        InitSlim();
#endif

        /*
        @PERF_TODO: We take a few milliseconds hit here by doing this outside a suspend block, but we don't want
        to suspend for reasons (too brittle with having to suspend multiple things, and also seems to break the
        layout in quick testing). Just leave it as is for now... the Settings window is already slow to come up
        anyway, and no one will notice a few extra milliseconds.
        */

        BackupHelpPictureBox.Image = Images.HelpSmall;
        BackupHelpTDMPictureBox.Image = Images.TDM_16();

        UpdatePathsArea();
    }

    internal void UpdatePathsArea()
    {
        int containerWidth = PathsToGameExesGroupBox.Width;

        for (
            int i = 0,
            labelY = 24,
            baseTabIndex = 0;
            i < SupportedGameCount;
            i++,
            labelY += 40,
            baseTabIndex += 2)
        {
            DarkLabel exeLabel = new()
            {
                AutoSize = true,
                Location = new Point(16, labelY)
            };

            DarkTextBox exeTextBox = new()
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(16, labelY + 16),
                Size = new Size(containerWidth - 90, 20),
                TabIndex = baseTabIndex
            };

            StandardButton exeBrowseButton = new()
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(containerWidth - 88, labelY + 15),
                TabIndex = baseTabIndex + 1
            };

            GameExeLabels[i] = exeLabel;
            GameExeTextBoxes[i] = exeTextBox;
            GameExeBrowseButtons[i] = exeBrowseButton;

            PathsToGameExesGroupBox.Controls.Add(exeLabel);
            PathsToGameExesGroupBox.Controls.Add(exeTextBox);
            PathsToGameExesGroupBox.Controls.Add(exeBrowseButton);
        }

        components ??= new Container();
        int steamCheckBoxCount = 0;
        int steamCheckBoxY = 24;
        for (int i = 0; i < SupportedGameCount; i++)
        {
            GameIndex gameIndex = (GameIndex)i;
            if (!GetGameSteamId(gameIndex).IsEmpty())
            {
                DarkCheckBox steamCheckBox = new()
                {
                    AutoSize = true,
                    Checked = true,
                    Location = new Point(8, steamCheckBoxY),
                    TabIndex = i
                };

                GameUseSteamCheckBoxes[i] = steamCheckBox;
                LaunchTheseGamesThroughSteamPanel.Controls.Add(steamCheckBox);
                steamCheckBoxY += 16;
                steamCheckBoxCount++;
            }
            else
            {
                DarkCheckBox dummySteamCheckBox = SettingsForm.GetDummy<DarkCheckBox>(_dummyDisposables);
                GameUseSteamCheckBoxes[i] = dummySteamCheckBox;
                components.Add(dummySteamCheckBox);
            }
        }

        LaunchTheseGamesThroughSteamPanel.Height =
            24 +
            (steamCheckBoxCount * GameUseSteamCheckBoxes[0].Height) +
            18;
        SteamOptionsGroupBox.Height = LaunchTheseGamesThroughSteamPanel.Bottom + 4;
    }

    internal int HackyHeight => LayoutFLP.Bottom;

    public void DoManualLayout()
    {
        int oldHeight = PathsToGameExesGroupBox.Height;

        PathsToGameExesGroupBox.Height = GameExeTextBoxes[^1].Bottom + GameRequirementsLabel.Height + 34;

        int moveDownBy = PathsToGameExesGroupBox.Height - oldHeight;

        ControlUtils.MoveLowerControlsDownToFit(ActualPathsPanel, PathsToGameExesGroupBox, moveDownBy);
    }

    public void SetVScrollPos(int value) => PagePanel.VerticalScroll.Value = value.Clamp(PagePanel.VerticalScroll.Minimum, PagePanel.VerticalScroll.Maximum);

    public int GetVScrollPos() => PagePanel.VerticalScroll.Value;

    private void AddFMArchivePathButton_Paint(object sender, PaintEventArgs e) => Images.PaintPlusButton(AddFMArchivePathButton, e);

    private void RemoveFMArchivePathButton_Paint(object sender, PaintEventArgs e) => Images.PaintMinusButton(RemoveFMArchivePathButton, e);

    private void LayoutFLP_Layout(object sender, LayoutEventArgs e)
    {
        // Horrible hack to get everything to look right on first show
        if (!DoLayout) return;
        try
        {
            LayoutFLP.SuspendLayout();
            ActualPathsPanel.SuspendLayout();

            // Manual crap. Yes, it's necessary. All automatic methods are "almost what we need but not quite".
            ControlCollection layoutFLPControls = LayoutFLP.Controls;
            int layoutFLPControlsCount = layoutFLPControls.Count;
            for (int i = 0; i < layoutFLPControlsCount; i++)
            {
                layoutFLPControls[i].Width = LayoutFLP.ClientSize.Width - 16;
            }

            BackupPathHelpLabel.MaximumSize = BackupPathHelpLabel.MaximumSize with
            {
                Width = BackupGroupBox.Width - (BackupPathHelpLabel.Left * 2),
            };

            BackupPathTDMHelpLabel.Location = BackupPathTDMHelpLabel.Location with { Y = BackupPathHelpLabel.Bottom + 16 };
            BackupHelpTDMPictureBox.Location = BackupHelpTDMPictureBox.Location with { Y = BackupPathTDMHelpLabel.Location.Y };
            BackupPathTDMHelpLabel.MaximumSize = BackupPathTDMHelpLabel.MaximumSize with
            {
                Width = BackupGroupBox.Width - (BackupPathTDMHelpLabel.Left * 2),
            };

            BackupGroupBox.Height = BackupGroupBox.Padding.Vertical +
                                    BackupPathPanel.Top +
                                    BackupPathPanel.Padding.Vertical +
                                    BackupPathTDMHelpLabel.Bottom +
                                    12;

            // Have to do this separately after, because our heights will have changed above
            int flpHeight = LayoutFLP.Padding.Vertical;
            for (int i = 0; i < layoutFLPControlsCount; i++)
            {
                Control c = layoutFLPControls[i];
                flpHeight += c.Margin.Vertical +
                             c.Padding.Vertical +
                             c.Height;
            }

            LayoutFLP.Height = flpHeight;

            int greatestTop = 0;
            Control? bottomMostControl = null;
            ControlCollection actualPathsPanelControls = ActualPathsPanel.Controls;
            int actualPathsPanelControlsCount = actualPathsPanelControls.Count;
            for (int i = 0; i < actualPathsPanelControlsCount; i++)
            {
                Control c = actualPathsPanelControls[i];
                if (c.Top > greatestTop)
                {
                    greatestTop = c.Top;
                    bottomMostControl = c;
                }
            }

            Utils.AssertR(bottomMostControl != null, nameof(bottomMostControl) + " was null");

            ActualPathsPanel.Height = (bottomMostControl!.Top +
                                       bottomMostControl!.Height) -
                                      ActualPathsPanel.Padding.Vertical;

            // We have to re-set its width because it isn't docked because apparently it doesn't scroll when
            // it's docked. I'll just trust my hundreds of hours spent on this and move on.
            // If we don't do this, its width can become desynced with the rest of the controls' width under
            // heavy and fast resizing movement (even though it's anchored).
            ActualPathsPanel.Width = PagePanel.VerticalScroll.Visible
                ? PagePanel.Width - SystemInformation.VerticalScrollBarWidth
                : PagePanel.Width;
            // Guess we gotta do this one too or something
            LayoutFLP.Width = ActualPathsPanel.Width;
        }
        finally
        {
            ActualPathsPanel.ResumeLayout();
            LayoutFLP.ResumeLayout();
        }
    }

    private void BackupPathHelpLabel_TextChanged(object sender, System.EventArgs e)
    {
        // The text changing might also require the box to change height, but the flow layout panel may not
        // have fired its layout event in that case, so do it manually here.
        LayoutFLP.PerformLayout();
    }
}
