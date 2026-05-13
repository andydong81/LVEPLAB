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
    public partial class ISO7637Pulse3aTest : UserControl
    {
        public ISO7637Pulse3aTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        private SimpleTable GetPulseData()
        {
            InitParms();
            SimpleTable stbl = new SimpleTable(2);

            double dT = 0;
            stbl.AddRow(dT, 0);
            dT += tr;
            stbl.AddRow(dT, -dUs);

            double alpha = Math.Log(Math.Abs(dUs), Math.E) / td;
            double step = td / 10;
            while (dT < t1)
            {
                stbl.AddRow(dT, -dUs * Math.Exp(-alpha * (dT - tr)));
                dT += step;
            }
            stbl.AddRow(t1, -dUs * Math.Exp(-alpha * (t1 - tr)));

            for (int i = 0; i < stbl.RowCount; i++)
            {
                double level = Convert.ToDouble(stbl.GetValue(i, 1));
                level += dUa;
                stbl.SetValue(i, 1, level);
            }
            return stbl;
        }

        public void DrawWave()
        {
            InitParms();
            SimpleTable stbl = new SimpleTable(2);

            int count = Convert.ToInt32(t4 / t1);
            for (int i = 0; i < count; i++)
            {
                SimpleTable stbl_1 = GetPulseData();
                for (int j = 0; j < stbl_1.RowCount; j++)
                {
                    double dT1 = Convert.ToDouble(stbl_1.GetValue(j, 0));
                    stbl.AddRow(dT1 + t1 * i, Convert.ToDouble(stbl_1.GetValue(j, 1)));
                }
            }

            stbl.AddRow(t5 + t4, dUa);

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

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudtr.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T4");
            xe2.InnerText = nudT4.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T5");
            xe2.InnerText = nudT5.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudtd.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTTIME");
            xe2.InnerText = nudTestTime.Value.ToString();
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
                if (xe_1.Name == "T1")
                {
                    nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T4")
                {
                    nudT4.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T5")
                {
                    nudT5.Value = Convert.ToDecimal(xe_1.InnerText);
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

                if (xe_1.Name == "TESTTIME")
                {
                    nudTestTime.Value = Convert.ToDecimal(xe_1.InnerText);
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
            InitParms();

            return dTotalTime + 2;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        double tr, td, t1, t4, t5;
        double dUa, dUs;
        double dTotalTime;
        public void InitParms()
        {
            tr = Convert.ToDouble(nudtr.Value) / 1000000;
            td = Convert.ToDouble(nudtd.Value) / 1000000;
            t1 = Convert.ToDouble(nudT1.Value) / 1000;
            t4 = Convert.ToDouble(nudT4.Value);
            t5 = Convert.ToDouble(nudT5.Value);
            dTotalTime = Convert.ToDouble(nudTestTime.Value);
            dUa = Convert.ToDouble(nudUA.Value);
            dUs = Convert.ToDouble(nudUS.Value);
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
            alWaveNames.Add("R");
            alWaves.Add("50");
            alWaveNames.Add("LineOn");
            alWaves.Add("1");
            alWaveNames.Add("VoltageFlag");
            alWaves.Add("0");
            alWaveNames.Add("PeakVoltage");
            alWaves.Add(dUs.ToString());
            alWaveNames.Add("t4");
            alWaves.Add(nudT4.Value.ToString());
            alWaveNames.Add("t5");
            alWaves.Add(nudT5.Value.ToString());
            alWaveNames.Add("t1");
            alWaves.Add(nudT1.Value.ToString());
            alWaveNames.Add("TestTime");
            alWaves.Add(dTotalTime.ToString());

            dMaxV = dUs;
            dMinV = -dUs;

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