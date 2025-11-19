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
    public partial class MaterialsForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private System.Windows.Forms.Timer lowStockTimer;
        private DataTable materialsData = new DataTable();

        public MaterialsForm()
        {
            InitializeComponent();
            LoadMaterials();
            StartLowStockMonitor();
        }

        private void StartLowStockMonitor()
        {
            lowStockTimer = new Timer();
            lowStockTimer.Interval = 60000; // 1 минута
            lowStockTimer.Tick += (s, e) => CheckLowStock();
            lowStockTimer.Start();
        }

        private void CheckLowStock()
        {
            string query = @"SELECT наименование, количество_на_складе, минимальное_количество 
                             FROM Материалы 
                             WHERE количество_на_складе <= минимальное_количество 
                             AND активен = 1";

            DataTable dt = db.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                statusLabel.Text = $"Внимание: {dt.Rows.Count} материалов требуют пополнения";

                // Можно показать уведомление
                if (dt.Rows.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Low stock alert: {dt.Rows.Count} materials need replenishment");
                }
            }
        }

        private void LoadMaterials()
        {
            string query = @"SELECT м.id_материала, м.наименование, м.тип_материала, 
                                    м.количество_на_складе, м.минимальное_количество,
                                    м.цена_за_единицу, м.единица_измерения,
                                    п.название_компании as поставщик
                             FROM Материалы м
                             LEFT JOIN Поставщики п ON м.id_поставщика = п.id_поставщика
                             WHERE м.активен = 1
                             ORDER BY м.наименование";

            materialsData = db.ExecuteQuery(query);
            dataGridView.DataSource = materialsData;

            // Настройка заголовков
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["id_материала"].HeaderText = "ID";
                dataGridView.Columns["наименование"].HeaderText = "Наименование";
                dataGridView.Columns["тип_материала"].HeaderText = "Тип материала";
                dataGridView.Columns["количество_на_складе"].HeaderText = "На складе";
                dataGridView.Columns["минимальное_количество"].HeaderText = "Мин. количество";
                dataGridView.Columns["цена_за_единицу"].HeaderText = "Цена за единицу";
                dataGridView.Columns["единица_измерения"].HeaderText = "Ед. измерения";
                dataGridView.Columns["поставщик"].HeaderText = "Поставщик";
            }
        }

        private void SearchMaterials()
        {
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                materialsData.DefaultView.RowFilter =
                    $"наименование LIKE '%{searchText}%' OR тип_материала LIKE '%{searchText}%'";
            }
            else
            {
                materialsData.DefaultView.RowFilter = "";
            }
        }

        private void AddMaterial()
        {
            MaterialEditForm form = new MaterialEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadMaterials();
            }
        }

        private void EditMaterial()
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int materialId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_материала"].Value);
                MaterialEditForm form = new MaterialEditForm(materialId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadMaterials();
                }
            }
            else
            {
                MessageBox.Show("Выберите материал для редактирования", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowLowStockReport()
        {
            string query = @"SELECT наименование, количество_на_складе, минимальное_количество,
                                    (минимальное_количество - количество_на_складе) as дефицит
                             FROM Материалы 
                             WHERE количество_на_складе <= минимальное_количество 
                             AND активен = 1
                             ORDER BY дефицит DESC";

            DataTable dt = db.ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                string report = "Материалы, требующие пополнения:\n\n";
                foreach (DataRow row in dt.Rows)
                {
                    report += $"- {row["наименование"]}: {row["количество_на_складе"]} (мин: {row["минимальное_количество"]}, дефицит: {row["дефицит"]})\n";
                }

                MessageBox.Show(report, "Отчёт по минимальным запасам",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Все материалы в норме", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddMaterial();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditMaterial();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Реализация удаления материала
        }

        private void btnStockOperation_Click(object sender, EventArgs e)
        {
            // Форма складской операции
            MessageBox.Show("Форма складской операции в разработке", "Информация");
        }

        private void btnLowStockReport_Click(object sender, EventArgs e)
        {
            ShowLowStockReport();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMaterials();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchMaterials();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            lowStockTimer?.Stop();
            lowStockTimer?.Dispose();
            base.OnFormClosing(e);
        }

        private void btnShowSuppliers_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int materialId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_материала"].Value);
                string materialName = dataGridView.SelectedRows[0].Cells["наименование"].Value.ToString();

                MaterialSuppliersForm form = new MaterialSuppliersForm(materialId, materialName);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите материал для просмотра поставщиков", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}