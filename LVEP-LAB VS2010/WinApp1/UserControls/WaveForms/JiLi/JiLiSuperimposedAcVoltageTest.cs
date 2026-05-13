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
    public partial class JiLiSuperimposedAcVoltageTest : UserControl
    {
        public JiLiSuperimposedAcVoltageTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel.Contains("Generator"))
            {
                nudU2.Value = 4M;
                nudStartFreq.Value = 15M;
                nudStopFreq.Value = 30000M;
                nud_t1.Value = 2;
                nudTestCycles.Value = 15;
            }
            if (strTestLevel.Contains("DCDC"))
            {
                nudU2.Value = 2M;
                nudStartFreq.Value = 30M;
                nudStopFreq.Value = 200000M;
                nud_t1.Value = 2;
                nudTestCycles.Value = 15;
            }
            if (strTestLevel.Contains("Case_3"))
            {
                nudU2.Value = 6M;
                nudStartFreq.Value = 5000M;
                nudStopFreq.Value = 30000M;
                nud_t1.Value = 2;
                nudTestCycles.Value = 15;
            }
            if (strTestLevel.Contains("Case_4"))
            {
                if (strTestLevel.Contains("2021"))
                    nudU2.Value = 2M;
                else
                    nudU2.Value = 1M;
                nudStartFreq.Value = 30000M;
                nudStopFreq.Value = 200000M;
                nud_t1.Value = 10;
                nudTestCycles.Value = 3;
            }
            if (strTestLevel.Contains("Case_5"))
            {
                if (strTestLevel.Contains("2021"))
                    nudU2.Value = 4M;
                else
                    nudU2.Value = 2M;
                nudStartFreq.Value = 30000M;
                nudStopFreq.Value = 200000M;
                nud_t1.Value = 10;
                nudTestCycles.Value = 3;
            }
        }

        public SimpleTable GetWaveData()
        {
            InitParms();
            double dAttn = 100 / 100.0;
            double dUpp = Convert.ToDouble(nudU2.Value) * (dAttn);
            double dUsmax = Convert.ToDouble(nudU1.Value) * (dAttn);
            double dDC = dUsmax - dUpp / 2;
#if false
            double dT = Convert.ToDouble(nudSweepDuration.Value) / 2;
            double dStopFreq = Convert.ToDouble( nudStopFreq.Value );
            double dStartFreq = Convert.ToDouble( nudStartFreq.Value );
#else
            double dT = 10 / 2;
            double dStopFreq = 20;
            double dStartFreq = 1;
#endif
            SimpleTable stbl = new SimpleTable(2);

            int iN = 10;
            double dTotalTime = 0;
            double dFreqStep = 0.0;
            if (cbxSweepMode.Text == "LIN")
            {
                for (iN = 1000; iN < 1000000; iN += 1000)
                {
                    dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                        break;
                }

                if (iN >= 1000000)
                {
                    MessageBox.Show("Please decrease sweep time or sweep frequency range");
                    return stbl;
                }

                int iN1 = iN - 1000;
                int iN2 = iN;
                dTotalTime = 0;
                for (iN = iN1; iN < iN2; iN++)
                {
                    dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                    {
                        break;
                    }
                }

                dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                double dSampleTime = 1.0 / dStopFreq / 10;
                double dX = 0.0;
                for (int i = 0; i <= iN; i++)
                {
                    double dFreq = dStartFreq + i * dFreqStep;
                    double dTime = 1 / dFreq;
                    int iSampleNum = Convert.ToInt32(dTime / dSampleTime);
                    if (cbxWaveForm.Text == "SINE")
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = Math.Sin(2 * Math.PI / iSampleNum * j);
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                    else
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = 1.0;
                            if (j < iSampleNum / 2)
                                dY = 1.0;
                            else
                                dY = -1.0;
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                }
            }
            else if (cbxSweepMode.Text == "LOG")
            {
                for (iN = 1000; iN < 1000000; iN += 1000)
                {
                    dFreqStep = dStopFreq / dStartFreq;
                    dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                    dFreqStep -= 1;
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq * Math.Pow(1 + dFreqStep, i));
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                        break;
                }

                if (iN >= 1000000)
                {
                    MessageBox.Show("Please decrease sweep time or sweep frequency range");
                    return stbl;
                }

                int iN1 = iN - 1000;
                int iN2 = iN;
                for (iN = iN1 + 1; iN < iN2; iN++)
                {
                    dFreqStep = dStopFreq / dStartFreq;
                    dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                    dFreqStep -= 1;
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq * Math.Pow(1 + dFreqStep, i));
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                    {
                        break;
                    }
                }

                dFreqStep = dStopFreq / dStartFreq;
                dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                dFreqStep -= 1;
                double dSampleTime = 1.0 / dStopFreq / 10;
                double dX = 0.0;
                double dFreq = dStartFreq;
                for (int i = 0; i <= iN; i++)
                {
                    double dTime = 1 / dFreq;
                    int iSampleNum = Convert.ToInt32(dTime / dSampleTime);
                    if (cbxWaveForm.Text == "SINE")
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = Math.Sin(2 * Math.PI / iSampleNum * j);
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                    else
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = 1.0;
                            if (j < iSampleNum / 2)
                                dY = 1.0;
                            else
                                dY = -1.0;
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                    dFreq = dFreq * (1 + dFreqStep);
                }
            }

            int iRowCount = stbl.RowCount;
            double dT_1 = Convert.ToDouble(stbl.GetValue(iRowCount - 1, 0));
            for (int i = iRowCount - 1; i >= 0; i--)
            {
                double dX = (double)stbl.GetValue(i, 0);
                double dY = (double)stbl.GetValue(i, 1);
                stbl.AddRow(dT_1 + dT_1 - dX, dY);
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
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nud_t1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nudStartFreq.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nudStopFreq.Value.ToString();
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
                if (xe_1.Name == "t1")
                {
                    nud_t1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "tr")
                {
                    nudStartFreq.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nudStopFreq.Value = Convert.ToDecimal(xe_1.InnerText);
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

            return (d_tr + d_t1 + d_tf) * iTestCycles + 4;
        }

        double dU1, dU2, d_t1, d_tr, d_tf, dLowFreq, dHighFreq;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        string strWaveForm = "SINE";
        string strSweepStepMode = "LOG";
        public void InitParms()
        {
            dU1 = Convert.ToDouble(nudU1.Value);
            dU2 = Convert.ToDouble(nudU2.Value);
            d_t1 = Convert.ToDouble(nud_t1.Value) * 60;

            d_tr = 0.001;
            d_tf = 0.001;
            dLowFreq = Convert.ToDouble(nudStartFreq.Value) / 1000000;
            dHighFreq = Convert.ToDouble(nudStopFreq.Value) / 1000000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            strWaveForm = cbxWaveForm.Text;
            strSweepStepMode = cbxSweepMode.Text;
            dSampleRate = 1000;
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
            ArrayList al = Utils.GetRamp(dU1, dU2, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("tr");

            dT = 0.01;
            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU2, dU2, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u2");

            iPoints = Convert.ToInt32(d_tf * dSampleRate);
            al = Utils.GetRamp(dU2, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("tf");

            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(dU1, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1");

            alPlayWaveNames.Add("u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("tr");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                alPlayWaveNames.Add("u2");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32( d_t1/dT));

                alPlayWaveNames.Add("tf");
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveRepeatTimes.Add(1);

                //alPlayWaveNames.Add("u1");
                //alPlayWaveMarkPoints.Add(10);
                //alPlayWaveRepeatTimes.Add(Convert.ToInt32(d_t1 / dT));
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

        public void SetCommonParms(JiLiCommonParmsForm bbf)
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
            st.dVpp = dU2;
            st.dMaxV = dU1;
            st.dVpp = dU2;
            st.dMaxV = dU1;
            st.dMinV = dMinV;
            st.bMonV = true;
            st.bMonI = true;
            st.bCapture = true;
            st.isRipple = true;
            st.dHighFreq = dHighFreq;
            st.dLowFreq = dLowFreq;
            st.dTime = d_t1;
            if (strSweepStepMode == "LOG")
                st.bLog = true;
            else if (strSweepStepMode == "LIN")
                st.bLog = false;
            st.strWaveForm = strWaveForm;
            st.iTestCycles = iTestCycles;
            st.dDutyCycle = 50;
            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            st.dDCOffset = dU1 - dPowerSupply - dU2 / 2;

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