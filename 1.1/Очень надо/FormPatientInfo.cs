using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Очень_надо
{
    public partial class FormPatientInfo : BaseForm
    {
        private Patient currentPatient;

        public FormPatientInfo()
        {
            InitializeComponent();

            InitializeMaskedTextBox();

            dtpBirth.ValueChanged += dtpBirth_ValueChanged;

            // ================= КНОПКА "РАСПЕЧАТАТЬ ДОКУМЕНТЫ" =================

            Button btnPrintDocuments = new Button();
            btnPrintDocuments.Text = "Распечатать документы";
            btnPrintDocuments.Size = new Size(260, 50);

            // справа по центру
            btnPrintDocuments.Location = new Point(
                this.ClientSize.Width - 300,
                this.ClientSize.Height / 2 - 25
            );

            btnPrintDocuments.Anchor = AnchorStyles.Right;
            btnPrintDocuments.BackColor = Color.FromArgb(245, 247, 252);
            btnPrintDocuments.FlatStyle = FlatStyle.Flat;
            btnPrintDocuments.Font = new Font("Segoe UI", 10.5f);

            btnPrintDocuments.Click += btnPrintDocuments_Click;

            this.Controls.Add(btnPrintDocuments);
        }

        public FormPatientInfo(Patient patient)
        {
            InitializeComponent();

            currentPatient = patient;
        }

        private void InitializeMaskedTextBox()
        {
            txtSNILS.Mask = "000-000-000 00";
            txtSNILS.PromptChar = '_';
            txtSNILS.ResetOnPrompt = true;
            txtSNILS.ResetOnSpace = true;
            txtSNILS.SkipLiterals = true;
        }

        private void btnChooseBed_Click(object sender, EventArgs e)
        {
            if (!txtSNILS.MaskFull)
            {
                MessageBox.Show(
                    "СНИЛС должен содержать ровно 11 цифр.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtSNILS.Focus();
                return;
            }

            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtSNILS.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtDiagnosis.Text) ||
                (!rbtnMale.Checked && !rbtnFemale.Checked))
            {
                MessageBox.Show(
                    "Пожалуйста, заполните все обязательные поля!\n(Отчество можно оставить пустым)",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Patient patient = new Patient
            {
                SNILS = txtSNILS.Text,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                MiddleName = txtMiddleName.Text,
                BirthDate = dtpBirth.Value,
                Address = txtAddress.Text,
                Gender = rbtnMale.Checked ? "Мужской" : "Женский",
                Diagnosis = txtDiagnosis.Text
            };

            string query =
                "INSERT INTO Пациенты " +
                "(СНИЛС, Имя, Фамилия, Отчество, ДатаРождения, Адрес, Пол) " +
                "VALUES " +
                "(@SNILS, @FirstName, @LastName, @MiddleName, @BirthDate, @Address, @Gender)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@SNILS", patient.SNILS),
                new SqlParameter("@FirstName", patient.FirstName),
                new SqlParameter("@LastName", patient.LastName),
                new SqlParameter("@MiddleName", patient.MiddleName),
                new SqlParameter("@BirthDate", patient.BirthDate),
                new SqlParameter("@Address", patient.Address),
                new SqlParameter("@Gender", patient.Gender)
            };

            Database.ExecuteNonQuery(query, parameters);

            FormAssignBed f3 = new FormAssignBed(patient);
            f3.ShowDialog();

            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void txtSNILS_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            string patientID = txtSNILS.Text;

            patientID = patientID.Replace("-", "").Replace(" ", "");

            MessageBox.Show("СНИЛС: " + patientID);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FormEditPatient form = new FormEditPatient();
            form.Show();

            this.Close();
        }

        private void txtDiagnosis_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin f1 = new FormLogin();
            f1.Show();

            this.Close();
        }

        private void txtSNILS_MaskInputRejected_1(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtMiddleName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAge_Click(object sender, EventArgs e)
        {

        }

        private void LoadDepartments()
        {
            DateTime birthDate = dtpBirth.Value;
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
                age--;

            txtAge.Text = age.ToString();
        }

        private void dtpBirth_ValueChanged(object sender, EventArgs e)
        {
            LoadDepartments();
        }

        // ================= РАСПЕЧАТАТЬ ДОКУМЕНТЫ =================

        private void btnPrintDocuments_Click(object sender, EventArgs e)
        {
            FormMain main = new FormMain(
                "регистратор",
                "Пользователь",
                "Приёмное отделение"
            );

            main.Show();

            this.Close();
        }
    }
}