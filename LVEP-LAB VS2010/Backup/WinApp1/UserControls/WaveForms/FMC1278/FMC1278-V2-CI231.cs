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
    public partial class FMC1278_V2_CI231 : Form
    {
        SgIf m_sgIf = null;
        double dSampleInterval = 0.0002; //Second
        double dSampleRate = 5000; // Hz

        double dUb = 24;
        double dUs = -12;
        double dUa = -7;

        double dTPre = 10;
        double dT7 = 0.05;
        double dT8 = 0.05;
        double dT9 = 10;
        double dT10 = 0.01;
        double dT11 = 0.1;
        double dTDelay = 50;

        double dAttn = 0.3;

        public FMC1278_V2_CI231( string testLevel )
        {
            InitializeComponent();

            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        private void CalcParms()
        {
            dUb = Convert.ToDouble(nudUb.Value);
            dUs = Convert.ToDouble(nudUs.Value);
            dUa = Convert.ToDouble(nudUa.Value);

            dTPre = Convert.ToDouble(nudTpre.Value);
            dT7 = Convert.ToDouble(nudT7.Value) / 1000;
            dT8 = Convert.ToDouble(nudT8.Value) / 1000;
            dT9 = Convert.ToDouble(nudT9.Value);
            dT10 = Convert.ToDouble(nudT10.Value) / 1000;
            dT11 = Convert.ToDouble(nudT11.Value) / 1000;

            dTDelay = Convert.ToDouble(nudTint.Value) - dTPre;
            dAttn = Convert.ToDouble(nudAttn.Value) / 100;
        }

        public SimpleTable GetWaveData()
        {
            CalcParms();
            SimpleTable stbl = new SimpleTable(2);
            double dU1 = dUb * dAttn;
            double dU2 = (dUb + dUs) * dAttn;
            double dU3 = (dUb + dUa) * dAttn;
            double dT = 0;
            
            int iNum = Convert.ToInt32( dT10 / dSampleInterval );
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, Utils.GetLevel( i, 0, iNum-1, dU1, dU2, false, false));
                dT += dSampleInterval;
            }
            iNum = Convert.ToInt32( dT7 / dSampleInterval );
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, dU2 );
                dT += dSampleInterval;
            }
            iNum = Convert.ToInt32( dT8 / dSampleInterval );
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, Utils.GetLevel( i, 0, iNum-1, dU2, dU3, false, false ));
                dT += dSampleInterval;
            }
            iNum = Convert.ToInt32( dT9 / dSampleInterval );
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, dU3 );
                dT += dSampleInterval;
            }
            iNum = Convert.ToInt32( dT11 / dSampleInterval );
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, Utils.GetLevel( i, 0, iNum-1, dU3, dU1, false, false ));
                dT += dSampleInterval;
            }

            return stbl;
        }

        public void DrawWave()
        {
            CalcParms();

            SimpleTable stbl = new SimpleTable(2);
            double dT = 0;
            int iNum = 2000;
            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, dUb * dAttn);
                dT += dSampleInterval;
            }

            SimpleTable stbl_1 = GetWaveData();
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                stbl.AddRow(dT, Convert.ToDouble(stbl_1.GetValue(i, 1)));
                dT += dSampleInterval;
            }

            iNum = 2000;
            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, dUb * dAttn);
                dT += dSampleInterval;
            }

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

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUs.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TPRE");
            xe2.InnerText = nudTpre.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TINT");
            xe2.InnerText = nudTint.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T7");
            xe2.InnerText = nudT7.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T8");
            xe2.InnerText = nudT8.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T9");
            xe2.InnerText = nudT9.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T10");
            xe2.InnerText = nudT10.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T11");
            xe2.InnerText = nudT11.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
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
                if (xe_1.Name == "US")
                {
                    nudUs.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UA")
                {
                    nudUa.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TPRE")
                {
                    nudTpre.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TINT")
                {
                    nudTint.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "T9")
                {
                    nudT9.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T10")
                {
                    nudT10.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T11")
                {
                    nudT11.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double dT = (Convert.ToDouble( nudT7.Value ) / 1000.0);
            dT += (Convert.ToDouble(nudT8.Value) / 1000.0);
            dT += (Convert.ToDouble(nudT9.Value) / 1000.0);
            dT += (Convert.ToDouble(nudT10.Value) / 1000.0);
            dT += (Convert.ToDouble(nudT11.Value) / 1000.0);
            dT += Convert.ToDouble(nudTint.Value);

            return dT * Convert.ToDouble(nudTestCycles.Value) + Convert.ToInt32(nudTpre.Value);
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

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            ArrayList alData_PreWarm = new ArrayList();
            for (int i = 0; i < 1000; i++)
            {
                alData_PreWarm.Add(dAttn * dUb);
            }

            alWaveNames.Add( "prewarm" );
            alWaveData.Add(alData_PreWarm);

            SimpleTable stbl = GetWaveData();
            ArrayList alData_wave = new ArrayList();
            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dLevel = dAttn * Convert.ToDouble(stbl.GetValue(i, 1));
                alData_wave.Add(dLevel);
            }

            alWaveNames.Add("mywave");
            alWaveData.Add(alData_wave);

            ArrayList alData_Int = new ArrayList();
            for (int i = 0; i < 1000; i++)
            {
                alData_Int.Add(dAttn * dUb);
            }

            alWaveNames.Add("myint");
            alWaveData.Add(alData_Int);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("prewarm");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTPre / dSampleInterval / alData_PreWarm.Count));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("mywave");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("myint");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTDelay / dSampleInterval / alData_Int.Count));
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dV = Math.Abs(dUs) * dAttn;
            m_sgIf.SetACPower(dV, "VPP");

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

        private void nudUs_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUa_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTpre_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTint_ValueChanged(object sender, EventArgs e)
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

        private void nudT9_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT10_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT11_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

    }
}