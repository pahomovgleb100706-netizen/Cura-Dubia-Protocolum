using System;
using System.Drawing;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormMonthSelector : BaseForm
    {
        public int SelectedYear { get; private set; }
        public int SelectedMonth { get; private set; }

        public FormMonthSelector()
        {
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Выбор месяца для отчёта";
            this.Size = new Size(380, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblYear = new Label
            {
                Text = "Год:",
                Location = new Point(30, 30),
                AutoSize = true
            };

            NumericUpDown numYear = new NumericUpDown
            {
                Location = new Point(120, 28),
                Width = 100,
                Minimum = 2020,
                Maximum = 2030,
                Value = DateTime.Now.Year
            };

            Label lblMonth = new Label
            {
                Text = "Месяц:",
                Location = new Point(30, 70),
                AutoSize = true
            };

            ComboBox cmbMonth = new ComboBox
            {
                Location = new Point(120, 68),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Заполняем месяцы
            string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                               "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            for (int i = 0; i < 12; i++)
            {
                cmbMonth.Items.Add(months[i]);
            }
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            Button btnOk = new Button
            {
                Text = "ОК",
                Location = new Point(120, 120),
                Size = new Size(100, 35),
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(230, 120),
                Size = new Size(100, 35),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(lblYear);
            this.Controls.Add(numYear);
            this.Controls.Add(lblMonth);
            this.Controls.Add(cmbMonth);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;

            // Событие OK
            btnOk.Click += (s, e) =>
            {
                SelectedYear = (int)numYear.Value;
                SelectedMonth = cmbMonth.SelectedIndex + 1;
            };
        }

        private void FormMonthSelector_Load(object sender, EventArgs e)
        {

        }
    }
}