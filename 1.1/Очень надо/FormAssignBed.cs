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

        private readonly Color mainBg =
            Color.FromArgb(245, 247, 252);

        private readonly Color headerPanelColor =
            Color.FromArgb(240, 243, 250);

        private Timer timer =
            new Timer();

        // =========================
        // КОНСТРУКТОР
        // =========================

        public FormAssignBed(
            Patient patient)
        {
            InitializeComponent();

            currentPatient =
                patient;

            Text =
                "Cura Dubia Protocolum — Назначение койки";

            BackColor =
                mainBg;

            Font =
                new Font(
                    "Segoe UI",
                    9.75f);

            DoubleBuffered = true;

            ConfigureMainTabs();

            ConfigureButtons();

            LoadDepartments();
        }

        // =========================
        // CONFIGURE
        // =========================

        private void ConfigureMainTabs()
        {
            tabControlDepartments.DrawMode =
                TabDrawMode.OwnerDrawFixed;

            tabControlDepartments.ItemSize =
                new Size(140, 36);

            tabControlDepartments.SizeMode =
                TabSizeMode.Fixed;

            tabControlDepartments.DrawItem +=
                TabDepartments_DrawItem;
        }

        private void ConfigureButtons()
        {
            btnClose.Text =
                "← Назад";

            btnClose.FlatStyle =
                FlatStyle.Flat;

            btnClose.BackColor =
                Color.FromArgb(
                    230,
                    235,
                    245);

            btnClose.ForeColor =
                Color.FromArgb(
                    50,
                    50,
                    70);

            btnClose.Click +=
                BtnClose_Click;
        }

        // =========================
        // LOAD
        // =========================

        private void FormAssignBed_Load(
            object sender,
            EventArgs e)
        {
            timer.Interval = 3000;

            timer.Tick += Timer_Tick;

            timer.Start();
        }

        // =========================
        // TIMER
        // =========================

        private void Timer_Tick(
            object sender,
            EventArgs e)
        {
            foreach (TabPage dept
                in tabControlDepartments.TabPages)
            {
                if (dept.Controls.Count == 0)
                    continue;

                TabControl tabRooms =
                    dept.Controls[0]
                    as TabControl;

                if (tabRooms == null)
                    continue;

                foreach (TabPage room
                    in tabRooms.TabPages)
                {
                    FlowLayoutPanel flow =
                        null;

                    foreach (Control c
                        in room.Controls)
                    {
                        if (c is FlowLayoutPanel)
                        {
                            flow =
                                (FlowLayoutPanel)c;

                            break;
                        }
                    }

                    if (flow == null)
                        continue;

                    int roomId =
                        (int)room.Tag;

                    string gender =
                        room.AccessibleDescription;

                    LoadBeds(
                        flow,
                        roomId,
                        gender);
                }
            }
        }

        // =========================
        // НАЗАД
        // =========================

        private void BtnClose_Click(
            object sender,
            EventArgs e)
        {
            if (MessageBox.Show(
                "Отменить регистрацию пациента?\n\nПациент будет удалён из базы.",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                DeleteCurrentPatient();

                new FormPatientInfo()
                    .Show();

                Close();
            }
        }

        // =========================
        // УДАЛЕНИЕ ПАЦИЕНТА
        // =========================

        private void DeleteCurrentPatient()
        {
            try
            {
                string query =
                    @"DELETE FROM Пациенты
                      WHERE СНИЛС = @SNILS";

                SqlParameter[] parameters =
                {
                    new SqlParameter(
                        "@SNILS",
                        currentPatient.SNILS)
                };

                Database.ExecuteNonQuery(
                    query,
                    parameters);

                string deleteReg =
                    @"DELETE FROM Регистрации
                      WHERE СНИЛС = @SNILS";

                Database.ExecuteNonQuery(
                    deleteReg,
                    parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении пациента:\n"
                    + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================
        // ОТДЕЛЕНИЯ
        // =========================

        private void LoadDepartments()
        {
            tabControlDepartments
                .TabPages
                .Clear();

            DataTable dtDepartments =
                ExecuteQuery(
                    @"SELECT
                        IDОтделения,
                        Название
                      FROM Отделения
                      ORDER BY Название");

            foreach (DataRow row
                in dtDepartments.Rows)
            {
                int depId =
                    Convert.ToInt32(
                        row["IDОтделения"]);

                string depName =
                    row["Название"]
                    .ToString();

                TabPage deptTab =
                    new TabPage(depName)
                    {
                        BackColor =
                            mainBg
                    };

                TabControl roomsTab =
                    new TabControl
                    {
                        Dock =
                            DockStyle.Fill,

                        Appearance =
                            TabAppearance.FlatButtons,

                        DrawMode =
                            TabDrawMode.OwnerDrawFixed,

                        ItemSize =
                            new Size(120, 34),

                        SizeMode =
                            TabSizeMode.Fixed,

                        Font =
                            new Font(
                                "Segoe UI",
                                7f,
                                FontStyle.Bold),

                        BackColor =
                            mainBg
                    };

                roomsTab.DrawItem +=
                    Rooms_DrawItem;

                deptTab.Controls.Add(
                    roomsTab);

                tabControlDepartments
                    .TabPages
                    .Add(deptTab);

                LoadRooms(
                    roomsTab,
                    depId);
            }
        }

        // =========================
        // DRAW DEPARTMENTS
        // =========================

        private void TabDepartments_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            TabControl tab =
                sender as TabControl;

            TabPage page =
                tab.TabPages[e.Index];

            bool selected =
                tab.SelectedIndex == e.Index;

            Color bg =
                selected
                ? Color.FromArgb(
                    60,
                    130,
                    230)
                : Color.FromArgb(
                    225,
                    230,
                    240);

            Color fg =
                selected
                ? Color.White
                : Color.FromArgb(
                    40,
                    40,
                    40);

            e.Graphics.FillRectangle(
                new SolidBrush(bg),
                e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                new Font(
                    "Segoe UI",
                    9f,
                    FontStyle.Bold),
                e.Bounds,
                fg,
                TextFormatFlags
                    .HorizontalCenter
                | TextFormatFlags
                    .VerticalCenter);
        }

        // =========================
        // DRAW ROOMS
        // =========================

        private void Rooms_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            TabControl tc =
                (TabControl)sender;

            TabPage page =
                tc.TabPages[e.Index];

            string gender =
                page.AccessibleDescription
                ?? "";

            bool isMale =
                gender.ToLower()
                .Contains("муж");

            bool selected =
                tc.SelectedIndex == e.Index;

            Color bg =
                selected
                ? Color.FromArgb(
                    60,
                    130,
                    230)
                : isMale
                    ? Color.FromArgb(
                        225,
                        240,
                        255)
                    : Color.FromArgb(
                        255,
                        230,
                        245);

            Color textColor =
                selected
                ? Color.White
                : isMale
                    ? Color.FromArgb(
                        0,
                        90,
                        170)
                    : Color.FromArgb(
                        170,
                        30,
                        110);

            e.Graphics.FillRectangle(
                new SolidBrush(bg),
                e.Bounds);

            string text =
                page.Text
                + (isMale
                    ? " ♂"
                    : " ♀");

            TextRenderer.DrawText(
                e.Graphics,
                text,
                new Font(
                    "Segoe UI",
                    9f,
                    FontStyle.Bold),
                e.Bounds,
                textColor,
                TextFormatFlags
                    .HorizontalCenter
                | TextFormatFlags
                    .VerticalCenter);
        }

        // =========================
        // ПАЛАТЫ
        // =========================

        private void LoadRooms(
           TabControl roomsTabControl,
    int depId)
        {
            DataTable dtRooms =
                ExecuteQuery(
                    @"SELECT
                IDПалаты,
                Номер,
                Пол
              FROM Палаты
              WHERE IDОтделения = @depId",
                    new SqlParameter("@depId", depId));

            foreach (DataRow row in dtRooms.Rows)
            {
                int roomId = Convert.ToInt32(row["IDПалаты"]);
                string roomNum = row["Номер"].ToString();
                string gender = row["Пол"].ToString();

                TabPage roomTab = new TabPage($"Палата {roomNum}")
                {
                    Tag = roomId,
                    AccessibleDescription = gender,
                    BackColor = mainBg
                };

                // Только FlowLayoutPanel с койками (без верхней панели с кнопками)
                FlowLayoutPanel bedsFlow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = mainBg,
                    Padding = new Padding(20, 15, 20, 15),
                    WrapContents = true
                };

                roomTab.Controls.Add(bedsFlow);
                roomsTabControl.TabPages.Add(roomTab);

                LoadBeds(bedsFlow, roomId, gender);
            }
        }

        // =========================
        // КОЙКИ
        // =========================

        private void LoadBeds(
     FlowLayoutPanel flow,
     int roomId,
     string gender)
        {
            flow.Controls.Clear();

            DataTable dtBeds =
                ExecuteQuery(
                    @"SELECT
                  Койки.IDКойки,
                  Койки.Статус,
                  Пациенты.Фамилия,
                  Пациенты.Имя,
                  Пациенты.Отчество
              FROM Койки
              LEFT JOIN Регистрации
                  ON Койки.IDКойки = Регистрации.IDКойки
              LEFT JOIN Пациенты
                  ON Регистрации.СНИЛС = Пациенты.СНИЛС
              WHERE Койки.IDПалаты = @room
              ORDER BY Койки.IDКойки",
                    new SqlParameter(
                        "@room",
                        roomId));

            foreach (DataRow row in dtBeds.Rows)
            {
                int bedId =
                    Convert.ToInt32(
                        row["IDКойки"]);

                string status =
                    row["Статус"]
                    .ToString()
                    .Trim();

                string fio = "";

                if (status.ToLower().Contains("занята"))
                {
                    fio =
                        $"{row["Фамилия"]} " +
                        $"{row["Имя"]} " +
                        $"{row["Отчество"]}"
                        .Trim();
                }

                UserControl2 bed =
                    new UserControl2(
                        bedId,
                        status,
                        gender,
                        fio)
                    {
                        Margin =
                            new Padding(12),

                        Size =
                            new Size(160, 110)
                    };

                bed.Click +=
                    (s, e) =>
                    {
                        AssignBedToPatient(
                            bedId);
                    };

                foreach (Control c
                    in bed.Controls)
                {
                    c.Click +=
                        (s, e) =>
                        {
                            AssignBedToPatient(
                                bedId);
                        };
                }

                flow.Controls.Add(
                    bed);
            }
        }

        // =========================
        // НАЗНАЧИТЬ КОЙКУ
        // =========================

        private void AssignBedToPatient(
            int bedId)
        {
            DataTable dt =
                ExecuteQuery(
                    @"SELECT
                        Статус,
                        IDПалаты
                      FROM Койки
                      WHERE IDКойки = @id",
                    new SqlParameter(
                        "@id",
                        bedId));

            if (dt.Rows.Count == 0
                || dt.Rows[0]["Статус"]
                .ToString()
                .Trim() != "Свободна")
            {
                MessageBox.Show(
                    "Койка уже занята или недоступна.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int roomId =
                Convert.ToInt32(
                    dt.Rows[0]["IDПалаты"]);

            DataTable genderDt =
                ExecuteQuery(
                    @"SELECT Пол
                      FROM Палаты
                      WHERE IDПалаты = @room",
                    new SqlParameter(
                        "@room",
                        roomId));

            if (genderDt.Rows.Count > 0
                && genderDt.Rows[0]["Пол"]
                .ToString()
                != currentPatient.Gender)
            {
                MessageBox.Show(
                    "Нельзя заселить пациента в палату другого пола!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (MessageBox.Show(
                $"Занять койку №{bedId} для пациента?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                != DialogResult.Yes)
            {
                return;
            }

            ExecuteNonQuery(
                @"UPDATE Койки
                  SET Статус = N'Занята'
                  WHERE IDКойки = @id",
                new SqlParameter(
                    "@id",
                    bedId));

            ExecuteNonQuery(
                @"INSERT INTO Регистрации
                  (
                    Фамилия,
                    Имя,
                    Отчество,
                    СНИЛС,
                    IDКойки,
                    IDПалаты,
                    ДатаПоступления,
                    Диагноз,
                    НазваниеОтделения,
                    Год,
                    Месяц
                  )
                  SELECT
                    p.Фамилия,
                    p.Имя,
                    p.Отчество,
                    p.СНИЛС,
                    @bed,
                    @room,
                    GETDATE(),
                    @diag,
                    o.Название,
                    YEAR(GETDATE()),
                    MONTH(GETDATE())
                  FROM Пациенты p
                  JOIN Палаты pa
                    ON pa.IDПалаты = @room
                  JOIN Отделения o
                    ON o.IDОтделения = pa.IDОтделения
                  WHERE p.СНИЛС = @snils",
                new SqlParameter(
                    "@bed",
                    bedId),

                new SqlParameter(
                    "@room",
                    roomId),

                new SqlParameter(
                    "@snils",
                    currentPatient.SNILS),

                new SqlParameter(
                    "@diag",
                    currentPatient.Diagnosis
                    ?? "Не указан"));

            MessageBox.Show(
                "Пациент успешно размещён на койке!",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }

        // =========================
        // SQL HELPERS
        // =========================

        private DataTable ExecuteQuery(
            string sql,
            params SqlParameter[] p)
        {
            return Database.ExecuteQuery(
                sql,
                p ?? Array.Empty<SqlParameter>());
        }

        private void ExecuteNonQuery(
            string sql,
            params SqlParameter[] p)
        {
            Database.ExecuteNonQuery(
                sql,
                p ?? Array.Empty<SqlParameter>());
        }
    }
}