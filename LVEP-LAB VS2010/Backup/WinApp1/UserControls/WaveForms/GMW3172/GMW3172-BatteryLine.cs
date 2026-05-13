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
    public partial class GMW3172_BatteryLine : UserControl
    {
        SgIf m_sgIf;
        private double dSampleRate;
        private double dSampleTime;

        public GMW3172_BatteryLine(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            dSampleRate = 100000 * 100;  //Hz
            dSampleTime = 1 / dSampleRate;  //second

            //DrawWave();
        }

        private void SetSampleRate()
        {
            dSampleRate = Convert.ToDouble(nudPWMFreq.Value * 1000) * 100;  //Hz
            dSampleTime = 1 / dSampleRate;
        }

        public SimpleTable GetWaveData()
        {
            SetSampleRate();

            SimpleTable stbl = new SimpleTable(2);
            double dU = Convert.ToDouble( nudU.Value * nudAttn.Value / 100 );
            double dTpre = Convert.ToDouble(nudTpre.Value) / 1000;
            double dT = 0;
            double dTotalTime = dTpre;
            while (dT < dTotalTime )
            {
                stbl.AddRow(dT, 0);
                dT += dSampleTime;
            }

            dTotalTime += dTpre;
            while( dT < dTotalTime )
            {
                stbl.AddRow( dT, dU );
                dT += dSampleTime;
            }

            double dTpwm = Convert.ToDouble( nudTpwm.Value ) / 1000;
            double dFreq = Convert.ToDouble( nudPWMFreq.Value ) * 1000;
            dTotalTime += dTpwm;
            int iPeriods = Convert.ToInt32(dTpwm * dFreq);
            ArrayList alData = GetPWMData( dU );
            for (int i = 0; i < iPeriods; i++)
            {
                for (int j = 0; j < alData.Count; j++)
                {
                    stbl.AddRow(dT, Convert.ToDouble(alData[j]));
                    dT += dSampleTime;
                }
            }

            double dTidle = 2 * dTpre;
            dTotalTime += dTidle;
            while (dT < dTotalTime)
            {
                stbl.AddRow(dT, dU);
                dT += dSampleTime;
            }

            double dToff = dTidle;
            dTotalTime += dToff;
            while (dT < dTotalTime)
            {
                stbl.AddRow(dT, 0);
                dT += dSampleTime;
            }

            return stbl;
        }

        private ArrayList GetPWMData(double dU)
        {
            ArrayList al = new ArrayList();
            double dFreq = Convert.ToDouble(nudPWMFreq.Value * 1000);
            int iPoints = Convert.ToInt32(dSampleRate / dFreq);
            double dDuty = Convert.ToDouble( nudPWMDutyCycle.Value / 100 );
            int iHighPoints = Convert.ToInt32( iPoints * dDuty );
            int iLowPoints = iPoints - iHighPoints;

            for( int i = 0; i < iLowPoints; i ++ )
            {
                al.Add( 0 );
            }

            for (int i = 0; i < iHighPoints; i++)
            {
                al.Add(dU);
            }

            return al;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.ClearXLables();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("TPRE");
            xe2.InnerText = nudTpre.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TIDLE");
            xe2.InnerText = nudTidle.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TOFF");
            xe2.InnerText = nudToff.Value.ToString();
            xe1.AppendChild( xe2);
            xe2 = xmlDoc.CreateElement("TPWM");
            xe2.InnerText = nudTpwm.Value.ToString();
            xe1.AppendChild( xe2);
            xe2 = xmlDoc.CreateElement("PWMFREQ");
            xe2.InnerText = nudPWMFreq.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("PWMDUTYCYCLE");
            xe2.InnerText =  nudPWMDutyCycle.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U");
            xe2.InnerText = nudU.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild( xe2);
            xe2 = xmlDoc.CreateElement("TESTTIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild( xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "TPRE")
                {
                    nudTpre.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIDLE")
                {
                    nudTidle.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TOFF")
                {
                    nudToff.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TPWM")
                {
                    nudTpwm.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PWMFREQ")
                {
                    nudPWMFreq.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PWMDUTYCYCLE")
                {
                    nudPWMDutyCycle.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U")
                {
                    nudU.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTTIMES")
                {
                    nudTimes.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

            }
        }

        public double GetTotalTime()  //s
        {
            return Convert.ToDouble( nudTpre.Value * 2 + nudTpwm.Value + nudTidle.Value + nudToff.Value * 1000 ) / 1000 * Convert.ToInt32(nudTimes.Value) ;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (!m_sgIf.SupportARBSequence())
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("信号源不支持sequence模式");
                else
                    MessageBox.Show("Signal generator should support sequence");
                return false;
            }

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
            SetSampleRate();

            ArrayList alWaveNames = new ArrayList();
            ArrayList alWaveData = new ArrayList();

            ArrayList alWave_1 = new ArrayList();
            double dU = Convert.ToDouble(nudU.Value * nudAttn.Value / 100);
            double dTpre = Convert.ToDouble(nudTpre.Value) / 1000;
            int iPoints = Convert.ToInt32(dTpre / dSampleTime);
            for( int i = 0; i < iPoints; i ++ )
            {
                alWave_1.Add(0);
            }

            for (int i = 0; i < iPoints; i++)
            {
                alWave_1.Add(dU);
            }

            double dTpwm = Convert.ToDouble(nudTpwm.Value) / 1000;
            double dFreq = Convert.ToDouble(nudPWMFreq.Value) * 1000;
            int iPeriods = Convert.ToInt32(dTpwm * dFreq);
            ArrayList alDataTmp = GetPWMData(dU);
            for (int i = 0; i < iPeriods; i++)
            {
                for (int j = 0; j < alDataTmp.Count; j++)
                {
                    alWave_1.Add(Convert.ToDouble(alDataTmp[j]));
                }
            }
            alWaveData.Add(alWave_1);
            alWaveNames.Add("mypwm");

            ArrayList alWave_Idle = new ArrayList();
            double dTidle = Convert.ToDouble( nudTidle.Value ) / 1000;
            iPoints = Convert.ToInt32(dTidle / dSampleTime);
            int iRepeatTimes_Idle = 1000;
            iPoints /= iRepeatTimes_Idle;
            for (int i = 0; i < iPoints; i++)
            {
                alWave_Idle.Add(1);
            }
            alWaveData.Add(alWave_Idle);
            alWaveNames.Add("idle");

            ArrayList alWave_Off = new ArrayList();
            double dToff = Convert.ToDouble(nudToff.Value);
            iPoints = Convert.ToInt32(dToff / dSampleTime);
            int iRepeatTimes_Off = 1000;
            iPoints /= iRepeatTimes_Off;
            for (int i = 0; i < iPoints; i++)
            {
                alWave_Off.Add(0);
            }
            alWaveData.Add(alWave_Off);
            alWaveNames.Add("off");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("mypwm");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("idle");
            alPlayWaveRepeatTimes.Add(iRepeatTimes_Idle);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("off");
            alPlayWaveRepeatTimes.Add(iRepeatTimes_Off);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = dU;
            m_sgIf.SetACPower(dVpp, "VPP");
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

        private void nudTpre_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTidle_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudToff_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTpwm_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudPWMFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudPWMDutyCycle_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}