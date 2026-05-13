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
    public partial class GB28046PowerSupplyTest : UserControl
    {
        public GB28046PowerSupplyTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel.Contains("12V_CodeA"))
            {
                nudMinVoltage.Value = 6M;
                nudMaxVoltage.Value = 16M;
            }
            if (strTestLevel.Contains("12V_CodeB"))
            {
                nudMinVoltage.Value = 8M;
                nudMaxVoltage.Value = 16M;
            }
            if (strTestLevel.Contains("12V_CodeC"))
            {
                nudMinVoltage.Value = 9M;
                nudMaxVoltage.Value = 16M;
            }
            if (strTestLevel.Contains("12V_CodeD"))
            {
                nudMinVoltage.Value = 10.5M;
                nudMaxVoltage.Value = 16M;
            }
            if (strTestLevel.Contains("24V_CodeE"))
            {
                nudMinVoltage.Value = 10M;
                nudMaxVoltage.Value = 32M;
            }
            if (strTestLevel.Contains("24V_CodeF"))
            {
                nudMinVoltage.Value = 16M;
                nudMaxVoltage.Value = 32M;
            }
            if (strTestLevel.Contains("24V_CodeG"))
            {
                nudMinVoltage.Value = 22M;
                nudMaxVoltage.Value = 32M;
            }
            if (strTestLevel.Contains("24V_CodeH"))
            {
                nudMinVoltage.Value = 18M;
                nudMaxVoltage.Value = 32M;
            }

        }

        public SimpleTable GetWaveData()
        {
            InitParms();

            double dVmin = Convert.ToDouble(nudMinVoltage.Value);
            double dVmax = Convert.ToDouble(nudMaxVoltage.Value);
            SimpleTable stbl = new SimpleTable(2);
            double dt = 0;
            stbl.AddRow(dt, dVmin);
            dt += dMinTestTime;
            stbl.AddRow(dt, dVmin);
            stbl.AddRow(dt, dVmax);
            dt += dMaxTestTime;
            stbl.AddRow(dt, dVmax);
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

            xe2 = xmlDoc.CreateElement("MAXPOWER");
            xe2.InnerText = nudMaxVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("MINVOLTAGE");
            xe2.InnerText = nudMinVoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("EUTV");
            xe2.InnerText = nudEUTvoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("MAXTESTTIME");
            xe2.InnerText = nud_maxTestTime.Value.ToString();
            xe1.AppendChild(xe2);


            xe2 = xmlDoc.CreateElement("MINTESTTIME");
            xe2.InnerText = nud_minTestTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);
                if (xe_1.Name == "MAXPOWER")
                {
                    nudMaxVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "MINVOLTAGE")
                {
                    nudMinVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "EUTV")
                {
                    nudEUTvoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "MAXTESTTIME")
                {
                    nud_maxTestTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "MINTESTTIME")
                {
                    nud_minTestTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return dMinTestTime + dMaxTestTime + 2;
        }

        public void InitParms()
        {
            dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            dMaxTestTime = Convert.ToDouble(nud_maxTestTime.Value);
            dMinTestTime = Convert.ToDouble(nud_minTestTime.Value);
            dMinVoltage = Convert.ToDouble(nudMinVoltage.Value);
            dMaxVoltage = Convert.ToDouble(nudMaxVoltage.Value);
            dSampleRate = 10000;
            dSampleTime = 1.0 / dSampleRate;
            dT = 0.1;
        }
        double dAttn;
        double dMaxTestTime, dMinTestTime, dMinVoltage, dMaxVoltage, dSampleRate, dSampleTime, dT;
        double dDCOffset = 0;

        double dU1, dU2, d_t1, d_tr, d_tf;
        //double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        //double dT;
        double dPowerSupply;
        //public void InitParms()
        //{
            
        //    dSampleRate = 1000;
        //    dSampleTime = 1.0 / dSampleRate;
        //}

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
            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int points = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_1 = Utils.GetRamp(dPowerSupply, dMinVoltage, points);
            alWaves.Add(alData_1);
            alWaveNames.Add("p_u2");

            points = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_2 = Utils.GetRamp(dMinVoltage, dMinVoltage, points);
            alWaves.Add(alData_2);
            alWaveNames.Add("u2");

            alData_2 = Utils.GetRamp(dMinVoltage, dMaxVoltage, points);
            alWaves.Add(alData_2);
            alWaveNames.Add("u2_u3");

            points = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_3 = Utils.GetRamp(dMaxVoltage, dMaxVoltage, points);
            alWaves.Add(alData_3);
            alWaveNames.Add("u3");

            alData_2 = Utils.GetRamp(dMaxVoltage, dPowerSupply, points);
            alWaves.Add(alData_2);
            alWaveNames.Add("u3_p");

            alPlayWaveNames.Add("p_u2");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u2");
            alPlayWaveRepeatTimes.Add(dMinTestTime / dT);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u2_u3");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u3");
            alPlayWaveRepeatTimes.Add(dMaxTestTime / dT);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u3_p");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            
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

        public void SetCommonParms(GB28046CommonParmsForm bbf)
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