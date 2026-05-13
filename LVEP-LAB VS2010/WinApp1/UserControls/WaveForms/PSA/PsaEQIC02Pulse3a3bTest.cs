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
    public partial class PsaEQIC02Pulse3a3bTest : UserControl
    {
        public PsaEQIC02Pulse3a3bTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

            if (cbxWaveMode.Text == "pulse 3a")
            {
                nudUS.Value = -200M;
            }
            else
            {
                nudUS.Value = 200M;
            }
            if (cbxCouplingMode.Text == "电源线")
            {
                iCouplingMode = 0;
            }
            else if (cbxCouplingMode.Text == "DCC")
            {
                iCouplingMode = 1;
            }
            else
            {
                iCouplingMode = 2;
            }

            if (strTestLevel == Const.ISO7637_2.Pulse_3.str12V)
            {
                nudUA.Value = 13.5M;
                nudtr.Value = 1M;
                nudtd.Value = 2M;
                nudUS.Value = -200M;
                cbxPS.Text = "12V";
            }
            else if (strTestLevel == Const.ISO7637_2.Pulse_3.str24V)
            {
                nudUA.Value = 27M;
                nudtr.Value = 3M;
                nudtd.Value = 1M;
                nudUS.Value = -200M;
                cbxPS.Text = "24V";
            }


            m_strTestLevel = strTestLevel;

        }
        double dSampleTime = 0.00000002;
        double dSampleRate = 50000000;
        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;
        string m_strTestLevel;
        int iCouplingMode;
        private SimpleTable GetPulseData()
        {
            SimpleTable stbl = new SimpleTable(2);

            double dUA = Convert.ToDouble(nudUA.Value);
            double dUS = Math.Abs(Convert.ToDouble(nudUS.Value));
            double dTr = Convert.ToDouble(nudtr.Value) / 1000000000.0;
            double dTd = Convert.ToDouble(nudtd.Value) / 1000000000.0;
            double dT1 = Convert.ToDouble(nudT1.Value) / 1000000.0;
            double dT4 = Convert.ToDouble(nudT4.Value) / 1000.0;
            double dT5 = Convert.ToDouble(nudT5.Value) / 1000.0;//s

            double dT = 0;  //s

            if (cbxWaveMode.Text == "pulse 3a")//3a
            {
                stbl.AddRow(dT, dUA);
                //dT += 0.01;//ms
                //stbl.AddRow(dT, dUA);

                //dTd = 200;
                double alpha = -Math.Log(0.1, Math.E) / dTd;

                int inum = Convert.ToInt32((dT1 / dSampleTime));

                for (int i = 0; i < inum; i++)
                {
                    double tmp = dSampleTime * i;
                    stbl.AddRow(dT + tmp, dUS * Math.Exp(-alpha * tmp) + dUA);
                }
            }
            else//3b
            {
                stbl.AddRow(dT, dUA);
                //dT += 0.01;
                //stbl.AddRow(dT, dUA);

                //dTd = 200;
                double alpha = -Math.Log(0.1, Math.E) / dTd;
                int inum = Convert.ToInt32(dT1 / (dTd / 80));
                for (int i = 0; i < inum; i++)
                {
                    double tmp = (dTd / 80) * i;
                    stbl.AddRow(dT + tmp, -dUS * Math.Exp(-alpha * tmp) + dUA);
                }
            }
            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);

            stbl = GetPulseData();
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

            xe2 = xmlDoc.CreateElement("F1");
            xe2.InnerText = nudf1.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudtd.Value.ToString();
            xe1.AppendChild(xe2);


            xe2 = xmlDoc.CreateElement("TESTTIME");
            xe2.InnerText = nudTestTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("COUPLINGMODE");
            xe2.InnerText = cbxCouplingMode.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PS");
            xe2.InnerText = cbxPS.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("WAVEMODE");
            xe2.InnerText = cbxWaveMode.Text;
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
                if (xe_1.Name == "F1")
                {
                    nudf1.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "PS")
                {
                    cbxPS.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "WAVEMODE")
                {
                    cbxWaveMode.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "COUPLINGMODE")
                {
                    cbxCouplingMode.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        int iTotalCount = 0;
        public double GetTotalTime()
        {
            //if (m_sgIf.GetMyName() == "NSG5500")
            //{
            //    if (cbxPS.Text == "12V")
            //    {
            //        iTotalCount = 5000;
            //    }
            //    else if (cbxPS.Text == "24V")
            //    {
            //        iTotalCount = 500;
            //    }
            //    return iTotalCount;
            //}
            //else if (m_sgIf.GetMyName() == "Angilent33500B")
            //{
            //    double dT = (Convert.ToDouble(nudTestTime.Value));
            //    return dT + 2;
            //}
            //else
            {
                double dT = (Convert.ToDouble(nudTestTime.Value));
                return dT + 2;
            }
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
            SimpleTable stbl_1 = GetPulseData();
            ArrayList alData = new ArrayList();
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                double dLevel = Convert.ToDouble(stbl_1.GetValue(i, 1));
                alData.Add(dLevel);
            }
            alWaveNames.Add("mydata");
            alWaves.Add(alData);

            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;

            double dPowerLevel = Convert.ToDouble(nudUA.Value);


            alData = new ArrayList();
            double dt1 = 0.001;
            int iNum = Convert.ToInt32(dt1 / dSampleTime);
            for (int i = 0; i < iNum; i++)
            {
                alData.Add(dPowerLevel);
            }
            alWaveNames.Add("power");
            alWaves.Add(alData);


            alPlayWaveNames.Add("mydata");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32((Convert.ToDouble(nudT4.Value) / 1000.0) / Convert.ToDouble(Convert.ToDouble(nudT1.Value) / 1000000.0)));
            alPlayWaveMarkPoints.Add(10);

            alPlayWaveNames.Add("power");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudT5.Value) / 1000.0 / dt1);
            alPlayWaveMarkPoints.Add(10);




            //dTotalTime = GetTotalTime();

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