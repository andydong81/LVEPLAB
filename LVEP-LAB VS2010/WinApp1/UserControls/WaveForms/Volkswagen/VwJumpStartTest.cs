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
    public partial class VwJumpStartTest : UserControl
    {
        public VwJumpStartTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        public SimpleTable GetWaveData()
        {
            InitParms();
            BuildWave();
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;
            double varlue;
            int j, k;
            for (int i = 0; i < iTestCycles; i++)
            {
                ArrayList al = (ArrayList)alWaves[0];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[1];
                for (k = 0; k < Convert.ToInt32(d_t1 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }
                

                al = (ArrayList)alWaves[2];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[3];
                for (k = 0; k < Convert.ToInt32(d_t2 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }

                al = (ArrayList)alWaves[4];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[1];
                for (k = 0; k < Convert.ToInt32(d_t3 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }

                al = (ArrayList)alWaves[5];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[6];
                for (k = 0; k < Convert.ToInt32(d_t4 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }


                al = (ArrayList)alWaves[7];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[1];
                for (k = 0; k < Convert.ToInt32(d_t5 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }

                al = (ArrayList)alWaves[5];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }
            }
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

            xe2 = xmlDoc.CreateElement("U0");
            xe2.InnerText = nudU0.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudU1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudU2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U3");
            xe2.InnerText = nudU3.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nud_t1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t2");
            xe2.InnerText = nud_t2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t3");
            xe2.InnerText = nud_t3.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t4");
            xe2.InnerText = nud_t4.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t5");
            xe2.InnerText = nud_t5.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nud_tr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nud_tf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FUNCTIONLEVEL");
            xe2.InnerText = cbxFunctionLevel.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);
                if (xe_1.Name == "U0")
                {
                    nudU0.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U1")
                {
                    nudU1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U2")
                {
                    nudU2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U3")
                {
                    nudU3.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "t1")
                {
                    nud_t1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t2")
                {
                    nud_t2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t3")
                {
                    nud_t3.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t4")
                {
                    nud_t4.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t5")
                {
                    nud_t5.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "tr")
                {
                    nud_tr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nud_tf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FUNCTIONLEVEL")
                {
                    cbxFunctionLevel.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            InitParms();

            return (3 * d_tr + d_t1 + d_t2 + d_t3 + d_t4 + d_t5 + 3 * d_tf + Convert.ToDouble(nud_tbefor.Value) + +Convert.ToDouble(nud_after.Value)) * iTestCycles + 2;
        }

        double dU0, dU1, dU2, dU3, d_t1, d_t2, d_t3, d_t4, d_t5, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            dU0 = Convert.ToDouble(nudU0.Value);
            dU1 = Convert.ToDouble(nudU1.Value);
            dU2 = Convert.ToDouble(nudU2.Value);
            dU3 = Convert.ToDouble(nudU3.Value);

            d_t1 = Convert.ToDouble(nud_t1.Value);
            d_t2 = Convert.ToDouble(nud_t2.Value);
            d_t3 = Convert.ToDouble(nud_t3.Value);
            d_t4 = Convert.ToDouble(nud_t4.Value);
            d_t5 = Convert.ToDouble(nud_t5.Value);

            d_tr = Convert.ToDouble(nud_tr.Value) / 1000;
            d_tf = Convert.ToDouble(nud_tf.Value) / 1000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            dSampleRate = 10000;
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

            InitParms();
            int iPoints = Convert.ToInt32(d_tr * dSampleRate);
            ArrayList al = Utils.GetRamp(dU0, dU3, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u0_u3");

            dT = 0.01;
            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU3, dU3, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u3");

            iPoints = Convert.ToInt32(d_tf * dSampleRate);
            al = Utils.GetRamp(dU3, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u3_u1");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU1, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1");

            iPoints = Convert.ToInt32(d_tr * dSampleRate);
            al = Utils.GetRamp(dU1, dU3, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1_u3");

            iPoints = Convert.ToInt32(d_tf * dSampleRate);
            al = Utils.GetRamp(dU3, dU2, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u3_u2");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU2, dU2, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u2");

            iPoints = Convert.ToInt32(d_tr * dSampleRate);
            al = Utils.GetRamp(dU2, dU3, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u2_u3");

            

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU0, dU0, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u0");

            
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("u0");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nud_tbefor.Value) / dT));

                alPlayWaveNames.Add("u0_u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32( d_t1/dT));

                alPlayWaveNames.Add("u3_u1");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u1");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t2 / dT));

                alPlayWaveNames.Add("u1_u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t3 / dT));

                alPlayWaveNames.Add("u3_u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t4 / dT));

                alPlayWaveNames.Add("u2_u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t5 / dT));

                alPlayWaveNames.Add("u3_u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nud_after.Value) / dT));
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

        public void SetCommonParms(VwnCommonParmsForm bbf)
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

        private void nudU3_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nud_t2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nud_t3_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void nud_tr_ValueChanged(object sender, EventArgs e)
        {

        }

        private void nud_tf_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}