using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using LFILAB.WaveForms;

namespace LFILAB
{
    public partial class AddDeviationDialog : Form
    {
        public AddDeviationDialog(ArrayList al)
        {
            InitializeComponent();

            for (int i = 0; i < al.Count; i++)
            {
                structDeviation st = (structDeviation)al[i];
                dataGridView1.Rows.Add();
                int iRowIdx = dataGridView1.RowCount - 1;
                dataGridView1.Rows[iRowIdx].Cells[1].Value = st.name;
                dataGridView1.Rows[iRowIdx].Cells[2].Value = st.desc;
                dataGridView1.Rows[iRowIdx].Cells[3].Value = st.actualstatus;
                dataGridView1.Rows[iRowIdx].Cells[4].Value = st.picpath;
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                tbDeviationPicPath.Text = openFileDialog1.FileName;
            }
        }

        private void btnVIew_Click(object sender, EventArgs e)
        {
            if (File.Exists(tbDeviationPicPath.Text))
            {
                Form form1 = new Form();
                PictureBox pic = new PictureBox();
                pic.Dock = DockStyle.Fill;
                form1.Controls.Add(pic);
                Image img = Image.FromFile(tbDeviationPicPath.Text);
                form1.Size = new Size(img.Width + 50, img.Width + 100);
                pic.Image = img;
                form1.ShowDialog();
            }
        }

        int iSelectedIdx = -1;
        private void btnOK_Click(object sender, EventArgs e)
        {
            iSelectedIdx = -1;
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (Convert.ToBoolean(dataGridView1.Rows[i].Cells[0].Value))
                {
                    iSelectedIdx = i;
                    break;
                }
            }
            if (iSelectedIdx < 0)
            {
                if( MessageBox.Show( "No deviation selected, go on?" ,"", MessageBoxButtons.YesNo) == DialogResult.Yes )
                {
                    this.DialogResult = DialogResult.Cancel;
                }
            }
            else
            {
                DeviationList.UpdateDeviation( dataGridView1 );
                this.DialogResult = DialogResult.OK;
            }
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public string GetName()
        {
            if (iSelectedIdx >= 0)
                return dataGridView1.Rows[iSelectedIdx].Cells[1].Value.ToString();
            else
                return "";
        }
        public string GetDesc()
        {
            if (iSelectedIdx >= 0)
                return dataGridView1.Rows[iSelectedIdx].Cells[2].Value.ToString();
            else
                return "";
        }
        public string GetStatus()
        {
            if (iSelectedIdx >= 0)
                return dataGridView1.Rows[iSelectedIdx].Cells[3].Value.ToString();
            else
                return "";
        }
        public string GetPicPath()
        {
            if (iSelectedIdx >= 0)
                return dataGridView1.Rows[iSelectedIdx].Cells[4].Value.ToString();
            else
                return "";
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
            int iRowIdx = dataGridView1.RowCount - 1;
            dataGridView1.Rows[iRowIdx].Cells[1].Value = tbDeviationName.Text;
            dataGridView1.Rows[iRowIdx].Cells[2].Value = tbDeviationDesc.Text;
            dataGridView1.Rows[iRowIdx].Cells[3].Value = cbxActuralStatus.Text;
            dataGridView1.Rows[iRowIdx].Cells[4].Value = tbDeviationPicPath.Text;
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 5)
            {
                string picpath = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                if (File.Exists(picpath))
                {
                    Form form1 = new Form();
                    PictureBox pic = new PictureBox();
                    pic.Dock = DockStyle.Fill;
                    form1.Controls.Add(pic);
                    Image img = Image.FromFile(picpath);
                    form1.Size = new Size(img.Width + 50, img.Width + 100);
                    pic.Image = img;
                    form1.ShowDialog();
                }
            }
        }
    }
}