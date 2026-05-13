using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DriverIf;
using System.Collections;

namespace LFILAB.WaveForms
{
    public partial class GMW3172_BatteryVoltageDropout : UserControl
    {
        SgIf m_sgIf;
        double dT_1V = 1;

        public GMW3172_BatteryVoltageDropout(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        public SimpleTable GetWaveData()
        {
            double dU = 14 * Convert.ToDouble( nudAttn.Value / 100 );
            double dUmin = Convert.ToDouble(nudUmin.Value * nudAttn.Value / 100);
            double d_1V = Convert.ToDouble(nudAttn.Value / 100);
            double dT1 = Convert.ToDouble(tbT1.Text);
            double dT2 = Convert.ToDouble(tbT2.Text );
            double dT3 = Convert.ToDouble(tbT3.Text );
            double dE1 = Convert.ToDouble(nudE1.Value );
            double dE2 = Convert.ToDouble(nudE2.Value );
            double dE3 = Convert.ToDouble(nudE3.Value );

            ArrayList al = new ArrayList();
            int num = Convert.ToInt32(dE1 / dT1);
            for (int i = 0; i < num; i++)  // E1
            {
                al.Add(dU);
            }

            al.Add(dU);   // T1;

            num = Convert.ToInt32(dE2 / dT1);
            for( int i = 0; i < num; i ++ ) // E2
            {
                al.Add(dUmin);
            }

            num = Convert.ToInt32(dT2 / dT1);
            double dStep = (dUmin - d_1V) / num;
            for( int i = 0; i < num; i ++ ) // T2
            {
                double val = dUmin - dStep * i;
                al.Add( val );
            }

            num = Convert.ToInt32(dT_1V / dT1);
            for( int i = 0; i < num; i ++ ) // 1V
            {
                al.Add( d_1V );
            }

            num = Convert.ToInt32(dT3 / dT1);
            dStep = (d_1V - dUmin ) / num;
            for (int i = 0; i < num; i++) // T3
            {
                double val = d_1V - dStep * i;
                al.Add( val );
            }

            num = Convert.ToInt32( dE3 / dT1 );
            for( int i = 0; i < num; i ++ )
            {
                al.Add(dUmin);
            }

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < al.Count; i++)
            {
                stbl.AddRow(dT1 * i, (double)al[i]);
            }

            return stbl;
        }


        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.ClearXLables();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("U");
            xe2.InnerText = nudUmin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("A");
            xe2.InnerText = rbtnA.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("B");
            xe2.InnerText = rbtnB.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("C");
            xe2.InnerText = rbtnC.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("D");
            xe2.InnerText = rbtnD.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("E1");
            xe2.InnerText = nudE1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("E2");
            xe2.InnerText = nudE2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("E3");
            xe2.InnerText = nudE3.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "U")
                {
                    nudUmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "A")
                {
                    rbtnA.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "B")
                {
                    rbtnB.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "C")
                {
                    rbtnC.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "D")
                {
                    rbtnD.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }

                if (xe_1.Name == "E1")
                {
                    nudE1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "E2")
                {
                    nudE2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "E3")
                {
                    nudE3.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()  //s
        {
            double dT = Convert.ToDouble(nudE1.Value);
            dT += Convert.ToDouble(tbT1.Text);
            dT += Convert.ToDouble(nudE2.Value);
            dT += Convert.ToDouble(tbT2.Text);
            dT += dT_1V;
            dT += Convert.ToDouble(tbT3.Text);
            dT += Convert.ToDouble(nudE3.Text);

            return dT;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            ArrayList al = new ArrayList();
            double dMax = -1000.0;
            double dMin = 1000.0;

            SimpleTable stblData = GetWaveData();
            for (int i = 0; i < stblData.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stblData.GetValue(i, 1));
                if (dMin > dVal)
                    dMin = dVal;
                if (dMax < dVal)
                    dMax = dVal;

                dVal = Convert.ToDouble(dVal.ToString("#0.######"));
                al.Add(dVal);
            }

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime * 10);
            m_sgIf.SetCarrierFrequency(1.0 / iTotalTime / 1000000.0);
            m_sgIf.SetAnywave(al, dMax, dMin, "BVD");
            double dFreq = 1.0 / Convert.ToDouble(iTotalTime);
            m_sgIf.SetACPower((dMax - dMin), "VPP");
            m_sgIf.PowerOn();

            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if( (i % 10 == 0) )
                    backgroundWorker1.ReportProgress(i/10);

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

        private void rbtnA_CheckedChanged(object sender, EventArgs e)
        {
            SetT1T2T3();
            DrawWave();
        }

        private void rbtnB_CheckedChanged(object sender, EventArgs e)
        {
            SetT1T2T3();
            DrawWave();
        }

        private void rbtnC_CheckedChanged(object sender, EventArgs e)
        {
            SetT1T2T3();
            DrawWave();
        }

        private void rbtnD_CheckedChanged(object sender, EventArgs e)
        {
            SetT1T2T3();
            DrawWave();
        }

        private void nudUmin_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudE1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudE3_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void SetT1T2T3()
        {
            if (rbtnA.Checked)
            {
                tbT1.Text = "0.01";
                tbT2.Text = "10";
                tbT3.Text = "1";
            }
            else if (rbtnB.Checked)
            {
                tbT1.Text = "0.1";
                tbT2.Text = "600";
                tbT3.Text = "10";
            }
            else if (rbtnC.Checked)
            {
                tbT1.Text = "0.5";
                tbT2.Text = "3600";
                tbT3.Text = "120";
            }
            else if (rbtnD.Checked)
            {
                tbT1.Text = "1";
                tbT2.Text = "28000";
                tbT3.Text = "7200";
            }
        }
    }
}