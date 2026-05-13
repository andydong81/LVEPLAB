using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using LFILAB.Devices;
using System.Collections;
using System.Threading;

namespace LFILAB
{
    public partial class AttenCailForm3020 : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        SgIf m_sgIf;
        MonitorIf m_monIf;
        Semaphore sem;

        int iOscPort = 0;
        double dTargetLevel;
        //double dCurFreq, dCurMeasureVpp, dCurSGLevel;
        //int iCurFreqIdx;
        double dMaxSGLevel = 10;
        double dLastDiff, dDiff;
        int iUnstableTimes;
        double dLowerTorlarance, dUpperTorlarance;
        double dProbeScale;

        public int iInternalPort { get; set; }
        public int dMaxSG { get; set; }

        public AttenCailForm3020(double maxSGLevel, SgIf sg, MonitorIf monIf, double probeScale, string coupleMode)
        {
            InitializeComponent();
            dMaxSGLevel = maxSGLevel;
            m_sgIf = sg;
            m_monIf = monIf;
            nudProbeScale.Value = Convert.ToDecimal(probeScale);
            tbCoupleMode.Text = coupleMode;
            m_monIf.Initialize();

            //sem = new Semaphore(1, 1);

        }
        ArrayList alsgVol = new ArrayList();
        ArrayList alreadVol = new ArrayList();

        bool bStop = false;
        int icount;
        private void btnStart_Click(object sender, EventArgs e)
        {
            DialogResult drslt = MessageBox.Show("在校准功放倍数前，请取下样件，功放输出端为空载或者带其他负载", "提示", MessageBoxButtons.OKCancel);

            if (drslt == DialogResult.Cancel)
            {
                return;
            }
            if (!LoadSGPower())
            {
                MessageBox.Show("信号源不在线，请在全局设置中重新配置信号源！");
                return;
            }


            if (!LoadOsc())
            {
                MessageBox.Show("示波器不在线，请在全局设置中重新配置示波器！");
                return;
            }
            dLastDiff = 0;//上一次差值
            dDiff = 0;//差值
            iUnstableTimes = 0;//不稳定次数
            bStop = false;
            icount = 0;

            dProbeScale = Convert.ToDouble(nudProbeScale.Value);//探针比例系数
            m_monIf.SetOcsilloscope(iOscPort, true, "V", dProbeScale);//

            if (tbCoupleMode.Text.StartsWith("AC"))//设置示波器为AC耦合模式
            {
                m_monIf.SetMode("AC");
            }
            else
            {
                if (tbCoupleMode.Text.Contains("HighZ"))
                {
                    m_monIf.SetMode("DCL");//dc高阻耦合
                  //  m_monIf.SetMode("DC");
                }
                else
                {
                    m_monIf.SetMode("DCL");//dc高阻耦合
                    //m_monIf.SetMode("DC");
                }

            }

            ArrayList alParmName = new ArrayList();
            ArrayList alParm = new ArrayList();
            alParmName.Add("PROBECONF");
            alParm.Add("V," + dProbeScale.ToString());
            alParmName.Add("MEASUREUNIT");
            alParm.Add("Vpp");
            m_monIf.SetParms(iOscPort, alParmName, alParm); //设置示波器的参数

            m_sgIf.Initialize();
            m_sgIf.PowerOn();//打开信号源
            if (alsgVol.Count > 0)
            {
                alsgVol.Clear();
            }
            if (alreadVol.Count > 0)
            {
                alreadVol.Clear();
            }

            alsgVol = new ArrayList();
            alsgVol.Add(0.1);
            alsgVol.Add(0.2);
            alsgVol.Add(0.3);
            alsgVol.Add(0.4);
            alsgVol.Add(0.5);
            alsgVol.Add(0.6);
            alsgVol.Add(0.7);
            alsgVol.Add(0.8);
            //alsgVol.Add(0.9/3);
            //alsgVol.Add(1/3);

           // m_sgIf.SetDCOffset(Convert.ToDouble(alsgVol[0]));
            m_sgIf.Write(SetPower(Convert.ToDouble(alsgVol[0]),0));
            backgroundWorker1.RunWorkerAsync();//开始执行后台操作
            btnStart.Text = "Stop";

            progressBar1.Maximum = 10;
            progressBar1.Value = 0;//初始值


        }
        public string SetPower(double dv1, double dv2)
        {
            double dpower1 = dv1 / 3;
            double dpower2 = dv2 / 3;
            string strPower1 = dpower1.ToString("0.000");
            string strPower2 = dpower2.ToString("0.000");
            string strCommand = "SetOut " + strPower1 + " " + strPower2 + "\r";
            return strCommand;
        }
        public void CailVol(object al)
        {
            //sem.WaitOne();
            //ArrayList alVol = al as ArrayList;


            //sem.Release();

        }

        private bool LoadSGPower()
        {
            if (m_sgIf != null)
            {
                return true;
            }
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);//new globlecfgform 
            gcf.LoadGlobalCfg();//get globlecfgform message
            string sgTmpl = gcf.GetSGPowerTmpl();//get message  text name
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();//instantiation devices form
            sgf.LoadSignalGenerator(sgTmpl);//get devices message 
            structComm st = new structComm(); //new Structcomm form
            sgf.GetCommParms(ref st);//get commparm message 
            m_sgIf = Drivers.LoadSGDriver(st); // instantiation interface devices drivers
            iInternalPort = gcf.GetSGPOwerPort();//get interalport number
            try
            {
                m_sgIf.Write("*IDN?");
                m_sgIf.Read("");
                if (st.strDriverName.StartsWith("SDG2042X"))
                    dMaxSG = 10;
                else if (st.strDriverName.StartsWith("Angilent33500B"))
                    dMaxSG = 5;
                return true;
            }
            catch
            {
                return false;
            }
        }


        private bool LoadOsc()
        {
            if (m_monIf != null)
            {
                return true;
            }
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            gcf.LoadGlobalCfg();
            string strOsc = gcf.GetOscilloscopeTmpl();
            OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
            of.LoadOcsilloscope(strOsc);
            structComm st = new structComm();
            of.GetCommParms(ref st);
            m_monIf = Drivers.LoadMonitorDriver(ref st);

            if (m_monIf == null)
            {
                MessageBox.Show("Oscilloscope loading failed");
                return false;
            }
            if (m_monIf.Online() != "")
            {
                MessageBox.Show("Oscilloscope not online");
                return false;
            }

            return true;
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            btnStart.Text = "Start";
            bStop = true;
            m_sgIf.PowerOff();

            backgroundWorker1.WorkerSupportsCancellation = true;
            backgroundWorker1.CancelAsync();
        }

        public double GetV()
        {
            return 1;
        }

        public double GetProbeAttn()
        {
            return Convert.ToDouble(nudSGAttn.Value);
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            System.Threading.Thread.Sleep(100);
            ArrayList al = new ArrayList();
            ArrayList alAver = new ArrayList();
            if (backgroundWorker1.CancellationPending)
            {
                e.Cancel = true;
                return;
            }
            for (int i = 0; i < 6; i++)
            {
                al.Add(m_monIf.GetVoltage(iOscPort));
                System.Threading.Thread.Sleep(200);
            }
            al.RemoveAt(0);
            al.RemoveAt(al.Count - 1);
            double dall = 0;
            for (int i = 0; i < al.Count; i++)
            {
                dall += Convert.ToDouble(al[i]);
            }
            alreadVol.Add(dall / al.Count);
            this.Invoke(
                (MethodInvoker)delegate
                {
                    tbCurrentSGVpp.Text = alsgVol[icount].ToString();
                    tbCurMeasuredVpp.Text = alreadVol[icount].ToString();
                });

        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (bStop)
            {
                btnStart.Text = "Start";
                bStop = false;
                m_sgIf.Write(SetPower(0, 0));
                return;
            }
            icount++;
            progressBar1.Value++;
            if (icount > 7)
            {
                ArrayList alfactor = new ArrayList();
                for (int i = 0; i < alsgVol.Count-1; i++)
                {

                    alfactor.Add((Convert.ToDouble(alreadVol[i + 1]) - Convert.ToDouble(alreadVol[i] )) / (Convert.ToDouble(alsgVol[i+1])-Convert.ToDouble(alsgVol[i])));
                }
                double factor = 0;
                for (int i = 0; i < alfactor.Count; i++)
                {
                    factor += Convert.ToDouble(alfactor[i]);
                }
                factor /= alfactor.Count;

                nudSGAttn.Value = Convert.ToDecimal(factor);

                //m_sgIf.SetDCOffset (Convert.ToDouble (nudV.Value /nudSGAttn .Value ));

                btnStart.Text = "Start";
                m_sgIf.PowerOff();
                MessageBox.Show("Done!");
                backgroundWorker1.CancelAsync();
                return;
            }
            m_sgIf.Write(SetPower(Convert.ToDouble(alsgVol[icount]), 0));
            //m_sgIf.SetDCOffset(Convert.ToDouble(alsgVol[icount]));
            backgroundWorker1.RunWorkerAsync();
        }

        public double GetAtten()
        {
            return Convert.ToDouble(nudSGAttn.Value);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.OK;
        }

        private void AttenCailForm_Load(object sender, EventArgs e)
        {

        }


    }
}