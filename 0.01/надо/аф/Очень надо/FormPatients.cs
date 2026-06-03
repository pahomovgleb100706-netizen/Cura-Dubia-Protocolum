using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormPatients : Form
    {
        private int selectedBedId = 0;
        private Timer timer = new Timer();

        // Поля для текущего пользователя
        private string currentUserLogin;
        private string currentUserDepartment;

        public FormPatients(string login)
        {
            InitializeComponent();
            currentUserLogin = login;

            LoadCurrentUserDepartment(); // узнаём отделение текущего сотрудника
            LoadDepartments();           // грузим только своё отделение
        }

        private void FormPatients_Load(object sender, EventArgs e)
        {
            timer.Interval = 3000; // 3 сек
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void LoadCurrentUserDepartment()
        {
            DataTable dt = Database.ExecuteQuery(
                "SELECT НазваниеОтделения FROM Сотрудники WHERE Логин=@login",
                new SqlParameter[] { new SqlParameter("@login", currentUserLogin) }
            );

            if (dt.Rows.Count > 0)
            {
                currentUserDepartment = dt.Rows[0]["НазваниеОтделения"].ToString();
            }
            else
            {
                MessageBox.Show("Пользователь не найден!");
                currentUserDepartment = "";
            }
        }

        private void LoadDepartments()
        {
            DataTable dt;

            // Для врачей показываем только своё отделение
            if (!string.IsNullOrEmpty(currentUserDepartment))
            {
                dt = Database.ExecuteQuery(
                    "SELECT * FROM Отделения WHERE Название=@depName",
                    new SqlParameter[] { new SqlParameter("@depName", currentUserDepartment) }
                );
            }
            else
            {
                // Для администраторов — все отделения
                dt = Database.ExecuteQuery("SELECT * FROM Отделения");
            }

            foreach (DataRow dr in dt.Rows)
            {
                TabPage tabDept = new TabPage(dr["Название"].ToString());
                TabControl tabRooms = new TabControl { Dock = DockStyle.Fill };

                tabRooms.DrawMode = TabDrawMode.OwnerDrawFixed;
                tabRooms.DrawItem += TabRooms_DrawItem;

                tabDept.Controls.Add(tabRooms);
                tabControlDepartments.TabPages.Add(tabDept);

                LoadRooms(tabRooms, (int)dr["IDОтделения"]);
            }
        }

        private void LoadRooms(TabControl tabRooms, int departmentId)
        {
            DataTable dt = Database.ExecuteQuery(
                "SELECT * FROM Палаты WHERE IDОтделения=@depId",
                new SqlParameter[] { new SqlParameter("@depId", departmentId) }
            );

            foreach (DataRow dr in dt.Rows)
            {
                int roomId = Convert.ToInt32(dr["IDПалаты"]);
                string gender = dr["Пол"].ToString().Trim();
                int freeBeds = GetFreeBedsCount(roomId);

                TabPage tabRoom = new TabPage($"{dr["Номер"]} ({freeBeds})")
                {
                    Tag = roomId,
                    AccessibleDescription = gender,
                    BackColor = gender.ToLower() == "мужской" ? Color.LightBlue : Color.LightPink
                };

                FlowLayoutPanel flpBeds = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = tabRoom.BackColor
                };

                LoadBeds(flpBeds, roomId, gender);
                tabRoom.Controls.Add(flpBeds);
                tabRooms.TabPages.Add(tabRoom);
            }
        }

        private void LoadBeds(FlowLayoutPanel flp, int roomId, string gender)
        {
            flp.Controls.Clear();
            DataTable dt = Database.ExecuteQuery(
                "SELECT Койки.IDКойки, Койки.Статус, Пациенты.Фамилия, Пациенты.Имя, Пациенты.Отчество " +
                "FROM Койки " +
                "LEFT JOIN Регистрации ON Койки.IDКойки = Регистрации.IDКойки AND Регистрации.ДатаВыписки IS NULL " +
                "LEFT JOIN Пациенты ON Регистрации.СНИЛС = Пациенты.СНИЛС " +
                "WHERE Койки.IDПалаты=@roomId",
                new SqlParameter[] { new SqlParameter("@roomId", roomId) }
            );

            foreach (DataRow dr in dt.Rows)
            {
                string status = dr["Статус"].ToString().Trim().ToLower();
                string text = status == "занята"
                    ? $"{dr["Фамилия"]} {dr["Имя"]} {dr["Отчество"]}"
                    : $"Койка {dr["IDКойки"]}";

                Button btnBed = new Button
                {
                    Text = text,
                    Tag = dr["IDКойки"],
                    Width = 120,
                    Height = 60,
                    Margin = new Padding(10),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    BackColor = status == "свободна" ? Color.LightGreen :
                                status == "занята" ? Color.Red : Color.Gray,
                    ForeColor = gender.Trim().ToLower() == "мужской" ? Color.Blue : Color.Magenta
                };

                btnBed.Click += Bed_Click;
                flp.Controls.Add(btnBed);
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

                    // Обновляем кнопки койки (только имена пациентов или "Койка X")
                    LoadBeds(flp, roomId, gender);

                    // Обновляем текст вкладки палаты (номер + свободные койки)
                    int freeBeds = GetFreeBedsCount(roomId);
                    string roomNumber = room.Text.Split('(')[0].Trim();
                    room.Text = $"{roomNumber} ({freeBeds})"; // если не хочешь видеть свободные койки на вкладке, оставь просто roomNumber
                    room.ForeColor = freeBeds == 0 ? Color.DarkRed : Color.Black;
                }
            }
        }

        private void Bed_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Tag == null) return;
            selectedBedId = Convert.ToInt32(btn.Tag);
        }

        private void btnMarkBroken_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Выберите койку для пометки как поломанную!");
                return;
            }

            Database.ExecuteNonQuery(
                "UPDATE Койки SET Статус='Поломана' WHERE IDКойки=@bed",
                new SqlParameter[] { new SqlParameter("@bed", selectedBedId) }
            );

            MessageBox.Show("Койка помечена как поломанная.");
            Timer_Tick(null, null);
        }

        private void btnRepairBed_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Выберите койку для восстановления!");
                return;
            }

            Database.ExecuteNonQuery(
                "UPDATE Койки SET Статус='Свободна' WHERE IDКойки=@bed",
                new SqlParameter[] { new SqlParameter("@bed", selectedBedId) }
            );

            MessageBox.Show("Койка восстановлена и доступна для пациентов.");
            Timer_Tick(null, null);
        }

        private void btnDischarge_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Выберите койку для выписки пациента!");
                return;
            }

            if (MessageBox.Show("Выписать пациента?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            DataTable dt = Database.ExecuteQuery(
                @"SELECT r.СНИЛС, r.Фамилия, r.Имя, r.Отчество, r.IDКойки, r.IDПалаты, r.Диагноз, r.НазваниеОтделения, r.ДатаПоступления
                  FROM Регистрации r
                  WHERE r.IDКойки=@bed AND r.ДатаВыписки IS NULL",
                new SqlParameter[] { new SqlParameter("@bed", selectedBedId) }
            );

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Пациент не найден или уже выписан.");
                return;
            }

            DataRow dr = dt.Rows[0];
            string snils = dr["СНИЛС"].ToString();
            string lastName = dr["Фамилия"].ToString();
            string firstName = dr["Имя"].ToString();
            string middleName = dr["Отчество"].ToString();
            int bedId = Convert.ToInt32(dr["IDКойки"]);
            int roomId = Convert.ToInt32(dr["IDПалаты"]);
            string diagnosis = dr["Диагноз"].ToString();
            string department = dr["НазваниеОтделения"].ToString();
            DateTime dateIn = Convert.ToDateTime(dr["ДатаПоступления"]);
            DateTime dateOut = DateTime.Now;

            // Удаляем старые записи пациента из ЕжемесячныеОтчёты
            Database.ExecuteNonQuery(
                "DELETE FROM ЕжемесячныеОтчёты WHERE СНИЛС = @snils",
                new SqlParameter[] { new SqlParameter("@snils", snils) }
            );

            // Вставляем новую запись в ЕжемесячныеОтчёты
            Database.ExecuteNonQuery(
                @"INSERT INTO ЕжемесячныеОтчёты
                  (Фамилия, Имя, Отчество, СНИЛС, ДатаПоступления, ДатаВыписки, IDКойки, IDПалаты, Диагноз, НазваниеОтделения, Год, Месяц)
                  VALUES (@lastName, @firstName, @middleName, @snils, @dateIn, @dateOut,
                          @bedId, @roomId, @diagnosis, @department, @year, @month)",
                new SqlParameter[]
                {
                    new SqlParameter("@lastName", lastName),
                    new SqlParameter("@firstName", firstName),
                    new SqlParameter("@middleName", middleName),
                    new SqlParameter("@snils", snils),
                    new SqlParameter("@dateIn", dateIn),
                    new SqlParameter("@dateOut", dateOut),
                    new SqlParameter("@bedId", bedId),
                    new SqlParameter("@roomId", roomId),
                    new SqlParameter("@diagnosis", diagnosis),
                    new SqlParameter("@department", department),
                    new SqlParameter("@year", dateOut.Year),
                    new SqlParameter("@month", dateOut.Month)
                }
            );

            // Удаляем пациента из Регистрации
            Database.ExecuteNonQuery(
                "DELETE FROM Регистрации WHERE IDКойки=@bed AND СНИЛС=@snils",
                new SqlParameter[]
                {
                    new SqlParameter("@bed", bedId),
                    new SqlParameter("@snils", snils)
                }
            );

            // Удаляем пациента из Пациенты
            Database.ExecuteNonQuery(
                "DELETE FROM Пациенты WHERE СНИЛС=@snils",
                new SqlParameter[] { new SqlParameter("@snils", snils) }
            );

            // Освобождаем койку
            Database.ExecuteNonQuery(
                "UPDATE Койки SET Статус='Свободна' WHERE IDКойки=@bed",
                new SqlParameter[] { new SqlParameter("@bed", bedId) }
            );

            MessageBox.Show("Пациент выписан, данные сохранены в ежемесячном отчёте, койка освобождена.");
            selectedBedId = 0;
            Timer_Tick(null, null);
        }

        private void TabRooms_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;
            TabPage page = tabControl.TabPages[e.Index];

            string gender = page.AccessibleDescription?.ToLower() ?? "мужской";

            Color backColor = gender == "мужской"
                ? Color.LightBlue
                : Color.LightPink;

            Color textColor = page.ToolTipText == "FULL"
                ? Color.DarkRed
                : Color.Black;

            using (SolidBrush brush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                e.Font,
                e.Bounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }

        private int GetFreeBedsCount(int roomId)
        {
            DataTable dt = Database.ExecuteQuery(
                "SELECT COUNT(*) FROM Койки WHERE IDПалаты=@roomId AND Статус='Свободна'",
                new SqlParameter[] { new SqlParameter("@roomId", roomId) }
            );

            return Convert.ToInt32(dt.Rows[0][0]);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormEditPatient form = new FormEditPatient();
            form.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin f1 = new FormLogin();
            f1.Show();
            this.Close();
        }

        private void tabControlDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Можно оставить пустым или реализовать дополнительные действия при смене вкладки
        }
    }
}