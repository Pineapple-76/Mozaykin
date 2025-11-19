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
    public partial class EmployeesForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private DataTable employeesData = new DataTable();

        public EmployeesForm()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                string query = @"SELECT id_сотрудника, фио, должность, телефон, email, дата_приема 
                                 FROM Сотрудники 
                                 ORDER BY фио";

                employeesData = db.ExecuteQuery(query);
                dataGridView.DataSource = employeesData;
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
                dataGridView.Columns["id_сотрудника"].HeaderText = "ID";
                dataGridView.Columns["фио"].HeaderText = "ФИО";
                dataGridView.Columns["должность"].HeaderText = "Должность";
                dataGridView.Columns["телефон"].HeaderText = "Телефон";
                dataGridView.Columns["email"].HeaderText = "Email";
                dataGridView.Columns["дата_приема"].HeaderText = "Дата приёма";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EmployeeEditForm form = new EmployeeEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int employeeId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_сотрудника"].Value);
                EmployeeEditForm form = new EmployeeEditForm(employeeId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                employeesData.DefaultView.RowFilter =
                    $"фио LIKE '%{searchText}%' OR должность LIKE '%{searchText}%'";
            }
            else
            {
                employeesData.DefaultView.RowFilter = "";
            }
        }

     
    }
}