using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font;
using System;
using System.Data;                    // ← Добавили
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using System.Linq;                   // Для подсчёта в Excel

namespace Очень_надо
{
    public static class DocumentGenerator
    {
        private static string conn = @"Data Source=DESKTOP-OEDFTS2\SQLEXPRESS;Initial Catalog=TIT;Integrated Security=True;";

        private static string GetPath(string name) =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", name);

        private static PdfFont GetFont() => PdfFontFactory.CreateFont(@"C:\Windows\Fonts\arial.ttf", PdfEncodings.IDENTITY_H);
        private static PdfFont GetBoldFont() => PdfFontFactory.CreateFont(@"C:\Windows\Fonts\arialbd.ttf", PdfEncodings.IDENTITY_H);

        // ====================== ВЫПИСКА (форма 027/у) ======================
        public static void CreateDischargePdf(string fio)
        {
            string file = GetPath($"Выписка_{fio.Replace(" ", "_")}.pdf");

            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP 1 p.*, r.ДатаПоступления, r.ДатаВыписки, r.Диагноз, r.НазваниеОтделения 
                    FROM Пациенты p 
                    LEFT JOIN Регистрации r ON p.СНИЛС = r.СНИЛС 
                    WHERE p.Фамилия + ' ' + p.Имя + ' ' + ISNULL(p.Отчество, '') = @fio 
                    ORDER BY r.ДатаПоступления DESC", con))
                {
                    cmd.Parameters.AddWithValue("@fio", fio.Trim());
                    con.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Пациент не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        using (PdfWriter writer = new PdfWriter(file))
                        using (PdfDocument pdf = new PdfDocument(writer))
                        using (Document doc = new Document(pdf))
                        {
                            var font = GetFont();
                            var bold = GetBoldFont();
                            doc.SetFont(font);

                            // Шапка как на твоей форме
                            doc.Add(new Paragraph("Министерство здравоохранения РФ").SetTextAlignment(TextAlignment.CENTER));
                            doc.Add(new Paragraph("Медицинская документация").SetTextAlignment(TextAlignment.RIGHT));
                            doc.Add(new Paragraph("Форма N 027/у").SetTextAlignment(TextAlignment.RIGHT));
                            doc.Add(new Paragraph("Утверждена Минздравом РФ 04.10.80 г. N 1030").SetTextAlignment(TextAlignment.RIGHT));

                            doc.Add(new Paragraph("\nВЫПИСКА")
                                .SetFont(bold)
                                .SetFontSize(16)
                                .SetTextAlignment(TextAlignment.CENTER));
                            doc.Add(new Paragraph("из медицинской карты амбулаторного, стационарного (подчеркнуть) больного")
                                .SetTextAlignment(TextAlignment.CENTER));

                            doc.Add(new Paragraph("\n"));

                            string fullName = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"]}";
                            DateTime birth = Convert.ToDateTime(reader["ДатаРождения"]);
                            DateTime admission = Convert.ToDateTime(reader["ДатаПоступления"]);
                            DateTime discharge = reader["ДатаВыписки"] != DBNull.Value
                                ? Convert.ToDateTime(reader["ДатаВыписки"])
                                : DateTime.Now;

                            doc.Add(new Paragraph($"1. Фамилия, имя, отчество больного: {fullName}"));
                            doc.Add(new Paragraph($"2. Дата рождения: {birth:dd.MM.yyyy}"));
                            doc.Add(new Paragraph($"3. Домашний адрес: {reader["Адрес"]}"));
                            doc.Add(new Paragraph("4. Место работы и род занятий: ___________________________________"));

                            doc.Add(new Paragraph("\n5. Даты:"));
                            doc.Add(new Paragraph($"   а) по амбулатории: заболевания ___________ направлен в стационар ___________"));
                            doc.Add(new Paragraph($"   б) по стационару: поступления {admission:dd.MM.yyyy}    выбытия {discharge:dd.MM.yyyy}"));

                            doc.Add(new Paragraph("\n6. Полный диагноз (основное заболевание, сопутствующее осложнение):")
                                .SetFont(bold));
                            doc.Add(new Paragraph(reader["Диагноз"].ToString() ?? "—").SetFontSize(12));

                            doc.Add(new Paragraph("\n\nЛечащий врач: ___________________________          Подпись _______________")
                                .SetTextAlignment(TextAlignment.RIGHT));
                            doc.Add(new Paragraph("М.П.").SetTextAlignment(TextAlignment.RIGHT));
                        }
                    }
                }

                MessageBox.Show($"Выписка создана успешно!\n{file}", "Готово");
                System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{file}\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании выписки:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================== СОСТОЯНИЕ КОЕК (Excel) ======================
        public static void CreateBedsExcel(string department = null)
        {
            string file = GetPath("Состояние_Коек.xlsx");

            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        o.Название AS Отделение,
                        p.Номер AS Палата,
                        k.IDКойки AS [Номер койки],
                        k.Статус
                    FROM Койки k
                    JOIN Палаты p ON k.IDПалаты = p.IDПалаты
                    JOIN Отделения o ON p.IDОтделения = o.IDОтделения
                    " + (department != null ? "WHERE o.Название = @dep" : "") + @"
                    ORDER BY o.Название, p.Номер, k.IDКойки", con))
                {
                    if (department != null)
                        cmd.Parameters.AddWithValue("@dep", department);

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);

                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Состояние коек");

                        if (department != null)
                        {
                            ws.Cell(1, 1).Value = "Отделение:";
                            ws.Cell(1, 2).Value = department;
                            ws.Cell(1, 1).Style.Font.Bold = true;
                        }

                        ws.Cell(3, 1).InsertTable(dt, true);

                        // Итоги
                        int row = dt.Rows.Count + 5;
                        var free = dt.AsEnumerable().Count(r => r.Field<string>("Статус") == "Свободна");
                        var busy = dt.AsEnumerable().Count(r => r.Field<string>("Статус") == "Занята");
                        var broken = dt.AsEnumerable().Count(r => r.Field<string>("Статус") == "Поломана");

                        ws.Cell(row, 1).Value = "ИТОГО:";
                        ws.Cell(row, 1).Style.Font.Bold = true;
                        ws.Cell(row, 2).Value = $"Свободно: {free}";
                        ws.Cell(row + 1, 2).Value = $"Занято: {busy}";
                        ws.Cell(row + 2, 2).Value = $"Поломано: {broken}";
                        ws.Cell(row + 3, 2).Value = $"Всего коек: {free + busy + broken}";

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(file);
                    }
                }

                MessageBox.Show($"Таблица коек создана!\n{file}", "Готово");
                System.Diagnostics.Process.Start(file);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании таблицы коек:\n" + ex.Message);
            }
        }

        // Заглушки для старых вызовов, чтобы не ломался код
        public static void CreateBedsPdf(string dep) => CreateBedsExcel(dep);
        public static void CreateHistoryPdf(string fio)
        {
            MessageBox.Show("История пациента пока в разработке.");
        }
    }
}