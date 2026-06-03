using System;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormDateRange : Form
    {
        public DateTime DateFrom { get; private set; }
        public DateTime DateTo { get; private set; }

        public FormDateRange()
        {
            InitializeComponent();
            this.Text = "Выбор периода";
            this.Size = new System.Drawing.Size(320, 200);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblFrom = new Label { Text = "С:", Location = new System.Drawing.Point(20, 20) };
            var dtpFrom = new DateTimePicker { Location = new System.Drawing.Point(80, 20), Width = 180, Value = DateTime.Now.AddMonths(-1) };

            var lblTo = new Label { Text = "По:", Location = new System.Drawing.Point(20, 60) };
            var dtpTo = new DateTimePicker { Location = new System.Drawing.Point(80, 60), Width = 180, Value = DateTime.Now };

            var btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(80, 110), Width = 80 };
            btnOk.Click += (s, e) =>
            {
                DateFrom = dtpFrom.Value.Date;
                DateTo = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.Add(lblFrom);
            this.Controls.Add(dtpFrom);
            this.Controls.Add(lblTo);
            this.Controls.Add(dtpTo);
            this.Controls.Add(btnOk);
        }
    }
}