using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Xml;
using DriverIf;
using System.IO;
using LFILAB.Devices;

namespace LFILAB.WaveForms
{
    public partial class CCShortTimeInterrupt_E10 : UserControl
    {
        SgIf m_sgIf = null;

        public CCShortTimeInterrupt_E10(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");

            if (strTestLevel == Const.ChangCheng.ShortTimeInterrupt_E10.str_Severity1)
            {
                cbxTestSeverity.Text = "Severity1";
            }
            else if (strTestLevel == Const.ChangCheng.ShortTimeInterrupt_E10.str_Severity2 )
            {
                cbxTestSeverity.Text = "Severity2";
            }
            else if (strTestLevel == Const.ChangCheng.ShortTimeInterrupt_E10.str_SeverityAny)
            {
                cbxTestSeverity.Text = "SeverityAny";
            }
            this.Dock = DockStyle.Fill;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);

            double time = 0;
            for (int i = 0; i < 10; i++)
            {
                stbl.AddRow(time, 0);
                stbl.AddRow(time, 5);
                time += 10 * (i+1);
                stbl.AddRow(time, 5);
                stbl.AddRow(time, 0);
                time += 10 * (i+1);
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("SEVERITY");
            xe2.InnerText = cbxTestSeverity.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T2");
            xe2.InnerText = nudT2.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DUTSTABLETIME");
            xe2.InnerText = nudDUTStableTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCASE");
            xe2.InnerText = cbxTestCase.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "SEVERITY")
                {
                    cbxTestSeverity.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T2")
                {
                    nudT2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "DUTSTABLETIME")
                {
                    nudDUTStableTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCASE")
                {
                    cbxTestCase.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        private double GetPulseTime( double dT2 )
        {
            if (cbxTestSeverity.Text == Const.ChangCheng.ShortTimeInterrupt_E10.str_Severity1)
                return GetPulseTime_1(dT2);
            else
                return GetPulseTime_2(dT2);
        }

        private double GetPulseTime_1(double dT2)
        {
            double sum1 =  10 + (cal1(dT2) / 1000000 + cal2(dT2) / 1000000 + cal3(dT2) / 1000 + cal4(dT2) / 1000 + cal5(dT2) / 1000);

            return sum1;
        }

        private double GetPulseTime_2(double dT2)
        {
            double sum2 = 10 +  (cal1(dT2) / 1000000 + cal2(dT2) / 1000000 + ca1(dT2) / 1000 + ca2(dT2) / 1000);

            return sum2;
        }

                //10us-100us-10us
        public double  cal1( double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i * 10;
                
            }
            b = 10 *Convert .ToInt32 ( dT2 )*1000000;
            return sum+b;
        }
        //100us-1ms-100us
        public double cal2(double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i * 100;
            }
            b = 10 * Convert.ToInt32(dT2) * 1000000;
            return sum + b;
        }

        //1ms-10ms-1ms
        public double cal3(double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i ;
            }
            b = 10 * Convert.ToInt32(dT2) * 1000;
            return sum + b;
        }
        //10-100ms-10ms
        public double cal4(double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i*10;
            }
            b = 10 * Convert.ToInt32(dT2) * 1000;
            return sum + b;
           
        }
        //100ms-2s-100ms
        public double cal5(double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 1; i <=20; i++)
            {
                sum += i*100;
            }
            b = 20 * Convert.ToInt32(dT2) * 1000;
            return sum+b;
        }
        //1-200ms-1ms
        public double ca1(double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 1; i <= 200; i++)
            {
                sum += i ;
            }
            b = 200 * Convert.ToInt32(dT2) * 1000;
            return sum + b;
        }
        //200ms-2s-100ms
        public double ca2(double dT2)
        {
            int sum = 0;
            int b = 0;
            for (int i = 2; i <= 20; i++)
            {
                sum += i*100;
            }
            b = 19 * Convert.ToInt32(dT2) * 1000;
            return sum + b;
        }

        public double GetTotalTime()
        {
            double dT2  = Convert.ToDouble( nudT2.Value );
            dPulseTime = GetPulseTime(dT2) + 2;
            return dPulseTime * Convert.ToDouble(nudTestCycles.Value);
        }

        WaveForm m_wf;
        double dPulseTime;
        double dTotalTime;
        int iCurPulse = 0;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            dTotalTime = GetTotalTime();

            try
            {
                /*m_sgIf.Write("SCNDS " + nudDUTStableTime.Value.ToString() + "\r");
                System.Threading.Thread.Sleep(20);*/
                m_sgIf.Write( "KTestID E10\r" );
                System.Threading.Thread.Sleep(20);
                string digit = GetDigit(Convert.ToInt32(nudT2.Value));
                m_sgIf.Write("E10T2 " + digit + "\r");
                System.Threading.Thread.Sleep(20);
                m_sgIf.Write("KLeads 01\r");
                System.Threading.Thread.Sleep(20);
                if (cbxTestCase.Text == "Case1")
                {
                    m_sgIf.Write("KTestCase 1\r");
                    System.Threading.Thread.Sleep(20);
                }
                else if (cbxTestCase.Text == "Case2")
                {
                    m_sgIf.Write("KTestCase 2\r");
                    System.Threading.Thread.Sleep(20);
                }
                if (cbxTestSeverity.Text == Const.ChangCheng.ShortTimeInterrupt_E10.str_Severity1)
                {
                    m_sgIf.Write("KSeverity 1\r");
                    System.Threading.Thread.Sleep(20);
                    m_sgIf.Write("SEQNUM 1\r");
                }
                else if (cbxTestSeverity.Text == Const.ChangCheng.ShortTimeInterrupt_E10.str_Severity2)
                {
                    m_sgIf.Write("KSeverity 2\r");
                    m_sgIf.Write("SEQNUM 2\r");
                }
                else
                {
                    MessageBox.Show(Const.ChangCheng.ShortTimeInterrupt_E10.str_SeverityAny + " not supported");
                    return false;
                }

                iCurPulse = 0;
                m_sgIf.Write("KStart\r");
                timer1.Interval = Convert.ToInt32(dPulseTime * 1000);
                timer1.Start();
                backgroundWorker1.RunWorkerAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string GetDigit(int val)
        {
            return val.ToString("00");
        }

        public void Stop()
        {
            m_sgIf.Write("KStop\r");
            timer1.Stop();
            m_wf.Finished(true);
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            double iTotalTime = dTotalTime * 10;
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if (i % 10 == 0)
                    backgroundWorker1.ReportProgress(i / 10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_wf.Finished(e.Cancelled);
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            m_sgIf.Write("KStop\r");
            iCurPulse++;
            if (iCurPulse >= Convert.ToInt32(nudTestCycles.Value))
            {
                timer1.Stop();
                backgroundWorker1.CancelAsync();
                MessageBox.Show("Done!");
            }
            else
            {
                m_sgIf.Write("KStart\r");
                timer1.Start();
            }
        }
    }
}