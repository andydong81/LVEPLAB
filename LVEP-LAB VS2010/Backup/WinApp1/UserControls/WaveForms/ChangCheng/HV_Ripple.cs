using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Xml;
using DriverIf;
using System.IO;

namespace LFILAB.WaveForms
{
    public partial class ChangChengHVRipple : UserControl
    {
        SgIf m_sgIf = null;

        public ChangChengHVRipple(string strTestLevel )
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");

            this.Dock = DockStyle.Fill;
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private SimpleTable GetFMWave( )
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUpp = 12 * dAttn;
            double dUsmax = 8 * dAttn;
            double dDC = dUsmax - dUpp / 2;
#if false
            double dT = Convert.ToDouble(nudSweepDuration.Value) / 2;
            double dStopFreq = Convert.ToDouble( nudStopFreq.Value );
            double dStartFreq = Convert.ToDouble( nudStartFreq.Value );
#else
            double dT = 10 / 2;
            double dStopFreq = 20;
            double dStartFreq = 1;
#endif
            SimpleTable stbl = new SimpleTable(2);

            int iN = 10;
            double dTotalTime = 0;
            double dFreqStep = 0.0;

            for (iN = 1000; iN < 1000000; iN += 1000 )
            {
                dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                dTotalTime = 0;
                for( int i = 0; i < iN; i ++ )
                {
                    double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                    dTotalTime += dTime;
                }
                if( dTotalTime >= dT )
                    break;
            }

            if (iN >= 1000000)
            {
                MessageBox.Show("Please decrease sweep time or sweep frequency range");
                return stbl;
            }

            int iN1 = iN - 1000;
            int iN2 = iN;
            dTotalTime = 0;
            for( iN = iN1; iN < iN2; iN ++ )
            {
                dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN); 
                dTotalTime = 0;
                for (int i = 0; i < iN; i++)
                {
                    double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                    dTotalTime += dTime;
                }
                if (dTotalTime >= dT)
                {
                    break;
                }
            }

            dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
            double dSampleTime = 1.0 / dStopFreq / 10;
            double dX = 0.0;
            for (int i = 0; i <= iN; i++)
            {
                double dFreq = dStartFreq + i * dFreqStep;
                double dTime = 1 / dFreq;
                int iSampleNum = Convert.ToInt32( dTime / dSampleTime );

                for (int j = 0; j < iSampleNum; j++)
                {
                    double dY = Math.Sin(2 * Math.PI / iSampleNum * j);
                    dY = dY * dUpp / 2 + dDC;
                    stbl.AddRow(dX, dY);
                    dX += dSampleTime;
                }
            }

            if (cbWrap.Checked)
            {
                int iRowCount = stbl.RowCount;
                double dT_1 = Convert.ToDouble(stbl.GetValue(iRowCount - 1, 0));
                for (int i = iRowCount - 1; i >= 0; i--)
                {
                    double dX1 = (double)stbl.GetValue(i, 0);
                    double dY1 = (double)stbl.GetValue(i, 1);
                    stbl.AddRow(dT_1 + dT_1 - dX1, dY1);
                }
            }
            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetFMWave();
            if (stbl == null)
                return;

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FREQDWELL");
            xe2.InnerText = nudFreqDwell.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("WRAP");
            xe2.InnerText = cbWrap.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            for (int i = 0; i < stblData.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("DATA");
                xe2.InnerText = stblData.GetValue(i, 0).ToString() + "," + stblData.GetValue(i, 1).ToString();
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            stblData.Clear();

            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "FREQDWELL")
                {
                    nudFreqDwell.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "WRAP")
                {
                    cbWrap.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }

                if (xe_1.Name == "DATA")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    double freq = Convert.ToDouble(strs[0]);
                    double ampl = Convert.ToDouble(strs[1]);
                    stblData.AddRow(freq, ampl);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            if (stblData != null && stblData.RowCount >= 2)
            {
                return Convert.ToDouble(nudTestCycles.Value) * stblData.RowCount;
            }
            else
            {
                MessageBox.Show("Data not available!");
                return 1;
            }
        }

        WaveForm m_wf;
        SimpleTable stblData = new SimpleTable(2);
        SimpleTable stblTestData = new SimpleTable(2);
        int iTotalCycles = 15;
        int iTestCycles = 0;
        int iFreqIdx = 0;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            stblTestData = new SimpleTable(2);
            double attn = Convert.ToDouble( nudAttn.Value ) / 100.0;
            if( stblData.RowCount >= 2 )
            {
                for (int i = 0; i < stblData.RowCount; i++)
                {
                    double freq = Convert.ToDouble(stblData.GetValue(i, 0));
                    double ampl = Convert.ToDouble(stblData.GetValue(i, 1));
                    stblTestData.AddRow(freq, ampl + 20 * Math.Log10(attn));
                }
                if (cbWrap.Checked)
                {
                    for (int i = stblData.RowCount - 1; i >= 0; i--)
                    {
                        double freq = Convert.ToDouble(stblData.GetValue(i, 0));
                        double ampl = Convert.ToDouble(stblData.GetValue(i, 1));
                        stblTestData.AddRow(freq, ampl + 20 * Math.Log10(attn));
                    }
                }

                iTotalCycles = Convert.ToInt32(nudTestCycles.Value);
                iTestCycles = 0;
                iFreqIdx = 0;

                timer1.Interval = Convert.ToInt32(nudFreqDwell.Value * 1000M);
                SetSG(Convert.ToDouble(stblTestData.GetValue(0, 0)), 
                      Convert.ToDouble(stblTestData.GetValue(0, 1)));
                m_sgIf.PowerOn();
                timer1.Start();
                return true;
            }
            else
            {
                MessageBox.Show("Data not available!");
                return false;
            }
        }

        private void SetSG(double freq, double ampl)
        {
            m_sgIf.SetCarrierFrequency(freq);
            m_sgIf.SetPower(ampl, "dBm");
        }

        public void Stop()
        {
            timer1.Stop();
            m_wf.Finished(true);
            m_sgIf.PowerOff();
        }

        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            m_wf.UpdateProgress();

            iFreqIdx++;
            if (iFreqIdx >= stblTestData.RowCount)
            {
                iTestCycles++;
                if (iTestCycles >= iTotalCycles)
                {
                    m_sgIf.PowerOff();
                    timer1.Stop();
                    m_wf.Finished(false);

                    return;
                }
                else
                    iFreqIdx = 0;
            }

            SetSG( Convert.ToDouble( stblTestData.GetValue(iFreqIdx, 0)), 
                   Convert.ToDouble( stblTestData.GetValue(iFreqIdx, 1)));
        }

        private void btnData_Click(object sender, EventArgs e)
        {
            DataDialogForm ddf = new DataDialogForm(stblData);
            if (ddf.ShowDialog() == DialogResult.OK)
            {
                stblData = ddf.GetData();
            }
        }

        private void cbWrap_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}