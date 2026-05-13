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
    public partial class FMC1278_V2_CI220_MODE1 : UserControl
    {
        SgIf m_sgIf = null;
        string m_strTestLevel = "";

        public FMC1278_V2_CI220_MODE1( string testLevel )
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            m_strTestLevel = testLevel;

            string strItem = "";
            string strMode = "";
            string strPulse = "";
            Utils.GetFMC178_CI220_TestLevels(testLevel, ref strItem, ref strMode, ref strPulse);

            cbxPulse.Items.Add("Pulse_A1");
            cbxPulse.Items.Add("Pulse_A2_1");
            cbxPulse.Items.Add("Pulse_A2_2");
            cbxPulse.Text = (strPulse );

            RefreshSwitches();
        }
        private void RefreshSwitches()
        {
            dataGridView1.Rows.Clear();

            if (cbxPulse.Text == "Pulse_A1")
            {
                dataGridView1.Rows.Add("Closed", "Closed", "Closed", "Closed");
            }
            else if (cbxPulse.Text == "Pulse_A2_1")
            {
                dataGridView1.Rows.Add("Closed", "Open", "Open", "Open");
            }
            else if (cbxPulse.Text == "Pulse_A2_2")
            {
                dataGridView1.Rows.Add("Closed", "Open", "Closed", "Open");
            }
        }

        public SimpleTable GetWaveData()
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dVP = Convert.ToDouble(nudPositiveVoltage.Value) * dAttn;
            double dVN = Convert.ToDouble(nudNegtiveVolage.Value) * dAttn;
            double dDutyCycle = Convert.ToDouble(nudDutyCycle.Value) / 100.0;
            double dFreq = Convert.ToDouble(nudFreq.Value);

            int iTotalPoints = 20000;
            double dSampleInterval = 1.0 / dFreq / iTotalPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            int iNum = Convert.ToInt32( iTotalPoints * dDutyCycle);
            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, dVP);
                dT += dSampleInterval;
            }
            iNum = iTotalPoints - iNum;
            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, dVN);
                dT += dSampleInterval;
            }
            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("PV");
            xe2.InnerText = nudPositiveVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("NV");
            xe2.InnerText = nudNegtiveVolage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FREQ");
            xe2.InnerText = nudFreq.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DUTYCYCLE");
            xe2.InnerText = nudDutyCycle.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PULSE");
            xe2.InnerText = cbxPulse.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "PV")
                {
                    nudPositiveVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PH")
                {
                    nudNegtiveVolage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FREQ")
                {
                    nudFreq.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudDutyCycle.Value = Convert.ToDecimal(xe_1.InnerText );
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "DUARATION")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "PULSE")
                {
                    cbxPulse.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double freq = Convert.ToDouble(nudFreq.Value);
            double cycles = Convert.ToDouble(nudTestCycles.Value);
            return ( cycles / freq);
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            double dAttn = GetAttn();
            m_sgIf.SetCWPulse(Convert.ToDouble(nudDutyCycle.Value));
            m_sgIf.SetCarrierFrequency(Convert.ToDouble(nudFreq.Value) / 1000000.0);
            double dVP = Convert.ToDouble( nudPositiveVoltage.Value ) * dAttn;
            double dVN = Convert.ToDouble( nudNegtiveVolage.Value) * dAttn;
            m_sgIf.SetDCOffset((dVP + dVN) / 2.0 );
            m_sgIf.SetACPower((dVP - dVN), "VPP");


            /*SimpleTable stbl = GetWaveData();
            ArrayList al = new ArrayList();
            double dMax = -10000, dMin = 10000;
            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl.GetValue(i, 1));
                if (dVal > dMax)
                    dMax = dVal;
                if (dVal < dMin)
                    dMin = dVal;

                al.Add(dVal);
            }
            m_sgIf.SetCarrierFrequency( Convert.ToDouble(nudFreq.Value));
            m_sgIf.SetAnywave(al, dMax, dMin, "mode1");
            m_sgIf.SetACPower(dMax - dMin, "VPP");*/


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

        private void nudPositiveVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudNegtiveVolage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudDutyCycle_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void cbxPulse_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSwitches();
        }

        private void waveChart1_Load(object sender, EventArgs e)
        {

        }
    }
}