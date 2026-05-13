using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LFILAB;
using LFILAB.Devices;
using DriverIf;
using System.IO;
using System.Collections;

namespace LFILAB.WaveForms
{
    public partial class TransientReportDialog : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public TransientReportDialog()
        {
            InitializeComponent();
        }
        
        public TransientReportDialog( MainForm mf, TreeView tv, string standard, string item)
        {
            InitializeComponent();
            m_mf = mf;
            m_tv = tv;

            tbPulseStandard.Text = standard;
            tbPulseNumber.Text = item;
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public void GetReportData(ref structTrainsientReport st )
        {
            st.strDUTOperatingMode = tbDUTOperatingMode.Text;
            st.strDUTID = tbDUTID.Text;
            st.strDUTConnectionPin = tbConnectionPin.Text;
            st.strDUTTestPulseStandard = tbPulseStandard.Text;
            st.strDUTTestPulseNumber = tbPulseNumber.Text;
            st.stblTestSetupPhoto = new SimpleTable(dgvTestSetupPhotos);
            st.stblPulsePicture = new SimpleTable(dgvPulsePcitures);
            st.strPerformanceDeviation = tbPerformanceDeviation.Text;
            st.stblPerformanceChart = new SimpleTable(dgvPerformanceDeviationCharts);
        }

        private void btnAddTestSetupPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                dgvTestSetupPhotos.Rows.Add(openFileDialog1.FileName, "");
            }
        }

        private void btnRemoveTestSetupPhoto_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvTestSetupPhotos.RowCount; i++)
            {
                if (dgvTestSetupPhotos.Rows[i].Selected)
                {
                    dgvTestSetupPhotos.Rows.RemoveAt(i);
                    try
                    {
                        dgvTestSetupPhotos.Rows[i].Selected = true;
                    }
                    catch
                    {
                    }
                    break;
                }
            }
        }

        private void btnAddPulsePicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                dgvPulsePcitures.Rows.Add(openFileDialog1.FileName, "");
            }
        }

        private void btnRemovePulsePicture_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvPulsePcitures.RowCount; i++)
            {
                if (dgvPulsePcitures.Rows[i].Selected)
                {
                    dgvPulsePcitures.Rows.RemoveAt(i);
                    try
                    {
                        dgvPulsePcitures.Rows[i].Selected = true;
                    }
                    catch
                    {
                    }
                    break;
                }
            }
        }

        private void btnAddPerformanceDeviation_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                dgvPerformanceDeviationCharts.Rows.Add(openFileDialog1.FileName, "");
            }
        }

        private void btnRemovePerformanceDeviation_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvPerformanceDeviationCharts.RowCount; i++)
            {
                if (dgvPerformanceDeviationCharts.Rows[i].Selected)
                {
                    dgvPerformanceDeviationCharts.Rows.RemoveAt(i);
                    try
                    {
                        dgvPerformanceDeviationCharts.Rows[i].Selected = true;
                    }
                    catch
                    {
                    }
                    break;
                }
            }
        }
    }
}