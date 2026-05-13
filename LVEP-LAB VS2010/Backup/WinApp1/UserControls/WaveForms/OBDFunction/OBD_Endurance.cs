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
    public partial class OBD_Endurance : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleInterval = 0.0002; //Second
        double dSampleRate = 5000; // Hz

        double dAttn;
        double dVpp;

        double dFreq = 25; //Hz
        int iTestCycels = 0;

        Form progressForm1;
        ProgressBar bar1;
        double[] dDropV = new double[14] { 13.5, 13, 12.5, 12, 11.5, 11, 10.5, 10, 9.5, 9, 14.5, 15, 15.5, 15.9 };
        //double[] dDropV = new double[3] { 13.5, 13, 12.5 };

        public OBD_Endurance(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            waveChart2.SetYAxisTitle("U(V)");
            waveChart2.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            cbxTest.Items.Add( "t_low=0.01,TVH=10%" );
            cbxTest.Items.Add( "t_low=0.01,TVH=15%" );
            cbxTest.Items.Add( "t_low=0.01,TVH=50%" );
            cbxTest.Items.Add( "t_low=0.01,TVH=86%" );

            cbxTest.Items.Add( "t_low=0.1,TVH=10%" );
            cbxTest.Items.Add( "t_low=0.1,TVH=15%" );
            cbxTest.Items.Add( "t_low=0.1,TVH=50%" );
            cbxTest.Items.Add( "t_low=0.1,TVH=86%" );

            cbxTest.Items.Add( "t_low=0.5,TVH=10%" );
            cbxTest.Items.Add( "t_low=0.5,TVH=15%" );
            cbxTest.Items.Add( "t_low=0.5,TVH=50%" );
            cbxTest.Items.Add( "t_low=0.5,TVH=86%" );

            cbxTest.Items.Add( "t_low=1,TVH=10%" );
            cbxTest.Items.Add( "t_low=1,TVH=15%" );
            cbxTest.Items.Add( "t_low=1,TVH=50%" );
            cbxTest.Items.Add( "t_low=1,TVH=86%" );

            cbxTest.Items.Add( "t_low=10,TVH=10%" );
            cbxTest.Items.Add( "t_low=10,TVH=15%" );
            cbxTest.Items.Add( "t_low=10,TVH=50%" );
            cbxTest.Items.Add( "t_low=10,TVH=86%" );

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
            dAttn = Convert.ToDouble( nudAttn.Value ) / 100.0;
            double dRefLevel = 14 * dAttn;
            double[] dLevel = new double[dDropV.Length];
            for (int i = 0; i < dLevel.Length; i++)
            {
                dLevel[i] = dAttn * dDropV[i];
            }
            stbl.AddRow( 0, dRefLevel);
            stbl.AddRow( 10, dRefLevel );
            dTime = 10;
            for (int i = 0; i < dLevel.Length; i++)
            {
                stbl.AddRow(dTime, dLevel[i]);
                dTime += 1;
                stbl.AddRow(dTime, dLevel[i]);
                stbl.AddRow(dTime, dRefLevel);
                dTime += 10;
                stbl.AddRow(dTime, dRefLevel);
            }
            stbl.AddRow(dTime, dRefLevel);
            dTime += 10;
            stbl.AddRow(dTime, dRefLevel);
            
            waveChart1.SetXAxisTitle("Time");
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        private void DrawWave_2()
        {
            SimpleTable stbl = new SimpleTable(2);

            double dV = Convert.ToDouble( nudPWMVoltage.Value );
            double dTime = 0;
            for (int i = 0; i < 10; i++)
            {
                stbl.AddRow( dTime, 0.0);
                dTime += 10;
                stbl.AddRow(dTime, 0.0);
                stbl.AddRow(dTime, dV);
                dTime += 1;
                stbl.AddRow(dTime, dV);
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

            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudU1.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("TMORM");
            xe2.InnerText = nudTnorm.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTTYPE");
            xe2.InnerText = cbxTest.Text;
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
                    case "TMORM":
                        nudTnorm.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "TESTTYPE":
                        cbxTest.Text = xe_1.InnerText;
                        break;

                    default:
                        break;
                }
            }
        }
        
        public double GetTotalTime()
        {
            double powerOnTime = Convert.ToDouble(nudPowerOnTime.Value);
            double signalTime = (dTLow + dTnorm) * dDropV.Length * iTestCycels;
            return Convert.ToDouble(powerOnTime + signalTime);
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

            if (cbxTest.SelectedIndex < 0)
            {
                MessageBox.Show("Please selecte a test!");
                return false;
            }

            //m_sgIf.ClearNonVolatile(1);
            //m_sgIf.ClearNonVolatile(2);

            iTestCycels = Convert.ToInt32(nudCycles.Value);
            DownLoadWave_1( );
            DownLoadWave_2( );

            m_sgIf.ARBSync();
            PowerOn( 1 );
            PowerOn( 2 );

            progressForm1 = new Form();
            progressForm1.Size = new Size(800, 70);
            progressForm1.StartPosition = FormStartPosition.CenterScreen;
            bar1 = new ProgressBar();
            int powerOnTime = 0;

            if (powerOnTime > 0)
            {
                bar1.Maximum = powerOnTime;
                progressForm1.Text = "Power on ...";
                progressForm1.Controls.Add(bar1);
                bar1.Dock = DockStyle.Fill;
                progressForm1.Show();
                timer1.Start();
            }

            timer2.Interval = Convert.ToInt32( GetTotalTime() * 1000 );
            timer2.Start();
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        double dTLow = 0, dTVH = 0, dTnorm = 90;
        private void DownLoadWave_1( )
        {
            string[] strs = cbxTest.Text.Split( ',' );
            string[] strs_1 = strs[0].Split( '=' );
            dTLow = Convert.ToDouble( strs_1[1] );
            strs_1 = strs[1].Split( '=' );
            dTVH = Convert.ToDouble( strs_1[1].TrimEnd( "%".ToCharArray() )) / 100.0;
            dTnorm = Convert.ToDouble( nudTnorm.Value );
            dAttn = Convert.ToDouble( nudAttn.Value ) / 100.0;

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            alWaveNames.Add( "interv_1" );  // 1秒1个
            ArrayList alInterval = new ArrayList();
            int num = Convert.ToInt32( dSampleRate );
            for( int i = 0; i < num; i ++ )
            {
                alInterval.Add( 14.0 );
            }
            alWaveData.Add( alInterval );
            
            ArrayList[] alLow = new ArrayList[dDropV.Length];
            for( int i = 0; i < alLow.Length; i ++ )
            {
                alWaveNames.Add( "pulse_" + (i+1) );
                alLow[i] = new ArrayList();
                num = Convert.ToInt32( dTLow / dSampleInterval );
                for( int j = 0; j < num; j ++ )
                {
                    alLow[i].Add( dDropV[i] );
                }
                alWaveData.Add( alLow[i] );
            }

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("interv_1");
            num = Convert.ToInt32(nudPowerOnTime.Value);
            alPlayWaveRepeatTimes.Add(num);
            alPlayWaveMarkPoints.Add(10);
            double dTotalTime = num;

            for (int i = 0; i < iTestCycels; i++)
            {
                for (int j = 0; j < dDropV.Length; j++)
                {
                    alPlayWaveNames.Add( "pulse_" + (j+1));
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);

                    dTotalTime += dTLow;

                    alPlayWaveNames.Add("interv_1");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTnorm));
                    alPlayWaveMarkPoints.Add(10);

                    dTotalTime += dTnorm;
                }
            }

            alPlayWaveNames.Add("interv_1");
            alPlayWaveRepeatTimes.Add(20);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq1", dSampleRate, alWaveData, alWaveNames,
                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            if (dDropV.Length >= 14)
            {
                dVpp = (dDropV[13] - dDropV[9]) * dAttn;
            }
            else
                dVpp = 2;

            SetPower(1, dVpp);
        }

        private void DownLoadWave_2()
        {
            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double dPulseWidth = 1.0 / dFreq;
            alWaveNames.Add("pulse");
            ArrayList alPulse = new ArrayList();
            int num = Convert.ToInt32( 1.0 / dFreq / dSampleInterval);
            int numHigh = Convert.ToInt32( num * dTVH );
            int numLow = Convert.ToInt32( num * (1 - dTVH));
            for (int i = 0; i < numLow; i++)
            {
                alPulse.Add(0.0);
            }
            for (int i = 0; i < numHigh; i++)
            {
                alPulse.Add(1.0);
            }
            alWaveData.Add(alPulse);

            alWaveNames.Add( "interv_2" );
            ArrayList alInterv = new ArrayList();
            num = Convert.ToInt32( 0.8 / dSampleInterval );
            for( int i = 0; i < num; i ++ )
            {
                alInterv.Add( 0.0 );
            }
            alWaveData.Add( alInterv );

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("pulse");
            double dPowerOnTime = Convert.ToDouble( nudPowerOnTime.Value );
            alPlayWaveRepeatTimes.Add(Convert.ToInt32( dPowerOnTime / dPulseWidth) );
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < (iTestCycels * dDropV.Length); i++)
            {
                alPlayWaveNames.Add("interv_2");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                double pulseTime = dTLow + dTnorm - 0.8;
                double dNum = pulseTime / dPulseWidth;
                int numPulse = GetInteger(dNum);

                alPlayWaveNames.Add("pulse");
                alPlayWaveRepeatTimes.Add( numPulse );
                alPlayWaveMarkPoints.Add(10);
                double dTimeChip = pulseTime - dPulseWidth * numPulse;
                if( dTimeChip >= dSampleInterval )
                {
                    ArrayList alChip = GetChipData(dTimeChip);
                    alWaveNames.Add("chip" + (i + 1));
                    alWaveData.Add(alChip);
                    alPlayWaveNames.Add("chip" + (i + 1));
                    alPlayWaveRepeatTimes.Add( 1 );
                    alPlayWaveMarkPoints.Add(10);
                }
            }

            alPlayWaveNames.Add("pulse");
            num = Convert.ToInt32(20 / dPulseWidth );
            alPlayWaveRepeatTimes.Add(num);
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence_Port2("myseq2", dSampleRate, alWaveData, alWaveNames,
                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            dVpp = Convert.ToDouble(nudPWMVoltage.Value);
            SetPower(2, dVpp);
        }

        private int GetInteger(double val)
        {
            string val_1 = val.ToString("#0.00");
            string[] strs = val_1.Split('.');
            return Convert.ToInt32(strs[0]);
        }

        private ArrayList GetChipData(double time)
        {
            ArrayList alPulse = new ArrayList();
            double dPulseWidth = 1.0 / dFreq;
            int num = Convert.ToInt32(1.0 / dFreq / dSampleInterval);
            int numHigh = Convert.ToInt32( num * dTVH );
            int numLow = Convert.ToInt32( num * (1 - dTVH));
            for (int i = 0; i < numLow; i++)
            {
                alPulse.Add(0.0);
            }
            for (int i = 0; i < numHigh; i++)
            {
                alPulse.Add(1.0);
            }

            num = Convert.ToInt32(time / dPulseWidth * num);
            ArrayList alChip = new ArrayList();
            for (int i = 0; i < num; i++)
            {
                alChip.Add((double)alPulse[i]);
            }
            return alChip;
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
            timer2.Stop();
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

            m_wf.Finished( false );
        }

    }
}