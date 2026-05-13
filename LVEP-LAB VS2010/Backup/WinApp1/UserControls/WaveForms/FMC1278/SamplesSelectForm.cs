using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class SamplesSelectForm : Form
    {
        public SamplesSelectForm(SimpleTable stbl)
        {
            InitializeComponent();

            for (int i = 0; i < stbl.RowCount; i++)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells[0].Value = false;
                for (int j = 0; j < stbl.ColumnCount; j++)
                {
                    dataGridView1.Rows[i].Cells[j + 1].Value = stbl.GetValue(i, j).ToString();
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public void GetData( ref string strSampleName, ref string strWorkMode, ref string strHarness )
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if ( Convert.ToBoolean(dataGridView1.Rows[i].Cells[0].Value) == true)
                {
                    strSampleName = dataGridView1.Rows[i].Cells[1].Value.ToString();
                    strWorkMode = dataGridView1.Rows[i].Cells[2].Value.ToString();
                    strHarness = dataGridView1.Rows[i].Cells[3].Value.ToString();
                    break;
                }
            }
        }
    }
}