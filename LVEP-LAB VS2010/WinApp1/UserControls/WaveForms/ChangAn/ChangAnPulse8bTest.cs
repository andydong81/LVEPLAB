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
    public partial class ChangAnPulse8bTest : UserControl
    {
        public ChangAnPulse8bTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            dSampleRate = 100000;
            dSampleTime = 1.0 / dSampleRate;
        }

        double dU17V, dU13V, dU9V, dU5V;
        double dT1, dT2, dT3, dT4, dTd;
        int iPulseNum;
        private void InitParms()
        {
            //double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            dU17V = Convert.ToDouble(nudU17V.Value);
            dU13V = Convert.ToDouble(nudU13V.Value);
            dU9V = Convert.ToDouble(nudU9V.Value);
            dU5V = Convert.ToDouble(nudU5V.Value);

            dT1 = Convert.ToDouble(nudT1.Value) / 1000;
            dT2 = Convert.ToDouble(nudT2.Value) / 1000;
            dT3 = Convert.ToDouble(nudT3.Value) / 1000;
            dT4 = Convert.ToDouble(nudT4.Value) * 60;
            dTd = Convert.ToDouble(nudTd.Value) / 1000;

            iPulseNum = Convert.ToInt32(nudPulseNum.Value);
        }

        public void DrawWave()
        {
            InitParms();
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            stbl.AddRow(dTime, dU13V);
            dTime += dT1;
            stbl.AddRow(dTime, dU13V);

            for (int i = 0; i < 3; i++)
            {
                dTime += dTd;
                stbl.AddRow(dTime, dU9V);
                dTime += dTd;
                stbl.AddRow(dTime, dU13V);
            }

            stbl.AddRow(dTime, dU5V);
            dTime += dT2;
            stbl.AddRow(dTime, dU5V);

            for (int i = 0; i < 3; i++)
            {
                dTime += dTd;
                stbl.AddRow(dTime, dU9V);
                dTime += dTd;
                stbl.AddRow(dTime, dU5V);
            }

            stbl.AddRow(dTime, dU17V);

            ArrayList alExp = GetExpWave(dT3, dSampleTime, dU17V, dU13V);
            for (int i = 0; i < alExp.Count; i++)
            {
                stbl.AddRow(dTime, (double)alExp[i]);
                dTime += dSampleTime;
            }

            stbl.AddRow(dTime, dU13V);
            dTime += dT4;
            stbl.AddRow(dTime, dU13V);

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

            xe2 = xmlDoc.CreateElement("U17V");
            xe2.InnerText = nudU17V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U13V");
            xe2.InnerText = nudU13V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U9V");
            xe2.InnerText = nudU9V.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U5V");
            xe2.InnerText = nudU5V.Value.ToString();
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
            xe2 = xmlDoc.CreateElement("Td");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("EUTV");
            xe2.InnerText = nudEUTvoltage.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PULSENUM");
            xe2.InnerText = nudPulseNum.Value.ToString();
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

                if (xe_1.Name == "U17V")
                {
                    nudU17V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U13V")
                {
                    nudU13V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U9V")
                {
                    nudU9V.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U5V")
                {
                    nudU5V.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "Td")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "EUTV")
                {
                    nudEUTvoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PULSENUM")
                {
                    nudPulseNum.Value = Convert.ToDecimal(xe_1.InnerText);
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

            double dPulseTime = dT1 + dTd * 6 + dT2 + dTd * 6 + dT3 + dT4;
            return dPulseTime * iPulseNum + 2;
        }


        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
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
            int points = Convert.ToInt32(dT1 / dSampleTime);
            ArrayList alData_13V = Utils.GetRamp(dU13V, dU13V, points);
            alWaves.Add(alData_13V);
            alWaveNames.Add("u13v");

            points = Convert.ToInt32(dTd / dSampleTime);
            ArrayList alData_13V_9V = Utils.GetRamp(dU13V, dU9V, points);
            alWaves.Add(alData_13V_9V);
            alWaveNames.Add("u13v_9v");
            ArrayList alData_9V_13V = Utils.GetRamp(dU9V, dU13V, points);
            alWaves.Add(alData_9V_13V);
            alWaveNames.Add("u9v_13v");

            points = Convert.ToInt32(dT2 / dSampleTime);
            ArrayList alData_5V = Utils.GetRamp(dU5V, dU5V, points);
            alWaves.Add(alData_5V);
            alWaveNames.Add("u5v");

            points = Convert.ToInt32(dTd / dSampleTime);
            ArrayList alData_9V_5V = Utils.GetRamp(dU9V, dU5V, points);
            alWaves.Add(alData_9V_5V);
            alWaveNames.Add("u9v_5v");
            ArrayList alData_5V_9V = Utils.GetRamp(dU5V, dU9V, points);
            alWaves.Add(alData_5V_9V);
            alWaveNames.Add("u5v_9v");

            ArrayList alExp = GetExpWave(dT3, dSampleTime, dU17V, dU13V);
            alWaves.Add(alExp);
            alWaveNames.Add("exp_1");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            var al = Utils.GetRamp(dPowerSupply, dU13V, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_u13");

            iPoints = Convert.ToInt32(0.001 * dSampleRate);
            al = Utils.GetRamp(dU13V, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u13_p");

            alPlayWaveNames.Add("p_u13");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("u13v");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < 3; i++)
            {
                alPlayWaveNames.Add("u13v_9v");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u9v_13v");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("u5v");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < 3; i++)
            {
                alPlayWaveNames.Add("u9v_5v");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("u5v_9v");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("exp_1");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u13v");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT4 / dT1));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("u13_p");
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