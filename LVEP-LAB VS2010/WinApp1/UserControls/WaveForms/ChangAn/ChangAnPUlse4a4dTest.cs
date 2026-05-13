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
    public partial class ChangAnPUlse4a4dTest : UserControl
    {
        public ChangAnPUlse4a4dTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

            if (strTestLevel.Contains("4a"))
            {
                nudUs.Value = 8M;
                nudUc.Value = 9.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 1M;
                nudTf.Value = 40M;
            }
            else if (strTestLevel.Contains("4b"))
            {
                nudUs.Value = 4.5M;
                nudUc.Value = 6.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudTf.Value = 100M;
            }
            else if (strTestLevel.Contains("4c"))
            {
                nudUs.Value = 3M;
                nudUc.Value = 5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 1M;
                nudTf.Value = 100M;
            }
            else if (strTestLevel.Contains("4d"))
            {
                nudUs.Value = 6M;
                nudUc.Value = 6.5M;
                nudTr.Value = 5M;
                nudT6.Value = 15M;
                nudT7.Value = 50M;
                nudT8.Value = 10M;
                nudTf.Value = 100M;
            }

        }
        double dUn, dUs, dUc;
        double dTr, dT6, dT7, dT8, dTf;
        double dStartTime, dEndTime, dInterval;
        double dAttn;
        double dSampleRate = 20000, dSampleTime = 0.00005, dT = 0.005;
        double dSineFreq = 2, dSineAmpl = 1;
        int iTestCycles;
        double dU1, dU2, d_t1, d_tr, d_tf;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dPowerSupply;

        private void InitParms()
        {
            dUn = Convert.ToDouble(nudUn.Value);
            dUs = Convert.ToDouble(nudUs.Value);
            dUc = Convert.ToDouble(nudUc.Value);
            dTr = Convert.ToDouble(nudTr.Value) / 1000;
            d_tr = dTr;
            dT6 = Convert.ToDouble(nudT6.Value) / 1000;
            dT7 = Convert.ToDouble(nudT7.Value) / 1000;
            dT8 = Convert.ToDouble(nudT8.Value);
            dTf = Convert.ToDouble(nudTf.Value) / 1000;
            d_tf = dTf;
            dStartTime = Convert.ToDouble(nudStartTime.Value);
            dEndTime = Convert.ToDouble(nudEndTime.Value);
            dInterval = Convert.ToDouble(nudInterval.Value);

            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

        }

        public void DrawWave()
        {
            InitParms();

            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            stbl.AddRow(dTime, dUn);
            dTime += dTr;
            stbl.AddRow(dTime, dUs);
            dTime += dT6;
            stbl.AddRow(dTime, dUs);
            dTime += dT7;
            stbl.AddRow(dTime, dUc + dSineAmpl);

            int n = Convert.ToInt32(dT8 * dSineFreq);
            double t = 0;
            while (t < dT8)
            {
                stbl.AddRow(dTime, dUc + dSineAmpl - dSineAmpl * Math.Sin(2 * Math.PI * dSineFreq * t));
                t += dSampleTime;
                dTime += dSampleTime;
            }

            dTime += dTf;
            stbl.AddRow(dTime, dUn);

            for (int i = 0; i < stbl.RowCount; i++)
            {
                t = Convert.ToDouble(stbl.GetValue(i, 0));
                t *= 1000;
                stbl.SetValue(i, 0, t);
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UN");
            xe2.InnerText = nudUn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUs.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UC");
            xe2.InnerText = nudUc.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TR");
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
            xe2 = xmlDoc.CreateElement("TF");
            xe2.InnerText = nudTf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("STARTTIME");
            xe2.InnerText = nudStartTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ENDTIME");
            xe2.InnerText = nudEndTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
//            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UN")
                {
                    nudUn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "US")
                {
                    nudUs.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "UC")
                {
                    nudUc.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TR")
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
                if (xe_1.Name == "TF")
                {
                    nudTf.Value = Convert.ToDecimal(xe_1.InnerText);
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
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

            }
        }

        public double GetTotalTime()
        {
            InitParms();
            double dTime = dStartTime + (dTr + dT6 + dT7 + dT8 + dTf + dInterval) * iTestCycles + dEndTime + 2;
            return dTime;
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
            int points = Convert.ToInt32(dT / dSampleTime);
            ArrayList alData = Utils.GetRamp(dUn, dUn, points);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("un_un");

            points = Convert.ToInt32(dTr / dSampleTime);
            alData = Utils.GetRamp(dUn, dUs, points);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("un_us");

            points = Convert.ToInt32(dT6 / dSampleTime);
            alData = Utils.GetRamp(dUs, dUs, points);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("us_us");

            points = Convert.ToInt32(dT7 / dSampleTime);
            alData = Utils.GetRamp(dUs, dUc + dSineAmpl, points);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("us_uc");

            double t = 0;
            alData = new ArrayList();
            while (t < 1.0 / dSineFreq)
            {
                alData.Add(dUc + dSineAmpl - dSineAmpl * Math.Sin(2 * Math.PI * dSineFreq * t));
                t += dSampleTime;
            }
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("sine");

            points = Convert.ToInt32(dTf / dSampleTime);
            alData = Utils.GetRamp(dUc + dSineAmpl, dUn, points);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("uc_un");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(dT * dSampleRate);
            ArrayList al = Utils.GetRamp(dPowerSupply, dUn, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_un");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dUn, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("un_p");

            alPlayWaveNames.Add("p_un");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("un_un");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dStartTime / dT));
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("un_us");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("us_us");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("us_uc");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("sine");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT8 * dSineFreq));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("uc_un");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("un_un");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dInterval / dT));
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("un_un");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dEndTime / dT));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("un_p");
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
            st.dTriggerLevel = (dUn + dUs) / 2;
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
            st1.dTriggerLevel = (dUn + dUs) / 2;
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