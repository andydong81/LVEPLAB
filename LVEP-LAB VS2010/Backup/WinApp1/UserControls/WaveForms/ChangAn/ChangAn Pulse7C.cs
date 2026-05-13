using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DriverIf;
using System.Collections;

namespace LFILAB.WaveForms
{
    public partial class ChangAnPulse7C : UserControl
    {
        SgIf m_sgIf;
        int iPre = 3;
        int iCycles = 10;
        int iPointsPerTd = 50;
        double dUA = 0;
        double dUMin = 0;
        double dAttn = 100;
        double dTd = 1; //ms
        int iTestTimes = 0;

        public ChangAnPulse7C( string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            dUA = Convert.ToDouble(nudUA.Value);
            dUMin = Convert.ToDouble(nudUMin.Value);
            dAttn = Convert.ToDouble(nudAttn.Value);
            dTd = Convert.ToDouble(cbxTd.Text);

            //DrawWave();
        }

        private void nudUsmin_ValueChanged(object sender, EventArgs e)
        {
            dUA = Convert.ToDouble(nudUA.Value);
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            dAttn = Convert.ToDouble(nudAttn.Value);
            DrawWave();
        }

        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            double dSampleInterval = dTd / iPointsPerTd;

            for (int i = 0; i < iPre; i++)  //Pre
            {
                for (int j = 0; j < iPointsPerTd; j++)
                {
                    stbl.AddRow(dTime, dUA);
                    dTime += dSampleInterval;
                }
            }

            for (int i = 0; i < iCycles; i++)
            {
                for (int j = 0; j < iPointsPerTd * (i + 1); j++)
                {
                    stbl.AddRow(dTime, dUMin);
                    dTime += dSampleInterval;
                }
                for (int j = 0; j < iPointsPerTd; j++)
                {
                    stbl.AddRow(dTime, dUA);
                    dTime += dSampleInterval;
                }
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UMIN");
            xe2.InnerText = nudUMin.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = cbxTd.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "UMIN")
                {
                    nudUMin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TD")
                {
                    cbxTd.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudTimes.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

            }
        }

        public double GetTotalTime()
        {
            double dTime = 0;
            for (int i = 0; i < iPre; i++)
            {
                dTime += dTd;
            }
            for (int i = 0; i < iCycles; i++)
            {
                dTime += dTd * (i + 1);
                dTime += dTd;
            }

            dTime /= 1000.0;
            return dTime * Convert.ToDouble(nudTimes.Value);
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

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
            double dMax = -1000;
            double dMin = 1000;

            SimpleTable stbl = GetWaveData();
            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dVal = Convert.ToDouble( stbl.GetValue( i, 1));
                stbl.SetValue(i, 1, dVal * dAttn / 100.0);
            }

            ArrayList al = new ArrayList();
            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl.GetValue(i, 1));
                if (dMin > dVal)
                    dMin = dVal;
                if (dMax < dVal)
                    dMax = dVal;

                al.Add(dVal);
            }
            double dTime = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0));
            double dFreq = 1.0 / (dTime/1000.0);
            m_sgIf.SetAnywave(al, dMax, dMin, "PULSE7C");
            m_sgIf.SetACPower((dMax - dMin), "VPP");
            m_sgIf.SetCarrierFrequency(dFreq / 1000000.0);
            m_sgIf.PowerOn();

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime * 10);
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if (i % 10 == 0)
                    backgroundWorker1.ReportProgress(i/10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_wf.Finished(e.Cancelled);
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }
        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }

        private void nudTimes_ValueChanged(object sender, EventArgs e)
        {
            iTestTimes = Convert.ToInt32(nudTimes.Value);
        }

        private void cbxTd_SelectedIndexChanged(object sender, EventArgs e)
        {
            dTd = Convert.ToDouble(cbxTd.Text);
            DrawWave();
        }

        private void nudUMin_ValueChanged(object sender, EventArgs e)
        {
            dUMin = Convert.ToDouble(nudUMin.Value);
            DrawWave();
        }

    }
}