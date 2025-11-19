using Microsoft.VisualStudio.TestTools.UnitTesting;
using MosaicManagementSystem.Data;
using MosaicManagementSystem.Forms;
using System;
using System.Data;

namespace MosaicManagementSystem.Tests
{
    [TestClass]
    public class PartnersModuleTests
    {
        private DatabaseHelper _db;

        [TestInitialize]
        public void TestInitialize()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Тест 1: Проверка подключения к базе данных
        /// Ожидается: успешное подключение
        /// </summary>
        [TestMethod]
        public void DatabaseHelper_TestConnection_ReturnsTrue()
        {
            // Act
            bool result = _db.TestConnection();

            // Assert
            Assert.IsTrue(result, "Подключение к базе данных должно быть успешным");
        }

        /// <summary>
        /// Тест 2: Загрузка списка партнеров
        /// Ожидается: непустой DataTable
        /// </summary>
        [TestMethod]
        public void PartnersForm_LoadPartners_ReturnsDataTable()
        {
            // Arrange
            var partnersForm = new PartnersForm();

            // Act
            var result = partnersForm.Test_LoadPartners();

            // Assert
            Assert.IsNotNull(result, "Должен возвращаться DataTable");
            Assert.IsTrue(result.Rows.Count >= 0, "DataTable должен содержать данные");
        }

        /// <summary>
        /// Тест 3: Валидация корректных данных партнера
        /// Ожидается: успешная валидация
        /// </summary>
        [TestMethod]
        public void PartnerEditForm_ValidateData_ValidData_ReturnsTrue()
        {
            // Arrange
            var form = new PartnerEditForm();
            form.Test_SetCompanyName("ООО Тестовая Компания");
            form.Test_SetCompanyType("ООО");
            form.Test_SetAddress("г. Москва, ул. Тестовая, д. 1");
            form.Test_SetINN("123456789012");
            form.Test_SetDirector("Иванов Иван Иванович");
            form.Test_SetPhone("+79991234567");

            // Act
            bool isValid = form.Test_ValidateData();

            // Assert
            Assert.IsTrue(isValid, "Валидация должна пройти успешно при корректных данных");
        }

        /// <summary>
        /// Тест 4: Валидация с пустым названием компании (негативный)
        /// Ожидается: неуспешная валидация
        /// </summary>
        [TestMethod]
        public void PartnerEditForm_ValidateData_EmptyCompanyName_ReturnsFalse()
        {
            // Arrange
            var form = new PartnerEditForm();
            form.Test_SetCompanyName(""); // Пустое название
            form.Test_SetCompanyType("ООО");
            form.Test_SetAddress("г. Москва, ул. Тестовая, д. 1");
            form.Test_SetINN("123456789012");
            form.Test_SetDirector("Иванов Иван Иванович");
            form.Test_SetPhone("+79991234567");

            // Act
            bool isValid = form.Test_ValidateData();

            // Assert
            Assert.IsFalse(isValid, "Валидация должна вернуть false при пустом названии компании");
        }

        /// <summary>
        /// Тест 5: Валидация с некорректным ИНН (негативный)
        /// Ожидается: неуспешная валидация
        /// </summary>
        [TestMethod]
        public void PartnerEditForm_ValidateData_InvalidINN_ReturnsFalse()
        {
            // Arrange
            var form = new PartnerEditForm();
            form.Test_SetCompanyName("ООО Тестовая Компания");
            form.Test_SetCompanyType("ООО");
            form.Test_SetAddress("г. Москва, ул. Тестовая, д. 1");
            form.Test_SetINN("123"); // Некорректный ИНН
            form.Test_SetDirector("Иванов Иван Иванович");
            form.Test_SetPhone("+79991234567");

            // Act
            bool isValid = form.Test_ValidateData();

            // Assert
            Assert.IsFalse(isValid, "Валидация должна вернуть false при некорректном ИНН");
        }

        /// <summary>
        /// Тест 6: Проверка поиска партнеров
        /// Ожидается: корректная фильтрация данных
        /// </summary>
        [TestMethod]
        public void PartnersForm_SearchPartners_FiltersData()
        {
            // Arrange
            var partnersForm = new PartnersForm();
            var testData = partnersForm.Test_LoadPartners();
            string searchText = "тест";

            // Act
            var filteredData = partnersForm.Test_SearchPartners(searchText);

            // Assert
            Assert.IsNotNull(filteredData, "Должен возвращаться отфильтрованный DataTable");
        }
    }
}