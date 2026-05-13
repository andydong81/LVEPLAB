using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class PulseVppDialogForm : Form
    {
        public PulseVppDialogForm(double dHighV, double dLowV, double dProbeAttn,
                                  double pulseFreq, double dutyCycle)
        {
            InitializeComponent();

            nudHighV.Value = Convert.ToDecimal(dHighV);
            nudLowV.Value = Convert.ToDecimal(dLowV);
            nudProbeAttn.Value = Convert.ToDecimal(dProbeAttn);
            nudPulseFrequency.Value = Convert.ToDecimal(pulseFreq);
            nudDutyCycle.Value = Convert.ToDecimal(dutyCycle);

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (nudHighV.Value <= nudLowV.Value )
            {
                MessageBox.Show("Please enter target level!");
                return;
            }
            else
                this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public double GetHighV()
        {
            return Convert.ToDouble(nudHighV.Value);
        }

        public double GetLowV()
        {
            return Convert.ToDouble(nudLowV.Value);
        }

        public double GetProbeAttn()
        {
            return Convert.ToDouble(nudProbeAttn.Value);
        }

        public double GetPulseFreq()
        {
            return Convert.ToDouble(nudPulseFrequency.Value);
        }

        public double GetPulseDutyCycle()
        {
            return Convert.ToDouble(nudDutyCycle.Value);
        }
    }
}