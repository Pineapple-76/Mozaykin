using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using MosaicManagementSystem.Data;

namespace MosaicManagementSystem.Forms
{
    public partial class PartnerEditForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? partnerId;

        public PartnerEditForm(int? id = null)
        {
            partnerId = id;
            InitializeComponent();

            if (partnerId.HasValue)
            {
                this.Text = "Редактирование партнёра";
                LoadPartnerData();
            }
            else
            {
                this.Text = "Добавление партнёра";
            }
        }

        private void LoadPartnerData()
        {
            try
            {
                string query = "SELECT * FROM Партнеры WHERE id_партнера = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", partnerId.Value) };

                DataTable dt = db.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtCompanyName.Text = row["название_компании"]?.ToString() ?? "";
                    txtCompanyType.Text = row["тип_компании"]?.ToString() ?? "";
                    txtAddress.Text = row["юридический_адрес"]?.ToString() ?? "";
                    txtINN.Text = row["инн"]?.ToString() ?? "";
                    txtDirector.Text = row["фио_директора"]?.ToString() ?? ""; // Это поле есть
                    txtPhone.Text = row["телефон"]?.ToString() ?? "";
                    txtEmail.Text = row["email"]?.ToString() ?? "";

                    if (row["рейтинг"] != DBNull.Value)
                        txtRating.Text = Convert.ToDecimal(row["рейтинг"]).ToString("0.00");
                    else
                        txtRating.Text = "0.00";

                    if (row["объем_продаж"] != DBNull.Value)
                        txtSalesVolume.Text = Convert.ToDecimal(row["объем_продаж"]).ToString("0.00");
                    else
                        txtSalesVolume.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SavePartner()
        {
            if (!ValidateData()) return;

            try
            {
                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@CompanyName", txtCompanyName.Text.Trim()));
                parameters.Add(new SqlParameter("@CompanyType", txtCompanyType.Text.Trim()));
                parameters.Add(new SqlParameter("@Address", txtAddress.Text.Trim()));
                parameters.Add(new SqlParameter("@INN", txtINN.Text.Trim()));
                parameters.Add(new SqlParameter("@Director", txtDirector.Text.Trim()));

                

                // Обработка email (может быть NULL)
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                    parameters.Add(new SqlParameter("@Email", DBNull.Value));
                else
                    parameters.Add(new SqlParameter("@Email", txtEmail.Text.Trim()));

                // Безопасное преобразование числовых полей
                decimal rating = decimal.TryParse(txtRating.Text.Replace(",", "."), out var r) ? r : 0.00m;
                decimal salesVolume = decimal.TryParse(txtSalesVolume.Text.Replace(",", "."), out var s) ? s : 0.00m;

                parameters.Add(new SqlParameter("@Rating", rating));
                parameters.Add(new SqlParameter("@SalesVolume", salesVolume));

                if (partnerId.HasValue)
                {
                    query = @"UPDATE Партнеры SET 
                             название_компании = @CompanyName,
                             тип_компании = @CompanyType,
                             юридический_адрес = @Address,
                             инн = @INN,
                             фио_директора = @Director,
                             телефон = @Phone,
                             email = @Email,
                             рейтинг = @Rating,
                             объем_продаж = @SalesVolume
                             WHERE id_партнера = @Id";
                    parameters.Add(new SqlParameter("@Id", partnerId.Value));
                }
                else
                {
                    query = @"INSERT INTO Партнеры 
                             (название_компании, тип_компании, юридический_адрес, инн, 
                              фио_директора, контактное_лицо, телефон, email, рейтинг, объем_продаж)
                             VALUES (@CompanyName, @CompanyType, @Address, @INN, 
                                     @Director, @Phone, @Email, @Rating, @SalesVolume)";
                }

                int result = db.ExecuteNonQuery(query, parameters.ToArray());
                if (result > 0)
                {
                    MessageBox.Show("Данные сохранены успешно", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Не удалось сохранить данные", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Введите название компании", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCompanyType.Text))
            {
                MessageBox.Show("Введите тип компании", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyType.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Введите юридический адрес", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtINN.Text) || txtINN.Text.Length != 12 || !txtINN.Text.All(char.IsDigit))
            {
                MessageBox.Show("ИНН должен содержать 12 цифр", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtINN.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDirector.Text))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDirector.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SavePartner();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        #region Test Methods
        public void Test_SetCompanyName(string value) => txtCompanyName.Text = value;
        public void Test_SetCompanyType(string value) => txtCompanyType.Text = value;
        public void Test_SetAddress(string value) => txtAddress.Text = value;
        public void Test_SetINN(string value) => txtINN.Text = value;
        public void Test_SetDirector(string value) => txtDirector.Text = value;
        public void Test_SetPhone(string value) => txtPhone.Text = value;
        public void Test_SetEmail(string value) => txtEmail.Text = value;
        public bool Test_ValidateData() => ValidateData();
        #endregion

    }
}
