using System;
using System.Drawing;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormMain : Form
    {
        private string _role;
        private string _fio;
        private string _department;

        public FormMain(string role, string fio, string department)
        {
            _role = role.ToLower();
            _fio = fio;
            _department = department;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Система больницы";
            this.Size = new Size(920, 720);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl = new Label
            {
                Text = $"{_fio}\n{_role}\n{_department}",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            this.Controls.Add(lbl);

            int y = 100;

            // ==================== РЕГИСТРАТОР ====================
            if (_role.Contains("регистратор"))
            {
                AddButton("📊 Лист госпитализации (Excel)", y, (s, e) => ExcelGenerator.ExportHospitalizationList(_department)); y += 60;
                AddButton("📋 Карточка пациента (Excel)", y, (s, e) => ExcelGenerator.ExportPatientCard()); y += 60;
            }

            // ==================== ВРАЧ ====================
            if (_role.Contains("врач"))
            {
                AddButton("📄 Выписка пациента (PDF)", y, BtnPdf_Click); y += 60;
                AddButton("📜 История пациента (PDF)", y, BtnHistory_Click); y += 60;
                AddButton("📋 Текущие пациенты (Excel)", y, (s, e) => ExcelGenerator.ExportCurrentPatients(_department)); y += 60;
                AddButton("📈 Статистика (Excel)", y, (s, e) => ExcelGenerator.ExportStats()); y += 60;
                AddButton("🛏 Состояние коек (Excel)", y, (s, e) => ExcelGenerator.ExportBedsStatus(_department)); y += 60;
                AddButton("🏥 Пациенты в палате (Excel)", y, (s, e) => ExcelGenerator.ExportPatientsByWard(_department)); y += 60;
            }

            // ==================== ЗАВЕДУЮЩИЙ ====================
            if (_role.Contains("заведующий"))
            {
                AddButton("📊 Загруженность коек (Excel)", y, (s, e) => ExcelGenerator.ExportBedsStatus(_department)); y += 60;
                AddButton("📅 Журнал поступлений (Excel)", y, (s, e) => ExcelGenerator.ExportAdmissions()); y += 60;
                AddButton("📈 Ежемесячный отчёт (Excel)", y, (s, e) => ExcelGenerator.ExportMonthlyReport()); y += 60;
            }

            // Общий функционал
            y += 30;
            AddButton("🏥 Обзор коек", y, (s, e) =>
            {
                this.Hide();
                new FormBedOverview().ShowDialog();
                this.Show();
            });
        }

        private void AddButton(string text, int y, EventHandler click)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(400, 58),
                Location = new Point(20, y),
                Font = new Font("Segoe UI", 10)
            };
            btn.Click += click;
            this.Controls.Add(btn);
        }

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            FormSelectPatient form = new FormSelectPatient();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DocumentGenerator.CreateDischargePdf(
                    form.SelectedFio, "123-456-789 00", "ОРВИ средней тяжести",
                    DateTime.Now.AddDays(-7), DateTime.Now, _department, _fio);
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            FormSelectPatient form = new FormSelectPatient();
            if (form.ShowDialog() == DialogResult.OK)
                DocumentGenerator.CreateHistoryPdf(form.SelectedFio);
        }
    }
}