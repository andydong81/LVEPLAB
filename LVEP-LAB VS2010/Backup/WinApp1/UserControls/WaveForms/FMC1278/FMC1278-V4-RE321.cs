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
    public partial class FMC1278_V4_RE321 : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleInterval = 1E-5; //Second
        double dSampleRate = 100000; // Hz

        double dUb = 5;
        double dRiseFallTime = 1;
        double dDutyCycle = 0.34;
        double dPWMFreq = 10;

        double dAttn = 0.3;

        public FMC1278_V4_RE321(string testLevel)
        {
            InitializeComponent();

            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        private void CalcParms()
        {
            dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            dUb = Convert.ToDouble(nudUb.Value) * dAttn;
            dRiseFallTime = Convert.ToDouble(nudRiseFallTime.Value) / 1000.0;
            dDutyCycle = Convert.ToDouble(nudDutyCycle.Value) / 100.0;
            dPWMFreq = Convert.ToDouble(nudPWMFreq.Value);
        }

        public SimpleTable GetWaveData()
        {
            CalcParms();
            SimpleTable stbl = new SimpleTable(2);

            double dHighTime = 1.0 / dPWMFreq * dDutyCycle;
            double dLowTime = 1.0 / dPWMFreq - dHighTime;
            double dT = 0;

            int num = Convert.ToInt32(dRiseFallTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                stbl.AddRow( dT, dUb * i / num );
                dT += dSampleInterval;
            }
            num = Convert.ToInt32((dHighTime - dRiseFallTime) / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                stbl.AddRow( dT, dUb );
                dT += dSampleInterval;
            }
            num = Convert.ToInt32( dRiseFallTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                stbl.AddRow(dT, dUb - dUb * i / num);
                dT += dSampleInterval;
            }
            num = Convert.ToInt32(( dLowTime - dRiseFallTime )/ dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                stbl.AddRow(dT, 0);
                dT += dSampleInterval;
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        private void nudTestTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUb.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FALLRISETIME");
            xe2.InnerText = nudRiseFallTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DUTYCYCLE");
            xe2.InnerText = nudDutyCycle.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FREQ");
            xe2.InnerText = nudPWMFreq.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTTIME");
            xe2.InnerText = nudTestTime.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "UB")
                {
                    nudUb.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FALLRISETIME")
                {
                    nudRiseFallTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "DUTYCYCLE")
                {
                    nudDutyCycle.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FREQ")
                {
                    nudPWMFreq.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTTIME")
                {
                    nudTestTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudTestTime.Value);
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("Sequence not supported");
                return false;
            }

            CalcParms();
            double dHighTime = 1.0 / dPWMFreq * dDutyCycle;
            double dLowTime = 1.0 / dPWMFreq - dHighTime;
            double dT = 0;

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            ArrayList alData_Rise = new ArrayList();
            int num = Convert.ToInt32( dRiseFallTime / dSampleInterval );
            for (int i = 0; i < num; i++)
            {
                alData_Rise.Add( dUb * i / num);
            }
            alWaveData.Add(alData_Rise);
            alWaveNames.Add("rise");

            ArrayList alData_High = new ArrayList();
            num = Convert.ToInt32( (dHighTime - dRiseFallTime) / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                alData_High.Add(dUb);
            }
            alWaveData.Add(alData_High);
            alWaveNames.Add("high");

            ArrayList alData_Fall = new ArrayList();
            num = Convert.ToInt32( dRiseFallTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                alData_Fall.Add(dUb - dUb * i / num);
            }
            alWaveData.Add(alData_Fall);
            alWaveNames.Add("fall");

            ArrayList alData_Low = new ArrayList();
            num = Convert.ToInt32((dLowTime - dRiseFallTime) / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                alData_Low.Add(Convert.ToDouble(0));
            }
            alWaveData.Add(alData_Low);
            alWaveNames.Add("low");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("rise");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("high");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("fall");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("low");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            m_sgIf.SetACPower(dUb, "VPP");

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
            else
                m_wf.Finished(false);
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            m_sgIf.PowerOn();

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime);
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(1000);
                    backgroundWorker1.ReportProgress(i/10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
                m_wf.Finished(true);
            else
                m_wf.Finished(false);
        }

        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100;
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }

        private void nudUb_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudDutyCycle_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudRiseFallTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudPWMFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestTime_ValueChanged_1(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}