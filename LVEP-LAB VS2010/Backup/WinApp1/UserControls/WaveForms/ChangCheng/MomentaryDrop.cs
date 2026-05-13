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
    public partial class CCMonentaryDrop : UserControl
    {
        SgIf m_sgIf = null;

        public CCMonentaryDrop(string strTestLevel)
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
            int iPoints = 8001;
            double dT = 20;
            double dX = 0;
            double dStep = dT / (iPoints - 1);
            double dFallingTime = Convert.ToDouble(nudFallingTime.Value);
            double dRisingTime = Convert.ToDouble(nudRisingTime.Value);
            double dUsmin = Convert.ToDouble(nudUsmin.Value);
            double dFallingLevel = Convert.ToDouble(nudFallingLevel.Value);

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iPoints; i++)
            {
                if ((dX >= dFallingTime) && (dX <= dRisingTime))
                    stbl.AddRow(dX, dFallingLevel);
                else
                    stbl.AddRow(dX, dUsmin);

                dX += dStep;
            }

            return stbl;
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

            xe2 = xmlDoc.CreateElement("FALLINGTIME");
            xe2.InnerText = nudFallingTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("RISINGTIME");
            xe2.InnerText = nudRisingTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FALLINGLEVEL");
            xe2.InnerText = nudFallingLevel.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USMIN");
            xe2.InnerText = nudUsmin.Value.ToString();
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
                if (xe_1.Name == "FALLINGTIME")
                {
                    nudFallingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "RISINGTIME")
                {
                    nudRisingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FALLINGLEVEL")
                {
                    nudFallingLevel.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "USMIN")
                {
                    nudUsmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double fallTime = Convert.ToDouble(nudFallingTime.Value);
            double intteruptTime = 0.1;
            double interval = Convert.ToDouble(nudInterval.Value);
            int cycles = Convert.ToInt32(nudTestCycles.Value);

            return (fallTime + intteruptTime + interval) * cycles;
        }

        WaveForm m_wf;
        int iCurCyle = 0;
        int iTotalCycles = 1;
        int iInterval = 10;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            iCurCyle = 0;
            iTotalCycles = Convert.ToInt32(nudTestCycles.Value);
            iInterval = Convert.ToInt32(nudInterval.Value);
            double fallTime = Convert.ToDouble(nudFallingTime.Value);
            double level_start = Convert.ToDouble(nudUsmin.Value);
            double level_drop = Convert.ToDouble(nudFallingLevel.Value);

            m_sgIf.Write("ABOR:ARB\r");
            m_sgIf.Write("ARB:FUNC:TYPE VOLT\r");
            m_sgIf.Write("ARB:FUNC:SHAPE PULS\r");

            m_sgIf.Write( "ARB:PULSe:STARt " + level_start.ToString() + "\r" );
            m_sgIf.Write( "ARB:PULSe:STARt:TIME " + fallTime.ToString() + "\r" );
            m_sgIf.Write( "ARB:PULSe:STARt:SLEW 1\r" );
            m_sgIf.Write( "ARB:PULSe:TOP " + level_drop.ToString() + "\r" );
            m_sgIf.Write( "ARB:PULSe:TOP:TIME 0.1\r" );
            m_sgIf.Write( "ARB:PULSe:END:TIME " + iInterval.ToString() + "\r" );
            m_sgIf.Write( "ARB:PULSe:END:SLEW 1\r");

            m_sgIf.Write( "INIT:ARB\r" );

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
    }
}