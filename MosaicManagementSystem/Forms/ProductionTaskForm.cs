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
    public partial class ProductionTaskForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? taskId;

        public ProductionTaskForm(int? id = null)
        {
            taskId = id;
            InitializeComponent();
            LoadProducts();
            LoadMasters();
            LoadOrders();

            if (taskId.HasValue)
            {
                this.Text = "Редактирование задания";
                LoadTaskData();
            }
            else
            {
                this.Text = "Создание задания";
                txtTaskNumber.Text = GenerateTaskNumber();
                cmbStatus.SelectedIndex = 0;
                cmbPriority.SelectedIndex = 1; // Средний
            }
        }

        private string GenerateTaskNumber()
        {
            return $"TASK-{DateTime.Now:yyyyMMdd-HHmmss}";
        }

        private void LoadProducts()
        {
            try
            {
                string query = "SELECT id_продукции, наименование FROM Продукция WHERE активен = 1 ORDER BY наименование";
                DataTable dt = db.ExecuteQuery(query);

                cmbProduct.DataSource = dt;
                cmbProduct.DisplayMember = "наименование";
                cmbProduct.ValueMember = "id_продукции";
                cmbProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMasters()
        {
            try
            {
                string query = "SELECT id_сотрудника, фио FROM Сотрудники WHERE должность LIKE '%мастер%' OR должность LIKE '%производ%' ORDER BY фио";
                DataTable dt = db.ExecuteQuery(query);

                cmbMaster.DataSource = dt;
                cmbMaster.DisplayMember = "фио";
                cmbMaster.ValueMember = "id_сотрудника";
                if (dt.Rows.Count > 0)
                    cmbMaster.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки мастеров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrders()
        {
            try
            {
                string query = @"SELECT z.id_заявки, z.номер_заявки, p.название_компании 
                                 FROM Заявки z
                                 JOIN Партнеры p ON z.id_партнера = p.id_партнера
                                 WHERE z.статус NOT IN ('отменена', 'завершена')
                                 ORDER BY z.дата_заявки DESC";
                DataTable dt = db.ExecuteQuery(query);

                cmbOrder.DataSource = dt;
                cmbOrder.DisplayMember = "номер_заявки";
                cmbOrder.ValueMember = "id_заявки";
                cmbOrder.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTaskData()
        {
            // Заглушка для загрузки данных задания
        }

        private void SaveTask()
        {
            if (!ValidateData()) return;

            try
            {
                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@TaskNumber", txtTaskNumber.Text));
                parameters.Add(new SqlParameter("@OrderId", cmbOrder.SelectedValue));
                parameters.Add(new SqlParameter("@ProductId", cmbProduct.SelectedValue));
                parameters.Add(new SqlParameter("@MasterId", cmbMaster.SelectedValue));
                parameters.Add(new SqlParameter("@Status", cmbStatus.SelectedItem.ToString()));
                parameters.Add(new SqlParameter("@Priority", cmbPriority.SelectedItem.ToString()));

                if (dtpStartDate.Checked)
                    parameters.Add(new SqlParameter("@StartDate", dtpStartDate.Value));
                else
                    parameters.Add(new SqlParameter("@StartDate", DBNull.Value));

                if (dtpEndDate.Checked)
                    parameters.Add(new SqlParameter("@EndDate", dtpEndDate.Value));
                else
                    parameters.Add(new SqlParameter("@EndDate", DBNull.Value));

                if (taskId.HasValue)
                {
                    query = @"UPDATE Производственные_задания SET 
                             номер_задания = @TaskNumber,
                             id_заявки = @OrderId,
                             id_продукции = @ProductId,
                             id_мастера = @MasterId,
                             статус = @Status,
                             приоритет = @Priority,
                             дата_начала = @StartDate,
                             дата_завершения = @EndDate
                             WHERE id_задания = @Id";
                    parameters.Add(new SqlParameter("@Id", taskId.Value));
                }
                else
                {
                    query = @"INSERT INTO Производственные_задания 
                             (номер_задания, id_заявки, id_продукции, id_мастера, статус, приоритет, дата_начала, дата_завершения)
                             VALUES (@TaskNumber, @OrderId, @ProductId, @MasterId, @Status, @Priority, @StartDate, @EndDate)";
                }

                if (db.ExecuteNonQuery(query, parameters.ToArray()) > 0)
                {
                    MessageBox.Show("Производственное задание сохранено успешно", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtTaskNumber.Text))
            {
                MessageBox.Show("Введите номер задания", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbOrder.SelectedValue == null)
            {
                MessageBox.Show("Выберите заявку", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Выберите продукцию", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbMaster.SelectedValue == null)
            {
                MessageBox.Show("Выберите мастера", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveTask();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}