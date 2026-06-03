using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormPrintDocuments : Form
    {
        public FormPrintDocuments()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Попытка входа...\nЛогин: " + login, "Отладка"); // ← для проверки

            string connectionString = "Data Source=DESKTOP-OEDFTS2\\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

            string query = @"SELECT Должность, Фамилия, Имя, Отчество, НазваниеОтделения
                     FROM Сотрудники 
                     WHERE Логин = @Login AND Пароль = @Password";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string doljnost = reader["Должность"]?.ToString() ?? "";
                            string fio = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"] ?? ""}".Trim();
                            string department = reader["НазваниеОтделения"]?.ToString() ?? "";

                            MessageBox.Show($"Успешный вход!\nДолжность: {doljnost}\nФИО: {fio}", "Успех"); // ← отладка

                            this.Hide();

                            FormMain mainForm = new FormMain(doljnost, fio, department);
                            mainForm.Show();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ОШИБКА ПОДКЛЮЧЕНИЯ:\n" + ex.Message +
                               "\n\nСтрока подключения:\n" + connectionString,
                               "КРИТИЧЕСКАЯ ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormPrintDocuments_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Если FormMain открыта — просто скрываем форму логина
            if (Application.OpenForms.OfType<FormMain>().Any())
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Кнопка нажата!", "Отладка");   // ← должно появиться первым

            string connectionString = "Data Source=DESKTOP-OEDFTS2\\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

            string query = @"SELECT Должность, Фамилия, Имя, Отчество, НазваниеОтделения
                     FROM Сотрудники
                     WHERE Логин = @Login AND Пароль = @Password";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string doljnost = reader["Должность"]?.ToString() ?? "";
                            string fio = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"] ?? ""}".Trim();
                            string department = reader["НазваниеОтделения"]?.ToString() ?? "";

                            MessageBox.Show($"Успешный вход!\nФИО: {fio}\nДолжность: {doljnost}", "Успех");

                            this.Hide();

                            FormMain mainForm = new FormMain(doljnost, fio, department);
                            mainForm.Show();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message, "Ошибка подключения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormPrintDocuments_Load(object sender, EventArgs e)
        {

        }
    }
    
}