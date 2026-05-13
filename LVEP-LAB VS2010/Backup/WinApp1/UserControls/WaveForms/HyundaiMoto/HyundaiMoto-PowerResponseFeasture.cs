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
    public partial class HyundaiMotoPowerResponseFeature : UserControl
    {
        SgIf m_sgIf = null;

        public HyundaiMotoPowerResponseFeature(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        public void DrawWave()
        {
            SimpleTable stbl_WaveData = new SimpleTable(2);
            double dLowV = Convert.ToDouble(nudLowVoltage.Value * nudAttn.Value / 100M);
            double dHighV = Convert.ToDouble(nudHighVoltage.Value * nudAttn.Value / 100M);
            double dTime = 0;
            stbl_WaveData.AddRow(dTime, dLowV);
            dTime += Convert.ToDouble(nudT0.Value / 1000000);
            stbl_WaveData.AddRow(dTime, dLowV);
            dTime += Convert.ToDouble(nudT1.Value / 1000000);
            stbl_WaveData.AddRow(dTime, dHighV);
            dTime += Convert.ToDouble(nudT2.Value / 1000000);
            stbl_WaveData.AddRow(dTime, dHighV);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl_WaveData);
            waveChart1.Refresh();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("LV");
            xe2.InnerText = nudLowVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("HV");
            xe2.InnerText = nudHighVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T0");
            xe2.InnerText = nudT0.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T2");
            xe2.InnerText = nudT2.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "LV")
                {
                    nudLowVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "HV")
                {
                    nudHighVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T0")
                {
                    nudT0.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T1")
                {
                    nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T2")
                {
                    nudT2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "CYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double dT = Convert.ToDouble(nudT0.Value + nudT1.Value + nudT2.Value) / 1000000.0;
            return dT * Convert.ToDouble(nudTestCycles.Value);
        }

        double dSampleRate = 1E+6;
        int iRepeateTimes = 50;
        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf)
        {
            m_sgIf = sg;
            m_wf = wf;

            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("Sequence not supported");
                return false;
            }

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dLowV = Convert.ToDouble(nudLowVoltage.Value) * dAttn;
            double dHighV = Convert.ToDouble(nudHighVoltage.Value) * dAttn;

            ArrayList alData_Low = new ArrayList();
            int iRepeateTimes_Low = 50;
            int iWavePoints = Convert.ToInt32(nudT0.Value) / iRepeateTimes_Low;
            for (int i = 0; i < iWavePoints; i++)
            {
                alData_Low.Add(dLowV);
            }
            alWaveNames.Add( "mylow" );
            alWaveData.Add(alData_Low);

            ArrayList alData_rise = new ArrayList();
            int iRepeateTimes_Rise = 1;
            iWavePoints = Convert.ToInt32(nudT1.Value) / iRepeateTimes_Rise;
            double dStep = (dHighV - dLowV) / iWavePoints;
            for (int i = 0; i < iWavePoints; i++)
            {
                alData_rise.Add(dStep * i);
            }
            alWaveNames.Add("myrise");
            alWaveData.Add(alData_rise);

            ArrayList alData_High = new ArrayList();
            int iRepeateTimes_High = 50;
            iWavePoints = Convert.ToInt32(nudT2.Value) / iRepeateTimes_High;
            for (int i = 0; i < iWavePoints; i++)
            {
                alData_High.Add(dHighV);
            }
            alWaveNames.Add("myhigh");
            alWaveData.Add(alData_High);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("mylow");
            int iRepeatTimes = 0;
            alPlayWaveRepeatTimes.Add(iRepeateTimes_Low);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("myrise");
            iRepeatTimes = 1;
            alPlayWaveRepeatTimes.Add(iRepeateTimes_Rise);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("myhigh");
            iRepeatTimes = 0;
            alPlayWaveRepeatTimes.Add(iRepeateTimes_High);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = (dHighV - dLowV) * dAttn;
            m_sgIf.SetACPower( dVpp, "VPP");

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

        private void nudHighVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudLowVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT0_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}