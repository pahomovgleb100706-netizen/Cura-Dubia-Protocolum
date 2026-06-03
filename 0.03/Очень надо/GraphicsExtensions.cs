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

        // ====================== РЕГИСТРАТОР ======================
        public static void ExportHospitalizationList(string department)
        {
            string query = @"SELECT 
                r.Фамилия, r.Имя, r.Отчество, r.СНИЛС, 
                r.ДатаПоступления, r.НазваниеОтделения AS Отделение,
                p.Номер AS Палата, r.Диагноз
            FROM Регистрации r
            JOIN Палаты p ON r.IDПалаты = p.IDПалаты
            WHERE r.НазваниеОтделения = @dep";

            DataTable dt = GetData(query, ("@dep", department));
            SaveCsv(dt, "Лист_Госпитализации.csv");
        }

        public static void ExportPatientCard()
        {
            string query = @"SELECT 
                p.Фамилия, p.Имя, p.Отчество, p.ДатаРождения, 
                p.Адрес, p.СНИЛС, p.Пол,
                r.ДатаПоступления, r.НазваниеОтделения AS Отделение,
                p2.Номер AS Палата, r.Диагноз
            FROM Пациенты p
            LEFT JOIN Регистрации r ON p.СНИЛС = r.СНИЛС
            LEFT JOIN Палаты p2 ON r.IDПалаты = p2.IDПалаты";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Карточка_Пациента.csv");
        }

        // ====================== ВРАЧ ======================
        public static void ExportCurrentPatients(string department)
        {
            string query = @"SELECT 
                r.Фамилия, r.Имя, r.Отчество, 
                p.Номер AS Палата, r.Диагноз, r.ДатаПоступления
            FROM Регистрации r
            JOIN Палаты p ON r.IDПалаты = p.IDПалаты
            WHERE r.НазваниеОтделения = @dep AND r.ДатаВыписки IS NULL";

            DataTable dt = GetData(query, ("@dep", department));
            SaveCsv(dt, "Текущие_Пациенты.csv");
        }

        public static void ExportBedsStatus(string department)
        {
            string query = @"SELECT 
                p.Номер AS Палата,
                COUNT(CASE WHEN r.ДатаВыписки IS NULL THEN 1 END) AS Занято,
                COUNT(k.IDКойки) AS ВсегоКоек
            FROM Палаты p
            LEFT JOIN Койки k ON p.IDПалаты = k.IDПалаты
            LEFT JOIN Регистрации r ON k.IDКойки = r.IDКойки AND r.ДатаВыписки IS NULL
            WHERE p.НазваниеОтделения? Wait, better use Отделения join if needed.
            GROUP BY p.Номер";   // Упрощённо

            // Более точный вариант:
            string query2 = @"SELECT 
                pl.Номер AS Палата,
                SUM(CASE WHEN r.ДатаВыписки IS NULL THEN 1 ELSE 0 END) AS Занято,
                COUNT(k.IDКойки) AS ВсегоКоек
            FROM Палаты pl
            LEFT JOIN Койки k ON pl.IDПалаты = k.IDПалаты
            LEFT JOIN Регистрации r ON k.IDКойки = r.IDКойки 
                AND r.ДатаВыписки IS NULL
            WHERE pl.IDОтделения IN (SELECT IDОтделения FROM Отделения WHERE Название = @dep)
            GROUP BY pl.Номер";

            DataTable dt = GetData(query2, ("@dep", department));
            SaveCsv(dt, "Состояние_Коек.csv");
        }

        public static void ExportPatientsByWard(string department)
        {
            string query = @"SELECT 
                p.Номер AS Палата, 
                r.Фамилия, r.Имя, r.Отчество, r.Диагноз
            FROM Регистрации r
            JOIN Палаты p ON r.IDПалаты = p.IDПалаты
            WHERE r.НазваниеОтделения = @dep AND r.ДатаВыписки IS NULL
            ORDER BY p.Номер";

            DataTable dt = GetData(query, ("@dep", department));
            SaveCsv(dt, "Пациенты_По_Палатам.csv");
        }

        // ====================== ЗАВЕДУЮЩИЙ ======================
        public static void ExportStats()
        {
            string query = @"SELECT 
                НазваниеОтделения AS Отделение,
                COUNT(*) AS КоличествоПациентов,
                AVG(DATEDIFF(day, ДатаПоступления, ISNULL(ДатаВыписки, GETDATE()))) AS СредняяДлительностьДней
            FROM Регистрации
            GROUP BY НазваниеОтделения";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Статистика.csv");
        }

        public static void ExportAdmissions()
        {
            string query = @"SELECT 
                Фамилия, Имя, Отчество, ДатаПоступления, 
                НазваниеОтделения AS Отделение, Диагноз
            FROM Регистрации 
            WHERE ДатаПоступления >= DATEADD(month, -1, GETDATE())
            ORDER BY ДатаПоступления DESC";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Журнал_Поступлений.csv");
        }

        public static void ExportMonthlyReport()
        {
            string query = @"SELECT 
                НазваниеОтделения AS Отделение,
                COUNT(*) AS ВсегоПациентов,
                SUM(CASE WHEN ДатаВыписки IS NOT NULL THEN 1 ELSE 0 END) AS Выписано,
                SUM(CASE WHEN ДатаВыписки IS NULL THEN 1 ELSE 0 END) AS СейчасНаЛечении
            FROM Регистрации 
            WHERE ДатаПоступления >= DATEADD(month, -1, GETDATE())
            GROUP BY НазваниеОтделения";

            DataTable dt = GetData(query);
            SaveCsv(dt, "Ежемесячный_Отчет.csv");
        }

        // ====================== ВСПОМОГАТЕЛЬНЫЕ ======================
        private static DataTable GetData(string query, params (string paramName, object value)[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.paramName, p.value ?? DBNull.Value);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }

                MessageBox.Show($"Успешно выгружено строк: {dt.Rows.Count}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        private static void SaveCsv(DataTable dt, string fileName)
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            string path = GetPath(fileName);
            StringBuilder sb = new StringBuilder();

            // Заголовки
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append(dt.Columns[i].ColumnName);
                if (i < dt.Columns.Count - 1) sb.Append(";");
            }
            sb.AppendLine();

            // Данные
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string val = row[i]?.ToString() ?? "";
                    if (val.Contains(";") || val.Contains("\""))
                        val = "\"" + val.Replace("\"", "\"\"") + "\"";
                    sb.Append(val);
                    if (i < dt.Columns.Count - 1) sb.Append(";");
                }
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Файл сохранён:\n{path}");

            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true }); }
            catch { }
        }
    }
}