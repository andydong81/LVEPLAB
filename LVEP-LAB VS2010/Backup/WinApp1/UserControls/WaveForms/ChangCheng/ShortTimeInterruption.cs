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
    public partial class ChangChengShortTimeInterruption : UserControl
    {
        SgIf m_sgIf = null;
        Form progressForm1;
        ProgressBar bar1;

        public ChangChengShortTimeInterruption(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");

            if (strTestLevel == Const.ChangCheng.ShortTimeInterrupt.strSeveirty1)
            {
                stblData = new SimpleTable(3);
                stblData.AddRow(10, 100, 10);
                stblData.AddRow(200, 1000, 100);
                stblData.AddRow(2000, 10000, 1000);
                stblData.AddRow(20000, 100000, 10000);
                stblData.AddRow(200000, 2000000, 100000);
            }
            else if (strTestLevel == Const.ChangCheng.ShortTimeInterrupt.strSeveirty2)
            {
                stblData = new SimpleTable(3);
                stblData.AddRow(10, 100, 10);
                stblData.AddRow(200, 1000, 100);
                stblData.AddRow(2000, 200000, 1000);
                stblData.AddRow(300000, 2000000, 100000);
            }
            else
            {
                stblData = new SimpleTable(3);
                stblData.AddRow(10, 100, 10);
                stblData.AddRow(200, 1000, 100);
                stblData.AddRow(2000, 10000, 1000);
                stblData.AddRow(20000, 100000, 10000);
                stblData.AddRow(200000, 2000000, 100000);
            }

            this.Dock = DockStyle.Fill;
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void DrawWave()
        {
            double dV = Convert.ToDouble(nudV.Value * nudAttn.Value) / 100.0;
            double dTime = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.AddRow( 0, dV );
            dTime = 100;
            stbl.AddRow( dTime, dV );
            stbl.AddRow(dTime, 0);

            for (int i = 1; i <= 10; i++)
            {
                dTime += (10 * i);
                stbl.AddRow( dTime, 0 );
                stbl.AddRow( dTime, dV );
                dTime += 100;
                stbl.AddRow(dTime, dV);
                stbl.AddRow(dTime, 0);
            }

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

            xe2 = xmlDoc.CreateElement("VOLTAGE");
            xe2.InnerText = nudV.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STARTIME");
            xe2.InnerText = nudStartTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ENDTIME");
            xe2.InnerText = nudEndTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);

            for (int i = 0; i < stblData.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("DATA");
                xe2.InnerText = stblData.GetValue(i, 0).ToString() 
                                + "," + stblData.GetValue(i, 1).ToString()
                                + "," + stblData.GetValue(i, 2).ToString();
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

                if (xe_1.Name == "VOLTAGE")
                {
                    nudV.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "STARTIME")
                {
                    nudStartTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ENDTIME")
                {
                    nudEndTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "INTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DATA")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    double start = Convert.ToDouble(strs[0]);
                    double end = Convert.ToDouble(strs[1]);
                    double step = Convert.ToDouble(strs[2]);
                    stblData.AddRow(start, end, step);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return dTotalTime_us / 1E+6;
        }

        WaveForm m_wf;
        SimpleTable stblData = new SimpleTable(3);
        double dSampleRate = 1E+7;
        ArrayList alWave_10us_Low;
        ArrayList alWave_10us_High;
        ArrayList alWave_5ms_Low;
        ArrayList alWave_5ms_High;
        double dTotalTime_us = 0;
        double dInterval = 0;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf; 
            
            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("Sequence not supported");
                return false;
            }

#if false   // Only for test for repeate times
            dSampleRate = 1E+4;
            ArrayList alWaveOn = new ArrayList();
            for (int i = 0; i < 1000; i++)
            {
                alWaveOn.Add(1.0);
            }
            ArrayList alWaveOff = new ArrayList();
            for (int i = 0; i < 1000; i++)
            {
                alWaveOff.Add(0.0);
            }

            ArrayList alAnyWaves = new ArrayList();
            ArrayList alAnyWaveNames = new ArrayList();

            alAnyWaves.Add(alWaveOn);
            alAnyWaves.Add(alWaveOff);
            alAnyWaveNames.Add( "on100ms" );
            alAnyWaveNames.Add( "off100ms" );

            ArrayList alPlayWaveNames_1 = new ArrayList();
            ArrayList alPlayRepeatTimes_1 = new ArrayList();
            ArrayList alPlayMarkPoints_1 = new ArrayList();

            alPlayWaveNames_1.Add( "on100ms" );
            alPlayRepeatTimes_1.Add( 1 );
            alPlayMarkPoints_1.Add( 1 );

            alPlayWaveNames_1.Add( "off100ms" );
            alPlayRepeatTimes_1.Add( 9 );
            alPlayMarkPoints_1.Add( 1 );

            m_sgIf.SetSequence("myseq1", dSampleRate, alAnyWaves, alAnyWaveNames,
                    alPlayWaveNames_1, alPlayRepeatTimes_1, alPlayMarkPoints_1);

            double dV = Convert.ToDouble(nudV.Value * nudAttn.Value) / 100.0;
            m_sgIf.SetACPower(dV, "VPP");

            m_sgIf.PowerOn();
            return true;

#else
            dInterval = Convert.ToDouble(nudInterval.Value); // 秒

            alWave_10us_High = new ArrayList();
            for (int i = 0; i < 100; i++)
            {
                alWave_10us_High.Add( 1.0 );
            }
            alWave_10us_Low = new ArrayList();
            for( int i = 0; i < 100; i ++ )
            {
                alWave_10us_Low.Add( 0.0);
            }
            alWave_5ms_High = new ArrayList();
            for (int i = 0; i < 50000; i++)
            {
                alWave_5ms_High.Add(1.0);
            }
            alWave_5ms_Low = new ArrayList();
            for (int i = 0; i < 50000; i++)
            {
                alWave_5ms_Low.Add(0.0);
            }

            string name_Low_10us = "low10us";
            string name_High_10us = "high10us";
            string name_Low_5ms = "low5ms";
            string name_High_5ms = "high5ms";

            ArrayList alAnyWaves = new ArrayList();
            ArrayList alAnyWaveNames = new ArrayList();

            alAnyWaves.Add(alWave_10us_High);
            alAnyWaves.Add(alWave_10us_Low);
            alAnyWaves.Add(alWave_5ms_High);
            alAnyWaves.Add(alWave_5ms_Low);

            alAnyWaveNames.Add(name_High_10us);
            alAnyWaveNames.Add(name_Low_10us);
            alAnyWaveNames.Add(name_High_5ms);
            alAnyWaveNames.Add(name_Low_5ms);

            ArrayList alPlayWaveNames_1 = new ArrayList();
            ArrayList alPlayRepeatTimes_1 = new ArrayList();
            ArrayList alPlayMarkPoints_1 = new ArrayList();

            ArrayList alPlayWaveNames_2 = new ArrayList();
            ArrayList alPlayRepeatTimes_2 = new ArrayList();
            ArrayList alPlayMarkPoints_2 = new ArrayList();

            dTotalTime_us = Convert.ToDouble( nudStartTime.Value ) * 1E+6;
            int iTimes = Convert.ToInt32(nudStartTime.Value) / 200;
            int remain = Convert.ToInt32(nudStartTime.Value) % 200;
            int repeatNum = Convert.ToInt32( Convert.ToDouble( nudStartTime.Value ) / 0.005 );
            int repeatTime_Int = Convert.ToInt32(dInterval / 0.005);
            if (nudStartTime.Value > 0)
            {
                for (int i = 0; i < iTimes; i++)
                {
                    alPlayWaveNames_1.Add(name_High_5ms);
                    alPlayMarkPoints_1.Add(10);
                    alPlayRepeatTimes_1.Add(40000);

                    alPlayWaveNames_2.Add(name_Low_5ms);
                    alPlayMarkPoints_2.Add(10);
                    alPlayRepeatTimes_2.Add(40000);
                }
                if (remain > 0)
                {
                    alPlayWaveNames_1.Add(name_High_5ms);
                    alPlayMarkPoints_1.Add(10);
                    alPlayRepeatTimes_1.Add(remain*200);

                    alPlayWaveNames_2.Add(name_Low_5ms);
                    alPlayMarkPoints_2.Add(10);
                    alPlayRepeatTimes_2.Add(remain*200);
                }
            }

            for (int i = 0; i < stblData.RowCount; i++)
            {
                double step = Convert.ToDouble(stblData.GetValue( i, 2));
                double start = Convert.ToDouble( stblData.GetValue( i, 0));
                double end = Convert.ToDouble( stblData.GetValue( i, 1));

                while( start <= end )
                {
                    repeatNum = Convert.ToInt32( start / 10 );
                    alPlayWaveNames_1.Add(name_Low_10us);
                    alPlayMarkPoints_1.Add(10);
                    alPlayRepeatTimes_1.Add(repeatNum);
                    dTotalTime_us += start;

                    alPlayWaveNames_1.Add(name_High_5ms);
                    alPlayMarkPoints_1.Add(10);
                    alPlayRepeatTimes_1.Add(repeatTime_Int);
                    dTotalTime_us += dInterval * 1E+6;  // 10秒间隔，换算成微秒

                    alPlayWaveNames_2.Add(name_High_10us);
                    alPlayMarkPoints_2.Add(10);
                    alPlayRepeatTimes_2.Add(repeatNum);

                    alPlayWaveNames_2.Add(name_Low_5ms);
                    alPlayMarkPoints_2.Add(10);
                    alPlayRepeatTimes_2.Add(repeatTime_Int);

                    start += step;
                }
            }

            if (nudEndTime.Value > 0)
            {
                iTimes = Convert.ToInt32(nudEndTime.Value) / 200;
                remain = Convert.ToInt32(nudEndTime.Value) % 200;
                for (int i = 0; i < iTimes; i++)
                {
                    alPlayWaveNames_1.Add(name_High_5ms);
                    alPlayMarkPoints_1.Add(10);
                    alPlayRepeatTimes_1.Add(40000);

                    alPlayWaveNames_2.Add(name_Low_5ms);
                    alPlayMarkPoints_2.Add(10);
                    alPlayRepeatTimes_2.Add(40000);
                }
                if (remain > 0)
                {
                    alPlayWaveNames_1.Add(name_High_5ms);
                    alPlayMarkPoints_1.Add(10);
                    alPlayRepeatTimes_1.Add(remain*200);

                    alPlayWaveNames_2.Add(name_Low_5ms);
                    alPlayMarkPoints_2.Add(10);
                    alPlayRepeatTimes_2.Add(remain*200);
                }
                dTotalTime_us += Convert.ToDouble(nudEndTime.Value - 5) * 1E+6;
            }

            m_sgIf.SetSequence("myseq1", dSampleRate, alAnyWaves, alAnyWaveNames,
                                alPlayWaveNames_1, alPlayRepeatTimes_1, alPlayMarkPoints_1);
            m_sgIf.SetSequence_Port2("myseq2", dSampleRate, alAnyWaves, alAnyWaveNames,
                                alPlayWaveNames_2, alPlayRepeatTimes_2, alPlayMarkPoints_2);

            double dV = Convert.ToDouble( nudV.Value * nudAttn.Value ) / 100.0;
            m_sgIf.SetACPower(dV, "VPP");
            m_sgIf.SetPower_Port2(dV, "VPP");

            m_sgIf.ARBSync();
            m_sgIf.PowerOn();
            m_sgIf.PowerOn_Port2();

            if (nudStartTime.Value > 0)
            {
                progressForm1 = new Form();
                progressForm1.TopMost = true;
                progressForm1.Size = new Size(800, 70);
                progressForm1.StartPosition = FormStartPosition.CenterScreen;
                progressForm1.FormClosing +=new FormClosingEventHandler(progressForm1_FormClosing);
                bar1 = new ProgressBar();
                int powerOnTime = Convert.ToInt32(nudStartTime.Value);

                bar1.Maximum = powerOnTime;
                progressForm1.Text = "Power on ...";
                progressForm1.Controls.Add(bar1);
                bar1.Dock = DockStyle.Fill;
                timer1.Start();
                progressForm1.Show();
            }

            backgroundWorker1.RunWorkerAsync();
            return true;
#endif
        }

        private void progressForm1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        public void Stop()
        {
            timer1.Stop();
            m_wf.Finished(true);
            m_sgIf.PowerOff();
            m_sgIf.PowerOff_Port2();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }

        private void btnData_Click(object sender, EventArgs e)
        {
            ShortTimeIntDataDialogForm stiddf = new ShortTimeIntDataDialogForm(stblData);
            if (stiddf.ShowDialog() == DialogResult.OK)
            {
                stblData = stiddf.GetData();
            }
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

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            double iTotalTime = Convert.ToInt32( dTotalTime_us / 1E+6 ) * 10;
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if (i % 10 == 0)
                    backgroundWorker1.ReportProgress(i / 10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_sgIf.PowerOff_Port2();
            m_wf.Finished(e.Cancelled);
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }
    }
}