using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormAdmin : BaseForm
    {
        private Timer searchTimer = new Timer();

        public FormAdmin()
        {
            InitializeComponent();

            btnClose.Click -= btnClose_Click;
            btnClose.Click += btnClose_Click;

            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnEdit.Click -= btnEdit_Click;
            btnEdit.Click += btnEdit_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            button1.Click -= button1_Click;
            button1.Click += button1_Click;

            LoadStaff();

            searchTimer.Interval = 400;
            searchTimer.Tick += SearchTimer_Tick;

            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        // 📌 загрузка всех сотрудников
        private void LoadStaff()
        {
            dgvStaff.DataSource = Database.ExecuteQuery(
                @"SELECT IDСотрудника, Фамилия, Имя, Отчество, Логин, Должность, НазваниеОтделения
                  FROM Сотрудники"
            );
        }

        // ⌨️ ввод текста → запускаем таймер
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }

        // 🔎 выполнение поиска (с задержкой)
        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();

            string text = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                LoadStaff();
                return;
            }

            dgvStaff.DataSource = Database.ExecuteQuery(
                @"SELECT IDСотрудника, Фамилия, Имя, Отчество, Логин, Должность, НазваниеОтделения
                  FROM Сотрудники
                  WHERE CAST(IDСотрудника AS NVARCHAR) LIKE @t
                     OR Фамилия LIKE @t
                     OR Имя LIKE @t
                     OR Отчество LIKE @t
                     OR Логин LIKE @t
                     OR Должность LIKE @t
                     OR НазваниеОтделения LIKE @t",
                new SqlParameter[]
                {
                    new SqlParameter("@t", "%" + text + "%")
                }
            );
        }

        // ✏️ РЕДАКТИРОВАТЬ
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            int staffId = Convert.ToInt32(
                dgvStaff.SelectedRows[0].Cells["IDСотрудника"].Value
            );

            FormAddStaff fEdit = new FormAddStaff(staffId);
            fEdit.ShowDialog();

            LoadStaff();
        }

        // 🗑 УДАЛИТЬ
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            int staffId = Convert.ToInt32(
                dgvStaff.SelectedRows[0].Cells["IDСотрудника"].Value
            );

            Database.ExecuteNonQuery(
                "DELETE FROM Сотрудники WHERE IDСотрудника=@id",
                new SqlParameter[]
                {
                    new SqlParameter("@id", staffId)
                }
            );

            MessageBox.Show("Сотрудник удален!");
            LoadStaff();
        }

        // ➕ ДОБАВИТЬ
        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormAddStaff fAdd = new FormAddStaff();
            fAdd.ShowDialog();

            LoadStaff();
        }

        // ❌ ВЫХОД
        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin f1 = new FormLogin();
            f1.Show();
            this.Close();
        }

        // 🔙 В ГЛАВНОЕ МЕНЮ
        private void button1_Click(object sender, EventArgs e)
        {
            FormMain mainForm = new FormMain(
                "админ",
                "Администратор системы",
                "Администрация",
                "admin"
            );

            mainForm.Show();
            this.Hide();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
        }
    }
}