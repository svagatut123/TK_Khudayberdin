using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Zakon_Oma_vr3.Models;

namespace Zakon_Oma_vr3.Tests
{
    /// <summary>
    /// Автоматизированные тесты, дублирующие ручные сценарии №1–№8 из шаблона.
    /// Проверка бизнес-логики и валидации входных данных.
    /// </summary>
    [TestClass]
    public class OhmsLawManualMappingTests
    {
        // ================= ТЕСТОВЫЙ ПРИМЕР №1 =================
        /// <summary>
        /// Проверка расчета силы тока (10 В / 5 Ом = 2 А)
        /// </summary>
        [TestMethod]
        [DataRow(10.0, 5.0, 2.0)]
        public void TC1_CalculateCurrent_ValidInputs_ReturnsExpected(double voltage, double resistance, double expected)
        {
            double result = OhmsLawCalculator.CalculateCurrent(voltage, resistance);
            Assert.AreEqual(expected, result, 0.01, "TC1: Расчёт силы тока не совпадает с ожидаемым");
        }

        // ================= ТЕСТОВЫЙ ПРИМЕР №2 =================
        /// <summary>
        /// Проверка расчета напряжения (3 А * 4 Ом = 12 В)
        /// </summary>
        [TestMethod]
        [DataRow(3.0, 4.0, 12.0)]
        public void TC2_CalculateVoltage_ValidInputs_ReturnsExpected(double current, double resistance, double expected)
        {
            double result = OhmsLawCalculator.CalculateVoltage(current, resistance);
            Assert.AreEqual(expected, result, 0.01, "TC2: Расчёт напряжения не совпадает с ожидаемым");
        }

        // ================= ТЕСТОВЫЙ ПРИМЕР №3 =================
        /// <summary>
        /// Проверка расчета сопротивления (20 В / 4 А = 5 Ом)
        /// </summary>
        [TestMethod]
        [DataRow(20.0, 4.0, 5.0)]
        public void TC3_CalculateResistance_ValidInputs_ReturnsExpected(double voltage, double current, double expected)
        {
            double result = OhmsLawCalculator.CalculateResistance(voltage, current);
            Assert.AreEqual(expected, result, 0.01, "TC3: Расчёт сопротивления не совпадает с ожидаемым");
        }

        

        // ================= ТЕСТОВЫЙ ПРИМЕР №5 =================
        /// <summary>
        /// Проверка обработки деления на 0 (10 В / 0 Ом)
        /// </summary>
        [TestMethod]
        public void TC5_CalculateCurrent_ZeroResistance_ThrowsException()
        {
            Assert.ThrowsException<ArgumentException>(
                () => OhmsLawCalculator.CalculateCurrent(10.0, 0.0),
                "TC5: Приложение должно выбрасывать ошибку при сопротивлении = 0");
        }

        // ================= ТЕСТОВЫЙ ПРИМЕР №6 =================
        /// <summary>
        /// Проверка обработки пустых полей ввода
        /// </summary>
        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        public void TC6_ValidateInput_EmptyFields_ReturnsFalse(string input)
        {
            bool isEmpty = InputValidator.IsEmptyOrWhitespace(input);
            Assert.IsTrue(isEmpty, "TC6: Пустое поле не было распознано как невалидное");
        }

        // ================= ТЕСТОВЫЙ ПРИМЕР №7 =================
        /// <summary>
        /// Проверка расчета с отрицательными значениями (-10 В / 5 Ом)
        /// </summary>
        [TestMethod]
        [DataRow(-10.0, 5.0)]
        [DataRow(10.0, -5.0)]
        public void TC7_CalculateCurrent_NegativeValues_ThrowsException(double voltage, double resistance)
        {
            Assert.ThrowsException<ArgumentException>(
                () => OhmsLawCalculator.CalculateCurrent(voltage, resistance),
                "TC7: Отрицательные значения должны вызывать ошибку валидации");
        }

        // ================= ТЕСТОВЫЙ ПРИМЕР №8 =================
        /// <summary>
        /// Проверка обработки нечисловых значений ("П", "Н" и т.д.)
        /// </summary>
        [TestMethod]
        [DataRow("П")]
        [DataRow("Н")]
        [DataRow("abc")]
        [DataRow("12.3.4")]
        public void TC8_ValidateInput_NonNumericStrings_ReturnsFalse(string input)
        {
            bool isNumeric = InputValidator.IsNumeric(input);
            Assert.IsFalse(isNumeric, "TC8: Нечисловое значение не должно проходить валидацию");
        }
    }
}