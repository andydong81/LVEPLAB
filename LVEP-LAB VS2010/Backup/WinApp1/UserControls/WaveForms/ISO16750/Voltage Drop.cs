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
    public partial class Voltage_Drop : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleRate = 200;
        double dSampleInterval = 0.005; //s

        public Voltage_Drop(string testLevel, string testSeverity)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            //DrawWave();

            if (testLevel == Const.ISO16750.VoltageDrop.TestLevel._12V)
            {
                if( testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeA )
                    nudUsmin.Value = 6M;
                else if( testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeB )
                    nudUsmin.Value = 8M;
                else if( testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeC )
                    nudUsmin.Value = 9M;
                else if( testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeD )
                    nudUsmin.Value = 10.5M;
            }
            else if( testSeverity == Const.ISO16750.VoltageDrop.TestLevel._24V )
            {
                if (testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeE)
                    nudUsmin.Value = 10M;
                else if (testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeF)
                    nudUsmin.Value = 16M;
                else if (testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeG)
                    nudUsmin.Value = 22M;
                else if (testSeverity == Const.ISO16750.VoltageDrop.Code.strCodeH)
                    nudUsmin.Value = 18M;
            }
        }

        private void nudStartFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudStopFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudSweepDuration_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nud1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public SimpleTable GetWaveData()
        {
            double dFallHoldingTime = Convert.ToDouble(nudFallHoldingTime.Value);
            double dStep = dSampleInterval;
            
            double dX = 0.0;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUsmin = Convert.ToDouble(nudUsmin.Value) * dAttn;
            double dStartTime = Convert.ToDouble(nudStartingTime.Value);
            double dUsminHodingTime = Convert.ToDouble(nudUsminHoldingTime.Value);
            double dDropPercent = Convert.ToDouble(nudDropPercentage.Value) / 100.0;
            double dEndingTime = Convert.ToDouble(nudEndingTime.Value);

            SimpleTable stbl = new SimpleTable(2);

            int iPeriods = 1;
            double dFallV = dUsmin * ( 1.0 - dDropPercent );
            while (true)
            {
                dX = AddData(dX, dStep, dFallV, dFallHoldingTime, stbl);
                dX = AddData(dX, dStep, dUsmin, dUsminHodingTime, stbl);

                iPeriods++;
                dFallV = dUsmin * (1.0 - (double)iPeriods * dDropPercent);
                if (dFallV < 0)
                    break;
            }

            return stbl;
        }

        public double GetPowerSupply()
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUsmin = Convert.ToDouble(nudUsmin.Value) * dAttn;
            return dUsmin;
        }

        private double AddData(double dX, double dStep, double dV, double dDuration, SimpleTable stbl)
        {
            double dTime = 0;
            while (true)
            {
                stbl.AddRow(dX, dV);
                dX += dStep;
                dTime += dStep;
                if (dTime > dDuration)
                    break;
            }
            return dX;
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

            xe2 = xmlDoc.CreateElement("USMIN");
            xe2.InnerText = nudUsmin.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DROPPERCENTAGE");
            xe2.InnerText = nudDropPercentage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FALLHODINGTIME");
            xe2.InnerText = nudFallHoldingTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("USMINHOLDINGTIME");
            xe2.InnerText = nudUsminHoldingTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STARTINGTIME");
            xe2.InnerText = nudStartingTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ENDINGTIME");
            xe2.InnerText = nudEndingTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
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

                if (xe_1.Name == "USMIN")
                {
                    nudUsmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DROPPERCENTAGE")
                {
                    nudDropPercentage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "FALLHODINGTIME")
                {
                    nudFallHoldingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "USMINHOLDINGTIME")
                {
                    nudUsminHoldingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "STARTINGTIME")
                {
                    nudStartingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ENDINGTIME")
                {
                    nudEndingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double startingTime = Convert.ToDouble(nudStartingTime.Value);
            double endingTime = Convert.ToDouble(nudEndingTime.Value);

            double dDropPercent = Convert.ToDouble(nudDropPercentage.Value);
            double fallingHoldTime = Convert.ToDouble(nudFallHoldingTime.Value);
            double UsminHoldTime = Convert.ToDouble(nudUsminHoldingTime.Value);

            int iPeriods = Convert.ToInt32( 100.0 / dDropPercent);
            return startingTime
                   + (iPeriods * (fallingHoldTime + UsminHoldTime)) * Convert.ToInt32(nudTestCycles.Value)
                   + endingTime;
        }

        SimpleTable stblData;
        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf)
        {
            m_sgIf = sg;
            m_wf = wf;

            SimpleTable stblData = GetWaveData();
            if (stblData.RowCount >= 65535)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("点数太多(" + stblData.RowCount + ")");
                else
                    MessageBox.Show("Too many points (" + stblData.RowCount + ")");

                return false;
            }
            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("ARB Sequence not supported!");
                return false;
            }

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            ArrayList al_Start = new ArrayList();
            int iNum = Convert.ToInt32( 1.0 / dSampleInterval);
            double dUSmin = GetPowerSupply();
            for (int i = 0; i < iNum; i++)
            {
                al_Start.Add(dUSmin);
            }
            alWaveData.Add( al_Start );
            alWaveNames.Add( "start" );

            ArrayList al_Data = new ArrayList();
            for (int i = 0; i < stblData.RowCount; i++)
            {
                al_Data.Add( Convert.ToDouble(stblData.GetValue( i, 1)));
            }
            alWaveData.Add( al_Data );
            alWaveNames.Add( "mydata" );

            ArrayList al_End = new ArrayList();
            for( int i = 0; i < iNum; i ++ )
            {
                al_End.Add( dUSmin );
            }
            alWaveData.Add( al_End );
            alWaveNames.Add( "stop" );

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add( "start" );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32( nudStartingTime.Value ));
            alPlayWaveMarkPoints.Add( 10 );
            for( int i = 0; i < Convert.ToInt32( nudTestCycles.Value); i ++ )
            {
                alPlayWaveNames.Add( "mydata" );
                alPlayWaveRepeatTimes.Add( 1 );
                alPlayWaveMarkPoints.Add( 10 );
            }
            alPlayWaveNames.Add( "stop" );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(nudEndingTime.Value));
            alPlayWaveMarkPoints.Add( 10 );

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            m_sgIf.SetACPower(dUSmin, "VPP");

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

            double totalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(totalTime * 10);
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if( (i % 10 == 0) )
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
    }
}