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
    public partial class ChangAnPulse7eTest : UserControl
    {
        public ChangAnPulse7eTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        double dUa, dUsmax, dUsmin;
        double dT1, dT2, dT3;
        double dStartTime, dEndTime, dPulseInterva;
        double dAttn;
        int iTestCycles;
        private void InitParms()
        {
            dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100;
            dUa = Convert.ToDouble(nudUa.Value);
            dUsmax = Convert.ToDouble(nudUsmax.Value);
            dUsmin = Convert.ToDouble(nudUsmin.Value);
            //dUa = Convert.ToDouble(nudUa.Value) * dAttn;
            //dUsmax = Convert.ToDouble(nudUsmax.Value) * dAttn;
            //dUsmin = Convert.ToDouble(nudUsmin.Value) * dAttn;
            dT1 = Convert.ToDouble(nudT1.Value);
            dT2 = Convert.ToDouble(nudT2.Value);
            dT3 = Convert.ToDouble(nudT3.Value);
            dStartTime = Convert.ToDouble(nudStartTime.Value);
            dEndTime = Convert.ToDouble(nudEndTime.Value);
            dPulseInterva = Convert.ToDouble(nudPulseInterval.Value);
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            InitParms();

            stbl.AddRow(dTime, dUsmin);
            dTime += dT1;
            stbl.AddRow(dTime, dUsmax);
            dTime += dT2;
            stbl.AddRow(dTime, dUsmax);
            dTime += dT3;
            stbl.AddRow(dTime, dUsmin);
            dTime += dT2;
            stbl.AddRow(dTime, dUsmin);
            dTime += dT1;
            stbl.AddRow(dTime, dUa);
            dTime += dT2;
            stbl.AddRow(dTime, dUa);
            dTime += dT1;
            stbl.AddRow(dTime, dUsmax);
            dTime += dT2;
            stbl.AddRow(dTime, dUsmax);
            dTime += dT3;
            stbl.AddRow(dTime, dUsmin);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUa.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USMIN");
            xe2.InnerText = nudUsmin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USMAX");
            xe2.InnerText = nudUsmax.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T2");
            xe2.InnerText = nudT2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T3");
            xe2.InnerText = nudT3.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UA")
                {
                    nudUa.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "USMIN")
                {
                    nudUsmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "USMAX")
                {
                    nudUsmax.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T1")
                {
                    nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T2")
                {
                    nudT2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T3")
                {
                    nudT3.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        double dTotalTime;
        public double GetTotalTime()
        {
            InitParms();
            double dTime = dStartTime;
            double dPulseTime = dT1 + dT2 + dT3 + dT2 + dT1 + dT2 + dT1 + dT2 + dT3;
            dTime += (dPulseTime + dPulseInterva) * iTestCycles;
            dTime += dEndTime;
            dTime += 2;

            return dTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        //int iTestCycles;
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
            dSampleRate = 100000;
            double dSampleTime = 1.0 / dSampleRate;
            double dT = 0.001;

            int num = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_Ua = Utils.GetRamp(dUa, dUa, num);
            alWaves.Add(alData_Ua);
            alWaveNames.Add("ua");

            num = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_Usmax = Utils.GetRamp(dUsmax, dUsmax, num);
            alWaves.Add(alData_Usmax);
            alWaveNames.Add("usmax");

            num = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData_Usmin = Utils.GetRamp(dUsmin, dUsmin, num);
            alWaves.Add(alData_Usmin);
            alWaveNames.Add("usmin");

            num = Convert.ToInt32(dT1 / dSampleTime);
            ArrayList alData_min_max = Utils.GetRamp(dUsmin, dUsmax, num);
            alWaves.Add(alData_min_max);
            alWaveNames.Add("min_max");

            num = Convert.ToInt32(dT3 / dSampleTime);
            ArrayList alData_max_min = Utils.GetRamp(dUsmax, dUsmin, num);
            alWaves.Add(alData_max_min);
            alWaveNames.Add("max_min");

            num = Convert.ToInt32(dT1 / dSampleTime);
            ArrayList alData_min_a = Utils.GetRamp(dUsmin, dUa, num);
            alWaves.Add(alData_min_a);
            alWaveNames.Add("min_a");

            num = Convert.ToInt32(dT1 / dSampleTime);
            ArrayList alData_a_max = Utils.GetRamp(dUa, dUsmax, num);
            alWaves.Add(alData_a_max);
            alWaveNames.Add("a_max");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            var al = Utils.GetRamp(dPowerSupply, dUsmin, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_min");

            iPoints = Convert.ToInt32(0.001 * dSampleRate);
            al = Utils.GetRamp(dUsmin, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("min_p");

            alPlayWaveNames.Add("p_min");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("usmin");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dStartTime / dT));
            alPlayWaveMarkPoints.Add(10);
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("min_max");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("usmax");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("max_min");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("usmin");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("min_a");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("a_max");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("usmax");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("max_min");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                if (dPulseInterva > 0)
                {
                    alPlayWaveNames.Add("usmin");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPulseInterva / dT));
                    alPlayWaveMarkPoints.Add(10);
                }
            }
            alPlayWaveNames.Add("usmin");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dEndTime / dT));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("min_p");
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