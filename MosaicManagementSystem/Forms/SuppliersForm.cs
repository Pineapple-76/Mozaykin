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

namespace MosaicManagementSystem.Forms
{
    public partial class SuppliersForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private DataTable suppliersData = new DataTable();

        public SuppliersForm()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                string query = @"SELECT id_поставщика, название_компании, тип_поставщика, 
                                        инн, контактное_лицо, телефон, email, рейтинг
                                 FROM Поставщики 
                                 ORDER BY название_компании";

                suppliersData = db.ExecuteQuery(query);
                dataGridView.DataSource = suppliersData;
                FormatDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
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
                dataGridView.Columns["тип_поставщика"].HeaderText = "Тип поставщика";
                dataGridView.Columns["инн"].HeaderText = "ИНН";
                dataGridView.Columns["контактное_лицо"].HeaderText = "Контактное лицо";
                dataGridView.Columns["телефон"].HeaderText = "Телефон";
                dataGridView.Columns["email"].HeaderText = "Email";
                dataGridView.Columns["рейтинг"].HeaderText = "Рейтинг";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SupplierEditForm form = new SupplierEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadSuppliers();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int supplierId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_поставщика"].Value);
                SupplierEditForm form = new SupplierEditForm(supplierId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadSuppliers();
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для редактирования", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                suppliersData.DefaultView.RowFilter =
                    $"название_компании LIKE '%{searchText}%' OR контактное_лицо LIKE '%{searchText}%'";
            }
            else
            {
                suppliersData.DefaultView.RowFilter = "";
            }
        }

        
    }
}