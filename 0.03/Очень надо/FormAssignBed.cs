using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Очень_надо
{
    public partial class FormAssignBed : BaseForm
    {
        private readonly Patient currentPatient;

        private readonly Color mainBg = Color.FromArgb(248, 250, 255);
        private readonly Color headerPanelColor = Color.FromArgb(245, 247, 252);

        public FormAssignBed(Patient patient)
        {
            InitializeComponent();
            currentPatient = patient;

            this.Text = "Cura Dubia Protocolum — Назначение койки";
            this.BackColor = mainBg;
            this.Font = new Font("Segoe UI", 9.75f);

            btnClose.Text = "← Назад";
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.BackColor = Color.FromArgb(230, 235, 245);
            btnClose.ForeColor = Color.FromArgb(50, 50, 70);
            btnClose.Click += (s, e) => this.Close();

            LoadDepartments();
        }

        private void LoadDepartments()
        {
            tabControlDepartments.TabPages.Clear();

            var dtDepartments = ExecuteQuery("SELECT IDОтделения, Название FROM [Отделения] ORDER BY Название");

            foreach (DataRow row in dtDepartments.Rows)
            {
                int depId = Convert.ToInt32(row["IDОтделения"]);
                string depName = row["Название"].ToString();

                var deptTab = new TabPage(depName) { BackColor = mainBg };

                var roomsTab = new TabControl
                {
                    Dock = DockStyle.Fill,
                    DrawMode = TabDrawMode.OwnerDrawFixed,
                    Font = new Font("Segoe UI", 9.75f, FontStyle.Bold),
                    ItemSize = new Size(130, 35)
                };

                roomsTab.DrawItem += Rooms_DrawItem;
                deptTab.Controls.Add(roomsTab);
                tabControlDepartments.TabPages.Add(deptTab);

                LoadRooms(roomsTab, depId);
            }
        }

        private void Rooms_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tc = (TabControl)sender;
            var page = tc.TabPages[e.Index];
            string gender = page.AccessibleDescription ?? "";

            bool isMale = gender.ToLower().Contains("муж");
            Color bg = isMale ? Color.FromArgb(225, 240, 255) : Color.FromArgb(255, 230, 245);
            Color textColor = isMale ? Color.FromArgb(0, 90, 170) : Color.FromArgb(170, 30, 110);

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            string text = page.Text + (isMale ? " ♂" : " ♀");

            TextRenderer.DrawText(e.Graphics, text,
                new Font("Segoe UI", 9.75f, FontStyle.Bold),
                e.Bounds, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void LoadRooms(TabControl roomsTabControl, int depId)
        {
            var dtRooms = ExecuteQuery(
                "SELECT IDПалаты, Номер, Пол FROM [Палаты] WHERE IDОтделения = @depId",
                new SqlParameter("@depId", depId));

            foreach (DataRow row in dtRooms.Rows)
            {
                int roomId = Convert.ToInt32(row["IDПалаты"]);
                string roomNum = row["Номер"].ToString();
                string gender = row["Пол"].ToString();

                var roomTab = new TabPage($"Палата {roomNum}")
                {
                    Tag = roomId,
                    AccessibleDescription = gender,
                    BackColor = mainBg
                };

                var topPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 58,
                    BackColor = headerPanelColor
                };

                var btnAdd = new Button
                {
                    Text = "+ Добавить койку",
                    Size = new Size(170, 40),
                    Location = new Point(25, 9),
                    BackColor = Color.FromArgb(60, 140, 230),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                };

                var btnDelete = new Button
                {
                    Text = "Удалить койку",
                    Size = new Size(150, 40),
                    Location = new Point(205, 9),
                    BackColor = Color.FromArgb(220, 70, 70),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                };

                topPanel.Controls.Add(btnAdd);
                topPanel.Controls.Add(btnDelete);

                var bedsFlow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = mainBg,
                    Padding = new Padding(20, 15, 20, 15),
                    WrapContents = true
                };

                roomTab.Controls.Add(bedsFlow);
                roomTab.Controls.Add(topPanel);
                roomsTabControl.TabPages.Add(roomTab);

                LoadBeds(bedsFlow, roomId, gender);

                btnAdd.Click += (s, e) =>
                {
                    AddNewBed(roomId);
                    LoadBeds(bedsFlow, roomId, gender);
                };

                btnDelete.Click += (s, e) =>
                {
                    DeleteLastBed(roomId);
                    LoadBeds(bedsFlow, roomId, gender);
                };
            }
        }

        // Самое стабильное добавление: глобальный MAX + 1
        private void AddNewBed(int roomId)
        {
            var dt = ExecuteQuery("SELECT ISNULL(MAX(IDКойки), 0) + 1 AS NextNumber FROM [Койки]");

            int nextNumber = Convert.ToInt32(dt.Rows[0]["NextNumber"]);

            string sql = $@"
                SET IDENTITY_INSERT [Койки] ON;
                INSERT INTO [Койки] (IDКойки, IDПалаты, Статус) 
                VALUES ({nextNumber}, @room, N'Свободна');
                SET IDENTITY_INSERT [Койки] OFF;";

            ExecuteNonQuery(sql, new SqlParameter("@room", roomId));
        }

        private void DeleteLastBed(int roomId)
        {
            ExecuteNonQuery(@"
                DELETE FROM [Койки]
                WHERE IDКойки = (
                    SELECT MAX(IDКойки)
                    FROM [Койки]
                    WHERE IDПалаты = @room 
                      AND Статус = N'Свободна'
                )",
                new SqlParameter("@room", roomId));
        }

        private void LoadBeds(FlowLayoutPanel flow, int roomId, string gender)
        {
            flow.Controls.Clear();

            var dtBeds = ExecuteQuery(
                "SELECT IDКойки, Статус FROM [Койки] WHERE IDПалаты = @room ORDER BY IDКойки",
                new SqlParameter("@room", roomId));

            foreach (DataRow row in dtBeds.Rows)
            {
                int bedId = Convert.ToInt32(row["IDКойки"]);
                string status = row["Статус"].ToString().Trim();

                var bed = new BedControl(bedId, status, gender)
                {
                    Margin = new Padding(12),
                    Size = new Size(168, 152)
                };

                bed.BedClicked += (s, e) => AssignBedToPatient(bedId);
                flow.Controls.Add(bed);
            }
        }

        private void AssignBedToPatient(int bedId)
        {
            var dt = ExecuteQuery("SELECT Статус, IDПалаты FROM [Койки] WHERE IDКойки = @id",
                new SqlParameter("@id", bedId));

            if (dt.Rows.Count == 0 || dt.Rows[0]["Статус"].ToString().Trim() != "Свободна")
            {
                MessageBox.Show("Койка уже занята или недоступна.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roomId = Convert.ToInt32(dt.Rows[0]["IDПалаты"]);

            var genderDt = ExecuteQuery("SELECT Пол FROM [Палаты] WHERE IDПалаты = @room",
                new SqlParameter("@room", roomId));

            if (genderDt.Rows.Count > 0 && genderDt.Rows[0]["Пол"].ToString() != currentPatient.Gender)
            {
                MessageBox.Show("Нельзя заселить пациента в палату другого пола!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Занять койку №{bedId} для пациента?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ExecuteNonQuery("UPDATE [Койки] SET Статус = N'Занята' WHERE IDКойки = @id",
                new SqlParameter("@id", bedId));

            ExecuteNonQuery(@"
                INSERT INTO [Регистрации] 
                (Фамилия, Имя, Отчество, СНИЛС, IDКойки, IDПалаты, ДатаПоступления, Диагноз, НазваниеОтделения, Год, Месяц)
                SELECT p.Фамилия, p.Имя, p.Отчество, p.СНИЛС, @bed, @room, GETDATE(), @diag, o.Название, 
                       YEAR(GETDATE()), MONTH(GETDATE())
                FROM [Пациенты] p 
                JOIN [Палаты] pa ON pa.IDПалаты = @room 
                JOIN [Отделения] o ON o.IDОтделения = pa.IDОтделения 
                WHERE p.СНИЛС = @snils",
                new SqlParameter("@bed", bedId),
                new SqlParameter("@room", roomId),
                new SqlParameter("@snils", currentPatient.SNILS),
                new SqlParameter("@diag", currentPatient.Diagnosis ?? "Не указан"));

            MessageBox.Show("Пациент успешно размещён на койке!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            new FormPatientInfo(currentPatient).Show();
            this.Hide();
        }

        private DataTable ExecuteQuery(string sql, params SqlParameter[] p)
            => Database.ExecuteQuery(sql, p ?? Array.Empty<SqlParameter>());

        private void ExecuteNonQuery(string sql, params SqlParameter[] p)
            => Database.ExecuteNonQuery(sql, p ?? Array.Empty<SqlParameter>());

        private void tabControlDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}