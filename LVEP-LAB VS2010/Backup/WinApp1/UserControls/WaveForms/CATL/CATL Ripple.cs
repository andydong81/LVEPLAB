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
    public partial class CATL_Ripple : UserControl
    {
        SgIf m_sgIf = null;

        public CATL_Ripple(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            //DrawWave();

            testLevel = testLevel.Replace('_', '/');
            cbxRippleFreq.Text = testLevel;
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

            xe2 = xmlDoc.CreateElement("RIPPLEFREQ");
            xe2.InnerText = cbxRippleFreq.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TARGETVPP");
            xe2.InnerText = nudTargetVpp.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ON");
            xe2.InnerText = nudRippleOnTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("OFF");
            xe2.InnerText = nudRippleOffTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DURATION");
            xe2.InnerText = nudTestDuration.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "RIPPLEFREQ")
                {
                    cbxRippleFreq.Text = Convert.ToString(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TARGETVPP")
                {
                    nudTargetVpp.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ON")
                {
                    nudRippleOnTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "OFF")
                {
                    nudRippleOffTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "DURATION")
                {
                    nudTestDuration.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudTestDuration.Value);
        }

        WaveForm m_wf;
        SimpleTable stblTimeCtrl;
        double dCurFreq;
        double dVpp, dTargetVpp, dOnTime, dOffTime;
        double dRemainTime;
        int iCount = 0;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            string[] strs = cbxRippleFreq.Text.Split('/');
            if (strs.Length < 2)
            {
                MessageBox.Show("Please select test freq");
                return false;
            }

            if (strs[0].EndsWith("kHz"))
            {
                dCurFreq = Convert.ToDouble(Utils.TrimEnd(strs[0], "kHz")) * 1000;
            }
            else if (strs[0].EndsWith("Hz"))
            {
                dCurFreq = Convert.ToDouble(Utils.TrimEnd(strs[0], "Hz"));
            }

            dTargetVpp = Convert.ToDouble(Utils.TrimEnd(strs[1], "Vpp"));

            dRemainTime = Convert.ToDouble(nudTestDuration.Value);
            dOnTime = Convert.ToDouble(nudRippleOnTime.Value);
            dOffTime = Convert.ToDouble(nudRippleOffTime.Value);

            stblTimeCtrl = new SimpleTable(2);
            iCount = 0;
            while (true)
            {
                if (iCount % 2 == 0)
                {
                    if (dRemainTime <= dOnTime)
                    {
                        stblTimeCtrl.AddRow("ON", dRemainTime);
                        break;
                    }
                    else
                    {
                        stblTimeCtrl.AddRow("ON", dOnTime);
                        dRemainTime -= dOnTime;
                    }
                }
                else
                {
                    if (dRemainTime <= dOffTime)
                    {
                        stblTimeCtrl.AddRow("OFF", dRemainTime);
                        break;
                    }
                    else
                    {
                        stblTimeCtrl.AddRow("OFF", dOffTime);
                        dRemainTime -= dOffTime;
                    }
                }
                iCount++;
            }

            iCount = 0;
            dVpp = 10 * Convert.ToDouble( nudAttn.Value ) / 100;
            m_sgIf.Initialize();
            m_sgIf.SetACPower( dVpp, "VPP" );
            SetSGParms(iCount);
            timer1.Interval = GetTime() * 1000;
            timer1.Start();
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private int GetTime()
        {
            return Convert.ToInt32(stblTimeCtrl.GetValue(iCount, 1));
        }

        private void SetSGParms(int iRowIdx)
        {
            string ctrl = Convert.ToString(stblTimeCtrl.GetValue(iRowIdx, 0));
            int time = Convert.ToInt32(stblTimeCtrl.GetValue(iRowIdx, 1));
            if (ctrl == "ON")
            {
                m_sgIf.SetCarrierFrequency(dCurFreq/1000000);
                m_sgIf.PowerOn();
            }
            else if (ctrl == "OFF")
            {
                m_sgIf.PowerOff();
            }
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
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }

        private void cbxRippleFreq_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] strs = cbxRippleFreq.Text.Split( '/' );
            if (strs.Length >= 2)
            {
                nudTargetVpp.Value = Convert.ToDecimal(Utils.TrimEnd(strs[1], "Vpp"));

                if (cbxRippleFreq.Text == "10Hz/3Vpp")
                {
                    nudRippleOnTime.Value = 100;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "50kHz/3Vpp")
                {
                    nudRippleOnTime.Value = 100;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "10kHz/20Vpp")
                {
                    nudRippleOnTime.Value = 20;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "50kHz/30Vpp")
                {
                    nudRippleOnTime.Value = 20;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "1kHz/50Vpp")
                {
                    nudRippleOnTime.Value = 7;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "10kHz/55Vpp")
                {
                    nudRippleOnTime.Value = 7;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "1kHz/60Vpp")
                {
                    nudRippleOnTime.Value = 5;
                    nudRippleOffTime.Value = 50;
                }
                else if (cbxRippleFreq.Text == "10kHz/65Vpp")
                {
                    nudRippleOnTime.Value = 5;
                    nudRippleOffTime.Value = 50;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            iCount++;

            if (iCount >= stblTimeCtrl.RowCount)
            {
                timer1.Stop();

                if (backgroundWorker1.IsBusy)
                    backgroundWorker1.CancelAsync();

                m_sgIf.PowerOff();
                MessageBox.Show("Done!");
            }
            else
            {
                timer1.Interval = GetTime() * 1000;
                SetSGParms(iCount);
            }
        }
    }
}