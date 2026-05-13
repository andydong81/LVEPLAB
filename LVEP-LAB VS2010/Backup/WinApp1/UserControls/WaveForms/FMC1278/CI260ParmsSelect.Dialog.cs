using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms.FMC1278
{
    public partial class CI260ParmsSelect : Form
    {
        public CI260ParmsSelect()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveA_12V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveB_12V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveC_12V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveD_12V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveA_24V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveB_24V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveC_24V);
            comboBox1.Items.Add(Const.FMC1278.CI260.TestLevel.strWaveD_24V);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public string GetTestItem()
        {
            return comboBox1.Text;
        }
    }
}