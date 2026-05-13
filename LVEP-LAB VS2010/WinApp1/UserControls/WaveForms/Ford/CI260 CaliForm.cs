using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using DriverIf;
using LFILAB;
using LFILAB.Devices;

namespace LFILAB.WaveForms
{
    public partial class CI260_CaliForm : Form
    {
        FordV3CI260VoltageDropoutImmunityTest m_CI260;
        double m_dAttn = 0.1;
        double m_dSampleRate;
        double dTargetV = 13.5;
        double dActualV = -1;
        MainForm m_mf;
        TreeView m_tv;
        double dMaxV = 4.9;
        double dMinV = -5;
        string hw_Name;
        public CI260_CaliForm(FordV3CI260VoltageDropoutImmunityTest ci260, MainForm mf, TreeView tv, double dSampleRate, string hwName)
        {
            InitializeComponent();

            m_CI260 = ci260;
            m_mf = mf;
            m_tv = tv;
            m_dSampleRate = dSampleRate;
            hw_Name = hwName;
        }

        int iSGPoewrPort;
        SgIf m_sgIf;
        MonitorIf m_monIf;
        structTestDevices stTestDevices;
        private bool LoadDevices()
        {
            string name = "";
            WaveUtils.LoadTestDevices(m_mf, hw_Name, "", true, false, false, ref stTestDevices);
            WaveUtils.InitTestDevices(stTestDevices, new structOscCalParms(), -40, 40);
            //GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            //gcf.LoadGlobalCfg();
            //string sgTmpl = gcf.GetSGTmpl();
            //iSGPoewrPort = gcf.GetSGPOwerPort();
            //SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            //sgf.LoadSignalGenerator(sgTmpl);
            //structComm st = new structComm();
            //sgf.GetCommParms(ref st);
            //m_sgIf = Drivers.LoadSGDriver(st);
            m_sgIf = stTestDevices.sgIf;
            try
            {
                m_sgIf.Write("*IDN?\n");
                m_sgIf.Read("");
            }
            catch
            {
                MessageBox.Show("Signal Generator not online!");
                return false;
            }

            //string oscTmpl = gcf.GetOscilloscopeTmpl();
            //OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
            //of.LoadOcsilloscope(oscTmpl);
            //structComm stComm = new structComm();
            //of.GetCommParms(ref stComm);
            //m_monIf = Drivers.LoadMonitorDriver(ref stComm);
            m_monIf = stTestDevices.monIf_Voltage;
            try
            {
                m_monIf.Write("*IDN?\n");
                m_monIf.Read("");
            }
            catch
            {
                MessageBox.Show("Oscilloscope not online!");
                return false;
            }

            return true;
        }

        SimpleTable stbl_100US_A, stbl_100US_B, stbl_100US_C, stbl_100US_D;
        ArrayList al_100US_A, al_100US_B, al_100US_C, al_100US_D;

        ArrayList alAnyWaves, alAnyWaveNames;

        ArrayList alPlayWaveNames = new ArrayList();
        ArrayList alPlayRepeatTimes = new ArrayList();
        ArrayList alPlayMarkPoints = new ArrayList();

        private void StartWaveForm( double dAttn)
        {
            stbl_100US_A = m_CI260.GetWaveData_2(100, "A"); // us
            stbl_100US_B = m_CI260.GetWaveData_2(100, "B"); // us
            stbl_100US_C = m_CI260.GetWaveData_2(100, "C"); // us
            stbl_100US_D = m_CI260.GetWaveData_2(100, "D"); // us

            al_100US_A = new ArrayList();
            al_100US_B = new ArrayList();
            al_100US_C = new ArrayList();
            al_100US_D = new ArrayList();

            m_CI260.SetValue(stbl_100US_A, ref al_100US_A);
            m_CI260.SetValue(stbl_100US_B, ref al_100US_B);
            m_CI260.SetValue(stbl_100US_C, ref al_100US_C);
            m_CI260.SetValue(stbl_100US_D, ref al_100US_D);

            alAnyWaves = new ArrayList();
            alAnyWaveNames = new ArrayList();
            alAnyWaves.Add(al_100US_A);
            alAnyWaves.Add(al_100US_B);
            alAnyWaves.Add(al_100US_C);
            alAnyWaves.Add(al_100US_D);
            alAnyWaveNames.Add("wavea");
            alAnyWaveNames.Add("waveb");
            alAnyWaveNames.Add("wavec");
            alAnyWaveNames.Add("waved");

            if (cbxWaveForm.Text.StartsWith("WaveA"))
            {
                alPlayWaveNames.Add("wavea");
            }
            else if (cbxWaveForm.Text.StartsWith("WaveB"))
            {
                alPlayWaveNames.Add("waveb");
            }
            else if (cbxWaveForm.Text.StartsWith("WaveC"))
            {
                alPlayWaveNames.Add("wavec");
            }
            else if (cbxWaveForm.Text.StartsWith("WaveD"))
            {
                alPlayWaveNames.Add("waved");
            }
            alPlayRepeatTimes.Add(1);
            alPlayMarkPoints.Add(10);

            if (!LoadDevices())
                return;

            dTargetV = Convert.ToDouble(nudTargetLevel.Value);
            //if (m_sgIf.GetMyName() == "ESC3020")
            //{
            //    dTargetV *= 2;
            //}
            //dTargetV *= 2;
            m_sgIf.Initialize();
            m_sgIf.SetSequence("MySequence", m_dSampleRate, alAnyWaves, alAnyWaveNames,
                    alPlayWaveNames, alPlayRepeatTimes, alPlayMarkPoints);

            m_sgIf.SetACPower(2 * dAttn * dTargetV, "VPP");
            m_sgIf.PowerOn();

            m_monIf.Write("STAT:PRES");
            m_monIf.Write("TIMebase:SCALe " + tbTimebaseScale.Text);//s/div
            m_monIf.Write("CHANnel" + cmbLevelChanel.Text + ":SCALe " + tbVerticalScale.Text);//v/div

            m_monIf.Write("TIMebase:POSition " + tbTimebasePostion.Text);
            m_monIf.Write("CHANnel" + cmbLevelChanel.Text + ":POSition " + tbVerticalPostion.Text);

            m_monIf.Write("RUN");

            backgroundWorker1.RunWorkerAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            System.Threading.Thread.Sleep(3000);
            m_monIf.Write("STOP");
            m_sgIf.PowerOff();
            System.Threading.Thread.Sleep(500);

            m_monIf.Write("MEAS:MAIN VPP");
            m_monIf.Write("MEAS ON");
            m_monIf.Write("MEAS:RES:ACT?");
            string str = m_monIf.Read("");
            dActualV = Convert.ToDouble(str);
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            tbActualV.Text = dActualV.ToString();
            double diff = 20 * Math.Log10(dActualV / dTargetV);
            if (Math.Abs(diff) <= 0.3)
            {
                MessageBox.Show("Done!");
                return;
            }

            if (Math.Abs(dActualV) > 1000)
            {
                MessageBox.Show("Error!");
                return;
            }

            double verticalScale = Convert.ToDouble( tbVerticalScale.Text );
            if (dTargetV / dActualV > 1.5)
            {
                m_dAttn *= 1.5;
                verticalScale *= 1.5;
                if (m_dAttn * dTargetV >= dMaxV)
                {
                    MessageBox.Show("SG reaches maximum");
                    return;
                }
            }
            else if (dActualV / dTargetV > 1.5)
            {
                m_dAttn /= 1.5;
                verticalScale /= 1.5;
            }
            else
            {
                m_dAttn *= (dTargetV / dActualV);
                verticalScale *= (dTargetV / dActualV);
                if (m_dAttn * dTargetV >= dMaxV)
                {
                    MessageBox.Show("SG reaches maximum");
                    return;
                }
            }

            nudAttn.Value = Convert.ToDecimal(m_dAttn);
            tbVerticalScale.Text = verticalScale.ToString("#.##");
            StartWaveForm(m_dAttn);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            m_dAttn = Convert.ToDouble(nudInitialAttn.Value);
            StartWaveForm(m_dAttn);
        }
    }
}
