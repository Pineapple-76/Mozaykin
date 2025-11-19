using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using MosaicManagementSystem.Data;
using MosaicManagementSystem.Utilities;

namespace MosaicManagementSystem.Forms
{
    public partial class ReportsForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public ReportsForm()
        {
            InitializeComponent();
            LoadReportTypes();
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.AddRange(new string[] {
                "Продажи по партнёрам",
                "Производственные задания",
                "Движение материалов",
                "Финансовый отчёт"
            });
            cmbReportType.SelectedIndex = 0;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.SelectedItem.ToString();
            DateTime fromDate = dtpFromDate.Value;
            DateTime toDate = dtpToDate.Value;

            DataTable reportData = GenerateReport(reportType, fromDate, toDate);
            dataGridView.DataSource = reportData;
            FormatDataGrid();

            lblRecordCount.Text = $"Найдено записей: {reportData.Rows.Count}";
        }

        private DataTable GenerateReport(string reportType, DateTime fromDate, DateTime toDate)
        {
            string query = "";

            switch (reportType)
            {
                case "Продажи по партнёрам":
                    query = @"SELECT p.название_компании as Партнёр, 
                                     COUNT(z.id_заявки) as Количество_заявок,
                                     SUM(z.общая_сумма) as Общая_сумма,
                                     AVG(z.скидка) as Средняя_скидка
                              FROM Заявки z
                              JOIN Партнеры p ON z.id_партнера = p.id_партнера
                              WHERE z.дата_заявки BETWEEN @FromDate AND @ToDate
                              GROUP BY p.название_компании
                              ORDER BY Общая_сумма DESC";
                    break;

                case "Производственные задания":
                    query = @"SELECT пр.наименование as Продукция, 
                                     COUNT(з.id_задания) as Количество_заданий,
                                     AVG(DATEDIFF(day, з.дата_начала, з.дата_завершения)) as Среднее_время_дней
                              FROM Производственные_задания з
                              JOIN Продукция пр ON з.id_продукции = пр.id_продукции
                              WHERE з.дата_создания BETWEEN @FromDate AND @ToDate
                              GROUP BY пр.наименование";
                    break;

                case "Движение материалов":
                    query = @"SELECT м.наименование as Материал,
                                     SUM(CASE WHEN со.тип_операции = 'приход' THEN со.количество ELSE 0 END) as Приход,
                                     SUM(CASE WHEN со.тип_операции = 'расход' THEN со.количество ELSE 0 END) as Расход,
                                     м.количество_на_складе as Остаток
                              FROM Материалы м
                              LEFT JOIN Складские_операции со ON м.id_материала = со.id_материала
                              WHERE со.дата_операции BETWEEN @FromDate AND @ToDate OR со.дата_операции IS NULL
                              GROUP BY м.наименование, м.количество_на_складе";
                    break;

                case "Финансовый отчёт":
                    query = @"SELECT 
                                'Выручка' as Показатель,
                                SUM(z.общая_сумма) as Сумма
                              FROM Заявки z
                              WHERE z.дата_заявки BETWEEN @FromDate AND @ToDate
                              UNION ALL
                              SELECT 
                                'Затраты на материалы',
                                SUM(м.цена_за_единицу * со.количество)
                              FROM Складские_операции со
                              JOIN Материалы м ON со.id_материала = м.id_материала
                              WHERE со.тип_операции = 'расход' AND со.дата_операции BETWEEN @FromDate AND @ToDate";
                    break;
            }

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate)
            };

            return db.ExecuteQuery(query, parameters);
        }

        private void FormatDataGrid()
        {
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x54, 0x6F, 0x94);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.EnableHeadersVisualStyles = false;
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (dataGridView.DataSource is DataTable data && data.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = $"Отчет_{cmbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string title = $"Отчет: {cmbReportType.SelectedItem}";
                    PdfExporter.ExportToPdfWithCustomTitle(data, saveDialog.FileName, title);
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnGenerateReport_Click(sender, e);
        }
    }
}