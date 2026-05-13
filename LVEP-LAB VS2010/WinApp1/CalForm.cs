using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using System.Collections;
using System.IO;
using LFILAB.HwSetup;

namespace LFILAB
{
    public partial class CalForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        string m_strHwCal;
        structCalDevices stCalDevices;
        ArrayList m_alOscCalParms;
        structARBParms stARBParms;

        ArrayList alWaves = new ArrayList();
        ArrayList alWaveNames = new ArrayList();
        ArrayList alPlayWaveNames = new ArrayList();
        ArrayList alPlayWaveRepeatTimes = new ArrayList();
        ArrayList alPlayWaveMarkPoints = new ArrayList();
        double dSampleRate;
        double dOutputVpp;
        double dAmpFactor = 20;
        double dFrontTime;
        double dEndTime;
        double dTotalTime;
        double dMaxV, dMinV;
        string strSaveDir;
        string strWaveFileName;
        string strTestFunc;
        bool bMonI, bMonV, bCapture;
        public CalForm( MainForm mf, TreeView tv, structARBParms st,
                        string strHw_Cal,
                        ArrayList al,
                        Image img)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            m_strHwCal = strHw_Cal;
            stARBParms = st;
            m_alOscCalParms = al;

            for (int i = 0; i < al.Count; i++)
            {
                structOscCalParms st2 = (structOscCalParms)al[i];
                cbxCalType.Items.Add(st2.strCalTitle);
            }
            pictureBox2.Image = img;
            this.MdiParent = m_mf;
            m_mf.ShowNavitateForm();
        }

        private bool InitParms()
        {
            //structARBParms st = (structARBParms)m_alARBParms[iSeqIdx];
            alWaves = stARBParms.alWaves;
            alWaveNames = stARBParms.alWaveNames;
            alPlayWaveNames = stARBParms.alPlayWaveNames;
            alPlayWaveRepeatTimes = stARBParms.alPlayWaveRepeatTimes;
            alPlayWaveMarkPoints = stARBParms.alPlayWaveMarkPoints;
            dSampleRate = stARBParms.dSampleRate;
            dOutputVpp = stARBParms.dVpp;
            dFrontTime = stARBParms.dFrontTime;
            dEndTime = stARBParms.dEndTime;
            dTotalTime = stARBParms.dTotalTime;
            bMonV = stARBParms.bMonV;
            bMonI = stARBParms.bMonI;
            bCapture = stARBParms.bCapture;
            dMaxV = stARBParms.dMaxV;
            dMinV = stARBParms.dMinV;

            //string name = (string)m_strHwCal;
            //strSaveDir = m_strSaveDir + "\\" + name;
            //if (!Directory.Exists(strSaveDir))
            //{
            //    Directory.CreateDirectory(strSaveDir);
            //}
            //strWaveFileName = strSaveDir + "\\TestWave.png";
            //strTestFunc = (string)m_alTestFunc[iSeqIdx];

            //if (!LoadTestDevices())
            //    return false;

            //if (bCapture)
            //{
            //    stOscCalParms = new structOscCalParms();
            //    stOscCalParms.strTriggerType = "Roll";
            //    stOscCalParms.strTriggerMode = "";
            //    stOscCalParms.strTriggerSource = "CH" + (stTestDevices.iCaptureTriggerPort + 1).ToString();
            //    stOscCalParms.dTriggerLevel = 0;
            //    stOscCalParms.dTimeRange = dTotalTime + dFrontTime + dEndTime;
            //    stOscCalParms.dProbeScale = stTestDevices.dCaptureProbeFactor;
            //    stOscCalParms.strCoupleMode = stTestDevices.strCaptureCoupleMode;
            //}

            return true;
        }

        private double GetRange(double dMax, double dMin)
        {
            double dV = Math.Max(Math.Abs(dMax), Math.Abs(dMin));
            return dV * 2 * 1.2;
        }
        public static double GetVoltageRange(double min, double max)
        {
            double dMax = Math.Max(Math.Abs(max), Math.Abs(min));
            return dMax * 2 * 1.2;
        }
        string strTriggerType;
        double dTimeRange;
        bool bStop = false;
        DateTime dtStart;
        double m_dEndTime;
        public void Start()
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(m_strHwCal);
            string msg = hsf.GetCalHint(m_strHwCal);
            MessageBox.Show(msg);
    
            if (!WaveUtils.LoadCalDevices(m_mf, m_strHwCal, ref stCalDevices))
                return;
            InitParms();
            StartWave();
            structOscCalParms st = new structOscCalParms();
            cal_US1.GetParms( ref st );

            stCalDevices.monIfCal.Initialize();
            for (int i = 0; i < 4; i++)
            {
                stCalDevices.monIfCal.SetChannel(i, false);
            }

            stCalDevices.monIfCal.SetChannel(stCalDevices.iCalInternalPort, true);
            stCalDevices.monIfCal.SetProbeScale(stCalDevices.iCalInternalPort, stCalDevices.dCalProbeFactor);
            stCalDevices.monIfCal.SetCoupleMode(stCalDevices.iCalInternalPort, stCalDevices.strCalCoupleMode);
            stCalDevices.monIfCal.SetTimeRange(st.dTimeRange);
            stCalDevices.monIfCal.SetVoltageRange(stCalDevices.iCalInternalPort, GetVoltageRange(dMinV, dMaxV));
            stCalDevices.monIfCal.SetTriggerType(st.strTriggerType);
            stCalDevices.monIfCal.SetTriggerMode(st.strTriggerMode);
            stCalDevices.monIfCal.SetTriggerSource(GetTriggerCh("CH" + (stCalDevices.iCalInternalPort + 1)));
            stCalDevices.monIfCal.SetTriggerLevel(st.dTriggerLevel);

            strTriggerType = st.strTriggerType;
            dTimeRange = st.dTimeRange;

            stCalDevices.monIfCal.Stop();
            if (st.strTriggerType == "Roll")
            {
                stCalDevices.monIfCal.Start();
            }
            else
            {
                stCalDevices.monIfCal.StartSingle();
            }
            progressBar1.Maximum = Convert.ToInt32(dTimeRange);
            progressBar1.Value = 0;

            bStop = false;
            btnStop.Enabled = true;
            dtStart = DateTime.Now;
            backgroundWorker1.RunWorkerAsync();
            timerUpdateProgress.Interval = 1000;
            timerUpdateProgress.Start();
        }

        private void StartWave()
        {
            stCalDevices.sgIf.Initialize();
            stCalDevices.sgIf.SetImpedence(50);
            stCalDevices.sgIf.SetSequence("myseq", dSampleRate, alWaves, alWaveNames, alPlayWaveNames,
                                alPlayWaveRepeatTimes, alPlayWaveMarkPoints);
            dAmpFactor = m_mf.GetPowerSupply().GetAmpFactor();
            double outputVpp = dOutputVpp / dAmpFactor;
            if (m_mf.GetPowerSupply().IsSg3020())
                outputVpp *= 2;
            stCalDevices.sgIf.SetACPower(outputVpp, "Vpp");
            stCalDevices.sgIf.PowerOn();
        }

        private int GetTriggerCh(string strSource)
        {
            strSource = Utils.TrimStart(strSource, "CH");
            return Convert.ToInt32(strSource);
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (strTriggerType == "Roll")
            {
                int iWaitTime = Convert.ToInt32(dTimeRange * 1000);
                while (true)
                {
                    if (bStop)
                    {
                        e.Cancel = true;
                        return;
                    }
                    System.Threading.Thread.Sleep(100);
                    DateTime dtNow = DateTime.Now;
                    TimeSpan ts = dtNow - dtStart;
                    if (ts.Milliseconds >= iWaitTime)
                    {
                        if (strTriggerType == "Roll")
                        {
                            System.Threading.Thread.Sleep(Convert.ToInt32(m_dEndTime * 1000));
                        }
                        stCalDevices.monIfCal.Stop();
                        break;
                    }
                }
            }
            else
            {
                while (true)
                {
                    if (bStop)
                    {
                        e.Cancel = true;
                        return;
                    }
                    System.Threading.Thread.Sleep(100);
                    if (stCalDevices.monIfCal.OprationCompleted())
                        break;
                }
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //btnStop.Enabled = false;
            
            if (e.Cancelled)
                return;

            structOscCalParms st = (structOscCalParms)m_alOscCalParms[cbxCalType.SelectedIndex];
            string strSaveFileName = st.strSaveFileName;
            string dir = Path.GetDirectoryName(strSaveFileName);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            //if (File.Exists(strSaveFileName))
            //    File.Delete(strSaveFileName);
            stCalDevices.monIfCal.Capture(strSaveFileName);
            StreamReader pic = new StreamReader(strSaveFileName);
            Image img = Image.FromStream(pic.BaseStream);
            pictureBox1.Image = (Image)img.Clone();
            img.Dispose();
            pic.Close();
            //File.Delete(strSaveFileName);
            stCalDevices.monIfCal.Stop();
            stCalDevices.sgIf.PowerOff();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!btnStop.Enabled)
                return;

            stCalDevices.sgIf.PowerOff();
            timerUpdateProgress.Stop();
            if (backgroundWorker1.IsBusy)
            {
                bStop = true;
            }
        }

        private void timerUpdateProgress_Tick(object sender, EventArgs e)
        {
            if( progressBar1.Value < progressBar1.Maximum )
                progressBar1.Value ++;
            else
                progressBar1.Value = 0;
        }

        private void btnManualCapture_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "PNG|*.png";
            if (saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string fileName = saveFileDialog1.FileName;
                stCalDevices.monIfCal.Capture(fileName);
                ShowImageDialog sid = new ShowImageDialog(fileName);
                sid.ShowDialog();
            }
        }

        private void cbxCalType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxCalType.SelectedIndex >= 0)
            {
                structOscCalParms st = (structOscCalParms)m_alOscCalParms[cbxCalType.SelectedIndex];
                cal_US1.SetParms(st);
                cal_US1.SetVoltageRange(GetRange(stARBParms.dMaxV, stARBParms.dMinV));
                m_dEndTime = st.dEndTime;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (cbxCalType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select calibration type!");
                return;
            }

            Start();
        }
    }
}
