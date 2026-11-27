using System.Globalization;
using System.Text;

namespace QueueingModel;

public class QueueingModelForm : Form
{
    /// <summary>The controls for one input card (arrivals or service).</summary>
    class Side
    {
        public Card Card;
        public ComboBox Combo;
        public Label[] Lbl = new Label[2];
        public TextBox[] Tb = new TextBox[2];
        public Label[] Unit = new Label[2];
        public Label Hint;
        public Panel StripPanel;
        public TableLayoutPanel Stats;
        public Label[] StatCap = new Label[3];
        public Label[] StatVal = new Label[3];
        public Panel[] Cells = new Panel[3];
        public Label StripErr;
        public bool IsArrival;
        public string LastKind;
        public Dist Current;      // null while the inputs are invalid
    }

    readonly ToolTip tip = new() { InitialDelay = 250, AutoPopDelay = 9000 };
    RadioButton rbMM1, rbMG1, rbGG1, rbResults, rbWorking;
    Label lblStatus, lblHint, lblBusy, lblIdle;
    Label vLq, vL, vWq, vW;
    Button bCalc, bReset;
    Panel pnlSummary, pnlWorking;
    TextBox txtWorking;
    UtilBar utilBar;
    Side arr, svc;
    bool loading;

    const string HintStart = "Enter the arrival and service values on the left, then press Calculate.";

    string Model => rbMM1.Checked ? "M/M/1" : rbMG1.Checked ? "M/G/1" : "G/G/1";

    public QueueingModelForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Queueing Model – Single Server";
        Font = Theme.F(10);
        BackColor = Theme.Bg;
        ClientSize = new Size(1100, 660);
        MinimumSize = Size;
        StartPosition = FormStartPosition.CenterParent;

        // ---------- header ----------
        var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Theme.Navy };
        header.Controls.Add(new Label
        {
            Text = "Single Server Queueing Model", Font = Theme.F(15, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(20, 6)
        });
        header.Controls.Add(new Label
        {
            Text = "All times are in minutes   ·   Lq and L are in customers   ·   Wq and W are in minutes",
            Font = Theme.F(9), ForeColor = Color.FromArgb(200, 214, 235), AutoSize = true, Location = new Point(22, 35)
        });

        // ---------- two columns: inputs (left) | results (right) ----------
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12), BackColor = Theme.Bg
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 510));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Theme.Bg, Margin = new Padding(0)
        };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ---------- model selector ----------
        var modelCard = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        modelCard.Controls.Add(new Label
        {
            Text = "Model", Font = Theme.F(10, FontStyle.Bold), ForeColor = Theme.Text,
            AutoSize = true, Location = new Point(16, 18)
        });
        var seg = new FlowLayoutPanel
        {
            Location = new Point(76, 10), Size = new Size(420, 40), WrapContents = false, BackColor = Theme.Surface
        };
        rbMM1 = Segment("M/M/1", 110);
        rbMG1 = Segment("M/G/1", 110);
        rbGG1 = Segment("G/G/1", 110);
        seg.Controls.AddRange(new Control[] { rbMM1, rbMG1, rbGG1 });
        modelCard.Controls.Add(seg);
        tip.SetToolTip(rbMM1, "Exponential arrivals and exponential service, one server.");
        tip.SetToolTip(rbMG1, "Exponential arrivals and general service, one server.");
        tip.SetToolTip(rbGG1, "General arrivals and general service, one server.");

        // ---------- input cards ----------
        arr = MakeSide("Arrivals", "", true);
        svc = MakeSide("Service", "", false);

        // ---------- actions + live status ----------
        var actions = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Theme.Bg };
        bCalc = new Button
        {
            Text = "&Calculate", Size = new Size(150, 40), Location = new Point(0, 2),
            BackColor = Theme.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = Theme.F(10.5f, FontStyle.Bold), Cursor = Cursors.Hand
        };
        bCalc.FlatAppearance.BorderSize = 0;
        bReset = new Button
        {
            Text = "&Reset", Size = new Size(100, 40), Location = new Point(160, 2),
            BackColor = Theme.Surface, ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat,
            Font = Theme.F(10), Cursor = Cursors.Hand
        };
        bReset.FlatAppearance.BorderColor = Theme.Border;
        lblStatus = new Label
        {
            Location = new Point(0, 48), Size = new Size(500, 26), Font = Theme.F(9.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        actions.Controls.AddRange(new Control[] { bCalc, bReset, lblStatus });
        tip.SetToolTip(bCalc, "Calculate Lq, L, Wq, W, utilization and idle (Enter).");
        tip.SetToolTip(bReset, "Go back to model M/M/1 with the default values.");
        bCalc.Click += (a, b) => Calculate();
        bReset.Click += (a, b) => ResetAll();
        AcceptButton = bCalc;

        left.Controls.Add(modelCard, 0, 0);
        left.Controls.Add(arr.Card, 0, 1);
        left.Controls.Add(svc.Card, 0, 2);
        left.Controls.Add(actions, 0, 3);

        // ---------- results card ----------
        var res = new Card { Dock = DockStyle.Fill, Margin = new Padding(12, 0, 0, 0), Padding = new Padding(16) };
        var resLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Theme.Surface
        };
        resLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        resLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var seg2 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Theme.Surface };
        rbResults = Segment("Results", 110);
        rbWorking = Segment("Formulas && working", 190);
        seg2.Controls.AddRange(new Control[] { rbResults, rbWorking });

        var host = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };

        // summary view: 4 tiles + utilization bar
        pnlSummary = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
        var tiles = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 264, ColumnCount = 2, RowCount = 2, BackColor = Theme.Surface
        };
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tiles.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tiles.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tiles.Controls.Add(MakeTile("Lq", "Customers waiting in queue", "customers",
            "Average number of customers waiting in the queue (not counting the one being served).", out vLq), 0, 0);
        tiles.Controls.Add(MakeTile("L", "Customers in system", "customers",
            "Average number of customers in the system: waiting plus being served.", out vL), 1, 0);
        tiles.Controls.Add(MakeTile("Wq", "Waiting time in queue", "minutes",
            "Average time a customer waits before service starts.", out vWq), 0, 1);
        tiles.Controls.Add(MakeTile("W", "Time in system", "minutes",
            "Average total time a customer spends in the system: waiting plus service.", out vW), 1, 1);

        var util = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(0, 14, 0, 0), BackColor = Theme.Surface
        };
        util.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        util.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        util.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        util.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        util.Controls.Add(new Label
        {
            Text = "Server utilization", Font = Theme.F(10.5f, FontStyle.Bold), ForeColor = Theme.Text,
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        utilBar = new UtilBar { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4) };
        util.Controls.Add(utilBar, 0, 1);
        var busyIdle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Theme.Surface };
        busyIdle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        busyIdle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        lblBusy = new Label { Dock = DockStyle.Fill, Font = Theme.F(10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        lblIdle = new Label { Dock = DockStyle.Fill, Font = Theme.F(10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight, ForeColor = Theme.Muted };
        busyIdle.Controls.Add(lblBusy, 0, 0);
        busyIdle.Controls.Add(lblIdle, 1, 0);
        util.Controls.Add(busyIdle, 0, 2);
        lblHint = new Label
        {
            Dock = DockStyle.Fill, ForeColor = Theme.Muted, Font = Theme.F(9.5f),
            TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 8, 0, 0)
        };
        util.Controls.Add(lblHint, 0, 3);
        tip.SetToolTip(utilBar, "Fraction of time the server is busy. Green below 70 %, amber 70–90 %, red above 90 %.");

        pnlSummary.Controls.Add(util);     // fill first, then the top-docked tiles
        pnlSummary.Controls.Add(tiles);

        // working view
        pnlWorking = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Visible = false };
        txtWorking = new TextBox
        {
            Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
            Font = new Font("Consolas", 10), BackColor = Color.FromArgb(248, 250, 252), BorderStyle = BorderStyle.None
        };
        pnlWorking.Controls.Add(txtWorking);

        host.Controls.Add(pnlSummary);
        host.Controls.Add(pnlWorking);
        resLayout.Controls.Add(seg2, 0, 0);
        resLayout.Controls.Add(host, 0, 1);
        res.Controls.Add(resLayout);

        rbResults.Checked = true;
        rbResults.CheckedChanged += (a, b) => { pnlSummary.Visible = rbResults.Checked; pnlWorking.Visible = !rbResults.Checked; };

        root.Controls.Add(left, 0, 0);
        root.Controls.Add(res, 1, 0);

        Controls.Add(root);      // Fill control first, then the Top header
        Controls.Add(header);

        // ---------- start in M/M/1 ----------
        rbMM1.Checked = true;
        rbMM1.CheckedChanged += OnModelChanged;
        rbMG1.CheckedChanged += OnModelChanged;
        rbGG1.CheckedChanged += OnModelChanged;
        ConfigureModel();
    }

    // ================================================================ UI helpers
    static void StyleSegment(RadioButton r)
    {
        r.BackColor = r.Checked ? Theme.Accent : Theme.Surface;
        r.ForeColor = r.Checked ? Color.White : Theme.Text;
    }

    RadioButton Segment(string text, int width)
    {
        var r = new RadioButton
        {
            Text = text, Appearance = Appearance.Button, AutoSize = false, Size = new Size(width, 36),
            TextAlign = ContentAlignment.MiddleCenter, FlatStyle = FlatStyle.Flat,
            Font = Theme.F(10, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 6, 0)
        };
        r.FlatAppearance.BorderColor = Theme.Border;
        r.FlatAppearance.CheckedBackColor = Theme.Accent;
        r.CheckedChanged += (a, b) => StyleSegment(r);
        StyleSegment(r);
        return r;
    }

    Panel MakeTile(string symbol, string name, string unit, string tooltip, out Label value)
    {
        var p = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 10), BackColor = Theme.Tile,
            ColumnCount = 1, RowCount = 3, Padding = new Padding(12, 8, 8, 6)
        };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        p.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        p.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        p.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        p.Paint += (a, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        };

        var sym = new Label { Text = symbol, Font = Theme.F(12, FontStyle.Bold), ForeColor = Theme.Accent, AutoSize = true, Margin = new Padding(0), BackColor = Theme.Tile };
        var nm = new Label { Text = name, Font = Theme.F(9), ForeColor = Theme.Muted, AutoSize = true, Margin = new Padding(0, 0, 0, 2), BackColor = Theme.Tile };
        value = new Label { Text = "—", Font = Theme.F(22, FontStyle.Bold), ForeColor = Theme.Text, AutoSize = true, Margin = new Padding(0), BackColor = Theme.Tile };
        var un = new Label { Text = unit, Font = Theme.F(10.5f, FontStyle.Bold), ForeColor = Theme.Muted, AutoSize = true, Margin = new Padding(8, 20, 0, 0), BackColor = Theme.Tile };

        // value and unit sit side by side on one line, e.g.  3.2000  customers
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight, BackColor = Theme.Tile, Margin = new Padding(0) };
        row.Controls.Add(value);
        row.Controls.Add(un);

        p.Controls.Add(sym, 0, 0);
        p.Controls.Add(nm, 0, 1);
        p.Controls.Add(row, 0, 2);
        foreach (Control c in new Control[] { p, sym, nm, value, un, row }) tip.SetToolTip(c, tooltip);
        return p;
    }

    Side MakeSide(string title, string subtitle, bool isArrival)
    {
        var s = new Side { IsArrival = isArrival, Card = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) } };
        var c = s.Card;

        c.Controls.Add(new Label { Text = title, Font = Theme.F(11.5f, FontStyle.Bold), ForeColor = Theme.Text, AutoSize = true, Location = new Point(16, 10) });
        c.Controls.Add(new Label { Text = subtitle, Font = Theme.F(9), ForeColor = Theme.Muted, AutoSize = true, Location = new Point(112, 15) });

        c.Controls.Add(new Label { Text = "Distribution", ForeColor = Theme.Text, Location = new Point(16, 52), Size = new Size(92, 22) });
        s.Combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(112, 48), Size = new Size(190, 28) };
        s.Combo.SelectedIndexChanged += (a, b) => { if (!loading) { RefreshSide(s); UpdateStatus(); } };
        c.Controls.Add(s.Combo);
        s.Hint = new Label { Font = Theme.F(8.5f), ForeColor = Theme.Muted, Location = new Point(312, 53), Size = new Size(180, 20) };
        c.Controls.Add(s.Hint);
        tip.SetToolTip(s.Combo, "Choose how this time is distributed. Each distribution asks for its own values.");

        for (int i = 0; i < 2; i++)
        {
            int y = 86 + i * 34;
            s.Lbl[i] = new Label { ForeColor = Theme.Text, Location = new Point(16, y + 4), Size = new Size(92, 22) };
            s.Tb[i] = new TextBox { Location = new Point(112, y), Size = new Size(120, 28), BorderStyle = BorderStyle.FixedSingle };
            s.Unit[i] = new Label { ForeColor = Theme.Muted, AutoSize = true, Location = new Point(240, y + 5) };
            s.Tb[i].TextChanged += (a, b) => { if (!loading) { UpdateSide(s); UpdateStatus(); } };
            tip.SetToolTip(s.Tb[i], "Type a number in minutes. Use a dot for decimals, for example 2.5");
            c.Controls.Add(s.Lbl[i]);
            c.Controls.Add(s.Tb[i]);
            c.Controls.Add(s.Unit[i]);
        }

        // summary footer: mean, variance and rate in separate columns, so nothing can run outside the card
        s.StripPanel = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Theme.AccentSoft };
        s.Stats = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Theme.AccentSoft, Margin = new Padding(0)
        };
        for (int i = 0; i < 3; i++) s.Stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        s.Stats.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        for (int i = 0; i < 3; i++)
        {
            var cell = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Theme.AccentSoft };
            s.StatVal[i] = new Label
            {
                Dock = DockStyle.Fill, Font = Theme.F(10, FontStyle.Bold), ForeColor = Theme.Text,
                Padding = new Padding(16, 2, 4, 0), AutoEllipsis = true, TextAlign = ContentAlignment.TopLeft
            };
            s.StatCap[i] = new Label
            {
                Dock = DockStyle.Top, Height = 22, Font = Theme.F(8.5f), ForeColor = Theme.Muted,
                Padding = new Padding(16, 6, 0, 0), AutoEllipsis = true
            };
            cell.Controls.Add(s.StatVal[i]);   // fill first, then the top caption
            cell.Controls.Add(s.StatCap[i]);
            s.Cells[i] = cell;
            s.Stats.Controls.Add(cell, i, 0);
        }
        s.StripErr = new Label
        {
            Dock = DockStyle.Fill, Visible = false, Padding = new Padding(16, 4, 8, 4), ForeColor = Theme.Bad,
            BackColor = Theme.BadBg, TextAlign = ContentAlignment.MiddleLeft
        };
        s.StripPanel.Controls.Add(s.Stats);
        s.StripPanel.Controls.Add(s.StripErr);
        c.Controls.Add(s.StripPanel);
        return s;
    }

    // ================================================================ model + input logic
    void OnModelChanged(object sender, EventArgs e)
    {
        if (((RadioButton)sender).Checked) ConfigureModel();
    }

    void ConfigureModel()
    {
        loading = true;
        switch (Model)
        {
            case "M/M/1":
                SetFixed(arr, "Exponential"); SetFixed(svc, "Exponential");
                break;
            case "M/G/1":
                SetFixed(arr, "Exponential"); SetFree(svc);
                break;
            default:
                SetFree(arr); SetFree(svc);
                break;
        }
        loading = false;
        RefreshSide(arr);
        RefreshSide(svc);
        UpdateStatus();
        ClearResults();
    }

    static void SetItems(Side s, string[] kinds, string fallback)
    {
        string prev = s.Combo.Text;
        s.Combo.Items.Clear();
        s.Combo.Items.AddRange(kinds);
        s.Combo.SelectedItem = kinds.Contains(prev) ? prev : fallback;
    }

    static void SetFixed(Side s, string kind)
    {
        SetItems(s, new[] { kind }, kind);
        s.Combo.Enabled = false;
        s.Hint.Text = "Fixed for this model";
    }

    static void SetFree(Side s)
    {
        SetItems(s, Dist.GeneralKinds, "Uniform");   // Exponential is not offered here (it is the M case)
        s.Combo.Enabled = true;
        s.Hint.Text = "";
    }

    void RefreshSide(Side s)
    {
        string kind = s.Combo.Text;
        var labels = Dist.ParamLabels(kind);
        var units = Dist.ParamUnits(kind);
        bool was = loading;
        loading = true;
        if (kind != s.LastKind)   // distribution changed -> load sensible default numbers
        {
            var def = Dist.Defaults(kind, s.IsArrival);
            for (int i = 0; i < 2; i++) s.Tb[i].Text = i < def.Length ? def[i] : "";
            s.LastKind = kind;
        }
        for (int i = 0; i < 2; i++)
        {
            bool show = i < labels.Length;
            s.Lbl[i].Visible = s.Tb[i].Visible = s.Unit[i].Visible = show;
            if (show) { s.Lbl[i].Text = labels[i]; s.Unit[i].Text = units[i]; }
        }
        loading = was;
        UpdateSide(s);
    }

    static bool TryNum(string text, out double v) =>
        double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v);

    /// <summary>Validate one side as the user types; show mean/variance/rate or a clear error message.</summary>
    void UpdateSide(Side s)
    {
        if (s.Combo.SelectedIndex < 0) return;
        string kind = s.Combo.Text;
        var labels = Dist.ParamLabels(kind);
        var p = new double[labels.Length];
        string err = null;

        for (int i = 0; i < 2; i++) s.Tb[i].BackColor = Color.White;
        for (int i = 0; i < labels.Length; i++)
        {
            if (!TryNum(s.Tb[i].Text, out p[i]))
            {
                s.Tb[i].BackColor = Theme.BadBg;
                err ??= $"Enter a valid number for “{labels[i]}”.";
            }
        }

        Dist d = null;
        if (err == null)
        {
            try { d = Dist.Create(kind, p); }
            catch (ArgumentException ex) { err = ex.Message; }
        }

        s.Current = d;

        // variance is only shown when the model uses it (not in M/M/1)
        bool showVar = Model != "M/M/1";
        s.Stats.ColumnStyles[0].Width = showVar ? 33.33f : 50f;
        s.Stats.ColumnStyles[1].Width = showVar ? 33.33f : 0f;
        s.Stats.ColumnStyles[2].Width = showVar ? 33.33f : 50f;
        s.Cells[1].Visible = showVar;

        if (d != null)
        {
            s.StripErr.Visible = false;
            s.Stats.Visible = true;
            s.StripPanel.BackColor = Theme.AccentSoft;
            s.StatCap[0].Text = "Mean";
            s.StatVal[0].Text = $"{d.Mean:0.####} min";
            s.StatCap[1].Text = "Variance";
            s.StatVal[1].Text = $"{d.Variance:0.####} min²";
            s.StatCap[2].Text = s.IsArrival ? "Arrival rate λ" : "Service rate μ";
            s.StatVal[2].Text = $"{1 / d.Mean:0.####} per min";
        }
        else
        {
            s.Stats.Visible = false;
            s.StripPanel.BackColor = Theme.BadBg;
            s.StripErr.Text = err;
            s.StripErr.Visible = true;
        }
    }

    /// <summary>Live feedback: utilization and stability are shown before the user presses Calculate.</summary>
    void UpdateStatus()
    {
        if (arr.Current == null || svc.Current == null)
        {
            lblStatus.ForeColor = Theme.Bad;
            lblStatus.Text = "Fix the highlighted input to continue.";
            bCalc.Enabled = false;
            return;
        }
        double rho = svc.Current.Mean / arr.Current.Mean;
        if (rho >= 1)
        {
            lblStatus.ForeColor = Theme.Bad;
            lblStatus.Text = $"ρ = {rho * 100:F1} %  –  unstable: arrivals are faster than service.";
            bCalc.Enabled = false;
        }
        else
        {
            lblStatus.ForeColor = rho < 0.7 ? Theme.Good : Theme.Warn;
            lblStatus.Text = $"ρ = {rho * 100:F1} %  –  stable: the server is busy {rho * 100:F1} % of the time.";
            bCalc.Enabled = true;
        }
    }

    void ClearResults()
    {
        vLq.Text = vL.Text = vWq.Text = vW.Text = "—";
        utilBar.SetRho(null);
        lblBusy.Text = "Busy (ρ): —";
        lblBusy.ForeColor = Theme.Text;
        lblIdle.Text = "Idle (1 − ρ): —";
        lblHint.Text = HintStart;
        txtWorking.Text = "Press Calculate to see the formulas and the step-by-step working.";
        rbResults.Checked = true;
    }

    void ResetAll()
    {
        arr.LastKind = null;
        svc.LastKind = null;
        rbMM1.Checked = true;
        ConfigureModel();
    }

    // ================================================================ calculation
    void Calculate()
    {
        try
        {
            var a = arr.Current;
            var sv = svc.Current;
            if (a == null || sv == null) return;
            string model = Model;
            var r = QueueMath.Solve(model, a, sv);

            vLq.Text = r.Lq.ToString("F4", CultureInfo.InvariantCulture);
            vL.Text = r.L.ToString("F4", CultureInfo.InvariantCulture);
            vWq.Text = r.Wq.ToString("F4", CultureInfo.InvariantCulture);
            vW.Text = r.W.ToString("F4", CultureInfo.InvariantCulture);

            utilBar.SetRho(r.Rho);
            lblBusy.Text = $"Busy (ρ): {r.Rho * 100:F2} %";
            lblBusy.ForeColor = r.Rho < 0.7 ? Theme.Good : Theme.Warn;
            lblIdle.Text = $"Idle (1 − ρ): {r.Idle * 100:F2} %";
            lblHint.Text = $"Model {model}\r\nArrivals: {a.Description}\r\nService: {sv.Description}";

            var t = new StringBuilder();
            t.AppendLine($"MODEL {model}      (all times in minutes)");
            t.AppendLine(new string('─', 74));
            bool showVar = model != "M/M/1";   // M/M/1 does not need any variance
            t.AppendLine($"Arrivals : {a.Description}");
            t.AppendLine($"           {a.MeanWorking}");
            if (showVar) t.AppendLine($"           {a.VarianceWorking}");
            t.AppendLine($"Service  : {sv.Description}");
            t.AppendLine($"           {sv.MeanWorking}");
            if (showVar) t.AppendLine($"           {sv.VarianceWorking}");
            t.AppendLine();
            t.AppendLine("FORMULAS");
            t.AppendLine(new string('─', 74));
            t.AppendLine("ρ = λ / μ                    Idle = 1 − ρ");
            t.AppendLine(r.LqFormula);
            t.AppendLine("Wq = Lq / λ                  W = Wq + 1/μ                 L = λ · W");
            t.AppendLine();
            t.AppendLine("WORKING");
            t.AppendLine(new string('─', 74));
            t.Append(r.Working);
            txtWorking.Text = t.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");

            rbResults.Checked = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Cannot calculate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
