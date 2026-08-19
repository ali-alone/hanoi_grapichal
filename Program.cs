using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new HanoiForm());
    }
}

public class HanoiForm : Form
{
    class Move { public int From, To; public Move(int f, int t) { From = f; To = t; } }

    int diskCount = 4;
    List<Move> moves = new List<Move>();
    List<int>[] pegs = new List<int>[3];
    System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    int currentMoveIndex = 0;
    NumericUpDown nud;
    Button startBtn, resetBtn;
    int pegX0, pegX1, pegX2;
    int pegTopY;
    Random rnd = new Random();

    public HanoiForm()
    {
        Text = "Tower of Hanoi - WinForms";
        ClientSize = new Size(800, 500);
        DoubleBuffered = true;

        // UI
        Label lbl = new Label { Text = "Disks:", Left = 10, Top = 10, AutoSize = true };
        Controls.Add(lbl);

        nud = new NumericUpDown { Left = 60, Top = 6, Minimum = 1, Maximum = 10, Value = diskCount };
        Controls.Add(nud);

        startBtn = new Button { Text = "Start", Left = 160, Top = 4, Width = 80 };
        startBtn.Click += (s, e) => StartSimulation();
        Controls.Add(startBtn);

        resetBtn = new Button { Text = "Reset", Left = 250, Top = 4, Width = 80 };
        resetBtn.Click += (s, e) => ResetSimulation();
        Controls.Add(resetBtn);

        timer.Interval = 300; // ms between moves (کمتر = سریع‌تر)
        timer.Tick += Timer_Tick;

        // pegs init
        for (int i = 0; i < 3; i++) pegs[i] = new List<int>();

        // geometry
        pegTopY = 100;
        pegX0 = ClientSize.Width / 6;
        pegX1 = ClientSize.Width / 2;
        pegX2 = 5 * ClientSize.Width / 6;

        ResetSimulation();
        this.Resize += (s, e) => { pegX0 = ClientSize.Width / 6; pegX1 = ClientSize.Width / 2; pegX2 = 5 * ClientSize.Width / 6; Invalidate(); };
    }

    void ResetSimulation()
    {
        timer.Stop();
        moves.Clear();
        currentMoveIndex = 0;
        diskCount = (int)nud.Value;
        for (int i = 0; i < 3; i++) pegs[i].Clear();
        for (int s = 1; s <= diskCount; s++) pegs[0].Add(s); // larger number = wider disk
        GenerateMoves(diskCount, 0, 2, 1);
        Invalidate();
    }

    void StartSimulation()
    {
        if (moves.Count == 0) return;
        timer.Start();
    }

    void Timer_Tick(object sender, EventArgs e)
    {
        if (currentMoveIndex >= moves.Count)
        {
            timer.Stop();
            return;
        }
        var m = moves[currentMoveIndex++];
        // perform move: pop from source, push to dest
        if (pegs[m.From].Count == 0) return;
        int d = pegs[m.From][pegs[m.From].Count - 1];
        pegs[m.From].RemoveAt(pegs[m.From].Count - 1);
        pegs[m.To].Add(d);
        Invalidate();
    }

    void GenerateMoves(int n, int from, int to, int aux)
    {
        if (n <= 0) return;
        GenerateMoves(n - 1, from, aux, to);
        moves.Add(new Move(from, to));
        GenerateMoves(n - 1, aux, to, from);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // draw pegs
        int pegHeight = 220;
        int pegWidth = 8;
        Brush pegBrush = Brushes.SaddleBrown;
        int baseY = pegTopY + pegHeight;
        g.FillRectangle(pegBrush, pegX0 - pegWidth / 2, pegTopY, pegWidth, pegHeight);
        g.FillRectangle(pegBrush, pegX1 - pegWidth / 2, pegTopY, pegWidth, pegHeight);
        g.FillRectangle(pegBrush, pegX2 - pegWidth / 2, pegTopY, pegWidth, pegHeight);

        // draw base
        g.FillRectangle(Brushes.Sienna, 20, baseY, ClientSize.Width - 40, 12);

        // draw disks on each peg
        DrawDisksOnPeg(g, pegs[0], pegX0, baseY);
        DrawDisksOnPeg(g, pegs[1], pegX1, baseY);
        DrawDisksOnPeg(g, pegs[2], pegX2, baseY);

        // info text
        string info = $"Disks: {diskCount}    Moves: {moves.Count}    Done: {currentMoveIndex}/{moves.Count}";
        g.DrawString(info, this.Font, Brushes.Black, 10, ClientSize.Height - 30);
    }

    void DrawDisksOnPeg(Graphics g, List<int> stack, int pegX, int baseY)
    {
        int diskHeight = 22;
        for (int i = 0; i < stack.Count; i++)
        {
            int diskSize = stack[i]; // 1..N; bigger = wider
            int y = baseY - 12 - (stack.Count - i) * diskHeight;
            int maxWidth = 220;
            int minWidth = 40;
            int width = minWidth + (diskSize - 1) * ((maxWidth - minWidth) / Math.Max(1, diskCount - 1));
            int x = pegX - width / 2;
            Rectangle r = new Rectangle(x, y, width, diskHeight - 2);
            // color by size
            Color c = ColorFromSize(diskSize);
            using (Brush b = new SolidBrush(c))
            {
                g.FillRoundedRectangle(b, r, 6);
            }
            g.DrawRoundedRectangle(Pens.Black, r, 6);
        }
    }

    // small helpers to draw rounded rect (Graphics doesn't have directly; simple implementation)
    // We'll add extension-like methods here:
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // nothing special
    }

    Color ColorFromSize(int s)
    {
        // map size to hue
        int hue = (s * 37) % 360;
        return HsvToColor(hue, 0.6f, 0.9f);
    }

    // Very small HSV->Color helper
    Color HsvToColor(double h, double s, double v)
    {
        int hi = (int)(h / 60) % 6;
        double f = h / 60 - Math.Floor(h / 60);
        v = v * 255;
        int p = (int)(v * (1 - s));
        int q = (int)(v * (1 - f * s));
        int t = (int)(v * (1 - (1 - f) * s));
        int vi = (int)v;
        switch (hi)
        {
            case 0: return Color.FromArgb(vi, t, p);
            case 1: return Color.FromArgb(q, vi, p);
            case 2: return Color.FromArgb(p, vi, t);
            case 3: return Color.FromArgb(p, q, vi);
            case 4: return Color.FromArgb(t, p, vi);
            default: return Color.FromArgb(vi, p, q);
        }
    }
}

// Small drawing helpers (extension methods mimic rounded rectangle)
static class GraphicsExtensions
{
    public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle r, int radius)
    {
        using (var path = RoundedRect(r, radius))
            g.FillPath(brush, path);
    }

    public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle r, int radius)
    {
        using (var path = RoundedRect(r, radius))
            g.DrawPath(pen, path);
    }

    static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        if (diameter > bounds.Width) diameter = bounds.Width;
        if (diameter > bounds.Height) diameter = bounds.Height;
        Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
        // top left
        path.AddArc(arc, 180, 90);
        // top right
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        // bottom right
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        // bottom left
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }
}
