using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font;
using System;
using System.IO;
using System.Windows.Forms;

namespace Очень_надо
{
    public static class DocumentGenerator
    {
        private static string GetPath(string name)
        {
            string downloads = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
            return Path.Combine(downloads, name);
        }

        private static PdfFont GetFont()
        {
            string fontPath = @"C:\Windows\Fonts\arial.ttf";
            return PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
        }

        public static void CreateDischargePdf(string fio, string snils, string diagnosis,
            DateTime admissionDate, DateTime? dischargeDate,
            string department, string doctorFio)
        {
            string filePath = GetPath($"Выписка_{fio.Replace(" ", "_")}.pdf");

            try
            {
                using (PdfWriter writer = new PdfWriter(filePath))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document doc = new Document(pdf))
                {
                    doc.SetFont(GetFont());

                    doc.Add(new Paragraph("ВЫПИСНОЙ ЭПИКРИЗ")
                        .SetTextAlignment(TextAlignment.CENTER).SetFontSize(16));

                    doc.Add(new Paragraph($"ФИО: {fio}"));
                    doc.Add(new Paragraph($"СНИЛС: {snils}"));
                    doc.Add(new Paragraph($"Отделение: {department}"));
                    doc.Add(new Paragraph($"Дата поступления: {admissionDate:dd.MM.yyyy}"));

                    if (dischargeDate.HasValue)
                        doc.Add(new Paragraph($"Дата выписки: {dischargeDate:dd.MM.yyyy}"));

                    int days = ((dischargeDate ?? DateTime.Now) - admissionDate).Days;
                    doc.Add(new Paragraph($"Длительность: {days} дней"));

                    doc.Add(new Paragraph("Диагноз: " + diagnosis));
                    doc.Add(new Paragraph("Врач: " + doctorFio));
                }

                MessageBox.Show("PDF создан:\n" + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка PDF: " + ex.Message);
            }
        }

        public static void CreateHistoryPdf(string fio)
        {
            string path = GetPath("История.pdf");

            using (PdfWriter writer = new PdfWriter(path))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                doc.SetFont(GetFont());

                doc.Add(new Paragraph("История пациента").SetFontSize(16));
                doc.Add(new Paragraph("ФИО: " + fio));
                doc.Add(new Paragraph("Госпитализация 1: ОРВИ"));
                doc.Add(new Paragraph("Госпитализация 2: Грипп"));
            }

            MessageBox.Show("История создана:\n" + path);
        }

        public static void CreateBedsPdf(string dep)
        {
            string path = GetPath("Койки.pdf");

            using (PdfWriter writer = new PdfWriter(path))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                doc.SetFont(GetFont());

                doc.Add(new Paragraph("Состояние коек").SetFontSize(16));
                doc.Add(new Paragraph("Отделение: " + dep));
                doc.Add(new Paragraph("Койка 1 — занята"));
                doc.Add(new Paragraph("Койка 2 — свободна"));
            }

            MessageBox.Show("PDF коек создан:\n" + path);
        }
    }
}