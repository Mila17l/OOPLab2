using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOPLab2
{
    public partial class DeviceTypeDialog : Form
    {
        public string SelectedType { get; private set; }

        public DeviceTypeDialog()
        {
            InitializeComponent();
            SelectedType = string.Empty;
        }

        private void BtnSensor_Click(object sender, EventArgs e)
        {
            SelectedType = "Sensor";
            DialogResult = DialogResult.OK;
            Close();
        }
        private void BtnActuator_Click(object sender, EventArgs e)
        {
            SelectedType = "Actuator";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
