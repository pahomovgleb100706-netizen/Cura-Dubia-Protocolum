using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class BaseForm : Form
    {
        private int baseWidth;
        private int baseHeight;
        private readonly Dictionary<Control, Rectangle> originalBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();

        private Panel headerPanel;
        private Label appTitleLabel;
        private PictureBox snakePicture;
        private Button themeButton;
        private Label hintLabel;

        private Timer hintTimer;
        private Timer themeTimer;

        private bool isDarkTheme = false;        // ← По умолчанию светлая тема
        private float themeProgress = 1f;

        private const int SnakeMaxSize = 72;

        // ================= ЦВЕТА =================
        private readonly Color lightBack = Color.FromArgb(255, 248, 240);
        private readonly Color darkBack = Color.FromArgb(23, 23, 32);

        private readonly Color lightHeader = Color.FromArgb(245, 240, 255);
        private readonly Color darkHeader = Color.FromArgb(35, 35, 48);

        private readonly Color lightText = Color.FromArgb(45, 40, 55);
        private readonly Color darkText = Color.FromArgb(230, 230, 255);

        private readonly Color lightButton = Color.FromArgb(220, 215, 245);
        private readonly Color darkButton = Color.FromArgb(65, 65, 88);

        private readonly Color accentColor = Color.FromArgb(110, 70, 150);

        private readonly List<string> hints = new List<string>
        {
            "Где диагноз — под вопросом, лечим строго с перекосом",
            "Если всё не очень ясно — лечим долго и опасно",
            "Сомневается наука — включим Cura Dubia",
            "Сомнение — основание для терапии",
            "Неясный случай подлежит обязательному лечению согласно протоколу",
            "Если медицина не уверена — система уверена за неё",
            "Отсутствие диагноза не освобождает от терапии",
            "Лечение проводится независимо от наличия медицинских оснований",
            "Состояние пациента уточняется после завершения терапии",
            "Если врач не знает сам — лечим строго по часам",
            "Где диагноз не родился — пациент уже смирился"
        };

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Text = "Cura Dubia Protocolum";
            this.Font = new Font("Segoe UI", 9.75f);
            this.DoubleBuffered = true;
            this.BackColor = lightBack;                 // Светлая тема по умолчанию

            CreateHeader();
            LoadSnakeImage();
            CreateHintLabel();
            InitThemeAnimation();

            baseWidth = ClientSize.Width;
            baseHeight = ClientSize.Height - headerPanel.Height;

            SaveOriginalState(Controls);
            UpdateHeaderLayout();
            ShowRandomHint();

            this.Resize += BaseForm_Resize;
            // headerPanel.Paint больше не подписываем — линия убрана
        }

        private void CreateHintLabel()
        {
            hintLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10.9f, FontStyle.Italic),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = accentColor,
                BackColor = Color.Transparent,
                Height = 58,
                Dock = DockStyle.Bottom,
                Padding = new Padding(20, 8, 20, 12)
            };
            this.Controls.Add(hintLabel);

            hintTimer = new Timer { Interval = 8000 };
            hintTimer.Tick += (s, ev) => ShowRandomHint();
            hintTimer.Start();
        }

        private void ShowRandomHint()
        {
            if (hints.Count == 0) return;
            string hint = hints[new Random().Next(hints.Count)];
            hintLabel.Text = "« " + hint + " »";

            hintLabel.ForeColor = isDarkTheme
                ? Color.FromArgb(195, 165, 235)
                : accentColor;
        }

        private void CreateHeader()
        {
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = lightHeader          // Светлый заголовок по умолчанию
            };
            this.Controls.Add(headerPanel);

            snakePicture = new PictureBox
            {
                Size = new Size(SnakeMaxSize, SnakeMaxSize),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(snakePicture);

            appTitleLabel = new Label
            {
                Text = "CURA DUBIA PROTOCOLUM",
                Font = new Font("Garamond", 32f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = lightText,                    // светлый текст по умолчанию
                BackColor = Color.Transparent,
                AutoSize = false,
                Height = 85,
                Padding = new Padding(0, 12, 0, 0)
            };
            headerPanel.Controls.Add(appTitleLabel);

            themeButton = new Button
            {
                Size = new Size(56, 56),
                FlatStyle = FlatStyle.Flat,
                BackColor = lightButton,                  // светлая кнопка по умолчанию
                ForeColor = lightText,
                Font = new Font("Segoe UI Symbol", 24f),
                Cursor = Cursors.Hand
            };
            themeButton.FlatAppearance.BorderSize = 0;
            themeButton.Click += ThemeButton_Click;
            themeButton.Paint += ThemeButton_Paint;
            MakeButtonCircular(themeButton);
            this.Controls.Add(themeButton);
        }

        private void LoadSnakeImage()
        {
            Bitmap source = Properties.Resources.snake;
            Bitmap bmp = new Bitmap(SnakeMaxSize, SnakeMaxSize);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.Clear(Color.Transparent);
                g.DrawImage(source, 0, 0, SnakeMaxSize, SnakeMaxSize);
            }
            snakePicture.Image = bmp;
            MakePictureBoxCircular(snakePicture);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        private void ThemeButton_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            string icon = isDarkTheme ? "☀" : "🌙";

            using (Font font = new Font("Segoe UI Symbol", themeButton.Height * 0.53f))
            {
                SizeF size = e.Graphics.MeasureString(icon, font);
                float x = (themeButton.Width - size.Width) / 2f;
                float y = (themeButton.Height - size.Height) / 2f - 2;

                using (Brush brush = new SolidBrush(themeButton.ForeColor))
                {
                    e.Graphics.DrawString(icon, font, brush, x, y);
                }
            }
        }

        private void ThemeButton_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            themeProgress = 0f;
            themeTimer.Start();
            ShowRandomHint();
            UpdateControlsForTheme(this);
            headerPanel.Invalidate();
            themeButton.Invalidate();
        }

        private void InitThemeAnimation()
        {
            themeTimer = new Timer { Interval = 16 };
            themeTimer.Tick += ThemeTimer_Tick;
        }

        private void ThemeTimer_Tick(object sender, EventArgs e)
        {
            themeProgress += 0.09f;
            if (themeProgress >= 1f)
            {
                themeProgress = 1f;
                themeTimer.Stop();
            }

            this.BackColor = Lerp(lightBack, darkBack);
            headerPanel.BackColor = Lerp(lightHeader, darkHeader);
            UpdateControlsForTheme(this);
            headerPanel.Invalidate();
        }

        private Color Lerp(Color from, Color to)
        {
            Color start = isDarkTheme ? from : to;
            Color end = isDarkTheme ? to : from;

            int r = (int)(start.R + (end.R - start.R) * themeProgress);
            int g = (int)(start.G + (end.G - start.G) * themeProgress);
            int b = (int)(start.B + (end.B - start.B) * themeProgress);
            return Color.FromArgb(r, g, b);
        }

        private void UpdateControlsForTheme(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && c != hintLabel && c != appTitleLabel)
                    lbl.ForeColor = isDarkTheme ? darkText : lightText;

                if (c is Button btn && btn != themeButton)
                {
                    btn.ForeColor = isDarkTheme ? darkText : lightText;
                    btn.BackColor = isDarkTheme ? darkButton : lightButton;
                }

                if (c.HasChildren)
                    UpdateControlsForTheme(c);
            }

            appTitleLabel.ForeColor = isDarkTheme ? Color.FromArgb(235, 235, 255) : lightText;
            hintLabel.ForeColor = isDarkTheme ? Color.FromArgb(195, 165, 235) : accentColor;
        }

        private void BaseForm_Resize(object sender, EventArgs e)
        {
            if (baseWidth <= 0 || this.WindowState == FormWindowState.Minimized) return;

            float scaleX = (float)this.ClientSize.Width / baseWidth;
            float scaleY = (float)(this.ClientSize.Height - headerPanel.Height) / baseHeight;
            float scale = Math.Min(scaleX, scaleY);
            scale = Math.Max(0.78f, Math.Min(1.48f, scale));

            foreach (var kvp in originalBounds)
            {
                Control c = kvp.Key;
                if (c == themeButton || c == hintLabel) continue;

                Rectangle r = kvp.Value;
                c.Bounds = new Rectangle(
                    (int)(r.Left * scale),
                    (int)(r.Top * scale),
                    (int)(r.Width * scale),
                    (int)(r.Height * scale));

                if (originalFontSizes.ContainsKey(c))
                {
                    float newSize = originalFontSizes[c] * scale;
                    c.Font = new Font(c.Font.FontFamily, Math.Max(9.3f, newSize), c.Font.Style);
                }
            }

            headerPanel.Height = (int)(110 * scale);
            int iconSize = Math.Min(SnakeMaxSize, (int)(74 * scale));
            snakePicture.Size = new Size(iconSize, iconSize);
            MakePictureBoxCircular(snakePicture);

            UpdateHeaderLayout();
            themeButton.Invalidate();
        }

        private void UpdateHeaderLayout()
        {
            int padding = 28;
            snakePicture.Location = new Point(
                headerPanel.Width - snakePicture.Width - padding,
                (headerPanel.Height - snakePicture.Height) / 2);

            appTitleLabel.Size = new Size(480, 85);
            appTitleLabel.Location = new Point(
                (headerPanel.Width - appTitleLabel.Width) / 2,
                (headerPanel.Height - appTitleLabel.Height) / 2 - 4);

            themeButton.Location = new Point(
                this.ClientSize.Width - themeButton.Width - padding,
                this.ClientSize.Height - themeButton.Height - padding);
        }

        private void MakePictureBoxCircular(PictureBox pb)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(2, 2, pb.Width - 5, pb.Height - 5);
                pb.Region = new Region(path);
            }
        }

        private void MakeButtonCircular(Button btn)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, btn.Width, btn.Height);
                btn.Region = new Region(path);
            }
        }

        private void SaveOriginalState(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c == headerPanel || c == hintLabel) continue;
                originalBounds[c] = c.Bounds;
                if (c.Font != null)
                    originalFontSizes[c] = c.Font.SizeInPoints;
                if (c.HasChildren)
                    SaveOriginalState(c.Controls);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(840, 620);
            this.MinimumSize = new System.Drawing.Size(700, 520);
            this.Name = "BaseForm";
            this.Load += new System.EventHandler(this.BaseForm_Load_1);
            this.ResumeLayout(false);
        }

        private void BaseForm_Load(object sender, EventArgs e) { }
        private void BaseForm_Load_1(object sender, EventArgs e) { }
    }

}