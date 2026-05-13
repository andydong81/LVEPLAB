using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class CI250_Correction : Form
    {
        public CI250_Correction(double[] dPos, double[] dNeg)
        {
            InitializeComponent();

            for (int i = 0; i < dPos.Length; i++)
            {
                dataGridView1.Rows.Add(i + 1, dPos[i].ToString());
            }
            for (int i = 0; i < dNeg.Length; i++)
            {
                dataGridView2.Rows.Add(i + 1, dNeg[i].ToString());
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        public double[] GetPos()
        {
            double[] dPos = new double[dataGridView1.RowCount];
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                dPos[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);
            }
            return dPos;
        }

        public double[] GetNeg()
        {
            double[] dNeg = new double[dataGridView2.RowCount];
            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                dNeg[i] = Convert.ToDouble(dataGridView2.Rows[i].Cells[1].Value);
            }
            return dNeg;
        }
    }
}