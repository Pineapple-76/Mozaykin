using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using MosaicManagementSystem.Data;
using MosaicManagementSystem.Utilities;

namespace MosaicManagementSystem.Forms
{
    public partial class PartnersForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private DataTable partnersData = new DataTable();

        public PartnersForm()
        {
            InitializeComponent();
        }

        private void PartnersForm_Load(object sender, EventArgs e)
        {
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                string query = @"SELECT 
                                    id_партнера, 
                                    название_компании, 
                                    тип_компании, 
                                    инн,
                                    фио_директора,
                                    телефон, 
                                    email, 
                                    рейтинг, 
                                    объем_продаж 
                                 FROM Партнеры 
                                 ORDER BY дата_создания DESC";

                partnersData = db.ExecuteQuery(query);

                if (partnersData != null && partnersData.Rows.Count > 0)
                {
                    dataGridView.DataSource = partnersData;
                    FormatDataGrid();
                }
                else
                {
                    MessageBox.Show("Не удалось загрузить данные партнеров или данные отсутствуют", "Информация",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGrid()
        {
            try
            {
                dataGridView.BackgroundColor = Color.White;
                dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x54, 0x6F, 0x94);
                dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView.EnableHeadersVisualStyles = false;

                // Автонастройка колонок
                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка настройки таблицы: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchPartners()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchText) && partnersData != null)
                {
                    partnersData.DefaultView.RowFilter =
                        $"название_компании LIKE '%{searchText}%' OR " +
                        $"тип_компании LIKE '%{searchText}%' OR " +
                        $"инн LIKE '%{searchText}%' OR " +
                        $"фио_директора LIKE '%{searchText}%' OR " +
                        $"телефон LIKE '%{searchText}%'";
                }
                else if (partnersData != null)
                {
                    partnersData.DefaultView.RowFilter = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddPartner()
        {
            try
            {
                PartnerEditForm form = new PartnerEditForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPartners();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditPartner()
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                try
                {
                    int partnerId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_партнера"].Value);
                    PartnerEditForm form = new PartnerEditForm(partnerId);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadPartners();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка редактирования: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите партнёра для редактирования", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeletePartner()
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                try
                {
                    int partnerId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id_партнера"].Value);
                    string companyName = dataGridView.SelectedRows[0].Cells["название_компании"].Value.ToString();

                    DialogResult result = MessageBox.Show($"Удалить партнёра '{companyName}'?", "Подтверждение",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        string query = "DELETE FROM Партнеры WHERE id_партнера = @Id";
                        SqlParameter[] parameters = {
                            new SqlParameter("@Id", partnerId)
                        };

                        if (db.ExecuteNonQuery(query, parameters) > 0)
                        {
                            MessageBox.Show("Партнёр удалён", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPartners();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите партнёра для удаления", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPartners();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchPartners();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPartner();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditPartner();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeletePartner();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView.DataSource is DataTable data && data.Rows.Count > 0)
                {
                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                    saveDialog.FileName = $"Партнеры_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        PdfExporter.ExportToPdfWithCustomTitle(data, saveDialog.FileName, "Отчет по партнерам");
                    }
                }
                else
                {
                    MessageBox.Show("Нет данных для экспорта", "Информация",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #region Test Methods
        public DataTable Test_LoadPartners()
        {
            LoadPartners();
            return partnersData;
        }
        public DataTable Test_SearchPartners(string searchText)
        {
            txtSearch.Text = searchText;
            SearchPartners();
            return partnersData;
        }
        #endregion
    }
}