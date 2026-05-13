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
    public partial class ChangAnPulse7dTest : UserControl
    {
        int iPre = 3;
        int iPointsPerTd = 10;
        double dUA = 0;
        int iTestTimes = 0;
        ArrayList al_t1_ms;
        double dWaveTime = 0.1 / 1000.0;
        int iPointsPer_0_1ms = 128;
        double d_t2 = 10;
        double dAttn = 100;
        int viAWG = 0;
        string m_strAWGAddr = "TCPIP0::127.0.0.1::inst0::INSTR";
        public ChangAnPulse7dTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

            if (strTestLevel == "_5V")
            {
                combUA.Text = "5";
                combUdrop.Items.Clear();
                combUdrop.Items.Add("0");
                combUdrop.Items.Add("4.5");
            }
            else if (strTestLevel == "_12V")
            {
                combUA.Text = "13.5";
                combUdrop.Items.Clear();
                combUdrop.Items.Add("0");
                combUdrop.Items.Add("5");
                combUdrop.Items.Add("5.5");
                combUdrop.Items.Add("6");
                combUdrop.Items.Add("6.5");
                combUdrop.Items.Add("7");
                combUdrop.Items.Add("7.5");
                combUdrop.Items.Add("8");
                combUdrop.Items.Add("8.5");
                combUdrop.Items.Add("9");
                combUdrop.Items.Add("9.5");
            }
            combUdrop.Text = "0";
            dUA = Convert.ToDouble(combUA.Text);
            d_t2 = Convert.ToDouble(nud_t2.Value);

            al_t1_ms = new ArrayList();
            double dT1 = 0.5;
            double dStep = 0.1;
            while (dT1 < 1.0)
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }
            dStep = 1.0;
            while (dT1 < 500.0)
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }
            dStep = 10.0;
            while (dT1 < 2000.0)
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }
            dStep = 100.0;
            while (dT1 < 10000.0)
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }
            al_t1_ms.Add(10000.0);

        }

        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            double d_t1 = (double)al_t1_ms[0];
            double dSampleInterval = d_t1 / iPointsPerTd;

            for (int i = 0; i < iPre; i++)  //Pre
            {
                for (int j = 0; j < iPointsPerTd; j++)
                {
                    stbl.AddRow(dTime, dUA);
                    dTime += dSampleInterval;
                }
            }

            for (int i = 0; i < 4; i++)
            {
                d_t1 = (double)al_t1_ms[i];
                int i_t1 = Convert.ToInt32(d_t1 / dSampleInterval);
                for (int j = 0; j < i_t1; j++)
                {
                    stbl.AddRow(dTime, Convert.ToDouble(combUdrop.Text));
                    dTime += dSampleInterval;
                }
                int i_t2 = Convert.ToInt32(100 / dSampleInterval);
                for (int j = 0; j < i_t2; j++)
                {
                    stbl.AddRow(dTime, dUA);
                    dTime += dSampleInterval;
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

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = combUA.Text.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UDROP");
            xe2.InnerText = combUdrop.Text.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T2");
            xe2.InnerText = nud_t2.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("ATTN");
            //xe2.InnerText = nudAttn.Value.ToString();
            //xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STARTTIME");
            xe2.InnerText = nudStartTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ENDTIME");
            xe2.InnerText = nudEndTime.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "STARTTIME")
                {
                    nudStartTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ENDTIME")
                {
                    nudEndTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "UA")
                {
                    combUA.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "UDROP")
                {
                    combUdrop.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "T2")
                {
                    nud_t2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                //if (xe_1.Name == "ATTN")
                //{
                //    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}

                if (xe_1.Name == "TIMES")
                {
                    nudTimes.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            /*double dTotalTime = Convert.ToDouble(nudStartTime.Value);
            for (int i = 0; i < al_t1_ms.Count; i++)
            {
                dTotalTime += (double)al_t1_ms[i] / 1000.0;
                dTotalTime += Convert.ToDouble(nud_t2.Value);
            }
            dTotalTime += Convert.ToDouble(nudEndTime.Value);*/
            ArrayList alT1 = new ArrayList();
            AddT1(ref alT1, 0.000500, 0.001, 0.000100);
            AddT1(ref alT1, 0.002, 0.5, 0.001);
            AddT1(ref alT1, 0.51, 2, 0.010);
            AddT1(ref alT1, 2.1, 10, 0.1);
            double dTr = 0.000010;
            double dTa = 0.001;
            double dTua = Convert.ToDouble(nud_t2.Value);

            int start = -1, end = -1;
            double dTotalTime = 0;
            for (int k = 0; k < 10; k++)
            {
                GetRange(alT1, iCurWaveIdx + 1, ref start, ref end);

                for (int i = start; i < end; i++)
                {
                    double time = (double)alT1[i];

                    dTotalTime += time;


                    dTotalTime += 2 * dTr;


                    dTotalTime += dTua;
                }
                dTotalTime += 2;
            }
            return dTotalTime;
        }
        double dTotalTime = 0;
        private void AddT1(ref ArrayList al, double start, double end, double step)
        {
            int num = Convert.ToInt32((end - start) / step);
            for (int i = 0; i <= num; i++)
            {
                double time = start + step * i;
                al.Add(time);
            }
        }

        private void GetRange(ArrayList al, int waveIdx, ref int start, ref int end)
        {
            start = 80 * (waveIdx - 1);
            end = Math.Min(start + 80, al.Count);
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        int iCurWaveIdx, iCurTestCylces;
        public void InitParms()
        {

            dSampleRate = 1000000;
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
            double dUa = Convert.ToDouble(combUA.Text);
            double dUdrop = Convert.ToDouble(combUdrop.Text);
            double dSampleRate = 1000000;
            double dTr = 0.000010;
            double dTa = 0.001;
            double dTdrop = 0.000100;
            double dTua = Convert.ToDouble(nud_t2.Value);
            dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100;

            int points = Convert.ToInt32(dSampleRate * dTa);
            ArrayList al = Utils.GetRamp(dUa, dUa, points);
            alWaves.Add(al);
            alWaveNames.Add("ua");

            points = Convert.ToInt32(dSampleRate * dTdrop);
            al = Utils.GetRamp(dUdrop, dUdrop, points);
            alWaves.Add(al);
            alWaveNames.Add("udrop");

            points = Convert.ToInt32(dSampleRate * dTr);
            al = Utils.GetRamp(dUdrop, dUa, points);
            alWaves.Add(al);
            alWaveNames.Add("rise");

            ArrayList alT1 = new ArrayList();
            AddT1(ref alT1, 0.000500, 0.001, 0.000100);
            AddT1(ref alT1, 0.002, 0.5, 0.001);
            AddT1(ref alT1, 0.51, 2, 0.010);
            AddT1(ref alT1, 2.1, 10, 0.1);

            int start = -1, end = -1;
            GetRange(alT1, iCurWaveIdx + 1, ref start, ref end);
            if (iCurWaveIdx == 0)
                rbWave1.Checked = true;
            else if (iCurWaveIdx == 1)
                rbWave2.Checked = true;
            else if (iCurWaveIdx == 2)
                rbWave3.Checked = true;
            else if (iCurWaveIdx == 3)
                rbWave4.Checked = true;
            else if (iCurWaveIdx == 4)
                rbWave5.Checked = true;
            else if (iCurWaveIdx == 5)
                rbWave6.Checked = true;
            else if (iCurWaveIdx == 6)
                rbWave7.Checked = true;
            else if (iCurWaveIdx == 7)
                rbWave8.Checked = true;
            else if (iCurWaveIdx == 8)
                rbWave9.Checked = true;
            else if (iCurWaveIdx == 9)
                rbWave10.Checked = true;

            dTotalTime = 0;

            for (int i = start; i < end; i++)
            {
                double time = (double)alT1[i];
                alPlayWaveNames.Add("udrop");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(time / dTdrop));
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += time;

                alPlayWaveNames.Add("rise");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTr;

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTua / dTa));
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dTua;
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

        SgIf m_sgIf;
        public bool Start(SgIf sg)
        {
            m_sgIf = sg;

            //if (sg.GetMyName() == "Angilent33500B")
            {
                iCurWaveIdx = 0;
                iCurTestCylces = 0;

                return StartWave();
            }
           
        }

        public void Stop()
        {
            //if (m_sgIf.GetMyName() == "Angilent33500B")
            {
                m_sgIf.PowerOff();
            }
            //else
            //{
            //    AWG.StopAWG(viAWG);
            //}

            timer1.Stop();
            
        }

        private bool StartWave()
        {
            double dUa = Convert.ToDouble(combUA.Text);
            double dUdrop = Convert.ToDouble(combUdrop.Text);
            double dSampleRate = 1000000;
            double dTr = 0.000010;
            double dTa = 0.001;
            double dTdrop = 0.000100;
            double dTua = Convert.ToDouble(nud_t2.Value);
            dAttn = 5.0 / 100;

            ArrayList alWaves = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            int points = Convert.ToInt32(dSampleRate * dTa);
            ArrayList al = Utils.GetRamp(dUa, dUa, points);
            alWaves.Add(al);
            alWaveNames.Add("ua");

            points = Convert.ToInt32(dSampleRate * dTdrop);
            al = Utils.GetRamp(dUdrop, dUdrop, points);
            alWaves.Add(al);
            alWaveNames.Add("udrop");

            points = Convert.ToInt32(dSampleRate * dTr);
            al = Utils.GetRamp(dUdrop, dUa, points);
            alWaves.Add(al);
            alWaveNames.Add("rise");

            points = Convert.ToInt32(dSampleRate * dTr);
            al = Utils.GetRamp(dUa, dUdrop, points);
            alWaves.Add(al);
            alWaveNames.Add("fall");

            ArrayList alT1 = new ArrayList();
            AddT1(ref alT1, 0.000500, 0.001, 0.000100);
            AddT1(ref alT1, 0.002, 0.5, 0.001);
            AddT1(ref alT1, 0.51, 2, 0.010);
            AddT1(ref alT1, 2.1, 10, 0.1);

            int start = -1, end = -1;
            GetRange(alT1, iCurWaveIdx + 1, ref start, ref end);
            if (iCurWaveIdx == 0)
                rbWave1.Checked = true;
            else if (iCurWaveIdx == 1)
                rbWave2.Checked = true;
            else if (iCurWaveIdx == 2)
                rbWave3.Checked = true;
            else if (iCurWaveIdx == 3)
                rbWave4.Checked = true;
            else if (iCurWaveIdx == 4)
                rbWave5.Checked = true;
            else if (iCurWaveIdx == 5)
                rbWave6.Checked = true;
            else if (iCurWaveIdx == 6)
                rbWave7.Checked = true;
            else if (iCurWaveIdx == 7)
                rbWave8.Checked = true;
            else if (iCurWaveIdx == 8)
                rbWave9.Checked = true;
            else if (iCurWaveIdx == 9)
                rbWave10.Checked = true;

            dTotalTime = 0;

            ArrayList alPalyWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeateTimes = new ArrayList();
            ArrayList alPlayWaveMarks = new ArrayList();

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            al = Utils.GetRamp(dPowerSupply, dUa, iPoints);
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
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2000));
            alPlayWaveMarkPoints.Add(10);
            dTotalTime += 2;

            for (int i = start; i < end; i++)
            {
                alPalyWaveNames.Add("fall");
                alPlayWaveRepeateTimes.Add(1);
                alPlayWaveMarks.Add(10);
                dTotalTime += dTr;

                double time = (double)alT1[i];
                alPalyWaveNames.Add("udrop");
                alPlayWaveRepeateTimes.Add(Convert.ToInt32(time / dTdrop));
                alPlayWaveMarks.Add(10);
                dTotalTime += time;

                alPalyWaveNames.Add("rise");
                alPlayWaveRepeateTimes.Add(1);
                alPlayWaveMarks.Add(10);
                dTotalTime += dTr;

                alPalyWaveNames.Add("ua");
                alPlayWaveRepeateTimes.Add(Convert.ToInt32(dTua / dTa));
                alPlayWaveMarks.Add(10);
                dTotalTime += dTua;
            }

            alPlayWaveNames.Add("ua_p");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);
            dMaxV = Math.Max(dPowerSupply, dMaxV);
            Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
            Utils.AddU0(dSampleRate, ref alWaves, ref alWaveNames, ref alPalyWaveNames, ref alPlayWaveRepeateTimes, ref alPlayWaveMarks);
            dTotalTime += 2;

            double dVpp = (dUa - dUdrop) * dAttn;
            m_sgIf.SetSequence("myseq", dSampleRate, alWaves, alWaveNames,
                                alPalyWaveNames, alPlayWaveRepeateTimes, alPlayWaveMarks);
            var dAmpFactor = m_mf.GetPowerSupply().GetAmpFactor();
            double outputVpp = dOutputVpp / dAmpFactor;
            //dDCOffset = dDCOffset / dAmpFactor;
            if (m_mf.GetPowerSupply().IsSg3020())
            {
                outputVpp *= 2;
                //dDCOffset *= 2;
            }
            m_sgIf.SetACPower(outputVpp, "VPP");
            m_sgIf.PowerOn();

           
            timer1.Interval = Convert.ToInt32(dTotalTime * 1000);
            timer1.Start();
            return true;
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
            st.isStartBySelf = true;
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            m_sgIf.PowerOff();
            

            if (m_sgIf.GetMyName() == "Angilent33500B")
            {
                iCurWaveIdx++;
                if (iCurWaveIdx >= 10)
                {
                    iCurTestCylces++;

                    if (iCurTestCylces >= Convert.ToInt32(nudTimes.Value))
                    {
                        //m_wf.Finished(false);
                        return;
                    }
                    else
                    {
                        iCurWaveIdx = 0;
                    }
                }

                timer2.Start();
            }
            else
            {
                //m_wf.Finished(false);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();
            StartWave();
        }

        private void btnOutput_Click(object sender, EventArgs e)
        {

        }
    }
}