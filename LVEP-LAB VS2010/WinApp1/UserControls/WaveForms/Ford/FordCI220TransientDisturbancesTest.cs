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
using LFILAB.HwSetup;

namespace LFILAB.WaveForms
{
    public partial class FordCI220TransientDisturbancesTest : UserControl
    {
        double dSampleInterval = 0.0001;
        SimpleTable stbl;
        string strItem = "";
        string strMode = "";
        string strPulse = "";
        string m_strTestLevel = "";
        public FordCI220TransientDisturbancesTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

            m_strTestLevel = strTestLevel;

            Utils.GetFMC178_CI220_TestLevels(strTestLevel, ref strItem, ref strMode, ref strPulse);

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

            //timer1.Tick += new EventHandler(timer1_Tick);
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
            InitParms();
            BuildWave();
            double dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100.0;
            double dVP = Convert.ToDouble(nudPositiveVoltage.Value) * dAttn;
            double dVN = Convert.ToDouble(nudNegtiveVolage.Value) * dAttn;
            double dT = Convert.ToDouble(nudT.Value);

            SimpleTable stblData = new SimpleTable(2);
            double dTime = 0;
            for (int i = 0; i < stbl.RowCount; i++)
            {
                int iHigh = Convert.ToInt32(stbl.GetValue(i, 0));
                int iLow = Convert.ToInt32(stbl.GetValue(i, 1));
                int iNumHigh = Convert.ToInt32(dT / 1000.0 / dSampleInterval * iHigh);
                int iNumLow = Convert.ToInt32(dT / 1000.0 / dSampleInterval * iLow);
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

            return stblData;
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

            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudPositiveVoltage.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudNegtiveVolage.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nudT.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nud_tr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nud_tf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FUNCTIONLEVEL");
            xe2.InnerText = cbxFunctionLevel.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);
                if (xe_1.Name == "U1")
                {
                    nudPositiveVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U2")
                {
                    nudNegtiveVolage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t1")
                {
                    nudT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "tr")
                {
                    nud_tr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nud_tf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FUNCTIONLEVEL")
                {
                    cbxFunctionLevel.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            InitParms();

            double totalTime = 0;

            for (int i = 0; i < stbl.RowCount; i++)
            {
                totalTime += Convert.ToDouble(nudT.Value) * Convert.ToInt32(stbl.GetValue(i, 0));
                totalTime += Convert.ToDouble(nudT.Value) * Convert.ToInt32(stbl.GetValue(i, 1));
            }
            totalTime *= Convert.ToDouble(nudTestCycles.Value);
            totalTime /= 1000;

            return totalTime + 2;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            dU1 = Convert.ToDouble(nudPositiveVoltage.Value);
            dU2 = Convert.ToDouble(nudNegtiveVolage.Value);
            d_t1 = Convert.ToDouble(nudT.Value) * 60;

            d_tr = Convert.ToDouble(nud_tr.Value) / 1000;
            d_tf = Convert.ToDouble(nud_tf.Value) / 1000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            dSampleRate = 10000;
            dSampleTime = 1.0 / dSampleRate;
        }

        ArrayList alWaves = new ArrayList();
        ArrayList alWaveNames = new ArrayList();
        ArrayList alPlayWaveNames = new ArrayList();
        ArrayList alPlayWaveRepeatTimes = new ArrayList();
        ArrayList alPlayWaveMarkPoints = new ArrayList();

        structCalDevices stCalDevices;
        private bool LoadCalDevices()
        {
            stCalDevices = new structCalDevices();
            return WaveUtils.LoadCalDevices(m_mf, tbCal.Text, ref stCalDevices);
        }

        structTestDevices stTestDevices;
        private bool LoadTestDevices()
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            return WaveUtils.LoadTestDevices(m_mf, tbTest.Text, "", true, true, true, ref stTestDevices);
        }

        private void BuildWave()
        {
            alWaves = new ArrayList();
            alWaveNames = new ArrayList();
            alPlayWaveNames = new ArrayList();
            alPlayWaveRepeatTimes = new ArrayList();
            alPlayWaveMarkPoints = new ArrayList();

            InitParms();
            double dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100.0;
            double dVP = Convert.ToDouble(nudPositiveVoltage.Value) * dAttn;
            double dVN = Convert.ToDouble(nudNegtiveVolage.Value) * dAttn;
            double dT = Convert.ToDouble(nudT.Value) / 1000.0;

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

            
            alWaves.Add(alPos_Data);
            alWaveNames.Add("posdata");
            alWaves.Add(alNeg_Data);
            alWaveNames.Add("negdata");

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
                if (iLow > 0)
                {
                    alPlayWaveNames.Add("negdata");
                    alPlayWaveRepeatTimes.Add(iLow);
                    alPlayWaveMarkPoints.Add(10);
                }
            }

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
            Utils.AddU0(dSampleRate, ref alWaves, ref alWaveNames, 
                        ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);

            dOutputVpp = Utils.GetWaveOutputVpp(alWaves);
            dAmpFactor = ps.GetAmpFactor();
        }


        MainForm m_mf;
        TreeView m_tv;
        internal void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
        }

        private void btnViewCal_Click(object sender, EventArgs e)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(tbCal.Text);
            hsf.Show();
        }

        private void btnViewTest_Click(object sender, EventArgs e)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(tbTest.Text);
            hsf.Show();
        }

        public void SetCommonParms(FordCommonParmsForm bbf)
        {
        }
        private WaveForm m_wf;
        public void SetWaveForm( WaveForm wf)
        {
            m_wf = wf;
        }

        private void nudU1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nud_t1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void tb_tr_TextChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void tb_tf_TextChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void GetTestParms(ref structARBParms st, ref string strHwTest, ref Image img)
        {
            BuildWave();
            st.alWaves = alWaves;
            st.alWaveNames = alWaveNames;
            st.alPlayWaveNames = alPlayWaveNames;
            st.alPlayWaveRepeatTimes = alPlayWaveRepeatTimes;
            st.alPlayWaveMarkPoints = alPlayWaveMarkPoints;
            st.dSampleRate = dSampleRate;
            st.dFrontTime = 3;
            st.dEndTime = 3;
            st.dTotalTime = GetTotalTime();
            st.dVpp = dOutputVpp;
            st.dMaxV = dMaxV;
            st.dMinV = dMinV;
            st.bMonV = true;
            st.bMonI = true;
            st.bCapture = true;

            strHwTest = tbTest.Text;
            img = pictureBox1.Image;
        }

        private bool LoadCalDevices(ref structCalDevices st)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            string name = tbCal.Text;
            return WaveUtils.LoadCalDevices(m_mf, tbCal.Text, ref st);
        }

        public bool GetCalParms( string strDir, 
                                ref structARBParms stARBParms, ref string strHwCal, 
                                ref ArrayList alOscCalParms, ref Image img)
        {
            BuildWave();
            stARBParms.alWaves = alWaves;
            stARBParms.alWaveNames = alWaveNames;
            stARBParms.alPlayWaveNames = alPlayWaveNames;
            stARBParms.alPlayWaveRepeatTimes = alPlayWaveRepeatTimes;
            stARBParms.alPlayWaveMarkPoints = alPlayWaveMarkPoints;
            stARBParms.dSampleRate = dSampleRate;
            stARBParms.dFrontTime = 3;
            stARBParms.dEndTime = 3;
            stARBParms.dTotalTime = GetTotalTime();
            stARBParms.dVpp = dOutputVpp;
            stARBParms.dMaxV = dMaxV;
            stARBParms.dMinV = dMinV;

            strHwCal = tbCal.Text;
            img = pictureBox1.Image;

            int iCalPort = 0;
            string strCalCoupleMode = "";
            double dCalProbeScale = 1;
            WaveUtils.GetCalParms(m_mf, tbCal.Text, ref iCalPort, ref strCalCoupleMode, ref dCalProbeScale);

            structOscCalParms st = new structOscCalParms();
            st.strTriggerSource = "CH" + (iCalPort + 1);
            st.dProbeScale = dCalProbeScale;
            st.strCoupleMode = strCalCoupleMode;

            st.strCalTitle = "Rise";
            st.strTriggerType = "Auto";
            st.strTriggerMode = "Rise";
            st.dTriggerLevel = (dU1 + dU2) / 2;
            st.dTimeRange = d_tr * 4;
            st.strSaveFileName = strDir + "\\Rise.png";
            alOscCalParms.Add( st );

            structOscCalParms st1 = new structOscCalParms();
            st1.strTriggerSource = "CH" + (iCalPort + 1);
            st1.dProbeScale = dCalProbeScale;
            st1.strCoupleMode = strCalCoupleMode;

            st1.strCalTitle = "Fall";
            st1.strTriggerType = "Auto";
            st1.strTriggerMode = "Fall";
            st1.dTriggerLevel = (dU1 + dU2) / 2;
            st1.dTimeRange = d_tf * 4;
            st1.strSaveFileName = strDir + "\\Fall.png";
            alOscCalParms.Add( st1 );

            structOscCalParms st2 = new structOscCalParms();
            st2.strTriggerSource = "CH" + (iCalPort + 1);
            st2.dProbeScale = dCalProbeScale;
            st2.strCoupleMode = strCalCoupleMode;

            st2.strCalTitle = "Full";
            st2.dFrontTime = 3;
            st2.dEndTime = 3;
            st2.strTriggerType = "Roll";
            st2.strTriggerMode = "";
            st2.dTriggerLevel = 0;
            st2.dTimeRange = GetTotalTime() + st.dFrontTime + st.dEndTime;
            st2.strSaveFileName = strDir + "\\Wave.png";
            alOscCalParms.Add(st2);

            return true;
        }

        public Panel GetPanel()
        {
            return panel2;
        }

        private void waveChart1_Load(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void cbxPulse_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSwitches();
        }
    }
}