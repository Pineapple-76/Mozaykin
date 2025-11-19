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
    public partial class OrdersForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private System.Windows.Forms.Timer autoCancelTimer;

        public OrdersForm()
        {
            InitializeComponent();
            LoadOrders();
            StartAutoCancelTimer();
        }

        private void StartAutoCancelTimer()
        {
            autoCancelTimer = new Timer();
            autoCancelTimer.Interval = 30000; // 30 секунд
            autoCancelTimer.Tick += (s, e) => CheckAndCancelOverdueOrders();
            autoCancelTimer.Start();
        }

        private void CheckAndCancelOverdueOrders()
        {
            try
            {
                string query = @"UPDATE Заявки 
                                SET статус = 'отменена'
                                WHERE статус = 'черновик' 
                                AND дата_заявки < DATEADD(day, -3, GETDATE())";

                int affected = db.ExecuteNonQuery(query);
                if (affected > 0)
                {
                    LoadOrders(); // Обновляем если были изменения
                    statusLabel.Text = $"Автоотмена: отменено {affected} заявок";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auto-cancel error: {ex.Message}");
            }
        }

        private void LoadOrders()
        {
            string query = @"SELECT z.id_заявки, z.номер_заявки, p.название_компании, 
                                    z.дата_заявки, z.статус, z.общая_сумма, z.скидка
                             FROM Заявки z
                             JOIN Партнеры p ON z.id_партнера = p.id_партнера
                             ORDER BY z.дата_заявки DESC";

            DataTable dt = db.ExecuteQuery(query);
            dataGridView.DataSource = dt;

            // Настройка заголовков
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["id_заявки"].HeaderText = "ID";
                dataGridView.Columns["номер_заявки"].HeaderText = "Номер заявки";
                dataGridView.Columns["название_компании"].HeaderText = "Партнёр";
                dataGridView.Columns["дата_заявки"].HeaderText = "Дата заявки";
                dataGridView.Columns["статус"].HeaderText = "Статус";
                dataGridView.Columns["общая_сумма"].HeaderText = "Сумма";
                dataGridView.Columns["скидка"].HeaderText = "Скидка";
            }
        }

        private void AddOrder()
        {
            OrderEditForm form = new OrderEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
            }
        }

        private void EditOrder()
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_заявки"].Value);
                OrderEditForm form = new OrderEditForm(orderId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для редактирования", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CancelOrder()
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_заявки"].Value);
                string orderNumber = dataGridView.SelectedRows[0].Cells["номер_заявки"].Value.ToString();

                DialogResult result = MessageBox.Show($"Отменить заявку '{orderNumber}'?", "Подтверждение",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = "UPDATE Заявки SET статус = 'отменена' WHERE id_заявки = @Id";
                    SqlParameter[] parameters = {
                        new SqlParameter("@Id", orderId)
                    };

                    if (db.ExecuteNonQuery(query, parameters) > 0)
                    {
                        MessageBox.Show("Заявка отменена", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для отмены", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddOrder();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditOrder();
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            CancelOrder();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.DataSource is DataTable data)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = $"Заявки_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    PdfExporter.ExportToPdf(data, saveDialog.FileName);
                    MessageBox.Show("Данные экспортированы в PDF", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            autoCancelTimer?.Stop();
            autoCancelTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}