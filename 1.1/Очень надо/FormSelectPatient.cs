using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormSelectPatient : BaseForm
    {
        public string SelectedSNILS { get; private set; }
        public string SelectedFio { get; private set; }

        private DataGridView grid = new DataGridView();
        private TextBox txtSearch = new TextBox();
        private Button btnSearch = new Button();
        private Button btnClear = new Button();

        private readonly string conn = @"Data Source=DESKTOP-OEDFTS2\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

        public FormSelectPatient()
        {
            InitializeForm();
            LoadData();
        }

        private void InitializeForm()
        {
            this.Text = "Выбор пациента";
            this.Size = new Size(780, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimizeBox = false;
            this.MaximizeBox = false;

            // Панель поиска
            Panel searchPanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(245, 247, 252)
            };

            Label lblSearch = new Label
            {
                Text = "Поиск по ФИО:",
                Location = new Point(15, 15),
                AutoSize = true
            };

            txtSearch.Location = new Point(120, 13);
            txtSearch.Size = new Size(400, 25);
            txtSearch.Font = new Font("Segoe UI", 10f);
            txtSearch.KeyDown += TxtSearch_KeyDown;

            btnSearch.Text = "Найти";
            btnSearch.Location = new Point(530, 12);
            btnSearch.Size = new Size(90, 28);
            btnSearch.Click += BtnSearch_Click;

            btnClear.Text = "Очистить";
            btnClear.Location = new Point(630, 12);
            btnClear.Size = new Size(90, 28);
            btnClear.Click += BtnClear_Click;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch, btnClear });

            // Grid
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.DoubleClick += Grid_DoubleClick;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;

            this.Controls.Add(grid);
            this.Controls.Add(searchPanel);
        }

        private void LoadData(string filter = "")
        {
            try
            {
                string query = @"
                    SELECT СНИЛС, 
                           Фамилия + ' ' + Имя + ' ' + ISNULL(Отчество, '') AS ФИО,
                           ДатаРождения AS [Дата рождения]
                    FROM Пациенты";

                if (!string.IsNullOrWhiteSpace(filter))
                    query += " WHERE Фамилия + ' ' + Имя + ISNULL(' ' + Отчество, '') LIKE @filter";

                query += " ORDER BY Фамилия, Имя";

                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(filter))
                        da.SelectCommand.Parameters.AddWithValue("@filter", "%" + filter + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e) => LoadData(txtSearch.Text.Trim());
        private void BtnClear_Click(object sender, EventArgs e) { txtSearch.Clear(); LoadData(); }
        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) LoadData(txtSearch.Text.Trim());
        }

        private void Grid_DoubleClick(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            SelectedSNILS = grid.CurrentRow.Cells["СНИЛС"]?.Value?.ToString()?.Trim();
            SelectedFio = grid.CurrentRow.Cells["ФИО"]?.Value?.ToString()?.Trim();

            if (string.IsNullOrWhiteSpace(SelectedSNILS))
            {
                MessageBox.Show("СНИЛС не найден!");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}