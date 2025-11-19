using MosaicManagementSystem.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MosaicManagementSystem.Forms
{
    public partial class MaterialEditForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? materialId;

        public MaterialEditForm(int? id = null)
        {
            materialId = id;
            InitializeComponent();
            LoadSuppliers();

            if (materialId.HasValue)
            {
                this.Text = "Редактирование материала";
                LoadMaterialData();
            }
            else
            {
                this.Text = "Добавление материала";
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                string query = "SELECT id_поставщика, название_компании FROM Поставщики ORDER BY название_компании";
                DataTable dt = db.ExecuteQuery(query);

                cmbSupplier.DataSource = dt;
                cmbSupplier.DisplayMember = "название_компании";
                cmbSupplier.ValueMember = "id_поставщика";
                cmbSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterialData()
        {
            try
            {
                string query = "SELECT * FROM Материалы WHERE id_материала = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", materialId.Value) };

                DataTable dt = db.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtName.Text = row["наименование"].ToString();
                    txtType.Text = row["тип_материала"].ToString();
                    numPackQuantity.Value = Convert.ToDecimal(row["количество_в_упаковке"]);
                    txtUnit.Text = row["единица_измерения"].ToString();
                    numPrice.Value = Convert.ToDecimal(row["цена_за_единицу"]);
                    numStockQuantity.Value = Convert.ToDecimal(row["количество_на_складе"]);
                    numMinQuantity.Value = Convert.ToDecimal(row["минимальное_количество"]);

                    if (row["id_поставщика"] != DBNull.Value)
                        cmbSupplier.SelectedValue = Convert.ToInt32(row["id_поставщика"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveMaterial()
        {
            if (!ValidateData()) return;

            try
            {
                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter("@Name", txtName.Text));
                parameters.Add(new SqlParameter("@Type", txtType.Text));
                parameters.Add(new SqlParameter("@PackQuantity", (int)numPackQuantity.Value));
                parameters.Add(new SqlParameter("@Unit", txtUnit.Text));
                parameters.Add(new SqlParameter("@Price", numPrice.Value));
                parameters.Add(new SqlParameter("@StockQuantity", (int)numStockQuantity.Value));
                parameters.Add(new SqlParameter("@MinQuantity", (int)numMinQuantity.Value));

                if (cmbSupplier.SelectedValue != null)
                    parameters.Add(new SqlParameter("@SupplierId", cmbSupplier.SelectedValue));
                else
                    parameters.Add(new SqlParameter("@SupplierId", DBNull.Value));

                if (materialId.HasValue)
                {
                    query = @"UPDATE Материалы SET 
                             наименование = @Name,
                             тип_материала = @Type,
                             количество_в_упаковке = @PackQuantity,
                             единица_измерения = @Unit,
                             цена_за_единицу = @Price,
                             количество_на_складе = @StockQuantity,
                             минимальное_количество = @MinQuantity,
                             id_поставщика = @SupplierId
                             WHERE id_материала = @Id";
                    parameters.Add(new SqlParameter("@Id", materialId.Value));
                }
                else
                {
                    query = @"INSERT INTO Материалы 
                             (наименование, тип_материала, количество_в_упаковке, единица_измерения,
                              цена_за_единицу, количество_на_складе, минимальное_количество, id_поставщика)
                             VALUES (@Name, @Type, @PackQuantity, @Unit, @Price, @StockQuantity, @MinQuantity, @SupplierId)";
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
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование материала", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtType.Text))
            {
                MessageBox.Show("Введите тип материала", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numPackQuantity.Value <= 0)
            {
                MessageBox.Show("Количество в упаковке должно быть больше 0", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveMaterial();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}