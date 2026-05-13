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
    public partial class PsaEQIC01Test : UserControl
    {
        public PsaEQIC01Test(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        SgIf m_sgIf = null;
        double dSampleTime = 0.0000001;
        double dSampleRate = 10000000;
        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;
        string m_strTestLevel;

        private void SetParms(string testLevel)
        {
            if (testLevel == "Pulse1-12V")
            {
                nudUA.Value = 14M;
                nudUS.Value = -100M;
                nudtd.Value = 2M;
                nudtr.Value = 1M;
                nudT1.Value = 0.5M;
                nudT2.Value = 200M;
                nudT3.Value = 100M;
            }
            else if (testLevel == "Pulse1-48V")
            {
                nudUA.Value = 48M;
                nudUS.Value = -100;
                nudtd.Value = 2M;
                nudtr.Value = 1M;
                nudT1.Value = 0.5M;
            }
            else if (testLevel == "Pulse2-12V")
            {
                nudUA.Value = 14M;
                nudUS.Value = 100M;
                nudtd.Value = 0.05M;
                nudtr.Value = 1M;
                nudT1.Value = 0.2M;
            }
            else if (testLevel == "Pulse2-48V")
            {
                nudUA.Value = 14M;
                nudUS.Value = 100M;
                nudtd.Value = 0.05M;
                nudtr.Value = 1M;
                nudT1.Value = 0.2M;
            }

            m_strTestLevel = testLevel;
            cbxPS.Text = testLevel;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100;
            double dUA = Convert.ToDouble(nudUA.Value) * dAttn;
            double dUS = Convert.ToDouble(nudUS.Value) * dAttn;
            double dT1 = Convert.ToDouble(nudT1.Value) * 1000;
            double dT2 = Convert.ToDouble(nudT2.Value);
            double dT3 = Convert.ToDouble(nudT3.Value) / 1000;
            dU1 = dUA;
            dU2 = dUS;
            double dT = 0;  //ms

            if (cbxPS.Text == "Pulse1-12V")
            {
                stbl.AddRow(dT, dUA);
                dT += (dT1 - dT2);
                stbl.AddRow(dT, dUA);
                stbl.AddRow(dT, 0);
                dT += dT3;
                stbl.AddRow(dT, 0);

                SimpleTable stblExp = GetPulseData();
                for (int i = 0; i < stblExp.RowCount; i++)
                {
                    double t = Convert.ToDouble(stblExp.GetValue(i, 0));
                    double val = Convert.ToDouble(stblExp.GetValue(i, 1));
                    stbl.AddRow(dT + t, val);
                }
                dT += Convert.ToDouble(stblExp.GetValue(stblExp.RowCount - 1, 0));

                stbl.AddRow(dT, 0);
                dT += dT2 - Convert.ToDouble(stblExp.GetValue(stblExp.RowCount - 1, 0));
                stbl.AddRow(dT, 0);
                stbl.AddRow(dT, dUA);
                dT += (dT1 - dT2 - dT3);
                stbl.AddRow(dT, dUA);
            }
            else if (cbxPS.Text == "Pulse1-48V")
            {
                SimpleTable stblExp = GetPulseData();
                double factor = Math.Abs((dUA - dUS) / dUS);
                for (int i = 0; i < stblExp.RowCount; i++)
                {
                    double t = Convert.ToDouble(stblExp.GetValue(i, 0));
                    double val = Convert.ToDouble(stblExp.GetValue(i, 1)) * factor + dUA;
                    stblExp.SetValue(i, 1, val);
                    stbl.AddRow(dT, val);
                    dT = t;
                }
                dT += dT1;
                stbl.AddRow(dT, dUA);
            }
            else
            {
                SimpleTable stblExp = GetPulseData();
                for (int i = 0; i < stblExp.RowCount; i++)
                {
                    double t = Convert.ToDouble(stblExp.GetValue(i, 0));
                    double val = Convert.ToDouble(stblExp.GetValue(i, 1)) + dUA;
                    stblExp.SetValue(i, 1, val);
                    stbl.AddRow(dT, val);
                    dT = t;
                }
                dT += dT1;
                stbl.AddRow(dT, dUA);
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUS.Value.ToString();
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

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudtd.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PS");
            xe2.InnerText = cbxPS.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "US")
                {
                    nudUS.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "TR")
                {
                    nudtr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TD")
                {
                    nudtd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "CYCLES")
                {
                    nudCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "PS")
                {
                    cbxPS.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        double dTotalTime = 0;
        public double GetTotalTime()
        {
            return dTotalTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;

        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            
            //dSampleRate = 1000;
            //dSampleTime = 1.0 / dSampleRate;
        }

        private double dRiseTime = 0, dPulseWidth = 0;
        public SimpleTable GetPulseData()
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            double dUs = Convert.ToDouble(nudUS.Value.ToString()) * dAttn;
            double dTr = Convert.ToDouble(nudtr.Value) / 1000000;
            double dTd = Convert.ToDouble(nudtd.Value) / 1000;
            int iPoints_Rise = Convert.ToInt32(dTr * dSampleRate);
            ArrayList al = Utils.GetRamp(0, dUs, iPoints_Rise);
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;
            double dT = Convert.ToDouble(1.0 / dSampleRate);
            for (int i = 0; i < al.Count; i++)
            {
                stbl.AddRow(time, (double)al[i]);
                time += dT;
            }

            double dAlpha = Math.Log(0.1, Math.E) / dTd;
            int iTotalPoints = Convert.ToInt32(dTd * 3 * dSampleRate);
            for (int i = 0; i < iTotalPoints - iPoints_Rise; i++)
            {
                stbl.AddRow(time, dUs * Math.Exp(dAlpha * dT * i));
                time += dT;
            }

            return stbl;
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
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            double dUA = Convert.ToDouble(nudUA.Value) * dAttn;
            double dUS = Convert.ToDouble(nudUS.Value) * dAttn;
            double dT1 = Convert.ToDouble(nudT1.Value);
            double dT2 = Convert.ToDouble(nudT2.Value) / 1000;
            double dT3 = Convert.ToDouble(nudT3.Value) / 1000000;

            ArrayList al_0_100us = new ArrayList();
            int iPoints = Convert.ToInt32(dT3 / dSampleTime);
            for (int i = 0; i < iPoints; i++)
            {
                al_0_100us.Add(0.0);
            }
            alWaves.Add(al_0_100us);
            alWaveNames.Add("zero");
            double dTzero = 0.0001;

            ArrayList alUA_1ms = new ArrayList();
            iPoints = Convert.ToInt32(0.001 / dSampleTime);
            for (int i = 0; i < iPoints; i++)
            {
                alUA_1ms.Add(dUA);
            }
            alWaves.Add(alUA_1ms);
            alWaveNames.Add("ua");
            double dTua = 0.001;

            ArrayList alPulse = new ArrayList();
            SimpleTable stblExp = GetPulseData();
            if (cbxPS.Text == "Pulse1-48V")
            {
                double factor = Math.Abs((dUA - dUS) / dUS);
                for (int i = 0; i < stblExp.RowCount; i++)
                {
                    double val = Convert.ToDouble(stblExp.GetValue(i, 1)) * factor + dUA;
                    stblExp.SetValue(i, 1, val);
                }
            }
            for (int i = 0; i < stblExp.RowCount; i++)
            {
                alPulse.Add(Convert.ToDouble(stblExp.GetValue(i, 1)));
            }
            double dPulseTime = Convert.ToDouble(stblExp.GetValue(stblExp.RowCount - 1, 0)) / 1000;
            alWaves.Add(alPulse);
            alWaveNames.Add("pulse");

           

            double dCycles = Convert.ToDouble(nudCycles.Value);
            dTotalTime = 0;
            if (cbxPS.Text == "Pulse1-12V")
            {
                alPlayWaveNames.Add("zero");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTzero;

                alPlayWaveNames.Add("pulse");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dPulseTime;

                alPlayWaveNames.Add("zero");
                int repeat = Convert.ToInt32((dT2 - dPulseTime) * 1000 * 10);
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += (dTzero * repeat);

                repeat = Convert.ToInt32((dT1 - dT2 - dT3) * 1000);
                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += (dTua * repeat);
            }
            else if (cbxPS.Text == "Pulse1-48V")
            {
                alPlayWaveNames.Add("ua");
                dTua = dT1 / 2;
                int repeat = Convert.ToInt32(dTua / 0.001);
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTua;

                alPlayWaveNames.Add("pulse");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dPulseTime;

                dTua = dT1 - dTua - dPulseTime;
                repeat = Convert.ToInt32(dTua / 0.001);
                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTua;
            }
            else
            {
                alPlayWaveNames.Add("zero");
                dTzero = dT1 / 2;
                int repeat = Convert.ToInt32(dTzero / 0.0001);
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTzero;

                alPlayWaveNames.Add("pulse");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dPulseTime;

                dTzero = dT1 - dTzero - dPulseTime;
                repeat = Convert.ToInt32(dTzero / 0.0001);
                alPlayWaveNames.Add("zero");
                alPlayWaveRepeatTimes.Add(repeat);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTzero;
            }

            dTotalTime *= dCycles;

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