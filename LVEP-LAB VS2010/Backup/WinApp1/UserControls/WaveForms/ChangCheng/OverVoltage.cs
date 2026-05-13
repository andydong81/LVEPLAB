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
    public partial class CCOverVoltage : UserControl
    {
        SgIf m_sgIf = null;

        public CCOverVoltage(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");

            if (strTestLevel == Const.ChangCheng.OverVoltage.str_12V_Long)
            {
                cbxPowerSystem.Text = "12V";
                cbxTestType.Text = "Long";
                nudOverVoltageTime.Value = 3600M;
                nudOverVoltage.Value = 18M;
            }
            else if (strTestLevel == Const.ChangCheng.OverVoltage.str_12V_Short)
            {
                cbxPowerSystem.Text = "12V";
                cbxTestType.Text = "Short";
                nudOverVoltageTime.Value = 60M;
                nudOverVoltage.Value = 24M;
            }
            else if (strTestLevel == Const.ChangCheng.OverVoltage.str_24V_Long)
            {
                cbxPowerSystem.Text = "24V";
                cbxTestType.Text = "Long";
                nudOverVoltageTime.Value = 3600M;
            }
            else if (strTestLevel == Const.ChangCheng.OverVoltage.str_24V_Short)
            {
                cbxPowerSystem.Text = "24V";
                cbxTestType.Text = "Short";
                nudOverVoltageTime.Value = 60M;
            }

            this.Dock = DockStyle.Fill;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);

            double dTime = 0;
            stbl.AddRow(dTime, 12);
            dTime += 10;
            stbl.AddRow(dTime, 12);
            stbl.AddRow(dTime, Convert.ToDouble( nudOverVoltage.Value));
            dTime += Convert.ToInt32(nudOverVoltageTime.Value);
            stbl.AddRow(dTime, Convert.ToDouble(nudOverVoltage.Value));
            stbl.AddRow(dTime, 12);
            dTime += 10;
            stbl.AddRow(dTime, 12);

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

            xe2 = xmlDoc.CreateElement("OVERVOLTAGETIME");
            xe2.InnerText = nudOverVoltageTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("OVERVOLTAGE");
            xe2.InnerText = nudOverVoltage.Value.ToString();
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
                if (xe_1.Name == "OVERVOLTAGETIME")
                {
                    nudOverVoltageTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "OVERVOLTAGE")
                {
                    nudOverVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        int iInterval = 0;
        int iTestCycles = 0;
        public double GetTotalTime()
        {
            iInterval = Convert.ToInt32(nudInterval.Value);
            double dOverVoltageTime = Convert.ToDouble(nudOverVoltageTime.Value);
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            return (iInterval + dOverVoltageTime) * iTestCycles + iInterval;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            m_sgIf.Write( "ABOR:ARB\r" );
            m_sgIf.Write("ARB:FUNC:TYPE VOLT\r");
            m_sgIf.Write("ARB:FUNC:SHAPE PULS\r");

            iTestCycles = Convert.ToInt32( nudTestCycles.Value );
            double powerSupply = 0;
            if( cbxPowerSystem.Text == "12V" )
                powerSupply = 14;
            else if( cbxPowerSystem.Text == "24V" )
                powerSupply = 24;

            m_sgIf.Write( "ARB:PULse:STARt " + powerSupply.ToString() + "\r" );
            iInterval = Convert.ToInt32( nudInterval.Value );
            m_sgIf.Write( "ARB:PULSe:STARt:TIME " + iInterval + "\r" );
            double highLevel = Convert.ToDouble( nudOverVoltage.Value );
            m_sgIf.Write( "ARB:PULSe:TOP " + highLevel.ToString() + "\r" );
            double highLevelTime = Convert.ToDouble( nudOverVoltageTime.Value );
            m_sgIf.Write( "ARB:PULSe:TOP:TIME " + highLevelTime.ToString() + "\r" );
            m_sgIf.Write( "ARB:PULSe:END:TIME " + iInterval + "\r" );
            m_sgIf.Write( "ARB:PULSe:END:SLEW 1\r");
            m_sgIf.Write( "ARB:COUNT " + iTestCycles + "\r" );

            m_sgIf.Write("INIT:ARB\r");

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            timer1.Stop();
            m_wf.Finished(true);
            m_sgIf.Write("ABOR:ARB\r");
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

        private void nudOverVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudOverVoltageTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}