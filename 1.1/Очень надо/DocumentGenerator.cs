using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using iText.Kernel.Geom;

namespace Очень_надо
{
    public static class DocumentGenerator
    {
        private static string GetPath(string fileName)
        {
            string downloads = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
            return System.IO.Path.Combine(downloads, fileName);
        }

        private static PdfFont GetFont()
        {
            try
            {
                string fontPath = @"C:\Windows\Fonts\arial.ttf";
                return PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            }
            catch
            {
                return PdfFontFactory.CreateFont(PdfEncodings.IDENTITY_H);
            }
        }

        private static PdfFont GetBoldFont()
        {
            try
            {
                string fontPath = @"C:\Windows\Fonts\arialbd.ttf";
                return PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            }
            catch
            {
                return GetFont();
            }
        }

        // ====================== МЕДИЦИНСКАЯ КАРТА ======================
        public static void CreatePatientMedicalCard(string snils)
        {
            string conn = "Data Source=DESKTOP-OEDFTS2\\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

            string query = @"
                SELECT p.*, r.ДатаПоступления, r.ДатаВыписки, r.Диагноз,
                       r.НазваниеОтделения, pl.Номер AS Палата, k.IDКойки AS Койка
                FROM Пациенты p
                LEFT JOIN Регистрации r ON p.СНИЛС = r.СНИЛС
                LEFT JOIN Палаты pl ON r.IDПалаты = pl.IDПалаты
                LEFT JOIN Койки k ON r.IDКойки = k.IDКойки
                WHERE p.СНИЛС = @SNILS
                ORDER BY r.ДатаПоступления DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@SNILS", snils);
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Пациент не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string fio = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"] ?? ""}".Trim();
                        string filePath = GetPath($"Медицинская_карта_{fio.Replace(" ", "_")}.pdf");

                        using (PdfWriter writer = new PdfWriter(filePath))
                        using (PdfDocument pdf = new PdfDocument(writer))
                        using (Document doc = new Document(pdf, PageSize.A4))
                        {
                            var font = GetFont();
                            var boldFont = GetBoldFont();
                            doc.SetFont(font);
                            doc.SetMargins(50, 40, 50, 40);

                            doc.Add(new Paragraph("МЕДИЦИНСКАЯ КАРТА")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(16)
                                .SetFont(boldFont));

                            doc.Add(new Paragraph("ПАЦИЕНТА, ПОЛУЧАЮЩЕГО МЕДИЦИНСКУЮ ПОМОЩЬ В АМБУЛАТОРНЫХ УСЛОВИЯХ")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(13));

                            doc.Add(new Paragraph(" ").SetFontSize(25));

                            doc.Add(new Paragraph($"1. Дата заполнения: {DateTime.Now:dd.MM.yyyy}").SetFontSize(12));
                            doc.Add(new Paragraph($"2. Фамилия, имя, отчество: {fio}").SetFontSize(12));
                            doc.Add(new Paragraph($"3. Пол: {reader["Пол"] ?? "—"}").SetFontSize(12));
                            doc.Add(new Paragraph($"4. Дата рождения: {Convert.ToDateTime(reader["ДатаРождения"]):dd.MM.yyyy}").SetFontSize(12));
                            doc.Add(new Paragraph($"5. Место регистрации: {reader["Адрес"] ?? "—"}").SetFontSize(12));

                            doc.Add(new Paragraph(" ").SetFontSize(20));

                            doc.Add(new Paragraph("Сведения о последней госпитализации:")
                                .SetFont(boldFont)
                                .SetFontSize(13));

                            doc.Add(new Paragraph($"Отделение: {reader["НазваниеОтделения"] ?? "—"}").SetFontSize(12));
                            doc.Add(new Paragraph($"Палата: {reader["Палата"] ?? "—"}    Койка: {reader["Койка"] ?? "—"}").SetFontSize(12));
                            doc.Add(new Paragraph($"Диагноз: {reader["Диагноз"] ?? "—"}").SetFontSize(12));
                            doc.Add(new Paragraph($"Дата поступления: {(reader["ДатаПоступления"] != DBNull.Value ? Convert.ToDateTime(reader["ДатаПоступления"]).ToString("dd.MM.yyyy") : "—")}").SetFontSize(12));
                        }

                        MessageBox.Show("Медицинская карта успешно создана!", "Успех");
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================== ВЫПИСКА ПАЦИЕНТА ======================
        public static void CreateDischargePdf(string snils, string doctorFio)
        {
            string conn = "Data Source=DESKTOP-OEDFTS2\\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

            string query = @"
        SELECT p.*, r.ДатаПоступления, r.ДатаВыписки, r.Диагноз, r.НазваниеОтделения
        FROM Пациенты p
        LEFT JOIN Регистрации r ON p.СНИЛС = r.СНИЛС
        WHERE p.СНИЛС = @SNILS
        ORDER BY r.ДатаПоступления DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@SNILS", snils);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Пациент не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string fio = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"] ?? ""}".Trim();
                        string filePath = GetPath($"Выписка_{fio.Replace(" ", "_")}.pdf");

                        using (PdfWriter writer = new PdfWriter(filePath))
                        using (PdfDocument pdf = new PdfDocument(writer))
                        using (Document doc = new Document(pdf, PageSize.A4))
                        {
                            var font = GetFont();
                            var bold = GetBoldFont();
                            doc.SetFont(font);
                            doc.SetMargins(40, 45, 40, 45);

                            // Шапка
                            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 55, 45 }));
                            headerTable.SetWidth(UnitValue.CreatePercentValue(100));

                            headerTable.AddCell(new Cell().Add(new Paragraph("Министерство здравоохранения РФ\nНаименование учреждения")
                                .SetFont(bold).SetFontSize(10)));

                            headerTable.AddCell(new Cell().Add(new Paragraph("Медицинская документация\nФорма № 027/у\nУтверждена Минздравом РФ\n04.10.80 г. N 1030")
                                .SetFont(bold).SetFontSize(10).SetTextAlignment(TextAlignment.RIGHT)));

                            doc.Add(headerTable);

                            doc.Add(new Paragraph("ВЫПИСКА")
                                .SetFont(bold)
                                .SetFontSize(16)
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetMarginTop(15));

                            doc.Add(new Paragraph("из медицинской карты стационарного больного")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(12));

                            doc.Add(new Paragraph(" ").SetFontSize(15));

                            // Основные данные
                            doc.Add(new Paragraph($"1. Фамилия, имя, отчество больного: {fio}").SetFontSize(11.5f));
                            doc.Add(new Paragraph($"2. Дата рождения: {Convert.ToDateTime(reader["ДатаРождения"]):dd.MM.yyyy}").SetFontSize(11.5f));
                            doc.Add(new Paragraph($"3. Домашний адрес: {reader["Адрес"] ?? "—"}").SetFontSize(11.5f));

                            // ← Изменено здесь
                            doc.Add(new Paragraph("4. Место работы и род занятий: ________________________________________________________________")
                                .SetFontSize(11.5f));

                            doc.Add(new Paragraph("5. Даты:").SetFontSize(11.5f));
                            doc.Add(new Paragraph($"   а) по амбулатории: заболевания ___________ направлен в стационар ___________").SetFontSize(11));
                            doc.Add(new Paragraph($"   б) по стационару: поступления {Convert.ToDateTime(reader["ДатаПоступления"]):dd.MM.yyyy}    " +
                                                 $"выбытия {(reader["ДатаВыписки"] != DBNull.Value ? Convert.ToDateTime(reader["ДатаВыписки"]).ToString("dd.MM.yyyy") : DateTime.Now.ToString("dd.MM.yyyy"))}")
                                .SetFontSize(11.5f));

                            doc.Add(new Paragraph($"6. Полный диагноз:\n{reader["Диагноз"] ?? "—"}")
                                .SetFontSize(11.5f));

                            doc.Add(new Paragraph(" ").SetFontSize(45));

                            // Подпись
                            doc.Add(new Paragraph($"Лечащий врач: {doctorFio}")
                                .SetTextAlignment(TextAlignment.RIGHT)
                                .SetFontSize(12));

                            doc.Add(new Paragraph($"Дата: {DateTime.Now:dd.MM.yyyy}")
                                .SetTextAlignment(TextAlignment.RIGHT)
                                .SetFontSize(12));
                        }

                        MessageBox.Show("Выписка успешно создана!", "Успех");
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании выписки:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================== ЕЖЕМЕСЯЧНЫЙ ОТЧЁТ ======================
        public static void CreateMonthlyReportPdf()
        {
            using (var selector = new FormMonthSelector())
            {
                if (selector.ShowDialog() != DialogResult.OK) return;

                int year = selector.SelectedYear;
                int month = selector.SelectedMonth;

                string conn = "Data Source=DESKTOP-OEDFTS2\\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

                string query = @"
                    SELECT 
                        r.НазваниеОтделения AS Отделение,
                        COUNT(*) AS Всего,
                        SUM(CASE WHEN r.ДатаВыписки IS NULL THEN 1 ELSE 0 END) AS НаЛечении,
                        SUM(CASE WHEN r.ДатаВыписки IS NOT NULL THEN 1 ELSE 0 END) AS Выписано,
                        ISNULL(SUM(CASE WHEN r.ДатаВыписки IS NOT NULL THEN DATEDIFF(day, r.ДатаПоступления, r.ДатаВыписки) ELSE 0 END), 0) AS КойкоДней
                    FROM Регистрации r
                    WHERE r.Год = @Year AND r.Месяц = @Month
                    GROUP BY r.НазваниеОтделения
                    ORDER BY r.НазваниеОтделения";

                try
                {
                    using (SqlConnection connection = new SqlConnection(conn))
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        cmd.Parameters.AddWithValue("@Month", month);
                        connection.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            string filePath = GetPath($"Ежемесячный_Отчет_{year}_{month:00}.pdf");

                            using (PdfWriter writer = new PdfWriter(filePath))
                            using (PdfDocument pdf = new PdfDocument(writer))
                            using (Document doc = new Document(pdf, PageSize.A4))
                            {
                                var bold = GetBoldFont();
                                var font = GetFont();
                                doc.SetFont(font);
                                doc.SetMargins(50, 40, 50, 40);

                                doc.Add(new Paragraph("БУЗ ВО \"ОСТРОГОЖСКАЯ РАЙОННАЯ БОЛЬНИЦА\"")
                                    .SetTextAlignment(TextAlignment.CENTER)
                                    .SetFont(bold)
                                    .SetFontSize(14));

                                doc.Add(new Paragraph("ЕЖЕМЕСЯЧНЫЙ ОТЧЁТ ПО ОТДЕЛЕНИЯМ")
                                    .SetTextAlignment(TextAlignment.CENTER)
                                    .SetFont(bold)
                                    .SetFontSize(16)
                                    .SetMarginTop(8));

                                doc.Add(new Paragraph($"За {month:00}.{year} года")
                                    .SetTextAlignment(TextAlignment.CENTER)
                                    .SetFontSize(13));

                                doc.Add(new Paragraph(" ").SetFontSize(20));

                                Table table = new Table(UnitValue.CreatePercentArray(new float[] { 38, 15, 15, 15, 17 }))
                                    .SetWidth(UnitValue.CreatePercentValue(100));

                                string[] headers = { "Отделение", "Всего пациентов", "На лечении", "Выписано", "Койко-дней" };
                                foreach (var header in headers)
                                {
                                    table.AddHeaderCell(new Cell()
                                        .Add(new Paragraph(header).SetFont(bold).SetFontSize(11))
                                        .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));
                                }

                                int totalAll = 0, totalTreated = 0, totalDischarged = 0, totalBedDays = 0;

                                while (reader.Read())
                                {
                                    string dep = reader["Отделение"].ToString();
                                    int all = Convert.ToInt32(reader["Всего"]);
                                    int treated = Convert.ToInt32(reader["НаЛечении"]);
                                    int discharged = Convert.ToInt32(reader["Выписано"]);
                                    int bedDays = Convert.ToInt32(reader["КойкоДней"]);

                                    table.AddCell(new Cell().Add(new Paragraph(dep)).SetTextAlignment(TextAlignment.LEFT));
                                    table.AddCell(new Cell().Add(new Paragraph(all.ToString())).SetTextAlignment(TextAlignment.CENTER));
                                    table.AddCell(new Cell().Add(new Paragraph(treated.ToString())).SetTextAlignment(TextAlignment.CENTER));
                                    table.AddCell(new Cell().Add(new Paragraph(discharged.ToString())).SetTextAlignment(TextAlignment.CENTER));
                                    table.AddCell(new Cell().Add(new Paragraph(bedDays.ToString())).SetTextAlignment(TextAlignment.CENTER));

                                    totalAll += all;
                                    totalTreated += treated;
                                    totalDischarged += discharged;
                                    totalBedDays += bedDays;
                                }

                                // Итог
                                table.AddCell(new Cell().Add(new Paragraph("ИТОГО").SetFont(bold)).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));
                                table.AddCell(new Cell().Add(new Paragraph(totalAll.ToString()).SetFont(bold)).SetTextAlignment(TextAlignment.CENTER));
                                table.AddCell(new Cell().Add(new Paragraph(totalTreated.ToString()).SetFont(bold)).SetTextAlignment(TextAlignment.CENTER));
                                table.AddCell(new Cell().Add(new Paragraph(totalDischarged.ToString()).SetFont(bold)).SetTextAlignment(TextAlignment.CENTER));
                                table.AddCell(new Cell().Add(new Paragraph(totalBedDays.ToString()).SetFont(bold)).SetTextAlignment(TextAlignment.CENTER));

                                doc.Add(table);

                                doc.Add(new Paragraph($"Отчёт сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}")
                                    .SetFontSize(10)
                                    .SetTextAlignment(TextAlignment.RIGHT)
                                    .SetMarginTop(25));
                            }

                            MessageBox.Show($"Ежемесячный отчёт за {month:00}.{year} успешно создан!", "Успех");
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при создании отчёта:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}