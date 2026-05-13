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
    public partial class ChangAnPulse7CTest : UserControl
    {
        public ChangAnPulse7CTest(string strTestLevel, MainForm mf, TreeView tv)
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
            }
            combUdrop.Text = "0";
        }
        double dTr = 1E-5;
        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTd = 0.001;
            //double dAttn = Convert.ToDouble(nudAttn.Value / 100);
            double dUa = Convert.ToDouble(combUA.Text);
            double dUdrop = Convert.ToDouble(combUdrop.Text);

            double dTime = 0;
            for (int i = 0; i < 10; i++)
            {
                stbl.AddRow(dTime, dUdrop);
                dTime += (dTd * (i + 1));
                stbl.AddRow(dTime, dUdrop);

                stbl.AddRow(dTime, dUa);
                dTime += dTd;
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

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = combUA.Text.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UDROP");
            xe2.InnerText = combUdrop.Text.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("ATTN");
            //xe2.InnerText = nudAttn.Value.ToString();
            //xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PULSEINTERVAL");
            xe2.InnerText = nudPulseInterval.Value.ToString();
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
                    combUA.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "UDROP")
                {
                    combUdrop.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "TR")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                //if (xe_1.Name == "ATTN")
                //{
                //    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}

                if (xe_1.Name == "TIMES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PULSEINTERVAL")
                {
                    nudPulseInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        double dTotalTime;
        //WaveForm m_wf;
        int iCurWaveIdx = 0, iCurTestCycle = 0;
        ArrayList alTd;

        private void GetRange(int idx, ref int start, ref int stop)
        {
            start = 8 * idx;
            stop = Math.Min(start + 8, alTd.Count);
        }


        public double GetTotalTime()
        {
            //BuildWave();
            var alTd = new ArrayList();
            for (int i = 0; i < 50; i++)
            {
                double td = 0.001 * Convert.ToDouble(i + 1);
                alTd.Add(td);
            }
            double dTotalTime = 0;
            int start = -1, stop = -1;
            for (int k = 0; k < 7; k++)
            {
                GetRange(k, ref start, ref stop);
                double dPulseInterval = Convert.ToDouble(nudPulseInterval.Value);
                

                for (int i = start; i < stop; i++)
                {
                    double td = (double)alTd[i];

                    for (int j = 0; j < 10; j++)
                    {
                       
                        dTotalTime += td * (j + 1);

                       
                        dTotalTime += dTr;

                        
                        dTotalTime += td;
                    }

                    dTotalTime += dPulseInterval;
                }
                dTotalTime += 2;
                dTotalTime += 0.2;
            }
            
            return dTotalTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {

            dSampleRate = 1E+6;
            dSampleTime = 1.0 / dSampleRate;
            iCurWaveIdx = 0;
            iCurTestCycle = 0;

            alTd = new ArrayList();
            for (int i = 0; i < 50; i++)
            {
                double td = 0.001 * Convert.ToDouble(i + 1);
                alTd.Add(td);
            }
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
            double dT = 0.001;
            double dTr = Convert.ToDouble(nudTr.Value) / 1000000;
            double dUa = Convert.ToDouble(combUA.Text);
            double dUDrop = Convert.ToDouble(combUdrop.Text);

            double dSampleRate = 1E+6;
            double dSampleTime = 1.0 / dSampleRate;

            int num = Convert.ToInt32(dT / dSampleTime);//1MS的点数1000个points
            ArrayList alData_Ua = Utils.GetRamp(dUa, dUa, num);
            alWaves.Add(alData_Ua);
            alWaveNames.Add("ua");

            num = Convert.ToInt32(dTr / dSampleTime);//10个点
            ArrayList alData_Tr = Utils.GetRamp(dUDrop, dUa, num);
            alWaves.Add(alData_Tr);
            alWaveNames.Add("tr");

            ArrayList alData_Tf = Utils.GetRamp(dUa, dUDrop, num);
            alWaves.Add(alData_Tf);
            alWaveNames.Add("tf");

            num = Convert.ToInt32(dT / dSampleTime);//1MS的点数1000个points
            ArrayList alData_Udrop = Utils.GetRamp(dUDrop, dUDrop, num);
            alWaves.Add(alData_Udrop);
            alWaveNames.Add("drop");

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

            int start = -1, stop = -1;
            GetRange(iCurWaveIdx, ref start, ref stop);
            double dPulseInterval = Convert.ToDouble(nudPulseInterval.Value);
            dTotalTime = 0;

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.001 * dSampleRate);
            ArrayList al = Utils.GetRamp(dPowerSupply, dUa, iPoints);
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
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            alPlayWaveMarkPoints.Add(10);
            dTotalTime += 2;
            for (int i = start; i < stop; i++)
            {
                double td = (double)alTd[i];

                for (int j = 0; j < 10; j++)
                {
                    alPlayWaveNames.Add("tf");
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += dTr;

                    alPlayWaveNames.Add("drop");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(td / dT * (j + 1)));
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += td * (j + 1);

                    alPlayWaveNames.Add("tr");
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += dTr;

                    alPlayWaveNames.Add("ua");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(td / dT));
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += td;
                }

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPulseInterval / dT));
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dPulseInterval;
            }
            dTotalTime += 2;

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
        public bool Start(SgIf sgif)
        {

            m_sgIf = sgif;
            iCurWaveIdx = 0;
            iCurTestCycle = 0;

            alTd = new ArrayList();
            for (int i = 0; i < 50; i++)
            {
                double td = 0.001 * Convert.ToDouble(i + 1);
                alTd.Add(td);
            }

            return StartWave();
        }
        SgIf m_sgIf;
        private bool StartWave()
        {
            double dT = 0.001;
            double dTr = Convert.ToDouble(nudTr.Value) / 1000000;
            double dUa = Convert.ToDouble(combUA.Text);
            double dUDrop = Convert.ToDouble(combUdrop.Text);

            double dSampleRate = 1E+6;
            double dSampleTime = 1.0 / dSampleRate;

            ArrayList alWaves = new ArrayList();
            ArrayList alWaveNames = new ArrayList();
            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            int num = Convert.ToInt32(dT / dSampleTime);//1MS的点数1000个points
            ArrayList alData_Ua = Utils.GetRamp(dUa, dUa, num);
            alWaves.Add(alData_Ua);
            alWaveNames.Add("ua");

            num = Convert.ToInt32(dTr / dSampleTime);//10个点
            ArrayList alData_Tr = Utils.GetRamp(dUDrop, dUa, num);
            alWaves.Add(alData_Tr);
            alWaveNames.Add("tr");

            num = Convert.ToInt32(dT / dSampleTime);//1MS的点数1000个points
            ArrayList alData_Udrop = Utils.GetRamp(dUDrop, dUDrop, num);
            alWaves.Add(alData_Udrop);
            alWaveNames.Add("drop");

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

            int start = -1, stop = -1;
            GetRange(iCurWaveIdx, ref start, ref stop);
            double dPulseInterval = Convert.ToDouble(nudPulseInterval.Value);
            dTotalTime = 0;
            alPlayWaveNames.Add("ua");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            alPlayWaveMarkPoints.Add(10);
            dTotalTime += 2;
            for (int i = start; i < stop; i++)
            {
                double td = (double)alTd[i];

                for (int j = 0; j < 10; j++)
                {
                    alPlayWaveNames.Add("drop");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(td / dT * (j + 1)));
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += td * (j + 1);

                    alPlayWaveNames.Add("tr");
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += dTr;

                    alPlayWaveNames.Add("ua");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(td / dT));
                    alPlayWaveMarkPoints.Add(10);
                    dTotalTime += td;
                }

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPulseInterval / dT));
                alPlayWaveMarkPoints.Add(10);
                dTotalTime += dPulseInterval;
            }

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
            Utils.AddU0(dSampleRate, ref alWaves, ref alWaveNames, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
            dTotalTime += 2;

            double dAttn = 0.055; // Convert.ToDouble(nudAttn.Value) / 100;
            double dVpp = (dUa - dUDrop) * dAttn;
            m_sgIf.Write("OUTP:LOAD INF\r");
            m_sgIf.SetSequence("myseq", dSampleRate, alWaves, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);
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

            //m_wf.SetProgressMax(Convert.ToInt32(dTotalTime));
            timer1.Interval = Convert.ToInt32(dTotalTime * 1000);
            timer1.Start();
            //backgroundWorker1.RunWorkerAsync();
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
            m_sgIf.PowerOff();
            timer1.Stop();
            //if (backgroundWorker1.IsBusy)
            //    backgroundWorker1.CancelAsync();
            //m_wf.ResetProgressBar();

            iCurWaveIdx++;
            if (iCurWaveIdx >= 7)
            {
                iCurTestCycle++;
                if (iCurTestCycle >= Convert.ToInt32(nudTestCycles.Value))
                {
                    //m_wf.Finished(false);
                    return;
                }
                iCurWaveIdx = 0;
            }

            timer2.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();

            StartWave();
        }

        public void Stop()
        {
            timer1.Stop();
            m_sgIf.PowerOff();
            //if (backgroundWorker1.IsBusy)
            //    backgroundWorker1.CancelAsync();
            //m_wf.Finished(true);
        }

        private void combUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combUA.Text == "5")
            {
                //combUA.Text = "5";
                combUdrop.Items.Clear();
                combUdrop.Items.Add("0");
                combUdrop.Items.Add("4.5");
            }
            else if (combUA.Text == "13.5")
            {
                combUA.Text = "13.5";
                combUdrop.Items.Clear();
                combUdrop.Items.Add("0");
                combUdrop.Items.Add("5");
            }
        }
    }
}