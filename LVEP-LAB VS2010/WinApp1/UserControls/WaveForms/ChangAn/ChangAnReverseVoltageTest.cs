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
    public partial class ChangAnReverseVoltageTest : UserControl
    {
        bool isLongTime;
        public ChangAnReverseVoltageTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel == "LongTime")
            {
                rbLongTime.Checked = true;
                pictureBox1.Image = LFILAB.Properties.Resources.ChangAn_Reverse_Long;
                label11.Text = "供电控制里先Power Off通道一";
                isLongTime = true;
            }
            else if (strTestLevel == "ShortTime_Par1")
            {
                rbShortTime_1.Checked = true;
                pictureBox1.Image = LFILAB.Properties.Resources.ChangAn_Reverse_Short1;
                label11.Text = "供电控制里先Power On通道一";
                isLongTime = false;
            }
            else if (strTestLevel == "ShortTime_Par2")
            {
                rbShortTime_2.Checked = true;
                pictureBox1.Image = LFILAB.Properties.Resources.ChangAn_Reverse_Short2;
                label11.Text = "供电控制里先Power On通道一";
                isLongTime = false;
            }
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private SimpleTable GetWaveData()
        {
            SimpleTable stbl = new SimpleTable(2);

            if (rbLongTime.Checked)
            {
                double dTime = 0;
                double dStartV = 0;
                double dEndV = 0;
                double dTd = Convert.ToDouble(nudTd_LT.Value);
                double dAttn = Convert.ToDouble(nudAttn_LT.Value) / 100;
                //stbl.AddRow(dTime, dStartV);
                //dTime += Convert.ToDouble(nudStartTime.Value);

                //stbl.AddRow(dTime, dStartV);

                double dInitV = Convert.ToDouble(nudInitVoltage_LT.Value);
                double dDeltaV = Convert.ToDouble(nudDeltaV_LT.Value);
                int num = Math.Abs(Convert.ToInt32(dInitV / dDeltaV));
                for (int i = 0; i < num; i++)
                {
                    stbl.AddRow(dTime, dInitV + dDeltaV * i);
                    dTime += dTd;
                    stbl.AddRow(dTime, dInitV + dDeltaV * i);
                    stbl.AddRow(dTime, dStartV);
                    dTime += dTd;
                    stbl.AddRow(dTime, dStartV);
                }

                //stbl.AddRow(dTime, dEndV);
                //dTime += Convert.ToDouble(nudEndTime.Value);
                //stbl.AddRow(dTime, dEndV);
            }
            else if (rbShortTime_1.Checked)
            {
                double dTime = 0;
                double dAttn = Convert.ToDouble(nudAttn_ST1.Value) / 100;
                double dInitV = Convert.ToDouble(nudInitVoltage_ST1.Value);
                double dReverseV = Convert.ToDouble(nudReverseVoltage_ST1.Value);
                double dStartV = dInitV;
                double dEndV = dInitV;
                double dT1 = Convert.ToDouble(nudT1_ST1.Value);

                //stbl.AddRow(dTime, dStartV);
                //dTime += Convert.ToDouble(nudStartTime.Value);
                //stbl.AddRow(dTime, dStartV);
                for (int i = 0; i < dTdArr_1.Length; i++)
                {
                    stbl.AddRow(dTime, dReverseV);
                    dTime += dTdArr_1[i] / 1000;
                    stbl.AddRow(dTime, dReverseV);
                    stbl.AddRow(dTime, dInitV);
                    dTime += dT1;
                    stbl.AddRow(dTime, dInitV);
                }

                //stbl.AddRow(dTime, dEndV);
                //dTime += Convert.ToDouble(nudEndTime.Value);
                //stbl.AddRow(dTime, dEndV);
            }
            else if (rbShortTime_2.Checked)
            {
                double dTime = 0;
                double dAttn = Convert.ToDouble(nudAttn_ST2.Value) / 100;
                double dInitV = Convert.ToDouble(nudInitVoltage_ST2.Value) * dAttn;
                double dReverseV = Convert.ToDouble(cbxReverseVoltage_ST2.Text) * dAttn;
                double dStartV = dInitV;
                double dEndV = dInitV;
                double dT1 = Convert.ToDouble(nudT1_ST2.Value);

                //stbl.AddRow(dTime, dStartV);
                //dTime += Convert.ToDouble(nudStartTime.Value);
                //stbl.AddRow(dTime, dStartV);
                for (int i = 0; i < dTdArr_2.Length; i++)
                {
                    stbl.AddRow(dTime, dReverseV);
                    dTime += dTdArr_2[i] / 1000;
                    stbl.AddRow(dTime, dReverseV);
                    stbl.AddRow(dTime, dInitV);
                    dTime += dT1;
                    stbl.AddRow(dTime, dInitV);
                }

                //stbl.AddRow(dTime, dEndV);
                //dTime += Convert.ToDouble(nudEndTime.Value);
                //stbl.AddRow(dTime, dEndV);
            }

            return stbl;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("LONGTIMEENABLE");
            xe2.InnerText = rbLongTime.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INITV_LT");
            xe2.InnerText = nudInitVoltage_LT.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("DELTAV");
            xe2.InnerText = nudDeltaV_LT.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TD_LT");
            xe2.InnerText = nudTd_LT.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN_LT");
            xe2.InnerText = nudAttn_LT.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SHORTTIME_1_ENABLE");
            xe2.InnerText = rbShortTime_1.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INITV_ST1");
            xe2.InnerText = nudInitVoltage_ST1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("REVERSEV_ST1");
            xe2.InnerText = nudReverseVoltage_ST1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T1_ST1");
            xe2.InnerText = nudT1_ST1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN_ST1");
            xe2.InnerText = nudAttn_ST1.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SHORTTIME_2_ENABLE");
            xe2.InnerText = rbShortTime_2.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("INITV_ST2");
            xe2.InnerText = nudInitVoltage_ST2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("REVERSEV_ST2");
            xe2.InnerText = cbxReverseVoltage_ST2.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T1_ST2");
            xe2.InnerText = nudT1_ST2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN_ST2");
            xe2.InnerText = nudAttn_ST2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("EUTV");
            xe2.InnerText = nudEUTVoltage.Value.ToString();
            xe1.AppendChild(xe2);


            //xe2 = xmlDoc.CreateElement("STARTTIME");
            //xe2.InnerText = nudStartTime.Value.ToString();
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("ENDTIME");
            //xe2.InnerText = nudEndTime.Value.ToString();
            //xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "LONGTIMEENABLE")
                {
                    rbLongTime.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "INITV_LT")
                {
                    nudInitVoltage_LT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "DELTAV")
                {
                    nudDeltaV_LT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TD_LT")
                {
                    nudTd_LT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN_LT")
                {
                    nudAttn_LT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "SHORTTIME_1_ENABLE")
                {
                    rbShortTime_1.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "INITV_ST1")
                {
                    nudT1_ST1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "REVERSEV_ST1")
                {
                    nudReverseVoltage_ST1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T1_ST1")
                {
                    nudT1_ST1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN_ST1")
                {
                    nudAttn_ST1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "SHORTTIME_2_ENABLE")
                {
                    rbShortTime_2.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "INITV_ST2")
                {
                    nudInitVoltage_ST2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "REVERSEV_ST2")
                {
                    cbxReverseVoltage_ST2.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "T1_ST2")
                {
                    nudT1_ST2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN_ST2")
                {
                    nudAttn_ST2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "EUTV")
                {
                    nudEUTVoltage.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                //if (xe_1.Name == "STARTTIME")
                //{
                //    nudStartTime.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                //if (xe_1.Name == "ENDTIME")
                //{
                //    nudEndTime.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
            }
        }

        double[] dTdArr_1 = new double[] { 0.1, 0.5, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15, 20, 25, 30, 60 };
        double[] dTdArr_2 = new double[] { 0.5, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15, 20, 25, 30, 60 };

        public double GetTotalTime()
        {
            if (rbLongTime.Checked)
            {
                double dTime = Convert.ToDouble(nudInitVoltage_LT.Value / nudDeltaV_LT.Value * 2M * nudTd_LT.Value);
                dTime = Math.Abs(dTime);
                dTime += 4;
                //dTime += Convert.ToDouble(nudStartTime.Value);
                //dTime += Convert.ToDouble(nudEndTime.Value);
                return dTime;
            }
            else if (rbShortTime_1.Checked)
            {
                double dTime = 0;
                double dT1 = Convert.ToDouble(nudT1_ST1.Value);
                for (int i = 0; i < dTdArr_1.Length; i++)
                {
                    dTime += (dT1 + dTdArr_1[i] / 1000);
                }
                dTime += 4;
                //dTime += Convert.ToDouble(nudStartTime.Value);
                //dTime += Convert.ToDouble(nudEndTime.Value);
                return dTime;
            }
            else if (rbShortTime_2.Checked)
            {
                double dTime = 0;
                double dT2 = Convert.ToDouble(nudT1_ST2.Value);
                for (int i = 0; i < dTdArr_2.Length; i++)
                {
                    dTime += (dT2 + dTdArr_2[i] / 1000);
                }
                dTime += 4;
                //dTime += Convert.ToDouble(nudStartTime.Value);
                //dTime += Convert.ToDouble(nudEndTime.Value);
                return dTime;
            }
            else
                return 0;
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
            if (rbLongTime.Checked)
                dSampleRate = 10000;
            else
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
            if (rbLongTime.Checked)
                StartLongTime();
            else if (rbShortTime_1.Checked)
                StartShortTimePar1();
            else if (rbShortTime_2.Checked)
                StartShortTime_2();

            //dTotalTime = GetTotalTime();

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            if (!isLongTime)
                Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
            Utils.AddU0(dSampleRate, ref alWaves, ref alWaveNames, 
                        ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);

            dOutputVpp = Utils.GetWaveOutputVpp(alWaves);
            dAmpFactor = ps.GetAmpFactor();
        }
        private void StartLongTime()
        {
            dSampleRate = 10000;
            double dSampleTime = 1 / dSampleRate;

            double dStartV = 0;
            double dEndV = 0;
            double dInitV = Convert.ToDouble(nudInitVoltage_LT.Value);
            double dDeleaV = Convert.ToDouble(nudDeltaV_LT.Value);
            double dTd = Convert.ToDouble(nudTd_LT.Value);
            //double dStartTime = Convert.ToDouble( nudStartTime.Value );
            //double dEndTime = Convert.ToDouble( nudEndTime.Value );


            int iSampleNum = Convert.ToInt32(dSampleRate);
            //ArrayList alData = new ArrayList();
            //for (int i = 0; i < iSampleNum; i++)
            //{
            //    alData.Add(dStartV);
            //}
            //alWaves.Add((ArrayList)alData.Clone());
            //alWaveNames.Add("start");
            //alPlayWaveNames.Add( "start" );
            //alPlayWaveRepeatTimes.Add( Convert.ToInt32( dStartTime ));
            //alPlayWaveMarkPoints.Add( 10 );

            ArrayList alData = new ArrayList();
            for (int i = 0; i < iSampleNum; i++)
            {
                alData.Add(0.0);
            }
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("high");

            alPlayWaveNames.Add("high");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2));
            alPlayWaveMarkPoints.Add(10);

            int cycles = Math.Abs(Convert.ToInt32(dInitV / dDeleaV));
            for (int i = 0; i < cycles; i++)
            {
                alData = new ArrayList();
                for (int j = 0; j < iSampleNum; j++)
                {
                    alData.Add(dInitV + dDeleaV * i);
                }
                alWaves.Add((ArrayList)alData.Clone());
                alWaveNames.Add("low" + i);
                alPlayWaveNames.Add("low" + i);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTd));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("high");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTd));
                alPlayWaveMarkPoints.Add(10);
            }

            //alData = new ArrayList();
            //for (int i = 0; i < iSampleNum; i++)
            //{
            //    alData.Add(dEndV);
            //}
            //alWaves.Add((ArrayList)alData.Clone());
            //alWaveNames.Add("end");

            //alPlayWaveNames.Add("end");
            //alPlayWaveRepeatTimes.Add(Convert.ToInt32(dEndTime));
            //alPlayWaveMarkPoints.Add(10);
 
        }

        private void StartShortTimePar1()
        {
            StartShortTime(Convert.ToDouble(nudInitVoltage_ST1.Value),
                              Convert.ToDouble(nudReverseVoltage_ST1.Value),
                              Convert.ToDouble(nudT1_ST1.Value),
                              Convert.ToDouble(nudAttn_ST1.Value) / 100);
        }

        private void StartShortTime_2()
        {
            StartShortTime(Convert.ToDouble(nudInitVoltage_ST2.Value),
                             Convert.ToDouble(cbxReverseVoltage_ST2.Text),
                             Convert.ToDouble(nudT1_ST2.Value),
                             Convert.ToDouble(nudAttn_ST2.Value) / 100);
        }

        private void StartShortTime(double dInitV, double dReverseV, double dT1, double dAttn)
        {
            dSampleRate = 1000000;
            double dSampleTime = 1.0 / dSampleRate;
            double dT = 0.05 / 1000;

            double dStartV = dInitV;
            double dEndV = dInitV;
            //double dStartTime = Convert.ToDouble(nudStartTime.Value);
            //double dEndTime = Convert.ToDouble(nudEndTime.Value);

            int iSampleNum = Convert.ToInt32(dT / dSampleTime);
            //ArrayList alData = Utils.GetRamp(dStartV, dStartV, iSampleNum);
            //alWaves.Add((ArrayList)alData.Clone());
            //alWaveNames.Add("start");

            ArrayList alData = Utils.GetRamp(dInitV, dInitV, iSampleNum);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("high");

            alData = Utils.GetRamp(dReverseV, dReverseV, iSampleNum);
            alWaves.Add((ArrayList)alData.Clone());
            alWaveNames.Add("reverse");

            alPlayWaveNames.Add("high");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            alPlayWaveMarkPoints.Add(10);

            //alData = Utils.GetRamp(dEndV, dEndV, iSampleNum);
            //alWaves.Add((ArrayList)alData.Clone());
            //alWaveNames.Add("end");

            //alPlayWaveNames.Add("start");
            //alPlayWaveRepeatTimes.Add(Convert.ToInt32(dStartTime / dT));
            //alPlayWaveMarkPoints.Add(10);
            double[] dTdArr;
            if (rbShortTime_1.Checked)
                dTdArr = dTdArr_1;
            else
                dTdArr = dTdArr_2;
            for (int i = 0; i < dTdArr.Length; i++)
            {
                alPlayWaveNames.Add("reverse");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTdArr[i] / 1000.0 / dT));
                //alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("high");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT1 / dT));
                alPlayWaveMarkPoints.Add(10);
            }
      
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