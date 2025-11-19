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
    public partial class SupplierEditForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? supplierId;

        public SupplierEditForm(int? id = null)
        {
            supplierId = id;
            InitializeComponent();

            if (supplierId.HasValue)
            {
                this.Text = "Редактирование поставщика";
                LoadSupplierData();
            }
            else
            {
                this.Text = "Добавление поставщика";
            }
        }

        private void LoadSupplierData()
        {
            try
            {
                string query = "SELECT * FROM Поставщики WHERE id_поставщика = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", supplierId.Value) };

                DataTable dt = db.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtCompanyName.Text = row["название_компании"].ToString();
                    txtSupplierType.Text = row["тип_поставщика"].ToString();
                    txtINN.Text = row["инн"].ToString();
                    txtContactPerson.Text = row["контактное_лицо"].ToString();
                    txtPhone.Text = row["телефон"].ToString();
                    txtEmail.Text = row["email"].ToString();
                    txtRating.Text = row["рейтинг"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveSupplier()
        {
            if (!ValidateData()) return;

            try
            {
                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@CompanyName", txtCompanyName.Text));
                parameters.Add(new SqlParameter("@SupplierType", txtSupplierType.Text));
                parameters.Add(new SqlParameter("@INN", txtINN.Text));

                if (string.IsNullOrEmpty(txtContactPerson.Text))
                    parameters.Add(new SqlParameter("@ContactPerson", DBNull.Value));
                else
                    parameters.Add(new SqlParameter("@ContactPerson", txtContactPerson.Text));

                parameters.Add(new SqlParameter("@Phone", txtPhone.Text));

                if (string.IsNullOrEmpty(txtEmail.Text))
                    parameters.Add(new SqlParameter("@Email", DBNull.Value));
                else
                    parameters.Add(new SqlParameter("@Email", txtEmail.Text));

                if (string.IsNullOrEmpty(txtRating.Text))
                    parameters.Add(new SqlParameter("@Rating", "Новый"));
                else
                    parameters.Add(new SqlParameter("@Rating", txtRating.Text));

                if (supplierId.HasValue)
                {
                    query = @"UPDATE Поставщики SET 
                             название_компании = @CompanyName,
                             тип_поставщика = @SupplierType,
                             инн = @INN,
                             контактное_лицо = @ContactPerson,
                             телефон = @Phone,
                             email = @Email,
                             рейтинг = @Rating
                             WHERE id_поставщика = @Id";
                    parameters.Add(new SqlParameter("@Id", supplierId.Value));
                }
                else
                {
                    query = @"INSERT INTO Поставщики 
                             (название_компании, тип_поставщика, инн, контактное_лицо, телефон, email, рейтинг)
                             VALUES (@CompanyName, @SupplierType, @INN, @ContactPerson, @Phone, @Email, @Rating)";
                }

                if (db.ExecuteNonQuery(query, parameters.ToArray()) > 0)
                {
                    MessageBox.Show("Данные сохранены успешно", "Успех",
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
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Введите название компании", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSupplierType.Text))
            {
                MessageBox.Show("Введите тип поставщика", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtINN.Text) || txtINN.Text.Length != 12 || !txtINN.Text.All(char.IsDigit))
            {
                MessageBox.Show("ИНН должен содержать 12 цифр", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveSupplier();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}