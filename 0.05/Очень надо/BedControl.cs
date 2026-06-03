using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Очень_надо
{
    public class BedControl : UserControl
    {
        public int BedId { get; private set; }
        public string Status { get; private set; }
        public string Gender { get; private set; }

        private bool isSelected = false;
        private bool isHovering = false;

        private Color currentColor;

        private Timer animTimer;
        private float hoverProgress = 0f;

        public event EventHandler BedClicked;

        public BedControl(int bedId, string status, string gender)
        {
            BedId = bedId;
            Status = (status ?? "свободна").ToLower().Trim();
            Gender = (gender ?? "мужской").ToLower().Trim();

            DoubleBuffered = true;
            Size = new Size(140, 120);
            Margin = new Padding(10);
            Cursor = Cursors.Hand;

            currentColor = GetColor();

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            MouseEnter += (s, e) => { isHovering = true; StartAnim(); };
            MouseLeave += (s, e) => { isHovering = false; StartAnim(); };
            Click += (s, e) => BedClicked?.Invoke(this, EventArgs.Empty);
        }

        // ================= SELECTION =================
        public void SetSelected(bool selected)
        {
            isSelected = selected;
            StartAnim();
            Invalidate();
        }

        // ================= COLOR =================
        private Color GetColor()
        {
            if (Status == "свободна")
                return Color.FromArgb(140, 220, 170);

            if (Status == "занята")
                return Color.FromArgb(255, 160, 160);

            return Color.FromArgb(200, 200, 200);
        }

        // ================= STATUS UPDATE =================
        public void UpdateStatus(string newStatus)
        {
            newStatus = (newStatus ?? "").ToLower().Trim();
            if (newStatus == Status) return;

            Status = newStatus;
            StartAnim();
        }

        // ================= ANIMATION =================
        private void StartAnim()
        {
            if (animTimer == null)
            {
                animTimer = new Timer();
                animTimer.Interval = 15;
                animTimer.Tick += AnimTick;
            }

            animTimer.Start();
        }

        private void AnimTick(object sender, EventArgs e)
        {
            Color target = GetColor();

            currentColor = Lerp(currentColor, target, 0.12f);

            float step = isHovering ? 0.08f : -0.08f;
            hoverProgress += step;

            if (hoverProgress < 0f) hoverProgress = 0f;
            if (hoverProgress > 1f) hoverProgress = 1f;

            if (Close(currentColor, target) &&
                (hoverProgress == 0f || hoverProgress == 1f))
            {
                animTimer.Stop();
            }

            Invalidate();
        }

        // ================= LAYOUT =================
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Region = new Region(GetPath(ClientRectangle, 18));
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // убираем стандартный фон
        }

        // ================= DRAW =================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(245, 247, 250)))
                g.FillRectangle(bg, rect);

            using (GraphicsPath path = GetPath(rect, 18))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Light(currentColor),
                    currentColor,
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(brush, path);
                }

                using (Pen p = new Pen(Color.FromArgb(150, currentColor), 1.2f))
                    g.DrawPath(p, path);

                // ================= HOVER EFFECT =================
                if (hoverProgress > 0f)
                {
                    Rectangle fill = new Rectangle(
                        rect.X,
                        rect.Y,
                        (int)(rect.Width * Ease(hoverProgress)),
                        rect.Height);

                    using (SolidBrush hb = new SolidBrush(Color.FromArgb(60, currentColor)))
                        g.FillRectangle(hb, fill);
                }

                // ================= SELECTION BORDER =================
                if (isSelected)
                {
                    using (Pen p2 = new Pen(Color.FromArgb(255, 255, 215, 0), 3))
                    {
                        p2.Alignment = PenAlignment.Inset;
                        g.DrawPath(p2, path);
                    }
                }

                DrawText(g);
            }
        }

        // ================= TEXT =================
        private void DrawText(Graphics g)
        {
            Color text = hoverProgress > 0.5f
                ? Color.White
                : Color.FromArgb(40, 40, 55);

            using (Font f1 = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Font f2 = new Font("Segoe UI", 9))
            using (Font f3 = new Font("Segoe UI", 9, FontStyle.Bold))
            using (Font f4 = new Font("Segoe UI", 24, FontStyle.Bold))
            using (Brush b = new SolidBrush(text))
            {
                g.DrawString("КОЙКА", f2, Brushes.Gray, 18, 8);
                g.DrawString(BedId.ToString(), f1, b, 18, 25);

                g.DrawString(Status.ToUpper(), f3, b, 18, 80);

                string gender = Gender == "мужской" ? "♂" : "♀";
                Brush gb = Gender == "мужской"
                    ? Brushes.SteelBlue
                    : Brushes.DeepPink;

                g.DrawString(gender, f4, gb, 92, 25);
            }
        }

        // ================= UTILS =================
        private Color Lerp(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private bool Close(Color a, Color b)
        {
            return Math.Abs(a.R - b.R) < 3 &&
                   Math.Abs(a.G - b.G) < 3 &&
                   Math.Abs(a.B - b.B) < 3;
        }

        private float Ease(float t)
        {
            return t * t * (3f - 2f * t);
        }

        private Color Light(Color c)
        {
            return Color.FromArgb(
                Math.Min(255, c.R + 30),
                Math.Min(255, c.G + 30),
                Math.Min(255, c.B + 30));
        }

        private GraphicsPath GetPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();

            p.StartFigure();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();

            return p;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BedControl
            // 
            this.Name = "BedControl";
            this.Load += new System.EventHandler(this.BedControl_Load);
            this.ResumeLayout(false);

        }

        private void BedControl_Load(object sender, EventArgs e)
        {

        }
    }
}