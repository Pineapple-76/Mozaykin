using System;
using System.Drawing;
using System.Windows.Forms;
using MosaicManagementSystem.Services;

namespace MosaicManagementSystem.Forms
{
    public partial class ProductionCalculatorForm : Form
    {
        public ProductionCalculatorForm()
        {
            InitializeComponent();
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            // Устанавливаем значения по умолчанию
            cmbProductType.SelectedIndex = 0;
            cmbMaterialType.SelectedIndex = 0;
            numRawMaterialAmount.Value = 1000;
            numWidth.Value = 10.0m;
            numHeight.Value = 10.0m;
            lblResult.Text = "Результат будет отображен здесь";
            lblResult.ForeColor = Color.Black;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем данные из полей ввода
                int productTypeId = cmbProductType.SelectedIndex + 1;
                int materialTypeId = cmbMaterialType.SelectedIndex + 1;
                int rawMaterialAmount = (int)numRawMaterialAmount.Value;
                double width = (double)numWidth.Value;
                double height = (double)numHeight.Value;

                // Получаем коэффициенты из базы данных (заглушки)
                double productTypeCoefficient = GetProductTypeCoefficient(productTypeId);
                double materialLossPercentage = GetMaterialLossPercentage(materialTypeId);

                // Вызываем метод расчета
                int result = ProductionCalculatorService.CalculateProductQuantity(
                    productTypeId, materialTypeId, rawMaterialAmount,
                    width, height, productTypeCoefficient, materialLossPercentage);

                // Выводим результат
                DisplayResult(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayResult(int result)
        {
            if (result == -1)
            {
                lblResult.Text = "Ошибка: неверные входные данные";
                lblResult.ForeColor = Color.Red;
            }
            else if (result == 0)
            {
                lblResult.Text = "Сырья недостаточно для производства даже одной единицы";
                lblResult.ForeColor = Color.Orange;
            }
            else
            {
                lblResult.Text = $"Можно произвести: {result} единиц";
                lblResult.ForeColor = Color.Green;
            }
        }

        private double GetProductTypeCoefficient(int productTypeId)
        {
            // В реальной системе - запрос к БД
            return productTypeId switch
            {
                1 => 1.2,  // Обычная плитка
                2 => 1.5,  // Мозаика
                3 => 1.1,  // Бордюр
                4 => 1.3,  // Декоративный элемент
                _ => 1.0
            };
        }

        private double GetMaterialLossPercentage(int materialTypeId)
        {
            // В реальной системе - запрос к БД
            return materialTypeId switch
            {
                1 => 5.0,  // Глина/сырье
                2 => 3.0,  // Краситель
                3 => 2.0,  // Глазурь
                4 => 4.0,  // Добавки
                _ => 5.0
            };
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SetDefaultValues();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            try
            {
                // Показываем детали расчета
                int productTypeId = cmbProductType.SelectedIndex + 1;
                int materialTypeId = cmbMaterialType.SelectedIndex + 1;
                int rawMaterialAmount = (int)numRawMaterialAmount.Value;
                double width = (double)numWidth.Value;
                double height = (double)numHeight.Value;

                double productTypeCoefficient = GetProductTypeCoefficient(productTypeId);
                double materialLossPercentage = GetMaterialLossPercentage(materialTypeId);

                double materialPerUnit = width * height * productTypeCoefficient;
                double totalMaterialNeeded = materialPerUnit * (1 + materialLossPercentage / 100.0);
                int possibleQuantity = (int)(rawMaterialAmount / totalMaterialNeeded);

                string details = $@"Детали расчета:

Размер единицы продукции: {width} × {height} = {width * height:F2} см²
Коэффициент типа продукции: {productTypeCoefficient:F2}
Расход на единицу (без потерь): {materialPerUnit:F2} г
Процент потерь: {materialLossPercentage:F1}%
Расход на единицу (с учетом потерь): {totalMaterialNeeded:F2} г
Доступное сырье: {rawMaterialAmount} г
Возможное количество: {possibleQuantity} единиц";

                MessageBox.Show(details, "Детали расчета",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}