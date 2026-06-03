using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace Очень_надо
{
    public partial class FormPatients : BaseForm
    {
        private Color mainBg = Color.FromArgb(245, 247, 252);

        private int selectedBedId = 0;
        private Timer timer = new Timer();
        private string currentUserLogin;
        private string currentUserFIO;
        private string currentUserDepartment;

        public FormPatients(string login)
        {
            InitializeComponent();
            currentUserLogin = login;
            BackColor = mainBg;
            DoubleBuffered = true;

            LoadCurrentUserInfo();
            LoadDepartments();
            ConfigureButtons();
        }
        private void ConfigureButtons()
        {
            if (btnDischarge != null)
            {
                btnDischarge.Text = "Распечатать документы";
                btnDischarge.Click -= BtnPrintDocuments_Click;
                btnDischarge.Click += BtnPrintDocuments_Click;
            }

            if (btnMarkBroken != null)
                btnMarkBroken.Click += btnMarkBroken_Click;

            if (btnRepairBed != null)
                btnRepairBed.Click += btnRepairBed_Click;

            if (button1 != null)
            {
                button1.Click -= button1_Click;
                button1.Click += button1_Click;
            }

            if (btnClose != null)
                btnClose.Click += btnClose_Click;

            if (button2 != null)
                button2.Click += button2_Click;
        }
        private void FormPatients_Load(object sender, EventArgs e)
        {
            timer.Interval = 3000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void LoadCurrentUserInfo()
        {
            if (string.IsNullOrWhiteSpace(currentUserLogin))
            {
                currentUserFIO = "Неизвестный пользователь";
                currentUserDepartment = "";
                return;
            }

            DataTable dt = Database.ExecuteQuery(
                @"SELECT Фамилия, Имя, Отчество, НазваниеОтделения
          FROM Сотрудники
          WHERE Логин = @login",
                new SqlParameter[] { new SqlParameter("@login", currentUserLogin) });

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                currentUserFIO = $"{row["Фамилия"]} {row["Имя"]} {row["Отчество"]}".Trim();
                currentUserDepartment = row["НазваниеОтделения"]?.ToString() ?? "";
            }
            else
            {
                currentUserFIO = currentUserLogin;
                currentUserDepartment = "";
            }
        }
        // =========================
        // ДОБАВИТЬ КОЙКУ
        // =========================
        private void AddNewBed(int roomId)
        {
            // Получаем следующий ID (минимум 101)
            DataTable dt = Database.ExecuteQuery(
                @"SELECT ISNULL(MAX(IDКойки), 100) + 1 AS NextID FROM Койки");

            int nextId = Convert.ToInt32(dt.Rows[0]["NextID"]);
            if (nextId < 101) nextId = 101;

            string sql = @"
        SET IDENTITY_INSERT Койки ON;
        INSERT INTO Койки (IDКойки, IDПалаты, Статус)
        VALUES (@id, @room, N'Свободна');
        SET IDENTITY_INSERT Койки OFF;";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@id", nextId),
        new SqlParameter("@room", roomId)
            };

            Database.ExecuteNonQuery(sql, parameters);
        }

        // =========================
        // УДАЛИТЬ КОЙКУ
        // =========================
        private void DeleteLastBed(int roomId)
        {
            DataTable dt = Database.ExecuteQuery(
        @"SELECT TOP 1 IDКойки 
          FROM Койки 
          WHERE IDПалаты = @room 
            AND Статус = N'Свободна' 
            AND IDКойки > 100
          ORDER BY IDКойки DESC",
        new SqlParameter[] { new SqlParameter("@room", roomId) });

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет коек доступных для удаления.\n\n" +
                                "Разрешено удалять только койки с ID больше 100.",
                                "Удаление запрещено",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int bedIdToDelete = Convert.ToInt32(dt.Rows[0]["IDКойки"]);

            if (MessageBox.Show($"Удалить койку №{bedIdToDelete}?\n\nДанное действие нельзя отменить.",
                                "Подтверждение удаления",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            Database.ExecuteNonQuery(
                "DELETE FROM Койки WHERE IDКойки = @bedId",
                new SqlParameter[] { new SqlParameter("@bedId", bedIdToDelete) });

            MessageBox.Show($"Койка №{bedIdToDelete} успешно удалена.",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void BtnPrintDocuments_Click(object sender, EventArgs e)
        {
            FormMain form = new FormMain(
                "врач", currentUserFIO, currentUserDepartment, currentUserLogin);
            form.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Выберите койку с пациентом для выписки!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DischargePatient(selectedBedId);
        }

        private void DischargePatient(int bedId)
        {
            string connString = @"Data Source=DESKTOP-OEDFTS2\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string selectQuery = @"
                                SELECT r.СНИЛС, r.Фамилия, r.Имя, r.Отчество, r.Диагноз,
                                       r.НазваниеОтделения, r.IDПалаты, r.ДатаПоступления
                                FROM Регистрации r WHERE r.IDКойки = @BedId";

                            string snils = null, fam = null, name = null, otch = null,
                                   diag = null, dep = null;
                            int roomId = 0;
                            DateTime dateIn = DateTime.Now;

                            using (SqlCommand cmd = new SqlCommand(selectQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BedId", bedId);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        MessageBox.Show("Пациент не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return;
                                    }
                                    snils = reader["СНИЛС"].ToString();
                                    fam = reader["Фамилия"].ToString();
                                    name = reader["Имя"].ToString();
                                    otch = reader["Отчество"]?.ToString();
                                    diag = reader["Диагноз"].ToString();
                                    dep = reader["НазваниеОтделения"].ToString();
                                    roomId = Convert.ToInt32(reader["IDПалаты"]);
                                    dateIn = Convert.ToDateTime(reader["ДатаПоступления"]);
                                }
                            }

                            DateTime now = DateTime.Now;
                            string mergeQuery = @" /* ... ваш MERGE запрос ... */ "; 
                            transaction.Commit();
                            MessageBox.Show("Пациент успешно выписан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                Timer_Tick(null, null);
                selectedBedId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выписке пациента:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDepartments()
        {
            DataTable dt;
            if (!string.IsNullOrEmpty(currentUserDepartment))
            {
                dt = Database.ExecuteQuery(
                    "SELECT * FROM Отделения WHERE Название = @depName",
                    new SqlParameter[] { new SqlParameter("@depName", currentUserDepartment) });
            }
            else
            {
                dt = Database.ExecuteQuery("SELECT * FROM Отделения");
            }

            tabControlDepartments.TabPages.Clear();

            foreach (DataRow dr in dt.Rows)
            {
                TabPage tabDept = new TabPage(dr["Название"].ToString())
                {
                    BackColor = mainBg
                };

                TabControl tabRooms = new TabControl
                {
                    Dock = DockStyle.Fill,
                    Appearance = TabAppearance.FlatButtons,
                    ItemSize = new Size(120, 34),
                    SizeMode = TabSizeMode.Fixed,
                    Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                    BackColor = mainBg,
                    DrawMode = TabDrawMode.OwnerDrawFixed
                };

                tabRooms.DrawItem += TabRooms_DrawItem;
                tabDept.Controls.Add(tabRooms);
                tabControlDepartments.TabPages.Add(tabDept);

                LoadRooms(tabRooms, (int)dr["IDОтделения"]);
            }
        }

        private void LoadRooms(TabControl tabRooms, int departmentId)
        {
            SqlParameter[] depParam = new SqlParameter[]
     {
        new SqlParameter("@depId", departmentId)
     };

            DataTable dt = Database.ExecuteQuery(
                "SELECT * FROM Палаты WHERE IDОтделения=@depId",
                depParam);

            foreach (DataRow dr in dt.Rows)
            {
                int roomId = Convert.ToInt32(dr["IDПалаты"]);
                string gender = dr["Пол"].ToString().Trim().ToLower();
                string roomNumber = dr["Номер"].ToString();

                TabPage tabRoom = new TabPage($"Палата {roomNumber} ({GetFreeBedsCount(roomId)})")
                {
                    Tag = roomId,
                    AccessibleDescription = gender,
                    BackColor = mainBg
                };

                // Панель с кнопками
                Panel topPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 58,
                    BackColor = Color.FromArgb(240, 243, 250)
                };

                Button btnAdd = new Button
                {
                    Text = "Добавить койку",
                    Size = new Size(170, 40),
                    Location = new Point(25, 9),
                    BackColor = Color.FromArgb(225, 225, 225),
                    ForeColor = Color.Black,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5f)
                };

                Button btnDelete = new Button
                {
                    Text = "Удалить койку",
                    Size = new Size(150, 40),
                    Location = new Point(205, 9),
                    BackColor = Color.FromArgb(225, 225, 225),
                    ForeColor = Color.Black,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5f)
                };

                topPanel.Controls.Add(btnAdd);
                topPanel.Controls.Add(btnDelete);

                // Панель с койками
                FlowLayoutPanel flpBeds = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = mainBg,
                    Padding = new Padding(20, 15, 20, 15),
                    WrapContents = true
                };

                tabRoom.Controls.Add(flpBeds);
                tabRoom.Controls.Add(topPanel);

                tabRooms.TabPages.Add(tabRoom);

                LoadBeds(flpBeds, roomId, gender);

                // Обработчики кнопок
                btnAdd.Click += (s, e) =>
                {
                    AddNewBed(roomId);
                    LoadBeds(flpBeds, roomId, gender);
                    tabRoom.Text = $"Палата {roomNumber} ({GetFreeBedsCount(roomId)})";
                };

                btnDelete.Click += (s, e) =>
                {
                    DeleteLastBed(roomId);
                    LoadBeds(flpBeds, roomId, gender);
                    tabRoom.Text = $"Палата {roomNumber} ({GetFreeBedsCount(roomId)})";
                };
            }
        }

        private void LoadBeds(FlowLayoutPanel flp, int roomId, string gender)
        {
            flp.Controls.Clear();

            DataTable dt = Database.ExecuteQuery(
                @"SELECT Койки.IDКойки, Койки.Статус,
                 Пациенты.Фамилия, Пациенты.Имя, Пациенты.Отчество
          FROM Койки
          LEFT JOIN Регистрации ON Койки.IDКойки = Регистрации.IDКойки
          LEFT JOIN Пациенты ON Регистрации.СНИЛС = Пациенты.СНИЛС
          WHERE Койки.IDПалаты=@roomId",
                new SqlParameter[] { new SqlParameter("@roomId", roomId) });

            foreach (DataRow dr in dt.Rows)
            {
                int bedId = Convert.ToInt32(dr["IDКойки"]);
                string status = dr["Статус"]?.ToString() ?? "";
                string fio = "";

                if (status.ToLower().Contains("занята"))
                {
                    fio = $"{dr["Фамилия"]} {dr["Имя"]} {dr["Отчество"]}".Trim();
                }

                // Используем UserControl2 — как в главной форме
                UserControl2 bedControl = new UserControl2(bedId, status, gender, fio)
                {
                    Margin = new Padding(12),
                    Size = new Size(160, 110)
                };

                // Добавляем обработчик клика
                bedControl.Click += (s, e) =>
                {
                    selectedBedId = bedId;
                };

                // Если UserControl2 имеет внутренние элементы, которые тоже нужно кликабельными сделать:
                foreach (Control c in bedControl.Controls)
                {
                    c.Click += (s, e) => selectedBedId = bedId;
                }

                flp.Controls.Add(bedControl);
                // allBeds.Add(bedControl); // если нужно для поиска
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            foreach (TabPage dept in tabControlDepartments.TabPages)
            {
                if (dept.Controls.Count == 0) continue;
                TabControl tabRooms = dept.Controls[0] as TabControl;
                if (tabRooms == null) continue;

                foreach (TabPage room in tabRooms.TabPages)
                {
                    if (room.Controls.Count == 0) continue;
                    FlowLayoutPanel flp = room.Controls[0] as FlowLayoutPanel;
                    if (flp == null) continue;

                    int roomId = (int)room.Tag;
                    string gender = room.AccessibleDescription;
                    LoadBeds(flp, roomId, gender);
                }
            }
        }

        private void Bed_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                selectedBedId = Convert.ToInt32(btn.Tag);
            }
        }

        private void btnMarkBroken_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Выберите койку!");
                return;
            }
            Database.ExecuteNonQuery(
                "UPDATE Койки SET Статус='Поломана' WHERE IDКойки=@bed",
                new SqlParameter[] { new SqlParameter("@bed", selectedBedId) });
            MessageBox.Show("Койка помечена как поломанная.");
            Timer_Tick(null, null);
        }

        private void btnRepairBed_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Выберите койку!");
                return;
            }
            Database.ExecuteNonQuery(
                "UPDATE Койки SET Статус='Свободна' WHERE IDКойки=@bed",
                new SqlParameter[] { new SqlParameter("@bed", selectedBedId) });
            MessageBox.Show("Койка восстановлена.");
            Timer_Tick(null, null);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormEditPatient form = new FormEditPatient(currentUserDepartment, currentUserLogin);
            this.Close();
            form.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin f1 = new FormLogin();
            f1.Show();
            this.Close();
        }

        private void TabRooms_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tab = (TabControl)sender;
            var page = tab.TabPages[e.Index];
            string gender = page.AccessibleDescription?.ToLower() ?? "";
            bool isMale = gender.StartsWith("м");
            bool selected = tab.SelectedIndex == e.Index;

            Color bg = selected ? Color.FromArgb(60, 130, 230) :
                       isMale ? Color.FromArgb(225, 240, 255) :
                                Color.FromArgb(255, 230, 245);

            Color fg = selected ? Color.White :
                       isMale ? Color.FromArgb(0, 85, 165) :
                                Color.FromArgb(165, 35, 105);

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            string text = page.Text + (isMale ? " ♂" : " ♀");

            TextRenderer.DrawText(e.Graphics, text,
                new Font("Segoe UI", 9f, FontStyle.Bold),
                e.Bounds, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private int GetFreeBedsCount(int roomId)
        {
            DataTable dt = Database.ExecuteQuery(
                @"SELECT COUNT(*) FROM Койки 
                  WHERE IDПалаты=@roomId AND Статус='Свободна'",
                new SqlParameter[] { new SqlParameter("@roomId", roomId) });

            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }

        private void btnDischarge_Click(object sender, EventArgs e) { }
        private void FormPatients_Load_1(object sender, EventArgs e) { }

        private void FormPatients_Load_2(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }
    }
}