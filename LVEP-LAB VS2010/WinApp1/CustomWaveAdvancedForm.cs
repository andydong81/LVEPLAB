using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace LFILAB
{
    public partial class CustomWaveAdvancedForm : Form
    {
        public CustomWaveAdvancedForm( ArrayList alWaveForms)
        {
            InitializeComponent();

            this.Column1.Items.Clear();
            string[] strs = new string[alWaveForms.Count];
            for (int i = 0; i < alWaveForms.Count; i++)
            {
                strs[i] = (string)alWaveForms[i];
            }

            this.Column1.Items.AddRange( strs );
        }

        public void AddData( SimpleTable stbl )
        {
            for (int i = 0; i < stbl.RowCount; i++)
            {
                dataGridView1.Rows.Add(stbl.GetRow(i));
            }
        }

        public SimpleTable GetData()
        {
            return new SimpleTable(dataGridView1);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int selectedIdx = -1;

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    selectedIdx = i;
                    break;
                }
            }

            if (selectedIdx < 0 || selectedIdx == dataGridView1.RowCount - 1)
            {
                dataGridView1.Rows.Add();
            }
            else
            {
                dataGridView1.Rows.Insert(selectedIdx + 1);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int selectedIdx = -1;

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    selectedIdx = i;
                    break;
                }
            }

            if (selectedIdx < 0)
            {
                dataGridView1.Rows.Add();
            }
            else
            {
                dataGridView1.Rows.Insert(selectedIdx);
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.RemoveAt(i);
                    return;
                }
            }
        }
    }
}
