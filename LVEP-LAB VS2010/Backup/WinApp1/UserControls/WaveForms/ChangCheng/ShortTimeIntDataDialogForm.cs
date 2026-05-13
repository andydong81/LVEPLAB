using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class ShortTimeIntDataDialogForm : Form
    {
        public ShortTimeIntDataDialogForm( SimpleTable stbl)
        {
            InitializeComponent();

            dataGridView1.Rows.Clear();
            for( int i = 0; i < stbl.RowCount; i ++ )
            {
                dataGridView1.Rows.Add();
                for( int j = 0; j < stbl.ColumnCount; j ++ )
                {
                    dataGridView1.Rows[i].Cells[j].Value = stbl.GetValue( i, j );
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(1, 1, 1);
        }

        private void button2_Click(object sender, EventArgs e)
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