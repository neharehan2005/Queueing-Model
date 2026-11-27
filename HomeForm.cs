namespace QueueingModel;

public class HomeForm : Form
{
    public HomeForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Single Server Queueing Model";
        Font = Theme.F(10);
        ClientSize = new Size(620, 400);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Theme.Bg;

        var header = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = Theme.Navy };
        header.Controls.Add(new Label
        {
            Text = "Single Server\nQueueing Model", Font = Theme.F(24, FontStyle.Bold), ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill
        });

        var card = new Card { Location = new Point(60, 120), Size = new Size(500, 230) };
        card.Controls.Add(new Label
        {
            Text = "Analyze a queue with one server", Font = Theme.F(13, FontStyle.Bold), ForeColor = Theme.Text,
            AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Bounds = new Rectangle(0, 24, 500, 32)
        });
        card.Controls.Add(new Label
        {
            Text = "Models: M/M/1, M/G/1, G/G/1\nDistributions: Exponential, Uniform, Normal, Constant, Gamma\nAll times are entered in minutes.",
            Font = Theme.F(10), ForeColor = Theme.Muted, AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 62, 500, 70)
        });
        var b = new Button
        {
            Text = "Open Queueing Model", Bounds = new Rectangle(125, 150, 250, 50),
            Font = Theme.F(12, FontStyle.Bold), BackColor = Theme.Accent, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += (s, e) => new QueueingModelForm().ShowDialog(this);
        card.Controls.Add(b);

        Controls.Add(card);
        Controls.Add(header);
        card.BringToFront();   // card overlaps the bottom of the header band
    }
}
