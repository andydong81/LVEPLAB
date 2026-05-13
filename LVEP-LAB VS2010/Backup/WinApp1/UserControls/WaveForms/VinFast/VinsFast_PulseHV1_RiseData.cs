using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class VinsFast_PulseHV1_RiseData : Form
    {
        public VinsFast_PulseHV1_RiseData( SimpleTable stblData )
        {
            InitializeComponent();

            dataGridView1.Rows.Clear();
            for (int i = 0; i < stblData.RowCount; i++)
            {
                dataGridView1.Rows.Add(stblData.GetValue(i, 0), stblData.GetValue(i, 1));
            }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
        }

        public SimpleTable GetRiseData()
        {
            SimpleTable stbl = new SimpleTable(dataGridView1);
            return stbl;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}