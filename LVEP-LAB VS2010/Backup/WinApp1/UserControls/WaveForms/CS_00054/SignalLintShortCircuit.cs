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
    public partial class CS00054_SignalLineShortCircuit : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleInterval = 0.0001; //Second
        double dSampleRate = 10000; // Hz

        Form progressForm1;
        ProgressBar bar1;

        public CS00054_SignalLineShortCircuit(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            waveChart2.SetYAxisTitle("U(V)");
            waveChart2.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        public void DrawWave()
        {
            DrawWave_1();
            DrawWave_2();
        }

        private void DrawWave_1()
        {
            SimpleTable stbl = new SimpleTable(2);

            double dTime = 0;
            for (int i = 0; i < 5; i++)
            {
                stbl.AddRow(dTime, 5);
                dTime += 1;
                stbl.AddRow(dTime, 5);
                stbl.AddRow(dTime, 0);
                dTime += 10;
                stbl.AddRow(dTime, 0);
            }

            waveChart1.SetXAxisTitle("Time");
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        private void DrawWave_2()
        {
            SimpleTable stbl = new SimpleTable(2);

            stbl.AddRow(0, 0);
            stbl.AddRow(0.5, 0);

            double dTime = 0.5;
            for (int i = 0; i < 5; i++)
            {
                stbl.AddRow(dTime, 5);
                dTime += 1;
                stbl.AddRow(dTime, 5);
                stbl.AddRow(dTime, 0);
                dTime += 5;
                stbl.AddRow(dTime, 0);
            }         

            waveChart1.SetXAxisTitle("Time");
            waveChart2.ClearLine();
            waveChart2.ShowLine(stbl);
            waveChart2.Refresh();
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


            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("PWMVOLTAGE");
            xe2.InnerText = nudPWMVoltage.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("PERIOD");
            xe2.InnerText = nudPeriod.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                switch (xe_1.Name)
                {
                    case "CYCLES":
                        nudCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "PWMVOLTAGE":
                        nudPWMVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "PERIOD":
                        nudPeriod.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;

                    default:
                        break;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudPeriod.Value * nudCycles.Value);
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

            //m_sgIf.ClearNonVolatile(1);
            //m_sgIf.ClearNonVolatile(2);

            DownLoadWave_1( );
            DownLoadWave_2( );

            m_sgIf.ARBSync();
            PowerOn( 1 );
            PowerOn( 2 );

            timer2.Interval = Convert.ToInt32( GetTotalTime() * 1000.0 );
            timer2.Start();
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private void DownLoadWave_1( )
        {
            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double dHighTime = 0.02;
            double dPeriod = Convert.ToDouble(nudPeriod.Value);
            ArrayList al_High = new ArrayList();
            ArrayList al_Low = new ArrayList();
            int num = Convert.ToInt32(dHighTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                al_High.Add(1.0);
                al_Low.Add(0.0);
            }

            alWaveData.Add(al_High);
            alWaveData.Add(al_Low);
            alWaveNames.Add("high");
            alWaveNames.Add("low");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            int iCycles = Convert.ToInt32(nudCycles.Value);
            for (int i = 0; i < iCycles; i++)
            {
                alPlayWaveNames.Add("high");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("low");
                int repeat = Convert.ToInt32((dPeriod - dHighTime) / dHighTime);
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("low");
            alPlayWaveRepeatTimes.Add(10);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq1", dSampleRate, alWaveData, alWaveNames,
                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = Convert.ToDouble(nudPWMVoltage.Value);
            SetPower(1, dVpp);
        }

        private void DownLoadWave_2()
        {
            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double dLowTime = 0.02;
            double dHighTime = 5;
            double dPeriod = Convert.ToDouble(nudPeriod.Value);
            ArrayList al_High = new ArrayList();
            ArrayList al_Low = new ArrayList();
            int num = Convert.ToInt32(dLowTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                al_Low.Add(0.0);
            }
            num = Convert.ToInt32(dHighTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                al_High.Add(1.0);
            }

            alWaveData.Add(al_High);
            alWaveData.Add(al_Low);
            alWaveNames.Add("high");
            alWaveNames.Add("low");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            int iCycles = Convert.ToInt32(nudCycles.Value);
            for (int i = 0; i < iCycles; i++)
            {
                alPlayWaveNames.Add("low");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("high");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("low");
                int repeat = Convert.ToInt32((dPeriod - dLowTime - dHighTime) / dLowTime);
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("low");
            alPlayWaveRepeatTimes.Add(10);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence_Port2("myseq2", dSampleRate, alWaveData, alWaveNames,
                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = Convert.ToDouble(nudPWMVoltage.Value);
            SetPower(2, dVpp);
        }

        private void SetPower(int iPort, double dVpp)
        {
            if (iPort == 1)
                m_sgIf.SetACPower(dVpp, "VPP");
            else if (iPort == 2)
                m_sgIf.SetPower_Port2(dVpp, "VPP");
        }

        private void PowerOn(int iPort)
        {
            if (iPort == 1)
                m_sgIf.PowerOn();
            else if (iPort == 2)
                m_sgIf.PowerOn_Port2();
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            m_sgIf.PowerOff_Port2();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32( dTotalTime * 10 );
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if( i % 10 == 0 )
                    backgroundWorker1.ReportProgress(i/10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_sgIf.PowerOff();
            m_sgIf.PowerOff_Port2();

            if (e.Cancelled)
            {
                timer2.Stop();
                m_wf.Finished(true);
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }

        private void nudU1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            bar1.Value++;
            if (bar1.Value >= bar1.Maximum)
            {
                timer1.Stop();
                bar1.Dispose();
                progressForm1.Dispose();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();

            m_sgIf.PowerOff();
            m_sgIf.PowerOff_Port2();

            m_wf.Finished(false);
        }

    }
}