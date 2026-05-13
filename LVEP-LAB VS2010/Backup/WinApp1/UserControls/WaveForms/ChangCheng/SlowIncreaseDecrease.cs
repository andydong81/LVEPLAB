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
    public partial class CCSlowIncreaseDecrease : UserControl
    {
        SgIf m_sgIf = null;

        public CCSlowIncreaseDecrease(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(min)");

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
            SimpleTable stbl = new SimpleTable(2);

            double start = Convert.ToDouble(nudStartEndVoltage.Value);
            double bottom = Convert.ToDouble(nudBottomVoltage.Value);

            stbl.AddRow(0, start);
            stbl.AddRow(32, bottom);
            stbl.AddRow(64, start);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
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

            xe2 = xmlDoc.CreateElement("STARTENDVOLTAGE");
            xe2.InnerText = nudStartEndVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("BOTTOMVOLTAGE");
            xe2.InnerText = nudBottomVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMEPER05V");
            xe2.InnerText = nudTimePer05V.Value.ToString();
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
                if( xe_1.Name == "STARTENDVOLTAGE" )
                {
                    nudStartEndVoltage.Value = Convert.ToDecimal( xe_1.InnerText );
                    continue;
                }
                if( xe_1.Name == "BOTTOMVOLTAGE" )
                {
                    nudBottomVoltage.Value = Convert.ToDecimal( xe_1.InnerText );
                    continue;
                }
                else if (xe_1.Name == "TIMEPER05V")
                {
                    nudTimePer05V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double diff = Convert.ToDouble(nudStartEndVoltage.Value) - Convert.ToDouble(nudBottomVoltage.Value);
            double time = 2 * (diff / 0.5 * 60);
            double iInterval = Convert.ToDouble(nudInterval.Value);
            int iTestCycles = Convert.ToInt32( nudTestCycles.Value );
            return (time + iInterval) * iTestCycles;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            double startV = Convert.ToDouble( nudStartEndVoltage.Value );
            double bottomV = Convert.ToDouble( nudBottomVoltage.Value );
            double k1 = -0.5 / Convert.ToDouble( nudTimePer05V.Value);
            double k2 = -k1;

            m_sgIf.Write( "ABOR:ARB\r" );
            m_sgIf.Write( "ARB:FUNC:TYPE VOLT\r" );
            m_sgIf.Write("ARB:FUNC:SHAPE UDEF\r");
            m_sgIf.Write( "ARB:UDEFined:COUNt 3\r" );
            m_sgIf.Write( "ARB:UDEFined:LEVel 1," + startV.ToString() + "\r" );
            m_sgIf.Write( "ARB:UDEFined:DWELl 1,60\r" );
            m_sgIf.Write( "ARB:UDEFined:SLEW 1," + k1.ToString() + "\r" );
            m_sgIf.Write( "ARB:UDEFined:LEVel 2," + bottomV.ToString() + "\r" );
            m_sgIf.Write( "ARB:UDEFined:DWELl 2,60\r" );
            m_sgIf.Write( "ARB:UDEFined:SLEW 2," + k2.ToString() + "\r" );
            m_sgIf.Write( "ARB:UDEFined:LEVel 3," + startV.ToString() + "\r" );

            m_sgIf.Write( "INIT:ARB" );

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            m_sgIf.Write("ABOR:ARB\r");
            m_wf.Finished(true);
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int iTime = 0;
            while (true)
            {
                System.Threading.Thread.Sleep(100);
                iTime += 100;
                if (iTime % 1000 == 0)
                    backgroundWorker1.ReportProgress(iTime / 10);

                if (backgroundWorker1.CancellationPending)
                    return;

                m_sgIf.Write("ARB?\r");
                string result = m_sgIf.Read("");
                if (result.StartsWith("0"))
                {
                    return;
                }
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

        }

        private void nudStartEndVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudBottomVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}