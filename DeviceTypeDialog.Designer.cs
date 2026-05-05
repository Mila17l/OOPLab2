namespace OOPLab2
{
    partial class DeviceTypeDialog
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
            this.label1 = new System.Windows.Forms.Label();
            this.BtnSensor = new System.Windows.Forms.Button();
            this.BtnActuator = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(317, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Выберите тип нового элемента:";
            // 
            // BtnSensor
            // 
            this.BtnSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSensor.Location = new System.Drawing.Point(39, 59);
            this.BtnSensor.Name = "BtnSensor";
            this.BtnSensor.Size = new System.Drawing.Size(148, 40);
            this.BtnSensor.TabIndex = 1;
            this.BtnSensor.Text = "Сенсор";
            this.BtnSensor.UseVisualStyleBackColor = true;
            this.BtnSensor.Click += new System.EventHandler(this.BtnSensor_Click);
            // 
            // BtnActuator
            // 
            this.BtnActuator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnActuator.Location = new System.Drawing.Point(193, 59);
            this.BtnActuator.Name = "BtnActuator";
            this.BtnActuator.Size = new System.Drawing.Size(158, 40);
            this.BtnActuator.TabIndex = 2;
            this.BtnActuator.Text = "Исполнитель";
            this.BtnActuator.UseVisualStyleBackColor = true;
            this.BtnActuator.Click += new System.EventHandler(this.BtnActuator_Click);
            // 
            // DeviceTypeDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 122);
            this.Controls.Add(this.BtnActuator);
            this.Controls.Add(this.BtnSensor);
            this.Controls.Add(this.label1);
            this.Name = "DeviceTypeDialog";
            this.Text = "DeviceTypeDialog";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnSensor;
        private System.Windows.Forms.Button BtnActuator;
    }
}