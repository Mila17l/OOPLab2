namespace OOPLab2
{
    partial class SensorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TextBoxNameSensor = new System.Windows.Forms.TextBox();
            this.LabelNameSensor = new System.Windows.Forms.Label();
            this.LabelTypeSensor = new System.Windows.Forms.Label();
            this.LabelPollingFrequencySensor = new System.Windows.Forms.Label();
            this.LabelMinThresholdSensor = new System.Windows.Forms.Label();
            this.LabelMaxThresholdSensor = new System.Windows.Forms.Label();
            this.LabelPowerConsumptionSensor = new System.Windows.Forms.Label();
            this.CheckBoxActiveSensor = new System.Windows.Forms.CheckBox();
            this.BtnSaveSensor = new System.Windows.Forms.Button();
            this.BtnDeleteSensor = new System.Windows.Forms.Button();
            this.ComboBoxSensor = new System.Windows.Forms.ComboBox();
            this.TextBoxPollingFrequencySensor = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TextBoxMinThresholdSensor = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBoxMaxThresholdSensor = new System.Windows.Forms.TextBox();
            this.TextBoxPowerConsumptionSensor = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // TextBoxNameSensor
            // 
            this.TextBoxNameSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxNameSensor.Location = new System.Drawing.Point(113, 31);
            this.TextBoxNameSensor.Name = "TextBoxNameSensor";
            this.TextBoxNameSensor.Size = new System.Drawing.Size(182, 26);
            this.TextBoxNameSensor.TabIndex = 0;
            this.TextBoxNameSensor.Text = "Unknown";
            // 
            // LabelNameSensor
            // 
            this.LabelNameSensor.AutoSize = true;
            this.LabelNameSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelNameSensor.Location = new System.Drawing.Point(20, 34);
            this.LabelNameSensor.Name = "LabelNameSensor";
            this.LabelNameSensor.Size = new System.Drawing.Size(87, 20);
            this.LabelNameSensor.TabIndex = 1;
            this.LabelNameSensor.Text = "Название:";
            // 
            // LabelTypeSensor
            // 
            this.LabelTypeSensor.AutoSize = true;
            this.LabelTypeSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelTypeSensor.Location = new System.Drawing.Point(20, 78);
            this.LabelTypeSensor.Name = "LabelTypeSensor";
            this.LabelTypeSensor.Size = new System.Drawing.Size(108, 20);
            this.LabelTypeSensor.TabIndex = 2;
            this.LabelTypeSensor.Text = "Тип датчика:";
            // 
            // LabelPollingFrequencySensor
            // 
            this.LabelPollingFrequencySensor.AutoSize = true;
            this.LabelPollingFrequencySensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelPollingFrequencySensor.Location = new System.Drawing.Point(20, 121);
            this.LabelPollingFrequencySensor.Name = "LabelPollingFrequencySensor";
            this.LabelPollingFrequencySensor.Size = new System.Drawing.Size(135, 20);
            this.LabelPollingFrequencySensor.TabIndex = 3;
            this.LabelPollingFrequencySensor.Text = "Частота опроса:";
            // 
            // LabelMinThresholdSensor
            // 
            this.LabelMinThresholdSensor.AutoSize = true;
            this.LabelMinThresholdSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelMinThresholdSensor.Location = new System.Drawing.Point(20, 167);
            this.LabelMinThresholdSensor.Name = "LabelMinThresholdSensor";
            this.LabelMinThresholdSensor.Size = new System.Drawing.Size(168, 20);
            this.LabelMinThresholdSensor.TabIndex = 4;
            this.LabelMinThresholdSensor.Text = "Минимальный порог:";
            // 
            // LabelMaxThresholdSensor
            // 
            this.LabelMaxThresholdSensor.AutoSize = true;
            this.LabelMaxThresholdSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelMaxThresholdSensor.Location = new System.Drawing.Point(20, 198);
            this.LabelMaxThresholdSensor.Name = "LabelMaxThresholdSensor";
            this.LabelMaxThresholdSensor.Size = new System.Drawing.Size(175, 20);
            this.LabelMaxThresholdSensor.TabIndex = 5;
            this.LabelMaxThresholdSensor.Text = "Максимальный порог:";
            // 
            // LabelPowerConsumptionSensor
            // 
            this.LabelPowerConsumptionSensor.AutoSize = true;
            this.LabelPowerConsumptionSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelPowerConsumptionSensor.Location = new System.Drawing.Point(20, 245);
            this.LabelPowerConsumptionSensor.Name = "LabelPowerConsumptionSensor";
            this.LabelPowerConsumptionSensor.Size = new System.Drawing.Size(116, 20);
            this.LabelPowerConsumptionSensor.TabIndex = 6;
            this.LabelPowerConsumptionSensor.Text = "Потребление:";
            // 
            // CheckBoxActiveSensor
            // 
            this.CheckBoxActiveSensor.AutoSize = true;
            this.CheckBoxActiveSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CheckBoxActiveSensor.Location = new System.Drawing.Point(24, 291);
            this.CheckBoxActiveSensor.Name = "CheckBoxActiveSensor";
            this.CheckBoxActiveSensor.Size = new System.Drawing.Size(92, 24);
            this.CheckBoxActiveSensor.TabIndex = 8;
            this.CheckBoxActiveSensor.Text = "Активно";
            this.CheckBoxActiveSensor.UseVisualStyleBackColor = true;
            // 
            // BtnSaveSensor
            // 
            this.BtnSaveSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSaveSensor.Location = new System.Drawing.Point(41, 344);
            this.BtnSaveSensor.Name = "BtnSaveSensor";
            this.BtnSaveSensor.Size = new System.Drawing.Size(128, 31);
            this.BtnSaveSensor.TabIndex = 9;
            this.BtnSaveSensor.Text = "Сохранить";
            this.BtnSaveSensor.UseVisualStyleBackColor = true;
            this.BtnSaveSensor.Click += new System.EventHandler(this.BtnSaveSensor_Click);
            // 
            // BtnDeleteSensor
            // 
            this.BtnDeleteSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDeleteSensor.Location = new System.Drawing.Point(175, 344);
            this.BtnDeleteSensor.Name = "BtnDeleteSensor";
            this.BtnDeleteSensor.Size = new System.Drawing.Size(128, 31);
            this.BtnDeleteSensor.TabIndex = 10;
            this.BtnDeleteSensor.Text = "Отмена";
            this.BtnDeleteSensor.UseVisualStyleBackColor = true;
            this.BtnDeleteSensor.MouseCaptureChanged += new System.EventHandler(this.BtnDeleteSensor_Click);
            // 
            // ComboBoxSensor
            // 
            this.ComboBoxSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBoxSensor.FormattingEnabled = true;
            this.ComboBoxSensor.Items.AddRange(new object[] {
            "Температура",
            "Влажность",
            "Давление",
            "Освещение",
            "Движение",
            "Газ",
            "Дым",
            "Шум",
            "Вода",
            "Открытия двери/окна",
            "Тока/напряжения",
            "Уровень жидкости",
            "Вес",
            "Скорость ветра",
            "Ультразвуковой",
            "Инфракрасный",
            "Вибрация",
            "Качество воздуха"});
            this.ComboBoxSensor.Location = new System.Drawing.Point(126, 78);
            this.ComboBoxSensor.Name = "ComboBoxSensor";
            this.ComboBoxSensor.Size = new System.Drawing.Size(206, 25);
            this.ComboBoxSensor.TabIndex = 11;
            // 
            // TextBoxPollingFrequencySensor
            // 
            this.TextBoxPollingFrequencySensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxPollingFrequencySensor.Location = new System.Drawing.Point(161, 118);
            this.TextBoxPollingFrequencySensor.Name = "TextBoxPollingFrequencySensor";
            this.TextBoxPollingFrequencySensor.Size = new System.Drawing.Size(68, 26);
            this.TextBoxPollingFrequencySensor.TabIndex = 12;
            this.TextBoxPollingFrequencySensor.Text = "1";
            this.TextBoxPollingFrequencySensor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxPollingFrequencySensor_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(235, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "секунд";
            // 
            // TextBoxMinThresholdSensor
            // 
            this.TextBoxMinThresholdSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxMinThresholdSensor.Location = new System.Drawing.Point(194, 164);
            this.TextBoxMinThresholdSensor.Name = "TextBoxMinThresholdSensor";
            this.TextBoxMinThresholdSensor.Size = new System.Drawing.Size(68, 26);
            this.TextBoxMinThresholdSensor.TabIndex = 14;
            this.TextBoxMinThresholdSensor.Text = "0";
            this.TextBoxMinThresholdSensor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxMinThresholdSensor_KeyPress);
            this.TextBoxMinThresholdSensor.Leave += new System.EventHandler(this.TextBoxMinThresholdSensor_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(227, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Вт";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(268, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 20);
            this.label3.TabIndex = 16;
            this.label3.Text = "%";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(268, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "%";
            // 
            // TextBoxMaxThresholdSensor
            // 
            this.TextBoxMaxThresholdSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxMaxThresholdSensor.Location = new System.Drawing.Point(194, 198);
            this.TextBoxMaxThresholdSensor.Name = "TextBoxMaxThresholdSensor";
            this.TextBoxMaxThresholdSensor.Size = new System.Drawing.Size(68, 26);
            this.TextBoxMaxThresholdSensor.TabIndex = 17;
            this.TextBoxMaxThresholdSensor.Text = "100";
            this.TextBoxMaxThresholdSensor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxMaxThresholdSensor_KeyPress);
            this.TextBoxMaxThresholdSensor.Leave += new System.EventHandler(this.TextBoxMaxThresholdSensor_Leave);
            // 
            // TextBoxPowerConsumptionSensor
            // 
            this.TextBoxPowerConsumptionSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxPowerConsumptionSensor.Location = new System.Drawing.Point(142, 242);
            this.TextBoxPowerConsumptionSensor.Name = "TextBoxPowerConsumptionSensor";
            this.TextBoxPowerConsumptionSensor.Size = new System.Drawing.Size(79, 26);
            this.TextBoxPowerConsumptionSensor.TabIndex = 19;
            this.TextBoxPowerConsumptionSensor.Text = "1";
            this.TextBoxPowerConsumptionSensor.TextChanged += new System.EventHandler(this.TextBoxPowerConsumptionSensor_TextChanged);
            this.TextBoxPowerConsumptionSensor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxPowerConsumptionSensor_KeyPress);
            this.TextBoxPowerConsumptionSensor.Leave += new System.EventHandler(this.TextBoxPowerConsumptionSensor_Leave);
            // 
            // SensorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(341, 387);
            this.Controls.Add(this.TextBoxPowerConsumptionSensor);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TextBoxMaxThresholdSensor);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TextBoxMinThresholdSensor);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBoxPollingFrequencySensor);
            this.Controls.Add(this.ComboBoxSensor);
            this.Controls.Add(this.BtnDeleteSensor);
            this.Controls.Add(this.BtnSaveSensor);
            this.Controls.Add(this.CheckBoxActiveSensor);
            this.Controls.Add(this.LabelPowerConsumptionSensor);
            this.Controls.Add(this.LabelMaxThresholdSensor);
            this.Controls.Add(this.LabelMinThresholdSensor);
            this.Controls.Add(this.LabelPollingFrequencySensor);
            this.Controls.Add(this.LabelTypeSensor);
            this.Controls.Add(this.LabelNameSensor);
            this.Controls.Add(this.TextBoxNameSensor);
            this.Name = "SensorForm";
            this.Text = "Сенсор";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBoxNameSensor;
        private System.Windows.Forms.Label LabelNameSensor;
        private System.Windows.Forms.Label LabelTypeSensor;
        private System.Windows.Forms.Label LabelPollingFrequencySensor;
        private System.Windows.Forms.Label LabelMinThresholdSensor;
        private System.Windows.Forms.Label LabelMaxThresholdSensor;
        private System.Windows.Forms.Label LabelPowerConsumptionSensor;
        private System.Windows.Forms.CheckBox CheckBoxActiveSensor;
        private System.Windows.Forms.Button BtnSaveSensor;
        private System.Windows.Forms.Button BtnDeleteSensor;
        private System.Windows.Forms.ComboBox ComboBoxSensor;
        private System.Windows.Forms.TextBox TextBoxPollingFrequencySensor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TextBoxMinThresholdSensor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextBoxMaxThresholdSensor;
        private System.Windows.Forms.TextBox TextBoxPowerConsumptionSensor;
    }
}