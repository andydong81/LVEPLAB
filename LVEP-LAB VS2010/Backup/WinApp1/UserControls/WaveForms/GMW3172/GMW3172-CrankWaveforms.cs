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
    public partial class GMW3172_CrankWaveforms : UserControl
    {
        SgIf m_sgIf;
        SimpleTable stblWave1, stblWave2, stblWave3;

        public GMW3172_CrankWaveforms(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            stblWave1 = new SimpleTable(2);
            stblWave1.AddRow( 0, 12 );
            stblWave1.AddRow(100, 12);
            stblWave1.AddRow(100.3, 6 );
            stblWave1.AddRow( 150,6);
            stblWave1.AddRow(280,9.25);
            stblWave1.AddRow(410,8.5);
            stblWave1.AddRow(480,9.5);
            stblWave1.AddRow(600,8.75);
            stblWave1.AddRow(670,9.55);
            stblWave1.AddRow(780,8.75);
            stblWave1.AddRow(840,9.76);
            stblWave1.AddRow(930,9);
            stblWave1.AddRow(1010,10);
            stblWave1.AddRow(1030,9.5);
            stblWave1.AddRow(1110,11);
            stblWave1.AddRow(1530,12);
            stblWave1.AddRow(1930, 12);

            stblWave2 = new SimpleTable(2);
            stblWave2.AddRow(0,12 );
            stblWave2.AddRow(100,12);
            stblWave2.AddRow(101,6);
            stblWave2.AddRow(102,6);
            stblWave2.AddRow(202,9);
            stblWave2.AddRow(702,10);
            stblWave2.AddRow(703,12);
            stblWave2.AddRow(1000, 12);

            stblWave3 = new SimpleTable(2);
            stblWave3.AddRow(0,12);
            stblWave3.AddRow(100,12);
            stblWave3.AddRow(140,4);
            stblWave3.AddRow(155,4);
            stblWave3.AddRow(175,9.25);
            stblWave3.AddRow(305,7.65);
            stblWave3.AddRow(375,8.55);
            stblWave3.AddRow(495,7.88);
            stblWave3.AddRow(565,8.6);
            stblWave3.AddRow(675,7.88);
            stblWave3.AddRow(735,8.78);
            stblWave3.AddRow(825,8.1);
            stblWave3.AddRow(905,9);
            stblWave3.AddRow(925,8.55);
            stblWave3.AddRow(1005,9.9);
            stblWave3.AddRow(1425,12);
            stblWave3.AddRow(1825, 12);
        }

        public void DrawWave()
        {
            waveChart1.ClearLine();
            if (rbWaveform1.Checked)
                waveChart1.ShowLine(stblWave1);
            else if (rbWaveform2.Checked)
                waveChart1.ShowLine(stblWave2);
            else if (rbWaveform3.Checked)
                waveChart1.ShowLine(stblWave3);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("WAVEFORM1");
            xe2.InnerText = rbWaveform1.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("WAVEFORM2");
            xe2.InnerText = rbWaveform2.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("WAVEFORM3");
            xe2.InnerText = rbWaveform3.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLE");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "WAVEFORM1")
                {
                    rbWaveform1.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "WAVEFORM2")
                {
                    rbWaveform2.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "WAVEFORM3")
                {
                    rbWaveform3.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "TESTCYCLE")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()  //s
        {
            double dT = 0;
            if (rbWaveform1.Checked)
                dT = Convert.ToDouble(stblWave1.GetValue(stblWave1.RowCount - 1, 0));
            else if( rbWaveform2.Checked )
                dT = Convert.ToDouble(stblWave2.GetValue(stblWave2.RowCount - 1, 0));
            else if( rbWaveform3.Checked )
                dT = Convert.ToDouble(stblWave3.GetValue(stblWave3.RowCount - 1, 0));

            return dT * Convert.ToDouble( nudTestCycles.Value) / 1000;
        }

        double dSampleInterval = 0.05; //ms
        public ArrayList GetData()
        {
            SimpleTable stbl = null;
            if (rbWaveform1.Checked)
                stbl = stblWave1;
            else if (rbWaveform2.Checked)
                stbl = stblWave2;
            else if (rbWaveform3.Checked)
                stbl = stblWave3;

            stbl.SetTag(0, "LIN");
            stbl.SetTag(1, "LIN");
            double dMax = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0));
            double dT = 0;
            ArrayList alData = new ArrayList();
            double dAttn = GetAttn();
            while (dT <= dMax)
            {
                double val = Utils.CalculateY(dT, stbl) * dAttn;
                alData.Add(val);
                dT += dSampleInterval;
            }

            return alData;
        }

        private double GetTime()
        {
            if (rbWaveform1.Checked)
                return Convert.ToDouble(stblWave1.GetValue(stblWave1.RowCount - 1, 0));
            else if (rbWaveform2.Checked)
                return Convert.ToDouble(stblWave2.GetValue(stblWave2.RowCount - 1, 0));
            else if (rbWaveform3.Checked)
                return Convert.ToDouble(stblWave3.GetValue(stblWave3.RowCount - 1, 0));
            else
                return 0;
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
            ArrayList alData = GetData();

            double dMax = -1000;
            double dMin = 1000;
            for (int i = 0; i < alData.Count; i++)
            {
                double val = (double)alData[i];
                if (val < dMin)
                    dMin = val;
                if (val > dMax)
                    dMax = val;
            }

            double dTime = GetTime() / 1000;
            double dFreq = 1.0 / dTime;
            m_sgIf.SetCarrierFrequency(dFreq / 1000000.0);
            m_sgIf.SetAnywave(alData, dMax, dMin, "CRANK");
            m_sgIf.SetACPower((dMax - dMin), "VPP");
            m_sgIf.PowerOn();

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime * 10);
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if (i % 10 == 0)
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

        private void rbWaveform1_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void rbWaveform2_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void rbWaveform3_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}