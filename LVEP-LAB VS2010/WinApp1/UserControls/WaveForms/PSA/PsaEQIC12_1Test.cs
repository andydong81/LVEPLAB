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
    public partial class PsaEQIC12_1Test : UserControl
    {
        public PsaEQIC12_1Test(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        double dTU0_Umin = 0.0015;
        double dTUmin = 0.0185;
        double dTUmin_Urestart1 = 0.06;
        double dTUrestart1 = 0.15;
        double dTUrestart1_Urestart2 = 0.02;
        double dTUrestart2 = 0.85;
        double dUa, dU0, dUmin, dUrestart1, dUrestart2;
        double dTf1, dTstop, dTr1, dT1, dTr2;
        double dInterval;
        double datten;
        int iTestCycles;
        double dSampleRate;
        private void InitParms()
        {
            dUa = Convert.ToDouble(nudPowerSupply.Value);
            dU0 = Convert.ToDouble(nudU0.Value);
            dUmin = Convert.ToDouble(nudUmin.Value);
            dUrestart1 = Convert.ToDouble(nudUstart1.Value);
            dUrestart2 = Convert.ToDouble(nudUstart2.Value);
            dTf1 = Convert.ToDouble(nudTf1.Value) / 1000;
            dTstop = Convert.ToDouble(nudTstop.Value);
            dTr1 = Convert.ToDouble(nudTr1.Value) / 1000;
            dT1 = Convert.ToDouble(nudT1.Value);
            dTr2 = Convert.ToDouble(nudTr2.Value) / 1000;
            dInterval = Convert.ToDouble(nudInterval.Value);
            datten = Convert.ToDouble(nud_atten.Value) / 100.0;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            dSampleRate = 10000;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            InitParms();

            double dTime = 0;
            stbl.AddRow(dTime, dUa);
            dTime += dTf1;
            stbl.AddRow(dTime, dU0);
            dTime += dTstop;
            stbl.AddRow(dTime, dU0);
            dTime += dTU0_Umin;
            stbl.AddRow(dTime, dUmin);
            dTime += dTUmin;
            stbl.AddRow(dTime, dUmin);
            dTime += dTUmin_Urestart1;
            stbl.AddRow(dTime, dUrestart1);
            dTime += dTUrestart1;
            stbl.AddRow(dTime, dUrestart1);
            dTime += dTUrestart1_Urestart2;
            stbl.AddRow(dTime, dUrestart2);
            dTime += dTUrestart2;
            stbl.AddRow(dTime, dUrestart2);
            dTime += dTr1;
            stbl.AddRow(dTime, dU0);
            dTime += dT1;
            stbl.AddRow(dTime, dU0);
            dTime += dTr2;
            stbl.AddRow(dTime, dUa);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            //xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            //xe2.InnerText = nudPowerSupply.Value.ToString();
            //xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = nudPowerSupply.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTEN");
            xe2.InnerText = nud_atten.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U0");
            xe2.InnerText = nudU0.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UMIN");
            xe2.InnerText = nudUmin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("URESTART1");
            xe2.InnerText = nudUstart1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("URESTART2");
            xe2.InnerText = nudUstart2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TF1");
            xe2.InnerText = nudTf1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TSTOP");
            xe2.InnerText = nudTstop.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TR1");
            xe2.InnerText = nudTr1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TR2");
            xe2.InnerText = nudTr2.Value.ToString();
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
                if (xe_1.Name == "U0")
                {
                    nudU0.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UMIN")
                {
                    nudUmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "URESTART1")
                {
                    nudUstart1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "USRETART2")
                {
                    nudUstart2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TF1")
                {
                    nudTf1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TSTOP")
                {
                    nudTstop.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TR1")
                {
                    nudTr1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T1")
                {
                    nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TR2")
                {
                    nudTr2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "INTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double time = dTf1 + dTstop + dTU0_Umin + dTUmin + dTUmin_Urestart1 + dTUrestart1
                          + dTUrestart1_Urestart2 + dTUrestart2 + dTr1 + dT1 + dTr2 + dInterval;
            return time * iTestCycles + 4;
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
            int points = Convert.ToInt32(dTf1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUa, dU0, points));
            alWaveNames.Add("ua_u0");

            points = Convert.ToInt32(dSampleRate);
            alWaves.Add(Utils.GetRamp(dU0, dU0, points));
            alWaveNames.Add("u0");

            points = Convert.ToInt32(dTU0_Umin * dSampleRate);
            alWaves.Add(Utils.GetRamp(dU0, dUmin, points));
            alWaveNames.Add("u0_umin");

            points = Convert.ToInt32(dTUmin * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUmin, dUmin, points));
            alWaveNames.Add("umin");

            points = Convert.ToInt32(dTUmin_Urestart1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUmin, dUrestart1, points));
            alWaveNames.Add("umin_rs1");

            points = Convert.ToInt32(dTUrestart1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUrestart1, dUrestart1, points));
            alWaveNames.Add("rs1");

            points = Convert.ToInt32(dTUrestart1_Urestart2 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUrestart1, dUrestart2, points));
            alWaveNames.Add("rs1_rs2");

            points = Convert.ToInt32(dTUrestart2 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUrestart2, dUrestart2, points));
            alWaveNames.Add("rs2");

            points = Convert.ToInt32(dTr1 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dUrestart2, dU0, points));
            alWaveNames.Add("rs2_u0");

            points = Convert.ToInt32(dTr2 * dSampleRate);
            alWaves.Add(Utils.GetRamp(dU0, dUa, points));
            alWaveNames.Add("u0_ua");

            points = Convert.ToInt32(dSampleRate);
            alWaves.Add(Utils.GetRamp(dUa, dUa, points));
            alWaveNames.Add("ua");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            var al = Utils.GetRamp(dPowerSupply, dUa, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_ua");

            iPoints = Convert.ToInt32(0.001 * dSampleRate);
            al = Utils.GetRamp(dUa, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("ua_p");

            alPlayWaveNames.Add("p_ua");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("ua");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2));
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("ua_u0");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u0");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTstop));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u0_umin");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("umin");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("umin_rs1");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("rs1");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("rs1_rs2");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("rs2");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("rs2_u0");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u0");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT1));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u0_ua");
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