using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using System.IO;
using System.Collections;
using LFILAB.Devices;
using LFILAB.HwSetup;
namespace LFILAB
{
    public partial class RippleTestForm : Form
    {
        public delegate void ExitTest(object sender, EventArgs e);  //定义委托   
        public event ExitTest OnExitTest;  //此委托类型类型的事件

        string m_strVMon, m_strIMon;
        structMonitor m_stMon_V, m_stMon_I;
        string m_strVUnit, m_strIUnit;
        MonitorIf monIf_V, monIf_I;
        SgIf sgIf;
        DataGridView m_dgvCurrentLimit;
        DataGridView m_dgvVoltageLimit;
        int m_iDwellTime;
        SimpleTable stblFreq;
        double m_dUpperLimit;
        double m_dLowerLimit;
        double m_dStartLevel;
        double m_dIncreaseLevel;
        double m_dMaxSGLevel;
        double m_dDecreaseStepAfterNextFreq;
        MainForm m_mf;
        TreeView m_tv;
        EMSChart chartSG, chartVoltage, chartCurrent, chartR;
        double m_dStartFreq, m_dStopFreq;
        Timer timer1;
        bool m_bHighZ;
        DataGridView dgvFullData, dgvPreviewData;
        BackgroundWorker bWorkerDwell;
        public RippleTestForm(MainForm mf, TreeView tv,
                               string strVMonDev, string strIMonDev,
                               DataGridView dgvCurrentLimit, string strCurrentUnit,
                               ArrayList alFreq, DataGridView dgvVoltageLimit, string strVotageLimit,
                               double dDwellTime,
                               double dLowerLimit, double dUpperLimit,
                               double dStartLevel, double dIncreaseLevel,
                               double dMaxSGLevel, bool bHighZ,
                               double dDecreaseStepAfterNextFreq)
        {
            InitializeComponent();
            m_mf = mf;
            m_tv = tv;
            m_strVMon = strVMonDev;
            m_strIMon = strIMonDev;

            m_strVUnit = strVotageLimit;
            m_strIUnit = strCurrentUnit;
            m_dgvCurrentLimit = dgvCurrentLimit;
            m_dgvVoltageLimit = dgvVoltageLimit;
            m_HardWareName = strVMonDev;
            stblFreq = new SimpleTable(2);
            double preFreq = -1;
            for (int i = 0; i < alFreq.Count; i++)
            {
                double freq = Math.Round((double)alFreq[i] / 1E+6, 8);
                if (preFreq == freq)
                    continue;

                ArrayList al = GetTargets(freq, dgvVoltageLimit);
                for (int k = 0; k < al.Count; k++)
                {
                    stblFreq.AddRow(freq, (double)al[k]);
                }
                preFreq = freq;
            }

            m_iDwellTime = Convert.ToInt32(dDwellTime * 1000);
            m_dUpperLimit = dUpperLimit;
            m_dLowerLimit = dLowerLimit;
            m_dStartLevel = dStartLevel;
            m_dIncreaseLevel = dIncreaseLevel;
            m_dMaxSGLevel = dMaxSGLevel;
            m_bHighZ = bHighZ;
            m_dDecreaseStepAfterNextFreq = dDecreaseStepAfterNextFreq;
            if (bHighZ)
                m_dMaxSGLevel = Math.Min(20, dMaxSGLevel);
            else
                m_dMaxSGLevel = Math.Min(10, dMaxSGLevel);

            m_dMaxSGLevel = Units.UnitConvert(m_dMaxSGLevel, "Vpp", "dBm");

            m_dStartFreq = Convert.ToDouble(stblFreq.GetValue(0, 0));
            m_dStopFreq = Convert.ToDouble(stblFreq.GetValue(stblFreq.RowCount - 1, 0));

            chartSG = new EMSChart();
            chartSG.SetXCaption("Frequency(Hz)");
            chartSG.SetYCaption("SG Level (Vpp)");
            chartSG.SetYAxis(20, 60, false);
            chartSG.SetYAxis(false);
            chartSG.SetFrequencyRange(m_dStartFreq, m_dStopFreq, true);
            //chartSG.ShowLegend(false);
            chartSG.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(chartSG, 0, 0);

            chartVoltage = new EMSChart();
            chartVoltage.SetXCaption("Frequency(Hz)");
            chartVoltage.SetYCaption("Ripple Level (" + m_strVUnit + ")");
            chartVoltage.SetYAxis(25, 25, false);
            chartVoltage.SetYAxis((dgvVoltageLimit.Columns[1].Tag == "LOG") ? true : false);
            chartVoltage.SetFrequencyRange(m_dStartFreq, m_dStopFreq, true);
            chartVoltage.ShowLegend(false);
            chartVoltage.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(chartVoltage, 0, 1);
            chartVoltage.AddLimitLine(dgvVoltageLimit, System.Drawing.Color.Red, "Ripple Voltage Limit", true);

            chartCurrent = new EMSChart();
            chartCurrent.SetXCaption("Frequency(Hz)");
            chartCurrent.SetYCaption("Current (" + m_strIUnit + ")");
            chartCurrent.SetYAxis(50, 50, false);
            chartCurrent.SetYAxis((dgvCurrentLimit.Columns[1].Tag == "LOG") ? true : false);
            chartCurrent.SetFrequencyRange(m_dStartFreq, m_dStopFreq, true);
            chartCurrent.ShowLegend(false);
            chartCurrent.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(chartCurrent, 1, 0);
            chartCurrent.AddLimitLine(dgvCurrentLimit, System.Drawing.Color.Red, "Current Limit", true);

            chartR = new EMSChart();
            chartR.SetXCaption("Frequency(Hz)");
            chartR.SetYCaption("Resistance (Ω)");
            chartR.SetYAxis(50, 49.99, false);
            chartR.SetYAxis(true);
            chartR.SetFrequencyRange(m_dStartFreq, m_dStopFreq, true);
            chartR.ShowLegend(false);
            chartR.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(chartR, 1, 1);

            lblTargetLevel.Text = "Target Level (" + m_strVUnit + ")";
            lblCurrentLimit.Text = "Current Limit (" + m_strIUnit + ")";
            lblRippleLevel.Text = "Ripple Level (" + m_strVUnit + ")";
            lblCurrent.Text = "Current (" + m_strIUnit + ")";

            timer1 = new Timer();
            timer1.Interval = 100;
            timer1.Tick += new EventHandler(timer1_Tick);

            bWorkerDwell = new BackgroundWorker();
            bWorkerDwell.DoWork += new DoWorkEventHandler(bWorkerDwell_DoWork);
            bWorkerDwell.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bWorkerDwell_RunWorkerCompleted);
            tbFreq.Text = "0.001";
        }

        structTestDevices stTestDevices;
        bool bMonI, bMonV, bCapture;
        string m_HardWareName;
        private bool LoadTestDevices()
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            //string name = (string)m_alHardware_Test[iSeqIdx];
            return WaveUtils.LoadTestDevices(m_mf, m_HardWareName, "", true, true, false, ref stTestDevices);
        }

        private ArrayList GetTargets(double dFreq, DataGridView dgv)
        {
            ArrayList al = new ArrayList();
            for (int i = 0; i < dgv.RowCount; i++)
            {
                double freq = Convert.ToDouble(dgv.Rows[i].Cells[0].Value);
                if (freq == dFreq)
                {
                    al.Add(Convert.ToDouble(dgv.Rows[i].Cells[1].Value));
                }
            }
            if (al.Count == 0)
            {
                double target = Utils.CalculateY(dFreq, dgv);
                al.Add(target);
                return al;
            }
            else if (al.Count == 1)
            {
                return al;
            }
            else
            {
                if ((double)al[0] == (double)al[1])
                {
                    al.RemoveAt(0);
                    return al;
                }
                else
                    return al;
            }
        }

        private MonitorIf LoadMonitor(string strMonitor, ref structMonitor st)
        {
            MonitorIf monIf = null;
            if (strMonitor.StartsWith(MainForm.strOcsilloscopeName))
            {
                strMonitor = strMonitor.TrimStart(MainForm.strOcsilloscopeName.ToCharArray());
                OcsilloscopeForm ocs = m_mf.GetOscilloscopeForm();
                ocs.LoadOcsilloscope(strMonitor);
                ocs.GetOcsilloscopeParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st.stComm);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(strMonitor + " load failed");
                    return null;
                }
                return monIf;
            }
            //else if (strMonitor.StartsWith(MainForm.strProbesName))
            //{
            //    strMonitor = strMonitor.TrimStart(MainForm.strProbesName.ToCharArray());
            //    ProbesForm pf = m_mf.GetProbesForm();
            //    pf.LoadProbes(strMonitor);
            //    pf.GetParms(ref st);
            //    monIf = Drivers.LoadMonitorDriver(ref st.stComm);
            //    if (monIf == null || monIf.Online() != "")
            //    {
            //        MessageBox.Show(strMonitor + " load failed");
            //        return null;
            //    }
            //    return monIf;
            //}
            else
            {
                MessageBox.Show(strMonitor + " not supported!");
                return null;
            }
        }

        private void LoadSG()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            gcf.LoadGlobalCfg();
            string strSGTmpl = gcf.GetSGTmpl();
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            sgf.LoadSignalGenerator(strSGTmpl);
            structComm stComm = new structComm();
            sgf.GetCommParms(ref stComm);
            sgIf = Drivers.LoadSGDriver(stComm);
            if (sgIf == null || sgIf.Initialize() != "")
            {
                sgIf = null;
                MessageBox.Show(strSGTmpl + " load failed!");
            }
            if (m_bHighZ)
                sgIf.SetImpedence(1E+6);
            else
                sgIf.SetImpedence(50);
        }

        System.Threading.Thread thread_1, thread_2;
        bool bMonitor1Done, bMonior2Done;
        double dLevel_1, dLevel_2;
        double dRawLevel_1, dRawLevel_2;
        double dCurFreq;
        double dSGLevel;
        double dVoltageLimit, dCurrentLimit;
        double dR;
        int iFreqIdx;
        bool bStop;

        private void Monitor1()
        {
            dRawLevel_1 = monIf_V.GetLevel(stTestDevices.iVoltageInternalPort);
            //dLevel_1 = Units.UnitConvert(dRawLevel_1, "V", "V");
            ////dLevel_1 = Units.UnitConvert(dRawLevel_1, monIf_V.GetUnit(), m_stMon_V.strFactorInputUnit);
            //if (m_stMon_V.stblFactor != null)
            //{
            //    double factor = Utils.CalculateY(dCurFreq, m_stMon_V.stblFactor);
            //    dLevel_1 += factor;
            //}
            //dLevel_1 = Units.UnitConvert(dLevel_1, m_stMon_V.strFactorOutputUnit, m_strVUnit);
            dLevel_1 = dRawLevel_1;
            bMonitor1Done = true;
        }

        private void Monitor2()
        {
            dRawLevel_2 = monIf_I.GetLevel(stTestDevices.iCurrentInternalPort);
            //dLevel_2 = Units.UnitConvert(dRawLevel_2, "V", "A");
            ////dLevel_2 = Units.UnitConvert(dRawLevel_2, monIf_I.GetUnit(), m_stMon_I.strFactorInputUnit);
            //if (m_stMon_I.stblFactor != null)
            //{
            //    double factor = Utils.CalculateY(dCurFreq, m_stMon_I.stblFactor);
            //    dLevel_2 += factor;
            //}
            //dLevel_2 = Units.UnitConvert(dLevel_2, m_stMon_I.strFactorOutputUnit, m_strIUnit);
            dLevel_2 = dRawLevel_2;
            bMonior2Done = true;
        }

        private DataGridView CreateDgv()
        {
            DataGridView dgv = new DataGridView();
            dgv.ColumnCount = 9;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;

            dgv.Columns[0].HeaderText = "No";
            dgv.Columns[1].HeaderText = "Frequency(MHz)";
            dgv.Columns[2].HeaderText = "SG Level(Vpp)";
            dgv.Columns[3].HeaderText = m_stMon_V.stComm.strDriverName + "-"
                                       + m_stMon_V.stComm.iInternalPort + "(" + monIf_V.GetUnit() + ")";
            dgv.Columns[4].HeaderText = "Ripple Voltage(" + m_strVUnit + ")";
            dgv.Columns[5].HeaderText = m_stMon_I.stComm.strDriverName + "-"
                                       + m_stMon_I.stComm.iInternalPort + "(" + monIf_I.GetUnit() + ")";
            dgv.Columns[6].HeaderText = "Current(" + m_strIUnit + ")";
            dgv.Columns[7].HeaderText = "Target Level (" + m_strVUnit + ")";
            dgv.Columns[8].HeaderText = "R(Ω)";

            return dgv;
        }

        private void AddData(DataGridView dgv)
        {
            string sgLevel = GetSG_Vpp(dSGLevel);
            dgv.Rows.Add(dgv.RowCount + 1, dCurFreq.ToString("#0.########"),
                          sgLevel,
                          dRawLevel_1.ToString("#0.######"), dLevel_1.ToString("#0.######"),
                          dRawLevel_2.ToString("#0.######"), dLevel_2.ToString("#0.######"),
                          dVoltageLimit.ToString("#0.######"),
                          dR.ToString("#0.######"));
        }

        private double GetCurrentLimit(double dFreq)
        {
            ArrayList al = new ArrayList();

            for (int i = 0; i < m_dgvCurrentLimit.RowCount; i++)
            {
                double freq = Convert.ToDouble(m_dgvCurrentLimit.Rows[i].Cells[0].Value);
                if (freq == dFreq)
                    al.Add(Convert.ToDouble(m_dgvCurrentLimit.Rows[i].Cells[1].Value));
            }
            if (al.Count == 1)
                return (double)al[0];
            else if (al.Count == 2)
            {
                return Math.Max((double)al[0], (double)al[1]);
            }

            return Utils.CalculateY(dFreq, m_dgvCurrentLimit);
        }

        private void StartMonitorThreads()
        {
            bMonitor1Done = false;
            bMonior2Done = false;
            System.Threading.Thread.Sleep(100);
            thread_1 = new System.Threading.Thread(Monitor1);
            thread_2 = new System.Threading.Thread(Monitor2);
            thread_1.Start();
            thread_2.Start();
            timer1.Start();
        }

        private double CalcDiff(double dTarget, double dLevel, string unit)
        {
            string strBasicUnit = Units.GetBasicUnit(unit);
            double dTarget1 = Units.UnitConvert(dTarget, unit, strBasicUnit);
            double dLevel1 = Units.UnitConvert(dLevel, unit, strBasicUnit);
            return dTarget1 - dLevel1;
        }

        private int iExceptionTimes;
        private double dDiff, dLastDiff;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!bMonitor1Done || !bMonior2Done)
                return;

            timer1.Stop();
            tbMon_V.Text = dRawLevel_1.ToString("#0.######");
            tbMon_I.Text = dRawLevel_2.ToString("#0.######");
            tbRippleLevel.Text = dLevel_1.ToString("#0.######");
            tbCurrent.Text = dLevel_2.ToString("#0.######");
            dR = Units.UnitConvert(dLevel_1, m_strVUnit, "V") / Units.UnitConvert(dLevel_2, m_strIUnit, "A");
            tbR.Text = dR.ToString("#0.######");

            AddData(dgvFullData);

            if (bStop)
            {
                sgIf.PowerOff();
                MessageBox.Show("Test interrupted");
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                return;
            }

            double dDiff1 = CalcDiff(dVoltageLimit, dLevel_1, m_strVUnit);
            double dDiff2 = CalcDiff(dCurrentLimit, dLevel_2, m_strIUnit);
            if (dDiff1 >= dDiff2)
            {
                dDiff = dDiff2;
            }
            else
            {
                dDiff = dDiff1;
            }

            if ((-dDiff >= m_dLowerLimit && -dDiff <= m_dUpperLimit) || iExceptionTimes >= 5)
            {
                if (iExceptionTimes >= 5)
                {
                    listBox1.Items.Add("Freq=" + dCurFreq.ToString() + " Expection");
                    SelectData();
                }
                bWorkerDwell.RunWorkerAsync();
                return;
            }

            if (dDiff > m_dIncreaseLevel)
            {
                dDiff = m_dIncreaseLevel;
            }
            if (dDiff * dLastDiff < 0)
            {
                iExceptionTimes++;
                dDiff /= 2;
            }

            dLastDiff = dDiff;

            if (dSGLevel + dDiff > m_dMaxSGLevel)
            {
                listBox1.Items.Add("Freq=" + dCurFreq.ToString() + " SG output overflow");
                bWorkerDwell.RunWorkerAsync();
                return;
            }
            dSGLevel += dDiff;
            monIf_V.Increase(m_stMon_V.stComm.iInternalPort, dDiff);
            sgIf.SetPower(dSGLevel, "dBm");
            tbSGLevel.Text = GetSG_Vpp(dSGLevel);
            StartMonitorThreads();
        }

        private string GetSG_Vpp(double sgLevel)
        {
            sgLevel = Units.UnitConvert(sgLevel, "dBm", "Vpp");
            return sgLevel.ToString("#0.######");
        }

        private void SelectData()
        {
            double margin1 = 10000, margin2 = 10000;
            int iRowIdx1 = -1, iRowIdx2 = -1;
            for (int i = 0; i < dgvFullData.RowCount; i++)
            {
                double freq = Convert.ToDouble(dgvFullData.Rows[i].Cells[1].Value);
                if (freq == dCurFreq)
                {
                    double level = Convert.ToDouble(dgvFullData.Rows[i].Cells[4].Value);
                    double margin = -CalcDiff(dVoltageLimit, level, m_strVUnit);
                    if (margin >= 0 && margin < margin1)
                    {
                        iRowIdx1 = i;
                        margin1 = margin;
                    }
                }
            }

            for (int i = 0; i < dgvFullData.RowCount; i++)
            {
                double freq = Convert.ToDouble(dgvFullData.Rows[i].Cells[1].Value);
                if (freq == dCurFreq)
                {
                    double level = Convert.ToDouble(dgvFullData.Rows[i].Cells[6].Value);
                    double margin = -CalcDiff(dCurrentLimit, level, m_strIUnit);
                    if (margin >= 0 && margin < margin2)
                    {
                        iRowIdx2 = i;
                        margin2 = margin;
                    }
                }
            }

            int iRowIdx = -1;
            if (iRowIdx1 < 0 && iRowIdx2 >= 0)
                iRowIdx = iRowIdx2;
            else if (iRowIdx1 >= 0 && iRowIdx2 < 0)
                iRowIdx = iRowIdx1;
            else if (iRowIdx1 >= 0 && iRowIdx2 >= 0)
            {
                iRowIdx = (margin1 < margin2) ? iRowIdx1 : iRowIdx2;
            }

            if (iRowIdx >= 0)
            {
                dSGLevel = Convert.ToDouble(dgvFullData.Rows[iRowIdx].Cells[2].Value);
                dRawLevel_1 = Convert.ToDouble(dgvFullData.Rows[iRowIdx].Cells[3].Value);
                dLevel_1 = Convert.ToDouble(dgvFullData.Rows[iRowIdx].Cells[4].Value);
                dRawLevel_2 = Convert.ToDouble(dgvFullData.Rows[iRowIdx].Cells[5].Value);
                dLevel_2 = Convert.ToDouble(dgvFullData.Rows[iRowIdx].Cells[6].Value);
                dR = Convert.ToDouble(dgvFullData.Rows[iRowIdx].Cells[8].Value);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!btnStart.Enabled)
                return;

            //m_stMon_V = new structMonitor();
            //monIf_V = LoadMonitor(m_strVMon, ref m_stMon_V);
            //if (monIf_V == null)
            //{
            //    return;
            //}
            //monIf_V.Initialize();
            ////monIf_V.Initialize(m_stMon_V.stComm.iInternalPort);

            //m_stMon_I = new structMonitor();
            //monIf_I = LoadMonitor(m_strIMon, ref m_stMon_I);
            //if (monIf_I == null)
            //{
            //    return;
            //}
            //monIf_I.Initialize();
            ////monIf_I.Initialize(m_stMon_I.stComm.iInternalPort);

            //LoadSG();
            //if (sgIf == null)
            //{
            //    return;
            //}
            if (!LoadTestDevices())
                return;
            structOscCalParms st1 = new structOscCalParms();
            WaveUtils.InitTestDevices(stTestDevices, st1, -10.0, 10.0);
            monIf_V = stTestDevices.monIf_Voltage;
            monIf_I = stTestDevices.monIf_Current;
            sgIf = stTestDevices.sgIf;
            if (sgIf == null || sgIf.Initialize() != "")
            {
                sgIf = null;
                MessageBox.Show("Signal generator load failed!");
            }
            stTestDevices.sgIf.SetImpedence(10000000);
            //monIf_V.SetOcsilloscope(m_stMon_V.stComm.iInternalPort, m_stMon_V.stComm.bUserOscProbeAttn,
            //                         m_stMon_V.stComm.strOscProbeUnit, m_stMon_V.stComm.dOscProbeAttn);
            monIf_V.SetCoupleMode(stTestDevices.iVoltageInternalPort, "AC 1MΩ");

            //monIf_I.SetOcsilloscope(m_stMon_I.stComm.iInternalPort, m_stMon_I.stComm.bUserOscProbeAttn,
            //                         m_stMon_I.stComm.strOscProbeUnit, m_stMon_I.stComm.dOscProbeAttn);
            monIf_I.SetCoupleMode(stTestDevices.iCurrentInternalPort, "AC 1MΩ");

            lblMon_V.Text = m_stMon_V.stComm.strDriverName + m_stMon_V.stComm.iInternalPort + "(" + monIf_V.GetUnit() + ")";
            lblMon_I.Text = m_stMon_V.stComm.strDriverName + m_stMon_I.stComm.iInternalPort + "(" + monIf_I.GetUnit() + ")";

            if (dgvPreviewData == null)
            {
                dgvPreviewData = CreateDgv();
                dgvPreviewData.Dock = DockStyle.Fill;
                tabControl1.TabPages[1].Controls.Clear();
                tabControl1.TabPages[1].Controls.Add(dgvPreviewData);
            }
            else
                dgvPreviewData.Rows.Clear();

            dgvFullData = CreateDgv();

            chartSG.ClearLine();
            chartVoltage.ClearLine();
            chartCurrent.ClearLine();
            chartR.ClearLine();

            iExceptionTimes = 0;
            dLastDiff = 0;
            bStop = false;
            iFreqIdx = 0;
            dCurFreq = Convert.ToDouble(stblFreq.GetValue(iFreqIdx, 0));
            dVoltageLimit = Convert.ToDouble(stblFreq.GetValue(iFreqIdx, 1));
            dCurrentLimit = GetCurrentLimit(dCurFreq);
            tbTargetLevel.Text = dVoltageLimit.ToString("#0.##");
            tbCurrentLimit.Text = dCurrentLimit.ToString("0.##");
            dSGLevel = m_dStartLevel;

            monIf_I.SetFrequency(m_stMon_I.stComm.iInternalPort, dCurFreq);
            monIf_V.SetFrequency(m_stMon_V.stComm.iInternalPort, dCurFreq);

            sgIf.SetCarrierFrequency(dCurFreq);
            sgIf.SetPower(dSGLevel, "dBm");
            sgIf.PowerOn();
            tbFreq.Text = dCurFreq.ToString("#0.########");
            tbSGLevel.Text = GetSG_Vpp(dSGLevel);
            StartMonitorThreads();

            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }

        private void bWorkerDwell_DoWork(object sender, DoWorkEventArgs e)
        {
            System.Threading.Thread.Sleep(m_iDwellTime);
        }
        private void bWorkerDwell_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            AddData(dgvPreviewData);
            double sgLevel = Units.UnitConvert(dSGLevel, "dBm", "Vpp");
            chartSG.AddNewPoint(dCurFreq, sgLevel, "SG Level", System.Drawing.Color.Blue);
            chartVoltage.AddNewPoint(dCurFreq, dLevel_1, "Votage", System.Drawing.Color.Blue);
            chartCurrent.AddNewPoint(dCurFreq, dLevel_2, "Current", System.Drawing.Color.Blue);
            chartR.AddNewPoint(dCurFreq, dR, "Resistance", System.Drawing.Color.Blue);

            if (bStop)
            {
                sgIf.PowerOff();
                MessageBox.Show("Test interrupted");
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                return;
            }

            iFreqIdx++;
            if (iFreqIdx >= stblFreq.RowCount)
            {
                double freqResonance = 0;
                double RResonance = 0;
                CalcResonanceFreq(ref freqResonance, ref RResonance);
                tbResonanceFreq.Text = freqResonance.ToString("#0.########");
                tbResonanceR.Text = RResonance.ToString("#0.######");
                sgIf.PowerOff();
                MessageBox.Show("Test Done!");
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                return;
            }

            iExceptionTimes = 0;
            dLastDiff = 0;

            dCurFreq = Convert.ToDouble(stblFreq.GetValue(iFreqIdx, 0));
            tbFreq.Text = dCurFreq.ToString("#0.########");
            dVoltageLimit = Convert.ToDouble(stblFreq.GetValue(iFreqIdx, 1));
            dCurrentLimit = GetCurrentLimit(dCurFreq);
            tbTargetLevel.Text = dVoltageLimit.ToString("#0.##");
            tbCurrentLimit.Text = dCurrentLimit.ToString("#0.##");

            dSGLevel -= m_dDecreaseStepAfterNextFreq;
            sgIf.SetPower(dSGLevel, "dBm");
            tbSGLevel.Text = GetSG_Vpp(dSGLevel);
            sgIf.SetCarrierFrequency(dCurFreq);
            monIf_V.SetFrequency(m_stMon_V.stComm.iInternalPort, dCurFreq);
            monIf_I.SetFrequency(m_stMon_I.stComm.iInternalPort, dCurFreq);
            StartMonitorThreads();
        }

        private void CalcResonanceFreq(ref double dResonanceFreq, ref double dResonanceR)
        {
            int idx = -1;
            double minR = 100000000000;

            for (int i = 0; i < dgvPreviewData.RowCount; i++)
            {
                double tmpR = Convert.ToDouble(dgvPreviewData.Rows[i].Cells[8].Value);
                if (tmpR < minR)
                {
                    minR = tmpR;
                    idx = i;
                }
            }

            if (idx >= 0)
            {
                dResonanceFreq = Convert.ToDouble(dgvPreviewData.Rows[idx].Cells[1].Value);
                dResonanceR = Convert.ToDouble(dgvPreviewData.Rows[idx].Cells[8].Value);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!btnStop.Enabled)
                return;

            bStop = true;
        }

        private void AddLine(EMSChart chart, int iColIdx, string name)
        {
            //for (int i = 0; i < dgvPreviewData.RowCount; i++)
            //{
            //    chart.AddNewPoint_2(Convert.ToDouble(dgvPreviewData.Rows[i].Cells[1].Value),
            //                         Convert.ToDouble(dgvPreviewData.Rows[i].Cells[iColIdx].Value),
            //                         System.Drawing.Color.Blue, name);
            //}
            //chart.AdjustYAxis();
        }
    }
}
