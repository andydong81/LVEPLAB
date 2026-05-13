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
    public partial class CCStartProfile : UserControl
    {
        SgIf m_sgIf = null;

        public CCStartProfile(string strTestLevel)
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
            }
        }

        public double GetTotalTime()
        {
            return 12;

            double dTStarting = 0;

            double dTf = Convert.ToDouble(nudTf.Value);
            double dT6 = Convert.ToDouble(nudT6.Value);
            double dT7 = Convert.ToDouble(nudT7.Value);
            double dT8 = Convert.ToDouble(nudT8.Value); // Sine
            double dTr = Convert.ToDouble(nudTr.Value);

            double dTEnding = 0;
            double dInterVal = Convert.ToInt32( nudInterval.Value );

            double dWaveTime = (dTf + dT6 + dT7 + dT8 + dTr) / 1000.0 + dInterVal;
            dWaveTime *= Convert.ToDouble(nudTestCycles.Value);
            return dTStarting + dWaveTime + dTEnding;
        }

        WaveForm m_wf;
        int iCurCycle = 0;
        int iTotalCycles = 1;
        int iInterval = 0;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            iCurCycle = 0;
            iTotalCycles = Convert.ToInt32(nudTestCycles.Value);
            iInterval = Convert.ToInt32(nudInterval.Value);

            /*m_sgIf.Write("FUNC VOLT\r");
            SystemErr();*/

            m_sgIf.Write("FUNC:MODE CARP\r");
            SystemErr();
            m_sgIf.Write("CARW:ISO16750:RES 1");
            SystemErr();
            m_sgIf.Write("CARWave:ISO16750:STARtup:PROFile ON\r");
            SystemErr();
            m_sgIf.Write("CARWave:ISO16750:STARtup:PROFile:VOLTage " + cbxPowerSystem.Text + "\r");
            SystemErr();
            m_sgIf.Write("CARWave:ISO16750:STARtup:PROFile:INDex " + cbxTestLevel.Text + "\r");
            SystemErr();
            /*m_sgIf.Write( "OUTPUT ON\r");
            SystemErr();
            m_sgIf.Write("IO:TRIGger:TYPE TOUT");
            SystemErr();*/
            m_sgIf.Write("*TRG");
            SystemErr();

            backgroundWorker1.RunWorkerAsync();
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

        double dSampleInterval = 0.0002;
        public SimpleTable GetWaveData()
        {
            double dUs = Convert.ToDouble(nudUs.Value);
            double dUs6 = Convert.ToDouble(nudUs6.Value);
            double dUB = Convert.ToDouble(nudUB.Value);
            double dSineAmpl = Convert.ToDouble(nudSineVpp.Value) / 2.0;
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

            int iPoints = Convert.ToInt32((dTotalTime / 1000.0) / dSampleInterval);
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

        public void Stop()
        {
            //m_sgIf.Write("CARWave:ISO16750:STARtup:PROFile OFF\r");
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

                m_sgIf.Write("CARWave:ISO16750:STARtup:PROFile?\r");
                string result = m_sgIf.Read("");
                if (result.StartsWith("0") || result.StartsWith("OFF"))
                {
                    iCurCycle++;
                    if (iCurCycle >= iTotalCycles)
                        return;

                    System.Threading.Thread.Sleep(iInterval * 1000);
                    m_sgIf.Write("CARWave:ISO16750:STARtup:PROFile ON\r");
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

        private void cbxPowerSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDefaultValues();
            cbxPowerSystem.SelectedIndex = 0;
            DrawWave();
        }

        private void cbxTestLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDefaultValues();
            cbxTestLevel.SelectedIndex = 0;
            DrawWave();
        }

        private void SetDefaultValues()
        {
            if (cbxPowerSystem.Text == "12V")
            {
                if (cbxTestLevel.Text == "1")
                {
                    nudUs6.Value = 8M;
                    nudUs.Value = 9.5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 40M;
                }
                else if (cbxTestLevel.Text == "2")
                {
                    nudUs6.Value = 4.5M;
                    nudUs.Value = 6.5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 10000M;
                    nudTr.Value = 100M;
                }
                else if (cbxTestLevel.Text == "3")
                {
                    nudUs6.Value = 3M;
                    nudUs.Value = 5M;
                    nudTf.Value = 5M;
                    nudT6.Value = 15M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 100M;
                }
                else if (cbxTestLevel.Text == "4")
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
            else if (cbxPowerSystem.Text == "24V")
            {
                if (cbxTestLevel.Text == "1")
                {
                    nudUs6.Value = 10M;
                    nudUs.Value = 20M;
                    nudTf.Value = 10M;
                    nudT6.Value = 50M;
                    nudT7.Value = 50M;
                    nudT8.Value = 1000M;
                    nudTr.Value = 40M;
                }
                else if (cbxTestLevel.Text == "2")
                {
                    nudUs6.Value = 8M;
                    nudUs.Value = 15M;
                    nudTf.Value = 10M;
                    nudT6.Value = 50M;
                    nudT7.Value = 50M;
                    nudT8.Value = 10000M;
                    nudTr.Value = 100M;
                }
                else if (cbxTestLevel.Text == "3")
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
    }
}