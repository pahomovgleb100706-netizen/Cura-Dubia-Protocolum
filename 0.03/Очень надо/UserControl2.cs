using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class UserControl2 : UserControl
    {
        public int BedId { get; }
        public string PatientFIO { get; }
        public string Status { get; }
        public string RoomGender { get; }

        private Panel card;

        private Image maleIcon;
        private Image femaleIcon;

        public UserControl2(int bedId, string status, string roomGender, string fio)
        {
            BedId = bedId;
            Status = status ?? "";
            RoomGender = Normalize(roomGender);
            PatientFIO = fio ?? "";

            Init();
        }

        private void Init()
        {
            Size = new Size(220, 140);
            Margin = new Padding(10);

            LoadIcons();

            card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BaseColor()
            };

            card.Paint += DrawCard;

            Controls.Add(card);
        }

        // ================= ICONS =================
        private void LoadIcons()
        {
            try
            {
                maleIcon = Image.FromFile("male.png");
                femaleIcon = Image.FromFile("female.png");
            }
            catch
            {
                maleIcon = null;
                femaleIcon = null;
            }
        }

        private string Normalize(string g)
        {
            g = (g ?? "").ToLower();

            if (g.StartsWith("м")) return "м";
            if (g.StartsWith("ж")) return "ж";

            return "";
        }

        // ================= COLOR =================
        private Color BaseColor()
        {
            string s = (Status ?? "").ToLower();

            bool isBroken = s.Contains("полом");
            bool isBusy = s.Contains("зан");

            // 🟡 Поломанная койка
            if (isBroken)
                return Color.FromArgb(220, 150, 70); // нежный желто-оранжевый

            if (RoomGender == "м")
                return isBusy ? Color.FromArgb(35, 55, 90) : Color.FromArgb(235, 245, 255);

            if (RoomGender == "ж")
                return isBusy ? Color.FromArgb(90, 35, 60) : Color.FromArgb(255, 235, 245);

            return isBusy ? Color.FromArgb(40, 40, 40) : Color.FromArgb(240, 248, 255);
        }

        public void SetHighlight(bool on)
        {
            card.BackColor = on ? Color.FromArgb(255, 255, 180) : BaseColor();
            card.Invalidate();
        }

        // ================= ROUNDED PANEL =================
        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        // ================= DRAW =================
        private void DrawCard(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width, Height);

            using (GraphicsPath path = RoundedRect(rect, 18))
            {
                card.Region = new Region(path);

                using (Brush b = new SolidBrush(card.BackColor))
                    g.FillPath(b, path);

                DrawBorder(g, path);
            }

            DrawContent(g);
        }

        private void DrawBorder(Graphics g, GraphicsPath path)
        {
            Color borderColor =
                RoomGender == "м" ? Color.DodgerBlue :
                RoomGender == "ж" ? Color.DeepPink :
                Color.Gray;

            g.DrawPath(new Pen(borderColor, 2), path);
        }

        // ================= CONTENT =================
        private void DrawContent(Graphics g)
        {
            string s = (Status ?? "").ToLower();

            bool isBroken = s.Contains("полом");
            bool isBusy = s.Contains("зан");

            var textBrush =
                isBroken ? Brushes.Black :
                isBusy ? Brushes.White : Brushes.Black;

            var smallBrush =
                isBroken ? Brushes.Black :
                isBusy ? Brushes.White : Brushes.Gray;

            using (Font fioFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font small = new Font("Segoe UI", 8f))
            {
                var (line1, line2) = FormatFIO(PatientFIO);

                DrawCenteredText(g, line1, fioFont, textBrush, 45);
                DrawCenteredText(g, line2, fioFont, textBrush, 65);

                Image icon = RoomGender == "м" ? maleIcon :
                             RoomGender == "ж" ? femaleIcon : null;

                if (icon != null)
                {
                    g.DrawImage(icon, new Rectangle(Width - 45, 8, 28, 28));
                }

                string statusText =
                    isBroken ? "ПОЛОМАНА" :
                    isBusy ? "ЗАНЯТА" :
                    "СВОБОДНА";

                g.DrawString(statusText, small, smallBrush, 15, 95);

                using (SolidBrush badge = new SolidBrush(Color.FromArgb(0, 122, 204)))
                {
                    g.FillRectangle(badge, Width - 55, Height - 28, 45, 20);
                }

                g.DrawString($"№{BedId}", small, Brushes.White,
                    Width - 50, Height - 26);
            }
        }

        // ================= CENTER TEXT =================
        private void DrawCenteredText(Graphics g, string text, Font font, Brush brush, float y)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            SizeF size = g.MeasureString(text, font);
            float x = (Width - size.Width) / 2;

            g.DrawString(text, font, brush, x, y);
        }

        // ================= FIO =================
        private (string line1, string line2) FormatFIO(string fio)
        {
            if (string.IsNullOrWhiteSpace(fio))
                return ("Свободна", "");

            string[] p = fio.Trim().Split(' ');

            if (p.Length == 1)
                return (p[0], "");

            if (p.Length == 2)
                return (p[0], p[1]);

            return (p[0], $"{p[1]} {p[2]}");
        }
    }
}