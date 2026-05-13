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
    public partial class PsaEQIC05Test : UserControl
    {
        public PsaEQIC05Test(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel == "Pulse I")
            {
                nudUmin.Value = 8M;
                nudUstart.Value = 9.5M;
            }
            else if (strTestLevel == "Pulse II")
            {
                nudUmin.Value = 5.6M;
                nudUstart.Value = 6.5M;
            }
            else if (strTestLevel == "Pulse III")
            {
                nudUmin.Value = 3M;
                nudUstart.Value = 5M;
            }
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            InitParms();

            double dTime = 0;
            stbl.AddRow(dTime, dUb);
            dTime += dTf;
            stbl.AddRow(dTime, dUmin);
            dTime += dT1;
            stbl.AddRow(dTime, dUmin);
            dTime += dT2;
            stbl.AddRow(dTime, dUstart);

            SimpleTable stbl_1 = GetSine();
            int cycles = Convert.ToInt32(dT3 * dF);
            for (int m = 0; m < cycles; m++)
            {
                for (int i = 0; i < stbl_1.RowCount; i++)
                {
                    double time = Convert.ToDouble(stbl_1.GetValue(i, 0));
                    double val = Convert.ToDouble(stbl_1.GetValue(i, 1));
                    stbl.AddRow(dTime, val);
                    dTime += 1.0 / dSampleRate;
                }
            }

            dTime += dTr;
            stbl.AddRow(dTime, dUa);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private SimpleTable GetSine()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            int points = Convert.ToInt32(1 / dF * dSampleRate);
            for (int i = 0; i < points; i++)
            {
                double val = Math.Sin(2 * Math.PI * dF * dTime - Math.PI / 2) + dUstart + 1;
                stbl.AddRow(dTime, val);
                dTime += 1.0 / dSampleRate;
            }
            return stbl;
        }

        double dUa, dUb, dUmin, dUstart;
        double dTf, dTr, dT1, dT2, dT3, dF;
        double dAtten;
        int iTestCycles;
        double dInterval;
        double dSampleRate;
        private void InitParms()
        {
            dUa = Convert.ToDouble(nudPowerSupply.Value);
            dUb = Convert.ToDouble(nudUb.Value);
            dUmin = Convert.ToDouble(nudUmin.Value);
            dUstart = Convert.ToDouble(nudUstart.Value);
            dTf = Convert.ToDouble(nudTf.Value) / 1000;
            dTr = Convert.ToDouble(nudTr.Value) / 1000;
            dT1 = Convert.ToDouble(nudT1.Value) / 1000;
            dT2 = Convert.ToDouble(nudT2.Value) / 1000;
            dT3 = Convert.ToDouble(nudT3.Value);
            dF = Convert.ToDouble(nudF.Value);
            dAtten = Convert.ToDouble(nud_atten.Value) / 100.0;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            dInterval = Convert.ToInt32(nudInterval.Value);

            dSampleRate = 10000;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;


            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = nudPowerSupply.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTEN");
            xe2.InnerText = nud_atten.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUb.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UMIN");
            xe2.InnerText = nudUmin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USTART");
            xe2.InnerText = nudUstart.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TF");
            xe2.InnerText = nudTf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("F");
            xe2.InnerText = nudF.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "POWERSUPPLY")
                {
                    nudPowerSupply.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTEN")
                {
                    nud_atten.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UB")
                {
                    nudUb.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UMIN")
                {
                    nudUmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "USTART")
                {
                    nudUstart.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TF")
                {
                    nudTf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TR")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "F")
                {
                    nudF.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "INTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }
        double dTotalTime;
        public double GetTotalTime()
        {
            double time = dTf + dT1 + dT2 + dT3 + dTr + dInterval;
            return time * iTestCycles + 2;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleTime;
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
            dT = 0.001;
            int points = Convert.ToInt32(dTf * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUb, dUmin, points));
            alWaveNames.Add("b_min");

            points = Convert.ToInt32(dT1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUmin, dUmin, points));
            alWaveNames.Add("min");

            points = Convert.ToInt32(dT2 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUmin, dUstart, points));
            alWaveNames.Add("min_star");

            SimpleTable stbl_1 = GetSine();
            ArrayList al = new ArrayList();
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                al.Add(Convert.ToDouble(stbl_1.GetValue(i, 1)));
            }
            alWaves.Add(al);
            alWaveNames.Add("sine");

            points = Convert.ToInt32(dTr * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUstart, dUa, points));
            alWaveNames.Add("start_ua");

            points = Convert.ToInt32(1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUa, dUa, points));
            alWaveNames.Add("ua");

            points = Convert.ToInt32(1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUb, dUb, points));
            alWaveNames.Add("ub");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dPowerSupply, dUb, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_ub");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dUa, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("ua_p");

            alPlayWaveNames.Add("p_ub");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("ub");
            alPlayWaveRepeatTimes.Add(2);
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("b_min");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("min");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("min_star");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                int repeat = Convert.ToInt32(dT3 * dF);
                alPlayWaveNames.Add("sine");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("start_ua");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dInterval));
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("ua_p");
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

        public void SetCommonParms(PsaCommonParmsForm bbf)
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