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

        private bool isHovering;
        private Timer animTimer;
        private float hoverProgress = 0f;

        public event EventHandler BedClicked;

        public BedControl(int bedId, string status, string gender)
        {
            BedId = bedId;
            Status = Normalize(status);
            Gender = Normalize(gender);

            DoubleBuffered = true;
            Size = new Size(168, 152);
            Cursor = Cursors.Hand;
            Margin = new Padding(10);

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            MouseEnter += (s, e) => { isHovering = true; StartAnim(); };
            MouseLeave += (s, e) => { isHovering = false; StartAnim(); };
            Click += (s, e) => BedClicked?.Invoke(this, EventArgs.Empty);
        }

        private string Normalize(string s)
        {
            return (s ?? "").ToLower().Trim();
        }

        // ================= ЦВЕТА =================
        private Color GetBaseColor()
        {
            return Status == "свободна"
                ? Color.FromArgb(235, 255, 240)
                : Color.FromArgb(255, 240, 240);
        }

        private Color GetBadgeColor()
        {
            return Status == "свободна"
                ? Color.FromArgb(140, 215, 170)
                : Color.FromArgb(255, 160, 160);
        }

        private Color GetBedIconColor()
        {
            return Status == "свободна"
                ? Color.FromArgb(40, 170, 120)
                : Color.FromArgb(220, 70, 70);
        }

        // ================= АНИМАЦИЯ =================
        private void StartAnim()
        {
            if (animTimer == null)
            {
                animTimer = new Timer { Interval = 16 };
                animTimer.Tick += AnimTick;
            }
            animTimer.Start();
        }

        private void AnimTick(object sender, EventArgs e)
        {
            float target = isHovering ? 1f : 0f;
            hoverProgress += (target - hoverProgress) * 0.25f;

            if (Math.Abs(hoverProgress - target) < 0.01f)
            {
                hoverProgress = target;
                animTimer.Stop();
            }
            Invalidate();
        }

        // ================= PAINT =================
        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = GetRoundedPath(rect, 20))
            {
                // Тень
                using (GraphicsPath shadow = GetRoundedPath(new Rectangle(4, 6, Width - 9, Height - 10), 20))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                {
                    g.FillPath(shadowBrush, shadow);
                }

                // Фон карточки
                Color baseColor = GetBaseColor();
                using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                    rect, Color.White, baseColor, LinearGradientMode.Vertical))
                {
                    g.FillPath(bgBrush, path);
                }

                // Лёгкое свечение при наведении
                if (hoverProgress > 0.01f)
                {
                    using (SolidBrush glow = new SolidBrush(Color.FromArgb((int)(45 * hoverProgress), GetBadgeColor())))
                    {
                        g.FillPath(glow, path);
                    }
                }

                // Граница
                using (Pen borderPen = new Pen(Color.FromArgb(200, 210, 220), 1.5f))
                {
                    g.DrawPath(borderPen, path);
                }

                DrawContent(g);
            }
        }

        // ================= СОДЕРЖИМОЕ КАРТОЧКИ =================
        private void DrawContent(Graphics g)
        {
            string genderIcon = Gender.Contains("муж") ? "♂" : "♀";

            using (Font titleFont = new Font("Segoe UI", 9f))
            using (Font numberFont = new Font("Segoe UI", 26f, FontStyle.Bold))
            using (Font genderFont = new Font("Segoe UI", 19f, FontStyle.Bold))
            using (Font statusFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                // Надпись "КОЙКА"
                g.DrawString("КОЙКА", titleFont, Brushes.Gray, 16, 12);

                // Круг с номером
                Rectangle circleRect = new Rectangle(22, 38, 78, 78);
                using (SolidBrush circleBrush = new SolidBrush(Color.White))
                using (Pen circlePen = new Pen(GetBadgeColor(), 6f))
                {
                    g.FillEllipse(circleBrush, circleRect);
                    g.DrawEllipse(circlePen, circleRect);
                }

                // Номер койки внутри круга
                string numText = BedId.ToString();
                SizeF numSize = g.MeasureString(numText, numberFont);
                using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(40, 40, 50)))
                {
                    float x = 22 + (78 - numSize.Width) / 2f;
                    float y = 38 + (78 - numSize.Height) / 2f - 2;
                    g.DrawString(numText, numberFont, numberBrush, x, y);
                }

                // Иконка пола (♂ / ♀)
                Brush genderBrush = Gender.Contains("муж") ? Brushes.SteelBlue : Brushes.DeepPink;
                g.DrawString(genderIcon, genderFont, genderBrush, 118, 42);

                // Иконка кровати
                DrawBedIcon(g, 18, 115, GetBedIconColor());

                // Бейдж статуса
                Color badgeColor = GetBadgeColor();
                Rectangle badgeRect = new Rectangle(16, 118, 98, 26);
                using (SolidBrush badgeBrush = new SolidBrush(badgeColor))
                {
                    g.FillRectangle(badgeBrush, badgeRect);
                }

                string statusText = Status == "свободна" ? "СВОБОДНА" : "ЗАНЯТА";
                g.DrawString(statusText, statusFont, Brushes.White, 19, 123);
            }
        }

        // Простая иконка кровати
        private void DrawBedIcon(Graphics g, int x, int y, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush brush = new SolidBrush(color))
            {
                // Основание
                g.FillRectangle(brush, x + 6, y + 14, 44, 6);

                // Матрас
                g.FillRectangle(brush, x + 8, y + 10, 40, 8);

                // Подушка
                g.FillEllipse(brush, x + 10, y + 6, 10, 6);

                // Спинка слева
                g.FillRectangle(brush, x + 4, y + 6, 4, 16);

                // Спинка справа
                g.FillRectangle(brush, x + 48, y + 10, 4, 12);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle r, int radius)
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