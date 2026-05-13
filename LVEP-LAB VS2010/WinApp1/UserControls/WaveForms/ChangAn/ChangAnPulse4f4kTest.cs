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
    public partial class ChangAnPulse4f4kTest : UserControl
    {
        public ChangAnPulse4f4kTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            cbxTestType.Text = strTestLevel;
            SetParms(strTestLevel);

            dSampleRate = 100000;
            dSamplTime = 1.0 / dSampleRate;

        }
        double dSineHz = 2;
        double dT_UL, dT_US, dT_Sine, dT_UB;
        double dSamplTime;
        double dAttn, dUB, dUL, dUS, dUC, dSinVpp, dVSine;
        double dTr, dT6, dT7, dT8, dT9, dTf, dTUL, dTPulseInterval;
        private void InitParms()
        {
            //dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            dUB = Convert.ToDouble(nudUB.Value);
            dUL = Convert.ToDouble(nudUL.Value);
            dUS = Convert.ToDouble(nudUS.Value);
            dUC = Convert.ToDouble(nudUC.Value);
            dSinVpp = Convert.ToDouble(nudSineVpp.Value);
            dVSine = dUC + dSinVpp / 2;

            dTr = Convert.ToDouble(nudTr.Value) / 1000;
            dT6 = Convert.ToDouble(nudT6.Value) / 1000;
            dT7 = Convert.ToDouble(nudT7.Value) / 1000;
            dT8 = Convert.ToDouble(nudT8.Value);
            dT9 = Convert.ToDouble(nudT9.Value);
            dTf = Convert.ToDouble(nudTf.Value) / 1000;
            dTUL = Convert.ToDouble(nudTUL.Value);
            dTPulseInterval = Convert.ToDouble(nudPulseInterval.Value);

            dT_UL = 0.001;
            dT_US = 0.001;
            dT_Sine = 1 / dSineHz;
            //dT_UL_ = 0.01;
            dT_UB = 0.001;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            InitParms();

            double dTime = 0;
            stbl.AddRow(dTime, dUL);
            dTime += dTr;
            stbl.AddRow(dTime, dUS);
            dTime += dT6;
            stbl.AddRow(dTime, dUS);
            dTime += dT7;

            ArrayList alSine = GetSineData();
            int num = Convert.ToInt32(dT8 * dSineHz);
            for (int i = 0; i < num; i++)
            {
                for (int j = 0; j < alSine.Count; j++)
                {
                    dTime += dSamplTime;
                    stbl.AddRow(dTime, (double)alSine[j]);
                }
            }

            dTime += dTf;
            stbl.AddRow(dTime, dUL);
            dTime += dTUL;
            stbl.AddRow(dTime, dUL);
            stbl.AddRow(dTime, dUB);
            dTime += dT9;
            stbl.AddRow(dTime, dUB);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private ArrayList GetSineData() // 一个正弦波
        {
            ArrayList al = new ArrayList();

            int num = Convert.ToInt32(dSampleRate / dSineHz);
            double dTime = 0;
            for (int i = 0; i < num; i++)
            {
                al.Add(dVSine - dSinVpp / 2 * Math.Sin(2.0 * Math.PI * dSineHz * dTime));
                dTime += dSamplTime;
            }

            return al;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUB.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UL");
            xe2.InnerText = nudUL.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUS.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UC");
            xe2.InnerText = nudUC.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("Tr");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T6");
            xe2.InnerText = nudT6.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T7");
            xe2.InnerText = nudT7.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T8");
            xe2.InnerText = nudT8.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T9");
            xe2.InnerText = nudT9.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("Tf");
            xe2.InnerText = nudTf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TUL");
            xe2.InnerText = nudTUL.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STARTTIME");
            xe2.InnerText = nudStartTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ENDTIME");
            xe2.InnerText = nudEndTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("PULSEINTERVAL");
            xe2.InnerText = nudPulseInterval.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("ATTN");
            //xe2.InnerText = nudAttn.Value.ToString();
            //xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCKLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("SINEVPP");
            xe2.InnerText = nudSineVpp.Value.ToString();
            xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("EUTV");
            //xe2.InnerText = nudEUTvoltage.Value.ToString();
            //xe1.AppendChild(xe2);


            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UB")
                {
                    nudUB.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UL")
                {
                    nudUL.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "US")
                {
                    nudUS.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UC")
                {
                    nudUC.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "Tr")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T6")
                {
                    nudT6.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T7")
                {
                    nudT7.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T8")
                {
                    nudT8.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T9")
                {
                    nudT9.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "Tf")
                {
                    nudTf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TUL")
                {
                    nudTUL.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "STARTTIME")
                {
                    nudStartTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ENDTIME")
                {
                    nudEndTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "PULSEINTERVAL")
                {
                    nudPulseInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                //if (xe_1.Name == "ATTN")
                //{
                //    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                if (xe_1.Name == "TESTCYCKLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                //if (xe_1.Name == "EUTV")
                //{
                //    nudEUTvoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                if (xe_1.Name == "SINEVPP")
                {
                    nudSineVpp.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double dTime = Convert.ToDouble(nudStartTime.Value);
            double dPulseTime = Convert.ToDouble(nudTr.Value) / 1000
                               + Convert.ToDouble(nudT6.Value) / 1000
                               + Convert.ToDouble(nudT7.Value) / 1000
                               + Convert.ToDouble(nudT8.Value)
                               + Convert.ToDouble(nudTf.Value) / 1000
                               + Convert.ToDouble(nudTUL.Value)
                               + Convert.ToDouble(nudT9.Value)
                               + Convert.ToDouble(nudPulseInterval.Value);
            dTime += dPulseTime * Convert.ToDouble(nudTestCycles.Value);
            dTime += Convert.ToDouble(nudEndTime.Value);
            dTime += 2;
            return dTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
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
            double dPulseInterval = Convert.ToDouble(nudPulseInterval.Value);

            ArrayList alData_UL = new ArrayList();
            int num = Convert.ToInt32(dT_UL / dSamplTime);
            for (int i = 0; i < num; i++)
            {
                alData_UL.Add(dUL);
            }
            alWaves.Add(alData_UL);
            alWaveNames.Add("ul");

            num = Convert.ToInt32(dTr / dSamplTime);
            ArrayList alData_UL_US = Utils.GetRamp(dUL, dUS, num);
            alWaves.Add(alData_UL_US);
            alWaveNames.Add("ul_us");

            num = Convert.ToInt32(dT_US / dSamplTime);
            ArrayList alData_US = Utils.GetRamp(dUS, dUS, num);
            alWaves.Add(alData_US);
            alWaveNames.Add("us");

            num = Convert.ToInt32(dT7 / dSamplTime);
            ArrayList alData_US_Sine = Utils.GetRamp(dUS, dVSine, num);
            alWaves.Add(alData_US_Sine);
            alWaveNames.Add("us_sine");

            ArrayList alData_Sine = GetSineData();
            alWaves.Add(alData_Sine);
            alWaveNames.Add("sine");

            num = Convert.ToInt32(dTf / dSamplTime);
            ArrayList alData_Sine_UL = Utils.GetRamp(dVSine, dUL, num);
            alWaves.Add(alData_Sine_UL);
            alWaveNames.Add("sine_ul");

            num = Convert.ToInt32(dT_UB / dSamplTime);
            ArrayList alData_UB = Utils.GetRamp(dUB, dUB, num);
            alWaves.Add(alData_UB);
            alWaveNames.Add("ub");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            ArrayList al = Utils.GetRamp(dPowerSupply, dUL, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_ul");

            iPoints = Convert.ToInt32(0.001 * dSampleRate);
            al = Utils.GetRamp(dUL, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("ul_p");

            alPlayWaveNames.Add("p_ul");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));


            double dStartTime = Convert.ToDouble(nudStartTime.Value);
            double dEndTime = Convert.ToDouble(nudEndTime.Value);
            alPlayWaveNames.Add("ul");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dStartTime / dT_UL));
            alPlayWaveMarkPoints.Add(10);
            int iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("ul_us");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("us");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT6 / dT_US));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("us_sine");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("sine");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT8 / dT_Sine));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("sine_ul");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("ul");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTUL / dT_UL));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("ub");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT9 / dT_UB));
                alPlayWaveMarkPoints.Add(10);

                if (dPulseInterval > 0)
                {
                    alPlayWaveNames.Add("ul");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTPulseInterval / dT_UL));
                    alPlayWaveMarkPoints.Add(10);
                }
            }

            alPlayWaveNames.Add("ul");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dEndTime / dT_UL));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("ul_p");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);
            dMaxV = Math.Max(dPowerSupply, dMaxV);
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

        public void SetCommonParms(ChangAnCommonParmsForm bbf)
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
            st.dTriggerLevel = (dUB + dUS) / 2;
            st.dTimeRange = dTr * 4;
            st.strSaveFileName = strDir + "\\Rise.png";
            alOscCalParms.Add( st );

            structOscCalParms st1 = new structOscCalParms();
            st1.strTriggerSource = "CH" + (iCalPort + 1);
            st1.dProbeScale = dCalProbeScale;
            st1.strCoupleMode = strCalCoupleMode;

            st1.strCalTitle = "Fall";
            st1.strTriggerType = "Auto";
            st1.strTriggerMode = "Fall";
            st1.dTriggerLevel = (dUB + dUS) / 2;
            st1.dTimeRange = dTf * 4;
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

        private void SetParms(string strTestType)
        {
            if (strTestType == "Pulse4f")
            {
                nudUB.Value = 12M;
                nudUL.Value = 6.5M;
                nudUS.Value = 3M;
                nudUC.Value = 3.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudT9.Value = 10M;
                nudTf.Value = 100M;
                nudTestCycles.Value = 10M;
                nudSineVpp.Value = 2M;
                cbxTestType.SelectedIndex = 0;
            }
            else if (strTestType == "Pulse4g")
            {
                nudUB.Value = 12M;
                nudUL.Value = 7.5M;
                nudUS.Value = 4M;
                nudUC.Value = 4.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudT9.Value = 10M;
                nudTf.Value = 100M;
                nudTestCycles.Value = 10M;
                nudSineVpp.Value = 2M;
                //cbxTestType.SelectedIndex = 1;
            }
            else if (strTestType == "Pulse4h")
            {
                nudUB.Value = 12M;
                nudUL.Value = 8.5M;
                nudUS.Value = 5M;
                nudUC.Value = 5.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudT9.Value = 10M;
                nudTf.Value = 100M;
                nudTestCycles.Value = 10M;
                nudSineVpp.Value = 2M;
                //cbxTestType.SelectedIndex = 2;
            }
            else if (strTestType == "Pulse4i")
            {
                nudUB.Value = 12M;
                nudUL.Value = 9.5M;
                nudUS.Value = 6M;
                nudUC.Value = 6.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudT9.Value = 10M;
                nudTf.Value = 40M;
                nudTestCycles.Value = 10M;
                nudSineVpp.Value = 2M;
                //cbxTestType.SelectedIndex = 3;
            }
            else if (strTestType == "Pulse4j")
            {
                nudUB.Value = 12M;
                nudUL.Value = 10.5M;
                nudUS.Value = 7M;
                nudUC.Value = 7.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudT9.Value = 10M;
                nudTf.Value = 40M;
                nudTestCycles.Value = 10M;
                nudSineVpp.Value = 2M;
                //cbxTestType.SelectedIndex = 4;
            }
            else if (strTestType == "Pulse4k")
            {
                nudUB.Value = 12M;
                nudUL.Value = 11.5M;
                nudUS.Value = 8M;
                nudUC.Value = 8.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudT9.Value = 10M;
                nudTf.Value = 40M;
                nudTestCycles.Value = 10M;
                nudSineVpp.Value = 2M;
                //cbxTestType.SelectedIndex = 5;
            }
        }

        private void cbxTestType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetParms(cbxTestType.Text);
        }
    }
}