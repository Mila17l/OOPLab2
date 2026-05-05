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
    public partial class FormActuators : Form
    {
        public Actuator Actuator { get; private set; }

        // Конструктор для создания нового актуатора
        public FormActuators()
        {
            InitializeComponent();
            ComboBoxImpactActuator.Text = ComboBoxImpactActuator.Items[0].ToString();
            ComboBoxModeActuator.Text = ComboBoxModeActuator.Items[0].ToString();
            Actuator = new Actuator();
        }

        // Конструктор для редактирования существующего актуатора
        public FormActuators(Actuator actuator)
        {
            InitializeComponent();
            ComboBoxImpactActuator.Text = ComboBoxImpactActuator.Items[0].ToString();
            ComboBoxModeActuator.Text = ComboBoxModeActuator.Items[0].ToString();
            Actuator = actuator;
            LoadActuatorData();
        }

        private void LoadActuatorData()
        {
            TextBoxNameActuator.Text = Actuator.Name;
            ComboBoxImpactActuator.Text = Actuator.ImpactType;
            NumericUpDownActuator.Value = Actuator.Power;
            ComboBoxModeActuator.Text = Actuator.Mode == "day" ? "Дневной" : "Ночной";
            TextBoxPowerConsumptionActuator.Text = Actuator.PowerConsumption.ToString();
            CheckBoxActiveActuator.Checked = Actuator.IsActive;
        }

        private void BtnSaveActuator_Click(object sender, EventArgs e)
        {
            Actuator.Name = TextBoxNameActuator.Text;
            Actuator.ImpactType = ComboBoxImpactActuator.Text;
            Actuator.Power = NumericUpDownActuator.Value;
            Actuator.Mode = ComboBoxModeActuator.Text == "Дневной" ? "day" : "night";
            Actuator.PowerConsumption = decimal.Parse(TextBoxPowerConsumptionActuator.Text);
            Actuator.IsActive = CheckBoxActiveActuator.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnDeleteActuator_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ================ КОПИРУЕМ МЕТОДЫ ВАЛИДАЦИИ ИЗ SENSORFORM ================

        private void TextBoxPowerConsumptionActuator_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (char.IsDigit(e.KeyChar) || e.KeyChar == 8 || e.KeyChar == 13)
            {
                if (e.KeyChar == 13)
                {
                    e.Handled = true;
                    TextBoxPowerConsumptionActuator_Leave(sender, EventArgs.Empty);
                    tb.Parent?.SelectNextControl(tb, true, true, true, true);
                    return;
                }
                return;
            }

            if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                if (tb.Text.Contains(',') || tb.Text.Contains('.'))
                {
                    e.Handled = true;
                }
                else if (string.IsNullOrEmpty(tb.Text) || tb.Text == "0")
                {
                    return;
                }
                else
                {
                    return;
                }
            }

            e.Handled = true;
        }

        private void TextBoxPowerConsumptionActuator_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text.Contains('.'))
            {
                tb.Text = tb.Text.Replace('.', ',');
                tb.SelectionStart = tb.Text.Length;
            }

            if (tb.Text.Contains(','))
            {
                string[] parts = tb.Text.Split(',');
                if (parts.Length == 2 && parts[1].Length > 2)
                {
                    tb.Text = parts[0] + "," + parts[1].Substring(0, 2);
                    tb.SelectionStart = tb.Text.Length;
                }
            }

            if (tb.Text.Count(c => c == ',') > 1)
            {
                tb.Text = tb.Text.Substring(0, tb.Text.LastIndexOf(','));
                tb.SelectionStart = tb.Text.Length;
            }

            if (!string.IsNullOrEmpty(tb.Text) && tb.Text.Length > 1 && !tb.Text.StartsWith("0,") && tb.Text != "0")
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

        private void TextBoxPowerConsumptionActuator_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "0";
                return;
            }

            string textForParse = tb.Text.Replace(',', '.');

            if (!decimal.TryParse(textForParse, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal value))
            {
                tb.Text = "0";
                return;
            }

            value = Math.Round(value, 2);

            if (value < 0) value = 0;
            if (value > 10000) value = 10000;

            if (value == Math.Floor(value))
                tb.Text = value.ToString("0");
            else
                tb.Text = value.ToString("0.##").Replace('.', ',');

            tb.SelectionStart = tb.Text.Length;
        }
    }
}