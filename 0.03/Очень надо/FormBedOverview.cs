using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace Очень_надо
{
    public partial class FormBedOverview : BaseForm
    {
        private Color mainBg = Color.FromArgb(245, 247, 252);

        private TextBox txtSearch;
        private Button btnSearch;

        private TabControl tabDepartments;
        private List<UserControl2> allBeds = new List<UserControl2>();

        public FormBedOverview()
        {
            InitializeComponent();

            Text = "Обзор коек";
            WindowState = FormWindowState.Maximized;
            BackColor = mainBg;

            LoadAllDepartments();
        }

        private void LoadAllDepartments()
        {
            // ❗ не трогаем header из BaseForm
            foreach (Control c in Controls.OfType<Control>().ToList())
            {
                if (!(c is Panel && c.Dock == DockStyle.Top))
                    Controls.Remove(c);
            }

            allBeds.Clear();

            tabDepartments = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(180, 45),
                SizeMode = TabSizeMode.Fixed,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = mainBg
            };

            tabDepartments.DrawItem += TabDepartments_DrawItem;

            Panel top = CreateTop();
            Panel bottom = CreateBottomPanel();

            Controls.Add(tabDepartments);
            Controls.Add(top);
            Controls.Add(bottom);

            DataTable deps = ExecuteQuery("SELECT IDОтделения, Название FROM Отделения");

            foreach (DataRow d in deps.Rows)
            {
                int depId = Convert.ToInt32(d["IDОтделения"]);

                var depTab = new TabPage(d["Название"].ToString())
                {
                    BackColor = mainBg
                };

                var rooms = new TabControl
                {
                    Dock = DockStyle.Fill,
                    Appearance = TabAppearance.FlatButtons,
                    ItemSize = new Size(140, 35),
                    SizeMode = TabSizeMode.Fixed,
                    BackColor = mainBg
                };

                rooms.DrawItem += Rooms_DrawItem;

                depTab.Controls.Add(rooms);
                tabDepartments.TabPages.Add(depTab);

                LoadRooms(rooms, depId);
            }
        }

        // ================= TOP =================
        private Panel CreateTop()
        {
            Panel p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = mainBg
            };

            txtSearch = new TextBox
            {
                Location = new Point(20, 20),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 10f)
            };

            btnSearch = new Button
            {
                Text = "Поиск",
                Location = new Point(360, 18),
                Size = new Size(100, 34),
                BackColor = Color.FromArgb(60, 130, 230),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnSearch.Click += BtnSearch_Click;

            p.Controls.Add(txtSearch);
            p.Controls.Add(btnSearch);

            return p;
        }

        // ================= BOTTOM =================
        private Panel CreateBottomPanel()
        {
            Panel p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = mainBg
            };

            Button btnAuth = new Button
            {
                Text = "Авторизация",
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(60, 130, 230),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Button btnPrint = new Button
            {
                Text = "Распечатать документы",
                Size = new Size(220, 40),
                BackColor = Color.FromArgb(40, 180, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            // ✅ переход на FormLogin
            btnAuth.Click += (s, e) =>
            {
                FormLogin login = new FormLogin();
                login.Show();
                this.Hide();
            };

            btnPrint.Click += BtnPrint_Click;

            int spacing = 20;
            int totalWidth = btnAuth.Width + btnPrint.Width + spacing;

            p.Resize += (s, e) =>
            {
                int x = (p.Width - totalWidth) / 2;

                btnAuth.Left = x;
                btnPrint.Left = btnAuth.Right + spacing;

                btnAuth.Top = 15;
                btnPrint.Top = 15;
            };

            p.Controls.Add(btnAuth);
            p.Controls.Add(btnPrint);

            return p;
        }

        // ================= PRINT =================
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            FormPrintDocuments f = new FormPrintDocuments();
            f.ShowDialog();
        }

        // ================= ROOMS =================
        private void LoadRooms(TabControl rooms, int depId)
        {
            DataTable dt = ExecuteQuery(
                "SELECT IDПалаты, Номер, Пол FROM Палаты WHERE IDОтделения=@id",
                new SqlParameter("@id", depId));

            foreach (DataRow r in dt.Rows)
            {
                int roomId = Convert.ToInt32(r["IDПалаты"]);
                string gender = (r["Пол"]?.ToString() ?? "").ToLower();

                var page = new TabPage("Палата " + r["Номер"])
                {
                    Tag = gender,
                    BackColor = mainBg
                };

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    Padding = new Padding(15),
                    BackColor = mainBg
                };

                page.Controls.Add(flow);
                rooms.TabPages.Add(page);

                LoadBeds(flow, roomId, gender);
            }
        }

        private void LoadBeds(FlowLayoutPanel flow, int roomId, string roomGender)
        {
            DataTable dt = ExecuteQuery(@"
SELECT k.IDКойки, k.Статус,
p.Фамилия, p.Имя, p.Отчество
FROM Койки k
LEFT JOIN Регистрации r ON r.IDКойки = k.IDКойки
LEFT JOIN Пациенты p ON p.СНИЛС = r.СНИЛС
WHERE k.IDПалаты=@id",
            new SqlParameter("@id", roomId));

            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["IDКойки"]);
                string status = (r["Статус"]?.ToString() ?? "").ToLower();

                string fio = "";
                if (status == "занята")
                    fio = $"{r["Фамилия"]} {r["Имя"]} {r["Отчество"]}";

                var bed = new UserControl2(id, status, roomGender, fio);

                allBeds.Add(bed);
                flow.Controls.Add(bed);
            }
        }

        // ================= SEARCH =================
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim().ToLower();

            UserControl2 found = null;

            foreach (var b in allBeds)
            {
                bool match =
                    string.IsNullOrWhiteSpace(text) ||
                    b.BedId.ToString().Contains(text) ||
                    (b.PatientFIO ?? "").ToLower().Contains(text);

                b.Visible = match;

                if (match && found == null)
                    found = b;
            }

            if (found != null)
            {
                var flow = found.Parent as FlowLayoutPanel;
                var room = flow?.Parent as TabPage;
                var rooms = room?.Parent as TabControl;
                var dep = rooms?.Parent as TabPage;

                if (dep != null)
                    tabDepartments.SelectedTab = dep;

                if (room != null)
                    rooms.SelectedTab = room;

                flow?.ScrollControlIntoView(found);
            }
        }

        // ================= DRAW =================
        private void TabDepartments_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tab = (TabControl)sender;
            var page = tab.TabPages[e.Index];

            bool selected = tab.SelectedIndex == e.Index;

            Color bg = selected ? Color.FromArgb(60, 130, 230) : Color.FromArgb(230, 235, 245);
            Color fg = selected ? Color.White : Color.Black;

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                new Font("Segoe UI", 10f, FontStyle.Bold),
                e.Bounds,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }

        private void Rooms_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tab = (TabControl)sender;
            var page = tab.TabPages[e.Index];

            string gender = (page.Tag?.ToString() ?? "");
            bool isMale = gender.StartsWith("м");

            Color bg = isMale ? Color.FromArgb(220, 235, 255) : Color.FromArgb(255, 225, 240);
            Color fg = isMale ? Color.FromArgb(0, 80, 160) : Color.FromArgb(160, 30, 100);

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text + (isMale ? " ♂" : " ♀"),
                new Font("Segoe UI", 9f, FontStyle.Bold),
                e.Bounds,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }

        private DataTable ExecuteQuery(string sql, params SqlParameter[] p)
        {
            return Database.ExecuteQuery(sql, p);
        }
    }
}