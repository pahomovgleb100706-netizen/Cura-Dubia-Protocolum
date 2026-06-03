using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Очень_надо
{
    public partial class FormLogin : BaseForm
    {
        string ConnectionString = "Data Source=DESKTOP-OEDFTS2\\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

        public FormLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Проверяем логин и пароль в базе
            DataTable dt = Database.ExecuteQuery(
                "SELECT * FROM Сотрудники WHERE Логин=@login AND Пароль=@pass",
                new SqlParameter[]
                {
                    new SqlParameter("@login", login),
                    new SqlParameter("@pass", password)
                });

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Неверный логин или пароль!");
                return;
            }

            // Определяем роль пользователя
            string role = dt.Rows[0]["Должность"].ToString();

            // В зависимости от роли открываем нужную форму
            if (role == "Регистратор")
            {
                FormPatientInfo f2 = new FormPatientInfo();
                f2.Show();
            }
            else if (role == "Врач")
            {
                // Для врача передаем логин, чтобы показать только его отделение
                FormPatients fP = new FormPatients(login);
                fP.Show();
            }
            else if (role == "Администратор")
            {
                FormAdmin fA = new FormAdmin();
                fA.Show();
            }

            // Скрываем форму логина после успешного входа
            this.Hide();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            // Можно добавить обработку ввода пароля
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {
            // Можно добавить обработку ввода логина
        }
    }
}