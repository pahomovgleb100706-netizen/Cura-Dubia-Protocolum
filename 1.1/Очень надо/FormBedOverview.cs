using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;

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

            Text = "Обзор всех коек";
            WindowState = FormWindowState.Maximized;
            BackColor = mainBg;
            DoubleBuffered = true;

            LoadAllDepartments();
        }

        private void LoadAllDepartments()
        {
            Controls.Clear();
            allBeds.Clear();

            // =========================
            // SEARCH
            // =========================

            txtSearch = new TextBox
            {
                Size = new Size(260, 34),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSearch = new Button
            {
                Text = "🔍",
                Size = new Size(70, 30),
                FlatStyle = FlatStyle.Standard,
                Font = new Font("Segoe UI", 10f),
                UseVisualStyleBackColor = true
            };

            btnSearch.Click += BtnSearch_Click;

            Controls.Add(txtSearch);
            Controls.Add(btnSearch);

            // =========================
            // TAB CONTROL
            // =========================

            tabDepartments = new TabControl
            {
                Height = 540,
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(160, 42),
                SizeMode = TabSizeMode.Fixed,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = mainBg,
                DrawMode = TabDrawMode.OwnerDrawFixed
            };

            tabDepartments.DrawItem += TabDepartments_DrawItem;

            Controls.Add(tabDepartments);

            // =========================
            // BUTTONS
            // =========================

            Button btnAuth = new Button
            {
                Text = "Авторизация",
                Size = new Size(185, 46),
                FlatStyle = FlatStyle.Standard,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                UseVisualStyleBackColor = true
            };

            Button btnPrint = new Button
            {
                Text = "Распечатать документы",
                Size = new Size(250, 46),
                FlatStyle = FlatStyle.Standard,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                UseVisualStyleBackColor = true
            };

            btnAuth.Anchor = AnchorStyles.Bottom;
            btnPrint.Anchor = AnchorStyles.Bottom;

            btnAuth.Click += (s, e) =>
            {
                new FormLogin().Show();
                Hide();
            };

            btnPrint.Click += (s, e) =>
            {
                new FormPrintDocuments().Show();
                Hide();
            };

            Controls.Add(btnAuth);
            Controls.Add(btnPrint);

            // =========================
            // LAYOUT
            // =========================

            void UpdateLayout()
            {
                int downShift = 23;
                int upShift = 15;

                btnAuth.Location = new Point(
                    ClientSize.Width / 2 - 230,
                    ClientSize.Height - 110 + downShift - upShift);

                btnPrint.Location = new Point(
                    ClientSize.Width / 2,
                    ClientSize.Height - 110 + downShift - upShift);

                tabDepartments.Width = ClientSize.Width - 40;

                tabDepartments.Left =
                    (ClientSize.Width - tabDepartments.Width) / 2;

                int topOffset = 10;

                tabDepartments.Top =
                    btnAuth.Top - tabDepartments.Height - topOffset;

                int searchBottom = tabDepartments.Top - 6;

                txtSearch.Location = new Point(
                    20,
                    searchBottom - txtSearch.Height);

                btnSearch.Location = new Point(
                    txtSearch.Right + 5,
                    searchBottom - btnSearch.Height);
            }

            UpdateLayout();
            Resize += (s, e) => UpdateLayout();

            // =========================
            // DATA
            // =========================

            DataTable deps =
           ExecuteQuery(@"
        SELECT IDОтделения, Название
        FROM Отделения
        ORDER BY 
            CASE 
                WHEN Название LIKE N'%Педиатр%' THEN 1
                WHEN Название LIKE N'%Терап%' THEN 2
                WHEN Название LIKE N'%Кардио%' THEN 3
                WHEN Название LIKE N'%Хир%' THEN 4
                WHEN Название LIKE N'%Травм%' THEN 5
                ELSE 100
            END
    ");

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
                    ItemSize = new Size(145, 34),
                    SizeMode = TabSizeMode.Fixed,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    BackColor = mainBg,
                    DrawMode = TabDrawMode.OwnerDrawFixed
                };

                rooms.DrawItem += Rooms_DrawItem;

                depTab.Controls.Add(rooms);
                tabDepartments.TabPages.Add(depTab);

                LoadRooms(rooms, depId);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim().ToLower();

            UserControl2 found = null;

            foreach (var b in allBeds)
            {
                bool match =
                    string.IsNullOrWhiteSpace(text)
                    || b.BedId.ToString().Contains(text)
                    || (b.PatientFIO ?? "").ToLower().Contains(text);

                b.Visible = match;

                if (match && found == null)
                    found = b;
            }

            if (found != null)
            {
                var flow = found.Parent as FlowLayoutPanel;
                var room = flow?.Parent as TabPage;
                var roomsTab = room?.Parent as TabControl;
                var dep = roomsTab?.Parent as TabPage;

                if (dep != null)
                    tabDepartments.SelectedTab = dep;

                if (room != null && roomsTab != null)
                    roomsTab.SelectedTab = room;

                flow?.ScrollControlIntoView(found);
            }
        }

        private void LoadRooms(TabControl rooms, int depId)
        {
            DataTable dt =
                ExecuteQuery(
                    "SELECT IDПалаты, Номер, Пол FROM Палаты WHERE IDОтделения=@id",
                    new SqlParameter("@id", depId));

            foreach (DataRow r in dt.Rows)
            {
                int roomId = Convert.ToInt32(r["IDПалаты"]);
                string roomNum = r["Номер"].ToString();
                string gender = (r["Пол"]?.ToString() ?? "").ToLower();

                var page = new TabPage("Палата " + roomNum)
                {
                    Tag = gender,
                    BackColor = mainBg
                };

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    Padding = new Padding(20),
                    BackColor = mainBg
                };

                page.Controls.Add(flow);
                rooms.TabPages.Add(page);

                LoadBeds(flow, roomId, gender);
            }
        }

        private void LoadBeds(FlowLayoutPanel flow, int roomId, string roomGender)
        {
            flow.Controls.Clear();

            DataTable dt =
                ExecuteQuery(@"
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
                string status = r["Статус"]?.ToString() ?? "";

                string fio =
                    status.ToLower().Contains("занята")
                        ? $"{r["Фамилия"]} {r["Имя"]} {r["Отчество"]}"
                        : "";

                var bed = new UserControl2(id, status, roomGender, fio)
                {
                    Margin = new Padding(16)
                };

                allBeds.Add(bed);
                flow.Controls.Add(bed);
            }
        }

        private void TabDepartments_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tab = (TabControl)sender;
            var page = tab.TabPages[e.Index];

            bool selected = tab.SelectedIndex == e.Index;

            Color bg = selected
                ? Color.FromArgb(60, 130, 230)
                : Color.FromArgb(236, 240, 248);

            Color fg = selected
                ? Color.White
                : Color.FromArgb(45, 45, 55);

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                new Font("Segoe UI", 10f, FontStyle.Bold),
                e.Bounds,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void Rooms_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tab = (TabControl)sender;
            var page = tab.TabPages[e.Index];

            string gender = page.Tag?.ToString() ?? "";
            bool isMale = gender.StartsWith("м");
            bool selected = tab.SelectedIndex == e.Index;

            Color bg = selected
                ? Color.FromArgb(60, 130, 230)
                : isMale
                    ? Color.FromArgb(225, 240, 255)
                    : Color.FromArgb(255, 230, 245);

            Color fg = selected
                ? Color.White
                : isMale
                    ? Color.FromArgb(0, 85, 165)
                    : Color.FromArgb(165, 35, 105);

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            string text = page.Text + (isMale ? " ♂" : " ♀");

            TextRenderer.DrawText(
                e.Graphics,
                text,
                new Font("Segoe UI", 9f, FontStyle.Bold),
                e.Bounds,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private DataTable ExecuteQuery(string sql, params SqlParameter[] p)
        {
            return Database.ExecuteQuery(sql, p);
        }
    }
}