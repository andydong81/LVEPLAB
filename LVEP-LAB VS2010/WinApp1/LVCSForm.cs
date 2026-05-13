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
using LFILAB.HwSetup;
using System.IO;
using System.Threading;
namespace LFILAB
{
    public partial class LVCSForm : UserControl
    {
        Mutex _mutex;
        public LVCSForm()
        {
            InitializeComponent();
            waveChart1.SetXAxisTitle("Time(s)");
            waveChart2.SetXAxisTitle("Time(s)");
        }

        bool bStop;
        bool bDone;
        string m_strTriggerType;
        bool isQuiescentWithTempr;
        structTestDevices stTestDevices;
        public void Start(MainForm mf, TreeView tv, structTestDevices st, string strTriggerType, bool isVwQuiescent,Mutex mutex)        {
            stTestDevices = st;
            m_strTriggerType = strTriggerType;

            waveChart1.ClearLine();
            waveChart2.ClearLine();
            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();

            bStop = false;
            bDone = false;
            _mutex = mutex;
            StartMonitors();
            backgroundWorker1.RunWorkerAsync();
            isQuiescentWithTempr = isVwQuiescent;
            if (isQuiescentWithTempr)
            {
                tabPage1.Text = "Temperature Chart";
                tabPage2.Text = "Temperature Data";
            }
            else
            {
                tabPage1.Text = "Voltage Chart";
                tabPage2.Text = "Voltage Data";
            }
            
        }

        private void StartMonitors()
        {
            if (stTestDevices.monIf_Voltage != null)
                stTestDevices.monIf_Voltage.Start();
            if (stTestDevices.monIf_Current != null)
                stTestDevices.monIf_Current.Start();
            if (stTestDevices.monIf_Capture != null)
            {
                if (m_strTriggerType == "Roll")
                    stTestDevices.monIf_Capture.Start();
                else
                    stTestDevices.monIf_Capture.StartSingle();
            }
        }

        private void StopMonitors()
        {
            if (stTestDevices.monIf_Voltage != null)
                stTestDevices.monIf_Voltage.Stop();
            if (stTestDevices.monIf_Current != null)
                stTestDevices.monIf_Current.Stop();
            if (stTestDevices.monIf_Capture != null)
                stTestDevices.monIf_Capture.Stop();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            DateTime dtStart = DateTime.Now;
            while( true )
            {
                if( bStop )
                {
                    e.Cancel = true;
                    break;
                }
                DateTime dtNow = DateTime.Now;
                TimeSpan ts = dtNow - dtStart;
                if (!isQuiescentWithTempr)
                {
                    if (stTestDevices.monIf_Voltage != null)
                    {
                        double V = stTestDevices.monIf_Voltage.GetVoltage(stTestDevices.iVoltageInternalPort);
                        this.Invoke(
                            (MethodInvoker)delegate
                            {
                                waveChart1.AddNewPoint(ts.TotalSeconds, V);
                                dataGridView1.Rows.Add(dataGridView1.RowCount + 1, ts.TotalSeconds, V);
                            });
                    }
                }
                else
                {
                    if (stTestDevices.tmprChamberIf != null)
                    {
                        //_mutex.WaitOne();
                        double V = stTestDevices.tmprChamberIf.GetCurTmpr();
                        //_mutex.ReleaseMutex();
                        this.Invoke(
                            (MethodInvoker)delegate
                            {
                                waveChart1.AddNewPoint(ts.TotalSeconds, V);
                                dataGridView1.Rows.Add(dataGridView1.RowCount + 1, ts.TotalSeconds, V);
                            });
                    }
                }
                if (stTestDevices.monIf_Current != null)
                {
                    double dV = stTestDevices.monIf_Current.GetVoltage(stTestDevices.iCurrentInternalPort);
                    double dI = dV * stTestDevices.dCurrentProbeFactor;
                    this.Invoke(
                        (MethodInvoker)delegate
                        {
                            waveChart2.AddNewPoint(ts.TotalSeconds, dI);
                            dataGridView2.Rows.Add(dataGridView2.RowCount + 1, ts.TotalSeconds, dI);
                        });
                }
                else if(isQuiescentWithTempr)
                {
                    var dt = DateTime.Now - dtStart;
                    double dI = 0;
                    this.Invoke(
                        (MethodInvoker)delegate
                        {
                            waveChart2.AddNewPoint(ts.TotalSeconds, dI);
                            dataGridView2.Rows.Add(dataGridView2.RowCount + 1, ts.TotalSeconds, dI);
                        });
                }
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            StopMonitors();
            bDone = true;
        }

        public bool IsDone()
        {
            return bDone;
        }

        public void SaveCaptureFile( string fileName )
        {
            if ( stTestDevices.monIf_Capture != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (!isQuiescentWithTempr)
                    {
                        if (i != stTestDevices.iCaptrueInternalPort)
                        {
                            stTestDevices.monIf_Capture.SetChannel(i, false);
                        }
                    }
                }
                string dir = Path.GetDirectoryName(fileName);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                stTestDevices.monIf_Capture.Capture(fileName);
            }
        }

        public void SaveLvcsData( string dir)
        {
            if (isQuiescentWithTempr)
            {
                string filename = dir + "\\TestData.csv";
                var wr = new StreamWriter(filename);
                string rowstr;
                rowstr = "No," + "Time(s)," +  "Temperature," + "Current(A)";
                wr.WriteLine(rowstr);
                double totalval = 0 , totalvar1 = 0, totalvar2 = 0;
                int inum1 = 0, inum2 = 0;
                double maxc = 0, minc = 0;
                double aveval = 0, aveval1 = 0, aveval2 = 0;
                for (int i = 0; i < dataGridView2.RowCount; i++)
                {
                    rowstr = Convert.ToInt32(dataGridView1.Rows[i].Cells[0].Value).ToString() + ","  +Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value).ToString("0.00");
                    rowstr += "," + Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value).ToString("0.00");
                    rowstr += "," + Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value).ToString();
                    totalval += Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                    if (Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value) > maxc)
                    {
                        maxc = Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                        
                    }
                    if (Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value) < minc || minc == 0)
                    {
                        minc = Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                    }
                    if (Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value) > 40)
                    {
                        totalvar1 += Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                        inum1++;
                    }
                    else
                    {
                        totalvar2 += Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                        inum2++;
                    }
                    wr.WriteLine(rowstr);
                }
                
                if (dataGridView2.RowCount > 0)
                {
                    aveval = totalval / dataGridView1.RowCount;
                }
                rowstr = "Average Current," + aveval.ToString();
                wr.WriteLine(rowstr);
                if (inum1 > 0)
                {
                    aveval1 = totalvar1 / inum1;
                }
                rowstr = "Average Current over 40," + aveval1.ToString();
                wr.WriteLine(rowstr);
                if (inum2 > 0)
                {
                    aveval2 = totalvar2 / inum2;
                }
                rowstr = "Average Current," + aveval2.ToString();
                wr.WriteLine(rowstr);
                rowstr = "Max Current," + maxc.ToString();
                wr.WriteLine(rowstr);
                rowstr = "Min Current," + minc.ToString();
                wr.WriteLine(rowstr);
                wr.Close();
            }
        }

        public void Stop()
        {
            if (backgroundWorker1.IsBusy)
            {
                bStop = true;
            }
        }

        public void Clear()
        {
        }
    }
}
