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
using LFILAB.Devices;
using LFILAB.WaveForms;
namespace LFILAB
{
    public partial class RippleImmunity : Form
    {
        Form[] performanceForms;
        PerformanceChart[] performanceCharts;
        List<MonitorIf> alMonIfs;
        MainForm m_mf;
        TreeView m_tv;
        //BackgroundWorker backgroundWorker1;
        bool bStop = false;
        long lStartTicks;
        bool bDisplayXasFreq = false;
        structComm stComm_V, stComm_I;
        SgIf m_sgIf;
        MonitorIf m_monIf_V;
        int iOscPort_V = 0;
        MonitorIf m_monIf_I;
        int iOscPort_I = 0;
        List<double[]> freqList;
        structTestDevices stTestDevices;
        public RippleImmunity(MainForm mf, TreeView tv, string hwName, List<double[]> freqListIn)
        {
            InitializeComponent();
            alMonIfs = new List<MonitorIf>();
            WaveUtils.LoadTestDevices(mf, hwName, "", true, true, false, ref stTestDevices);
            WaveUtils.InitTestDevices(stTestDevices, new structOscCalParms(), -40, 40);
            m_monIf_V = stTestDevices.monIf_Voltage;
            //if (m_monIf_V == null || m_monIf_V.Initialize() != "")
            //{
            //    MessageBox.Show("Monitor for voltage not online");
            //    return;
            //}
            iOscPort_V = stTestDevices.iVoltageInternalPort;

            m_monIf_I = stTestDevices.monIf_Current;
            if (m_monIf_I == null || m_monIf_I.Initialize() != "")
            {
                MessageBox.Show("Monitor for current not online");
                return;
            }
            iOscPort_I = stTestDevices.iCurrentInternalPort;
            m_sgIf = stTestDevices.sgIf;
            m_monIf_V.SetCoupleMode(stTestDevices.iVoltageInternalPort, "AC 1MΩ");
            m_monIf_V.SetCoupleMode(stTestDevices.iCurrentInternalPort, "AC 1MΩ");
            m_monIf_V.Initialize();
            m_monIf_I.Initialize();
           
            this.IsMdiContainer = true;
            m_mf = mf;
            m_tv = tv;
            freqList = freqListIn;
            //OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
            //osc.LoadOcsilloscope(strOsc_V);
            //stComm_V = new structComm();
            //osc.GetCommParms(ref stComm_V);
            //m_monIf_V = Drivers.LoadMonitorDriver(ref stComm_V);
            //if (m_monIf_V == null || m_monIf_V.Initialize() != "")
            //{
            //    MessageBox.Show("Monitor for voltage not online");
            //    return;
            //}
            //iOscPort_V = stComm_V.iInternalPort;
            //osc.LoadOcsilloscope(strOsc_I);
            //stComm_I = new structComm();
            //osc.GetCommParms(ref stComm_I);
            //m_monIf_I = Drivers.LoadMonitorDriver(ref stComm_I);
            //if (m_monIf_I == null || m_monIf_I.Initialize() != "")
            //{
            //    MessageBox.Show("Monitor for current not online");
            //    return;
            //}
            //iOscPort_I = stComm_I.iInternalPort;
            //m_monIf_V.Initialize();
            //m_monIf_I.Initialize();
            //dcb_adjust
            //m_monIf_V.Initialize(iOscPort_V);
            //m_monIf_I.Initialize(iOscPort_I);
            //for (int i = 0; i < stComm_V.alParmNames.Count; i++)
            //{
            //    if (stComm_V.alParmNames[i].ToString() == "CoupleMode" && stComm_V.alParms[i].ToString().Contains("DC"))
            //    {
            //        stComm_V.alParmNames.Add("ChannelScale");
            //        stComm_V.alParms.Add("2");
            //        stComm_V.alParmNames.Add("Offset");
            //        stComm_V.alParms.Add("15.5");
            //        break;
            //    }
            //}
            //for (int i = 0; i < stComm_I.alParmNames.Count; i++)
            //{
            //    if (stComm_I.alParmNames[i].ToString() == "CoupleMode" && stComm_I.alParms[i].ToString().Contains("DC"))
            //    {
            //        stComm_I.alParmNames.Add("ChannelScale");
            //        stComm_I.alParms.Add("0.2");
            //        stComm_I.alParmNames.Add("Offset");
            //        stComm_I.alParms.Add("0.3");
            //        break;
            //    }
            //}
            //for (int i = 0; i < stComm_V.alParmNames.Count; i++)
            //{
            //    if (stComm_V.alParmNames[i].ToString() == "CoupleMode" && stComm_V.alParms[i].ToString().Contains("DC"))
            //    {
            //        stComm_V.alParmNames.Add("ChannelScale");
            //        stComm_V.alParms.Add("2");
            //        stComm_V.alParmNames.Add("Offset");
            //        stComm_V.alParms.Add("15.5");
            //        break;
            //    }
            //}
            ////if (stComm_V.strCoupleMode.Contains("DC"))
            //{
            //    stComm_V.alParmNames.Add("Offset");
            //    stComm_V.alParms.Add("15.5");
            //}
            ////if (stComm_I.strCoupleMode.Contains("DC"))
            //{
            //    stComm_I.alParmNames.Add("Offset");
            //    stComm_I.alParms.Add("15.5");
            //}
            m_monIf_V.SetParms(iOscPort_V, stComm_V.alParmNames, stComm_V.alParms);
            m_monIf_I.SetParms(iOscPort_I, stComm_I.alParmNames, stComm_I.alParms);
            alMonIfs.Add(m_monIf_V);
            alMonIfs.Add(m_monIf_I);
            performanceForms = new Form[2];


            performanceCharts = new PerformanceChart[2];
            for (int i = 0; i < 1; i++)
            {
                performanceForms[i] = new Form();
                performanceForms[i].ShowIcon = false;
                performanceForms[i].MdiParent = this;
                performanceCharts[i] = new PerformanceChart(m_mf, m_tv);
                performanceCharts[i].SetXCaption("Frequency(Hz)");
                performanceCharts[i].SetFrequencyRange(freqListIn[0][0] * 1000000, freqListIn[freqListIn.Count - 1][0] * 1000000, true);
                performanceCharts[i].SetYCaption(alMonIfs[0].GetMyName() + "(" + "Vpp" + ")");

                performanceCharts[i].InitLines(2);
                performanceCharts[i].SetYCaptionRight(alMonIfs[1].GetMyName() + "(" + "Ipp" + ")");
                performanceCharts[i].SelectRightAxes(1);
                performanceCharts[i].SetLineTitle(0, m_monIf_V.GetMyName());
                performanceCharts[i].SetLineTitle(1, m_monIf_I.GetMyName());

                performanceCharts[i].Dock = DockStyle.Fill;
                performanceCharts[i].bDisplayXasFreq = bDisplayXasFreq;
                performanceForms[i].Controls.Add(performanceCharts[i]);
                //performanceForms[i].Dock = DockStyle.Fill;
                performanceForms[i].Show();
            }

            this.Hide();

        }

        public void DisplayXAsFreq(bool b1)
        {
            bDisplayXasFreq = b1;
        }


        WaveForm m_wf;
        int iFreqIdx = 0;
        public void Start(WaveForm wf)
        {
            bStop = false;
            lStartTicks = DateTime.Now.Ticks;
            m_wf = wf;

            m_sgIf.Initialize();
            iFreqIdx = 0;
            double dCurFreq = freqList[iFreqIdx][0];
            m_sgIf.SetCarrierFrequency(dCurFreq);
            double level = freqList[iFreqIdx][1];
            m_sgIf.SetACPower(level, "Vpp");
            double dwellTime = freqList[iFreqIdx][2];
            timer1.Interval = Convert.ToInt32(dwellTime * 1000);
            m_sgIf.PowerOn();
            timer1.Start();
            System.Threading.Thread.Sleep(100);
            m_monIf_V.SetFrequency(iOscPort_V, dCurFreq);//设置示波器频率
            var dCurMeasureVpp = m_monIf_V.GetLevel(iOscPort_V);//读取示波器测量的电压
            dCurMeasureVpp = Units.UnitConvert(dCurMeasureVpp, m_monIf_V.GetUnit(), "Vpp");
            performanceCharts[0].AddPoint(0, dCurFreq * 1000000, dCurMeasureVpp);
            m_monIf_I.SetFrequency(iOscPort_I, dCurFreq);
            var dCurMeasuredIpp = m_monIf_I.GetLevel(iOscPort_I);
            dCurMeasuredIpp = Units.UnitConvert(dCurMeasuredIpp, m_monIf_I.GetUnit(), "dBµV");
            dCurMeasuredIpp += Utils.CalculateY(dCurFreq, stComm_I.stblFactor);
            dCurMeasuredIpp = Units.UnitConvert(dCurMeasuredIpp, "dBµA", "Ipp");
            performanceCharts[0].AddPoint(1, dCurFreq * 1000000, dCurMeasuredIpp);
   
        }

        public void Resume()
        {
            bStop = false;
            timer1.Start();
        }

        public void Stop()
        {
            bStop = true;
            timer1.Stop();
            m_sgIf.PowerOff();
            m_sgIf.PowerOff_Port2();
        }

        public void Layout()
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void exportDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folder = new FolderBrowserDialog();
            if (folder.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string path = folder.SelectedPath;
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                Save(path);
            }
        }

        public void Save(string path)
        {
            for (int i = 0; i < 1; i++)
            {
                Steema.TeeChart.TChart chart1 = performanceCharts[i].tChart1;
                chart1.Export.Image.JPEG.Width = 600;
                chart1.Export.Image.JPEG.Height = 280;
                DateTime dt = DateTime.Now;
                string strDateTime = dt.ToString("yyyy_MM_dd_HH_mm_ss");
                chart1.Export.Image.JPEG.Save(path + "\\" + strDateTime + "Performance" + (i+1) + ".jpg");

                ArrayList alLines = performanceCharts[0].GetLines();
                int num = 100000000;
                for (int j = 0; j < 2; j++)
                {
                    Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alLines[j];
                    num = Math.Min(num, line1.Count);
                }
                StreamWriter sw = new StreamWriter(path + "\\" + strDateTime + "Performance" + (i + 1) + ".csv", false, Encoding.Unicode);
                string[] strs = new string[alLines.Count + 2];
                strs[0] = "Frequency(Hz)";
                strs[1] = alMonIfs[0].GetMyName() + "(" + "Vpp" + ")";
                strs[2] = alMonIfs[1].GetMyName() + "(" + "Ipp" + ")";
                strs[3] = "Power" + "(" + "W" + ")";
                sw.WriteLine(string.Join("\t", strs));
                
                for (int j = 0; j < num; j++)
                {
                    Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alLines[0];
                    strs[0] = line1.XValues[j].ToString();
                    for (int k = 0; k < 2; k++)
                    {
                        line1 = (Steema.TeeChart.Styles.FastLine)alLines[k];
                        strs[k + 1] = line1.YValues[j].ToString();
                    }
                    double irms = Units.UnitConvert(Convert.ToDouble(strs[2]), "Ipp", "A");
                    double vrms = Units.UnitConvert(Convert.ToDouble(strs[1]), "Vpp", "V");
                    strs[3] = (irms * vrms).ToString();
                    sw.WriteLine(string.Join("\t", strs));
                }
                sw.Close();
            }        
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            iFreqIdx++;
            if (iFreqIdx >= freqList.Count)
            {
                timer1.Stop();
                MessageBox.Show("Test Done.");
                m_wf.Finish();
                //Save(m_wf.GetSaveDir());
                return;
            }
            double dCurFreq = freqList[iFreqIdx][0];
            m_sgIf.SetCarrierFrequency(dCurFreq);
            double level = freqList[iFreqIdx][1];
            m_sgIf.SetACPower(level, "Vpp");
            double dwellTime = freqList[iFreqIdx][2];
            timer1.Interval = Convert.ToInt32(dwellTime * 1000);
            System.Threading.Thread.Sleep(100);
            m_monIf_V.SetFrequency(iOscPort_V, dCurFreq);//设置示波器频率
            var dCurMeasureVpp = m_monIf_V.GetLevel(iOscPort_V);//读取示波器测量的电压
            dCurMeasureVpp = Units.UnitConvert(dCurMeasureVpp, m_monIf_V.GetUnit(), "Vpp");
            performanceCharts[0].AddPoint(0,dCurFreq * 1000000, dCurMeasureVpp);
            m_monIf_I.SetFrequency(iOscPort_I, dCurFreq);
            var dCurMeasuredIpp = m_monIf_I.GetLevel(iOscPort_I);
            dCurMeasuredIpp = Units.UnitConvert(dCurMeasuredIpp, m_monIf_I.GetUnit(), "dBµV");
            dCurMeasuredIpp += Utils.CalculateY(dCurFreq, stComm_I.stblFactor);
            dCurMeasuredIpp = Units.UnitConvert(dCurMeasuredIpp, "dBµA", "Ipp");
            performanceCharts[0].AddPoint(1, dCurFreq * 1000000, dCurMeasuredIpp);
        }
    }
}
