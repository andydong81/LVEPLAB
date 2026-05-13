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
using System.Drawing.Imaging;
using System.IO;
using System.Threading;

namespace LFILAB.WaveForms
{
    public partial class LVEP_Test : Form
    {
        LVCSForm lvcsForm;
        ArrayList m_alTestSeq;
        ArrayList m_alARBParms;
        ArrayList m_alHardware_Test;
        ArrayList m_alImages;
        ArrayList m_alTestFunc;
        ArrayList m_panels;
        
        string m_strSaveDir;
        int iSeqIdx;
        MainForm m_mf;
        TreeView m_tv;
        WaveForm m_wf;
        ArrayList m_waveforms;
        bool control_monitor;
        public LVEP_Test( MainForm mf, TreeView tv, ArrayList alTestSeqName,
                         string strSaveDir,
                         ArrayList alARBParms,
                         ArrayList alHardware_Test,
                         ArrayList alTestFunc,
                         ArrayList alImages,
                         ArrayList alPanels,
                         ArrayList waveForms,
                         bool controlMonitor)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;

            lvcsForm = new LVCSForm();
            tableLayoutPanel1.Controls.Add(lvcsForm, 0, 0);
            lvcsForm.Show();
            lvcsForm.Dock = DockStyle.Fill;
            control_monitor = controlMonitor;
            pictureBox1.Image = (Image)alImages[0];
            m_alTestSeq = alTestSeqName;
            m_alARBParms = alARBParms;
            m_alHardware_Test = alHardware_Test;
            m_strSaveDir = strSaveDir;
            m_alImages = alImages;
            m_alTestFunc = alTestFunc;
            m_panels = alPanels;
            m_mf = mf;
            m_tv = tv;
            m_waveforms = waveForms;
            iSeqIdx = 0;
            tableLayoutPanel2.Controls.Add((Panel)alPanels[0], 0, 0);
        }

        ArrayList alWaves = new ArrayList();
        ArrayList alWaveNames = new ArrayList();
        ArrayList alPlayWaveNames = new ArrayList();
        ArrayList alPlayWaveRepeatTimes = new ArrayList();
        ArrayList alPlayWaveMarkPoints = new ArrayList();
        ArrayList tempetureList = new ArrayList();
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

        double dLowFreq, dHighFreq, dSweepTime, dDutyCycle, dDCOffset;
        bool isRipple;
        bool isRippleWithCalib;
        bool bLog;
        bool isPulse;
        bool isStartBySelf;
        string strWaveForm;
        int iTestCycles;
        double dTd;
        double dT1;
        double dT2;
        double dT3;
        bool isPfs;
        bool bMonI, bMonV, bCapture;
        bool isDecreWithSin;
        bool isQuiescentWithTempr;
        structOscCalParms stOscCalParms;

        structTestDevices stTestDevices;
        private bool LoadTestDevices()
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            string name = (string)m_alHardware_Test[iSeqIdx];
            return WaveUtils.LoadTestDevices(m_mf, name, "", bMonV, bMonI, bCapture, ref stTestDevices);
        }

        private bool InitParms()
        {
            m_wf = (WaveForm)m_waveforms[iSeqIdx];
            string hwTest = "";
            Image img = null;
            structARBParms st = new structARBParms(); //(structARBParms)m_alARBParms[iSeqIdx];
            m_wf.GetTestParms(ref st, ref hwTest, ref img);
            alWaves = st.alWaves;
            alWaveNames = st.alWaveNames;
            alPlayWaveNames = st.alPlayWaveNames;
            alPlayWaveRepeatTimes = st.alPlayWaveRepeatTimes;
            alPlayWaveMarkPoints = st.alPlayWaveMarkPoints;
            tempetureList = st.tempetureList;
            dSampleRate = st.dSampleRate;
            dOutputVpp = st.dVpp;
            dFrontTime = st.dFrontTime;
            dEndTime = st.dEndTime;
            dTotalTime = st.dTotalTime;
            if (control_monitor)
            {
                bMonV = st.bMonV;
                bMonI = st.bMonI;
                bCapture = st.bCapture;
            }
            else
            {
                bMonV = false;
                bMonI = false;
                bCapture = false;
            }
            dMaxV = st.dMaxV;
            dMinV = st.dMinV;
            dDutyCycle = st.dDutyCycle;
            dLowFreq = st.dLowFreq;
            dDCOffset = st.dDCOffset;
            dHighFreq = st.dHighFreq;
            isRipple = st.isRipple;
            isRippleWithCalib = st.isRippleWithCalib;
            isPulse = st.isPulse;
            isStartBySelf = st.isStartBySelf;
            bLog = st.bLog;
            strWaveForm = st.strWaveForm;
            dSweepTime = st.dTime;
            iTestCycles = st.iTestCycles;
            isQuiescentWithTempr = st.isQuiescentWithTempr;

            isPfs = st.isPfs;
            dTd = st.dTd;
            dT1 = st.dT1;
            dT2 = st.dT2;
            dT3 = st.dT3;
            isDecreWithSin = st.isDecreWithSin;

            string name = (string)m_alTestSeq[iSeqIdx];
            strSaveDir = m_strSaveDir + "\\" + name;
            if (!Directory.Exists(strSaveDir))
            {
                Directory.CreateDirectory(strSaveDir);
            }
            strWaveFileName = strSaveDir + "\\TestWave.png";
            strTestFunc = (string)m_alTestFunc[iSeqIdx];

            if (!LoadTestDevices())
                return false;

            if (bCapture)
            {
                stOscCalParms = new structOscCalParms();
                stOscCalParms.strTriggerType = "Roll";
                stOscCalParms.strTriggerMode = "";
                stOscCalParms.strTriggerSource = "CH" + (stTestDevices.iCaptureTriggerPort + 1).ToString();
                stOscCalParms.dTriggerLevel = 0;
                stOscCalParms.dTimeRange = dTotalTime + dFrontTime + dEndTime;
                stOscCalParms.dProbeScale = stTestDevices.dCaptureProbeFactor;
                stOscCalParms.strCoupleMode = stTestDevices.strCaptureCoupleMode;                
            }

            return true;
        }

        bool forSigOff;
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            if (isRippleWithCalib)
                m_wf.Start();
            else if (isRipple || isPulse || isDecreWithSin || (isPfs && stTestDevices.sgIf.GetMyName().ToUpper().Contains("PFS")))
                backgroundWorker2.RunWorkerAsync();
            else if(isStartBySelf)
                m_wf.Start(stTestDevices.sgIf);
            else if (isQuiescentWithTempr)
            {
                var dtempr = Convert.ToDouble(tempetureList[0]);
                stTestDevices.tmprChamberIf.SetTmpr(dtempr);
                stTestDevices.tmprChamberIf.TurnOn();
                System.Threading.Thread.Sleep(1000);
                lvcsForm.Start(m_mf, m_tv, stTestDevices, stOscCalParms.strTriggerType, isQuiescentWithTempr,_mutex);
                backgroundWorker3.RunWorkerAsync();
            }
            else
                StartWave();

            timer2.Interval = Convert.ToInt32((dTotalTime) * 1000);
            forSigOff = true;
            if(!isQuiescentWithTempr)
                timer2.Start();
        }

        private void StartWave()
        {
            stTestDevices.sgIf.Initialize();
            stTestDevices.sgIf.SetImpedence(50);
            stTestDevices.sgIf.SetSequence("myseq", dSampleRate, alWaves, alWaveNames, alPlayWaveNames, 
                                alPlayWaveRepeatTimes, alPlayWaveMarkPoints);
            dAmpFactor = m_mf.GetPowerSupply().GetAmpFactor();
            double outputVpp = dOutputVpp / dAmpFactor;
            if (m_mf.GetPowerSupply().IsSg3020())
                outputVpp *= 2;
            stTestDevices.sgIf.SetACPower(outputVpp, "Vpp");
            stTestDevices.sgIf.PowerOn();
        }

        private void StartSweep()
        {
            
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            iSeqIdx = 0;

            if (!InitParms())
                return;

            WaveUtils.InitTestDevices(stTestDevices, stOscCalParms, dMinV, dMaxV);
            if(!isRippleWithCalib && !isQuiescentWithTempr)
                lvcsForm.Start(m_mf, m_tv, stTestDevices, stOscCalParms.strTriggerType, isQuiescentWithTempr,_mutex);

            progressBar1.Maximum = Convert.ToInt32(dFrontTime + dTotalTime + dEndTime);
            progressBar1.Value = 0;
            if(!isQuiescentWithTempr)
                timerProgress.Start();
            timer1.Interval = Convert.ToInt32(dFrontTime * 1000);
            timer1.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!isPfs)
                stTestDevices.sgIf.PowerOff();
            if (isStartBySelf)
                m_wf.Stop();
            if (isRippleWithCalib)
                m_wf.Stop();
            else
                lvcsForm.Stop();
            timer1.Stop();
            timerProgress.Stop();
            timer2.Stop();
            timer3.Stop();
            if (isQuiescentWithTempr)
                stTestDevices.tmprChamberIf.TurnOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
            if (backgroundWorker2.IsBusy)
                backgroundWorker2.CancelAsync();
            if (backgroundWorker3.IsBusy)
                backgroundWorker3.CancelAsync();
        }

        //private WaveForm m_wf;
        //public void SetWaveForm( WaveForm wf)
        //{
        //    m_wf = wf;
        //}

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (forSigOff)
            {
                timer2.Stop();
                if(!isPfs)
                    stTestDevices.sgIf.PowerOff();
                if (isQuiescentWithTempr)
                    stTestDevices.tmprChamberIf.TurnOff();
                timer2.Interval = Convert.ToInt32((dEndTime) * 1000);  //延后三秒再抓波形
                forSigOff = false;
                timer2.Start();
            }
            else
            {
                timer2.Stop();
                lvcsForm.Stop();
                backgroundWorker1.RunWorkerAsync();
            }
            
            
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            while( true )
            {
                if (backgroundWorker1.CancellationPending)
                    return;
                bool bDone;
                if (!isRippleWithCalib)
                    bDone = lvcsForm.IsDone();
                else
                    bDone = m_wf.IsTestDone();
                if (bDone)
                    return;
                else
                    System.Threading.Thread.Sleep(100);
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!isRippleWithCalib)
            {
                lvcsForm.SaveCaptureFile(strWaveFileName);
                lvcsForm.SaveLvcsData(strSaveDir);
            }

            progressBar1.Value = 0;

            iSeqIdx++;
            if (iSeqIdx >= m_alARBParms.Count)
            {
                timerProgress.Stop();
                MessageBox.Show("All Done!");
            }
            else
            {
                MessageBox.Show("Start Next Test Case!");
                tableLayoutPanel2.Controls.Remove((Panel)m_panels[iSeqIdx - 1]);
                tableLayoutPanel2.Controls.Add((Panel)m_panels[iSeqIdx], 0, 0);
                pictureBox1.Image = (Image)m_alImages[iSeqIdx];
                InitParms();
                progressBar1.Maximum = Convert.ToInt32(dFrontTime + dTotalTime + dEndTime);
                WaveUtils.InitTestDevices(stTestDevices, stOscCalParms, dMinV, dMaxV);
                if (!isRippleWithCalib && !isQuiescentWithTempr)
                    lvcsForm.Start(m_mf, m_tv, stTestDevices, stOscCalParms.strTriggerType, isQuiescentWithTempr,_mutex);

                timer1.Interval = Convert.ToInt32(dFrontTime * 1000);
                timer1.Start();
            }
        }

        private void timerProgress_Tick(object sender, EventArgs e)
        {
            int val = progressBar1.Value + 1;
            progressBar1.Value = Math.Min(val, progressBar1.Maximum);
        }

        private void LVEP_Test_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_mf.ShowNavitateForm();
            m_mf.ShowStf();
            m_mf.Refresh();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
            m_mf.ShowNavitateForm();
        }

        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            stTestDevices.sgIf.Initialize();
            stTestDevices.sgIf.SetImpedence(50);
            
            int iTimes = iTestCycles;
            //int iTotalTime = 0;
            var m_sgIf = stTestDevices.sgIf;
            dAmpFactor = m_mf.GetPowerSupply().GetAmpFactor();
            double outputVpp = dOutputVpp / dAmpFactor;
            dDCOffset = dDCOffset / dAmpFactor;
            if (m_mf.GetPowerSupply().IsSg3020())
            {
                outputVpp *= 2;
                dDCOffset *= 2;
            }
            //double dDCOffset = 0; // (dMaxV - m_mf.GetPowerSupply().GetPowerSupplyVoltage() - dOutputVpp / 2) / dAmpFactor;
            if (isRipple)
            {
                double dTime = dSweepTime / 1;
                for (int j = 0; j < iTimes; j++)
                {
                    m_sgIf.SetFreqSweep(dLowFreq, dHighFreq, dTime, bLog, strWaveForm, dDutyCycle);
                    m_sgIf.SetACPower(outputVpp, "VPP");
                    m_sgIf.SetOffset(dDCOffset);
                    
                    m_sgIf.PowerOn();
                    m_sgIf.StartFreqSweep();
                    int n = Convert.ToInt32(dTime * 1000) / 1000;
                    for (int i = 0; i < n; i++)
                    {
                        if (backgroundWorker2.CancellationPending)
                            return;
                        System.Threading.Thread.Sleep(1000);
                        //backgroundWorker1.ReportProgress(++iTotalTime);
                    }
                    m_sgIf.StopFreqSweep();
                }
            }
            else if (isPulse)
            {
                m_sgIf.SetCWPulse(dDutyCycle);
                m_sgIf.SetCarrierFrequency(dHighFreq / 1000000.0);

                m_sgIf.SetACPower(outputVpp, "VPP");
                m_sgIf.SetOffset(dDCOffset);
                m_sgIf.PowerOn();
            }
            else if (isPfs)
            {
                //m_sgIf.Write("KDUT\r");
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
                System.Threading.Thread.Sleep(200);
                string strlow = "";
                string strperi = "";
                string strnum = Convert.ToInt32(dT2 / dT1).ToString("D5");
                string strcycle = Convert.ToInt32(iTestCycles).ToString("D2");
                string strontime = Convert.ToInt32(dT3).ToString("D2");
                string strUnit = "";
                if (dTd < 0.001)
                {
                    strUnit = "FDPARAUS";
                    strlow = Convert.ToInt32(dTd * 1000000).ToString("D5");
                    strperi = Convert.ToInt32(dT1 * 1000000).ToString("D5");

                }
                else
                {
                    strUnit = "FDPARAMS";
                    strlow = Convert.ToInt32(dTd * 1000).ToString("D5");
                    strperi = Convert.ToInt32(dT1 * 1000).ToString("D5");
                }
                System.Threading.Thread.Sleep(200);
                m_sgIf.Write(strUnit + " " + strlow + " " + strperi + " " + strnum + "\r");
                System.Threading.Thread.Sleep(200);
                m_sgIf.Write("ONTIME " + strontime + "\r");
                System.Threading.Thread.Sleep(200);
                m_sgIf.Write("CYCLES " + strcycle + "\r");
                //System.Threading.Thread.Sleep(2000);
                // strDev.Write("KDUT\r");
                System.Threading.Thread.Sleep(200);
                m_sgIf.Write("KTEST\r");
            }
            else if (isDecreWithSin)
            {
                PowerSupply ps = m_mf.GetPowerSupply();
                double dPowerSupply = ps.GetPowerSupplyVoltage();
                double offset = (dT1 - dPowerSupply) / dAmpFactor;
                outputVpp = dT3 / dAmpFactor;
                if (m_mf.GetPowerSupply().IsSg3020())
                {
                    outputVpp *= 2;
                    offset *= 2;
                }
                m_sgIf.Initialize();
                m_sgIf.SetCarrierFrequency(dHighFreq);
                m_sgIf.SetOffset(offset);
                m_sgIf.SetACPower(outputVpp, "VPP");
                m_sgIf.PowerOn();
                int n = Convert.ToInt32(dSweepTime * 1000) / 1000;
                for (int i = 0; i < n / 2; i++)
                {
                    if (backgroundWorker2.CancellationPending)
                        return;
                    System.Threading.Thread.Sleep(1000);
                    if (m_mf.GetPowerSupply().IsSg3020())
                        offset += 2 * ((dT2 + dT3 / 2 - dT1) / dAmpFactor) * 2 * 1 / n;
                    else
                        offset += ((dT2 + dT3 / 2 - dT1) / dAmpFactor) * 2 * 1 / n;
                    m_sgIf.SetOffset(offset);
                    //backgroundWorker1.ReportProgress(++iTotalTime);
                }
                for (int i = 0; i < n / 2; i++)
                {
                    if (backgroundWorker2.CancellationPending)
                        return;
                    System.Threading.Thread.Sleep(1000);
                    if (m_mf.GetPowerSupply().IsSg3020())
                        offset += 2 * ((dT1 - dT2 - dT3 / 2) / dAmpFactor) * 2 * 1 / n;
                    else
                        offset += ((dT1 - dT2 - dT3 / 2) / dAmpFactor) * 2 * 1 / n;
                    m_sgIf.SetOffset(offset);
                    //backgroundWorker1.ReportProgress(++iTotalTime);
                }
                m_sgIf.PowerOff();
            }

            
        }

        private void backgroundWorker3_DoWork(object sender, DoWorkEventArgs e)
        {
            var dTmpr = Convert.ToDouble(tempetureList[0]);
            //System.Threading.Thread.Sleep(2000);
            while (true)
            {
                if (backgroundWorker3.CancellationPending)
                    return;
                double tmpr = stTestDevices.tmprChamberIf.GetCurTmpr();

                this.Invoke(new MethodInvoker(delegate
                {
                    //nudCurTempr.Value = Convert.ToDecimal(tmpr);
                }));

                if (backgroundWorker3.CancellationPending)
                    return;

                if (Math.Abs(tmpr - dTmpr) <= 0.2)
                {
                    break;
                }
                else
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }
        int tindex;
        private void backgroundWorker3_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            timer3.Interval = 10000;
            tindex = 0;
            timerProgress.Start();
            timer3.Start();
            timer2.Start();
            tindex = 1;
            System.Threading.Thread.Sleep(1000);
            //lvcsForm.Start(m_mf, m_tv, stTestDevices, stOscCalParms.strTriggerType, isQuiescentWithTempr, _mutex);
        }
        Mutex _mutex = new Mutex();
        private void timer3_Tick(object sender, EventArgs e)
        {

            
            if (tindex > tempetureList.Count)
            {
                timer3.Stop();
                //_mutex.WaitOne();
                stTestDevices.tmprChamberIf.TurnOff();
                //_mutex.ReleaseMutex();
            }
            else if (tindex == tempetureList.Count)
            {
            }
            else
            {
                var dtempr = Convert.ToDouble(tempetureList[tindex]);
                //_mutex.WaitOne();
                stTestDevices.tmprChamberIf.SetTmpr(dtempr);
                //_mutex.ReleaseMutex();
                tindex++;
            }
        }
    }
}