using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Очень_надо
{
    public static class ExcelGenerator
    {
        private static string conn = @"Data Source=DESKTOP-OEDFTS2\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

        private static string GetPath(string name)
        {
            string downloads = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
            return Path.Combine(downloads, name);
        }
        public static void ExportAllEmployees()
        {
            string query = @"
                SELECT 
                    IDСотрудника AS [№],
                    Фамилия,
                    Имя,
                    Отчество,
                    Должность,
                    Логин,
                    НазваниеОтделения AS [Отделение]
                FROM Сотрудники 
                ORDER BY Должность, Фамилия";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Список_Всех_Сотрудников.csv");
        }
        // ====================== ТЕКУЩИЕ ПАЦИЕНТЫ ======================
        public static void ExportCurrentPatients(string department = null)
        {
            string query = @"
                SELECT 
                    r.Фамилия, r.Имя, r.Отчество,
                    r.НазваниеОтделения AS Отделение,
                    pl.Номер AS Палата,
                    k.IDКойки AS Койка,
                    r.Диагноз,
                    r.ДатаПоступления
                FROM Регистрации r
                JOIN Палаты pl ON r.IDПалаты = pl.IDПалаты
                JOIN Койки k ON r.IDКойки = k.IDКойки
                WHERE r.ДатаВыписки IS NULL
                  AND (@Department IS NULL OR r.НазваниеОтделения = @Department)
                ORDER BY r.НазваниеОтделения, pl.Номер";

            DataTable dt = GetData(query, ("@Department", department));
            SaveCsv(dt, "Текущие_Пациенты.csv");
        }

        // ====================== ПАЦИЕНТЫ ПО ПАЛАТАМ ======================
        public static void ExportPatientsByWard(string department = null)
        {
            string query = @"
                SELECT 
                    pl.Номер AS Палата,
                    r.Фамилия, r.Имя, r.Отчество,
                    r.НазваниеОтделения AS Отделение,
                    r.Диагноз,
                    r.ДатаПоступления
                FROM Регистрации r
                JOIN Палаты pl ON r.IDПалаты = pl.IDПалаты
                WHERE r.ДатаВыписки IS NULL
                  AND (@Department IS NULL OR r.НазваниеОтделения = @Department)
                ORDER BY pl.Номер, r.Фамилия";

            DataTable dt = GetData(query, ("@Department", department));
            SaveCsv(dt, "Пациенты_по_палатам.csv");
        }

        // ====================== ЖУРНАЛ ПОСТУПЛЕНИЙ ======================
        public static void ExportAdmissions()
        {
            string query = @"
                SELECT 
                    r.Фамилия, r.Имя, r.Отчество,
                    r.НазваниеОтделения AS Отделение,
                    pl.Номер AS Палата,
                    r.Диагноз,
                    r.ДатаПоступления,
                    r.ДатаВыписки
                FROM Регистрации r
                LEFT JOIN Палаты pl ON r.IDПалаты = pl.IDПалаты
                ORDER BY r.ДатаПоступления DESC";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Журнал_Поступлений.csv");
        }

        // ====================== СОСТОЯНИЕ КОЕК ======================
        public static void ExportBedsStatus(string department = null)
        {
            string query = @"
                SELECT 
                    o.Название AS Отделение,
                    COUNT(k.IDКойки) AS [Кол-во коек всего],
                    SUM(CASE WHEN k.Статус = N'Занята' THEN 1 ELSE 0 END) AS [Кол-во пациентов],
                    ISNULL(CAST(ROUND(100.0 * SUM(CASE WHEN k.Статус = N'Занята' THEN 1 ELSE 0 END) / 
                              NULLIF(COUNT(k.IDКойки), 0), 0) AS INT), 0) AS [% загрузки],
                    SUM(CASE WHEN k.Статус = N'Поломана' THEN 1 ELSE 0 END) AS [Поломано коек]
                FROM Отделения o
                LEFT JOIN Палаты p ON o.IDОтделения = p.IDОтделения
                LEFT JOIN Койки k ON p.IDПалаты = k.IDПалаты
                WHERE (@Department IS NULL OR o.Название = @Department)
                GROUP BY o.Название
                ORDER BY o.Название";

            DataTable dt = GetData(query, ("@Department", department));
            SaveCsv(dt, "Состояние_Коек.csv");
        }

        // ====================== ОБЩАЯ СТАТИСТИКА ======================
        public static void ExportStats()
        {
            string query = @"
                SELECT 
                    НазваниеОтделения AS Отделение,
                    COUNT(*) AS [Всего пациентов],
                    SUM(CASE WHEN ДатаВыписки IS NULL THEN 1 ELSE 0 END) AS [Сейчас на лечении],
                    SUM(CASE WHEN ДатаВыписки IS NOT NULL THEN 1 ELSE 0 END) AS [Выписано],
                    AVG(DATEDIFF(day, ДатаПоступления, ISNULL(ДатаВыписки, GETDATE()))) AS [Средняя длительность (дней)]
                FROM Регистрации
                GROUP BY НазваниеОтделения
                ORDER BY НазваниеОтделения";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Общая_Статистика.csv");
        }

        // ====================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ======================
        private static DataTable GetData(string query, params (string paramName, object value)[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    foreach (var p in parameters)
                    {
                        cmd.Parameters.AddWithValue(p.paramName, p.value ?? DBNull.Value);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }

                MessageBox.Show($"Успешно выгружено строк: {dt.Rows.Count}", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при получении данных:\n" + ex.Message, "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        private static void SaveCsv(DataTable dt, string fileName)
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Информация");
                return;
            }

            string path = GetPath(fileName);

            try
            {
                using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
                {
                    // Заголовки
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sw.Write(dt.Columns[i].ColumnName);
                        if (i < dt.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();

                    // Данные
                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            string val = row[i]?.ToString() ?? "";
                            if (val.Contains(";") || val.Contains("\"") || val.Contains("\n"))
                            {
                                val = "\"" + val.Replace("\"", "\"\"") + "\"";
                            }
                            sw.Write(val);
                            if (i < dt.Columns.Count - 1) sw.Write(";");
                        }
                        sw.WriteLine();
                    }
                }

                MessageBox.Show($"Файл успешно сохранён:\n{path}", "Успех");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла:\n" + ex.Message, "Ошибка");
            }
        }

    }
}