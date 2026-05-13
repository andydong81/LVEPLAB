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
    public partial class PsaEQIC04Test : UserControl
    {
        public PsaEQIC04Test(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

            if (strTestLevel == "ByConnectors")
            {
                nudTd.Value = 2M;
                nudT1.Value = 1M;
                nudT2.Value = 4M;
                nudT3.Value = 10M;
            }
            else if (strTestLevel == "ByRelays")
            {
                nudTd.Value = 100M;
                nudT1.Value = 1M;
                nudT2.Value = 4M;
                nudT3.Value = 10M;
            }
            else if (strTestLevel == "BySwitches")
            {
                nudTd.Value = 5000M;
                nudT1.Value = 10M;
                nudT2.Value = 0.1M;
                nudT3.Value = 10M;
            }

        }

        double dUa, dTr, dTf, dTd, dT1, dT2, dT3;
        int iTestCycles;
        double dVpp;
        private void InitParms()
        {
            dUa = Convert.ToDouble(nudUa.Value);
            dTr = Convert.ToDouble(nudTr.Value) / 1000000;
            dTf = Convert.ToDouble(nudTf.Value) / 1000000;
            dTd = Convert.ToDouble(nudTd.Value) / 1000000;
            dT1 = Convert.ToDouble(nudT1.Value) / 1000;
            dT2 = Convert.ToDouble(nudT2.Value);
            dT3 = Convert.ToDouble(nudT3.Value);
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            dVpp = dUa * Convert.ToDouble(nudatten.Value) / 100.0;
            dSampleRate = 5000000;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);

            InitParms();
            double dTime = 0;
            for (int i = 0; i < iTestCycles; i++)
            {
                if (dTd < 0.005)
                {
                    for (int j = 0; j < 4000; j++)
                    {
                        stbl.AddRow(dTime, 0.0);
                        dTime += dTd;
                        stbl.AddRow(dTime, 0.0);
                        stbl.AddRow(dTime, dUa);
                        dTime += dT1 - dTd;
                        stbl.AddRow(dTime, dUa);
                    }
                }
                else
                {
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(dTime, 0.0);
                        dTime += dTd;
                        stbl.AddRow(dTime, 0.0);
                        stbl.AddRow(dTime, dUa);
                        dTime += dT1 - dTd;
                        stbl.AddRow(dTime, dUa);
                    }
                }
                stbl.AddRow(dTime, 0.0);
                dTime += dTd;
                stbl.AddRow(dTime, 0.0);
                stbl.AddRow(dTime, dUa);
                dTime += dT3 - dTd;
                stbl.AddRow(dTime, dUa);
            }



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
            xe2.InnerText = nudUa.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTEN");
            xe2.InnerText = nudatten.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TF");
            xe2.InnerText = nudTf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudTd.Value.ToString();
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

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                //if (xe_1.Name == "POWERSUPPLY")
                //{
                //    nudPowerSupply.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                if (xe_1.Name == "POWERSUPPLY")
                {
                    nudUa.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTEN")
                {
                    nudatten.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TR")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TF")
                {
                    nudTf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TD")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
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
            }
        }

        public double GetTotalTime()
        {
            return (dT3 + dT2) * iTestCycles + 2;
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
            double dT = 0.000002;

            int points = Convert.ToInt32(dT * dSampleRate);
            //alWaves.Add(Utils.GetRamp(0.0, 0.0, points));
            //alWaveNames.Add("low");
            //points = Convert.ToInt32(dT * dSampleRate);
            //alWaves.Add(Utils.GetRamp(dUa, dUa, points));
            //alWaveNames.Add("high");
            ArrayList al = new ArrayList();
            if (dTd < 0.005)
            {
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < Convert.ToInt32(dTd / dT); j++)
                    {
                        ArrayList al_1 = new ArrayList();
                        al_1 = Utils.GetRamp(0.0, 0.0, points);
                        for (int n = 0; n < al_1.Count; n++)
                        {
                            al.Add(al_1[n]);
                        }
                        j++;
                    }
                    for (int j = 0; j < Convert.ToInt32((dT1 - dTd) / dT); j++)
                    {

                        ArrayList al_1 = new ArrayList();
                        al_1 = Utils.GetRamp(dUa, dUa, points);
                        for (int n = 0; n < al_1.Count; n++)
                        {
                            al.Add(al_1[n]);
                        }
                        j++;
                    }
                }
                alWaves.Add(al);
                alWaveNames.Add("pulse");

            }
            else
            {

                for (int j = 0; j < Convert.ToInt32(dTd / dT); j++)
                {
                    ArrayList al_1 = new ArrayList();
                    al_1 = Utils.GetRamp(0.0, 0.0, points);
                    for (int n = 0; n < al_1.Count; n++)
                    {
                        al.Add(al_1[n]);
                    }
                    j++;
                }
                for (int j = 0; j < Convert.ToInt32((dT1 - dTd) / dT); j++)
                {

                    ArrayList al_1 = new ArrayList();
                    al_1 = Utils.GetRamp(dUa, dUa, points);
                    for (int n = 0; n < al_1.Count; n++)
                    {
                        al.Add(al_1[n]);
                    }
                    j++;
                }

                alWaves.Add(al);
                alWaveNames.Add("pulse");
            }


            ArrayList alonepulse = new ArrayList();

            for (int j = 0; j < Convert.ToInt32(dTd / dT); j++)
            {
                ArrayList al_1 = new ArrayList();
                al_1 = Utils.GetRamp(0.0, 0.0, points);
                for (int n = 0; n < al_1.Count; n++)
                {
                    alonepulse.Add(al_1[n]);
                }
                j++;
            }
            alWaves.Add(alonepulse);
            alWaveNames.Add("onepul");

            alWaves.Add(Utils.GetRamp(dUa, dUa, points));
            alWaveNames.Add("hpulse");



            for (int i = 0; i < iTestCycles; i++)
            {
                if (dTd < 0.005)
                {
                    alPlayWaveNames.Add("pulse");
                    alPlayWaveRepeatTimes.Add(400);
                    alPlayWaveMarkPoints.Add(10);
                }
                else
                {
                    alPlayWaveNames.Add("pulse");
                    alPlayWaveRepeatTimes.Add(10);
                    alPlayWaveMarkPoints.Add(10);
                }


                alPlayWaveNames.Add("onepul");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveNames.Add("hpulse");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32((dT3 - dTd) / dT));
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

            st.isPfs = true;
            st.dTd = dTd;
            st.dT1 = dT1;
            st.dT2 = dT2;
            st.dT3 = dT3;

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