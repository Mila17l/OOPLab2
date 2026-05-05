using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOPLab2.Models;

namespace OOPLab2
{
    public partial class MainForm : Form
    {
        private Operations _operations;
        private List<Device> _devices;
        private List<Control> _methodControls = new List<Control>();
        private int _selectedDeviceId = -1;

        public MainForm()
        {
            InitializeComponent();
            SortBox.Text = SortBox.Items[0].ToString();
            _operations = new Operations();
            LoadDevices();
        }

        // Загрузка данных
        private void LoadDevices()
        {
            _devices = _operations.GetAll();           // Получаем из БД
            UpdateDataGridView();                      // Отображаем в таблице

            if (_selectedDeviceId != -1)               // Если было выделение
                RestoreSelectedDevice();               // Восстанавливаем его
        }

        // Обновления данных
        private void RefreshDeviceData(int deviceId)
        {
            // Загружаем данные из БД
            _devices = _operations.GetAll();

            // Обновляем таблицу
            UpdateDataGridView();

            // Восстанавливаем выделение
            _selectedDeviceId = deviceId;
            RestoreSelectedDevice();
        }

        // Обновление списка
        private void UpdateDataGridView()
        {
            if (dataGridView == null || _devices == null)
                return;

            // Сохраняем текущее выделение перед очисткой
            int previousSelectedId = _selectedDeviceId;

            dataGridView.Rows.Clear(); // Очищаем

            // Фильтрация по типу
            var filteredDevices = _devices;
            if (SortBox.Text == "Датчики")
            {
                filteredDevices = _devices.Where(d => d is Sensor).ToList();
            }
            else if (SortBox.Text == "Исполнители")
            {
                filteredDevices = _devices.Where(d => d is Actuator).ToList();
            }

            // Добавляем строки
            foreach (var device in filteredDevices)
            {
                string type = device is Sensor ? "Датчик" : "Исполнитель";
                string status = device.IsActive ? "Активен" : "Неактивен";

                int rowIndex = dataGridView.Rows.Add(
                    device.DeviceId,
                    device.Name,
                    type,
                    status,
                    $"{device.PowerConsumption} Вт"
                );
                dataGridView.Rows[rowIndex].Tag = device.DeviceId; // Сохраняем ID
            }
        }

        private void RestoreSelectedDevice()
        {
            if (_selectedDeviceId == -1) return;

            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Tag != null && (int)row.Tag == _selectedDeviceId)
                {
                    dataGridView.ClearSelection();
                    row.Selected = true;
                    dataGridView.FirstDisplayedScrollingRowIndex = row.Index;
                    return;
                }
            }

            // Если устройство не найдено (например, удалено), очищаем выделение
            _selectedDeviceId = -1;
            ClearMethodControls();
        }

        // Очистка кнопок методов
        private void ClearMethodControls()
        {
            foreach (var control in _methodControls)
            {
                panelMethods.Controls.Remove(control);
                control.Dispose();
            }
            _methodControls.Clear();
        }

        // Расположение кнопок
        private void ArrangeControls(List<Control> controls)
        {
            int x = 10;
            int y = 10;
            int spacing = 10;
            int panelWidth = panelMethods.Width - 20;

            foreach (var control in controls)
            {
                if (x + control.Width > panelWidth)
                {
                    x = 10;
                    y += control.Height + spacing;
                }

                control.Location = new Point(x, y);
                x += control.Width + spacing;
            }
        }

        // Создание кнопок методов сенсора
        private void CreateSensorButtons(Sensor sensor)
        {
            int buttonWidth = 150;
            int buttonHeight = 35;

            // Создаем кнопки
            var btnActivate = new Button();
            btnActivate.Text = "Активировать";
            btnActivate.Size = new Size(buttonWidth, buttonHeight);
            btnActivate.Click += (sender, e) => BtnActivate_Click(sensor);

            var btnDeactivate = new Button();
            btnDeactivate.Text = "Деактивировать";
            btnDeactivate.Size = new Size(buttonWidth, buttonHeight);
            btnDeactivate.Click += (sender, e) => BtnDeactivate_Click(sensor);

            var btnReset = new Button();
            btnReset.Text = "Сбросить";
            btnReset.Size = new Size(buttonWidth, buttonHeight);
            btnReset.Click += (sender, e) => BtnReset_Click(sensor);

            var btnStatus = new Button();
            btnStatus.Text = "Статус";
            btnStatus.Size = new Size(buttonWidth, buttonHeight);
            btnStatus.Click += (sender, e) => BtnGetStatus_Click(sensor);

            var btnGetData = new Button();
            btnGetData.Text = "Получить данные";
            btnGetData.Size = new Size(buttonWidth, buttonHeight);
            btnGetData.BackColor = Color.LightBlue;
            btnGetData.Click += (sender, e) => BtnGetData_Click(sensor);

            var btnSetThresholds = new Button();
            btnSetThresholds.Text = "Установить пороги";
            btnSetThresholds.Size = new Size(buttonWidth, buttonHeight);
            btnSetThresholds.BackColor = Color.LightBlue;
            btnSetThresholds.Click += (sender, e) => BtnSetThresholds_Click(sensor);

            // Сохраняем в список
            _methodControls.Add(btnActivate);
            _methodControls.Add(btnDeactivate);
            _methodControls.Add(btnReset);
            _methodControls.Add(btnStatus);
            _methodControls.Add(btnGetData);
            _methodControls.Add(btnSetThresholds);

            // Добавляем на панель
            foreach (var control in _methodControls)
            {
                panelMethods.Controls.Add(control);
            }

            ArrangeControls(_methodControls); // Располжение кнопок 
        }

        // Создание кнопок методов исполнителя
        private void CreateActuatorButtons(Actuator actuator)
        {
            int buttonWidth = 150;
            int buttonHeight = 35;

            // Создаем кнопки
            var btnActivate = new Button();
            btnActivate.Text = "Активировать";
            btnActivate.Size = new Size(buttonWidth, buttonHeight);
            btnActivate.Click += (sender, e) => BtnActivate_Click(actuator);

            var btnDeactivate = new Button();
            btnDeactivate.Text = "Деактивировать";
            btnDeactivate.Size = new Size(buttonWidth, buttonHeight);
            btnDeactivate.Click += (sender, e) => BtnDeactivate_Click(actuator);

            var btnReset = new Button();
            btnReset.Text = "Сбросить";
            btnReset.Size = new Size(buttonWidth, buttonHeight);
            btnReset.Click += (sender, e) => BtnReset_Click(actuator);

            var btnStatus = new Button();
            btnStatus.Text = "Статус";
            btnStatus.Size = new Size(buttonWidth, buttonHeight);
            btnStatus.Click += (sender, e) => BtnGetStatus_Click(actuator);

            var btnDayMode = new Button();
            btnDayMode.Text = "Дневной режим";
            btnDayMode.Size = new Size(buttonWidth, buttonHeight);
            btnDayMode.BackColor = Color.LightGreen;
            btnDayMode.Click += (sender, e) => BtnDayMode_Click(actuator);

            var btnNightMode = new Button();
            btnNightMode.Text = "Ночной режим";
            btnNightMode.Size = new Size(buttonWidth, buttonHeight);
            btnNightMode.BackColor = Color.LightGreen;
            btnNightMode.Click += (sender, e) => BtnNightMode_Click(actuator);

            var btnTurnOnAfter = new Button();
            btnTurnOnAfter.Text = "Включить через";
            btnTurnOnAfter.Size = new Size(buttonWidth, buttonHeight);
            btnTurnOnAfter.BackColor = Color.LightGreen;
            btnTurnOnAfter.Click += (sender, e) => BtnTurnOnAfter_Click(actuator);

            var btnTurnOffAfter = new Button();
            btnTurnOffAfter.Text = "Выключить через";
            btnTurnOffAfter.Size = new Size(buttonWidth, buttonHeight);
            btnTurnOffAfter.BackColor = Color.LightGreen;
            btnTurnOffAfter.Click += (sender, e) => BtnTurnOffAfter_Click(actuator);

            // Сохраняем в список
            _methodControls.Add(btnActivate);
            _methodControls.Add(btnDeactivate);
            _methodControls.Add(btnReset);
            _methodControls.Add(btnStatus);
            _methodControls.Add(btnDayMode);
            _methodControls.Add(btnNightMode);
            _methodControls.Add(btnTurnOnAfter);
            _methodControls.Add(btnTurnOffAfter);

            // Добавляем на панель
            foreach (var control in _methodControls)
            {
                panelMethods.Controls.Add(control);
            }

            ArrangeControls(_methodControls); // Располжение кнопок 
        }

        // Сохранение выделеного устройства
        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                _selectedDeviceId = (int)dataGridView.SelectedRows[0].Cells[0].Value;
            }
            else
            {
                _selectedDeviceId = -1;
                ClearMethodControls();
                return;
            }

            ClearMethodControls();

            int selectedId = _selectedDeviceId;
            var device = _operations.GetById(selectedId);

            if (device == null)
                return;

            if (device is Sensor sensor)
            {
                CreateSensorButtons(sensor);
            }
            else if (device is Actuator actuator)
            {
                CreateActuatorButtons(actuator);
            }
        }

        // ============= ОБЩИЕ МЕТОДЫ =============
        private void BtnActivate_Click(Device device)
        {
            device.Activate();
            _operations.Update(device);
            RefreshDeviceData(device.DeviceId);
            MessageBox.Show($"Устройство \"{device.Name}\" активировано", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeactivate_Click(Device device)
        {
            device.Deactivate();
            _operations.Update(device);
            RefreshDeviceData(device.DeviceId);
            MessageBox.Show($"Устройство \"{device.Name}\" деактивировано", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnReset_Click(Device device)
        {
            device.Reset();
            _operations.Update(device);
            RefreshDeviceData(device.DeviceId);
            MessageBox.Show($"Устройство \"{device.Name}\" сброшено", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnGetStatus_Click(Device device)
        {
            string status = device.GetStatus();
            MessageBox.Show(status, $"Статус устройства: {device.Name}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ============= МЕТОДЫ ДЛЯ СЕНСОРА =============
        private void BtnGetData_Click(Sensor sensor)
        {
            try
            {
                double data = sensor.GetData();
                MessageBox.Show($"Показания сенсора \"{sensor.Name}\": {data:F2}",
                    "Данные сенсора",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSetThresholds_Click(Sensor sensor)
        {
            if (!sensor.IsActive)
            {
                MessageBox.Show("Сенсор не активен");
                return;
            }

            Form form = new Form();
            form.Text = "Пороги сенсора";
            form.Size = new Size(280, 180);
            form.StartPosition = FormStartPosition.CenterParent;

            NumericUpDown numMin = new NumericUpDown() { Location = new Point(120, 20), Width = 130, DecimalPlaces = 2, Value = sensor.MinThreshold };
            NumericUpDown numMax = new NumericUpDown() { Location = new Point(120, 55), Width = 130, DecimalPlaces = 2, Value = sensor.MaxThreshold };

            Button ok = new Button() { Text = "OK", Location = new Point(180, 100), DialogResult = DialogResult.OK };

            form.Controls.Add(new Label() { Text = "Min:", Location = new Point(20, 25), Size = new Size(80, 20) });
            form.Controls.Add(new Label() { Text = "Max:", Location = new Point(20, 60), Size = new Size(80, 20) });
            form.Controls.Add(numMin);
            form.Controls.Add(numMax);
            form.Controls.Add(ok);

            if (form.ShowDialog() == DialogResult.OK)
            {
                sensor.SetThresholds((double)numMin.Value, (double)numMax.Value);
                _operations.Update(sensor);
                RefreshDeviceData(sensor.DeviceId);
                MessageBox.Show($"Пороги: {sensor.MinThreshold} - {sensor.MaxThreshold}");
            }
        }

        // ============= МЕТОДЫ ДЛЯ ИСПОЛНИТЕЛЯ =============
        private int ShowInputDialog(string title, string prompt, int defaultValue = 5)
        {
            Form inputForm = new Form();
            inputForm.Text = title;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.Size = new Size(300, 150);

            Label label = new Label();
            label.Text = prompt;
            label.Location = new Point(12, 20);
            label.Size = new Size(260, 25);
            label.Font = new Font("Microsoft Sans Serif", 10);

            NumericUpDown numericInput = new NumericUpDown();
            numericInput.Location = new Point(12, 55);
            numericInput.Size = new Size(100, 20);
            numericInput.Minimum = 1;
            numericInput.Maximum = 1440;
            numericInput.Value = defaultValue;
            numericInput.Font = new Font("Microsoft Sans Serif", 10);

            Label labelMinutes = new Label();
            labelMinutes.Text = "минут";
            labelMinutes.Location = new Point(120, 57);
            labelMinutes.Size = new Size(50, 20);
            labelMinutes.Font = new Font("Microsoft Sans Serif", 10);

            Button btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Location = new Point(130, 85);
            btnOk.Size = new Size(70, 25);
            btnOk.DialogResult = DialogResult.OK;

            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(205, 85);
            btnCancel.Size = new Size(70, 25);
            btnCancel.DialogResult = DialogResult.Cancel;

            inputForm.Controls.Add(label);
            inputForm.Controls.Add(numericInput);
            inputForm.Controls.Add(labelMinutes);
            inputForm.Controls.Add(btnOk);
            inputForm.Controls.Add(btnCancel);

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                return (int)numericInput.Value;
            }
            return -1;
        }

        private void BtnDayMode_Click(Actuator actuator)
        {
            try
            {
                actuator.DayMode();
                _operations.Update(actuator);
                RefreshDeviceData(actuator.DeviceId);
                MessageBox.Show($"Актуатор \"{actuator.Name}\" переключен в дневной режим",
                    "Режим изменен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNightMode_Click(Actuator actuator)
        {
            try
            {
                actuator.NightMode();
                _operations.Update(actuator);
                RefreshDeviceData(actuator.DeviceId);
                MessageBox.Show($"Актуатор \"{actuator.Name}\" переключен в ночной режим",
                    "Режим изменен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTurnOnAfter_Click(Actuator actuator)
        {
            int minutes = ShowInputDialog("Включение через", "Введите время до включения (минут):", 5);

            if (minutes > 0)
            {
                actuator.TurnOnAfterMinutes(minutes);
                _operations.Update(actuator);
                MessageBox.Show($"Актуатор \"{actuator.Name}\" будет включен через {minutes} минут",
                    "Таймер установлен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                RefreshDeviceData(actuator.DeviceId);
            }
        }

        private void BtnTurnOffAfter_Click(Actuator actuator)
        {
            int minutes = ShowInputDialog("Выключение через", "Введите время до выключения (минут):", 5);

            if (minutes > 0)
            {
                actuator.TurnOffAfterMinutes(minutes);
                _operations.Update(actuator);
                MessageBox.Show($"Актуатор \"{actuator.Name}\" будет выключен через {minutes} минут",
                    "Таймер установлен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                RefreshDeviceData(actuator.DeviceId);
            }
        }

        // ============= Создание, Редактирование, Удаление =============
        private void CreateBtn_Click(object sender, EventArgs e)
        {
            using (var dialog = new DeviceTypeDialog())
            {
                var result = dialog.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    if (dialog.SelectedType == "Sensor")
                    {
                        SensorForm sensorForm = new SensorForm();
                        if (sensorForm.ShowDialog(this) == DialogResult.OK)
                        {
                            try
                            {
                                _operations.Add(sensorForm.Sensor);
                                LoadDevices();
                                MessageBox.Show("Датчик успешно добавлен!", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка при добавлении датчика: {ex.Message}",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else if (dialog.SelectedType == "Actuator")
                    {
                        FormActuators actuatorForm = new FormActuators();
                        if (actuatorForm.ShowDialog(this) == DialogResult.OK)
                        {
                            try
                            {
                                _operations.Add(actuatorForm.Actuator);
                                LoadDevices();
                                MessageBox.Show("Исполнитель успешно добавлен!", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка при добавлении исполнителя: {ex.Message}",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите устройство для редактирования",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int selectedId = (int)dataGridView.SelectedRows[0].Cells[0].Value;
            var device = _operations.GetById(selectedId);

            if (device == null)
            {
                MessageBox.Show("Устройство не найдено", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (device is Sensor sensor)
            {
                var sensorForm = new SensorForm(sensor);
                if (sensorForm.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        _operations.Update(sensorForm.Sensor);
                        LoadDevices();
                        MessageBox.Show("Датчик успешно обновлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении датчика: {ex.Message}",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (device is Actuator actuator)
            {
                var actuatorForm = new FormActuators(actuator);
                if (actuatorForm.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        _operations.Update(actuatorForm.Actuator);
                        LoadDevices();
                        MessageBox.Show("Исполнитель успешно обновлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении исполнителя: {ex.Message}",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите устройство для удаления",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранное устройство?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedId = (int)dataGridView.SelectedRows[0].Cells[0].Value;
                try
                {
                    _operations.Delete(selectedId);
                    _selectedDeviceId = -1;
                    LoadDevices();
                    ClearMethodControls();
                    MessageBox.Show("Устройство успешно удалено!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении устройства: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            try
            {
                _devices = _operations.GetAll();
                UpdateDataGridView();

                if (_selectedDeviceId != -1)
                {
                    RestoreSelectedDevice();
                }

                MessageBox.Show("Данные успешно обновлены!", "Обновление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении данных: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SortBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedDeviceId = -1;
            UpdateDataGridView();
            ClearMethodControls();
        }
    }
}