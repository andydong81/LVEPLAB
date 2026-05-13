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

namespace LFILAB.WaveForms
{
    public partial class CCSuperImposedAV : UserControl
    {
        SgIf m_sgIf = null;

        public CCSuperImposedAV(string strTestLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");

            if (strTestLevel == Const.ChangCheng.PowerSupply.str_12V )
            {
                cbxPowerSystem.Text = "12V";
            }
            else if (strTestLevel == Const.ChangCheng.PowerSupply.str_24V )
            {
                cbxPowerSystem.Text = "24V";
            }
            this.Dock = DockStyle.Fill;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetFMWave();

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private SimpleTable GetFMWave()
        {
            double dUpp = Convert.ToDouble(nudUpp.Value);
            double dUsmax = Convert.ToDouble(nudU.Value);
            double dDC = dUsmax - dUpp / 2;
#if false
            double dT = Convert.ToDouble(nudSweepDuration.Value) / 2;
            double dStopFreq = Convert.ToDouble( nudStopFreq.Value );
            double dStartFreq = Convert.ToDouble( nudStartFreq.Value );
#else
            double dT = 10 / 2;
            double dStopFreq = 20;
            double dStartFreq = 1;
#endif
            SimpleTable stbl = new SimpleTable(2);

            int iN = 10;
            double dTotalTime = 0;
            double dFreqStep = 0.0;
            /*if (cbxSweepMode.Text == "LIN")
            {
                for (iN = 1000; iN < 1000000; iN += 1000)
                {
                    dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                        break;
                }

                if (iN >= 1000000)
                {
                    MessageBox.Show("Please decrease sweep time or sweep frequency range");
                    return stbl;
                }

                int iN1 = iN - 1000;
                int iN2 = iN;
                dTotalTime = 0;
                for (iN = iN1; iN < iN2; iN++)
                {
                    dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                    {
                        break;
                    }
                }

                dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                double dSampleTime = 1.0 / dStopFreq / 10;
                double dX = 0.0;
                for (int i = 0; i <= iN; i++)
                {
                    double dFreq = dStartFreq + i * dFreqStep;
                    double dTime = 1 / dFreq;
                    int iSampleNum = Convert.ToInt32(dTime / dSampleTime);
                    if (cbxWaveForm.Text == "SINE")
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = Math.Sin(2 * Math.PI / iSampleNum * j);
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                    else
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = 1.0;
                            if (j < iSampleNum / 2)
                                dY = 1.0;
                            else
                                dY = -1.0;
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                }
            }
            else if (cbxSweepMode.Text == "LOG")*/
            {
                for (iN = 1000; iN < 1000000; iN += 1000)
                {
                    dFreqStep = dStopFreq / dStartFreq;
                    dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                    dFreqStep -= 1;
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq * Math.Pow(1 + dFreqStep, i));
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                        break;
                }

                if (iN >= 1000000)
                {
                    MessageBox.Show("Please decrease sweep time or sweep frequency range");
                    return stbl;
                }

                int iN1 = iN - 1000;
                int iN2 = iN;
                for (iN = iN1 + 1; iN < iN2; iN++)
                {
                    dFreqStep = dStopFreq / dStartFreq;
                    dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                    dFreqStep -= 1;
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq * Math.Pow(1 + dFreqStep, i));
                        dTotalTime += dTime;
                    }
                    if (dTotalTime >= dT)
                    {
                        break;
                    }
                }

                dFreqStep = dStopFreq / dStartFreq;
                dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                dFreqStep -= 1;
                double dSampleTime = 1.0 / dStopFreq / 10;
                double dX = 0.0;
                double dFreq = dStartFreq;
                for (int i = 0; i <= iN; i++)
                {
                    double dTime = 1 / dFreq;
                    int iSampleNum = Convert.ToInt32(dTime / dSampleTime);
                    //if (cbxWaveForm.Text == "SINE")
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = Math.Sin(2 * Math.PI / iSampleNum * j);
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }
                    /*else
                    {
                        for (int j = 0; j < iSampleNum; j++)
                        {
                            double dY = 1.0;
                            if (j < iSampleNum / 2)
                                dY = 1.0;
                            else
                                dY = -1.0;
                            dY = dY * dUpp / 2 + dDC;
                            stbl.AddRow(dX, dY);
                            dX += dSampleTime;
                        }
                    }*/
                    dFreq = dFreq * (1 + dFreqStep);
                }
            }

            int iRowCount = stbl.RowCount;
            double dT_1 = Convert.ToDouble(stbl.GetValue(iRowCount - 1, 0));
            for (int i = iRowCount - 1; i >= 0; i--)
            {
                double dX = (double)stbl.GetValue(i, 0);
                double dY = (double)stbl.GetValue(i, 1);
                stbl.AddRow(dT_1 + dT_1 - dX, dY);
            }
            return stbl;
        }


        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = cbxPowerSystem.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCELINTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("U");
            xe2.InnerText = nudU.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UPP");
            xe2.InnerText = nudUpp.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STARTFREQ");
            xe2.InnerText = nudStartFreq.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STOPFREQ");
            xe2.InnerText = nudStopFreq.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STEP");
            xe2.InnerText = nudStep.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DWELLTIME");
            xe2.InnerText = nudDwellTime.Value.ToString();
            xe1.AppendChild( xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "POWERSUPPLY")
                {
                    cbxPowerSystem.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCELINTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "U")
                {
                    nudU.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UPP")
                {
                    nudUpp.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "STARTFREQ")
                {
                    nudStartFreq.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "STOPFREQ")
                {
                    nudStopFreq.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "STEP")
                {
                    nudStep.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "DWELLTIME")
                {
                    nudDwellTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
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
            return true;
        }

        public void Stop()
        {
            timer1.Stop();
            m_wf.Finished(true);
            m_sgIf.PowerOff();
            m_sgIf.PowerOff_Port2();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            double iTotalTime = GetTotalTime() * 10;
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

        }
    }
}