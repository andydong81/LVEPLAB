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
    public partial class CATL_Square_voltage : UserControl
    {
        SgIf m_sgIf = null;
        ArrayList m_alFreq;

        public CATL_Square_voltage(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            //DrawWave();
        }

        private void nudStartFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudStopFreq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudSweepDuration_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private SimpleTable GetFMWave( )
        {
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUpp = Convert.ToDouble(nudUpp.Value) * dAttn;
            double dUsmax = Convert.ToDouble(nudUsmax.Value) * dAttn;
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
            if( cbxSweepMode.Text == "LIN" )
            {
                for (iN = 1000; iN < 1000000; iN += 1000 )
                {
                    dFreqStep = (dStopFreq - dStartFreq) / Convert.ToDouble(iN);
                    dTotalTime = 0;
                    for( int i = 0; i < iN; i ++ )
                    {
                        double dTime = 1.0 / (dStartFreq + i * dFreqStep);
                        dTotalTime += dTime;
                    }
                    if( dTotalTime >= dT )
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
                for( iN = iN1; iN < iN2; iN ++ )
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
                    int iSampleNum = Convert.ToInt32( dTime / dSampleTime );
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
            else if (cbxSweepMode.Text == "LOG")
            {
                for (iN = 1000; iN < 1000000; iN += 1000)
                {
                    dFreqStep = dStopFreq / dStartFreq;
                    dFreqStep = Math.Pow(dFreqStep, 1.0 / iN);
                    dFreqStep -= 1;
                    dTotalTime = 0;
                    for (int i = 0; i < iN; i++)
                    {
                        double dTime = 1.0 / (dStartFreq * Math.Pow( 1+dFreqStep, i));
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
                for (iN = iN1+1; iN < iN2; iN++)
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
                    dFreq = dFreq * (1 + dFreqStep);
                }
            }

            int iRowCount = stbl.RowCount;
            double dT_1 = Convert.ToDouble( stbl.GetValue(iRowCount-1, 0) );
            for (int i = iRowCount - 1; i >= 0; i--)
            {
                double dX = (double)stbl.GetValue(i, 0);
                double dY = (double)stbl.GetValue(i, 1);
                stbl.AddRow(dT_1 + dT_1 - dX, dY);
            }
            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetFMWave();
            if (stbl == null)
                return;

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("STARTFREQ");
            xe2.InnerText = nudStartFreq.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STOPFREQ");
            xe2.InnerText = nudStopFreq.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DURATION");
            xe2.InnerText = nudSweepDuration.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudSweepTimes.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("VPP");
            xe2.InnerText = nudUpp.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("Usmax");
            xe2.InnerText = nudUsmax.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("WAVEFORM");
            xe2.InnerText = cbxWaveForm.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SWEEPMODE");
            xe2.InnerText = cbxSweepMode.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("LINSTEP");
            xe2.InnerText = nudLINStep.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("LOGSTEP");
            xe2.InnerText = nudLogStep.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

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

                if (xe_1.Name == "DURATION")
                {
                    nudSweepDuration.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudSweepTimes.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "VPP")
                {
                    nudUpp.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "Usmax")
                {
                    nudUsmax.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "WAVEFORM")
                {
                    cbxWaveForm.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "SWEEPMODE")
                {
                    cbxSweepMode.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "LINSTEP")
                {
                    nudLINStep.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "LOGSTEP")
                {
                    nudLogStep.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            BuildFrequencyList();
            return Convert.ToDouble(nudSweepTimes.Value * m_alFreq.Count);
        }

        private void BuildFrequencyList()
        {
            double dStartFreq = Convert.ToDouble(nudStartFreq.Value) / 1000.0;
            double dStopFreq = Convert.ToDouble(nudStopFreq.Value) / 1000.0;
            string strSweepMode = "";
            this.Invoke(
                         (MethodInvoker)delegate
                         {
                             strSweepMode = cbxSweepMode.Text;
                         });
            double dLINStep = Convert.ToDouble(nudLINStep.Value) / 1000.0;
            double dLogStep = Convert.ToDouble(nudLogStep.Value) / 100.0 + 1.0;

            m_alFreq = new ArrayList();
            if (strSweepMode == "LIN")
            {
                double dFreq = dStartFreq;
                while (dFreq < dStopFreq)
                {
                    m_alFreq.Add(dFreq);
                    dFreq += dLINStep;
                }
                m_alFreq.Add(dStopFreq);
            }
            else
            {
                double dFreq = dStartFreq;
                while (dFreq < dStopFreq)
                {
                    m_alFreq.Add(dFreq);
                    dFreq *= dLogStep;
                }
                m_alFreq.Add(dStopFreq);
            }
        }

        string strWaveForm = "SINE";
        string strSweepStepMode = "LOG";
        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            strWaveForm = cbxWaveForm.Text;
            strSweepStepMode = cbxSweepMode.Text;
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            double dStartFreq = Convert.ToDouble(nudStartFreq.Value) / 1000.0;
            double dStopFreq = Convert.ToDouble(nudStopFreq.Value) / 1000.0;
            BuildFrequencyList();

            double dTime = Convert.ToDouble(nudSweepDuration.Value) / 2.0;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUsmax = Convert.ToDouble( nudUsmax.Value ) * dAttn;
            double dUpp = Convert.ToDouble(nudUpp.Value) * dAttn;
            double dDCOffset = dUsmax - dUpp / 2;
            int iSweepDuration = Convert.ToInt32( Convert.ToDouble( nudSweepDuration.Value ) * 1000 );
            int iTimes = Convert.ToInt32(nudSweepTimes.Value);
            int iTotalTime = iTimes * m_alFreq.Count;

            string strWaveForm = "";
            this.Invoke(
                         (MethodInvoker)delegate
                         {
                             strWaveForm = cbxWaveForm.Text;
                         });

            if (strWaveForm == "SQUARE")
            {
                m_sgIf.SetCWPulse(50);
            }
            else
                m_sgIf.Initialize();

            m_sgIf.SetDCOffset(dDCOffset);
            m_sgIf.SetACPower(dUpp, "VPP");
            m_sgIf.SetCarrierFrequency((double)m_alFreq[0]);
            m_sgIf.PowerOn();
            for (int i = 1; i <= m_alFreq.Count; i++)
            {
                System.Threading.Thread.Sleep(iSweepDuration);
                backgroundWorker1.ReportProgress(i);
                if (backgroundWorker1.CancellationPending)
                    return;
                if (i == m_alFreq.Count)
                    return;
                m_sgIf.SetCarrierFrequency((double)m_alFreq[i]);
            }
            m_sgIf.PowerOff();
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

        private void cbxSweepMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void cbxWaveForm_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUsmax_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudLINStep_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudLogStep_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}