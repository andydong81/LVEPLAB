using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using DriverIf;
using System.Collections;

namespace LFILAB.WaveForms
{
    public partial class DataWave : Form
    {
        SgIf m_sgIf;

        public DataWave()
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.ShowInTaskbar = false;
            //DrawWave();
        }

        private void btnInsertData_Click(object sender, EventArgs e)
        {
            bool bInserted = false;
            double dTime = Convert.ToDouble( nudTime.Value );
            double dLevel = Convert.ToDouble( nudVoltage.Value );
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.Insert(i + 1, "", dTime, dLevel );
                    bInserted = true;
                    break;
                }
            }
            if (!bInserted)
                dataGridView1.Rows.Add( dataGridView1.RowCount+1, dTime, dLevel);
            else
                SortData();
        }

        private void btnRemoveData_Click(object sender, EventArgs e)
        {
            for (int i = dataGridView1.RowCount - 1; i >= 0; i--)
            {
                if (dataGridView1.Rows[i].Selected)
                    dataGridView1.Rows.RemoveAt(i);
            }
            SortData();
        }

        private void SortData()
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
                dataGridView1.Rows[i].Cells[0].Value = i+1;
        }

        ArrayList alAllData, alGroup;
        private void btnLoadFromFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "TXT|*.txt";
            double dLastTime = 1000000.0;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(openFileDialog1.FileName);
                dataGridView1.Rows.Clear();
                int iRowIdx = 1;
                string text = sr.ReadLine();
                if (text != null)
                {
                    string[] strs = text.Split(',');
                    dataGridView1.Columns[1].HeaderText = strs[0];
                    dataGridView1.Columns[2].HeaderText = strs[1];
                    lblTime.Text = strs[0];
                    lblVoltage.Text = strs[1];
                }
                else
                {
                    MessageBox.Show("Invalid header");
                    return;
                }

                alAllData = new ArrayList();
                alGroup = null;
                dLastTime = 10000000.0;
                text = sr.ReadLine();
                while (text != null)
                {
                    string[] strs = text.Split(',');
                    double dTime = Convert.ToDouble(strs[0]);
                    if (dTime != dLastTime)
                    {
                        if (alGroup != null)
                            alAllData.Add(alGroup);
                        alGroup = new ArrayList();
                        alGroup.Add(text);
                    }
                    else
                    {
                        alGroup.Add(text);
                    }
                    text = sr.ReadLine();
                    dLastTime = dTime;
                }
                alAllData.Add(alGroup);
                sr.Close();

                double dTimeInterval = 0.0;
                for (int i = 0; i < alAllData.Count - 1; i++)
                {
                    ArrayList al_1 = (ArrayList)alAllData[i];
                    ArrayList al_2 = (ArrayList)alAllData[i + 1];
                    double dTime1 = GetTime((string)al_1[0]);
                    double dTime2 = GetTime((string)al_2[0]);
                    dTimeInterval = (dTime2 - dTime1) / al_1.Count;
                    for (int j = 0; j < al_1.Count; j++)
                    {
                        string[] strs = ((string)al_1[j]).Split(',');
                        double dTime = Convert.ToDouble(strs[0]);
                        double dLevel = Convert.ToDouble(strs[1]);
                        al_1[j] = (dTime + dTimeInterval * j).ToString() + "," + dLevel.ToString();
                    }
                }

                ArrayList al_Last = (ArrayList)alAllData[alAllData.Count - 1];
                for (int j = 0; j < al_Last.Count; j++)
                {
                    string[] strs = ((string)al_Last[j]).Split(',');
                    double dTime = Convert.ToDouble(strs[0]);
                    double dLevel = Convert.ToDouble(strs[1]);
                    al_Last[j] = (dTime + dTimeInterval * j).ToString() + "," + dLevel.ToString();
                }

                for (int i = 0; i < alAllData.Count; i++)
                {
                    alGroup = (ArrayList)alAllData[i];
                    for (int j = 0; j < alGroup.Count; j++)
                    {
                        string str = Convert.ToString(alGroup[j]);
                        string[] strs = str.Split(',');
                        dataGridView1.Rows.Add( iRowIdx++, strs[0], strs[1] );
                    }
                }

                sr.Close();
            }
        }

        private double GetTime(string text)
        {
            string[] strs = text.Split(',');
            return Convert.ToDouble(strs[0]);
        }

        private void btnExportToFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "TXT|*.txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(saveFileDialog1.FileName);
                sw.WriteLine(dataGridView1.Columns[1].HeaderText + "," + dataGridView1.Columns[2].HeaderText);
                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    sw.WriteLine(dataGridView1.Rows[i].Cells[1].Value.ToString() + "," + dataGridView1.Rows[i].Cells[1].Value.ToString());
                }
                sw.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private SimpleTable GetWaveData()
        {
            SimpleTable stbl = new SimpleTable(2);
            if( dataGridView1.RowCount <= 0 )
                return stbl;

            bool bInterpolation = cbInterpolation.Checked;
            if (bInterpolation)
            {
                double dWavePeriod = Convert.ToDouble(dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[1].Value); //ms
                string header = dataGridView1.Columns[1].HeaderText;
                if (header.Contains("(s)"))
                    dWavePeriod *= 1000.0;
                double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
                int iTotalPoints = Convert.ToInt32(nudSamplePoints.Value);
                double dT = dWavePeriod / iTotalPoints;
                double dTime = 0;
                for (int i = 0; i < iTotalPoints; i++)
                {
                    double dV = dAttn * GetVoltage(dTime);
                    stbl.AddRow(dTime, dV);
                    dTime += dT;
                }
            }
            else
            {
                string header = dataGridView1.Columns[1].HeaderText;
                double dCoeff = 1.0;
                if (header.Contains("(s)"))
                    dCoeff = 1000.0;

                double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    double dTime = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);
                    dTime *= dCoeff;
                    double dLevel = Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value) * dAttn;
                    stbl.AddRow(dTime, dLevel);
                }
            }
            return stbl;
        }

        private double GetVoltage( double dTime ) // ms
        {
            string header = dataGridView1.Columns[1].HeaderText;
            if (header.Contains("(s)"))
                dTime /= 1000.0;

            for (int i = 0; i < dataGridView1.RowCount - 1; i++)
            {
                double dTime1 = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);
                double dTime2 = Convert.ToDouble(dataGridView1.Rows[i + 1].Cells[1].Value);
                double dVal1 = Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value);
                double dVal2 = Convert.ToDouble(dataGridView1.Rows[i+1].Cells[2].Value);

                if ((dTime >= dTime1) && (dTime <= dTime2))
                {
                    if (dTime == dTime1)
                        return dVal1;
                    if (dTime == dTime2)
                        return dVal2;

                    double dSlope = (dVal2 - dVal1) / (dTime2 - dTime1);
                    double dVal = dVal1 + dSlope * (dTime - dTime1);
                    return dVal;
                }
            }

            return 0;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("TOTALTESTTIME");
            xe2.InnerText = nudTestTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SAMPLEENABLE");
            xe2.InnerText = cbInterpolation.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SAMPLEPOINTS");
            xe2.InnerText = nudSamplePoints.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DATAHEADER");
            xe2.InnerText = dataGridView1.Columns[1].HeaderText + "," + dataGridView1.Columns[2].HeaderText;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DATA");
            string[] strs = new string[dataGridView1.RowCount];
            for (int i = 0; i < strs.Length; i++)
            {
                strs[i] = dataGridView1.Rows[i].Cells[1].Value.ToString() + "," + dataGridView1.Rows[i].Cells[2].Value.ToString();
            }
            xe2.InnerText = String.Join(";", strs);
            xe1.AppendChild( xe2 );

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            dataGridView1.Rows.Clear();
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "TOTALTESTTIME")
                {
                    nudTestTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "SAMPLEENABLE")
                {
                    cbInterpolation.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }

                if (xe_1.Name == "SAMPLEPOINTS")
                {
                    nudSamplePoints.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DATAHEADER")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    dataGridView1.Columns[1].HeaderText = strs[0];
                    dataGridView1.Columns[2].HeaderText = strs[1];
                    continue;
                }

                if (xe_1.Name == "DATA")
                {
                    try
                    {
                        string[] strs = xe_1.InnerText.Split(';');
                        for (int j = 0; j < strs.Length; j++)
                        {
                            string[] strs_1 = strs[j].Split(',');
                            dataGridView1.Rows.Add(dataGridView1.RowCount + 1, strs_1[0], strs_1[1]);
                        }
                    }
                    catch
                    {
                    }
                    continue;
                }
            }
            DrawWave();
        }

        double dPowerOnVoltage = 1.0;
        public bool Start(SgIf sg )
        {
            m_sgIf = sg;

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            SimpleTable stbl = GetWaveData();
            ArrayList al = new ArrayList();
            double dMax = -1000.0;
            double dMin = 1000.0;

            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl.GetValue(i, 1));
                if (dMin > dVal)
                    dMin = dVal;
                if (dMax < dVal)
                    dMax = dVal;

                al.Add(dVal);
            }

            double dMaxV = m_sgIf.SetAnywave(al, dMax, dMin, "STARTP");
            double dStartTime = Convert.ToDouble(stbl.GetValue(0, 0));
            double dStopTime = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0));
            double dPeriod = (dStopTime - dStartTime) / 1000;
            double dFreq = 1.0 / dPeriod;
            m_sgIf.SetCarrierFrequency(dFreq / 1000000.0);
            m_sgIf.SetACPower(dMax-dMin, "VPP");
            m_sgIf.PowerOn();

            int iTotalTime = GetTotalTime();
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(1000);
                backgroundWorker1.ReportProgress(i);
                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
        }

        public int GetTotalTime()
        {
            return Convert.ToInt32(nudTestTime.Value);
        }
        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }

        private void nudTestTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}
