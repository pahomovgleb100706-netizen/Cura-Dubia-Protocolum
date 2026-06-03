using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormEditPatient : BaseForm
    {
        private Patient currentPatient;

        private int selectedBedId = 0;

        private string currentUserDepartment;
        private string currentUserLogin;

        private Color mainBg =
            Color.FromArgb(245, 247, 252);

        private Timer timer =
            new Timer();

        // =========================
        // КОНСТРУКТОР
        // =========================

        public FormEditPatient(
            string userDepartment = "",
            string userLogin = "")
        {
            InitializeComponent();
            InitializeMaskedTextBox();

            currentUserDepartment = userDepartment;
            currentUserLogin = userLogin;        // ← важно!

            BackColor = mainBg;
            DoubleBuffered = true;
            ConfigureTabs();
        }
        

        // =========================
        // CONFIGURE
        // =========================

        private void ConfigureTabs()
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

        // =========================
        // MASK
        // =========================

        private void InitializeMaskedTextBox()
        {
            txtPatientID.Mask =
                "000-000-000 00";

            txtPatientID.PromptChar =
                '_';

            txtPatientID.ResetOnPrompt =
                true;

            txtPatientID.ResetOnSpace =
                true;

            txtPatientID.SkipLiterals =
                true;
        }

        // =========================
        // LOAD
        // =========================

        private void FormEditPatient_Load(
            object sender,
            EventArgs e)
        {
            LoadDepartments();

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
                    if (room.Controls.Count == 0)
                        continue;

                    FlowLayoutPanel flp =
                        room.Controls[0]
                        as FlowLayoutPanel;

                    if (flp == null)
                        continue;

                    int roomId =
                        (int)room.Tag;

                    string gender =
                        room.AccessibleDescription;

                    LoadBeds(
                        flp,
                        roomId,
                        gender);
                }
            }
        }

        // =========================
        // ВОЗРАСТ
        // =========================

        private void UpdateAge()
        {
            int age =
                DateTime.Today.Year
                - dtpBirthDate.Value.Year;

            if (dtpBirthDate.Value.Date >
                DateTime.Today.AddYears(-age))
            {
                age--;
            }

            txtAge.Text =
                age.ToString();
        }

        // =========================
        // ОТДЕЛЕНИЯ
        // =========================

        private void LoadDepartments()
        {
            DataTable dt;

            if (!string.IsNullOrEmpty(
                currentUserDepartment))
            {
                dt = Database.ExecuteQuery(
                    @"SELECT *
                      FROM Отделения
                      WHERE Название = @depName",
                    new SqlParameter[]
                    {
                        new SqlParameter(
                            "@depName",
                            currentUserDepartment)
                    });
            }
            else
            {
                dt = Database.ExecuteQuery(
                    "SELECT * FROM Отделения");
            }

            tabControlDepartments.TabPages.Clear();

            foreach (DataRow dr in dt.Rows)
            {
                TabPage tabDept =
                    new TabPage(
                        dr["Название"]
                        .ToString())
                    {
                        BackColor = mainBg
                    };

                TabControl tabRooms =
                    new TabControl
                    {
                        Dock = DockStyle.Fill,

                        Appearance =
                            TabAppearance.FlatButtons,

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
                            mainBg,

                        DrawMode =
                            TabDrawMode.OwnerDrawFixed
                    };

                tabRooms.DrawItem +=
                    TabRooms_DrawItem;

                tabDept.Controls.Add(
                    tabRooms);

                tabControlDepartments.TabPages
                    .Add(tabDept);

                LoadRooms(
                    tabRooms,
                    (int)dr["IDОтделения"]);
            }
        }

        // =========================
        // ПАЛАТЫ
        // =========================

        private void LoadRooms(
            TabControl tabRooms,
            int departmentId)
        {
            DataTable dt =
                Database.ExecuteQuery(
                    @"SELECT *
                      FROM Палаты
                      WHERE IDОтделения=@depId",
                    new SqlParameter[]
                    {
                        new SqlParameter(
                            "@depId",
                            departmentId)
                    });

            foreach (DataRow dr in dt.Rows)
            {
                int roomId =
                    Convert.ToInt32(
                        dr["IDПалаты"]);

                string gender =
                    dr["Пол"]
                    .ToString()
                    .Trim()
                    .ToLower();

                TabPage tabRoom =
                    new TabPage(
                        dr["Номер"]
                        .ToString())
                    {
                        Tag = roomId,

                        AccessibleDescription =
                            gender,

                        BackColor =
                            mainBg
                    };

                FlowLayoutPanel flpBeds =
                    new FlowLayoutPanel
                    {
                        Dock = DockStyle.Fill,

                        AutoScroll = true,

                        BackColor =
                            mainBg,

                        Padding =
                            new Padding(20),

                        WrapContents = true
                    };

                LoadBeds(
                    flpBeds,
                    roomId,
                    gender);

                tabRoom.Controls.Add(
                    flpBeds);

                tabRooms.TabPages.Add(
                    tabRoom);
            }
        }

        // =========================
        // КОЙКИ
        // =========================

        private void LoadBeds(
            FlowLayoutPanel flp,
            int roomId,
            string gender)
        {
            flp.Controls.Clear();

            DataTable dt =
                Database.ExecuteQuery(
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
                      WHERE Койки.IDПалаты=@roomId",
                    new SqlParameter[]
                    {
                        new SqlParameter(
                            "@roomId",
                            roomId)
                    });

            foreach (DataRow dr in dt.Rows)
            {
                int bedId =
                    Convert.ToInt32(
                        dr["IDКойки"]);

                string status =
                    dr["Статус"]
                    ?.ToString() ?? "";

                string fio = "";

                if (status.ToLower()
                    .Contains("занята"))
                {
                    fio =
                        $"{dr["Фамилия"]} " +
                        $"{dr["Имя"]} " +
                        $"{dr["Отчество"]}"
                        .Trim();
                }

                UserControl2 bedControl =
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

                bedControl.Click +=
                    (s, e) =>
                    {
                        selectedBedId = bedId;

                        if (status.ToLower()
                            .Contains("занята"))
                        {
                            LoadPatientData(
                                bedId);
                        }
                        else if (status.ToLower()
                            .Contains("свобод"))
                        {
                            ClearPatientFields();

                            MessageBox.Show(
                                "Койка свободна.");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Койка недоступна.");
                        }
                    };

                foreach (Control c
                    in bedControl.Controls)
                {
                    c.Click +=
                        (s, e) =>
                        {
                            selectedBedId =
                                bedId;

                            if (status.ToLower()
                                .Contains("занята"))
                            {
                                LoadPatientData(
                                    bedId);
                            }
                            else if (status.ToLower()
                                .Contains("свобод"))
                            {
                                ClearPatientFields();

                                MessageBox.Show(
                                    "Койка свободна.");
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Койка недоступна.");
                            }
                        };
                }

                flp.Controls.Add(
                    bedControl);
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

        private void TabRooms_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            var tab =
                (TabControl)sender;

            var page =
                tab.TabPages[e.Index];

            string gender =
                page.AccessibleDescription
                ?.ToLower()
                ?? "";

            bool isMale =
                gender.StartsWith("м");

            bool selected =
                tab.SelectedIndex == e.Index;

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

            Color fg =
                selected
                ? Color.White
                : isMale
                    ? Color.FromArgb(
                        0,
                        85,
                        165)
                    : Color.FromArgb(
                        165,
                        35,
                        105);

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
                fg,
                TextFormatFlags
                    .HorizontalCenter
                | TextFormatFlags
                    .VerticalCenter);
        }

        // =========================
        // ЗАГРУЗКА ПАЦИЕНТА
        // =========================

        private void LoadPatientData(
            int bedId)
        {
            DataTable dt =
                Database.ExecuteQuery(
                    @"SELECT
                        p.Фамилия,
                        p.Имя,
                        p.Отчество,
                        p.СНИЛС,
                        p.Адрес,
                        r.Диагноз,
                        p.ДатаРождения
                      FROM Койки k
                      LEFT JOIN Регистрации r
                        ON k.IDКойки = r.IDКойки
                      LEFT JOIN Пациенты p
                        ON r.СНИЛС = p.СНИЛС
                      WHERE k.IDКойки = @bedId",
                    new SqlParameter[]
                    {
                        new SqlParameter(
                            "@bedId",
                            bedId)
                    });

            if (dt.Rows.Count == 0)
            {
                ClearPatientFields();
                return;
            }

            DataRow dr = dt.Rows[0];

            txtLastName.Text =
                dr["Фамилия"]?.ToString() ?? "";

            txtFirstName.Text =
                dr["Имя"]?.ToString() ?? "";

            txtMiddleName.Text =
                dr["Отчество"]?.ToString() ?? "";

            txtPatientID.Text =
                dr["СНИЛС"]?.ToString() ?? "";

            txtAddress.Text =
                dr["Адрес"]?.ToString() ?? "";

            txtDiagnosis.Text =
                dr["Диагноз"]?.ToString() ?? "";

            if (dr["ДатаРождения"]
                != DBNull.Value)
            {
                dtpBirthDate.Value =
                    Convert.ToDateTime(
                        dr["ДатаРождения"]);
            }
            else
            {
                dtpBirthDate.Value =
                    DateTime.Today;
            }

            UpdateAge();
        }

        // =========================
        // ОЧИСТКА
        // =========================

        private void ClearPatientFields()
        {
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtPatientID.Clear();
            txtAddress.Clear();
            txtDiagnosis.Clear();

            txtAge.Text = "";
        }

        // =========================
        // СОХРАНЕНИЕ
        // =========================

        private void btnSave_Click_1(
            object sender,
            EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show(
                    "Выберите койку.");

                return;
            }

            if (!txtPatientID.MaskFull)
            {
                MessageBox.Show(
                    "СНИЛС должен содержать 11 цифр.");

                txtPatientID.Focus();

                return;
            }

            Database.ExecuteNonQuery(
                @"UPDATE Пациенты
                  SET
                    Фамилия=@lastName,
                    Имя=@firstName,
                    Отчество=@middleName,
                    Адрес=@address,
                    ДатаРождения=@birthDate
                  WHERE СНИЛС=@patientId",
                new SqlParameter[]
                {
                    new SqlParameter(
                        "@lastName",
                        txtLastName.Text),

                    new SqlParameter(
                        "@firstName",
                        txtFirstName.Text),

                    new SqlParameter(
                        "@middleName",
                        txtMiddleName.Text),

                    new SqlParameter(
                        "@address",
                        txtAddress.Text),

                    new SqlParameter(
                        "@birthDate",
                        dtpBirthDate.Value),

                    new SqlParameter(
                        "@patientId",
                        txtPatientID.Text)
                });

            Database.ExecuteNonQuery(
                @"UPDATE Регистрации
                  SET
                    Фамилия=@lastName,
                    Имя=@firstName,
                    Отчество=@middleName,
                    Диагноз=@diagnosis
                  WHERE IDКойки=@bedId",
                new SqlParameter[]
                {
                    new SqlParameter(
                        "@lastName",
                        txtLastName.Text),

                    new SqlParameter(
                        "@firstName",
                        txtFirstName.Text),

                    new SqlParameter(
                        "@middleName",
                        txtMiddleName.Text),

                    new SqlParameter(
                        "@diagnosis",
                        txtDiagnosis.Text),

                    new SqlParameter(
                        "@bedId",
                        selectedBedId)
                });

            MessageBox.Show(
                "Данные пациента обновлены!");

            LoadDepartments();
        }

        // =========================
        // НАЗАД
        // =========================

        private void btnClose_Click(
            object sender,
            EventArgs e)
        {
            FormPatients form =
                new FormPatients(
                    currentUserLogin);

            form.Show();

            this.Close();
        }

        // =========================
        // ПРОЧЕЕ
        // =========================

        private void dtpBirthDate_ValueChanged(
            object sender,
            EventArgs e)
        {
            UpdateAge();
        }
    }
}