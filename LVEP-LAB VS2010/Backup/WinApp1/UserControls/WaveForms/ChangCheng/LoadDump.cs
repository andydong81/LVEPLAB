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
    public partial class CCLoadDump : UserControl
    {
        SgIf m_sgIf = null;

        public CCLoadDump(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");

            if (strTestLevel == Const.ChangCheng.LoadDump.str_12V_5A )
            {
                cbxPowerSystem.Text = "12V";
                cbxTestType.Text = "5A";
            }
            else if (strTestLevel == Const.ChangCheng.LoadDump.str_12V_5B )
            {
                cbxPowerSystem.Text = "12V";
                cbxTestType.Text = "5B";
            }
            else if (strTestLevel == Const.ChangCheng.LoadDump.str_24V_5A)
            {
                cbxPowerSystem.Text = "24V";
                cbxTestType.Text = "5A";
            }
            else if (strTestLevel == Const.ChangCheng.LoadDump.str_24V_5B)
            {
                cbxPowerSystem.Text = "24V";
                cbxTestType.Text = "5B";
            }
            this.Dock = DockStyle.Fill;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;

        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            double dAlphaStart = 0.001;
            double dAlphaStep = 0.0001;
            double dXStart = 0.01;
            double dXStep = 0.0002;

            double dAlpha1 = dAlphaStart;
            double dX = 0.0;
            double dX1 = dXStart;
            double dFmax = 0.0;
            double dTr = Convert.ToDouble(nudTr.Value.ToString());
            double dTd = Convert.ToDouble(nudTd.Value.ToString());
            double dFactor = 1;

            if (dTd <= 20)
            {
                dTd *= dFactor;
                dTr *= dFactor;
            }
            else if (dTd >= 1000)
            {
                dFactor = 1000 / dTd;
                dTd *= dFactor;
                dTr *= dFactor;
            }

            double dErr = 1000;

            for (int i = 0; i < 1000; i++)
            {
                dAlpha1 = dAlphaStart;
                for (int j = 0; j < 1000; j++)
                {
                    double dFmax1 = Math.Pow(dX1, dX1 / (1.0 - dX1)) - Math.Pow(dX1, 1.0 / (1.0 - dX1));
                    double dYr = Math.Exp(-dAlpha1 * dTr) - Math.Exp(-dAlpha1 / dX1 * dTr);
                    double dYd = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX1 * dTd);

                    double dErr1 = Math.Abs(dYr - dFmax1 * 0.9) + Math.Abs(dYd - dFmax1 * 0.1);
                    if (dErr1 < dErr)
                    {
                        dAlpha = dAlpha1;
                        dX = dX1;
                        dFmax = dFmax1;
                        dErr = dErr1;
                    }

                    dAlpha1 += dAlphaStep;
                }
                dX1 += dXStep;
            }

            dAlpha *= dFactor;

            //dAlpha = 0.01;
            //double dX = 0.1;

            //double dFmax = 0.0;
            //for (int i = 0; i < 100; i++)
            //{
            //    dFmax = Math.Pow(dX, dX / (1.0 - dX)) - Math.Pow(dX, 1.0 / (1.0 - dX));
            //    double dBeta1 = dAlpha / dX;
            //    double dAlpha1 = -1.0/dTr * Math.Log( Math.E, 0.9*dFmax + Math.Exp(-dBeta1 * dTr ) );
            //    double dX1 = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX * dTd) - 0.1 * dFmax + dX;
            //    dAlpha = dAlpha1;
            //    dX = (dX1 < 0) ? 0.1 : dX1;
            //}

            //MessageBox.Show("dAlpha=" + dAlpha.ToString("##0.000000") + ";" + "dX=" + dX.ToString("##0.000000"));

            dBeta = dAlpha / dX;
            double dUs = Convert.ToDouble(nudUS.Value);
            double dUA = Convert.ToDouble(nudUA.Value);
            double dUsStar = Convert.ToDouble(nudUsStar.Value);
            dK = (dUs - dUA) / dFmax;

            double dPeriod = Convert.ToDouble(nudTd.Value * 1000);
            int iPoints = 10001;
            double dStep = dPeriod / iPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");
            while (true)
            {
                double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                dY += dUA;
                if (dY > dUsStar)
                    dY = dUsStar;
                stbl.AddRow(dT, dY);
                dT += dStep;
                if (dT > dPeriod)
                    break;
                if (stbl.RowCount >= 65535)
                {
                    stbl.SetTag(0, "ERR");
                    break;
                }
            }

            if (cbNegative.Checked)
            {
                for (int i = 0; i < stbl.RowCount; i++)
                {
                    double level = Convert.ToDouble(stbl.GetValue(i, 1));
                    stbl.SetValue(i, 1, -level);
                }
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

            xe2 = xmlDoc.CreateElement("TESTTYPE");
            xe2.InnerText = cbxTestType.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUS.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("NEGTIVE");
            xe2.InnerText = cbNegative.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USTAR");
            xe2.InnerText = nudUsStar.Value.ToString();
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
                if (xe_1.Name == "TESTTYPE")
                {
                    cbxTestType.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "US")
                {
                    nudUS.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "NEGTIVE")
                {
                    cbNegative.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "TR")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.InnerText == "TD")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.InnerText == "USTAR")
                {
                    nudUsStar.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            iTotalCycles = Convert.ToInt32(nudTestCycles.Value);
            iInterval = Convert.ToInt32(nudInterval.Value);
            double dTd = Convert.ToDouble(nudTd.Value) / 1000.0;
            return (dTd + iInterval) * iTotalCycles;
        }

        WaveForm m_wf;
        string strPowerSupply = "";
        int iTotalCycles = 1;
        int iCurCycle = 0;
        int iInterval = 0;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (strPowerSupply.Contains("12V"))
                strPowerSupply = "12V";
            else
                strPowerSupply = "24V";

            m_sgIf.Write( "FUNC VOLT\r" );
            m_sgIf.Write( "FUNC:MODE CARP\r" );
            if (cbxTestType.Text == "5A")
                m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP:TEST AMOD\r");
            else
                m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP:TEST BMOD\r");

            m_sgIf.Write( "CARWave:ISO16750:LOAD:DUMP:VOL " + strPowerSupply + "\r" );

            m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP:UN " + nudUS.Value.ToString() + "\r"); // 24V(151-202), 12V(79-101)
            m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP:US " + nudUsStar.Value.ToString() + "\r"); // 35-100
            m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP:TD " + (nudTd.Value / 1000M).ToString() + "\r"); //24V(0.1-0.35), 12V(0.04-0.4)

            m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP ON\r");
            iCurCycle = 0;
            iTotalCycles = Convert.ToInt32(nudTestCycles.Value);
            iInterval = Convert.ToInt32(nudInterval.Value);
            backgroundWorker1.RunWorkerAsync();

            return true;
        }

        public void Stop()
        {
            m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP OFF\r");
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

                m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP?\r");
                string result = m_sgIf.Read("");
                if (result.StartsWith("0") || result.StartsWith("OFF"))
                {
                    iCurCycle++;
                    if (iCurCycle >= iTotalCycles)
                        return;

                    System.Threading.Thread.Sleep(iInterval * 1000);
                    m_sgIf.Write("CARWave:ISO16750:LOAD:DUMP ON\r");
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

        private void cbxTestType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTestType.Text == "5A")
                nudUsStar.Value = nudUS.Value;
            else if( cbxTestType.Text == "5B" )
                nudUsStar.Value = nudUS.Value / 2M;

            DrawWave();
        }

        private void cbNegative_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}