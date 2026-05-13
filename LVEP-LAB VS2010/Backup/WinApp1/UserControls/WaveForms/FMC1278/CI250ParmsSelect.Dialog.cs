using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms.FMC1278
{
    public partial class CI250ParmsSelect : Form
    {
        public CI250ParmsSelect()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;

            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryOther_Sequence1);
            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryOther_Sequence2);
            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryOther_Sequence3);
            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryOther_Sequence4);

            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryAS_Sequence1);
            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryAS_Sequence2);
            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryAS_Sequence3);
            comboBox1.Items.Add(Const.FMC1278.CI250.strCategoryAS_Sequence4);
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