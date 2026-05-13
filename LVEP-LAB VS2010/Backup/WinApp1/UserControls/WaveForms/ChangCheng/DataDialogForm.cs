using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace LFILAB.WaveForms
{
    public partial class DataDialogForm : Form
    {
        Chart chart1;

        public DataDialogForm( SimpleTable stblData)
        {
            InitializeComponent();

            for (int i = 0; i < stblData.RowCount; i++)
            {
                double freq = Convert.ToDouble(stblData.GetValue(i, 0));
                double level = Convert.ToDouble(stblData.GetValue(i, 1));
                dataGridView1.Rows.Add(freq, level);
            }

            chart1 = new Chart();
            panel1.Controls.Add(chart1);
            chart1.Dock = DockStyle.Fill;
            chart1.SetXCaption("Frequency(Hz)");
            chart1.SetYCaption("Level(dBm)");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "CDT|*.cdt";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Clear();
                StreamReader sr = new StreamReader(openFileDialog1.FileName);
                string text = sr.ReadLine();
                while (text.StartsWith("*"))
                {
                    text = sr.ReadLine();
                }
                text = sr.ReadLine();
                while (text != null)
                {
                    string[] strs = text.Split(',');
                    double freq = Convert.ToDouble(strs[0]);
                    double level = Convert.ToDouble(strs[1]);
                    dataGridView1.Rows.Add(freq, level);
                    text = sr.ReadLine();
                }
                sr.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.Insert(i);
                    break;
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            for( int i = 0; i < dataGridView1.RowCount; i ++ )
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

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public SimpleTable GetData()
        {
            return new SimpleTable(dataGridView1);
        }

        private void btnUpdateChart_Click(object sender, EventArgs e)
        {
            chart1.ClearLines();
            try
            {
                chart1.SetFrequencyRange(Convert.ToDouble(dataGridView1.Rows[0].Cells[0].Value),
                                          Convert.ToDouble(dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[0].Value),
                                          true);

                chart1.AddLine(0, new SimpleTable(dataGridView1), Color.Blue);
                chart1.Refresh();
            }
            catch
            {
            }
        }
    }
}