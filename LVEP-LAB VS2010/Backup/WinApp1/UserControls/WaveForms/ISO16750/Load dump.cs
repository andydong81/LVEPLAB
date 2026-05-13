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
    public partial class Load_dump : UserControl
    {
        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;
        SgIf m_sgIf;

        public Load_dump(string testLevel, string testSeverity)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;
            //DrawWave();

            if (testLevel == Const.ISO16750.LoadDump.TestLevel._12V)
            {
                if (testSeverity == Const.ISO16750.LoadDump.TestSeverity.strTestA)
                {
                    nudUS.Value = 90M;
                    nudUsStar.Value = 90M;
                }
                else if (testSeverity == Const.ISO16750.LoadDump.TestSeverity.strTestB)
                {
                    nudUS.Value = 180M;
                    nudUsStar.Value = 180M;
                }
            }
            else if (testLevel == Const.ISO16750.LoadDump.TestLevel._24V)
            {
                if (testSeverity == Const.ISO16750.LoadDump.TestSeverity.strTestA)
                {
                    nudUS.Value = 90M;
                    nudUsStar.Value = 35M;
                }
                else if (testSeverity == Const.ISO16750.LoadDump.TestSeverity.strTestB)
                {
                    nudUS.Value = 180M;
                    nudUsStar.Value = 58M;
                }
            }
        }

        private void nudUsmin_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudFallHoldingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudDropPercentage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUsminHoldingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudStartingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUsStar_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            double dAlphaStart = 0.001;
            double dAlphaStep = 0.0001;
            double dXStart = 0.01;
            double dXStep = 0.0002;

            double dAlpha1 = dAlphaStart;
            double dX = 0.0;
            double dX1 = dXStart;
            double dFmax = 0.0;
            double dTr = Convert.ToDouble( nudTr.Value.ToString() );
            double dTd = Convert.ToDouble(nudTd.Value.ToString() );
            double dFactor = 1;

            if (dTd <= 20)
            {
                dTd *= dFactor;
                dTr *= dFactor;
            }
            else if (dTd >= 1000)
            {
                dFactor = 1000 / dTd;
                dTd *= dFactor;
                dTr *= dFactor;
            }

            double dErr = 1000;

            for( int i = 0; i < 1000; i ++ )
            {
                dAlpha1 = dAlphaStart;
                for( int j = 0; j < 1000; j ++ )
                {
                    double dFmax1 = Math.Pow(dX1, dX1 / (1.0 - dX1)) - Math.Pow(dX1, 1.0 / (1.0 - dX1));
                    double dYr = Math.Exp(-dAlpha1 * dTr) - Math.Exp(-dAlpha1 / dX1 * dTr);
                    double dYd = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX1 * dTd);

                    double dErr1 = Math.Abs(dYr - dFmax1 * 0.9) + Math.Abs(dYd - dFmax1 * 0.1);
                    if (dErr1 < dErr)
                    {
                        dAlpha = dAlpha1;
                        dX = dX1;
                        dFmax = dFmax1;
                        dErr = dErr1;
                    }

                    dAlpha1 += dAlphaStep;
                }
                dX1 += dXStep;
            }

            dAlpha *= dFactor;

            //dAlpha = 0.01;
            //double dX = 0.1;

            //double dFmax = 0.0;
            //for (int i = 0; i < 100; i++)
            //{
            //    dFmax = Math.Pow(dX, dX / (1.0 - dX)) - Math.Pow(dX, 1.0 / (1.0 - dX));
            //    double dBeta1 = dAlpha / dX;
            //    double dAlpha1 = -1.0/dTr * Math.Log( Math.E, 0.9*dFmax + Math.Exp(-dBeta1 * dTr ) );
            //    double dX1 = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX * dTd) - 0.1 * dFmax + dX;
            //    dAlpha = dAlpha1;
            //    dX = (dX1 < 0) ? 0.1 : dX1;
            //}

            //MessageBox.Show("dAlpha=" + dAlpha.ToString("##0.000000") + ";" + "dX=" + dX.ToString("##0.000000"));

            dBeta = dAlpha / dX;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUs = Convert.ToDouble( nudUS.Value) * dAttn;
            double dUA = Convert.ToDouble( nudUA.Value) * dAttn;
            double dUsStar = Convert.ToDouble(nudUsStar.Value) * dAttn;
            dK = (dUs- dUA) / dFmax;

            double dPeriod = Convert.ToDouble(nudPeriod.Value * 1000);
            int iPoints = 10001;
            double dStep = dPeriod / iPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");
            while (true)
            {
                double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                dY += dUA;
                if (dY > dUsStar)
                    dY = dUsStar;
                stbl.AddRow(dT, dY);
                dT += dStep;
                if (dT > dPeriod)
                    break;
                if (stbl.RowCount >= 65535)
                {
                    stbl.SetTag(0, "ERR");
                    break;
                }
            }

            if (cbNegative.Checked)
            {
                for (int i = 0; i < stbl.RowCount; i++)
                {
                    double level = Convert.ToDouble( stbl.GetValue( i, 1));
                    stbl.SetValue(i, 1, -level);
                }
            }
            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUS.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PERIOD");
            xe2.InnerText = nudPeriod.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement( "USSTART" );
            xe2.InnerText = nudUsStar.Value.ToString();
            xe1.AppendChild( xe2 );

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("NEGATIVE");
            xe2.InnerText = cbNegative.Checked ? "true" : "false";
            xe1.AppendChild( xe2);

            xe2 = xmlDoc.CreateElement("DELAYINTERVAL");
            xe2.InnerText = nudDelayInterval.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "US")
                {
                    nudUS.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TR")
                {
                    nudTr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TD")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PERIOD")
                {
                    nudPeriod.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if( xe_1.Name == "USSTART" )
                {
                    nudUsStar.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudTimes.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "NEGATIVE")
                {
                    cbNegative.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }

                if (xe_1.Name == "DELAYINTERVAL")
                {
                    nudDelayInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble((nudPeriod.Value + nudDelayInterval.Value/1000) * nudTimes.Value);
        }

        double dDCOffset = 0;
        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf)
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

        bool bDataErr = false;
        bool bSupportSequencyErr = false;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            bDataErr = false;
            bSupportSequencyErr = false;
            SimpleTable stbl = GetWaveData();
            if (stbl.GetTag(0) != "")
            {
                bDataErr = true;
                return;
            }

            ArrayList al = new ArrayList();
            double dMax = -1000.0;
            double dMin = 1000.0;

            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dVal = Convert.ToDouble(stbl.GetValue(i, 1)) + dDCOffset;
                if (dMin > dVal)
                    dMin = dVal;
                if (dMax < dVal)
                    dMax = dVal;

                al.Add(dVal);
            }

            if (nudDelayInterval.Value <= 0)
            {
                double dFreq = 1.0 / Convert.ToDouble(nudPeriod.Value);
                m_sgIf.SetCarrierFrequency(dFreq / 1000000.0);
                m_sgIf.SetAnywave(al, dMax, dMin, "STARTP");
                m_sgIf.SetACPower((dMax - dMin), "VPP");
                m_sgIf.PowerOn();
            }
            else
            {
                if (!m_sgIf.SupportARBSequence())
                {
                    bSupportSequencyErr = true;
                    return;
                }

                ArrayList alWaveNames = new ArrayList();
                ArrayList alWaveData = new ArrayList();

                ArrayList alData_exp = new ArrayList();
                for (int i = 0; i < stbl.RowCount; i++)
                {
                    alData_exp.Add( Convert.ToDouble( stbl.GetValue( i, 1)));
                }
                alWaveNames.Add("myexp");
                alWaveData.Add( alData_exp );

                dMax = -1000;
                dMin = 1000;
                for (int i = 0; i < alData_exp.Count; i++)
                {
                    double val = (double)alData_exp[i];
                    if (val > dMax)
                        dMax = val;
                    if( val < dMin )
                        dMin = val;
                }

                dMax = Math.Max(Math.Abs(dMax), Math.Abs(dMin));
                ArrayList alData_int = new ArrayList();
                double dStep = Convert.ToDouble(nudPeriod.Value) / stbl.RowCount;
                double dInterval = Convert.ToDouble(nudDelayInterval.Value) / 1000;
                int iPoints = Convert.ToInt32(dInterval / dStep);
                int iRepeatTimes = 1;
                if (iPoints > 1000)
                    iRepeatTimes = iPoints / 1000;
                iPoints = iPoints / iRepeatTimes;
                double level = Convert.ToDouble( stbl.GetValue( stbl.RowCount-1, 1));
                for (int i = 0; i < iPoints; i++)
                {
                    alData_int.Add(level / dMax);
                }
                alWaveNames.Add("myint");
                alWaveData.Add(alData_int);

                ArrayList alPlayWaveNames = new ArrayList();
                ArrayList alPlayWaveRepeatTimes = new ArrayList();
                ArrayList alPlayWaveMarkPoints = new ArrayList();

                alPlayWaveNames.Add("myexp");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("myint");
                alPlayWaveRepeatTimes.Add(iRepeatTimes);
                alPlayWaveMarkPoints.Add(10);

                double dSampleRate = 1.0 / dStep;
                m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                    alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

                double dVpp = Convert.ToDouble(nudUS.Value - nudUA.Value) + dDCOffset;
                m_sgIf.SetACPower(dVpp, "VPP");
                m_sgIf.PowerOn();
            }

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime * 10);
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if (i % 10 == 0)
                {
                    backgroundWorker1.ReportProgress(i/10);
                }
                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (bDataErr)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("点数太大，请缩短T1");
                else
                    MessageBox.Show("Too many points, please reduce T1");
            }
            if( bSupportSequencyErr )
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("信号源不支持sequence模式");
                else
                    MessageBox.Show("Signal generator should support sequence");
            }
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

        private void cbNegative_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}