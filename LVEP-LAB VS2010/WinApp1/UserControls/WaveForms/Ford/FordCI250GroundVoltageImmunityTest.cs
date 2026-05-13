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
    public partial class FordCI250GroundVoltageImmunityTest : UserControl
    {

        private double[] dVoltages = new double[10];
        private double[] dVoltages_Other = new double[10] { 5, 3.65, 2.67, 1.95, 1.42, 1.04, 0.76, 0.55, 0.41, 0.30 };
        private double[] dVoltages_AS = new double[10] { 0.5, 0.365, 0.267, 0.195, 0.142, 0.104, 0.076, 0.055, 0.041, 0.030 };

        //private double dSampleRate = 50000000;

        private double[] dDelays_1 = new double[20] { 0.1, 0.5, 0.2, 0.7, 0.5, 0.4, 0.3, 0.4, 0.6, 0.6,
                                                      0.2, 0.3, 0.6, 0.5, 0.3, 0.1, 0.1, 0.3, 0.4, 0.2 };
        private double[] dDelays_2 = new double[20] { 0.2, 1.0, 0.4, 1.4, 1.0, 0.8, 0.6, 0.8, 1.2, 1.2,
                                                      0.4, 0.6, 1.2, 1.0, 0.6, 0.2, 0.2, 0.6, 0.8, 0.4};
        private double[] dDelays_3 = new double[20] { 0.5, 2.5, 1.0, 3.5, 2.5, 2.0, 1.5, 2.0, 3.0, 3.0,
                                                      1.0, 1.5, 3.0, 2.5, 1.5, 0.5, 0.5, 1.5, 2.0, 1.0};
        private double[] dDelays_4 = new double[20] { 1, 5, 2, 7, 5, 4, 3, 4, 6, 6,
                                                      2, 3, 6, 5, 3, 1, 1, 3, 4, 2 };
        private double[] dDelays = new double[20];

        private double[] dPosVoltages = new double[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 };
        private double[] dNegVoltages = new double[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 };
        private double[] dPosInterval = new double[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 };
        private double[] dNegInterval = new double[] { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 };

        public FordCI250GroundVoltageImmunityTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            SetCI250TestLevel(strTestLevel);
        }

        public void SetCI250TestLevel(string testLevel)
        {
            if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence1)
                SetCI250TestLevel(dDelays_1, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence2)
                SetCI250TestLevel(dDelays_2, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence3)
                SetCI250TestLevel(dDelays_3, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence4)
                SetCI250TestLevel(dDelays_4, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence1)
                SetCI250TestLevel(dDelays_1, dVoltages_Other);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence2)
                SetCI250TestLevel(dDelays_2, dVoltages_Other);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence3)
                SetCI250TestLevel(dDelays_3, dVoltages_Other);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence4)
                SetCI250TestLevel(dDelays_4, dVoltages_Other);
            else if (testLevel == "Sequence1")
                SetCI250TestLevel(dDelays_1, dVoltages_Other);
            else if (testLevel == "Sequence2")
                SetCI250TestLevel(dDelays_2, dVoltages_Other);
            else if (testLevel == "Sequence3")
                SetCI250TestLevel(dDelays_3, dVoltages_Other);
            else if (testLevel == "Sequence4")
                SetCI250TestLevel(dDelays_4, dVoltages_Other);
        }

        public void SetCI250TestLevel(double[] _dDelays, double[] _dVoltages)
        {
            for (int i = 0; i < _dDelays.Length; i++)
            {
                dDelays[i] = _dDelays[i];
            }
            for (int i = 0; i < _dVoltages.Length; i++)
            {
                dVoltages[i] = _dVoltages[i];
            }
            for (int i = 0; i < dDelays.Length; i++)
            {
                dDelays[i] /= 1000.0;
            }
            DrawWave();
        }

        private SimpleTable GetSineWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            int iPoints = 0;
            for (int j = 0; j < dVoltages.Length; j++)
            {
                double dV = dVoltages[j] * dPosVoltages[j] / 5.0;
                double dVNeg = dVoltages[j] * dNegVoltages[j] / 5.0;
                double interval = dPosInterval[j] * 1E-6;//正极时间间隔
                double intervalNeg = dNegInterval[j] * 1E-6;
                int num = Convert.ToInt32(interval * dSampleRate);
                int numNeg = Convert.ToInt32(intervalNeg * dSampleRate);

                for (int k = 0; k < num; k++)
                {
                    double dLevel = dV * Math.Sin(Math.PI * k / num);
                    stbl.AddRow(iPoints, dLevel);
                    iPoints++;
                }
                for (int k = 0; k < numNeg; k++)
                {
                    double dLevel = -dVNeg * Math.Sin(Math.PI * k / numNeg);
                    stbl.AddRow(iPoints, dLevel);
                    iPoints++;
                }
            }

            return stbl;
        }

        private SimpleTable GetIntervalWave(double dTime)
        {
            double dT = 1.0 / dSampleRate;
            int num = Convert.ToInt32(dTime / dT);
            SimpleTable stbl = new SimpleTable(2);
            int iPoints = 0;

            for (int i = 0; i < num; i++)
            {
                stbl.AddRow(iPoints, 0);
                iPoints++;
            }
            return stbl;
        }

        private double GetIntervalTime()
        {
            return dDelays[0];
        }

        public SimpleTable GetWaveData()
        {
            SimpleTable stbl = new SimpleTable(2);
            SimpleTable stbl_1 = GetSineWave();
            SimpleTable stbl_2 = new SimpleTable( 2 );
            for (int i = 0; i < dDelays.Length; i++)
            {
                for (int j = 0; j < stbl_1.RowCount; j++)
                {
                    stbl.AddRow(stbl_1.GetValue(j, 0), stbl_1.GetValue(j, 1));
                }
                stbl_2 = GetIntervalWave(dDelays[i]);
                for (int j = 0; j < stbl_2.RowCount; j++)
                {
                    stbl.AddRow(stbl_2.GetValue(j, 0), stbl_2.GetValue(j, 1));
                }
            }

            for (int i = 0; i < stbl.RowCount; i++)
            {
                stbl.SetValue(i, 0, 1.0 /dSampleRate * i * 1000);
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

            return (d_tr + d_t1 + d_tf) * iTestCycles + 4;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate = 50000000, dSampleTime;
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
            d_t1 = Convert.ToDouble(nud_t1.Value) ;

            d_tr = Convert.ToDouble(nud_tr.Value) / 1000;
            d_tf = Convert.ToDouble(nud_tf.Value) / 1000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            dSampleRate = 50000000;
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
            dT = 0.001;
            SimpleTable stbl_1 = GetSineWave();
            ArrayList alData_Sine = new ArrayList();
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                double dLevel = Convert.ToDouble(stbl_1.GetValue(i, 1));
                alData_Sine.Add(dLevel);
            }
            double dMax = -100000, dMin = 1000000;
            for (int i = 0; i < alData_Sine.Count; i++)
            {
                double level = (double)alData_Sine[i];
                if (level > dMax)
                    dMax = level;
                if (level < dMin)
                    dMin = level;
            }

            alWaveNames.Add("mysine");
            alWaves.Add(alData_Sine);

            SimpleTable stbl_2 = GetIntervalWave(GetIntervalTime());
            ArrayList alData_interval = new ArrayList();
            for (int i = 0; i < stbl_2.RowCount; i++)
            {
                double dLevel = Convert.ToDouble(stbl_2.GetValue(i, 1));
                alData_interval.Add(dLevel);
            }

            alWaveNames.Add("myint");
            alWaves.Add(alData_interval);

            int iPoints = Convert.ToInt32(dT * dSampleRate);
            var al = Utils.GetRamp(0, 0, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1");

            alPlayWaveNames.Add("u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            for (int i = 0; i < dDelays.Length; i++)
            {
                alPlayWaveNames.Add("mysine");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("myint");
                int iNum = Convert.ToInt32(dDelays[i] / GetIntervalTime());
                alPlayWaveRepeatTimes.Add(iNum);
                alPlayWaveMarkPoints.Add(10);
            }

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            dMaxV += dPowerSupply;
            //Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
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