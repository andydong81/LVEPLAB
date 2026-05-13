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
    public partial class PsaEQTE03Test : UserControl
    {
        public PsaEQTE03Test(string strTestLevel, MainForm mf, TreeView tv)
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
            double dtime = 0;
            double dtime1 = 0;
            double dtime2 = 0;
            for (int i = 0; i < Convert.ToInt32((dNormV - (dResetV + (dResetV * 0.05))) / dStepV); i++)
            {
                stbl.AddRow(i * (dTd + dTi), dNormV);
                stbl.AddRow(dTi + i * (dTd + dTi), dNormV);
                stbl.AddRow(dTi + i * (dTd + dTi), dNormV - (i + 1) * dStepV);
                stbl.AddRow((dTd + dTi) + i * (dTd + dTi), dNormV - (i + 1) * dStepV);
                dtime = (dTd + dTi) + i * (dTd + dTi);
            }
            for (int j = 0; j < 100; j++)
            {
                stbl.AddRow(dtime + j * (dTd + dTi), dNormV);
                stbl.AddRow(dtime + dTi + j * (dTd + dTi), dNormV);
                stbl.AddRow(dtime + dTi + j * (dTd + dTi), (dResetV + (dResetV * 0.05)) - (j + 1) * 0.0056);
                stbl.AddRow(dtime + (dTd + dTi) + j * (dTd + dTi), (dResetV + (dResetV * 0.05)) - (j + 1) * 0.0056);
                dtime1 = dtime + (dTd + dTi) + j * (dTd + dTi);
            }

            double dnum = Math.Floor((dResetV - (dResetV * 0.05)) / dStepV);
            int num = Convert.ToInt32(dnum);
            for (int k = 0; k < num - 1; k++)
            {
                stbl.AddRow(dtime1 + k * (dTd + dTi), dNormV);
                stbl.AddRow(dtime1 + dTi + k * (dTd + dTi), dNormV);
                stbl.AddRow(dtime1 + dTi + k * (dTd + dTi), (dResetV - (dResetV * 0.05)) - (k + 1) * dStepV);
                stbl.AddRow(dtime1 + (dTd + dTi) + k * (dTd + dTi), (dResetV - (dResetV * 0.05)) - (k + 1) * dStepV);
                dtime2 = dtime1 + (dTd + dTi) + k * (dTd + dTi);
            }
            // dTotalTime = dtime;
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }
        double dNormV = 0;
        double dTotalTime = 0;
        //double dPowerSupply = 0;
        int dTestCylces = 0;
        double dTd = 0;
        double dTi = 0;
        double dTfall = 0;
        double dTrise = 0;
        double dResetV = 0;
        double dStepV = 0;
        double dAtten = 0;
        private void InitParms()
        {
            dNormV = Convert.ToDouble(nudNormV.Value);
            dPowerSupply = Convert.ToDouble(nudPowerSupply.Value);
            dTestCylces = Convert.ToInt32(nudTestCycles.Value);
            dTd = Convert.ToDouble(nudTd.Value);
            dTi = Convert.ToDouble(nudTi.Value);
            //dTfall = Convert.ToDouble(nudTfall.Value) / 1000;
            //dTrise = Convert.ToDouble(nudTrise.Value) / 1000;
            dResetV = Convert.ToDouble(nudResetV.Value);
            dStepV = Convert.ToDouble(nudStepV.Value);
            dAtten = Convert.ToDouble(nudAtten.Value) / 100.0;
            dTotalTime = GetTotalTime();
            dSampleRate = 1000;
            dSampleTime = 1.0 / dSampleRate;
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            //xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            //xe2.InnerText = nudPowerSupply.Value.ToString();
            //xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = nudPowerSupply.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("NORMV");
            xe2.InnerText = nudNormV.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TI");
            xe2.InnerText = nudTi.Value.ToString();
            xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("TFALL");
            //xe2.InnerText = nudTfall.Value.ToString();
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("TRISE");
            //xe2.InnerText = nudTrise.Value.ToString();
            //xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("RESETV");
            xe2.InnerText = nudResetV.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("STEPV");
            xe2.InnerText = nudStepV.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTEN");
            xe2.InnerText = nudAtten.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                //if (xe_1.Name == "POWERSUPPLY")
                //{
                //    nudPowerSupply.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                if (xe_1.Name == "POWERSUPPLY")
                {
                    nudPowerSupply.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "NORMV")
                {
                    nudNormV.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TD")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TI")
                {
                    nudTi.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                //if (xe_1.Name == "TFALL")
                //{
                //    nudTfall.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                //if (xe_1.Name == "TRISE")
                //{
                //    nudTrise.Value = Convert.ToDecimal(xe_1.InnerText);
                //    continue;
                //}
                if (xe_1.Name == "RESETV")
                {
                    nudResetV.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "STEPV")
                {
                    nudStepV.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTEN")
                {
                    nudAtten.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            //double dt=dTd +dTi ;
            //double num=(dNormV -(dResetV +(dResetV *0.05)))/dStepV+100+(dResetV -dResetV *0.05)/dStepV ;
            //double dtime = num * dt;

            double dtime = 0;

            dtime = (dTd + dTi) * Convert.ToInt32((dNormV - (dResetV + (dResetV * 0.05))) / dStepV);


            dtime = dtime + (dTd + dTi) * 100;

            //double dnum = Math.Floor((dResetV - (dResetV * 0.05)) / dStepV);
            int num = Convert.ToInt32((dResetV - (dResetV * 0.05)) / dStepV);

            dtime = dtime + (dTd + dTi) * num;


            return dtime + 2;
        }
        public double GetStartTime()
        {

            double dtime = 0;
            dtime = (dTd + dTi) * Convert.ToInt32((dNormV - (dResetV + (dResetV * 0.05))) / dStepV);
            return dtime;

        }
        public double GetEndTime()
        {

            double dtime = 0;
            dtime = (dTd + dTi) * 100;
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
            double dSampleInterval = 1.0 / dSampleRate;
            int inum = Convert.ToInt32(dTi / dSampleInterval);
            ArrayList al = Utils.GetRamp(dNormV, dNormV, inum);
            alWaves.Add(al);
            alWaveNames.Add("normv");

            inum = Convert.ToInt32(dTd / dSampleInterval);

            for (int j = 0; j < Convert.ToInt32((dNormV - (dResetV + (dResetV * 0.05))) / dStepV); j++)
            {

                al = Utils.GetRamp(dNormV - (j + 1) * dStepV, dNormV - (j + 1) * dStepV, inum);
                alWaves.Add(al);
                alWaveNames.Add("low" + j);
            }
            for (int k = 0; k < 100; k++)
            {
                //this.Invoke(
                //    (MethodInvoker)delegate
                //    {
                //        nudDropMark.Value = Convert.ToDecimal(k);
                //    });

                al = Utils.GetRamp((dResetV + (dResetV * 0.05)) - (k + 1) * (dResetV * 0.1 / 100), (dResetV + (dResetV * 0.05)) - (k + 1) * (dResetV * 0.1 / 100), inum);
                alWaves.Add(al);
                alWaveNames.Add("low" + Convert.ToInt32((dNormV - (dResetV + (dResetV * 0.05))) / dStepV + k).ToString());
            }
            double dnum = Math.Floor((dResetV - (dResetV * 0.05)) / dStepV);
            int num = Convert.ToInt32(dnum);
            for (int n = 0; n < num; n++)
            {
                al = Utils.GetRamp((dResetV - (dResetV * 0.05)) - (n + 1) * dStepV, (dResetV - (dResetV * 0.05)) - (n + 1) * dStepV, inum);

                alWaves.Add(al);
                alWaveNames.Add("low" + Convert.ToInt32((dNormV - (dResetV + (dResetV * 0.05))) / dStepV + 100 + n).ToString());
            }

            al = Utils.GetRamp(0, 0, inum);
            alWaves.Add(al);
            alWaveNames.Add("low" + Convert.ToInt32(116 + num).ToString());

            for (int i = 0; i < dTestCylces; i++)
            {
                for (int j = 0; j < (alWaveNames.Count - 1) * 2; j++)
                {
                    if (j % 2 == 0)
                    {
                        alPlayWaveNames.Add("normv");
                        alPlayWaveRepeatTimes.Add(1);
                        alPlayWaveMarkPoints.Add(10);
                    }
                    else
                    {
                        alPlayWaveNames.Add(alWaveNames[(j + 1) / 2].ToString());
                        alPlayWaveRepeatTimes.Add(1);
                        alPlayWaveMarkPoints.Add(10);
                    }
                }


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