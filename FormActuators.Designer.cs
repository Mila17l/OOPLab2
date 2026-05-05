namespace OOPLab2
{
    partial class FormActuators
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
            this.LabelNameActuator = new System.Windows.Forms.Label();
            this.TextBoxNameActuator = new System.Windows.Forms.TextBox();
            this.ComboBoxImpactActuator = new System.Windows.Forms.ComboBox();
            this.LabelImpactActuator = new System.Windows.Forms.Label();
            this.TextBoxPowerConsumptionActuator = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LabelPowerConsumptionActuator = new System.Windows.Forms.Label();
            this.BtnDeleteActuator = new System.Windows.Forms.Button();
            this.BtnSaveActuator = new System.Windows.Forms.Button();
            this.CheckBoxActiveActuator = new System.Windows.Forms.CheckBox();
            this.LabelPowerActuator = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.LabelModeActuator = new System.Windows.Forms.Label();
            this.ComboBoxModeActuator = new System.Windows.Forms.ComboBox();
            this.NumericUpDownActuator = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownActuator)).BeginInit();
            this.SuspendLayout();
            // 
            // LabelNameActuator
            // 
            this.LabelNameActuator.AutoSize = true;
            this.LabelNameActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelNameActuator.Location = new System.Drawing.Point(8, 35);
            this.LabelNameActuator.Name = "LabelNameActuator";
            this.LabelNameActuator.Size = new System.Drawing.Size(87, 20);
            this.LabelNameActuator.TabIndex = 3;
            this.LabelNameActuator.Text = "Название:";
            // 
            // TextBoxNameActuator
            // 
            this.TextBoxNameActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxNameActuator.Location = new System.Drawing.Point(101, 32);
            this.TextBoxNameActuator.Name = "TextBoxNameActuator";
            this.TextBoxNameActuator.Size = new System.Drawing.Size(182, 26);
            this.TextBoxNameActuator.TabIndex = 2;
            this.TextBoxNameActuator.Text = "Unknown";
            // 
            // ComboBoxImpactActuator
            // 
            this.ComboBoxImpactActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBoxImpactActuator.FormattingEnabled = true;
            this.ComboBoxImpactActuator.Items.AddRange(new object[] {
            "Охлаждение",
            "Нагрев",
            "Увлажнение",
            "Осушение",
            "Вентиляция",
            "Очистка воздуха",
            "Освещение",
            "Регулировка яркости",
            "Управление шторами",
            "Сигнализация",
            "Блокировка замка",
            "Управление камерой",
            "Оповещение",
            "Управление клапаном",
            "Управление насосом",
            "Полив",
            "Управление питанием",
            "Переключение режима",
            "Управление розеткой",
            "Управление воротами",
            "Управление окном",
            "Управление телевизором",
            "Регулировка громкости",
            "Автоматический режим",
            "Ручной режим",
            "Ночной режим",
            "Дневной режим",
            "Эко-режим",
            "Пуск/Стоп"});
            this.ComboBoxImpactActuator.Location = new System.Drawing.Point(147, 84);
            this.ComboBoxImpactActuator.Name = "ComboBoxImpactActuator";
            this.ComboBoxImpactActuator.Size = new System.Drawing.Size(186, 25);
            this.ComboBoxImpactActuator.TabIndex = 13;
            // 
            // LabelImpactActuator
            // 
            this.LabelImpactActuator.AutoSize = true;
            this.LabelImpactActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelImpactActuator.Location = new System.Drawing.Point(8, 85);
            this.LabelImpactActuator.Name = "LabelImpactActuator";
            this.LabelImpactActuator.Size = new System.Drawing.Size(143, 20);
            this.LabelImpactActuator.TabIndex = 12;
            this.LabelImpactActuator.Text = "Тип воздействия:";
            // 
            // TextBoxPowerConsumptionActuator
            // 
            this.TextBoxPowerConsumptionActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBoxPowerConsumptionActuator.Location = new System.Drawing.Point(130, 239);
            this.TextBoxPowerConsumptionActuator.Name = "TextBoxPowerConsumptionActuator";
            this.TextBoxPowerConsumptionActuator.Size = new System.Drawing.Size(79, 26);
            this.TextBoxPowerConsumptionActuator.TabIndex = 22;
            this.TextBoxPowerConsumptionActuator.Text = "220";
            this.TextBoxPowerConsumptionActuator.TextChanged += new System.EventHandler(this.TextBoxPowerConsumptionActuator_TextChanged);
            this.TextBoxPowerConsumptionActuator.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxPowerConsumptionActuator_KeyPress);
            this.TextBoxPowerConsumptionActuator.Leave += new System.EventHandler(this.TextBoxPowerConsumptionActuator_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(216, 242);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Вт";
            // 
            // LabelPowerConsumptionActuator
            // 
            this.LabelPowerConsumptionActuator.AutoSize = true;
            this.LabelPowerConsumptionActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelPowerConsumptionActuator.Location = new System.Drawing.Point(9, 242);
            this.LabelPowerConsumptionActuator.Name = "LabelPowerConsumptionActuator";
            this.LabelPowerConsumptionActuator.Size = new System.Drawing.Size(116, 20);
            this.LabelPowerConsumptionActuator.TabIndex = 20;
            this.LabelPowerConsumptionActuator.Text = "Потребление:";
            // 
            // BtnDeleteActuator
            // 
            this.BtnDeleteActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDeleteActuator.Location = new System.Drawing.Point(172, 345);
            this.BtnDeleteActuator.Name = "BtnDeleteActuator";
            this.BtnDeleteActuator.Size = new System.Drawing.Size(128, 31);
            this.BtnDeleteActuator.TabIndex = 25;
            this.BtnDeleteActuator.Text = "Отмена";
            this.BtnDeleteActuator.UseVisualStyleBackColor = true;
            this.BtnDeleteActuator.MouseCaptureChanged += new System.EventHandler(this.BtnDeleteActuator_Click);
            // 
            // BtnSaveActuator
            // 
            this.BtnSaveActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSaveActuator.Location = new System.Drawing.Point(38, 345);
            this.BtnSaveActuator.Name = "BtnSaveActuator";
            this.BtnSaveActuator.Size = new System.Drawing.Size(128, 31);
            this.BtnSaveActuator.TabIndex = 24;
            this.BtnSaveActuator.Text = "Сохранить";
            this.BtnSaveActuator.UseVisualStyleBackColor = true;
            this.BtnSaveActuator.Click += new System.EventHandler(this.BtnSaveActuator_Click);
            // 
            // CheckBoxActiveActuator
            // 
            this.CheckBoxActiveActuator.AutoSize = true;
            this.CheckBoxActiveActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CheckBoxActiveActuator.Location = new System.Drawing.Point(12, 293);
            this.CheckBoxActiveActuator.Name = "CheckBoxActiveActuator";
            this.CheckBoxActiveActuator.Size = new System.Drawing.Size(92, 24);
            this.CheckBoxActiveActuator.TabIndex = 23;
            this.CheckBoxActiveActuator.Text = "Активно";
            this.CheckBoxActiveActuator.UseVisualStyleBackColor = true;
            // 
            // LabelPowerActuator
            // 
            this.LabelPowerActuator.AutoSize = true;
            this.LabelPowerActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelPowerActuator.Location = new System.Drawing.Point(8, 137);
            this.LabelPowerActuator.Name = "LabelPowerActuator";
            this.LabelPowerActuator.Size = new System.Drawing.Size(147, 20);
            this.LabelPowerActuator.TabIndex = 26;
            this.LabelPowerActuator.Text = "Мощность (0-100):";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(211, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 20);
            this.label3.TabIndex = 27;
            this.label3.Text = "%";
            // 
            // LabelModeActuator
            // 
            this.LabelModeActuator.AutoSize = true;
            this.LabelModeActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelModeActuator.Location = new System.Drawing.Point(8, 191);
            this.LabelModeActuator.Name = "LabelModeActuator";
            this.LabelModeActuator.Size = new System.Drawing.Size(63, 20);
            this.LabelModeActuator.TabIndex = 28;
            this.LabelModeActuator.Text = "Режим:";
            // 
            // ComboBoxModeActuator
            // 
            this.ComboBoxModeActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBoxModeActuator.FormattingEnabled = true;
            this.ComboBoxModeActuator.Items.AddRange(new object[] {
            "Дневной",
            "Ночной"});
            this.ComboBoxModeActuator.Location = new System.Drawing.Point(79, 188);
            this.ComboBoxModeActuator.Name = "ComboBoxModeActuator";
            this.ComboBoxModeActuator.Size = new System.Drawing.Size(131, 28);
            this.ComboBoxModeActuator.TabIndex = 29;
            // 
            // NumericUpDownActuator
            // 
            this.NumericUpDownActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NumericUpDownActuator.Location = new System.Drawing.Point(153, 136);
            this.NumericUpDownActuator.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NumericUpDownActuator.Name = "NumericUpDownActuator";
            this.NumericUpDownActuator.Size = new System.Drawing.Size(52, 26);
            this.NumericUpDownActuator.TabIndex = 30;
            // 
            // FormActuators
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(341, 387);
            this.Controls.Add(this.NumericUpDownActuator);
            this.Controls.Add(this.ComboBoxModeActuator);
            this.Controls.Add(this.LabelModeActuator);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LabelPowerActuator);
            this.Controls.Add(this.BtnDeleteActuator);
            this.Controls.Add(this.BtnSaveActuator);
            this.Controls.Add(this.CheckBoxActiveActuator);
            this.Controls.Add(this.TextBoxPowerConsumptionActuator);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LabelPowerConsumptionActuator);
            this.Controls.Add(this.ComboBoxImpactActuator);
            this.Controls.Add(this.LabelImpactActuator);
            this.Controls.Add(this.LabelNameActuator);
            this.Controls.Add(this.TextBoxNameActuator);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormActuators";
            this.Text = "Исполнитель";
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownActuator)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelNameActuator;
        private System.Windows.Forms.TextBox TextBoxNameActuator;
        private System.Windows.Forms.ComboBox ComboBoxImpactActuator;
        private System.Windows.Forms.Label LabelImpactActuator;
        private System.Windows.Forms.TextBox TextBoxPowerConsumptionActuator;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LabelPowerConsumptionActuator;
        private System.Windows.Forms.Button BtnDeleteActuator;
        private System.Windows.Forms.Button BtnSaveActuator;
        private System.Windows.Forms.CheckBox CheckBoxActiveActuator;
        private System.Windows.Forms.Label LabelPowerActuator;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LabelModeActuator;
        private System.Windows.Forms.ComboBox ComboBoxModeActuator;
        private System.Windows.Forms.NumericUpDown NumericUpDownActuator;
    }
}