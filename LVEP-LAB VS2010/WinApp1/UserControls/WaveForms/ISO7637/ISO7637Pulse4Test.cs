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
    public partial class ISO7637Pulse4Test : UserControl
    {
        public ISO7637Pulse4Test(string strTestLevel, MainForm mf, TreeView tv)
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
            InitParms();
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;

            stbl.AddRow(time, dUb);
            time += interval;
            stbl.AddRow(time, dUb);
            time += t10;
            stbl.AddRow(time, dUb + dUs);
            time += t7;
            stbl.AddRow(time, dUb + dUs);
            time += t8;
            stbl.AddRow(time, dUb + dUa);
            time += t9;
            stbl.AddRow(time, dUb + dUa);
            time += t11;
            stbl.AddRow(time, dUb);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        double dUInitial, dUb, dUs, dUa;
        double t10, t7, t8, t9, t11;  // ms
        double interval;
        //int iTestCycles;
        private void InitParms()
        {
            dUInitial = Convert.ToDouble(nud_UA.Value);
            dUb = Convert.ToDouble(nudUB.Value);
            dUa = Convert.ToDouble(nudUa.Value);
            dUs = Convert.ToDouble(nudUs.Value);

            t7 = Convert.ToDouble(nudT7.Value);
            t8 = Convert.ToDouble(nudT8.Value);
            t9 = Convert.ToDouble(nudT9.Value) * 1000;
            t10 = Convert.ToDouble(nudT10.Value);
            t11 = Convert.ToDouble(nudT11.Value);
            interval = Convert.ToDouble(nud_interval.Value) * 1000;
            dSampleRate = 1000;
            dSampleTime = 1.0 / dSampleRate;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            dTotalTime = (interval + t7 + t8 + t9 + t10 + t11) / 1000.0 * iTestCycles + 2;
        }

        public void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("U_A");
            xe2.InnerText = nud_UA.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUB.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUs.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUa.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLE");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nud_interval.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T10");
            xe2.InnerText = nudT10.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("T11");
            xe2.InnerText = nudT11.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("PERF");
            //performanceConfig1.AddPerformance(xmlDoc, xe2);
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("CapturePic");
            //xe2.InnerText = captureCheckBox.Checked.ToString();
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("OSC");
            //xe2.InnerText = tbOsc_V.Text;
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("TIMESCALE");
            //xe2.InnerText = nudTImeScale.Value.ToString();
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("TRIGGERLEVEL");
            //xe2.InnerText = nudTriggerLevel.Value.ToString();
            //xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "U_A")
                {
                    nud_UA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UB")
                {
                    nudUB.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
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
                if (xe_1.Name == "TESTCYCLE")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "INTERVAL")
                {
                    nud_interval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T10")
                {
                    nudT10.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "T11")
                {
                    nudT11.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                //if (xe_1.Name == "PERF")
                //{
                //    performanceConfig1.LoadPerformance(xe_1.ChildNodes);
                //    continue;
                //}
                //if (xe_1.Name == "CapturePic")
                //{
                //    captureCheckBox.Checked = Convert.ToBoolean(xe_1.InnerText);
                //    continue;
                //}
                //if (xe_1.Name == "OSC")
                //{
                //    tbOsc_V.Text = xe_1.InnerText;
                //    continue;
                //}
                //if (xe_1.Name == "TIMESCALE")
                //{
                //    nudTImeScale.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                //if (xe_1.Name == "TRIGGERLEVEL")
                //{
                //    nudTriggerLevel.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
            }
        }
        double dTotalTime;
        public double GetTotalTime()  //s
        {
            return dTotalTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;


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
            double dU1 = dUb;
            double dU2 = dUb + dUs;
            double dU3 = dUb + dUa;

            int points = Convert.ToInt32(dT * dSampleRate);
            ArrayList al = Utils.GetRamp(dU1, dU1, points);
            alWaves.Add(al);
            alWaveNames.Add("u1_u1");

            points = Convert.ToInt32(t10 / 1000 * dSampleRate);
            al = Utils.GetRamp(dU1, dU2, points);
            alWaves.Add(al);
            alWaveNames.Add("u1_u2");

            points = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU2, dU2, points);
            alWaves.Add(al);
            alWaveNames.Add("u2_u2");

            points = Convert.ToInt32(t8 / 1000.0 * dSampleRate);
            al = Utils.GetRamp(dU2, dU3, points);
            alWaves.Add(al);
            alWaveNames.Add("u2_u3");

            points = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU3, dU3, points);
            alWaves.Add(al);
            alWaveNames.Add("u3_u3");

            points = Convert.ToInt32(t11 / 1000.0 * dSampleRate);
            al = Utils.GetRamp(dU3, dU1, points);
            alWaves.Add(al);
            alWaveNames.Add("u3_u1");

            for (int i = 0; i < iTestCycles; i++)
            {
                int repeat = Convert.ToInt32(interval / 1000 / dT);
                alPlayWaveNames.Add("u1_u1");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u1_u2");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                repeat = Convert.ToInt32(t7 / 1000.0 / dT);
                alPlayWaveNames.Add("u2_u2");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u2_u3");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                repeat = Convert.ToInt32(t9 / 1000.0 / dT);
                alPlayWaveNames.Add("u3_u3");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u3_u1");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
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
        //internal void SetMainForm(MainForm mf, TreeView tv)
        //{
        //    m_mf = mf;
        //    m_tv = tv;
        //}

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

        public void SetCommonParms(BenzCommonParmsForm bbf)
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