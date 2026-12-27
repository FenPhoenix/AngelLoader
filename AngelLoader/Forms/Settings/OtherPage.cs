using System.Drawing;
using System.Windows.Forms;
using AngelLoader.Forms.CustomControls;
using static AngelLoader.GameSupport;

namespace AngelLoader.Forms;

public sealed partial class OtherPage : UserControlCustom, Interfaces.ISettingsPage
{
    internal readonly DarkLabel[] GameWebSearchUrlLabels = new DarkLabel[SupportedGameCount];
    internal readonly DarkTextBox[] GameWebSearchUrlTextBoxes = new DarkTextBox[SupportedGameCount];
    internal readonly DarkButton[] GameWebSearchUrlResetButtons = new DarkButton[SupportedGameCount];

    public OtherPage()
    {
#if DEBUG
        InitializeComponent();
#else
        InitSlim();
#endif
        int containerWidth = WebSearchGroupBox.Width;

        for (
            int i = 0,
            labelY = 56,
            baseTabIndex = 0;
            i < SupportedGameCount;
            i++,
            labelY += 40,
            baseTabIndex += 2)
        {
            DarkLabel label = new()
            {
                AutoSize = true,
                Location = new Point(16, labelY)
            };

            DarkTextBox textBox = new()
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(16, labelY + 16),
                Size = new Size(containerWidth - 48, 20),
                TabIndex = baseTabIndex
            };

            DarkButton button = new()
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(containerWidth - 31, labelY + 15),
                Size = new Size(22, 22),
                TabIndex = baseTabIndex + 1
            };

            button.PaintCustom += WebSearchUrlResetButtons_Paint;

            GameWebSearchUrlLabels[i] = label;
            GameWebSearchUrlTextBoxes[i] = textBox;
            GameWebSearchUrlResetButtons[i] = button;

            WebSearchGroupBox.Controls.Add(label);
            WebSearchGroupBox.Controls.Add(textBox);
            WebSearchGroupBox.Controls.Add(button);
        }

        int oldHeight = WebSearchGroupBox.Height;

        WebSearchGroupBox.Height = GameWebSearchUrlTextBoxes[^1].Bottom + 40;

        int moveDownBy = WebSearchGroupBox.Height - oldHeight;

        ControlUtils.MoveLowerControlsDownToFit(PagePanel, WebSearchGroupBox, moveDownBy);
    }

    public void SetVScrollPos(int value) => PagePanel.VerticalScroll.Value = value.Clamp(PagePanel.VerticalScroll.Minimum, PagePanel.VerticalScroll.Maximum);

    public int GetVScrollPos() => PagePanel.VerticalScroll.Value;

    private void WebSearchUrlResetButtons_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not DarkButton button) return;
        Rectangle cr = button.ClientRectangle;
        Images.PaintBitmapButton(
            e: e,
            img: button.Enabled
                ? Images.Refresh
                : Images.Refresh_Disabled,
            scaledRect: new RectangleF(
                cr.X + 2f,
                cr.Y + 2f,
                cr.Width - 4f,
                cr.Height - 4f));
    }
}
