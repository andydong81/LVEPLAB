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
    public partial class ChangAnPulse8dTest : UserControl
    {
        public ChangAnPulse8dTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel == "_12V")
            {
                nudUmax.Value = 16M;
            }
            else if (strTestLevel == "_24V")
            {
                nudUmax.Value = 32M;
            }
        }

        double dAttn;
        double dUmax, dDown_V1, dDown_V2, dUp_V1, dUp_V2;
        double dDownTime_Step1, dDownTime_Step2;
        double dUpTime_Step1, dUpTime_Step2;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        private void InitParms()
        {
            dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100;
            dUmax = Convert.ToDouble(nudUmax.Value);
            dDown_V1 = 2;
            dDown_V2 = 1;
            dUp_V1 = 2;
            dUp_V2 = 1;

            double rate = Convert.ToDouble(nudDownRate.Value);
            dDownTime_Step1 = 2 / rate;
            dDownTime_Step2 = 1 / rate;

            rate = Convert.ToDouble(nudUprate.Value);
            dUpTime_Step1 = 2 / rate;
            dUpTime_Step2 = 1 / rate;

            dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100;

            //dUmax *= dAttn;
            //dDown_V1 *= dAttn;
            //dDown_V2 *= dAttn;
            //dUp_V1 *= dAttn;
            //dUp_V2 *= dAttn;

            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            dSampleRate = 1000;
            dSampleTime = 1.0 / dSampleRate;
        }

        private double GetDouble(double val)
        {
            string str = val.ToString("#0.####");
            return Convert.ToDouble(str);
        }

        private ArrayList GetDownData()
        {
            ArrayList al = new ArrayList();
            double dV = dUmax;
            while (true)
            {
                al.Add(dV);
                dV -= dDown_V1;
                dV = GetDouble(dV);
                if (dV <= 0.0)
                    break;

                al.Add(dV);
                dV += dDown_V2;
                dV = GetDouble(dV);
            }
            al.Add(0.0);

            return al;
        }

        private ArrayList GetUpData()
        {
            ArrayList al = new ArrayList();
            double dV = 0;
            while (true)
            {
                al.Add(dV);
                dV += dUp_V1;
                dV = GetDouble(dV);
                if (dV >= dUmax)
                    break;

                al.Add(dV);
                dV -= dUp_V2;
                dV = GetDouble(dV);
            }
            al.Add(dUmax);
            return al;

        }

        public void DrawWave()
        {
            InitParms();

            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            ArrayList al = GetDownData();
            for (int i = 0; i < al.Count / 2; i++)
            {
                stbl.AddRow(dTime, (double)al[2 * i]);
                dTime += dDownTime_Step1;
                stbl.AddRow(dTime, (double)al[2 * i + 1]);
                if (i < al.Count / 2 - 1)
                    dTime += dDownTime_Step2;
            }

            al = GetUpData();
            for (int i = 0; i < al.Count / 2; i++)
            {
                stbl.AddRow(dTime, (double)al[2 * i]);
                dTime += dUpTime_Step1;
                stbl.AddRow(dTime, (double)al[2 * i + 1]);
                dTime += dUpTime_Step2;
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UMAX");
            xe2.InnerText = nudUmax.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("DOWNRATE");
            xe2.InnerText = nudDownRate.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UPRATE");
            xe2.InnerText = nudUprate.Value.ToString();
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

                if (xe_1.Name == "UMAX")
                {
                    nudUmax.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DOWNRATE")
                {
                    nudDownRate.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UPRATE")
                {
                    nudUprate.Value = Convert.ToDecimal(xe_1.InnerText);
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

        public double GetTotalTime()
        {
            InitParms();

            ArrayList al = GetDownData();
            int downNum = al.Count / 2;
            int upNum = al.Count / 2 - 1;
            double dTime_1 = dDownTime_Step1 * downNum + dDownTime_Step2 * upNum;

            al = GetUpData();
            upNum = al.Count / 2;
            downNum = al.Count / 2 - 1;
            double dTime_2 = dUpTime_Step1 * upNum + dUpTime_Step2 * downNum;

            return (dTime_1 + dTime_2) * iTestCycles + Convert.ToDouble(6 * nudTestCycles.Value);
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

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.01 * dSampleRate);
            var al = Utils.GetRamp(dPowerSupply, dUmax, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_max");

            iPoints = Convert.ToInt32(0.01 * dSampleRate);
            al = Utils.GetRamp(dUmax, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("max_p");

            iPoints = Convert.ToInt32(0.01 * dSampleRate);
            al = Utils.GetRamp(dUmax, dUmax, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("usmax");

            alPlayWaveNames.Add("p_max");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("usmax");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(200));
            alPlayWaveMarkPoints.Add(10);

            ArrayList al_Down = GetDownData();
            for (int i = 0; i < al_Down.Count / 2; i++)
            {
                int points = Convert.ToInt32(dDownTime_Step1 / dSampleTime);
                ArrayList alData = Utils.GetRamp((double)al_Down[2 * i], (double)al_Down[2 * i + 1], points);
                alWaves.Add((ArrayList)alData.Clone());
                alWaveNames.Add("down_" + (2 * i));
                alPlayWaveNames.Add("down_" + (2 * i));
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                if (i < al_Down.Count / 2 - 1)
                {
                    points = Convert.ToInt32(dDownTime_Step2 / dSampleTime);
                    alData = Utils.GetRamp((double)al_Down[2 * i + 1], (double)al_Down[2 * i + 2], points);
                    alWaves.Add((ArrayList)alData.Clone());
                    alWaveNames.Add("down_" + (2 * i + 1));
                    alPlayWaveNames.Add("down_" + (2 * i + 1));
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);
                }
            }

            ArrayList al_Up = GetUpData();
            for (int i = 0; i < al_Up.Count / 2; i++)
            {
                int points = Convert.ToInt32(dUpTime_Step1 / dSampleTime);
                ArrayList alData = Utils.GetRamp((double)al_Up[2 * i], (double)al_Up[2 * i + 1], points);
                alWaves.Add((ArrayList)alData.Clone());
                alWaveNames.Add("up_" + (2 * i));
                alPlayWaveNames.Add("up_" + (2 * i));
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                if (i < al_Up.Count / 2 - 1)
                {
                    points = Convert.ToInt32(dUpTime_Step2 / dSampleTime);
                    alData = Utils.GetRamp((double)al_Up[2 * i + 1], (double)al_Up[2 * i + 2], points);
                    alWaves.Add((ArrayList)alData.Clone());
                    alWaveNames.Add("up_" + (2 * i + 1));
                    alPlayWaveNames.Add("up_" + (2 * i + 1));
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);
                }
            }

            alPlayWaveNames.Add("usmax");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(200));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("max_p");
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