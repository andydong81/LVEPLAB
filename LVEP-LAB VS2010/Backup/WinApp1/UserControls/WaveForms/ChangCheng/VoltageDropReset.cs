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
    public partial class CCVoltageDropReset : UserControl
    {
        SgIf m_sgIf = null;

        public CCVoltageDropReset(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");

            if (strTestLevel == Const.ChangCheng.PowerSupply.str_12V )
            {
                cbxPowerSystem.Text = "12V";
            }
            else if (strTestLevel == Const.ChangCheng.PowerSupply.str_24V )
            {
                cbxPowerSystem.Text = "24V";
            }
            this.Dock = DockStyle.Fill;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public SimpleTable GetWaveData()
        {
            double dFallHoldingTime = Convert.ToDouble(nudFallHoldingTime.Value);
            double dStep = 0.005;

            double dX = 0.0;
            double dUsmin = Convert.ToDouble(nudUsmin.Value);
            double dStartTime = 20;
            double dUsminHodingTime = Convert.ToDouble(nudUsminHoldingTime.Value);
            double dDropPercent = Convert.ToDouble(nudDropPercentage.Value) / 100.0;
            double dEndingTime = 30;
            SimpleTable stbl = new SimpleTable(2);

            int iPeriods = 1;
            double dFallV = dUsmin * (1.0 - dDropPercent);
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

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = cbxPowerSystem.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCELINTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("USMIN");
            xe2.InnerText = nudUsmin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("DROPPERCENTAGE");
            xe2.InnerText = nudDropPercentage.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FALLINGHOLDTIME");
            xe2.InnerText = nudFallHoldingTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USMINHOLDTIME");
            xe2.InnerText = nudUsminHoldingTime.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "POWERSUPPLY")
                {
                    cbxPowerSystem.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCELINTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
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
                if (xe_1.Name == "FALLINGHOLDTIME")
                {
                    nudFallHoldingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "USMINHOLDTIME")
                {
                    nudUsminHoldingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return 15 * 20 + 15;
        }

        WaveForm m_wf;
        int iCurCyle;
        int iTotalCycles;
        int iCycleInterval;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            iCurCyle = 0;
            iTotalCycles = Convert.ToInt32( nudTestCycles.Value);
            iCycleInterval = Convert.ToInt32(nudInterval.Value);

            double voltage = 0;
            if( cbxPowerSystem.Text == Const.ChangCheng.PowerSupply.str_12V )
                voltage = 12;
            else
                voltage = 24;

            m_sgIf.Write("FUNC:MODE CARP\r");
            SystemErr();
            m_sgIf.Write("CARW:ISO16750:RES 1");
            SystemErr();
            m_sgIf.Write( "CARWave:ISO16750:RESet:VOLTage " + voltage + "\r" );
            SystemErr();
            m_sgIf.Write("*TRG");
            SystemErr();

            timer1.Interval = Convert.ToInt32(GetTotalTime() * 1000);
            timer1.Start();
            return true;
        }

        private bool SystemErr()
        {
            m_sgIf.Write("SYSTem:ERRor?\r");
            string res = m_sgIf.Read("");
            if (res.StartsWith("0"))
                return false;
            else
                return true;
        }

        public void Stop()
        {
            timer1.Stop();
            m_sgIf.Write("CARWave:ISO16750:RESet 0\r");
            m_wf.Finished(true);
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int iTime = 0;

            while( true )
            {
                System.Threading.Thread.Sleep(100);
                iTime += 100;
                if (iTime % 1000 == 0)
                    backgroundWorker1.ReportProgress(iTime / 1000);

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

        private void timer1_Tick(object sender, EventArgs e)
        {
            MessageBox.Show("Done!");
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }
    }
}