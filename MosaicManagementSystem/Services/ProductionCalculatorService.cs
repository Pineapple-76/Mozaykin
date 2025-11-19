using System;

namespace MosaicManagementSystem.Services
{
    public static class ProductionCalculatorService
    {
        /// <summary>
        /// Расчет количества продукции из сырья
        /// </summary>
        /// <param name="productTypeId">ID типа продукции</param>
        /// <param name="materialTypeId">ID типа материала</param>
        /// <param name="rawMaterialAmount">Количество сырья</param>
        /// <param name="param1">Параметр продукции 1 (вещественный, положительный)</param>
        /// <param name="param2">Параметр продукции 2 (вещественный, положительный)</param>
        /// <param name="productTypeCoefficient">Коэффициент типа продукции</param>
        /// <param name="materialLossPercentage">Процент потерь сырья</param>
        /// <returns>Количество продукции или -1 при ошибке</returns>
        public static int CalculateProductQuantity(int productTypeId, int materialTypeId,
                                                 int rawMaterialAmount, double param1,
                                                 double param2, double productTypeCoefficient,
                                                 double materialLossPercentage)
        {
            try
            {
                // Проверка входных параметров
                if (productTypeId <= 0 || materialTypeId <= 0 || rawMaterialAmount <= 0)
                    return -1;

                if (param1 <= 0 || param2 <= 0 || productTypeCoefficient <= 0 || materialLossPercentage < 0)
                    return -1;

                // Расчет количества сырья на одну единицу продукции
                double materialPerUnit = param1 * param2 * productTypeCoefficient;

                // Учет потерь сырья
                double totalMaterialNeeded = materialPerUnit * (1 + materialLossPercentage / 100.0);

                // Проверка деления на ноль
                if (totalMaterialNeeded <= 0)
                    return -1;

                // Расчет количества продукции (целое число)
                int productQuantity = (int)(rawMaterialAmount / totalMaterialNeeded);

                return productQuantity > 0 ? productQuantity : 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// Перегруженный метод с получением коэффициентов из базы данных
        /// </summary>
        public static int CalculateProductQuantity(int productTypeId, int materialTypeId,
                                                 int rawMaterialAmount, double param1,
                                                 double param2)
        {
            // Здесь можно получить коэффициенты из базы данных
            // Для примера используем фиксированные значения
            double productTypeCoefficient = GetProductTypeCoefficient(productTypeId);
            double materialLossPercentage = GetMaterialLossPercentage(materialTypeId);

            return CalculateProductQuantity(productTypeId, materialTypeId, rawMaterialAmount,
                                          param1, param2, productTypeCoefficient, materialLossPercentage);
        }

        private static double GetProductTypeCoefficient(int productTypeId)
        {
            // В реальной системе здесь запрос к БД
            // Пока используем фиксированные значения
            return productTypeId switch
            {
                1 => 1.2,  // плитка
                2 => 1.5,  // мозаика  
                3 => 1.1,  // бордюр
                _ => 1.0
            };
        }

        private static double GetMaterialLossPercentage(int materialTypeId)
        {
            // В реальной системе здесь запрос к БД
            // Пока используем фиксированные значения
            return materialTypeId switch
            {
                1 => 5.0,   // сырье
                2 => 3.0,   // краситель
                3 => 2.0,   // глазурь
                _ => 5.0
            };
        }
    }
}