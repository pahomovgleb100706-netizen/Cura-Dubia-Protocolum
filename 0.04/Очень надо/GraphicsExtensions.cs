using ClosedXML.Excel;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Очень_надо
{
    public static class ExcelGenerator
    {
        private static string conn =
            @"Data Source=DESKTOP-OEDFTS2\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

        private static string GetPath(string fileName)
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                fileName
            );
        }

        private static DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка SQL:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return dt;
        }

        private static void SaveExcel(
            DataTable dt,
            string fileName,
            string sheetName = "Данные")
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!");
                return;
            }

            string path = GetPath(fileName);

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add(sheetName);

                    ws.Cell(1, 1).InsertTable(dt);

                    ws.Row(1).Style.Font.Bold = true;

                    ws.Columns().AdjustToContents();

                    wb.SaveAs(path);
                }

                MessageBox.Show(
                    "Файл сохранён!\n\n" + path,
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Process.Start(new ProcessStartInfo()
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка Excel:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // ЖУРНАЛ ПОСТУПЛЕНИЙ
        // =====================================================
        public static void ExportAdmissions()
        {
            using (FormDateRange form = new FormDateRange())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@DateFrom", form.DateFrom),
                        new SqlParameter("@DateTo", form.DateTo)
                    };

                    string query = @"
                        SELECT
                            Фамилия + ' ' + Имя + ' ' +
                            ISNULL(Отчество,'') AS ФИО,

                            НазваниеОтделения AS Отделение,

                            (
                                SELECT Номер
                                FROM Палаты
                                WHERE IDПалаты = Регистрации.IDПалаты
                            ) AS Палата,

                            IDКойки AS Койка,
                            ДатаПоступления,
                            ДатаВыписки,
                            Диагноз,

                            CASE
                                WHEN ДатаВыписки IS NULL
                                THEN 'Лежит'
                                ELSE 'Выписан'
                            END AS Статус

                        FROM Регистрации
                        WHERE ДатаПоступления
                        BETWEEN @DateFrom AND @DateTo

                        ORDER BY ДатаПоступления DESC";

                    DataTable dt = GetData(query, parameters);

                    SaveExcel(
                        dt,
                        "Журнал_Поступлений.xlsx",
                        "Журнал"
                    );
                }
            }
        }

        // =====================================================
        // ВСЕ ПАЦИЕНТЫ
        // =====================================================
        public static void ExportAllPatients()
        {
            string query = "SELECT * FROM Пациенты";

            SaveExcel(
                GetData(query),
                "Все_Пациенты.xlsx",
                "Пациенты"
            );
        }

        // =====================================================
        // ПАЦИЕНТЫ ПО ОТДЕЛЕНИЮ
        // =====================================================
        public static void ExportPatients(string department)
        {
            string query = @"
                SELECT *
                FROM Пациенты
                WHERE НазваниеОтделения = @dep";

            SqlParameter[] parameters =
            {
                new SqlParameter("@dep", department)
            };

            SaveExcel(
                GetData(query, parameters),
                "Пациенты_" + department + ".xlsx",
                department
            );
        }

        // =====================================================
        // СТАТИСТИКА
        // =====================================================
        public static void ExportStats()
        {
            string query = @"
                SELECT
                    НазваниеОтделения AS Отделение,
                    COUNT(*) AS Количество
                FROM Регистрации
                GROUP BY НазваниеОтделения";

            SaveExcel(
                GetData(query),
                "Статистика.xlsx",
                "Статистика"
            );
        }
    }
}