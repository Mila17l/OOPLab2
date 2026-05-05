using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OOPLab2.Models;

namespace OOPLab2
{
    public partial class SensorForm : Form
    {
        public Sensor Sensor { get; private set; }

        // Конструктор для создания нового сенсора
        public SensorForm()
        {
            InitializeComponent();
            ComboBoxSensor.Text = ComboBoxSensor.Items[0].ToString();
            Sensor = new Sensor();
        }

        // Конструктор для редактирования существующего сенсора
        public SensorForm(Sensor sensor)
        {
            InitializeComponent();
            Sensor = sensor;
            LoadSensorData();
        }

        private void LoadSensorData()
        {
            TextBoxNameSensor.Text = Sensor.Name ?? "";
            ComboBoxSensor.Text = Sensor.SensorType ?? ComboBoxSensor.Items[0].ToString();
            TextBoxPollingFrequencySensor.Text = Sensor.PollingFrequency.ToString();
            TextBoxMinThresholdSensor.Text = Sensor.MinThreshold.ToString();
            TextBoxMaxThresholdSensor.Text = Sensor.MaxThreshold.ToString();
            TextBoxPowerConsumptionSensor.Text = Sensor.PowerConsumption.ToString();
            CheckBoxActiveSensor.Checked = Sensor.IsActive;
        }

        private void BtnSaveSensor_Click(object sender, EventArgs e)
        {
            // Заполняем данные с формы
            Sensor.Name = TextBoxNameSensor.Text;
            Sensor.SensorType = ComboBoxSensor.Text;
            Sensor.PollingFrequency = int.Parse(TextBoxPollingFrequencySensor.Text);
            Sensor.MinThreshold = decimal.Parse(TextBoxMinThresholdSensor.Text);
            Sensor.MaxThreshold = decimal.Parse(TextBoxMaxThresholdSensor.Text);
            Sensor.PowerConsumption = decimal.Parse(TextBoxPowerConsumptionSensor.Text);
            Sensor.IsActive = CheckBoxActiveSensor.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnDeleteSensor_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TextBoxPollingFrequencySensor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && e.KeyChar != 8)
                e.Handled = true;
        }

        // Общий метод для удаления незначащих нулей
        private void RemoveLeadingZeros(TextBox textBox)
        {
            if (!string.IsNullOrEmpty(textBox.Text) && textBox.Text.Length > 1)
            {
                int cursorPos = textBox.SelectionStart;
                string newText = textBox.Text.TrimStart('0');
                newText = string.IsNullOrEmpty(newText) ? "0" : newText;

                if (newText != textBox.Text)
                {
                    textBox.Text = newText;
                    textBox.SelectionStart = Math.Min(cursorPos, newText.Length);
                }
            }
        }

        // Общий метод для проверки числа в диапазоне
        private bool IsValidValue(string text, int min, int max, out int value)
        {
            return int.TryParse(text.TrimStart('0'), out value) && value >= min && value <= max;
        }

        // Общий метод для применения корректировки
        private void ApplyCorrection(TextBox textBox, int min, int max, bool isMinThreshold = false)
        {
            if (!int.TryParse(textBox.Text, out int value))
            {
                textBox.Text = min.ToString();
                return;
            }

            // Корректировка границ
            value = Math.Max(min, Math.Min(max, value));

            if (isMinThreshold)
            {
                // Корректировка относительно MaxThreshold
                if (int.TryParse(TextBoxMaxThresholdSensor.Text, out int maxValue))
                {
                    if (value >= maxValue)
                        value = Math.Max(min, maxValue - 1);
                }
                textBox.Text = value.ToString();
            }
            else
            {
                // Корректировка относительно MinThreshold
                if (int.TryParse(TextBoxMinThresholdSensor.Text, out int minValue))
                {
                    if (value <= minValue)
                        value = Math.Min(max, minValue + 1);
                }
                textBox.Text = value.ToString();
            }
        }

        // ================ MIN THRESHOLD ===============
        private void TextBoxMinThresholdSensor_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры, backspace и Enter
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true;
                return;
            }

            // Обработка Enter
            if (e.KeyChar == 13)
            {
                e.Handled = true;
                TextBoxMinThresholdSensor_Leave(sender, EventArgs.Empty);
                // Передаем фокус на следующий элемент или оставляем на этом
                ((TextBox)sender).Parent?.SelectNextControl((TextBox)sender, true, true, true, true);
                return;
            }

            if (e.KeyChar == 8) return;

            TextBox tb = (TextBox)sender;
            string newText = tb.Text.Insert(tb.SelectionStart, e.KeyChar.ToString());

            if (IsValidValue(newText, 0, 99, out int minValue))
            {
                // Проверка на MaxThreshold
                if (int.TryParse(TextBoxMaxThresholdSensor.Text.TrimStart('0'), out int maxValue) &&
                    minValue >= maxValue)
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void TextBoxMinThresholdSensor_TextChanged(object sender, EventArgs e)
        {
            RemoveLeadingZeros((TextBox)sender);

            // Проверка границ
            TextBox tb = (TextBox)sender;
            if (int.TryParse(tb.Text, out int value) && value > 99)
            {
                tb.Text = "99";
                tb.SelectionStart = tb.Text.Length;
            }
        }

        private void TextBoxMinThresholdSensor_Leave(object sender, EventArgs e)
        {
            ApplyCorrection((TextBox)sender, 0, 99, true);
        }

        // ================ MAX THRESHOLD ================
        private void TextBoxMaxThresholdSensor_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры, backspace и Enter
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true;
                return;
            }

            // Обработка Enter
            if (e.KeyChar == 13)
            {
                e.Handled = true;
                TextBoxMaxThresholdSensor_Leave(sender, EventArgs.Empty);
                // Передаем фокус на следующий элемент или оставляем на этом
                ((TextBox)sender).Parent?.SelectNextControl((TextBox)sender, true, true, true, true);
                return;
            }

            if (e.KeyChar == 8) return;

            TextBox tb = (TextBox)sender;
            string newText = tb.Text.Insert(tb.SelectionStart, e.KeyChar.ToString());

            if (IsValidValue(newText, 1, 100, out int maxValue))
            {
                // Проверка на MinThreshold
                if (int.TryParse(TextBoxMinThresholdSensor.Text.TrimStart('0'), out int minValue) &&
                    maxValue <= minValue)
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void TextBoxMaxThresholdSensor_TextChanged(object sender, EventArgs e)
        {
            RemoveLeadingZeros((TextBox)sender);

            // Проверка границ
            TextBox tb = (TextBox)sender;
            if (int.TryParse(tb.Text, out int value))
            {
                if (value > 100)
                {
                    tb.Text = "100";
                    tb.SelectionStart = tb.Text.Length;
                }
                else if (value < 1 && !string.IsNullOrEmpty(tb.Text))
                {
                    tb.Text = "1";
                    tb.SelectionStart = tb.Text.Length;
                }
            }
        }

        private void TextBoxMaxThresholdSensor_Leave(object sender, EventArgs e)
        {
            ApplyCorrection((TextBox)sender, 1, 100, false);
        }

        // ================ POWER CONSUMPTION ================

        private void TextBoxPowerConsumptionSensor_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;

            // Разрешаем: цифры, backspace, Enter
            if (char.IsDigit(e.KeyChar) || e.KeyChar == 8 || e.KeyChar == 13)
            {
                // Обработка Enter
                if (e.KeyChar == 13)
                {
                    e.Handled = true;
                    TextBoxPowerConsumptionSensor_Leave(sender, EventArgs.Empty);
                    tb.Parent?.SelectNextControl(tb, true, true, true, true);
                    return;
                }
                return;
            }

            // Разрешаем точку и запятую (заменяем на точку позже)
            if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                // Если уже есть точка, запрещаем ввод второй
                if (tb.Text.Contains(','))
                {
                    e.Handled = true;
                }
                // Если поле пустое или начинается с нуля, разрешаем
                else if (string.IsNullOrEmpty(tb.Text) || tb.Text == "0")
                {
                    // Разрешаем ввод
                    return;
                }
                // Если текст не пустой, тоже разрешаем
                else
                {
                    return;
                }
            }

            // Запрещаем все остальные символы
            e.Handled = true;
        }

        private void TextBoxPowerConsumptionSensor_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text.Contains(','))
            {
                tb.Text = tb.Text.Replace('.', ',');
                tb.SelectionStart = tb.Text.Length;
            }

            // Проверяем количество знаков после точки
            if (tb.Text.Contains(','))
            {
                string[] parts = tb.Text.Split('.');
                if (parts.Length == 2 && parts[1].Length > 2)
                {
                    // Оставляем только 2 знака после запятой
                    tb.Text = parts[0] + "." + parts[1].Substring(0, 2);
                    tb.SelectionStart = tb.Text.Length;
                }
            }

            // Проверка на ввод только одной точки
            if (tb.Text.Count(c => c == ',') > 1)
            {
                tb.Text = tb.Text.Substring(0, tb.Text.LastIndexOf('.'));
                tb.SelectionStart = tb.Text.Length;
            }

            // Удаляем незначащие нули в начале (но если это "0." - оставляем)
            if (!string.IsNullOrEmpty(tb.Text) && tb.Text.Length > 1 && !tb.Text.StartsWith("0.") && tb.Text != "0")
            {
                int cursorPos = tb.SelectionStart;
                string newText = tb.Text.TrimStart('0');
                if (!string.IsNullOrEmpty(newText) && newText != tb.Text)
                {
                    tb.Text = newText;
                    tb.SelectionStart = Math.Min(cursorPos, newText.Length);
                }
            }
        }

        private void TextBoxPowerConsumptionSensor_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            // Если поле пустое - ставим 0
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "0";
                return;
            }

            // Заменяем запятую на точку
            tb.Text = tb.Text.Replace(',', '.');

            // Парсим значение
            if (!decimal.TryParse(tb.Text, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal value))
            {
                tb.Text = "0";
                return;
            }

            // Округляем до 2 знаков после запятой
            value = Math.Round(value, 2);

            // Корректировка границ
            if (value < 0)
                value = 0;
            if (value > 10000)
                value = 10000;

            // Форматируем с 2 знаками после запятой (убираем .00 для целых чисел)
            if (value == Math.Floor(value))
                tb.Text = value.ToString("0");
            else
                tb.Text = value.ToString("0,##");

            tb.SelectionStart = tb.Text.Length;
        }
    }
}
