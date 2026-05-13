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
    public partial class FordCI230PowerCyclingTest : UserControl
    {
        public FordCI230PowerCyclingTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            //if(strTestLevel.Contains("Severe"))
            //{
            //    nudU2.Value = 3.2M;
            //    nudU3.Value = 5.0M;
            //    nudU4.Value = 6.0M;
   
            //    nud_t4.Value = 19M;
            //    nud_t5.Value = 1M;
            //    nud_t6.Value = 329M;

            //}
            if (strTestLevel.Contains("Wave_A"))
            {
                isWaveA = true;
                label20.Text = "供电控制里先Power Off通道一";
            }
            else
            {
                isWaveA = false;
                label20.Text = "供电控制里先Power On通道一";
            }
        }
        bool isWaveA;
        public SimpleTable GetWaveData()
        {
            InitParms();
            BuildWave();
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;
            double varlue;
            int j, k, index;
            
            for (int i = 0; i < 1; i++)
            {
                index = 0;
                ArrayList al = (ArrayList)alWaves[index];

                for (k = 0; k < Convert.ToInt32(d_t1 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }

                index++;
                al = (ArrayList)alWaves[index];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                index++;
                al = (ArrayList)alWaves[index];
                for (k = 0; k < Convert.ToInt32(d_t1 / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }
                

                index++;
                al = (ArrayList)alWaves[index];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                index++;
                al = (ArrayList)alWaves[index];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                index++;
                al = (ArrayList)alWaves[index];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                index++;
                al = (ArrayList)alWaves[index];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                index++;
                al = (ArrayList)alWaves[index];
                for (k = 0; k < Convert.ToInt32(d_tb / dT); k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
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
            xe2.InnerText = nudU4.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t2");
            xe2.InnerText = nud_f.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t3");
            xe2.InnerText = nudUr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t6");
            xe2.InnerText = nud_t3.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t7");
            xe2.InnerText = nud_t4.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t8");
            xe2.InnerText = nud_t5.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("break");
            xe2.InnerText = nud_t1.Value.ToString();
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

                if (xe_1.Name == "U4")
                {
                    nudU4.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "t1")
                {
                    nudU4.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "t2")
                {
                    nud_f.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "t3")
                {
                    nudUr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t6")
                {
                    nud_t3.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "t7")
                {
                    nud_t4.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t8")
                {
                    nud_t5.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "break")
                {
                    nud_t1.Value = Convert.ToDecimal(xe_1.InnerText);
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
            if (!isWaveA)
            {
                return (d_t3 + d_t4 + d_t5 + d_t6 + d_t1 + d_t2 + d_tb) * iTestCycles + 14;
            }
            else
                return (d_t3 + d_t4 + d_t5 + d_t6 + d_t1 + d_t2 + d_tb) * iTestCycles + 12;
        }

        double dU1, dU2, dU3, dU4, dUr, freq, d_t1, d_t2, d_t3, d_t4, d_t5, d_t6,  d_tb, d_tf, d_tr;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            dU1 = Convert.ToDouble(nudU1.Value);
            dU2 = Convert.ToDouble(nudU2.Value);
            dU3 = Convert.ToDouble(nudU3.Value);
            dU4 = Convert.ToDouble(nudU4.Value);
            freq = Convert.ToDouble(nud_f.Value);
            dUr = Convert.ToDouble(nudUr.Value);
            d_t3 = Convert.ToDouble(nud_t3.Value) / 1000;
            d_t4 = Convert.ToDouble(nud_t4.Value) / 1000;
            d_t5 = Convert.ToDouble(nud_t5.Value);
            d_t6 = Convert.ToDouble(nud_t6.Value) / 1000;
            d_t1 = Convert.ToDouble(nud_t1.Value) / 1000;
            d_t2 = Convert.ToDouble(nud_t2.Value) / 1000;
            d_tb = d_t1;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            d_tf = d_t2;
            d_tr = d_t4;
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
            dT = 0.001;
            int iPoints = Convert.ToInt32(dT * dSampleRate);
            ArrayList al = Utils.GetRamp(dU1, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1"); 
            
            iPoints = Convert.ToInt32(d_t2 * dSampleRate);
            al = Utils.GetRamp(dU1, dU2, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1_u2");         


            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU2, dU2, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u2");
  


            iPoints = Convert.ToInt32(d_t4 * dSampleRate);
            al = Utils.GetRamp(dU2, dU3, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u2_u3");

            iPoints = Convert.ToInt32(d_t5 * dSampleRate) / 2;
            al = new ArrayList();
            for (int i = 0; i < iPoints; i++)
            {
                double value = dU3  + (dUr / 2) * Math.Sin(i * 2 * Math.PI / (dSampleRate / freq));
                al.Add(value);
            }
            alWaves.Add(al);
            alWaveNames.Add("sin1");

            iPoints = Convert.ToInt32(d_t5 * dSampleRate) / 2;
            al = new ArrayList();
            for (int i = iPoints; i < iPoints * 2; i++)
            {
                double value = dU3 + (dUr / 2) * Math.Sin(i * 2 * Math.PI / (dSampleRate / freq));
                al.Add(value);
            }
            alWaves.Add(al);
            alWaveNames.Add("sin2");

            iPoints = Convert.ToInt32(d_t6 * dSampleRate);
            al = Utils.GetRamp(dU3, dU4, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u3_u4");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU4, dU4, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u4");

            PowerSupply ps = m_mf.GetPowerSupply();
            if (isWaveA)
                dPowerSupply = 0;
            else
                dPowerSupply = ps.GetPowerSupplyVoltage();

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dPowerSupply, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_u1");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU1, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1_p");

            alPlayWaveNames.Add("p_u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            if (!isWaveA)
            {
                alPlayWaveNames.Add("u1");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            }
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("u1");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t1 / dT));

                alPlayWaveNames.Add("u1_u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

 
                alPlayWaveNames.Add("u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t3 / dT));

                alPlayWaveNames.Add("u2_u3");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("sin1");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("sin2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u3_u4");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u4");
                alPlayWaveMarkPoints.Add(10);
                if(isWaveA)
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32((d_t1 + 10)/ dT));
                else
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32((d_t1 + 10) / dT));
            }

            alPlayWaveNames.Add("u1_p");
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

        public void SetCommonParms(FordCommonParmsForm bbf)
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

        private void nud_tf_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void nud_tr_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged_2(object sender, EventArgs e)
        {

        }

        private void label16_Click_1(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}