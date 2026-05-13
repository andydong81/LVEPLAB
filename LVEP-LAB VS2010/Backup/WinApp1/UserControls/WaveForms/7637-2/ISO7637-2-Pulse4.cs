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
    public partial class ISO7637_2_Pulse4 : UserControl
    {
        SgIf m_sgIf;
        double dSampleRate = 5000;
        double dSampleTime = 0.0002;  //s

        public ISO7637_2_Pulse4(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private SimpleTable GetWaveData()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dAttn = GetAttn();
            double dUB = Convert.ToDouble(nudUB.Value) * dAttn;
            double dUs = Convert.ToDouble(nudUs.Value) * dAttn;
            double dUa = Convert.ToDouble(nudUa.Value) * dAttn;
           
            double dT = 0;
            int iNum = Convert.ToInt32( Convert.ToDouble( nudT10.Value ) / dSampleTime / 1000 );
            double dV1 = dUB;
            double dV2 = dUB + dUs;
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow(dT, dV1 + (dV2-dV1) * ( Convert.ToDouble( i) / Convert.ToDouble( iNum)) );
                dT += (dSampleTime * 1000);
            }
            iNum = Convert.ToInt32( Convert.ToDouble( nudT7.Value ) / dSampleTime / 1000 );
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow(dT, dV2 );
                dT += (dSampleTime * 1000);
            }
            iNum = Convert.ToInt32( Convert.ToDouble( nudT8.Value ) / dSampleTime / 1000 );
            dV1 = dV2;
            dV2 = dUB + dUa;
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, dV1 + (dV2-dV1) / iNum * i );
                dT += (dSampleTime * 1000 );
            }
            iNum =  Convert.ToInt32( Convert.ToDouble( nudT9.Value ) / dSampleTime );  //单位是秒
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, dV2 );
                dT += (dSampleTime * 1000 );
            }
            iNum = Convert.ToInt32(Convert.ToDouble( nudT11.Value ) / dSampleTime / 1000 ); 
            dV1 = dV2;
            dV2 = dUB;
            for( int i = 0; i < iNum; i ++ )
            {
                stbl.AddRow( dT, dV1 + (dV2-dV1) / iNum * i );
                dT += (dSampleTime * 1000 );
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
            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUa.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLE");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T10");
            xe2.InnerText = nudT10.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("T11");
            xe2.InnerText = nudT11.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TSTART");
            xe2.InnerText = nudTstart.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TEND");
            xe2.InnerText = nudTend.Value.ToString();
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
                if (xe_1.Name == "UA")
                {
                    nudUa.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLE")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T10")
                {
                    nudT10.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "T11")
                {
                    nudT11.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TSTART")
                {
                    nudTstart.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TEND")
                {
                    nudTend.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()  //s
        {
            double dT = 0;

            dT += Convert.ToDouble(nudT10.Value);
            dT += Convert.ToDouble(nudT7.Value);
            dT += Convert.ToDouble(nudT8.Value);
            dT += Convert.ToDouble(nudT9.Value) * 1000;
            dT += Convert.ToDouble(nudT11.Value);

            dT *= Convert.ToDouble(nudTestCycles.Value);
            dT += Convert.ToDouble(nudTstart.Value * 1000M);
            dT += Convert.ToDouble(nudTend.Value * 1000M);

            return dT / 1000.0;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("ARB sequence not supported!");
                return false;
            }

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double dAttn = Convert.ToDouble( nudAttn.Value) / 100.0;
            double dUb = Convert.ToDouble(nudUB.Value) * dAttn; 
            ArrayList alData_Start = new ArrayList();
            int iNum = Convert.ToInt32(1.0 / dSampleTime);
            for (int i = 0; i < iNum; i++)
            {
                alData_Start.Add(dUb);
            }
            alWaveData.Add(alData_Start);
            alWaveNames.Add("poweron");

            SimpleTable stbl = GetWaveData();
            ArrayList alData = new ArrayList();
            for (int i = 0; i < stbl.RowCount; i++)
            {
                alData.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
            }
            alWaveData.Add(alData);
            alWaveNames.Add("mydata");

            ArrayList alData_End = new ArrayList();
            for (int i = 0; i < iNum; i++)
            {
                alData_End.Add(dUb);
            }
            alWaveData.Add(alData_End);
            alWaveNames.Add("poweroff");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("poweron");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudTstart.Value));
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
            {
                alPlayWaveNames.Add("mydata");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("poweroff");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudTend.Value));
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dUs = Convert.ToDouble(nudUs.Value ) * dAttn;
            m_sgIf.SetACPower( dUb + dUs, "VPP");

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

        private double GetTime()
        {
            double dT = 0;
            dT += Convert.ToDouble(nudTstart.Value) * 1000;
            dT += Convert.ToDouble(nudT10.Value);
            dT += Convert.ToDouble(nudT7.Value);
            dT += Convert.ToDouble(nudT8.Value);
            dT += Convert.ToDouble(nudT9.Value) * 1000;
            dT += Convert.ToDouble(nudT11.Value);
            dT += Convert.ToDouble(nudTend.Value) * 1000;

            return dT;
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

        private void nudUB_ValueChanged(object sender, EventArgs e)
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

        private void nudTestCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT10_ValueChanged(object sender, EventArgs e)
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

        private void nudT11_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTstart_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTend_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}