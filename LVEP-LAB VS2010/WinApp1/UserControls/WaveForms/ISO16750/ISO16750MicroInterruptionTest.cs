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
    public partial class ISO16750MicroInterruptionTest : UserControl
    {
        public ISO16750MicroInterruptionTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_PFS_1_Test";
            tbTest.Text = "_PFS_1_Test";
            if (strTestLevel.Contains("12V_Variable_Micro"))
            {
                isvariablemicro = true;
                nudU1.Value = 12M;
                pictureBox1.Image = LFILAB.Properties.Resources.variable_micro;
            }
            if (strTestLevel.Contains("12V_Variable_Recovery"))
            {
                isvariablemicro = false;
                nudU1.Value = 12M;
                pictureBox1.Image = LFILAB.Properties.Resources.variable_recover;
            }
            if (strTestLevel.Contains("24V_Variable_Micro"))
            {
                isvariablemicro = true;
                nudU1.Value = 24M;
                pictureBox1.Image = LFILAB.Properties.Resources.variable_micro;
            }
            if (strTestLevel.Contains("24V_Variable_Recovery"))
            {
                isvariablemicro = false;
                nudU1.Value = 24M;
                pictureBox1.Image = LFILAB.Properties.Resources.variable_recover;
            }

            if (isvariablemicro)
            {
                string[,] tabels = new string[,]{{"10","100","10","US"},
                {"100","1000","100","US"},
                {"1","10","1","MS"},
                {"10","100","10","MS"},
                {"100","2000","100","MS"}};
                alVDGroup = new ArrayList();
                for (int i = 0; i < tabels.Length / 4; i++)
                {
                    ArrayList alrow = new ArrayList();
                    for (int j = 0; j < 4; j++)
                    {
                        alrow.Add(tabels[i, j]);
                    }
                    alVDGroup.Add(alrow);
                }
            }
            else
            {
                string[,] tabels = new string[,]{
                {"100","1000","100","US"},
                {"1","10","1","MS"},
                {"10","100","10","MS"},
                {"100","1000","100","MS"},
                {"1","10","1","S"}};
                alVDGroup = new ArrayList();
                for (int i = 0; i < tabels.Length / 4; i++)
                {
                    ArrayList alrow = new ArrayList();
                    for (int j = 0; j < 4; j++)
                    {
                        alrow.Add(tabels[i, j]);
                    }
                    alVDGroup.Add(alrow);
                }
            }

        }
        bool isvariablemicro;
        ArrayList alVDGroup;
        public SimpleTable GetWaveData()
        {
            InitParms();
            BuildWave();
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;
            double varlue = 0;
            int j, k;
            for (int i = 0; i < iTestCycles; i++)
            {
                for (int jj = 0; jj < recoverList.Count; jj++)
                {
                    int inum;
                    if (!isvariablemicro)
                    {
                        inum = (int)((double)(recoverList[jj]) / 0.001);
                        if (inum < 1)
                            inum = 1;
                        for (k = 0; k < 100 + inum; k++)
                        {

                            if (k < 100)
                                varlue = 0;
                            else
                                varlue = dU1;
                            time += 0.001;
                            stbl.AddRow(time, varlue);
                        }
                    }
                    else
                    {
                        inum = (int)((double)(microList[jj]) / 0.001);
                        if (inum < 1)
                            inum = 1;
                        for (k = 0; k < 5000 + inum; k++)
                        {

                            if (k < inum)
                                varlue = 0;
                            else
                                varlue = dU1;
                            time += 0.001;
                            stbl.AddRow(time, varlue);
                        }
                    }
                    

                   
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
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nud_tr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nud_tf.Value.ToString();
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

                if (xe_1.Name == "tr")
                {
                    nud_tr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nud_tf.Value = Convert.ToDecimal(xe_1.InnerText);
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
            double dtime = 0;
            for (int jj = 0; jj < recoverList.Count; jj++)
            {
                dtime += (double)microList[jj];                
                dtime += (double)recoverList[jj];                
            }
            return (dtime) * iTestCycles + 4;
        }

        double dU1, dU2, d_t1, d_t2, d_tr, d_tf, d_tb;
        ArrayList recoverList, microList;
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
            d_t1 = Convert.ToDouble(nud_t1.Value);
            d_t2 = Convert.ToDouble(nud_t2.Value);
            d_tr = Convert.ToDouble(nud_tr.Value) / 1000;
            d_tf = Convert.ToDouble(nud_tf.Value) / 1000;
            d_tb = Convert.ToDouble(nud_t2.Value);
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            recoverList = new ArrayList();
            microList = new ArrayList();
            if (isvariablemicro)
            {
                double dtime = 0.00001;
                while (dtime < 0.0001)
                {
                    microList.Add(dtime);
                    recoverList.Add(d_t1);
                    dtime += 0.00001;
                }
                while (dtime < 0.001)
                {
                    microList.Add(dtime);
                    recoverList.Add(d_t1);
                    dtime += 0.0001;
                }
                while (dtime < 0.01)
                {
                    microList.Add(dtime);
                    recoverList.Add(d_t1);
                    dtime += 0.001;
                }
                while (dtime < 0.1)
                {
                    microList.Add(dtime);
                    recoverList.Add(d_t1);
                    dtime += 0.01;
                }
                while (dtime < 2)
                {
                    microList.Add(dtime);
                    recoverList.Add(d_t1);
                    dtime += 0.1;
                }
            }
            else
            {
                double dtime = 0.00001;
                //while (dtime < 0.0001)
                //{
                //    microList.Add(d_t2);
                //    recoverList.Add(dtime);
                //    dtime += 0.00001;
                //}
                while (dtime < 0.001)
                {
                    microList.Add(d_t2);
                    recoverList.Add(dtime);
                    dtime += 0.0001;
                }
                while (dtime < 0.01)
                {
                    microList.Add(d_t2);
                    recoverList.Add(dtime);
                    dtime += 0.001;
                }
                while (dtime < 0.1)
                {
                    microList.Add(d_t2);
                    recoverList.Add(dtime);
                    dtime += 0.01;
                }
                while (dtime < 1)
                {
                    microList.Add(d_t2);
                    recoverList.Add(dtime);
                    dtime += 0.1;
                }
                while (dtime < 10)
                {
                    microList.Add(d_t2);
                    recoverList.Add(dtime);
                    dtime += 1;
                }

            }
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
            dT = 0.00001;
            int iPoints = Convert.ToInt32(dT * dSampleRate);
            ArrayList al = Utils.GetRamp(dU1, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1"); 
            
    

            
            iPoints = Convert.ToInt32(dT * dSampleRate);
            al = Utils.GetRamp(0, 0, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("off");

            

            alPlayWaveNames.Add("u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
            for (int i = 0; i < iTestCycles; i++)
            {
                for (int j = 0; j < recoverList.Count; j++)
                {
                    double dtime = (double)microList[j];
                    alPlayWaveNames.Add("off");
                    alPlayWaveMarkPoints.Add(10);
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dtime / dT));

                    dtime = (double)recoverList[j];
                    alPlayWaveNames.Add("u1");
                    alPlayWaveMarkPoints.Add(10);
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dtime / dT));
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

        SgIf m_sgIf = null;
        public bool Start(SgIf sgIf)
        {
            m_sgIf = sgIf;
            //m_wf = wf;



            GetTotalTime();
            if (m_sgIf != null)
            {
                System.Threading.Thread.Sleep(200);
                m_sgIf.Write("DUT_ON\r");
                System.Threading.Thread.Sleep(200);
                string strs = m_sgIf.Read("");
                if (strs.Contains("OK"))
                {

                }
                else
                {
                    for (int i = 0; i < 2; i++)
                    {
                        m_sgIf.Write("DUT_ON\r");
                        System.Threading.Thread.Sleep(500);

                    }
                }
            }
            else
            {
                //LoadSG();
                MessageBox.Show("请检查LAN或rs232串口连接线！");
            }
            //ArrayList alVDGroup = new ArrayList();
            //for (int i = 0; i < dataGridView1.Rows.Count; i++)
            //{
            //    ArrayList alrow = new ArrayList();
            //    for (int j = 0; j < dataGridView1.Columns.Count; j++)
            //    {
            //        alrow.Add(dataGridView1.Rows[i].Cells[j].Value.ToString());
            //    }
            //    alVDGroup.Add(alrow);
            //}


            //m_wf.displayStopButton();
            //m_wf.hideStartButton();
            int Interrupt = alVDGroup.Count;

            //if (dataGridView1.Rows.Count > 0)
            //{
            //    Interrupt = dataGridView1.Rows.Count;
            //    if (Interrupt > 10)
            //    {
            //        MessageBox.Show("中断组数量,最多10组,请重新输入参数！");
            //    }
            //}


            string[] VDConfig = new string[5];
            VDConfig[0] = Convert.ToInt32(nudTestCycles.Value).ToString("D2");
            //if (ckb_s2.Checked)
            //{
            //    VDConfig[1] = "1";
            //}
            //else
            {
                VDConfig[1] = "0";
            }
            if (isvariablemicro)
            {
                VDConfig[2] = "0";
                VDConfig[3] = (Convert.ToInt32(Convert.ToDouble(nud_t1.Value) * 1000)).ToString("D5");
            }
            else
            {
                VDConfig[2] = "1";
                VDConfig[3] = (Convert.ToInt32(Convert.ToDouble(nud_t2.Value) * 1000)).ToString("D5");
            }
            //VDConfig[3] = Convert.ToInt32(nudTime.Value).ToString("D5");
            VDConfig[4] = Interrupt.ToString("D2");

            string strConCmd = "VDCONFIG " + VDConfig[0] + " " + VDConfig[1] + " " + VDConfig[2] + " " + VDConfig[3] + " " + VDConfig[4];
            if (m_sgIf != null)
            {
                System.Threading.Thread.Sleep(1000);
                m_sgIf.Write(strConCmd + "\r");
                System.Threading.Thread.Sleep(1000);
                string strs = m_sgIf.Read("");
                if (strs.Contains("OK"))
                {
                    //lb_message.Text = "VDCONFIG命令发送成功！";
                }
                else
                {
                    //lb_message.Text = "VDCONFIG命令发送失败！";
                    return false;
                }
            }

            string strsVDGroup = "";
            for (int i = 0; i < alVDGroup.Count; i++)
            {
                strsVDGroup += " " + Convert.ToInt32(((ArrayList)alVDGroup[i])[0]).ToString("D3");
                strsVDGroup += " " + Convert.ToInt32(((ArrayList)alVDGroup[i])[2]).ToString("D3");
                int num = 0;
                Convert.ToInt32(((ArrayList)alVDGroup[i])[1].ToString());
                if (i == 0)
                {
                    num = (Convert.ToInt32(((ArrayList)alVDGroup[i])[1].ToString()) - Convert.ToInt32(((ArrayList)alVDGroup[i])[0].ToString())) / Convert.ToInt32(((ArrayList)alVDGroup[i])[2].ToString()) + 1;
                }
                else
                {
                    num = (Convert.ToInt32(((ArrayList)alVDGroup[i])[1].ToString()) - Convert.ToInt32(((ArrayList)alVDGroup[i])[0].ToString())) / Convert.ToInt32(((ArrayList)alVDGroup[i])[2].ToString());
                }
                strsVDGroup += " " + num.ToString("D3");
                string strUnit = "";
                switch (((ArrayList)alVDGroup[i])[3].ToString())
                {
                    case "US":
                        strUnit = "0";
                        break;
                    case "MS":
                        strUnit = "1";
                        break;
                    case "S":
                        strUnit = "2";
                        break;
                    default:

                        break;
                }
                strsVDGroup += " " + strUnit;

                //for (int j= 0; j < ((ArrayList )alVDGroup[i]).Count ; j++)
                //{

                //}
            }

            string strVDGcmd = "VDGROUP" + strsVDGroup;
            if (m_sgIf != null)
            {
                System.Threading.Thread.Sleep(1000);
                m_sgIf.Write(strVDGcmd + "\r");
                System.Threading.Thread.Sleep(1000);
                string strs = m_sgIf.Read("");
                if (strs.Contains("OK"))
                {
                    //lb_message.Text = "VDGROUP命令发送成功！";
                }
                else
                {
                    //lb_message.Text = "VDGROUP命令发送失败！";
                    return false;
                }

                System.Threading.Thread.Sleep(1000);
                m_sgIf.Write("KTEST\r");
                strs = m_sgIf.Read("");
                if (strs.Contains("OK"))
                {

                }
                else
                {
                    m_sgIf.Write("KTEST\r");
                    System.Threading.Thread.Sleep(200);
                }
                //timer1.Interval = Convert.ToInt32(GetTotalTime()) * 1000;
                //timer1.Enabled = true;
                //backgroundWorker1.RunWorkerAsync();
                //timer1.Start();
            }

            return true;
        }

        public void Stop()
        {
            //btnConnectDUT.Enabled = true;

            //timer1.Stop();
            //endCount = 0;
            //btn_SaveWave.Enabled = true;

            //if (m_wf.end)
            //{
            //    m_wf.end = false;
            //}
            //else
            //{
            //    m_wf.end = true;
            //}
            System.Threading.Thread.Sleep(1000);
            m_sgIf.Write("TEST_STOP\r");
            string strs = m_sgIf.Read("");
            if (strs.Contains("OK"))
            {

            }
            else
            {
                for (int i = 0; i < 2; i++)
                {
                    m_sgIf.Write("TEST_STOP\r");
                    System.Threading.Thread.Sleep(500);
                }

            }
            //if (backgroundWorker1.IsBusy)
            //    backgroundWorker1.CancelAsync();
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

        public void SetCommonParms(ISO16750CommonParmsForm bbf)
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
            st.bMonV = false;
            st.bMonI = false;
            st.bCapture = false;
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void nude_tbreak_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}