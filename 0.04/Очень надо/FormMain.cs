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
            this.Size = new Size(950, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Информация о пользователе (маленько вверху)
            Label lbl = new Label
            {
                Text = $"{_fio}\n{_role}\n{_department}",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            this.Controls.Add(lbl);

            int y = 100;

            // ==================== АДМИНИСТРАТОР (ВСЕ КНОПКИ) ====================
            if (_role.Contains("администратор"))
            {
                AddButton("📊 Лист госпитализации (Excel)", y, (s, e) => ExcelGenerator.ExportAllPatients()); y += 65;
                AddButton("📋 Карточка пациента (Excel)", y, (s, e) => ExcelGenerator.ExportAllPatients()); y += 65;
                AddButton("📄 Выписка пациента (PDF)", y, BtnPdf_Click); y += 65;
                AddButton("📊 Текущие пациенты (Excel)", y, (s, e) => ExcelGenerator.ExportPatients(_department)); y += 65;
                AddButton("📈 Статистика (Excel)", y, (s, e) => ExcelGenerator.ExportStats()); y += 65;
                AddButton("🛏 Загруженность коек (Excel)", y, (s, e) => DocumentGenerator.CreateBedsExcel(null)); y += 65; // null = все отделения
                AddButton("📅 Журнал поступлений", y, (s, e) => ExcelGenerator.ExportAdmissions()); y += 65;
                AddButton("🏥 Обзор всех коек", y, (s, e) => { this.Hide(); new FormBedOverview().Show(); }); y += 65;
                return;
            }

            // ==================== РЕГИСТРАТОР ====================
            if (_role.Contains("регистратор"))
            {
                AddButton("📊 Лист госпитализации (Excel)", y, (s, e) => ExcelGenerator.ExportAllPatients()); y += 65;
                AddButton("📋 Карточка пациента (Excel)", y, (s, e) => ExcelGenerator.ExportAllPatients()); y += 65;
            }

            // ==================== ВРАЧ ====================
            if (_role.Contains("врач"))
            {
                AddButton("📄 Выписка пациента (PDF)", y, BtnPdf_Click); y += 65;
                AddButton("📊 Текущие пациенты (Excel)", y, (s, e) => ExcelGenerator.ExportPatients(_department)); y += 65;
                AddButton("📈 Статистика (Excel)", y, (s, e) => ExcelGenerator.ExportStats()); y += 65;
                AddButton("🛏 Состояние коек (Excel)", y, (s, e) => DocumentGenerator.CreateBedsExcel(_department)); y += 65;
            }

            // ==================== ЗАВЕДУЮЩИЙ ====================
            if (_role.Contains("заведующий"))
            {
                AddButton("🛏 Загруженность коек (Excel)", y, (s, e) => DocumentGenerator.CreateBedsExcel(_department)); y += 65;
                AddButton("📅 Журнал поступлений", y, (s, e) => ExcelGenerator.ExportAdmissions()); y += 65;
                AddButton("📈 Ежемесячный отчёт", y, (s, e) => ExcelGenerator.ExportStats()); y += 65;
            }

            // Общая кнопка
            AddButton("🏥 Обзор всех коек", y + 30, (s, e) =>
            {
                this.Hide();
                new FormBedOverview().Show();
            });
        }

        private void AddButton(string text, int y, EventHandler click)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(320, 50),
                Location = new Point(20, y)
            };
            btn.Click += click;
            this.Controls.Add(btn);
        }

        // ===== ВЫПИСКА =====
        private void BtnPdf_Click(object sender, EventArgs e)
        {
            FormSelectPatient form = new FormSelectPatient();

            if (form.ShowDialog() == DialogResult.OK)
            {
                DocumentGenerator.CreateDischargePdf(form.SelectedFio);
            }
        }

        // ===== ИСТОРИЯ =====
        private void BtnHistory_Click(object sender, EventArgs e)
        {
            FormSelectPatient form = new FormSelectPatient();

            if (form.ShowDialog() == DialogResult.OK)
            {
                DocumentGenerator.CreateHistoryPdf(form.SelectedFio);
            }
        }
    }
}