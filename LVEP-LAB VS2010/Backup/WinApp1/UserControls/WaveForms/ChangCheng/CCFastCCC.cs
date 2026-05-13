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

namespace LFILAB.WaveForms
{
    public partial class CCFastCCC : UserControl
    {
        SgIf m_sgIf = null;
        MainForm m_mf;

        public CCFastCCC(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(us)");
            this.Dock = DockStyle.Fill;
            //DrawWave();

            if (testLevel == "Pulse a")
                cbxPulseType.Text = "Pulse a";
            else
                cbxPulseType.Text = "Pulse b";

            timer1.Interval = 1000;
        }

        public void SetMainForm(MainForm mf)
        {
            m_mf = mf;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dUS = 0;

            if (cbxPulseType.Text == "Pulse a")
            {
                dUS = -60;
            }
            else if (cbxPulseType.Text == "Pulse b")
            {
                dUS = 40;
            }

            double sampleTime = 0.015;
            stbl.AddRow(0, 0);
            double t = sampleTime;
            double alpha = -0.5;
            stbl.AddRow(t, dUS);
            for( int i = 0; i < 1000; i++ )
            {
                stbl.AddRow(t, dUS * Math.Pow(Math.E, alpha * t));
                t += sampleTime;
            }

            t = 0;
            SimpleTable stbl_1 = new SimpleTable(2);
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < stbl.RowCount; j++)
                {
                    stbl_1.AddRow(t, stbl.GetValue(j, 1));
                    t += sampleTime;
                }
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl_1);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("POWERSYSTEM");
            xe2.InnerText = cbxPowerSystem.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("PULSETYPE");
            xe2.InnerText = cbxPulseType.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("REPORT");
            xe2.InnerText = tbReport.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "POWERSYSTEM")
                {
                    cbxPowerSystem.Text = Convert.ToString(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "PULSETYPE")
                {
                    cbxPulseType.Text = Convert.ToString(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "REPORT")
                {
                    tbReport.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return 10000;
        }

        WaveForm m_wf;

        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (m_sgIf.GetMyName() == "NSG5500")
            {
                //m_sgIf.Write("*CLS\r");
                m_sgIf.Query(":INST:IDEN?\r");
                QuerySystemErr();

                ArrayList al = new ArrayList();
                al.Add(":OUTP:OFFS OFF\r");
                al.Add(":MDEB:AUTO ON\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                timer2.Start();
                return true;
            }
            else
                return false;
        }

        public void Stop()
        {
            timer1.Stop();

            ArrayList al = new ArrayList();
            al.Add(":ABOR\r");
            m_sgIf.SetAnywave(al);
            QuerySystemErr();

            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();

            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int iTotalCount = Convert.ToInt32(GetTotalTime());
            if (m_sgIf.GetMyName() == "NSG5500")
            {
                while (true)
                {
                    System.Threading.Thread.Sleep(1000);
                    string text = m_sgIf.Query(":SYST:STAT?\r");
                    if (text.Contains("error"))
                        continue;

                    string[] strs = text.Split(',');
                    if( strs.Length >= 5 )
                    {
                        int currentCount = Convert.ToInt32(strs[4]);
                        if (currentCount >= iTotalCount)
                            return;
                        else
                            m_wf.SetProgress(currentCount);
                    }

                    if (backgroundWorker1.CancellationPending)
                        return;
                }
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

        public double GetAttn()
        {
            return 1;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();

            m_sgIf.PowerOff();
            MessageBox.Show("Done!");
        }

        private void btnOpenReport_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strFMC1278ReportDir, tbReport.Text, MainForm.strFMC1278ReportSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbReport.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            ReportCI220Tmpl rt = m_mf.GetReportCI220Tmpl();
            rt.LoadTestReport(tbReport.Text);
            rt.Show();
        }

        private void cbxPulseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();
            
            ArrayList al = null;
            if (cbxPulseType.Text == "Pulse a")
                al = NGS5500.Fast_a_CCC();
            else
                al = NGS5500.Fast_b_CCC();

            m_sgIf.SetAnywave(al);
            backgroundWorker1.RunWorkerAsync();
        }

        private void QuerySystemErr()
        {
            string text = m_sgIf.Query(":SYST:ERR?\r");
            if (!text.StartsWith("0"))
            {
                //MessageBox.Show(text);
            }
        }
    }
}