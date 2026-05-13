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
    public partial class SIG_CI250 : UserControl
    {
        SgIf m_sgIf = null;

        public SIG_CI250(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            //DrawWave();

            timer1.Interval = 1000;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            if (stbl == null)
                return;

            double dT = 0;
            double dStep = 0.001;
            while (dT < 2)
            {
                stbl.AddRow(dT, Math.Sin(2 * Math.PI * 10 * dT));
                dT += dStep;
            }

            while (dT < 3)
            {
                stbl.AddRow(dT, 0.0);
                dT += dStep;
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            /*xe2 = xmlDoc.CreateElement("RIPPLEFREQ");
            xe2.InnerText = cbxRippleFreq.Text;
            xe1.AppendChild(xe2);*/

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                /*if (xe_1.Name == "RIPPLEFREQ")
                {
                    cbxRippleFreq.Text = Convert.ToString(xe_1.InnerText);
                    continue;
                }*/

            }
        }

        public double GetTotalTime()
        {
            return 0;
        }

        WaveForm m_wf;

        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            //m_sgIf.SetACPower( dVpp, "VPP" );
            //timer1.Interval = GetTime() * 1000;
            timer1.Start();
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            timer1.Stop();
            m_sgIf.PowerOff();

            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int iTotalTime = Convert.ToInt32( GetTotalTime() * 10);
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
    }
}