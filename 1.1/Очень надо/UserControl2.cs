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
            Size = new Size(205, 145);
            Margin = new Padding(12);
            BackColor = Color.Transparent;

            card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BaseColor()
            };

            card.Paint += DrawCard;
            Controls.Add(card);
            SetupImprovedHoverAnimation();
        }

        private void SetupImprovedHoverAnimation()
        {
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = GetHoverColor();
                card.Invalidate();
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = BaseColor();
                card.Invalidate();
            };

            this.MouseEnter += (s, e) => { card.BackColor = GetHoverColor(); card.Invalidate(); };
            this.MouseLeave += (s, e) => { card.BackColor = BaseColor(); card.Invalidate(); };
        }

        private string Normalize(string g)
        {
            g = (g ?? "").ToLower();
            if (g.StartsWith("м")) return "м";
            if (g.StartsWith("ж")) return "ж";
            return "";
        }

        // ================= ЦВЕТА (улучшено для женских) =================
        private Color BaseColor()
        {
            bool isBusy = Status.ToLower().Contains("зан");
            bool isBroken = Status.ToLower().Contains("полом");

            if (isBroken)
                return Color.FromArgb(220, 140, 70);

            if (isBusy)
            {
                return RoomGender == "м" ? Color.FromArgb(28, 48, 85) :      // Мужские - глубокий синий
                       RoomGender == "ж" ? Color.FromArgb(110, 35, 70) :    // Женские - благородный бордовый
                       Color.FromArgb(55, 55, 70);
            }

            // Свободные
            return RoomGender == "м" ? Color.FromArgb(230, 245, 255) :      // Светло-голубой
                   RoomGender == "ж" ? Color.FromArgb(255, 235, 245) :      // Нежно-розовый
                   Color.FromArgb(240, 248, 255);
        }

        private Color GetHoverColor()
        {
            bool isBusy = Status.ToLower().Contains("зан");
            bool isBroken = Status.ToLower().Contains("полом");

            if (isBroken)
                return Color.FromArgb(240, 170, 90);

            if (isBusy)
            {
                return RoomGender == "м" ? Color.FromArgb(45, 70, 120) :     // Тёмно-синий hover
                       RoomGender == "ж" ? Color.FromArgb(140, 45, 85) :     // Красивый малиново-бордовый hover
                       Color.FromArgb(70, 70, 90);
            }

            // Hover для свободных
            return RoomGender == "м" ? Color.FromArgb(190, 235, 255) :
                   RoomGender == "ж" ? Color.FromArgb(255, 215, 235) :
                   Color.FromArgb(225, 245, 255);
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DrawCard(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);

            using (GraphicsPath path = RoundedRect(rect, 22))
            {
                card.Region = new Region(path);
                using (Brush brush = new SolidBrush(card.BackColor))
                    g.FillPath(brush, path);

                Color borderColor = Status.ToLower().Contains("зан") ? Color.FromArgb(215, 55, 55) :
                                   RoomGender == "м" ? Color.FromArgb(50, 130, 240) :
                                   Color.FromArgb(225, 60, 140);

                g.DrawPath(new Pen(borderColor, 2.8f), path);
            }

            DrawContent(g);
        }

        private void DrawContent(Graphics g)
        {
            bool isBusy = Status.ToLower().Contains("зан");
            bool isBroken = Status.ToLower().Contains("полом");

            bool isDark = card.BackColor.GetBrightness() < 0.55;

            Brush textBrush = isDark ? Brushes.White : Brushes.Black;
            Brush smallBrush = isDark ? Brushes.WhiteSmoke : Brushes.Gray;

            using (Font fioFont = new Font("Segoe UI", 9.7f, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 8.4f))
            {
                var (line1, line2) = FormatFIO(PatientFIO);

                if (!string.IsNullOrWhiteSpace(line1))
                    DrawCenteredText(g, line1, fioFont, textBrush, 37);

                if (!string.IsNullOrWhiteSpace(line2))
                    DrawCenteredText(g, line2, fioFont, textBrush, 57);

                string statusText = isBroken ? "ПОЛОМАНА" : isBusy ? "ЗАНЯТА" : "СВОБОДНА";
                g.DrawString(statusText, smallFont, smallBrush, 18, 89);

                // Бейдж
                Color badgeColor = isBusy ? Color.FromArgb(200, 45, 45) : Color.FromArgb(0, 125, 220);
                using (SolidBrush badge = new SolidBrush(badgeColor))
                {
                    g.FillRectangle(badge, Width - 63, Height - 33, 53, 23);
                }

                g.DrawString($"№{BedId}", smallFont, Brushes.White, Width - 58, Height - 30);
            }
        }

        private void DrawCenteredText(Graphics g, string text, Font font, Brush brush, float y)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            SizeF size = g.MeasureString(text, font);
            float x = (Width - size.Width) / 2;
            g.DrawString(text, font, brush, x, y);
        }

        private (string line1, string line2) FormatFIO(string fio)
        {
            if (string.IsNullOrWhiteSpace(fio))
                return ("Свободна", "");

            string[] parts = fio.Trim().Split(' ');
            if (parts.Length == 1) return (parts[0], "");
            if (parts.Length == 2) return (parts[0], parts[1]);
            return (parts[0], $"{parts[1]} {parts[2]}");
        }
    }
}