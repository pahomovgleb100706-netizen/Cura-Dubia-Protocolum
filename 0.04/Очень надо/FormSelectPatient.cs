using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormSelectPatient : Form
    {
        public string SelectedFio;
        DataGridView grid = new DataGridView { Dock = DockStyle.Fill };

        string conn = @"Data Source=DESKTOP-OEDFTS2\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

        public FormSelectPatient()
        {
            this.Text = "Выбор пациента";
            this.Size = new System.Drawing.Size(600, 400);
            this.Controls.Add(grid);

            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            grid.DoubleClick += Grid_DoubleClick;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Фамилия + ' ' + Имя + ' ' + Отчество AS ФИО FROM Пациенты", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Нет данных в таблице Пациенты!");

                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void Grid_DoubleClick(object sender, EventArgs e)
        {
            if (grid.CurrentRow != null)
            {
                SelectedFio = grid.CurrentRow.Cells[0].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}