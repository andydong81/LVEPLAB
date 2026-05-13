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
    public partial class RenaultIC03Pulse5b5cTest : UserControl
    {
        public RenaultIC03Pulse5b5cTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel.Contains("5b"))
            {
                nudU1.Value = 14M;
                nudU2.Value = 100M;
                nudUss.Value = 21M;
                nudUss.Visible = true;
                //cb_Negative.Checked = true;
                //pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            }
            if (strTestLevel.Contains("5c"))
            {
                nudU1.Value = 14M;
                nudU2.Value = 100M;
                nudUss.Value = 10M;
                nudUss.Visible = true;
                //cb_Negative.Checked = true;
                //pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            }
            //if (strTestLevel.Contains("12V_Suppression_level_1"))
            //{
            //    nudU1.Value = 12M;
            //    nudU2.Value = 90M;
            //    nudUss.Value = 27M;
            //    nudUss.Visible = true;
            //    //cb_Negative.Checked = true;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            //}
            //if (strTestLevel.Contains("12V_Suppression_level_2"))
            //{
            //    nudU1.Value = 12M;
            //    nudU2.Value = 90M;
            //    nudUss.Value = 30M;
            //    nudUss.Visible = true;
            //    //cb_Negative.Checked = true;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            //}
            //if (strTestLevel.Contains("12V_Suppression_level_3"))
            //{
            //    nudU1.Value = 12M;
            //    nudU2.Value = 90M;
            //    nudUss.Value = 32M;
            //    nudUss.Visible = true;
            //    //cb_Negative.Checked = true;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            //}
            //if (strTestLevel.Contains("12V_Suppression_level_4"))
            //{
            //    nudU1.Value = 12M;
            //    nudU2.Value = 90M;
            //    nudUss.Value = 35M;
            //    nudUss.Visible = true;
            //    //cb_Negative.Checked = true;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            //}
            //if (strTestLevel.Contains("12V_NoSuppression"))
            //{
            //    nudU1.Value = 12M;
            //    nudU2.Value = 90M;
            //    nudUss.Value = 90M;
            //    //nudUss.Visible = false;
            //    cb_Negative.Checked = false;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump;
            //}
            //if (strTestLevel.Contains("24V_Suppression"))
            //{
            //    nudU1.Value = 24M;
            //    nudU2.Value = 180M;
            //    nudUss.Value = 58M;
            //    //cb_Negative.Checked = true;
            //    nudUss.Visible = true;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump_Suppression;
            //}
            //if (strTestLevel.Contains("24V_NoSuppression"))
            //{
            //    nudU1.Value = 24M;
            //    nudU2.Value = 180M;
            //    nudUss.Visible = false;
            //    //cb_Negative.Checked = false;
            //    pictureBox1.Image = LFILAB.Properties.Resources.LoadDump;
            //}
        }

        //public SimpleTable GetWaveData()
        //{
        //    InitParms();
        //    BuildWave();
        //    SimpleTable stbl = new SimpleTable(2);
        //    double time = 0;
        //    double varlue;
        //    int j, k;
        //    for (int i = 0; i < iTestCycles; i++)
        //    {
        //        ArrayList al = (ArrayList)alWaves[0];
        //        for (j = 0; j < al.Count; j++)
        //        {
        //            time += dSampleTime;
        //            varlue = (double)al[j] + dPowerSupply;
        //            stbl.AddRow(time, varlue);
        //        }

        //        al = (ArrayList)alWaves[1];
        //        for (k = 0; k < Convert.ToInt32(d_t1 / dT) /100; k++)
        //        {
        //            for (j = 0; j < al.Count; j++)
        //            {
        //                time += dSampleTime * 100;
        //                varlue = (double)al[j] + dPowerSupply;
        //                stbl.AddRow(time, varlue);
        //            }
        //        }
                

        //        al = (ArrayList)alWaves[2];
        //        for (j = 0; j < al.Count; j++)
        //        {
        //            time += dSampleTime;
        //            varlue = (double)al[j] + dPowerSupply;
        //            stbl.AddRow(time, varlue);
        //        }

        //        al = (ArrayList)alWaves[3];
        //        for (k = 0; k < Convert.ToInt32(d_t2 / dT); k++)
        //        {
        //            for (j = 0; j < al.Count; j++)
        //            {
        //                time += dSampleTime;
        //                varlue = (double)al[j] + dPowerSupply;
        //                stbl.AddRow(time, varlue);
        //            }
        //        }
        //    }
        //    return stbl;
        //}
        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;
        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            double dAlphaStart = 0.001;
            double dAlphaStep = 0.0001;
            double dXStart = 0.01;
            double dXStep = 0.0002;

            double dAlpha1 = dAlphaStart;
            double dX = 0.0;
            double dX1 = dXStart;
            double dFmax = 0.0;
            double dTr = Convert.ToDouble(nud_tr.Value.ToString());
            double dTd = Convert.ToDouble(nud_t1.Value.ToString());
            double dFactor = 1;

            if (dTd / dTr <= 5)
                dFactor = 2;
            if (dTd / dTr > 5 && dTd / dTr <= 100)
                dFactor = 1;
            if (dTd / dTr > 100 && dTd / dTr <= 300)
                dFactor = 0.5;
            if (dTd / dTr > 300 && dTd / dTr <= 600)
                dFactor = 0.25;
            if (dTd / dTr > 600 && dTd / dTr <= 8000)
                dFactor = 0.125;
            if (dTd / dTr > 8000 && dTd / dTr <= 12000)
                dFactor = 0.065;

            dTd *= dFactor;

            double dErr = 1000;
            for (int i = 0; i < 1000; i++)
            {
                dAlpha1 = dAlphaStart;
                for (int j = 0; j < 1000; j++)
                {
                    double dFmax1 = Math.Pow(dX1, dX1 / (1.0 - dX1)) - Math.Pow(dX1, 1.0 / (1.0 - dX1));
                    double dYr = Math.Exp(-dAlpha1 * dTr) - Math.Exp(-dAlpha1 / dX1 * dTr);
                    double dYd = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX1 * dTd);

                    double dErr1 = Math.Abs(dYr - dFmax1 * 0.9) + Math.Abs(dYd - dFmax1 * 0.1);
                    if (dErr1 < dErr)
                    {
                        dAlpha = dAlpha1;
                        dX = dX1;
                        dFmax = dFmax1;
                        dErr = dErr1;
                    }

                    dAlpha1 += dAlphaStep;
                }
                dX1 += dXStep;
            }

            dAlpha *= dFactor;

            //dAlpha = 0.01;
            //double dX = 0.1;

            //double dFmax = 0.0;
            //for (int i = 0; i < 100; i++)
            //{
            //    dFmax = Math.Pow(dX, dX / (1.0 - dX)) - Math.Pow(dX, 1.0 / (1.0 - dX));
            //    double dBeta1 = dAlpha / dX;
            //    double dAlpha1 = -1.0/dTr * Math.Log( Math.E, 0.9*dFmax + Math.Exp(-dBeta1 * dTr ) );
            //    double dX1 = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX * dTd) - 0.1 * dFmax + dX;
            //    dAlpha = dAlpha1;
            //    dX = (dX1 < 0) ? 0.1 : dX1;
            //}

            //MessageBox.Show("dAlpha=" + dAlpha.ToString("##0.000000") + ";" + "dX=" + dX.ToString("##0.000000"));

            dBeta = dAlpha / dX;
            double dAttn = 1;// Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUs = Convert.ToDouble(nudU2.Value);
            double dUA = Convert.ToDouble(nudU1.Value);
            double dUsStar = Convert.ToDouble(nudUss.Value) + dUA; //(nudUsStar.Value);
            dK = (dUs - dUA) / dFmax;

            double dPeriod = Convert.ToDouble(nud_t2.Value * 1000);
            int iPoints = 10001;
            double dStep = dPeriod / iPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");
            while (true)
            {
                double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                dY += dUA;
                if (dY > dUsStar)
                    dY = dUsStar;
                stbl.AddRow(dT, dY);
                dT += dStep;
                if (dT > dPeriod)
                    break;
                if (stbl.RowCount >= 65535)
                {
                    stbl.SetTag(0, "ERR");
                    break;
                }
            }

            if (cb_Negative.Checked)
            {
                for (int i = 0; i < stbl.RowCount; i++)
                {
                    double level = Convert.ToDouble(stbl.GetValue(i, 1));
                    stbl.SetValue(i, 1, -level);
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
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nud_t1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t2");
            xe2.InnerText = nud_t2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nud_tr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nudUss.Value.ToString();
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
                if (xe_1.Name == "t2")
                {
                    nud_t2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "tr")
                {
                    nud_tr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nudUss.Value = Convert.ToDecimal(xe_1.InnerText);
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

            return (d_tr + d_t1 + d_t2 + d_tf) * iTestCycles + 4;
        }

        double dU1, dU2, d_t1, d_t2, d_tr, d_tf;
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
            d_t1 = Convert.ToDouble(nud_t1.Value)/1000;
            d_t2 = Convert.ToDouble(nud_t2.Value);
            d_tr = Convert.ToDouble(nud_tr.Value) / 1000;
            d_tf = Convert.ToDouble(nudUss.Value) / 1000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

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
            SimpleTable stbl = GetWaveData();
            if (stbl.GetTag(0) != "")
            {
                return;
            }
            ArrayList alData_exp = new ArrayList();
            for (int i = 0; i < stbl.RowCount; i++)
            {
                alData_exp.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
            }
            alWaveNames.Add("myexp");
            alWaves.Add(alData_exp);

            double dTime = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0)) / 1000;
            dSampleRate = 1.0 / (dTime / stbl.RowCount);
            int points = 1000;
            double dUa = Convert.ToDouble(nudU1.Value);
            ArrayList alData_int = Utils.GetRamp(dUa, dUa, points);
            double dT = 1.0 / dSampleRate * points;
            alWaveNames.Add("myint");
            alWaves.Add(alData_int);


            points = 1000;
            ArrayList al = Utils.GetRamp(dU1, dU1, points);
            alWaves.Add(al);
            alWaveNames.Add("u1");

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();

            int iPoints = Convert.ToInt32(0.1 * dSampleRate);
            al = Utils.GetRamp(dPowerSupply, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("p_u1");

            iPoints = Convert.ToInt32(0.1 * dSampleRate);
            al = Utils.GetRamp(dU1, dPowerSupply, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1_p");

            alPlayWaveNames.Add("p_u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(1));

            alPlayWaveNames.Add("u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(3));
            for (int i = 0; i < iTestCycles; i++)
            {
                alPlayWaveNames.Add("myexp");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                double dInterval = Convert.ToDouble(0.01) / 1000;
                int repeat = Convert.ToInt32(dInterval / dT);
                if (repeat > 0)
                {
                    alPlayWaveNames.Add("myint");
                    alPlayWaveRepeatTimes.Add(repeat);
                    alPlayWaveMarkPoints.Add(10);
                }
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

        public void SetCommonParms(RenaultCommonParmsForm bbf)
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