using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using LFILAB.WaveForms;
using System.Collections;

namespace LFILAB
{
    public partial class ReportCI220TestResult_UC : UserControl
    {
        public ReportCI220TestResult_UC()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddDeviationDialog add = new AddDeviationDialog( DeviationList.alDeviations );
            if (add.ShowDialog() == DialogResult.OK)
            {
                string name = add.GetName();
                string desc = add.GetDesc();
                string status = add.GetStatus();
                string path = add.GetPicPath();

                dataGridView1.Rows.Add(name, desc, status, path, "");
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 4)
            {
                if (File.Exists(dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString()))
                {
                    Form form1 = new Form();
                    PictureBox pic = new PictureBox();
                    pic.Dock = DockStyle.Fill;
                    form1.Controls.Add(pic);
                    Image img = Image.FromFile(dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
                    form1.Size = new Size(img.Width + 50, img.Width + 100);
                    pic.Image = img;
                    form1.ShowDialog();
                }
            }
        }

        public void AddTestResult(XmlDocument xmlDoc, XmlElement xe2)
        {
            XmlElement xe3 = xmlDoc.CreateElement("OPERATIONMODE");
            xe3.InnerText = tbOperationMode.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("SAMPLEID");
            xe3.InnerText = tbSampleID.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("INTERFACE");
            xe3.InnerText = tbTestInterfaces.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("WAVEFORM");
            xe3.InnerText = tbWaveForm.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("REQUIREDSTATUS");
            xe3.InnerText = tbRequiredStatus.Text;
            xe2.AppendChild(xe3);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                xe3 = xmlDoc.CreateElement("DATA");
                XmlElement xe4 = xmlDoc.CreateElement("NAME");
                xe4.InnerText = dataGridView1.Rows[i].Cells[0].Value.ToString();
                xe3.AppendChild(xe4);
                xe4 = xmlDoc.CreateElement("DESC");
                xe4.InnerText = dataGridView1.Rows[i].Cells[1].Value.ToString();
                xe3.AppendChild(xe4);
                xe4 = xmlDoc.CreateElement("STAUS");
                xe4.InnerText = dataGridView1.Rows[i].Cells[2].Value.ToString();
                xe3.AppendChild(xe4);
                xe4 = xmlDoc.CreateElement("PICPATH");
                xe4.InnerText = dataGridView1.Rows[i].Cells[3].Value.ToString();
                xe3.AppendChild(xe4);

                xe2.AppendChild(xe3);
            }
        }

        public void LoadTestResult(XmlNodeList nls)
        {
            dataGridView1.Rows.Clear();

            for (int i = 0; i < nls.Count; i++)
            {
                XmlElement xe = (XmlElement)nls.Item(i);
                if (xe.Name == "OPERATIONMODE")
                {
                    tbOperationMode.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "SAMPLEID")
                {
                    tbSampleID.Text = xe.InnerText;
                    continue;
                }
                if( xe.Name == "INTERFACE" )
                {
                    tbTestInterfaces.Text = xe.InnerText;
                    continue;
                }
                if( xe.Name == "WAVEFORM" )
                {
                    tbWaveForm.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "REQUIREDSTATUS")
                {
                    tbRequiredStatus.Text = xe.InnerText;
                    continue;
                }
                if( xe.Name == "DATA" )
                {
                    dataGridView1.Rows.Add();
                    int iRowIdx = dataGridView1.RowCount -1;
                    XmlNodeList nls_1 = xe.ChildNodes;
                    for (int j = 0; j < nls_1.Count; j++)
                    {
                        XmlElement xe_1 = (XmlElement)nls_1.Item(j);
                        dataGridView1.Rows[iRowIdx].Cells[j].Value = xe_1.InnerText;
                    }
                }
            }
        }

        public void SetOperationMode( string mode )
        {
            tbOperationMode.Text = mode;
        }
        public void SetSampleID( string id )
        {
            tbSampleID.Text = id;
        }
        public void SetInterfaces( string intf )
        {
            tbTestInterfaces.Text = intf;
        }
        public void SetRequiredStatus(string status )
        {
            tbRequiredStatus.Text = status;
        }
        public void SetWaveForm(string waveform)
        {
            tbWaveForm.Text = waveform;
        }
        public void AddDeviation( string name, string desc, string status, string pic )
        {
            dataGridView1.Rows.Add();
            int iRowIdx = dataGridView1.RowCount - 1;
            dataGridView1.Rows[iRowIdx].Cells[0].Value = name;
            dataGridView1.Rows[iRowIdx].Cells[1].Value = desc;
            dataGridView1.Rows[iRowIdx].Cells[2].Value = status;
            dataGridView1.Rows[iRowIdx].Cells[3].Value = pic;
        }

        public bool SampleInfoSame(structSampleInfo st)
        {
            if( (tbSampleID.Text == st.strSampleID )
                && (tbOperationMode.Text == st.strOperationMode )
                && (tbTestInterfaces.Text == st.strTestInterfaces ))
            {
                return true;
            }

            return false;
        }

        public void ClearDeviations()
        {
            dataGridView1.Rows.Clear();
        }

        public string GetOperationMode()
        {
            return tbOperationMode.Text;
        }
        public string GetSampleID( )
        {
            return tbSampleID.Text;
        }
        public string GetInterfaces( )
        {
            return tbTestInterfaces.Text;
        }
        public string GetRequiredStatus( )
        {
            return tbRequiredStatus.Text;
        }
        public string GetWaveForm()
        {
            return tbWaveForm.Text;
        }
        public ArrayList GetDeviation()
        {
            ArrayList al = new ArrayList();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                structDeviation st = new structDeviation();
                st.name = dataGridView1.Rows[i].Cells[0].Value.ToString();
                st.desc = dataGridView1.Rows[i].Cells[1].Value.ToString();
                st.actualstatus = dataGridView1.Rows[i].Cells[2].Value.ToString();
                st.picpath = dataGridView1.Rows[i].Cells[3].Value.ToString();

                al.Add(st);
            }
            return al;
        }
    }
}
