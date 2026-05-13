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
    public partial class Superimposed_alternating_voltage : UserControl
    {
        SgIf m_sgIf = null;

        public Superimposed_alternating_voltage( string strTestLevel, string strTestSeverity )
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");

            this.Dock = DockStyle.Fill;

            if (strTestLevel == Const.ISO16750.SupperImposedAV.TestLevel.str12V)
            {
                switch (strTestSeverity)
                {
                    case Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity1:
                        nudUsmax.Value = 16M;
                        nudUpp.Value = 1M;
                        break;
                    case Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity2:
                        nudUsmax.Value = 16M;
                        nudUpp.Value = 4M;
                        break;
                    case Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity4:
                        nudUsmax.Value = 16M;
                        nudUpp.Value = 2M;
                        break;
                    default:
                        break;
                }
            }
            else if (strTestLevel == Const.ISO16750.SupperImposedAV.TestLevel.str24V)
            {
                switch (strTestSeverity)
                {
                    case Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity1:
                        nudUsmax.Value = 32M;
                        nudUpp.Value = 1M;
                        break;
                    case Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity2:
                        nudUsmax.Value = 32M;
                        nudUpp.Value = 4M;
                        break;
                    case Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity3:
                        nudUsmax.Value = 32M;
                        nudUpp.Value = 10M;
                        break;
                    default:
                        break;
                }
            }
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
            xe2.InnerText = nud1.Value.ToString();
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
                    nud1.Value = Convert.ToDecimal(xe_1.InnerText);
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
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudSweepDuration.Value * nud1.Value);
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
            double dLowFreq =  Convert.ToDouble( nudStartFreq.Value) / 1000000;
            double dHighFreq = Convert.ToDouble(nudStopFreq.Value) / 1000000;
            double dTime = Convert.ToDouble(nudSweepDuration.Value) / 2.0;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUsmax = Convert.ToDouble( nudUsmax.Value ) * dAttn;
            double dUpp = Convert.ToDouble(nudUpp.Value) * dAttn;
            double dDCOffset = dUsmax - dUpp / 2;
            int iTimes = Convert.ToInt32(nud1.Value);
            int iTotalTime = 0;
            bool bLog = true;
            if (strSweepStepMode == "LOG")
                bLog = true;
            else if (strSweepStepMode == "LIN")
                bLog = false;

            for (int j = 0; j < iTimes; j++)
            {
                m_sgIf.SetFreqSweep(dLowFreq, dHighFreq, dTime, bLog, strWaveForm);
                m_sgIf.SetDCOffset(dDCOffset);
                m_sgIf.SetACPower(dUpp, "VPP");
                m_sgIf.PowerOn();
                m_sgIf.StartFreqSweep();
                int n = Convert.ToInt32(dTime * 1000) / 1000;
                for (int i = 0; i < n; i++)
                {
                    if (backgroundWorker1.CancellationPending)
                        return;
                    System.Threading.Thread.Sleep( 1000 );
                    backgroundWorker1.ReportProgress(++iTotalTime);
                }
                m_sgIf.StopFreqSweep();

                m_sgIf.SetDCOffset(dDCOffset);
                m_sgIf.SetFreqSweep(dHighFreq, dLowFreq, dTime, bLog, strWaveForm);
                m_sgIf.SetACPower(dUpp, "VPP");
                m_sgIf.PowerOn();
                m_sgIf.StartFreqSweep();
                n = Convert.ToInt32(dTime * 1000) / 1000;
                for (int i = 0; i < n; i++)
                {
                    if (backgroundWorker1.CancellationPending)
                        return;
                    System.Threading.Thread.Sleep(1000);
                    backgroundWorker1.ReportProgress(++iTotalTime);
                }
                m_sgIf.StopFreqSweep();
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
    }
}