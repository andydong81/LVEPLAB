using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class SamplesForm : Form
    {
        public SamplesForm( SimpleTable stbl)
        {
            InitializeComponent();

            for (int i = 0; i < stbl.RowCount; i++)
            {
                string[] strs = new string[stbl.ColumnCount];
                for (int j = 0; j < stbl.ColumnCount; j++)
                {
                    strs[j] = stbl.GetValue(i, j).ToString();
                }
                dataGridView1.Rows.Add(strs);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(tbSampleName.Text, tbWorkMode.Text, tbHarness.Text);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.RemoveAt(i);
                    break;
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

        public SimpleTable GetData()
        {
            return new SimpleTable(dataGridView1);
        }
    }
}