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
    public partial class PsaEQTE01TminEFTest : UserControl
    {
        public PsaEQTE01TminEFTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

        }

        public void DrawWave()
        {
            InitParms();
            SimpleTable stbl = new SimpleTable(2);
            //stbl.AddRow(0, dPowerSupply);
            double dt = 0;
            stbl.AddRow(dt, dtoV);
            dt += dToTime;
            stbl.AddRow(dt, dtoV);
            stbl.AddRow(dt, duminv);
            dt += dstandbymodeT;
            stbl.AddRow(dt, duminv);
            dt += doperationT;
            stbl.AddRow(dt, duminv);
            stbl.AddRow(dt, dendv);
            dt += dendT;
            stbl.AddRow(dt, dendv);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }
        double dtoV = 0;
        double dToTime = 0;
        double duminv = 0;
        double dendv = 0;
        double dendT = 0;
        double dstandbymodeT = 0;
        double doperationT = 0;
        double dAtten = 0;
        private void InitParms()
        {
            dtoV = Convert.ToDouble(nud_toVol.Value);
            dToTime = Convert.ToDouble(nud_toTime.Value) * 60;
            duminv = Convert.ToDouble(nud_Umin.Value);
            dendv = Convert.ToDouble(nud_endVol.Value);
            dendT = Convert.ToDouble(nud_endTime.Value) * 60;
            dstandbymodeT = Convert.ToDouble(nud_stbymodeT.Value) * 3600;
            doperationT = Convert.ToDouble(nud_operationT.Value) * 3600;
            //dAtten = Convert.ToDouble(nudAtten.Value) / 100.0;
            dSampleRate = 100;
            dSampleTime = 1.0 / dSampleRate;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;
            xe2 = xmlDoc.CreateElement("UMIN");
            xe2.InnerText = nud_Umin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("BYT");
            xe2.InnerText = nud_stbymodeT.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("OPERT");
            xe2.InnerText = nud_operationT.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TOV");
            xe2.InnerText = nud_toVol.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TOT");
            xe2.InnerText = nud_toTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ENDV");
            xe2.InnerText = nud_endVol.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ENDT");
            xe2.InnerText = nud_endTime.Value.ToString();
            xe1.AppendChild(xe2);

            //xe2 = xmlDoc.CreateElement("ATTEN");
            //xe2.InnerText = nudAtten.Value.ToString();
            //xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UMIN")
                {
                    nud_Umin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "BYT")
                {
                    nud_stbymodeT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "OPERT")
                {
                    nud_operationT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TOV")
                {
                    nud_toVol.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TOT")
                {
                    nud_toTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ENDV")
                {
                    nud_endVol.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ENDT")
                {
                    nud_endTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                //if (xe_1.Name == "ATTEN")
                //{
                //    nudAtten.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
            }
        }

        public double GetTotalTime()
        {
            InitParms();
            double dtime = 0;
            dtime += dToTime;
            dtime += dstandbymodeT;
            dtime += doperationT;
            dtime += dendT;
            return dtime;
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

            double dT = 1;
            //double dSampleRate = 100;

            int iPoints = Convert.ToInt32(dSampleRate * dT);
            double dTotalTime = GetTotalTime();
            ArrayList al = Utils.GetRamp(dtoV, dtoV, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("tov");

            al = Utils.GetRamp(dtoV, duminv, 10);
            alWaves.Add(al);
            alWaveNames.Add("tov_umin");

            al = Utils.GetRamp(duminv, duminv, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("umin");

            al = Utils.GetRamp(duminv, dendv, 10);
            alWaves.Add(al);
            alWaveNames.Add("umin_endv");

            al = Utils.GetRamp(dendv, dendv, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("endv");


            alPlayWaveNames.Add("tov");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dToTime / dT));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("tov_umin");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("umin");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32((dstandbymodeT + doperationT) / dT));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("umin_endv");
            alPlayWaveRepeatTimes.Add(1);
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("endv");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dendT / dT));
            alPlayWaveMarkPoints.Add(10);


            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            //Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}