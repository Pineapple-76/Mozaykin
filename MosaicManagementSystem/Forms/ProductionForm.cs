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
    public partial class ProductionForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public ProductionForm()
        {
            InitializeComponent();
            LoadProductionTasks();
        }

        private void LoadProductionTasks()
        {
            try
            {
                string query = @"SELECT з.id_задания, з.номер_задания, п.наименование as продукция,
                                        с.фио as мастер, з.дата_создания, з.статус,
                                        з.дата_начала, з.дата_завершения, з.приоритет
                                 FROM Производственные_задания з
                                 JOIN Продукция п ON з.id_продукции = п.id_продукции
                                 JOIN Сотрудники с ON з.id_мастера = с.id_сотрудника
                                 ORDER BY з.дата_создания DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridView.DataSource = dt;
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
                dataGridView.Columns["id_задания"].HeaderText = "ID";
                dataGridView.Columns["номер_задания"].HeaderText = "Номер задания";
                dataGridView.Columns["продукция"].HeaderText = "Продукция";
                dataGridView.Columns["мастер"].HeaderText = "Мастер";
                dataGridView.Columns["дата_создания"].HeaderText = "Дата создания";
                dataGridView.Columns["статус"].HeaderText = "Статус";
                dataGridView.Columns["дата_начала"].HeaderText = "Дата начала";
                dataGridView.Columns["дата_завершения"].HeaderText = "Дата завершения";
                dataGridView.Columns["приоритет"].HeaderText = "Приоритет";
            }
        }

        private void btnCreateTask_Click(object sender, EventArgs e)
        {
            ProductionTaskForm form = new ProductionTaskForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProductionTasks();
            }
        }

        private void btnStartTask_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int taskId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_задания"].Value);
                StartProductionTask(taskId);
            }
            else
            {
                MessageBox.Show("Выберите задание для запуска", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void StartProductionTask(int taskId)
        {
            try
            {
                string query = "UPDATE Производственные_задания SET статус = 'в работе', дата_начала = GETDATE() WHERE id_задания = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", taskId) };

                if (db.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Производственное задание запущено", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductionTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска задания: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int taskId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_задания"].Value);
                CompleteProductionTask(taskId);
            }
            else
            {
                MessageBox.Show("Выберите задание для завершения", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CompleteProductionTask(int taskId)
        {
            try
            {
                string query = "UPDATE Производственные_задания SET статус = 'завершено', дата_завершения = GETDATE() WHERE id_задания = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", taskId) };

                if (db.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Производственное задание завершено", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductionTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка завершения задания: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProductionTasks();
        }
    }
}