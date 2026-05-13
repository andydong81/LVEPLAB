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
    public partial class VW_EHV_10_Rapid : UserControl
    {
        SgIf m_sgIf;

        public VW_EHV_10_Rapid(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;
            //DrawWave();

            if (testLevel == Const.VolksWagen.EHV_10.strSeverity_1)
            {
            }
            else if (testLevel == Const.VolksWagen.EHV_10.strSeverity_2)
            {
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

        public SimpleTable GetWaveData()
        {
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");

            double dRiseTime = Convert.ToDouble(nudTr.Value) / 1000.0;
            double dHoldTime = Convert.ToDouble(nudTd.Value) / 1000.0;
            int iTotalPoints = 60000;
            double dStep = dHoldTime / iTotalPoints;
            int iRiseNum = Convert.ToInt32(dRiseTime / dStep);
            double dSlope = 1.0 / dRiseTime;
            double dV = Convert.ToDouble(nudUS.Value * nudAttn.Value / 100M);
            for (int i = 0; i < iRiseNum; i++)
            {
                double dTime = dStep * i;
                double dVal = dTime * dSlope;
                stbl.AddRow(dTime * 1000, dVal * dV);
            }
            double dAlpha = -Convert.ToDouble(nudExp.Value);
            for (int i = iRiseNum; i <= iTotalPoints; i++)
            {
                double dTime = dStep * i;
                double dVal = Math.Exp(dAlpha * (dTime-dRiseTime));
                stbl.AddRow(dTime * 1000, dVal * dV);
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

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudTr.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("EXP");
            xe2.InnerText = nudExp.Value.ToString();
            xe1.AppendChild(xe2);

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

                if (xe_1.Name == "EXP")
                {
                    nudExp.Value = Convert.ToDecimal(xe_1.InnerText);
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
            return Convert.ToDouble( nudTd.Value / 1000 * nudTimes.Value) + 5;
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
                double dVal = Convert.ToDouble(stbl.GetValue(i, 1));
                if (dMin > dVal)
                    dMin = dVal;
                if (dMax < dVal)
                    dMax = dVal;

                al.Add(dVal);
            }

            if (nudDelayInterval.Value <= 0)
            {
                double dFreq = 1.0 / Convert.ToDouble(nudTd.Value / 1000);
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
                    alData_exp.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
                }
                alWaveNames.Add("myexp");
                alWaveData.Add(alData_exp);

                dMax = -1000;
                dMin = 1000;
                for (int i = 0; i < alData_exp.Count; i++)
                {
                    double val = (double)alData_exp[i];
                    if (val > dMax)
                        dMax = val;
                    if (val < dMin)
                        dMin = val;
                }

                dMax = Math.Max(Math.Abs(dMax), Math.Abs(dMin));
                ArrayList alData_int = new ArrayList();
                double dStep = Convert.ToDouble(nudTd.Value/1000) / stbl.RowCount;
                double dInterval = Convert.ToDouble(nudDelayInterval.Value) / 1000;
                int iPoints = Convert.ToInt32(dInterval / dStep);
                int iRepeatTimes = 1;
                if (iPoints > 1000)
                    iRepeatTimes = iPoints / 1000;
                iPoints = iPoints / iRepeatTimes;
                double level = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 1));
                for (int i = 0; i < iPoints; i++)
                {
                    alData_int.Add( 0.0 );
                }
                alWaveNames.Add("myint");
                alWaveData.Add(alData_int);

                ArrayList alPlayWaveNames = new ArrayList();
                ArrayList alPlayWaveRepeatTimes = new ArrayList();
                ArrayList alPlayWaveMarkPoints = new ArrayList();

                alPlayWaveNames.Add("myint");
                alPlayWaveRepeatTimes.Add(iRepeatTimes);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("myexp");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                double dSampleRate = 1.0 / dStep;
                m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                    alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

                double dVpp = Convert.ToDouble(nudUS.Value);
                double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
                m_sgIf.SetACPower(dVpp * dAttn, "VPP");
                m_sgIf.PowerOn();
            }

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime * 10);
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

        private void nudExp_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}