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
using LFILAB.WaveForms;

namespace LFILAB
{
    public partial class Starting_profile : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleRate = 5000;
        double dSampleInterval = 0.0002;

        public Starting_profile(string testLevel, string testSeverity)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            this.Dock = DockStyle.Fill;
            //DrawWave();


            if (testLevel == Const.ISO16750.StartingProfile.TestLevel._12V)
            {
                if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel1)
                {
                    nudUs6.Value = 8M;
                    nudUs.Value = 9.5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 40M;
                }
                else if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel2)
                {
                    nudUs6.Value = 4.5M;
                    nudUs.Value = 6.5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 10000M;
                    nudTr.Value = 100M;
                }
                else if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel3)
                {
                    nudUs6.Value = 3M;
                    nudUs.Value = 5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 100M;
                }
                else if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel4)
                {
                    nudUs6.Value = 6M;
                    nudUs.Value = 6.5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 10000M;
                    nudTr.Value = 100M;
                }
            }
            else if (testLevel == Const.ISO16750.StartingProfile.TestLevel._24V)
            {
                if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel1)
                {
                    nudUs6.Value = 10M;
                    nudUs.Value = 20M;
                    nudTf.Value = 10M;
                    nudT6.Value = 50M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 40M;
                }
                else if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel2)
                {
                    nudUs6.Value = 8M;
                    nudUs.Value = 15M;
                    nudTf.Value = 10M;
                    nudT6.Value = 50M;
                    nudT7.Value = 50M;
                    nudT8.Value = 10000M;
                    nudTr.Value = 100M;
                }
                else if (testSeverity == Const.ISO16750.StartingProfile.TestSeverity.strLevel3)
                {
                    nudUs6.Value = 6M;
                    nudUs.Value = 10M;
                    nudTf.Value = 10M;
                    nudT6.Value = 50M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 40M;
                }
            }
        }

        private void nudUA_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUs_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUs6_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nuda_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTf_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTr_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT6_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT7_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT8_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUsin_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public SimpleTable GetWaveData()
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUs = Convert.ToDouble(nudUs.Value) * dAttn;
            double dUs6 = Convert.ToDouble(nudUs6.Value) * dAttn;
            double dUB = Convert.ToDouble(nudUB.Value) * dAttn;
            double dSineAmpl = Convert.ToDouble(nudSineVpp.Value) / 2.0 * dAttn;
            double dSineRef = dUs + dSineAmpl;
            double dSineF = Convert.ToDouble(nuda.Value);   //Hz

            //double dTStarting = Convert.ToDouble(nudStartingTime.Value);
            double dTf = Convert.ToDouble(nudTf.Value);
            double dT6 = Convert.ToDouble(nudT6.Value);
            double dT7 = Convert.ToDouble(nudT7.Value);
            double dT8 = Convert.ToDouble(nudT8.Value); // Sine
            double dTr = Convert.ToDouble(nudTr.Value);
            //double dTEnding = Convert.ToDouble(nudEndingTime.Value);

            double dTotalTime = dTf + dT6 + dT7 + dT8 + dTr;

            double dLimitre_1 = dTf;
            double dLimitre_2 = dTf + dT6;
            double dLimitre_3 = dTf + dT6 + dT7;
            double dLimitre_4 = dTf + dT6 + dT7 + dT8;
            double dLimitre_5 = dTf + dT6 + dT7 + dT8 + dTr;

            int iPoints = Convert.ToInt32( (dTotalTime/1000.0) / dSampleInterval );
            double dStep = dSampleInterval * 1000.0;
            double dSlope1 = (dUs6 - dUB) / dTf;
            double dSlope2 = 0;
            double dSlope3 = (dSineRef - dUs6) / dT7;
            double dSlope4 = (dUB - dSineRef) / dTr;

            SimpleTable stbl = new SimpleTable(2);
            double dT = 0.0, dY = 0.0;
            for (int i = 0; i < iPoints; i++)
            {
                dT = dStep * (double)i;
                if (dT < dLimitre_1)
                    dY = dUB + dSlope1 * dT;
                else if (dT < dLimitre_2)
                    dY = dUs6;
                else if (dT < dLimitre_3)
                    dY = dUs6 + dSlope3 * (dT - dLimitre_2);
                else if (dT < dLimitre_4)
                {
                    dY = -dSineAmpl * Math.Sin(2 * Math.PI * dSineF * (dT - dLimitre_3) / 1000.0) + dSineRef;
                }
                else if (dT < dLimitre_5)
                    dY = dSineRef + dSlope4 * (dT - dLimitre_4);

                stbl.AddRow(dT, dY);
            }

            return stbl;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUB.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUs.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("US6");
            xe2.InnerText = nudUs6.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("A");
            xe2.InnerText = nuda.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TF");
            xe2.InnerText = nudTf.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T6");
            xe2.InnerText = nudT6.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T7");
            xe2.InnerText = nudT7.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T8");
            xe2.InnerText = nudT8.Value.ToString();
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

            xe2 = xmlDoc.CreateElement("SINEVPP");
            xe2.InnerText = nudSineVpp.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UB")
                {
                    nudUB.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "US")
                {
                    nudUs.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "US6")
                {
                    nudUs6.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "A")
                {
                    nuda.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TF")
                {
                    nudTf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TR")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "T6")
                {
                    nudT6.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "T7")
                {
                    nudT7.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "T8")
                {
                    nudT8.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "SINEVPP")
                {
                    nudSineVpp.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        private void nudStartingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudEndingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public double GetTotalTime()
        {
            double dTStarting = Convert.ToDouble(nudStartingTime.Value);

            double dTf = Convert.ToDouble(nudTf.Value);
            double dT6 = Convert.ToDouble(nudT6.Value);
            double dT7 = Convert.ToDouble(nudT7.Value);
            double dT8 = Convert.ToDouble(nudT8.Value); // Sine
            double dTr = Convert.ToDouble(nudTr.Value);

            double dTEnding = Convert.ToDouble(nudEndingTime.Value);

            double dWaveTime = (dTf + dT6 + dT7 + dT8 + dTr) / 1000.0;
            dWaveTime *= Convert.ToDouble(nudTestCycles.Value);
            return dTStarting + dWaveTime + dTEnding;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf)
        {
            m_sgIf = sg;
            m_wf = wf;

            SimpleTable stbl_Data = GetWaveData();
            if (stbl_Data.RowCount >= 65535)
            {
                MessageBox.Show("Too many points! (" + stbl_Data.RowCount + ")");
                return false;
            }

            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("ARB sequence not supported!");
                return false;
            }

            double dAttn = GetAttn();
            double dUB = Convert.ToDouble( nudUB ) * dAttn;

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveName = new ArrayList();

            ArrayList alStart = new ArrayList();
            int iNum = Convert.ToInt32( 1.0 / dSampleInterval );
            for( int i = 0; i < iNum; i ++ )
            {
                alStart.Add(dUB);
            }
            alWaveData.Add( alStart );
            alWaveName.Add( "start" );

            ArrayList alData = new ArrayList();
            for( int i = 0; i < stbl_Data.RowCount; i ++ )
            {
                alData.Add( Convert.ToDouble( stbl_Data.GetValue( i, 1)));
            }
            alWaveData.Add( alData );
            alWaveName.Add( "mydata" );

            ArrayList alEnd = new ArrayList();
            for( int i = 0; i < iNum; i ++ )
            {
                alEnd.Add(dUB);
            }
            alWaveData.Add( alEnd );
            alWaveName.Add( "stop" );

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add( "start" );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32( nudStartingTime.Value));
            alPlayWaveMarkPoints.Add( 10 );

            for( int i = 0; i < nudTestCycles.Value; i ++ )
            {
                alPlayWaveNames.Add( "mydata" );
                alPlayWaveRepeatTimes.Add( 1 );
                alPlayWaveMarkPoints.Add( 10 );
            }

            alPlayWaveNames.Add( "stop" );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(nudEndingTime.Value));
            alPlayWaveMarkPoints.Add( 10 );

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveName,
                    alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = dAttn * Convert.ToDouble(nudUB.Value - nudUs6.Value);
            m_sgIf.SetACPower(dVpp, "VPP");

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
            for( int i = 0; i < iTotalTime; i ++ )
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

        private void nudSineVpp_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

    }
}