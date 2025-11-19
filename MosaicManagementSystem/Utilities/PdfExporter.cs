using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace MosaicManagementSystem.Utilities
{
    public static class PdfExporter
    {
        private static BaseFont CreateBaseFont()
        {
            try
            {
                // Попробуем использовать системный шрифт Arial с поддержкой кириллицы
                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                if (File.Exists(fontPath))
                {
                    return BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                }

                // Если Arial не найден, попробуем Times New Roman
                fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
                if (File.Exists(fontPath))
                {
                    return BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                }

                // Если системные шрифты не доступны, используем стандартный с поддержкой кириллицы
                return BaseFont.CreateFont(@"c:\windows\fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            }
            catch
            {
                // Резервный вариант - используем встроенный шрифт (может не поддерживать кириллицу)
                return BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            }
        }

        public static void ExportToPdf(DataTable data, string filePath)
        {
            ExportToPdfWithCustomTitle(data, filePath, "Отчет");
        }

        public static void ExportToPdfWithCustomTitle(DataTable data, string filePath, string titleText)
        {
            Document document = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);

            try
            {
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                // Создаем шрифт с поддержкой кириллицы
                BaseFont baseFont = CreateBaseFont();
                Font titleFont = new Font(baseFont, 16, Font.BOLD, BaseColor.DARK_GRAY);
                Font headerFont = new Font(baseFont, 10, Font.BOLD, BaseColor.WHITE);
                Font cellFont = new Font(baseFont, 8, Font.NORMAL, BaseColor.BLACK);
                Font dateFont = new Font(baseFont, 10, Font.ITALIC, BaseColor.GRAY);
                Font summaryFont = new Font(baseFont, 10, Font.NORMAL, BaseColor.BLACK);

                // Добавляем заголовок
                Paragraph title = new Paragraph(titleText, titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                // Добавляем дату генерации
                Paragraph date = new Paragraph($"Сгенерировано: {DateTime.Now:dd.MM.yyyy HH:mm}", dateFont);
                date.Alignment = Element.ALIGN_RIGHT;
                date.SpacingAfter = 15f;
                document.Add(date);

                // Создаем таблицу
                PdfPTable table = new PdfPTable(data.Columns.Count);
                table.WidthPercentage = 100;
                table.SpacingBefore = 10f;
                table.SpacingAfter = 10f;

                // Настраиваем ширины колонок
                float[] columnWidths = new float[data.Columns.Count];
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    columnWidths[i] = 1f;
                }
                table.SetWidths(columnWidths);

                // Добавляем заголовки колонок
                foreach (DataColumn column in data.Columns)
                {
                    string headerText = ConvertToUnicode(column.ColumnName);
                    PdfPCell cell = new PdfPCell(new Phrase(headerText, headerFont));
                    cell.BackgroundColor = new BaseColor(84, 111, 148);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5f;
                    table.AddCell(cell);
                }

                // Добавляем данные
                foreach (DataRow row in data.Rows)
                {
                    foreach (var cell in row.ItemArray)
                    {
                        string cellText = ConvertToUnicode(cell?.ToString() ?? "");
                        PdfPCell pdfCell = new PdfPCell(new Phrase(cellText, cellFont));
                        pdfCell.Padding = 4f;
                        table.AddCell(pdfCell);
                    }
                }

                document.Add(table);

                // Добавляем итоговую информацию
                Paragraph summary = new Paragraph($"Всего записей: {data.Rows.Count}", summaryFont);
                summary.Alignment = Element.ALIGN_RIGHT;
                summary.SpacingBefore = 10f;
                document.Add(summary);

                MessageBox.Show($"Отчет успешно экспортирован в:\n{filePath}", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в PDF: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                document.Close();
            }
        }

        private static string ConvertToUnicode(string text)
        {
            // Просто возвращаем текст - шрифт с BaseFont.IDENTITY_H должен обработать кириллицу
            return text ?? "";
        }
    }
}