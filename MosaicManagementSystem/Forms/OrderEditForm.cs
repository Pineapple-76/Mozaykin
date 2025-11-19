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
    public partial class OrderEditForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? orderId;

        public OrderEditForm(int? id = null)
        {
            orderId = id;
            InitializeComponent();
            LoadPartners();
            LoadManagers();

            if (orderId.HasValue)
            {
                this.Text = "Редактирование заявки";
                LoadOrderData();
            }
            else
            {
                this.Text = "Новая заявка";
                txtOrderNumber.Text = GenerateOrderNumber();
            }
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMdd-HHmmss}";
        }

        private void LoadPartners()
        {
            try
            {
                string query = "SELECT id_партнера, название_компании FROM Партнеры ORDER BY название_компании";
                DataTable dt = db.ExecuteQuery(query);

                cmbPartner.DataSource = dt;
                cmbPartner.DisplayMember = "название_компании";
                cmbPartner.ValueMember = "id_партнера";
                cmbPartner.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнёров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadManagers()
        {
            try
            {
                string query = "SELECT id_сотрудника, фио FROM Сотрудники WHERE должность LIKE '%менеджер%' ORDER BY фио";
                DataTable dt = db.ExecuteQuery(query);

                cmbManager.DataSource = dt;
                cmbManager.DisplayMember = "фио";
                cmbManager.ValueMember = "id_сотрудника";
                if (dt.Rows.Count > 0)
                    cmbManager.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки менеджеров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderData()
        {
            // Заглушка для загрузки данных заявки
        }

        private void SaveOrder()
        {
            if (!ValidateData()) return;

            try
            {
                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@OrderNumber", txtOrderNumber.Text));
                parameters.Add(new SqlParameter("@PartnerId", cmbPartner.SelectedValue));
                parameters.Add(new SqlParameter("@ManagerId", cmbManager.SelectedValue));
                parameters.Add(new SqlParameter("@Status", cmbStatus.SelectedItem.ToString()));
                parameters.Add(new SqlParameter("@Discount", numDiscount.Value));

                if (orderId.HasValue)
                {
                    query = @"UPDATE Заявки SET 
                             номер_заявки = @OrderNumber,
                             id_партнера = @PartnerId,
                             id_менеджера = @ManagerId,
                             статус = @Status,
                             скидка = @Discount
                             WHERE id_заявки = @Id";
                    parameters.Add(new SqlParameter("@Id", orderId.Value));
                }
                else
                {
                    query = @"INSERT INTO Заявки 
                             (номер_заявки, id_партнера, id_менеджера, статус, скидка)
                             VALUES (@OrderNumber, @PartnerId, @ManagerId, @Status, @Discount)";
                }

                if (db.ExecuteNonQuery(query, parameters.ToArray()) > 0)
                {
                    MessageBox.Show("Заявка сохранена успешно", "Успех",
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
            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Введите номер заявки", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbPartner.SelectedValue == null)
            {
                MessageBox.Show("Выберите партнёра", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbManager.SelectedValue == null)
            {
                MessageBox.Show("Выберите менеджера", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveOrder();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}