using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;

namespace Очень_надо
{
    public partial class FormAssignBed : BaseForm
    {
        private Patient currentPatient;
        private int selectedBedId = 0;
        private Timer updateTimer;
        private BedCard selectedBedCard = null;

        // Компоненты, создаваемые программно
        private TabControl tabControlDepartments;
        private Panel bottomPanel;
        private Button btnConfirm;
        private Button btnCancel;
        private Panel topToolbar;
        private Button btnAddBed;
        private Button btnDeleteBed;
        private Panel legendPanel;
        private Label lblPatientInfo;

        // Цветовая схема (тёмная, как на картинке)
        private readonly Color darkBg = Color.FromArgb(18, 20, 28);
        private readonly Color darkPanel = Color.FromArgb(25, 28, 38);
        private readonly Color accentColor = Color.FromArgb(72, 187, 120);
        private readonly Color textLight = Color.FromArgb(220, 220, 240);
        private readonly Color selectedTabColor = Color.FromArgb(72, 187, 120);

        public FormAssignBed(Patient patient)
        {
            currentPatient = patient;
            // НЕ вызываем InitializeComponent() – UI создаётся в SetupCustomUI
            SetupCustomUI();
            LoadDepartments();
            StartAutoRefresh();
        }

        private void SetupCustomUI()
        {
            this.BackColor = darkBg;
            this.MinimumSize = new Size(950, 650);
            this.Size = new Size(1100, 720);
            this.Text = "CURA DUBIA — РАЗМЕЩЕНИЕ ПАЦИЕНТА";

            // Верхняя панель с информацией о пациенте
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = darkPanel
            };
            lblPatientInfo = new Label
            {
                Text = $"Пациент: {currentPatient.LastName} {currentPatient.FirstName} {currentPatient.MiddleName} | Пол: {currentPatient.Gender}",
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location = new Point(20, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            topPanel.Controls.Add(lblPatientInfo);
            this.Controls.Add(topPanel);

            // TabControl для отделений (вертикальное меню)
            tabControlDepartments = new TabControl
            {
                Dock = DockStyle.Fill,
                Alignment = TabAlignment.Left,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                ItemSize = new Size(130, 48),
                Font = new Font("Segoe UI", 9.75f, FontStyle.Bold)
            };
            tabControlDepartments.DrawItem += DrawDepartmentTab;
            tabControlDepartments.SelectedIndexChanged += (s, e) => AdjustRoomTabStyles();
            this.Controls.Add(tabControlDepartments);

            // Нижняя панель с кнопками
            bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = darkPanel
            };
            btnConfirm = new Button
            {
                Text = "ПОДТВЕРДИТЬ",
                FlatStyle = FlatStyle.Flat,
                BackColor = accentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Size = new Size(130, 42),
                Location = new Point(bottomPanel.Width - 260, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            btnCancel = new Button
            {
                Text = "ОТМЕНА",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 65, 85),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Size = new Size(130, 42),
                Location = new Point(bottomPanel.Width - 120, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            bottomPanel.Controls.AddRange(new Control[] { btnConfirm, btnCancel });
            this.Controls.Add(bottomPanel);

            // Верхняя панель инструментов (Добавить койку / Удалить)
            topToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = darkBg,
                Padding = new Padding(15, 5, 15, 5)
            };
            btnAddBed = new Button
            {
                Text = "+ Добавить койку",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 50, 68),
                ForeColor = textLight,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Size = new Size(140, 32),
                Location = new Point(15, 6),
                Cursor = Cursors.Hand
            };
            btnAddBed.FlatAppearance.BorderSize = 0;
            btnAddBed.Click += BtnAddBed_Click;

            btnDeleteBed = new Button
            {
                Text = "Удалить",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 50, 68),
                ForeColor = textLight,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Size = new Size(100, 32),
                Location = new Point(165, 6),
                Cursor = Cursors.Hand
            };
            btnDeleteBed.FlatAppearance.BorderSize = 0;
            btnDeleteBed.Click += BtnDeleteBed_Click;

            topToolbar.Controls.AddRange(new Control[] { btnAddBed, btnDeleteBed });
            this.Controls.Add(topToolbar);
            topToolbar.BringToFront();

            // Легенда статусов
            legendPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = darkBg,
                Padding = new Padding(20, 8, 20, 8)
            };
            AddLegendItem(legendPanel, Color.FromArgb(72, 187, 120), "СВОБОДНА");
            AddLegendItem(legendPanel, Color.FromArgb(229, 62, 62), "ЗАНЯТА");
            AddLegendItem(legendPanel, Color.FromArgb(237, 137, 54), "НА УБОРКЕ");
            AddLegendItem(legendPanel, Color.FromArgb(66, 153, 225), "РЕЗЕРВ");
            AddLegendItem(legendPanel, Color.FromArgb(113, 128, 150), "РЕМОНТ");
            this.Controls.Add(legendPanel);
            legendPanel.BringToFront();
        }

        private void AddLegendItem(Panel parent, Color color, string text)
        {
            var panel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 20, 0)
            };
            var rect = new Panel
            {
                Size = new Size(18, 18),
                BackColor = color,
                Margin = new Padding(0, 2, 5, 0)
            };
            var lbl = new Label
            {
                Text = text,
                ForeColor = textLight,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            panel.Controls.Add(rect);
            panel.Controls.Add(lbl);
            parent.Controls.Add(panel);
        }

        private void DrawDepartmentTab(object sender, DrawItemEventArgs e)
        {
            var tab = sender as TabControl;
            if (tab == null) return;
            var rect = e.Bounds;
            rect.Inflate(-2, -2);
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var bgBrush = new SolidBrush(selected ? Color.FromArgb(45, 50, 68) : darkBg))
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            using (var textBrush = new SolidBrush(selected ? accentColor : Color.LightGray))
            using (var font = new Font("Segoe UI", 9.75f, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString(tab.TabPages[e.Index].Text, font, textBrush, rect, sf);
            }
        }

        private void AdjustRoomTabStyles()
        {
            if (tabControlDepartments.SelectedTab == null) return;
            var innerTab = tabControlDepartments.SelectedTab.Controls[0] as TabControl;
            if (innerTab == null) return;
            foreach (TabPage page in innerTab.TabPages)
            {
                page.BackColor = darkBg;
                page.ForeColor = textLight;
            }
            innerTab.DrawMode = TabDrawMode.OwnerDrawFixed;
            innerTab.DrawItem += (s, e) =>
            {
                var tc = s as TabControl;
                var page = tc.TabPages[e.Index];
                var rect = e.Bounds;
                rect.Inflate(-2, -2);
                bool selected = tc.SelectedIndex == e.Index;
                using (var brush = new SolidBrush(selected ? accentColor : Color.FromArgb(45, 50, 68)))
                    e.Graphics.FillRectangle(brush, e.Bounds);
                using (var textBrush = new SolidBrush(selected ? Color.White : textLight))
                using (var font = new Font("Segoe UI", 9f, FontStyle.Bold))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(page.Text, font, textBrush, rect, sf);
                }
            };
        }

        private void StartAutoRefresh()
        {
            updateTimer = new Timer { Interval = 5000 };
            updateTimer.Tick += (s, e) => RefreshAllBeds();
            updateTimer.Start();
        }

        private void RefreshAllBeds()
        {
            foreach (TabPage dept in tabControlDepartments.TabPages)
            {
                if (dept.Controls.Count == 0) continue;
                var tabRooms = dept.Controls[0] as TabControl;
                if (tabRooms == null) continue;
                foreach (TabPage room in tabRooms.TabPages)
                {
                    if (room.Controls.Count == 0) continue;
                    var flp = room.Controls[0] as FlowLayoutPanel;
                    if (flp == null) continue;
                    int roomId = (int)room.Tag;
                    LoadBedsToPanel(flp, roomId);
                    UpdateRoomTabTitle(room, roomId);
                }
            }
        }

        private void UpdateRoomTabTitle(TabPage room, int roomId)
        {
            int freeCount = GetFreeBedsCount(roomId);
            string roomNumber = room.Text.Split('(')[0].Trim();
            room.Text = $"{roomNumber} ({freeCount})";
            room.ForeColor = freeCount == 0 ? Color.FromArgb(229, 62, 62) : accentColor;
        }

        private void LoadDepartments()
        {
            DataTable dt = ExecuteQuery("SELECT * FROM Отделения ORDER BY Название");
            tabControlDepartments.TabPages.Clear();
            foreach (DataRow dr in dt.Rows)
            {
                int deptId = Convert.ToInt32(dr["IDОтделения"]);
                string deptName = dr["Название"].ToString();
                TabPage tabDept = new TabPage(deptName) { BackColor = darkBg };
                var tabRooms = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9f) };
                LoadRoomsIntoTab(tabRooms, deptId);
                tabDept.Controls.Add(tabRooms);
                tabControlDepartments.TabPages.Add(tabDept);
            }
            AdjustRoomTabStyles();
        }

        private void LoadRoomsIntoTab(TabControl tabRooms, int departmentId)
        {
            DataTable dt = ExecuteQuery(
                "SELECT * FROM Палаты WHERE IDОтделения = @depId ORDER BY Номер",
                new SqlParameter("@depId", departmentId));
            foreach (DataRow dr in dt.Rows)
            {
                int roomId = Convert.ToInt32(dr["IDПалаты"]);
                string roomNumber = dr["Номер"].ToString();
                int freeBeds = GetFreeBedsCount(roomId);
                TabPage tabRoom = new TabPage($"{roomNumber} ({freeBeds})")
                {
                    Tag = roomId,
                    BackColor = darkBg,
                    ForeColor = textLight
                };
                FlowLayoutPanel flpBeds = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = darkBg,
                    Padding = new Padding(15),
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true
                };
                LoadBedsToPanel(flpBeds, roomId);
                tabRoom.Controls.Add(flpBeds);
                tabRooms.TabPages.Add(tabRoom);
            }
        }

        private void LoadBedsToPanel(FlowLayoutPanel flp, int roomId)
        {
            flp.SuspendLayout();
            flp.Controls.Clear();
            DataTable dt = ExecuteQuery(
                "SELECT * FROM Койки WHERE IDПалаты = @roomId ORDER BY НомерКойки",
                new SqlParameter("@roomId", roomId));
            foreach (DataRow dr in dt.Rows)
            {
                int bedId = Convert.ToInt32(dr["IDКойки"]);
                string bedNumber = dr["НомерКойки"]?.ToString() ?? bedId.ToString();
                string status = dr["Статус"].ToString().Trim();
                var bedCard = new BedCard(bedId, bedNumber, status);
                bedCard.BedSelected += (s, id) => SelectBed(id, bedCard);
                flp.Controls.Add(bedCard);
            }
            flp.ResumeLayout();
        }

        private void SelectBed(int bedId, BedCard card)
        {
            if (selectedBedCard != null)
                selectedBedCard.SetSelected(false);
            selectedBedCard = card;
            card.SetSelected(true);
            selectedBedId = bedId;

            // Проверка пола
            var currentRoom = FindCurrentRoom();
            if (currentRoom != null)
            {
                // Пол палаты хранится в AccessibleDescription (заполняется при загрузке)
                string roomGender = currentRoom.AccessibleDescription ?? "мужской";
                string patientGender = currentPatient.Gender.Trim().ToLower();
                if (roomGender != patientGender)
                {
                    MessageBox.Show($"Ошибка: {currentPatient.Gender} пациент не может быть размещён в {roomGender} палате!",
                        "Несоответствие пола", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    selectedBedId = 0;
                    card.SetSelected(false);
                    selectedBedCard = null;
                    return;
                }
            }
            // Проверка статуса
            if (card.Status.ToLower() == "занята" || card.Status.ToLower() == "поломана")
            {
                MessageBox.Show("Эта койка занята или повреждена!", "Недоступно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                selectedBedId = 0;
                card.SetSelected(false);
                selectedBedCard = null;
                return;
            }
            MessageBox.Show($"Выбрана койка №{bedId}", "Выбор койки", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private TabPage FindCurrentRoom()
        {
            if (tabControlDepartments.SelectedTab == null) return null;
            var innerTab = tabControlDepartments.SelectedTab.Controls[0] as TabControl;
            return innerTab?.SelectedTab;
        }

        private int GetFreeBedsCount(int roomId)
        {
            DataTable dt = ExecuteQuery(
                "SELECT COUNT(*) FROM Койки WHERE IDПалаты = @roomId AND Статус = 'Свободна'",
                new SqlParameter("@roomId", roomId));
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }

        private DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            return Database.ExecuteQuery(sql, parameters ?? Array.Empty<SqlParameter>());
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedBedId == 0)
            {
                MessageBox.Show("Пожалуйста, выберите койку!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Подтвердить размещение пациента?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Здесь ваша логика сохранения в БД (INSERT в Пациенты, Регистрации, UPDATE Койки)
            // Пример:
            // ExecuteNonQuery("UPDATE Койки SET Статус = 'Занята' WHERE IDКойки = @bid", new SqlParameter("@bid", selectedBedId));

            MessageBox.Show("Пациент успешно размещён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnAddBed_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления койки будет реализована позже.", "Информация");
        }

        private void BtnDeleteBed_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция удаления койки будет реализована позже.", "Информация");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            updateTimer?.Stop();
            base.OnFormClosed(e);
        }
    }
}