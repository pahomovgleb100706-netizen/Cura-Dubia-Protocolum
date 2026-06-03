using System;
using System.Drawing;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormMain : BaseForm
    {
        private string _role;
        private string _fio;
        private string _department;
        private string _login;                    // ← Добавлено

        public FormMain(string role, string fio, string department, string login = null)
        {
            _role = role.ToLower().Trim();
            _fio = fio;
            _department = department;
            _login = login;                       // ← сохраняем логин

            InitializeComponent();
            BuildUI();
        }
        private void BtnAllEmployees_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выгрузить список всех сотрудников?",
                                "Подтверждение",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ExcelGenerator.ExportAllEmployees();
            }
        }
        private void BuildUI()
        {
            this.Text = "Система больницы - Острогожская РБ";
            this.Size = new Size(1000, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 700);

            // ================= ИНФОРМАЦИЯ О ПОЛЬЗОВАТЕЛЕ =================
            Label lblUser = new Label
            {
                Text = $"{_fio}\n{_role.ToUpper()}\n{_department}",
                Location = new Point(30, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 70)
            };
            this.Controls.Add(lblUser);

            int y = 130;
            int h = 58;

            // ================= ВРАЧ + АДМИН =================
            if (_role.Contains("врач") || _role.Contains("админ"))
            {
                AddButton("📋 Медицинская карта пациента (PDF)", y, BtnMedicalCard_Click);
                y += h;
                AddButton("📄 Выписка пациента (PDF)", y, BtnDischarge_Click);
                y += h;
                AddButton("👥 Текущие пациенты", y, BtnCurrentPatients_Click);
                y += h;
                AddButton("🛏 Состояние коек", y, BtnBedsStatus_Click);
                y += h;
                AddButton("🏥 Пациенты по палатам", y, BtnPatientsByWard_Click);
                y += h;
                AddButton("📊 Ежемесячный отчёт (PDF)", y, BtnMonthlyReport_Click);
                y += h;
                AddButton("📈 Общая статистика", y, BtnStats_Click);
                y += h;
                AddButton("📖 Журнал поступлений", y, BtnAdmissions_Click);
                y += h;

            }
            // ================= РЕГИСТРАТОР =================
            else if (_role.Contains("регистратор") || _role.Contains("прием"))
            {
                AddButton("📋 Медицинская карта пациента (PDF)", y, BtnMedicalCard_Click);
                y += h;
            }

            // ================= ОБЩИЕ КНОПКИ =================
         
            AddButton("🔐 Панель управления", y, BtnOpenRoleForm_Click);
           y += 40;
            AddButton("🏥 Назад", y, BtnAllBedsOverview_Click);
            y += h;
        }

        private void AddButton(string text, int y, EventHandler clickHandler)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(520, 52),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 247, 252),
                ForeColor = Color.FromArgb(40, 40, 65)
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += clickHandler;
            this.Controls.Add(btn);
        }

        // ====================== ОБРАБОТЧИКИ ======================
        private void BtnMedicalCard_Click(object sender, EventArgs e)
        {
            using (FormSelectPatient f = new FormSelectPatient())
            {
                if (f.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(f.SelectedSNILS))
                    DocumentGenerator.CreatePatientMedicalCard(f.SelectedSNILS);
            }
        }

        private void BtnDischarge_Click(object sender, EventArgs e)
        {
            using (FormSelectPatient f = new FormSelectPatient())
            {
                if (f.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(f.SelectedSNILS))
                    DocumentGenerator.CreateDischargePdf(f.SelectedSNILS, _fio);
            }
        }

        private void BtnCurrentPatients_Click(object sender, EventArgs e)
        {
            string dep = _role.Contains("админ") ? null : _department;
            ExcelGenerator.ExportCurrentPatients(dep);
        }

        private void BtnBedsStatus_Click(object sender, EventArgs e)
        {
            string dep = _role.Contains("админ") ? null : _department;
            ExcelGenerator.ExportBedsStatus(dep);
        }

        private void BtnPatientsByWard_Click(object sender, EventArgs e)
        {
            string dep = _role.Contains("админ") ? null : _department;
            ExcelGenerator.ExportPatientsByWard(dep);
        }

        private void BtnMonthlyReport_Click(object sender, EventArgs e)
        {
            DocumentGenerator.CreateMonthlyReportPdf();
        }

        private void BtnStats_Click(object sender, EventArgs e)
        {
            ExcelGenerator.ExportStats();
        }

        private void BtnAdmissions_Click(object sender, EventArgs e)
        {
            ExcelGenerator.ExportAdmissions();
        }

        private void BtnAllBedsOverview_Click(object sender, EventArgs e)
        {
            FormBedOverview form = new FormBedOverview();
            form.Show();
            this.Close();
        }

        // ====================== ИСПРАВЛЕННЫЙ ПЕРЕХОД ======================
        private void BtnOpenRoleForm_Click(object sender, EventArgs e)
        {
            if (_role.Contains("админ"))
            {
                FormAdmin form = new FormAdmin();
                form.Show();
            }
            else if (_role.Contains("врач"))
            {
                // Передаём логин, чтобы врач видел только своё отделение
                FormPatients form = new FormPatients(_login ?? _fio);
                form.Show();
            }
            else if (_role.Contains("регистратор") || _role.Contains("прием"))
            {
                FormPatientInfo form = new FormPatientInfo();
                form.Show();
            }
            this.Close();
        }

        private void FormMain_Load(object sender, EventArgs e) { }
    }
}