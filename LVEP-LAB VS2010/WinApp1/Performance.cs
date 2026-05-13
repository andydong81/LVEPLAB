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

namespace LFILAB
{
    public partial class Performance : Form
    {
        Form[] performanceForms;
        PerformanceChart[] performanceCharts;
        structPerformance[] m_stPerformance;
        ArrayList alMonIfs;
        ArrayList alMonIfPorts;
        ArrayList alLevels;
        MainForm m_mf;
        TreeView m_tv;
        BackgroundWorker backgroundWorker1;
        bool bStop = false;
        long lStartTicks;
        bool bDisplayXasFreq = false;

        public Performance( structPerformance[] st, MainForm mf, TreeView tv)
        {
            InitializeComponent();

            this.IsMdiContainer = true;
            m_mf = mf;
            m_tv = tv;

            m_stPerformance = st;

            performanceForms = new Form[st.Length];
            performanceCharts = new PerformanceChart[st.Length];
            for (int i = 0; i < m_stPerformance.Length; i++)
            {
                structPerformance st1 = (structPerformance)m_stPerformance[i];
                performanceForms[i] = new Form();
                performanceForms[i].ShowIcon = false;
                performanceForms[i].MdiParent = this;
                performanceCharts[i] = new PerformanceChart(m_mf, m_tv);
                performanceCharts[i].SetXCaption("Time(second)");
                performanceCharts[i].SetYCaption( st1.strTitle + "(" + st1.strUnit + ")");
                if (st1.bFixedRange)
                {
                    performanceCharts[i].SetValueRange(st1.dRefLevel - st1.dRange, st1.dRefLevel, false);
                }
                performanceCharts[i].InitLines(st1.stPerformanceElelement.Length);
                for (int j = 0; j < st1.stPerformanceElelement.Length; j++)
                {
                    performanceCharts[i].SetLineTitle(j, st1.stPerformanceElelement[j].strDescription);
                }
                performanceCharts[i].Dock = DockStyle.Fill;
                performanceCharts[i].bDisplayXasFreq = bDisplayXasFreq;
                performanceForms[i].Controls.Add(performanceCharts[i]);
                //performanceForms[i].Dock = DockStyle.Fill;
                performanceForms[i].Show();
            }
            this.Hide();

            backgroundWorker1 = new BackgroundWorker();
            backgroundWorker1.DoWork += new DoWorkEventHandler(backgroundWorker1_DoWork);
            backgroundWorker1.RunWorkerCompleted += new RunWorkerCompletedEventHandler(backgroundWorker1_RunWorkerCompleted);
        }

        public void DisplayXAsFreq(bool b1)
        {
            bDisplayXasFreq = b1;
        }
        double milisecond;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            alLevels = new ArrayList();
            int k = 0;
            for (int i = 0; i < m_stPerformance.Length; i++)
            {
                structPerformance st = (structPerformance)m_stPerformance[i];
                int num = st.stPerformanceElelement.Length;
                for (int j = 0; j < num; j++)
                {
                    structPerformanceElement st1 = (structPerformanceElement)st.stPerformanceElelement[j];
                    MonitorIf monIf = (MonitorIf)alMonIfs[k];
                    int iPort = (int)alMonIfPorts[k];
                    DateTime now = DateTime.Now;
                    double dLevel = monIf.GetLevel(iPort);
                    // = 1.0;
                    milisecond = (DateTime.Now - now).TotalMilliseconds;
                    dLevel = Units.UnitConvert(dLevel, monIf.GetUnit(), st1.strInputUnit);
                    if (st1.stblFactor != null && st1.stblFactor.RowCount > 0)
                    {
                        double factor = Convert.ToDouble(st1.stblFactor.GetValue(0, 1));
                        dLevel = Utils.IncreaseLevelBydB(dLevel, st1.strInputUnit, factor);
                    }
                    dLevel = Units.UnitConvert(dLevel, st1.strOutputUnit, st.strUnit);
                    alLevels.Add(dLevel);
                    k++;
                }
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            long lCurTicks = DateTime.Now.Ticks;
            int ms = Convert.ToInt32((lCurTicks - lStartTicks) / 10000);
            double dX = Convert.ToDouble(ms) / 1000.0;
            int k = 0;
            for (int i = 0; i < m_stPerformance.Length; i++)
            {
                structPerformance st = (structPerformance)m_stPerformance[i];
                int num = st.stPerformanceElelement.Length;
                for (int j = 0; j < num; j++)
                {
                    performanceCharts[i].AddPoint(j, dX, (double)alLevels[k]);
                    k++;
                }
                performanceCharts[i].Refresh();
            }

            if (bStop)
                return;
            else
                backgroundWorker1.RunWorkerAsync();
        }

        public bool Online()
        {
            alMonIfs = new ArrayList();
            alMonIfPorts = new ArrayList();
            for (int i = 0; i < m_stPerformance.Length; i++)
            {
                structPerformance st = m_stPerformance[i];
                for (int j = 0; j < st.stPerformanceElelement.Length; j++)
                {
                    MonitorIf monIf = Drivers.LoadMonitorDriver(ref st.stPerformanceElelement[j].stComm);
                    if (monIf == null || monIf.Online() != "")
                    {
                        MessageBox.Show(st.stPerformanceElelement[j].stComm.strDriverName + " not online!");
                        return false;
                    }
                    monIf.Initialize();
                    alMonIfs.Add(monIf);
                    alMonIfPorts.Add(st.stPerformanceElelement[j].stComm.iInternalPort);
                }
            }

            int k = 0;
            for (int i = 0; i < m_stPerformance.Length; i++)
            {
                structPerformance st = m_stPerformance[i];
                for (int j = 0; j < st.stPerformanceElelement.Length; j++)
                {
                    MonitorIf monIf = (MonitorIf)alMonIfs[k];
                    monIf.Initialize();
                    //dcb_adjust
                    //monIf.Initialize(st.stPerformanceElelement[j].stComm.iInternalPort);
                    monIf.SetParms(st.stPerformanceElelement[j].stComm.iInternalPort,
                                    st.stPerformanceElelement[j].stComm.alParmNames,
                                    st.stPerformanceElelement[j].stComm.alParms);

                    k++;
                }
            }

            return true;
        }

        public void Start()
        {
            bStop = false;
            backgroundWorker1.RunWorkerAsync();
            lStartTicks = DateTime.Now.Ticks;
        }

        public void Resume()
        {
            bStop = false;
            backgroundWorker1.RunWorkerAsync();
        }

        public void Stop()
        {
            bStop = true;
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
            for (int i = 0; i < m_stPerformance.Length; i++)
            {
                DateTime now = DateTime.Now;
                string strDateTime = now.ToString("yyyy_MM_dd_HH_mm_ss") + "_";
                Steema.TeeChart.TChart chart1 = performanceCharts[i].tChart1;
                chart1.Export.Image.JPEG.Width = 600;
                chart1.Export.Image.JPEG.Height = 280;
                chart1.Export.Image.JPEG.Save(path + "\\" + strDateTime + "Performance" + (i+1) + ".jpg");

                ArrayList alLines = performanceCharts[i].GetLines();
                int num = 100000000;
                for (int j = 0; j < alLines.Count; j++)
                {
                    Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alLines[j];
                    num = Math.Min(num, line1.Count);
                }
                StreamWriter sw = new StreamWriter(path + "\\" + strDateTime + "Performance" + (i + 1) + ".csv", false, Encoding.Unicode);
                string[] strs = new string[alLines.Count + 1];
                strs[0] = "Time(S)";
                structPerformance st = m_stPerformance[i];
                for (int k = 0; k < st.stPerformanceElelement.Length; k++)
                {
                    strs[k + 1] = st.stPerformanceElelement[k].strDevice + "(" + st.strUnit + ")";
                }
                sw.WriteLine(string.Join("\t", strs));

                for (int j = 0; j < num; j++)
                {
                    Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alLines[0];
                    strs[0] = line1.XValues[j].ToString();
                    for (int k = 0; k < alLines.Count; k++)
                    {
                        line1 = (Steema.TeeChart.Styles.FastLine)alLines[k];
                        strs[k + 1] = line1.YValues[j].ToString();
                    }
                    sw.WriteLine(string.Join("\t", strs));
                }
                sw.Close();
            }        
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }
    }
}
