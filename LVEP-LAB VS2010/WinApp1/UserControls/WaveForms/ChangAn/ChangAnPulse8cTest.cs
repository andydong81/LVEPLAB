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
    public partial class ChangAnPulse8cTest : UserControl
    {
        public ChangAnPulse8cTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        double dU18V, dU13V, dU12V, dU9V, dU4V;
        double dT1, dT2, dT3, dT4, dT5, dTd1, dTd2, dTd3;
        int iTestCycles;
        double dSampleRate, dSampleTime;
        double dT_1ms = 0.001;

        private void InitParms()
        {
            //double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            dU18V = Convert.ToDouble(nudU18V.Value);
            dU13V = Convert.ToDouble(nudU13V.Value);
            dU12V = Convert.ToDouble(nudU12V.Value);
            dU9V = Convert.ToDouble(nudU9V.Value);
            dU4V = Convert.ToDouble(nudU4V.Value);

            dT1 = Convert.ToDouble(nudT1.Value) / 1000;
            dT2 = Convert.ToDouble(nudT2.Value) / 1000;
            dT3 = Convert.ToDouble(nudT3.Value) / 1000;
            dT4 = Convert.ToDouble(nudT4.Value) / 1000;
            dT5 = Convert.ToDouble(nudT5.Value) * 60;

            dTd1 = Convert.ToDouble(nudTd1.Value) / 1000;
            dTd2 = Convert.ToDouble(nudTd2.Value) / 1000;
            dTd3 = Convert.ToDouble(nudTd3.Value) / 1000;

            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            dSampleRate = 100000;
            dSampleTime = 1.0 / dSampleRate;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);

            InitParms();
            double dTime = 0;
            stbl.AddRow(dTime, dU12V);
            dTime += dT1;
            stbl.AddRow(dTime, dU12V);
            dTime += dTd1;
            stbl.AddRow(dTime, dU4V);
            dTime += dTd2;
            stbl.AddRow(dTime, dU18V);
            dTime += dTd2;
            stbl.AddRow(dTime, dU12V);
            dTime += dT2;
            stbl.AddRow(dTime, dU12V);
            stbl.AddRow(dTime, dU13V);
            dTime += dT2;
            stbl.AddRow(dTime, dU13V);
            stbl.AddRow(dTime, dU12V);
            dTime += dT3;
            stbl.AddRow(dTime, dU12V);

            for (int i = 0; i < 3; i++)
            {
                dTime += dTd3;
                stbl.AddRow(dTime, dU9V);
                dTime += dTd3;
                stbl.AddRow(dTime, dU12V);
            }

            ArrayList al = GetExpWave(dT4, dSampleTime, dU12V, dU4V);
            for (int i = 0; i < al.Count; i++)
            {
                dTime += dSampleTime;
                stbl.AddRow(dTime, (double)al[i]);
            }

            dTime += dSampleTime;
            stbl.AddRow(dTime, dU12V);
            dTime += dT5;
            stbl.AddRow(dTime, dU12V);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private ArrayList GetExpWave(double dT, double sampleTime, double startV, double endV)
        {
            double dAlpha = Math.Log(0.01) / dT;

            int n = Convert.ToInt32(dT / sampleTime);
            ArrayList al = new ArrayList();
            double time = 0;
            for (int i = 0; i < n; i++)
            {
                al.Add(Math.Exp(dAlpha * time));
                time += sampleTime;
            }

            double offset = startV - endV;
            for (int i = 0; i < al.Count; i++)
            {
                double val = (double)al[i];
                al[i] = val * offset + endV;
            }

            return al;
        }


        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("U18V");
            xe2.InnerText = nudU18V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U13V");
            xe2.InnerText = nudU13V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U12V");
            xe2.InnerText = nudU12V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U9V");
            xe2.InnerText = nudU9V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U4V");
            xe2.InnerText = nudU4V.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("T4");
            xe2.InnerText = nudT4.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T5");
            xe2.InnerText = nudT5.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("Td1");
            xe2.InnerText = nudTd1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("Td2");
            xe2.InnerText = nudTd2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("Td3");
            xe2.InnerText = nudTd3.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("ATTN");
            //xe2.InnerText = nudAttn.Value.ToString();
            //xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "U18V")
                {
                    nudU18V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U13V")
                {
                    nudU13V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U12V")
                {
                    nudU12V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U9V")
                {
                    nudU9V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U4V")
                {
                    nudU4V.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "T4")
                {
                    nudT4.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T5")
                {
                    nudT5.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "Td1")
                {
                    nudTd1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "Td2")
                {
                    nudTd2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "Td3")
                {
                    nudTd3.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                //if (xe_1.Name == "ATTN")
                //{
                //    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
            }
        }

        double dTotalTime;
        public double GetTotalTime()
        {
            InitParms();

            double dTime = dT1 + dTd1 + dTd2 + dTd2 + dT2 + dT2 + dT3 + dTd3 * 6 + dT4 + dT5;
            return dTime * iTestCycles + 2;


        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        //double dSampleRate, dSampleTime;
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
            int points = Convert.ToInt32(dT_1ms / dSampleTime);
            ArrayList alData_u12V = Utils.GetRamp(dU12V, dU12V, points);
            alWaves.Add(alData_u12V);
            alWaveNames.Add("u12v");

            points = Convert.ToInt32(dTd1 / dSampleTime);
            ArrayList alData_u12V_4V = Utils.GetRamp(dU12V, dU4V, points);
            alWaves.Add(alData_u12V_4V);
            alWaveNames.Add("u12v_4v");

            points = Convert.ToInt32(dTd2 / dSampleTime);
            ArrayList alDat_u4V_18V = Utils.GetRamp(dU4V, dU18V, points);
            alWaves.Add(alDat_u4V_18V);
            alWaveNames.Add("u4v_18v");

            points = Convert.ToInt32(dTd2 / dSampleTime);
            ArrayList alData_u18V_12V = Utils.GetRamp(dU18V, dU12V, points);
            alWaves.Add(alData_u18V_12V);
            alWaveNames.Add("u18v_12v");

            points = Convert.ToInt32(dT2 / dSampleTime);
            ArrayList alData_U13V = Utils.GetRamp(dU13V, dU13V, points);
            alWaves.Add(alData_U13V);
            alWaveNames.Add("u13v");

            points = Convert.ToInt32(dTd3 / dSampleTime);
            ArrayList alData_U12V_9V = Utils.GetRamp(dU12V, dU9V, points);
            alWaves.Add(alData_U12V_9V);
            alWaveNames.Add("u12v_9v");
            ArrayList alData_9V_12V = Utils.GetRamp(dU9V, dU12V, points);
            alWaves.Add(alData_9V_12V);
            alWaveNames.Add("u9v_12v");

            ArrayList alExp = GetExpWave(dT4, dSampleTime, dU12V, dU4V);
            alWaves.Add(alExp);
            alWaveNames.Add("exp_1");

            alPlayWaveNames.Add("u12v");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32((dT1 + 0.025) / dT_1ms));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u12v_4v");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u4v_18v");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u18v_12v");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u12v");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT_1ms));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u13v");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            var al = Utils.GetRamp(dPowerSupply, dU12V, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_u12");

            iPoints = Convert.ToInt32(0.001 * dSampleRate);
            al = Utils.GetRamp(dU12V, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u12_p");

            alPlayWaveNames.Add("p_u12");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));
            alPlayWaveNames.Add("u12v");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_1ms));
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < 3; i++)
            {
                alPlayWaveNames.Add("u12v_9v");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u9v_12v");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("exp_1");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u12v");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT5 / dT_1ms));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u12_p");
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