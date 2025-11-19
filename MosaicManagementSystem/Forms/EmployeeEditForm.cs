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
    public partial class EmployeeEditForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? employeeId;

        public EmployeeEditForm(int? id = null)
        {
            employeeId = id;
            InitializeComponent();

            if (employeeId.HasValue)
            {
                this.Text = "Редактирование сотрудника";
                LoadEmployeeData();
            }
            else
            {
                this.Text = "Добавление сотрудника";
            }
        }

        private void LoadEmployeeData()
        {
            try
            {
                string query = "SELECT * FROM Сотрудники WHERE id_сотрудника = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", employeeId.Value) };

                DataTable dt = db.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtFullName.Text = row["фио"].ToString();
                    txtPosition.Text = row["должность"].ToString();
                    txtPhone.Text = row["телефон"].ToString();
                    txtEmail.Text = row["email"].ToString();
                    if (row["дата_приема"] != DBNull.Value)
                        dtpHireDate.Value = Convert.ToDateTime(row["дата_приема"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveEmployee()
        {
            if (!ValidateData()) return;

            try
            {
                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@FullName", txtFullName.Text));
                parameters.Add(new SqlParameter("@Position", txtPosition.Text));

                if (string.IsNullOrEmpty(txtPhone.Text))
                    parameters.Add(new SqlParameter("@Phone", DBNull.Value));
                else
                    parameters.Add(new SqlParameter("@Phone", txtPhone.Text));

                if (string.IsNullOrEmpty(txtEmail.Text))
                    parameters.Add(new SqlParameter("@Email", DBNull.Value));
                else
                    parameters.Add(new SqlParameter("@Email", txtEmail.Text));

                if (dtpHireDate.Checked)
                    parameters.Add(new SqlParameter("@HireDate", dtpHireDate.Value));
                else
                    parameters.Add(new SqlParameter("@HireDate", DBNull.Value));

                if (employeeId.HasValue)
                {
                    query = @"UPDATE Сотрудники SET 
                             фио = @FullName,
                             должность = @Position,
                             телефон = @Phone,
                             email = @Email,
                             дата_приема = @HireDate
                             WHERE id_сотрудника = @Id";
                    parameters.Add(new SqlParameter("@Id", employeeId.Value));
                }
                else
                {
                    query = @"INSERT INTO Сотрудники 
                             (фио, должность, телефон, email, дата_приема)
                             VALUES (@FullName, @Position, @Phone, @Email, @HireDate)";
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
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО сотрудника", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("Введите должность сотрудника", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveEmployee();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}