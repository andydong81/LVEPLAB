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
    public partial class FMC1278_V2_CI220_MODE2 : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleRate = 10000;
        double dSampleInterval = 0.0001;
        SimpleTable stbl;
        string strItem = "";
        string strMode = "";
        string strPulse = "";
        string m_strTestLevel = "";

        public FMC1278_V2_CI220_MODE2( string testLevel )
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            this.Dock = DockStyle.Fill;
            m_strTestLevel = testLevel;

            Utils.GetFMC178_CI220_TestLevels(testLevel, ref strItem, ref strMode, ref strPulse);

            if (strItem == "CI220")
            {
                if (strMode == "Mode_2")
                {
                    cbxPulse.Items.Add("Pulse_A1");
                    cbxPulse.Items.Add("Pulse_A2_1");
                    cbxPulse.Items.Add("Pulse_A2_2");
                    cbxPulse.Items.Add("Pulse_C1");
                    cbxPulse.Items.Add("Pulse_C2");
                    cbxPulse.Text = strPulse;
                }
                else if (strMode == "Mode_3")
                {
                    cbxPulse.Items.Add("Pulse_A2_1");
                    cbxPulse.Items.Add("Pulse_A2_2");
                    cbxPulse.Items.Add("Pulse_C1");
                    cbxPulse.Items.Add("Pulse_C2");
                    cbxPulse.Text = strPulse;
                }
            }
            else if (strItem == "RI130")
            {
                if (strMode == "Mode_2")
                {
                    cbxPulse.Items.Add("Pulse_A2_1");
                    cbxPulse.Items.Add("Pulse_A2_2");
                    cbxPulse.Text = strPulse;
                }
                else if (strMode == "Mode_3")
                {
                    cbxPulse.Items.Add("Pulse_A2_1");
                    cbxPulse.Items.Add("Pulse_A2_2");
                    cbxPulse.Text = strPulse;
                }
            }

            stbl = new SimpleTable(2);
            stbl.AddRow(1, 7);
            stbl.AddRow(5, 1);
            stbl.AddRow(1, 5);
            stbl.AddRow(2, 1);
            stbl.AddRow(7, 1);
            stbl.AddRow(1, 3);
            stbl.AddRow(7, 1);
            stbl.AddRow(1, 7);
            stbl.AddRow(3, 1);
            stbl.AddRow(1, 5);
            stbl.AddRow(1, 1);
            stbl.AddRow(1, 0);
        }

        private void RefreshSwitches()
        {
            dataGridView1.Rows.Clear();
            if (strMode == "Mode_2")
            {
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
                else if (cbxPulse.Text == "Pulse_C1")
                {
                    dataGridView1.Rows.Add("Closed", "Open", "Open", "Open");
                }
                else if (cbxPulse.Text == "Pulse_C2")
                {
                    dataGridView1.Rows.Add("Closed", "Open", "Closed", "Open");
                }
            }
            else if (strMode == "Mode_3")
            {
                if (cbxPulse.Text == "Pulse_A2_1")
                {
                    dataGridView1.Rows.Add("Open", "Open", "Open", "Open");
                }
                else if (cbxPulse.Text == "Pulse_A2_2")
                {
                    dataGridView1.Rows.Add("Open", "Open", "Closed", "Open");
                }
                else if (cbxPulse.Text == "Pulse_C1")
                {
                    dataGridView1.Rows.Add("Open", "Open", "Open", "Open");
                }
                else if (cbxPulse.Text == "Pulse_C2")
                {
                    dataGridView1.Rows.Add("Open", "Open", "Closed", "Open");
                }
            }
        }

        public SimpleTable GetWaveData()
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dVP = Convert.ToDouble(nudPositiveVoltage.Value) * dAttn;
            double dVN = Convert.ToDouble(nudNegtiveVolage.Value) * dAttn;
            double dT = Convert.ToDouble(nudT.Value);

            SimpleTable stblData = new SimpleTable(2);
            double dTime = 0;
            int iNum = Convert.ToInt32( Convert.ToDouble(nudStartTime.Value) / 1000.0 /dSampleInterval);
            for (int i = 0; i < iNum; i++)
            {
                stblData.AddRow(dTime, dVN);
                dTime += dSampleInterval;
            }

            for (int i = 0; i < stbl.RowCount; i++)
            {
                int iHigh = Convert.ToInt32(stbl.GetValue(i, 0));
                int iLow = Convert.ToInt32(stbl.GetValue(i, 1));
                int iNumHigh = Convert.ToInt32( dT / 1000.0 / dSampleInterval * iHigh);
                int iNumLow = Convert.ToInt32( dT / 1000.0 / dSampleInterval * iLow);
                for (int j = 0; j < iNumHigh; j++)
                {
                    stblData.AddRow(dTime, dVP);
                    dTime += dSampleInterval;
                }
                for (int j = 0; j < iNumLow; j++)
                {
                    stblData.AddRow(dTime, dVN);
                    dTime += dSampleInterval;
                }
            }

            iNum = Convert.ToInt32( Convert.ToDouble(nudEndTime.Value) / 1000.0 /dSampleInterval);
            for (int i = 0; i < iNum; i++)
            {
                stblData.AddRow(dTime, dVN);
                dTime += dSampleInterval;
            }

            return stblData;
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

            xe2 = xmlDoc.CreateElement("T");
            xe2.InnerText = nudT.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PULSE");
            xe2.InnerText = cbxPulse.Text;
            xe1.AppendChild( xe2 );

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
                if (xe_1.Name == "T")
                {
                    nudT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "PULSE")
                {
                    cbxPulse.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "STARTTIME")
                {
                    nudStartTime.Value = Convert.ToDecimal(nudStartTime.Value);
                    continue;
                }
                if (xe_1.Name == "ENDTIME")
                {
                    nudEndTime.Value = Convert.ToDecimal(nudEndTime.Value);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double totalTime = Convert.ToDouble(nudStartTime.Value + nudEndTime.Value);
            for (int i = 0; i < stbl.RowCount; i++)
            {
                totalTime += Convert.ToDouble(nudT.Value) * Convert.ToInt32(stbl.GetValue(i, 0));
                totalTime += Convert.ToDouble(nudT.Value) * Convert.ToInt32(stbl.GetValue(i, 1));
            }
            totalTime *= Convert.ToDouble(nudTestCycles.Value);
            totalTime /= 1000;

            return totalTime;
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

            double dAttn = Convert.ToDouble( nudAttn.Value ) / 100.0;
            double dVP = Convert.ToDouble( nudPositiveVoltage.Value ) * dAttn;
            double dVN = Convert.ToDouble( nudNegtiveVolage.Value ) * dAttn;
            double dT = Convert.ToDouble( nudT.Value ) / 1000.0;

            ArrayList alPos_Data = new ArrayList();
            int iNum = Convert.ToInt32(dT / dSampleInterval);
            for (int i = 0; i < iNum; i++)
            {
                alPos_Data.Add(dVP);
            }
            ArrayList alNeg_Data = new ArrayList();
            for (int i = 0; i < iNum; i++)
            {
                alNeg_Data.Add(dVN);
            }

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveName = new ArrayList();
            alWaveData.Add(alPos_Data);
            alWaveName.Add("posdata");
            alWaveData.Add(alNeg_Data);
            alWaveName.Add("negdata");

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            if (nudStartTime.Value > 0M)
            {
                alPlayWaveNames.Add("negdata");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudStartTime.Value / nudT.Value));
                alPlayWaveMarkPoints.Add(10);
            }

            for (int i = 0; i < stbl.RowCount; i++)
            {
                int iHigh = Convert.ToInt32(stbl.GetValue(i, 0));
                if (iHigh > 0)
                {
                    alPlayWaveNames.Add("posdata");
                    alPlayWaveRepeatTimes.Add(iHigh);
                    alPlayWaveMarkPoints.Add(10);
                }
                int iLow = Convert.ToInt32(stbl.GetValue(i, 1));
                if( iLow > 0 )
                {
                    alPlayWaveNames.Add("negdata");
                    alPlayWaveRepeatTimes.Add(iLow);
                    alPlayWaveMarkPoints.Add(10);
                }
            }

            if (nudEndTime.Value > 0M)
            {
                alPlayWaveNames.Add("negdata");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudEndTime.Value / nudT.Value));
                alPlayWaveMarkPoints.Add(10);
            }

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveName,
                    alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            m_sgIf.SetACPower(dVP - dVN, "VPP");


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

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestCyles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void cbxPulse_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSwitches();
        }

        private void nudStartTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudEndTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}