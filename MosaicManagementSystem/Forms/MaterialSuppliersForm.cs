using MosaicManagementSystem.Data;
using MosaicManagementSystem.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MosaicManagementSystem.Forms
{
    public partial class MaterialSuppliersForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int materialId;
        private string materialName;

        public MaterialSuppliersForm(int materialId, string materialName)
        {
            this.materialId = materialId;
            this.materialName = materialName;
            InitializeComponent();
            LoadMaterialSuppliers();
        }

        private void LoadMaterialSuppliers()
        {
            try
            {
                string query = @"
                    SELECT 
                        п.id_поставщика,
                        п.название_компании,
                        п.рейтинг,
                        п.дата_создания as дата_начала_работы,
                        п.контактное_лицо,
                        п.телефон,
                        п.email
                    FROM Поставщики п
                    JOIN Материалы м ON п.id_поставщика = м.id_поставщика
                    WHERE м.id_материала = @MaterialId
                    ORDER BY п.рейтинг DESC, п.дата_создания";

                SqlParameter[] parameters = { new SqlParameter("@MaterialId", materialId) };

                DataTable dt = db.ExecuteQuery(query, parameters);
                dataGridView.DataSource = dt;
                FormatDataGrid();

                lblMaterialName.Text = $"Поставщики материала: {materialName}";
                statusLabel.Text = $"Найдено поставщиков: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGrid()
        {
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x54, 0x6F, 0x94);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.EnableHeadersVisualStyles = false;

            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["id_поставщика"].HeaderText = "ID";
                dataGridView.Columns["название_компании"].HeaderText = "Название компании";
                dataGridView.Columns["рейтинг"].HeaderText = "Рейтинг";
                dataGridView.Columns["дата_начала_работы"].HeaderText = "Дата начала работы";
                dataGridView.Columns["контактное_лицо"].HeaderText = "Контактное лицо";
                dataGridView.Columns["телефон"].HeaderText = "Телефон";
                dataGridView.Columns["email"].HeaderText = "Email";

                // Форматирование даты
                if (dataGridView.Columns["дата_начала_работы"] != null)
                {
                    dataGridView.Columns["дата_начала_работы"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMaterialSuppliers();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.DataSource is DataTable data && data.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = $"Поставщики_{materialName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string title = $"Поставщики материала: {materialName}";
                    PdfExporter.ExportToPdfWithCustomTitle(data, saveDialog.FileName, title);
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}