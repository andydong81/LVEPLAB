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
    public partial class BmwShortTermOpenCircuitTest : UserControl
    {

        public BmwShortTermOpenCircuitTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_PFS_1_Test";
            tbTest.Text = "_PFS_1_Test";
            string[,] tabels = new string[,]{{"10","100","10","US"},
                {"100","1000","100","US"},
                {"1","200","1","MS"},
                {"200","2100","100","MS"}};
            alVDGroup = new ArrayList();
            for (int i = 0; i < tabels.Length / 4; i++)
            {
                ArrayList alrow = new ArrayList();
                for (int j = 0; j < 4; j++)
                {
                    alrow.Add(tabels[i,j]);
                }
                alVDGroup.Add(alrow);
            }
            if (strTestLevel.Contains("Case_2"))
                ckb_s2.Checked = true;

        }
        ArrayList alVDGroup;
        public SimpleTable GetWaveData()
        {
            InitParms();
            BuildWave();
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;
            double varlue;
            int j, k;
            for (int i = 0; i < iTestCycles; i++)
            {
                ArrayList al = (ArrayList)alWaves[0];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[1];
                for (k = 0; k < Convert.ToInt32(d_t1 / dT) /100; k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime * 100;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }
                

                al = (ArrayList)alWaves[2];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                //al = (ArrayList)alWaves[3];
                //for (k = 0; k < Convert.ToInt32(d_t1 / dT); k++)
                //{
                //    for (j = 0; j < al.Count; j++)
                //    {
                //        time += dSampleTime;
                //        varlue = (double)al[j] + dPowerSupply;
                //        stbl.AddRow(time, varlue);
                //    }
                //}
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
           
        }

        public void LoadFromXml(XmlElement xe)
        {
           
        }

        public double GetTotalTime()
        {
            string strsVDGroup = "";
            double dinitial = 0;
            //double dinitial0;
            double dfinal = 0;
            double dincrement = 0;
            double dFactor = 0;
            double dTime = Convert.ToDouble(nudTime.Value) / 1000;
            ArrayList altime = new ArrayList();
            for (int i = 0; i < alVDGroup.Count; i++)
            {
                dinitial = Convert.ToInt32(((ArrayList)alVDGroup[i])[0]);
                dfinal = Convert.ToInt32(((ArrayList)alVDGroup[i])[1]);
                dincrement = Convert.ToInt32(((ArrayList)alVDGroup[i])[2]);
                string strUnit = "";
                switch (((ArrayList)alVDGroup[i])[3].ToString())
                {
                    case "US":
                        strUnit = "0";
                        dFactor = Convert.ToDouble(1.0 / 1000000.0);

                        break;
                    case "MS":
                        strUnit = "1";
                        dFactor = Convert.ToDouble(1.0 / 1000.0);
                        break;
                    case "S":
                        strUnit = "2";
                        dFactor = 1.0;
                        break;
                    default:
                        break;
                }

                double a = 0;
                int num = 0;

                if (i == 0)
                {
                    num = Convert.ToInt32((dfinal - dinitial) / dincrement) + 1;
                    a = Convert.ToInt32(((ArrayList)alVDGroup[i])[0]) * dFactor;
                }
                else
                {
                    num = Convert.ToInt32((dfinal - dinitial) / dincrement);
                }

                dincrement *= dFactor;//s

                for (int j = 1; j <= num; j++)//100US-1MS
                {
                    a = a + dincrement * j + dTime;
                }

                altime.Add(a);
            }
            double dTotalTime = 0;
            for (int i = 0; i < altime.Count; i++)
            {
                dTotalTime += Convert.ToDouble(altime[i]);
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
            VDConfig[0] = Convert.ToInt32(nudCycle.Value).ToString("D2");
            if (ckb_s2.Checked)
            {
                VDConfig[1] = "1";
            }
            else
            {
                VDConfig[1] = "0";
            }
            //if (cmbPulsePattern.Text == "可变中断波形")
            {
                VDConfig[2] = "0";
            }
            //else
            //{
            //    VDConfig[2] = "1";
            //}
            VDConfig[3] = Convert.ToInt32(nudTime.Value).ToString("D5");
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

        public void SetCommonParms(BmwCommonParmsForm bbf)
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
    }
}