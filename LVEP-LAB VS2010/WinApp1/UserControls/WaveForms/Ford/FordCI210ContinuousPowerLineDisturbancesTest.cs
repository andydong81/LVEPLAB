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
    public partial class FordCI210ContinuousPowerLineDisturbancesTest : UserControl
    {
        public FordCI210ContinuousPowerLineDisturbancesTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";

            dataGridView1.Rows.Add(0.01, 0.05, 0.01, 0.2, 0.2, 2);
            dataGridView1.Rows.Add(0.05, 1, 0.05, 0.2, 0.2, 2);
            dataGridView1.Rows.Add(1, 10, 0.5, 0.2, 2, 2);
            dataGridView1.Rows.Add(10, 100, 5, 2, 2, 2);
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            waveChart1.ClearLine();
            InitParms();

            int points = 50;
            double time = 0;
            for (int i = 0; i < alFreq.Count; i++)
            {
                double freq = (double)alFreq[i];
                double vpp = (double)alTarget[i];
                double step = 1.0 / freq / points;
                double time1 = 0;
                for (int j = 0; j < points; j++)
                {
                    stbl.AddRow(time, vpp / 2 * Math.Sin(2.0 * Math.PI * freq * time1));
                    time1 += step;
                    time += step;
                }
            }

            waveChart1.ShowLine(stbl);
        }

        ArrayList alFreq, alTarget, alDwellTime;
        double dTotalTime;
        private void InitParms()
        {
            alFreq = new ArrayList();
            alTarget = new ArrayList();
            alDwellTime = new ArrayList();

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                double freq1 = Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value) * 1000;
                double freq2 = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value) * 1000;
                double step = Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value) * 1000;
                double vpp1 = Convert.ToDouble(dataGridView1.Rows[i].Cells[3].Value);
                double vpp2 = Convert.ToDouble(dataGridView1.Rows[i].Cells[4].Value);
                double dwellTime = Convert.ToDouble(dataGridView1.Rows[i].Cells[5].Value);

                double freq = freq1;
                while (freq < freq2)
                {
                    alFreq.Add(freq);
                    alTarget.Add(Utils.GetLevel(freq, freq1, freq2, vpp1, vpp2, true, true));
                    alDwellTime.Add(dwellTime);
                    freq += step;
                }
            }

            if (dataGridView1.RowCount <= 0)
                return;

            alFreq.Add(Convert.ToDouble(dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[1].Value) * 1000);
            alTarget.Add(Convert.ToDouble(dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[4].Value));
            alDwellTime.Add(Convert.ToDouble(dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[5].Value));

            dTotalTime = 0;
            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                dTotalTime += Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
            }
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("PARM");
                string[] strs = new string[dataGridView1.ColumnCount];
                for (int j = 0; j < strs.Length; j++)
                {
                    strs[j] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                }
                xe2.InnerText = String.Join(",", strs);
                xe1.AppendChild(xe2);
            }

            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("CALIDATA");
                string[] strs = new string[dataGridView2.ColumnCount];
                for (int j = 0; j < strs.Length; j++)
                {
                    strs[j] = dataGridView2.Rows[i].Cells[j].Value.ToString();
                }
                xe2.InnerText = String.Join(",", strs);
                xe1.AppendChild(xe2);
            }
            //xe2 = xmlDoc.CreateElement("OSC_V");
            //xe2.InnerText = tbOsc_V.Text;
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("OSC_I");
            //xe2.InnerText = tbOsc_I.Text;
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("OSC_V2");
            //xe2.InnerText = tbOsc_V2.Text;
            //xe1.AppendChild(xe2);
            //xe2 = xmlDoc.CreateElement("OSC_I2");
            //xe2.InnerText = tbOsc_I2.Text;
            //xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("R");
            xe2.InnerText = nudMonR.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("VNOM");
            xe2.InnerText = nudVnom.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();

            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "PARM")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    dataGridView1.Rows.Add(strs);
                    continue;
                }
                if (xe_1.Name == "CALIDATA")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    dataGridView2.Rows.Add(strs);
                    continue;
                }
                //if (xe_1.Name == "OSC_V")
                //{
                //    tbOsc_V.Text = xe_1.InnerText;
                //    continue;
                //}
                //if (xe_1.Name == "OSC_I")
                //{
                //    tbOsc_I.Text = xe_1.InnerText;
                //    continue;
                //}
                //if (xe_1.Name == "OSC_V2")
                //{
                //    tbOsc_V2.Text = xe_1.InnerText;
                //    continue;
                //}
                //if (xe_1.Name == "OSC_I2")
                //{
                //    tbOsc_I2.Text = xe_1.InnerText;
                //    continue;
                //}
                if (xe_1.Name == "R")
                {
                    nudMonR.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "VMOM")
                {
                    nudVnom.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            InitParms();
            return dTotalTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate = 100000, dSampleTime;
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

        public void SetCommonParms(FordCommonParmsForm bbf)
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
            st.isRippleWithCalib = true;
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
        int iFreqIdx = 0;
        RippleImmunity rippleImmunity;
        public bool Start()
        {
            //m_sgIf = sg;
            //m_wf = wf;
            InitParms();
            if (dataGridView2.RowCount <= 0)
            {
                MessageBox.Show("Invalid calibration data!");
                return false;
            }

            string[,] strPrompt = new string[,] { { "Make sure the power is correctly supplied", "确认DUT已供电" } };
            //PromptForm pf = new PromptForm(m_mf, m_tv, strPrompt, Convert.ToDouble(nudVnom.Value), 0);
            //if (pf.ShowDialog() != DialogResult.OK)
            //{
            //    return false;
            //}
            List<double[]> freqList = new List<double[]>();
            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                double[] datas = new double[3];
                datas[0] = Convert.ToDouble(dataGridView2.Rows[i].Cells[0].Value) / 1000;
                datas[1] = Convert.ToDouble(dataGridView2.Rows[i].Cells[1].Value);
                datas[2] = Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                freqList.Add(datas);
            }
            rippleImmunity = new RippleImmunity(m_mf, m_tv,tbTest.Text, freqList);

            //backgroundWorker1.RunWorkerAsync();

            if (rippleImmunity != null)
            {
                rippleImmunity.Show();
                rippleImmunity.Layout();
                rippleImmunity.Start(m_wf);
            }

            return true;
        }

        public void Stop()
        {
            //timer1.Stop();
            if (rippleImmunity != null)
                rippleImmunity.Stop();

            //m_wf.Finished(true);
            //m_sgIf.PowerOff();
            //m_sgIf.PowerOff_Port2();
            //if (backgroundWorker1.IsBusy)
            //    backgroundWorker1.CancelAsync();
        }
        public void GetTarget(ref double dHighV, ref double dLowV)
        {
            dHighV = 0;
            dLowV = 0;
        }
        public void GetChart(ref Steema.TeeChart.TChart tChart, ref Steema.TeeChart.Styles.FastLine line)
        {
            tChart = waveChart1.tChart1;
            line = waveChart1.lineCursor;
        }
        private double GetDwellTime(double freq)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                double freq1 = Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value);
                double freq2 = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);
                if (freq >= freq1 && freq <= freq2)
                {
                    return Convert.ToDouble(dataGridView1.Rows[i].Cells[5].Value);
                }
            }
            return 2;
        }
        SgIf m_sgIf = null;
        private void btnStartCali_Click(object sender, EventArgs e)
        {
            InitParms();
            //WaveUtils.LoadTestDevices(m_mf, tbTest.Text, "", true, true, false, ref stTestDevices);
            //GlobalCfgForm gcf = m_mf.GetGlobalCfgForm();
            //string sgTmpl = gcf.GetSGTmpl();//get singal temple name
            //SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();//get singalgeneratorform instantiation
            //sgf.LoadSignalGenerator(sgTmpl);//get singalgeneratorform parameters
            //structComm st = new structComm();//create a structcomm
            //sgf.GetCommParms(ref st);//parameters save in the structcomm
            //m_sgIf = stTestDevices.sgIf;//instantiate the singalgenerator driver from structcomm parameters

            //try
            //{
            //    m_sgIf.Write("*IDN?\n");
            //    m_sgIf.Read("");
            //}
            //catch
            //{
            //    MessageBox.Show("Signal generator not online!");
            //    return;
            //}

            RippleCaliForm_1 rcf = new RippleCaliForm_1(Convert.ToDouble(nudMonR.Value), 5, m_mf, m_tv,
                                                         tbTest.Text, alFreq, alTarget);
            if (rcf.ShowDialog() == DialogResult.OK)
            {
                SimpleTable stbl = rcf.GetData();
                dataGridView2.Rows.Clear();
                for (int i = 0; i < stbl.RowCount; i++)
                {
                    double freq = Convert.ToDouble(stbl.GetValue(i, 0)) * 1000;
                    double sgLevel = Convert.ToDouble(stbl.GetValue(i, 1));
                    double dwellTime = GetDwellTime(freq);
                    dataGridView2.Rows.Add(freq, sgLevel, dwellTime);
                }
            }
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            Stop();
        }
    }
}