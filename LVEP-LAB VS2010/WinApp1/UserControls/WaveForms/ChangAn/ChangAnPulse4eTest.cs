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
    public partial class ChangAnPulse4eTest : UserControl
    {
        public ChangAnPulse4eTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            double dUs = Convert.ToDouble(nudUs.Value) * dAttn;
            double dUa = Convert.ToDouble(nudUa.Value) * dAttn;
            double dUb = Convert.ToDouble(nudUb.Value) * dAttn;

            stbl.AddRow(dTime, dUb);
            dTime += Convert.ToDouble(nudT10.Value) / 1000;
            stbl.AddRow(dTime, dUs);
            dTime += Convert.ToDouble(nudT7.Value) / 1000;
            stbl.AddRow(dTime, dUs);
            dTime += Convert.ToDouble(nudT8.Value) / 1000;
            stbl.AddRow(dTime, dUa);
            dTime += Convert.ToDouble(nudT9.Value);
            stbl.AddRow(dTime, dUa);
            dTime += Convert.ToDouble(nudT11.Value) / 1000;
            stbl.AddRow(dTime, dUb);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUs.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUa.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUb.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("T10");
            xe2.InnerText = nudT10.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T11");
            xe2.InnerText = nudT11.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("STARTTIME");
            xe2.InnerText = nudStartTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ENDTIME");
            xe2.InnerText = nudEndTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("EUTV");
            xe2.InnerText = nudEUTvoltage.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nudPulseInterval.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "US")
                {
                    nudUs.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UA")
                {
                    nudUa.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UB")
                {
                    nudUb.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "T10")
                {
                    nudT10.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T11")
                {
                    nudT11.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "INTERVAL")
                {
                    nudPulseInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "EUTV")
                {
                    nudEUTvoltage.Value = Convert.ToDecimal(xe_1.InnerText);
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
            double dTime = Convert.ToDouble(nudStartTime.Value);
            double dPulseTime = Convert.ToDouble(nudT7.Value) / 1000
                              + Convert.ToDouble(nudT8.Value) / 1000
                              + Convert.ToDouble(nudT9.Value)
                              + Convert.ToDouble(nudT10.Value) / 1000
                              + Convert.ToDouble(nudT11.Value) / 1000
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
        public void InitParms()
        {
            dU1 = Convert.ToDouble(nudUb.Value + nudUs.Value);
            dU2 = Convert.ToDouble(nudUb.Value + nudUa.Value);
            d_tf = Convert.ToDouble(nudT10.Value) / 1000;
            d_tr = Convert.ToDouble(nudT11.Value) / 1000;
            dSampleRate = 100000;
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

            double dUs = Convert.ToDouble(nudUb.Value + nudUs.Value);
            double dUa = Convert.ToDouble(nudUb.Value + nudUa.Value);
            double dUb = Convert.ToDouble(nudUb.Value);
            double dT7 = Convert.ToDouble(nudT7.Value) / 1000;
            double dT8 = Convert.ToDouble(nudT8.Value) / 1000;
            double dT9 = Convert.ToDouble(nudT9.Value);
            double dT10 = Convert.ToDouble(nudT10.Value) / 1000;
            double dT11 = Convert.ToDouble(nudT11.Value) / 1000;
            int iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            double dStartTime = Convert.ToDouble(nudStartTime.Value);
            double dEndTime = Convert.ToDouble(nudEndTime.Value);
            double dPulseInterval = Convert.ToInt32(nudPulseInterval.Value);

            double dSampleRate = 100000;
            double dSampleTime = 1 / dSampleRate;
            double dT = 0.005;


            InitParms();
            int iNum = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_Ub = Utils.GetRamp(dUb, dUb, iNum); // dT

            iNum = Convert.ToInt32(dT10 / dSampleTime);
            ArrayList alData_Ub_Us = Utils.GetRamp(dUb, dUs, iNum); // dT10

            iNum = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_Us = Utils.GetRamp(dUs, dUs, iNum); // dT7

            iNum = Convert.ToInt32(dT8 / dSampleTime);
            ArrayList alData_Us_Ua = Utils.GetRamp(dUs, dUa, iNum); // dT8

            iNum = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_Ua = Utils.GetRamp(dUa, dUa, iNum); // dT9

            iNum = Convert.ToInt32(dT11 / dSampleTime);
            ArrayList alData_Ua_Ub = Utils.GetRamp(dUa, dUb, iNum); // dT11

            alWaves.Add(alData_Ub);
            alWaveNames.Add("ub");
            alWaves.Add(alData_Ub_Us);
            alWaveNames.Add("ub_us");
            alWaves.Add(alData_Us);
            alWaveNames.Add("us");
            alWaves.Add(alData_Us_Ua);
            alWaveNames.Add("us_ua");
            alWaves.Add(alData_Ua);
            alWaveNames.Add("ua");
            alWaves.Add(alData_Ua_Ub);
            alWaveNames.Add("ua_ub");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(dT * dSampleRate);
            ArrayList al = Utils.GetRamp(dPowerSupply, dUb, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_ub");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dUb, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("ub_p");

            alPlayWaveNames.Add("p_ub");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("ub");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dStartTime / dT));
            alPlayWaveMarkPoints.Add(10);
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("ub_us");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveNames.Add("us");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT7 / dT));
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveNames.Add("us_ua");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT9 / dT));
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveNames.Add("ua_ub");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                if (dPulseInterval > 0)
                {
                    alPlayWaveNames.Add("ub");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPulseInterval / dT));
                    alPlayWaveMarkPoints.Add(10);
                }
            }
            alPlayWaveNames.Add("ub");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dEndTime / dT));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("ub_p");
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