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
    public partial class ISO7637Pulse2bTest : UserControl
    {
        public ISO7637Pulse2bTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel == Const.ISO7637_2.Pulse_2B.str12V)
            {
                nudUA.Value = 13.5M;
                // nudUS.Value = 10M;
            }
            else if (strTestLevel == Const.ISO7637_2.Pulse_2B.str24V)
            {
                nudUA.Value = 27M;
                //nudUS.Value = 20M;
            }
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetExp2bData();
            waveChart1.ClearLine();
            waveChart1.Refresh();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }
        // dSampleTime = 0.0001;s 0.1ms
        private SimpleTable GetPulse2bData()
        {
            SimpleTable stbl_1 = new SimpleTable(2);
            int iNum = Convert.ToInt32(Convert.ToDouble(nudt12.Value) / 0.8 / dSampleTime / 1000);
            double dT = 0;
            double dUA = Convert.ToDouble(nudUA.Value);
            for (int i = 0; i < iNum; i++)
            {
                stbl_1.AddRow(dT, dUA * (1.0 - Convert.ToDouble(i) / Convert.ToDouble(iNum)));
                dT += (dSampleTime * 1000);//ms
            }
            SimpleTable stbl_2 = new SimpleTable(2);
            iNum = Convert.ToInt32(Convert.ToDouble(nudt6.Value) / dSampleTime / 1000);
            dT = 0;
            for (int i = 0; i < iNum; i++)
            {
                stbl_2.AddRow(dT, 0.0);
                dT += (dSampleTime * 1000);
            }
            //SimpleTable stbl_3 = GetExpData();
            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                stbl.AddRow(stbl_1.GetValue(i, 0), stbl_1.GetValue(i, 1));
            }
            double dT1 = dSampleTime * stbl_1.RowCount * 1000;
            for (int i = 0; i < stbl_2.RowCount; i++)
            {
                dT = Convert.ToDouble(stbl_2.GetValue(i, 0));
                stbl.AddRow(dT + dT1, stbl_2.GetValue(i, 1));
            }
            dT1 += (dSampleTime * stbl_2.RowCount * 1000);
            //for (int i = 0; i < stbl_3.RowCount; i++)
            //{
            //    dT = Convert.ToDouble(stbl_3.GetValue(i, 0));
            //    stbl.AddRow(dT + dT1, stbl_3.GetValue(i, 1));
            //}
            return stbl;
        }
        //dSampleTime = 0.0001;
        public SimpleTable GetExp2bData() // 时间单位为ms
        {
            SimpleTable stbl = new SimpleTable(2);
            //double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            double dUA = Convert.ToDouble(nudUA.Value);
            double dUS = Convert.ToDouble(nudUS.Value);
            double dTr = Convert.ToDouble(cbxtr.Text.ToString());
            double dTd = Convert.ToDouble(cbxTd.Text.ToString());

            double dT = 0;  //us

            int iNum = Convert.ToInt32((Convert.ToDouble(nudt12.Value)) / (dSampleTime * 1000));

            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, dUA * (1.0 - Convert.ToDouble(i) / Convert.ToDouble(iNum)));
                dT += (dSampleTime * 1000);//ms
            }
            iNum = Convert.ToInt32(Convert.ToDouble(nudt6.Value) / (dSampleTime * 1000));

            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, 0.0);
                dT += (dSampleTime * 1000);
            }
            iNum = Convert.ToInt32((Convert.ToDouble(cbxtr.Text.ToString())) / (dSampleTime * 1000));

            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(dT, dUS * (Convert.ToDouble(i) / Convert.ToDouble(iNum)));
                dT += (dSampleTime * 1000);
            }



            iNum = Convert.ToInt32((Convert.ToDouble(cbxTd.Text.ToString()) * 2) / (dSampleTime * 1000.0));


            //  dTd = 50;//us

            double alpha = -Math.Log(0.1, Math.E) / dTd;
            for (int i = 0; i < iNum; i++)
            {
                double temp = dSampleTime * 1000 * i;
                stbl.AddRow(dT, (dUS) * Math.Exp(-alpha * temp));
                dT += dSampleTime * 1000;
            }

            return stbl;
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



            xe2 = xmlDoc.CreateElement("T12");
            xe2.InnerText = nudt12.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T6");
            xe2.InnerText = nudt6.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTEN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = cbxtr.Text.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = cbxTd.Text.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("PERF");
            //performanceConfig1.AddPerformance(xmlDoc, xe2);
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("CapturePic");
            //xe2.InnerText = captureCheckBox.Checked.ToString();
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("OSC");
            //xe2.InnerText = tbOsc_V.Text;
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("TIMESCALE");
            //xe2.InnerText = nudTImeScale.Value.ToString();
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("TRIGGERLEVEL");
            //xe2.InnerText = nudTriggerLevel.Value.ToString();
            //xe1.AppendChild(xe2);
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

                if (xe_1.Name == "T12")
                {
                    nudt12.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTEN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "INTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T6")
                {
                    nudt6.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TR")
                {
                    cbxtr.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TD")
                {
                    cbxTd.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "CYCLES")
                {
                    nudCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                //if (xe_1.Name == "PERF")
                //{
                //    performanceConfig1.LoadPerformance(xe_1.ChildNodes);
                //    continue;
                //}
                //if (xe_1.Name == "CapturePic")
                //{
                //    captureCheckBox.Checked = Convert.ToBoolean(xe_1.InnerText);
                //    continue;
                //}
                //if (xe_1.Name == "OSC")
                //{
                //    tbOsc_V.Text = xe_1.InnerText;
                //    continue;
                //}
                //if (xe_1.Name == "TIMESCALE")
                //{
                //    nudTImeScale.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                //if (xe_1.Name == "TRIGGERLEVEL")
                //{
                //    nudTriggerLevel.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
            }
        }

        public double GetTotalTime()
        {
            double dT = 0;
            dT = Convert.ToDouble(nudt12.Value) / 1000.0
                    + Convert.ToDouble(nudt6.Value) / 1000.0 + Convert.ToDouble(cbxtr.Text.ToString()) / 1000.0
                    + Convert.ToDouble(Convert.ToDouble(cbxTd.Text.ToString()) / 1000.0) * 2;
            dT += Convert.ToInt32(nudInterval.Value);
            dT *= Convert.ToDouble(nudCycles.Value);
            return dT + 2;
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
            SimpleTable stbl_1 = GetExp2bData();
            ArrayList alData = new ArrayList();
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                double dLevel = Convert.ToDouble(stbl_1.GetValue(i, 1));
                alData.Add(dLevel);
            }
            alWaveNames.Add("mydata");
            alWaves.Add(alData);

            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            //ArrayList alData_PowerOn = new ArrayList();
            //int iNum = Convert.ToInt32(1.0 / dSampleTime);
            double dPowerLevel = Convert.ToDouble(nudUA.Value);
            //for (int i = 0; i < iNum; i++)
            //{
            //    alData_PowerOn.Add(dPowerLevel);
            //}
            //alWaveNames.Add("poweron");
            //alWaveData.Add(alData_PowerOn);

            //ArrayList alData_PowerOff = (ArrayList)alData_PowerOn.Clone();
            //alWaveNames.Add("poweroff");
            //alWaveData.Add(alData_PowerOff);

            alData = new ArrayList();
            double dt = 1;

            int iNum = Convert.ToInt32(dt / (dSampleTime * 1000));
            for (int i = 0; i < iNum; i++)
            {
                alData.Add(dPowerLevel);
            }
            alWaveNames.Add("power");
            alWaves.Add(alData);

            for (int i = 0; i < Convert.ToInt32(nudCycles.Value); i++)
            {
                alPlayWaveNames.Add("power");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudInterval.Value) * 1000 / dt));
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("mydata");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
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

        public void SetCommonParms(BenzCommonParmsForm bbf)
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