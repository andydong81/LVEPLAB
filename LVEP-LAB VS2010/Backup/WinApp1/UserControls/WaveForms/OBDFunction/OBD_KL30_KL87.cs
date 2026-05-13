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
    public partial class OBD_KL30_KL87 : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleInterval = 0.0001; //Second
        double dSampleRate = 10000; // Hz

        double dAttn;
        double dU1, dU2;
        double dVpp;

        double dTVH = 0;

        double dFreq = 25; //Hz

        Form progressForm1;
        ProgressBar bar1;

        public OBD_KL30_KL87(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            waveChart2.SetYAxisTitle("U(V)");
            waveChart2.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            /*cbxTest.Items.Add("KL30: 14,0V -> 9,0V, Kl87 14V");
            cbxTest.Items.Add("KL87: 14,0V -> 9,0V, Kl30 14V");
            cbxTest.Items.Add("KL30: 14,0V -> 9,0V, Kl87 14V -> 9,0V");*/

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
            
            dAttn = Convert.ToDouble( nudAttn.Value ) / 100.0;
            dU1 = Convert.ToDouble( nudU1.Value ) * dAttn;
            dU2 = Convert.ToDouble( nudU2.Value ) * dAttn;

            stbl.AddRow(0, dU1);
            stbl.AddRow(500, dU1);
            stbl.AddRow(500, dU2);
            stbl.AddRow(1000, dU2);

            waveChart1.SetXAxisTitle("Time(ms)");
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        private void DrawWave_2()
        {
            SimpleTable stbl = new SimpleTable(2);

            double dV = Convert.ToDouble( nudPWMVoltage.Value );
            stbl.AddRow(0, dV);
            stbl.AddRow(50, dV);
            stbl.AddRow(50, 0);
            stbl.AddRow(100, 0);

            stbl.AddRow(800, 0);
            stbl.AddRow(800, dV);
            stbl.AddRow(850, dV);
            stbl.AddRow(850, 0);
            stbl.AddRow(900, 0);
            stbl.AddRow(900, dV);
            stbl.AddRow(950, dV);
            stbl.AddRow(950, 0);
            stbl.AddRow(1000, 0);                

            waveChart1.SetXAxisTitle("Time(ms)");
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

            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudU1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudU2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("PWMVOLTAGE");
            xe2.InnerText = nudPWMVoltage.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("POWERONTIME");
            xe2.InnerText = nudPowerOnTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("POWEROFFTIME");
            xe2.InnerText = nudPowerOffTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TVH");
            xe2.InnerText = cbxTVH.Text;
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
                    case "U1":
                        nudU1.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U2":
                        nudU2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "ATTN":
                        nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "CYCLES":
                        nudCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "PWMVOLTAGE":
                        nudPWMVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "POWERONTIME":
                        nudPowerOnTime.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "POWEROFFTIME":
                        nudPowerOffTime.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "TVH":
                        cbxTVH.Text = xe_1.InnerText;
                        break;

                    default:
                        break;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudPowerOnTime.Value) + 1 + GetPowerOffTime();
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

            if (cbxTVH.SelectedIndex < 0)
            {
                MessageBox.Show("Please select TVH");
                return false;
            }

            string tvh = cbxTVH.Items[cbxTVH.SelectedIndex].ToString();
            tvh = Utils.TrimEnd(tvh, "%");
            dTVH = Convert.ToDouble(tvh) / 100.0;

            //m_sgIf.ClearNonVolatile(1);
            //m_sgIf.ClearNonVolatile(2);

            DownLoadWave_1( );
            DownLoadWave_2( );

            m_sgIf.ARBSync();
            PowerOn( 1 );
            PowerOn( 2 );

            progressForm1 = new Form();
            progressForm1.Size = new Size(800, 70);
            progressForm1.StartPosition = FormStartPosition.CenterScreen;
            bar1 = new ProgressBar();
            int powerOnTime = Convert.ToInt32(nudPowerOnTime.Value);

            if (powerOnTime > 0)
            {
                bar1.Maximum = powerOnTime;
                progressForm1.Text = "Power on ...";
                progressForm1.Controls.Add(bar1);
                bar1.Dock = DockStyle.Fill;
                progressForm1.Show();
                timer1.Start();
            }

            timer2.Interval = Convert.ToInt32( GetTotalTime() * 1000.0 );
            timer2.Start();
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private void DownLoadWave_1( )
        {
            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double dPowerOnTime = Convert.ToDouble(nudPowerOnTime.Value);
            double dPowerOffTime = GetPowerOffTime();

            ArrayList al_High = new ArrayList();
            ArrayList al_Low = new ArrayList();
            ArrayList al_Square = new ArrayList();
            double dHighOrLowTime = 0.5;  //Second
            int num = Convert.ToInt32(dHighOrLowTime / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                al_High.Add( Convert.ToDouble( nudU1.Value ));
                al_Low.Add( Convert.ToDouble(nudU2.Value) );
            }
            for (int i = 0; i < num; i++)
            {
                al_Square.Add(Convert.ToDouble(nudU1.Value));
            }
            for (int i = 0; i < num; i++)
            {
                al_Square.Add(Convert.ToDouble(nudU2.Value));
            }

            alWaveData.Add(al_High);
            alWaveNames.Add("highl");
            alWaveData.Add(al_Low);
            alWaveNames.Add("lowl");
            alWaveData.Add( al_Square );
            alWaveNames.Add("square");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("highl");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOnTime / dHighOrLowTime));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("highl");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveNames.Add("lowl");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            /*alPlayWaveNames.Add("square");
            alPlayWaveRepeatTimes.Add(4);
            alPlayWaveMarkPoints.Add(10);*/

            alPlayWaveNames.Add("lowl");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32((dPowerOffTime +1) / dHighOrLowTime));
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq3", dSampleRate, alWaveData, alWaveNames,
                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            dU1 = Convert.ToDouble(nudU1.Value) * dAttn;
            dU2 = Convert.ToDouble(nudU2.Value) * dAttn;

            dVpp = (dU1 - dU2);
            SetPower(1, dVpp);
        }

        private void DownLoadWave_2()
        {
            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            alWaveNames.Add("low_2");
            ArrayList al_800ms = new ArrayList();
            int num = Convert.ToInt32(0.8 / dSampleInterval);
            for (int i = 0; i < num; i++)
            {
                al_800ms.Add(0.0);
            }
            alWaveData.Add(al_800ms);

            alWaveNames.Add( "tvh1" );
            ArrayList al_tvh = GetPulse(dTVH);
            alWaveData.Add(al_tvh);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            double dPowerOnTime = Convert.ToDouble( nudPowerOnTime.Value );
            num = Convert.ToInt32( dPowerOnTime / (1 / dFreq) );
            alPlayWaveNames.Add("tvh1");
            alPlayWaveRepeatTimes.Add(num);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("tvh1");
            alPlayWaveRepeatTimes.Add(2);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("low_2");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("tvh1");
            alPlayWaveRepeatTimes.Add(3);
            alPlayWaveMarkPoints.Add(10);

            double dPowerOffTime = GetPowerOffTime();
            num = Convert.ToInt32( dPowerOffTime / (1 / dFreq));
            if (num > 0)
            {
                alPlayWaveNames.Add("tvh1");
                alPlayWaveRepeatTimes.Add(num);
                alPlayWaveMarkPoints.Add(10);
            }

            m_sgIf.SetSequence_Port2("myseq2", dSampleRate, alWaveData, alWaveNames,
                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            dVpp = Convert.ToDouble(nudPWMVoltage.Value);
            SetPower(2, dVpp);
        }

        private double GetPowerOffTime()
        {
             return Convert.ToDouble(nudPowerOffTime.Value);
        }

        private ArrayList GetPulse(double dTVH )
        {
            double dTimeHigh = 1 / dFreq * dTVH;
            double dTimeLow = 1 / dFreq * ( 1 - dTVH );
            int numHigh = Convert.ToInt32(dTimeHigh / dSampleInterval);
            int numLow = Convert.ToInt32(dTimeLow / dSampleInterval);
            ArrayList al = new ArrayList();
            for (int i = 0; i < numLow; i++)
            {
                al.Add(0.0);
            }
            for (int i = 0; i < numHigh; i++)
            {
                al.Add(1.0);
            }

            return al;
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

        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100;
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