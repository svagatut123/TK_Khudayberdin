using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Zakon_Oma_vr3
{
    /// <summary>
    /// MainWindow.xaml - главное окно приложения калькулятора закона Ома
    /// Вариант 3: Динамическое изменение полей ввода в зависимости от выбранной величины
    /// </summary>
    public partial class MainWindow : Window
    {
        // Константы для единиц измерения
        private const string UnitVoltage = "В";
        private const string UnitCurrent = "А";
        private const string UnitResistance = "Ом";

        public MainWindow()
        {
            InitializeComponent();
            // Инициализация начального состояния интерфейса
            InitializeLabels();
        }

        /// <summary>
        /// Инициализация начальных подписей полей
        /// </summary>
        private void InitializeLabels()
        {
            LabelField1.Text = "Напряжение (Вольт):";
            LabelField2.Text = "Сопротивление (Ом):";
            LabelResult.Text = "Сила тока =";
        }

        /// <summary>
        /// Обработчик выбора радио-кнопки "Сила тока"
        /// </summary>
        private void RadioButton_Current_Checked(object sender, RoutedEventArgs e)
        {
            LabelField1.Text = "Напряжение (Вольт):";
            LabelField2.Text = "Сопротивление (Ом):";
            LabelResult.Text = "Сила тока =";
            ClearFields();
        }

        /// <summary>
        /// Обработчик выбора радио-кнопки "Напряжение"
        /// </summary>
        private void RadioButton_Voltage_Checked(object sender, RoutedEventArgs e)
        {
            LabelField1.Text = "Сила тока (А):";
            LabelField2.Text = "Сопротивление (Ом):";
            LabelResult.Text = "Напряжение =";
            ClearFields();
        }

        /// <summary>
        /// Обработчик выбора радио-кнопки "Сопротивление"
        /// </summary>
        private void RadioButton_Resistance_Checked(object sender, RoutedEventArgs e)
        {
            LabelField1.Text = "Напряжение (Вольт):";
            LabelField2.Text = "Сила тока (А):";
            LabelResult.Text = "Сопротивление =";
            ClearFields();
        }

        /// <summary>
        /// Обработчик кнопки "Вычислить"
        /// Реализует расчет по закону Ома: V = I × R
        /// </summary>
        private void ButtonCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация входных данных
                if (!ValidateInputs(out double value1, out double value2))
                    return;

                double result = 0;
                string resultUnit = "";

                // Расчет в зависимости от выбранной радио-кнопки
                if (RadioButtonCurrent.IsChecked == true)
                {
                    // I = V / R
                    if (value2 == 0)
                    {
                        MessageBox.Show("Сопротивление не может быть равно нулю!",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    result = value1 / value2;
                    resultUnit = UnitCurrent;
                }
                else if (RadioButtonVoltage.IsChecked == true)
                {
                    // V = I × R
                    result = value1 * value2;
                    resultUnit = UnitVoltage;
                }
                else if (RadioButtonResistance.IsChecked == true)
                {
                    // R = V / I
                    if (value2 == 0)
                    {
                        MessageBox.Show("Сила тока не может быть равна нулю!",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    result = value1 / value2;
                    resultUnit = UnitResistance;
                }

                // Отображение результата
                TextBlockResult.Text = $"{result:F2} {resultUnit}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Валидация входных данных
        /// </summary>
        private bool ValidateInputs(out double value1, out double value2)
        {
            value1 = 0;
            value2 = 0;

            if (string.IsNullOrWhiteSpace(TextBoxField1.Text) ||
                string.IsNullOrWhiteSpace(TextBoxField2.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!double.TryParse(TextBoxField1.Text, out value1) ||
                !double.TryParse(TextBoxField2.Text, out value2))
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (value1 < 0 || value2 < 0)
            {
                MessageBox.Show("Значения не могут быть отрицательными!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Очистка полей ввода и результата
        /// </summary>
        private void ClearFields()
        {
            TextBoxField1.Clear();
            TextBoxField2.Clear();
            TextBlockResult.Text = "";
        }

        /// <summary>
        /// Обработка ввода только числовых значений и точки
        /// </summary>
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры, точку и минус
            Regex regex = new Regex("[^0-9.-]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}