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
    public partial class FordCI260VoltageDropoutImmunityTest : UserControl
    {
        public FordCI260VoltageDropoutImmunityTest(string strTestLevel, string strTestSeverity, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            SetCI260TestLevel(strTestLevel, strTestSeverity);

        }
        string m_strType = "A";
        private void SetCI260TestLevel(string strTestLevel, string strTestSeverity)
        {
            cbxT.Items.Clear();
            if (strTestSeverity == "")
            {
                if ((strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveC_12V
                    || strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveC_24V))
                {
                    cbxT.Items.Add("100µs");
                    cbxT.Items.Add("300µs");
                    cbxT.Items.Add("500µs");
                }
                else
                {
                    cbxT.Items.Add("100µs");
                    cbxT.Items.Add("300µs");
                    cbxT.Items.Add("500µs");
                    cbxT.Items.Add("2ms");
                    cbxT.Items.Add("5ms");
                    cbxT.Items.Add("10ms");
                    cbxT.Items.Add("30ms");
                    cbxT.Items.Add("50ms");
                }

                cbxT.Text = "100µs";
            }
            else
            {
                if (strTestSeverity == Const.FMC1278.CI260.T.str100uS)
                    cbxT.Items.Add("100µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str300uS)
                    cbxT.Items.Add("300µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str500uS)
                    cbxT.Items.Add("500µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str2mS)
                    cbxT.Items.Add("2ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str5mS)
                    cbxT.Items.Add("5ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str10mS)
                    cbxT.Items.Add("10ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str30mS)
                    cbxT.Items.Add("30ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str50mS)
                    cbxT.Items.Add("50ms");

                cbxT.SelectedIndex = 0;
            }

            m_strType = "A";
            switch (strTestLevel)
            {
                case Const.FMC1278.CI260.TestLevel.strWaveA_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveA_24V:
                    m_strType = "A";
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveB_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_24V:
                    m_strType = "B";
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveC_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_24V:
                    m_strType = "C";
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveD_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_24V:
                    m_strType = "D";
                    break;

                default:
                    break;
            }

            switch (strTestLevel)
            {
                case Const.FMC1278.CI260.TestLevel.strWaveA_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_12V:
                    nudU1.Value = 13.5M;
                    break;

                case Const.FMC1278.CI260.TestLevel.strWaveA_24V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_24V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_24V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_24V:
                    nudU1.Value = 27M;
                    break;

                default:
                    break;
            }

            //DrawWave();
        }

        public void SetCI260TestLevel(string testLevel)
        {
            SetCI260TestLevel(testLevel, "");
        }

        private double GetT()
        {
            string text = cbxT.Text;

            if (text.EndsWith("µs"))
            {
                text = text.TrimEnd("µs".ToCharArray());
                return Convert.ToDouble(text) / 1000000;
            }
            else if (text.EndsWith("ms"))
            {
                text = text.TrimEnd("ms".ToCharArray());
                return Convert.ToDouble(text) / 1000;
            }

            return 0;
        }

        const int iSampleNumPerT = 20;
        public SimpleTable GetWaveData_1(double dTime)
        {
            double dLevel = Convert.ToDouble(nudU1.Value);
            int iSamplePoints = Convert.ToInt32(dTime / GetT() * iSampleNumPerT);

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iSamplePoints; i++)
            {
                stbl.AddRow(i, dLevel);
            }
            return stbl;
        }

        public SimpleTable GetWaveData_2()
        {
            double dVp = Convert.ToDouble(nudU1.Value);
            double dV1 = Convert.ToDouble(nudU2.Value);
            SimpleTable stbl = new SimpleTable(2);
            int iPoints = 0;

            if (m_strType == "A")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < iSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }

                    for (int j = 0; j < iSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }
            else if (m_strType == "B")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < iSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }

                    for (int j = 0; j < iSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }

            }
            else if (m_strType == "C")
            {
                for (int j = 0; j < iSampleNumPerT; j++)
                {
                    stbl.AddRow(iPoints, dV1);
                    iPoints++;
                }
            }
            else if (m_strType == "D")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < iSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }

                    for (int j = 0; j < iSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }

            return stbl;
        }

        public SimpleTable GetWaveData()
        {
            double dPreTime = GetT() * 3;
            SimpleTable stbl_1 = GetWaveData_1(dPreTime);
            SimpleTable stbl_2 = GetWaveData_2();

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                stbl.AddRow(stbl_1.GetValue(i, 0), stbl_1.GetValue(i, 1));
            }
            for (int i = 0; i < stbl_2.RowCount; i++)
            {
                stbl.AddRow(stbl_2.GetValue(i, 0), stbl_2.GetValue(i, 1));
            }
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                stbl.AddRow(stbl_1.GetValue(i, 0), stbl_1.GetValue(i, 1));
            }

            double dSampleT = GetT() * 1000 / iSampleNumPerT;  // ms
            for (int i = 0; i < stbl.RowCount; i++)
            {
                stbl.SetValue(i, 0, dSampleT * i);
            }

            return stbl;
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
            xe2.InnerText = nudU1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudU2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nud_t1.Value.ToString();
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
                    nudU1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U2")
                {
                    nudU2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t1")
                {
                    nud_t1.Value = Convert.ToDecimal(xe_1.InnerText);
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

            return dTotalTime + 1;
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
            dU1 = Convert.ToDouble(nudU1.Value);
            dU2 = Convert.ToDouble(nudU2.Value);
            d_t1 = Convert.ToDouble(nud_t1.Value) * 60;

            d_tr = Convert.ToDouble(nud_tr.Value) / 1000;
            d_tf = Convert.ToDouble(nud_tf.Value) / 1000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            dSampleRate = 1.0 / GetT() * iSampleNumPerT;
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
        double dTotalTime;
        private void BuildWave()
        {
            alWaves = new ArrayList();
            alWaveNames = new ArrayList();
            alPlayWaveNames = new ArrayList();
            alPlayWaveRepeatTimes = new ArrayList();
            alPlayWaveMarkPoints = new ArrayList();

            InitParms();

            double dIntervalTime = GetT() * 100;
            double dSeperationTime = 20;  //s
            int iIntervalRepeatTimes = Convert.ToInt32(dSeperationTime / dIntervalTime);

            double dAttn = 1; // Convert.ToDouble(nudAttn.Value) / 100.0;
            SimpleTable stbl_beforetest = GetWaveData_1(dIntervalTime);
            SimpleTable stbl_aftertest = GetWaveData_1(dIntervalTime);
            SimpleTable stbl_1 = GetWaveData_1(dIntervalTime);
            SimpleTable stbl_2 = GetWaveData_2();
            ArrayList alData_beforetest = new ArrayList();
            ArrayList alData_aftertest = new ArrayList();
            ArrayList alData_1 = new ArrayList();
            ArrayList alData_2 = new ArrayList();
            for (int i = 0; i < stbl_beforetest.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl_beforetest.GetValue(i, 1)) * dAttn;
                alData_beforetest.Add(dVal);
            }
            for (int i = 0; i < stbl_aftertest.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl_aftertest.GetValue(i, 1)) * dAttn;
                alData_aftertest.Add(dVal);
            }
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl_1.GetValue(i, 1)) * dAttn;
                alData_1.Add(dVal);
            }
            for (int i = 0; i < stbl_2.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl_2.GetValue(i, 1)) * dAttn;
                alData_2.Add(dVal);
            }

            alWaves = new ArrayList();
            alWaves.Add(alData_1);
            alWaves.Add(alData_2);
            alWaves.Add(alData_beforetest);
            alWaves.Add(alData_aftertest);

            alWaveNames = new ArrayList();
            alWaveNames.Add("wav_one");
            alWaveNames.Add("wav_two");
            alWaveNames.Add("wav_bef");
            alWaveNames.Add("wav_aft");

            //ArrayList alPlayWaveNames = new ArrayList();
            if (nud_t1.Value > 0)
            {
                alPlayWaveNames.Add("wav_bef");
            }
            alPlayWaveNames.Add("wav_two");
            alPlayWaveNames.Add("wav_one");
            alPlayWaveNames.Add("wav_two");
            alPlayWaveNames.Add("wav_one");
            alPlayWaveNames.Add("wav_two");
            if (nud_tr.Value > 0)
            {
                alPlayWaveNames.Add("wav_aft");
            }

            double dSampleTime = GetT() / iSampleNumPerT;
            dTotalTime = 0;
            //ArrayList alPlayRepeatTimes = new ArrayList();

            if (nud_t1.Value > 0)
            {
                int iRepeatTimes = Convert.ToInt32(Convert.ToDouble(nud_t1.Value) / dIntervalTime);
                alPlayWaveRepeatTimes.Add(iRepeatTimes);
                dTotalTime += stbl_beforetest.RowCount * dSampleTime * iRepeatTimes;
            }

            alPlayWaveRepeatTimes.Add(1);
            dTotalTime += stbl_2.RowCount * dSampleTime * 1;

            alPlayWaveRepeatTimes.Add(iIntervalRepeatTimes);
            dTotalTime += stbl_2.RowCount * dSampleTime * iIntervalRepeatTimes;

            alPlayWaveRepeatTimes.Add(1);
            dTotalTime += stbl_2.RowCount * dSampleTime * 1;

            alPlayWaveRepeatTimes.Add(iIntervalRepeatTimes);
            dTotalTime += stbl_2.RowCount * dSampleTime * iIntervalRepeatTimes;

            alPlayWaveRepeatTimes.Add(1);
            dTotalTime += stbl_2.RowCount * dSampleTime * 1;

            if (nud_tr.Value > 0)
            {
                int iRepeatTimes = Convert.ToInt32(Convert.ToDouble(nud_tr.Value) / dIntervalTime);
                alPlayWaveRepeatTimes.Add(iRepeatTimes);
                dTotalTime += stbl_aftertest.RowCount * dSampleTime * iRepeatTimes;
            }

            dTotalTime *= Convert.ToDouble(nudTestCycles.Value);

            //ArrayList alPlayMarkPoints = new ArrayList();
            if (nud_t1.Value > 0)
            {
                alPlayWaveMarkPoints.Add(10);
            }
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveMarkPoints.Add(10);
            if (nud_tf.Value > 0)
            {
                alPlayWaveMarkPoints.Add(10);
            }

            double dSampleRate = 1.0 / GetT() * iSampleNumPerT;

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
    }
}