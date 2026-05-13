using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DriverIf;

namespace LFILAB.WaveForms
{
    public partial class Momentary_drop : UserControl
    {
        SgIf m_sgIf = null;

        public Momentary_drop(string strTestLevel, string strTestSeverity)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            //DrawWave();

            if (strTestLevel == Const.ISO16750.MomentoryDrop.TestLevel._12V)
            {
                nudFallingLevel.Value = 4.5M;
                if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeA)
                    nudUsmin.Value = 6M;
                else if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeB)
                    nudUsmin.Value = 8M;
                else if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeC)
                    nudUsmin.Value = 9M;
                else if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeD)
                    nudUsmin.Value = 10.5M;
            }
            else if (strTestLevel == Const.ISO16750.MomentoryDrop.TestLevel._24V)
            {
                nudFallingLevel.Value = 9M;
                if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeE)
                    nudUsmin.Value = 10M;
                else if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeF)
                    nudUsmin.Value = 16M;
                else if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeG)
                    nudUsmin.Value = 22M;
                else if (strTestSeverity == Const.ISO16750.MomentoryDrop.Code.strCodeH)
                    nudUsmin.Value = 18M;
            }
        }

        public SimpleTable GetWaveData()
        {
            int iPoints = 8001;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dT = Convert.ToDouble(nudTestTime.Value);
            double dX = 0;
            double dStep = dT / (iPoints - 1);
            double dFallingTime = Convert.ToDouble(nudFallingTime.Value);
            double dRisingTime = Convert.ToDouble(nudRisingTime.Value);
            double dUsmin =  Convert.ToDouble(nudUsmin.Value) * dAttn;
            double dFallingLevel = Convert.ToDouble(nudFallingLevel.Value) * dAttn;

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iPoints; i++)
            {
                if ((dX >= dFallingTime) && (dX <= dRisingTime))
                    stbl.AddRow(dX, dFallingLevel);
                else
                    stbl.AddRow(dX, dUsmin);

                dX += dStep;
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private void nudFallingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudRisingTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudFallingLevel_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUsmin_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("FALLINGTIME");
            xe2.InnerText = nudFallingTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("RISINGTIME");
            xe2.InnerText = nudRisingTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FALLINGLEVEL");
            xe2.InnerText = nudFallingLevel.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("USMIN");
            xe2.InnerText = nudUsmin.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTTIME");
            xe2.InnerText = nudTestTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "FALLINGTIME")
                {
                    nudFallingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "RISINGTIME")
                {
                    nudRisingTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "FALLINGLEVEL")
                {
                    nudFallingLevel.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "USMIN")
                {
                    nudUsmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTTIME")
                {
                    nudTestTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudTimes.Value = Convert.ToInt32(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudTestTime.Value * nudTimes.Value);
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

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int iFallingTime = Convert.ToInt32(nudFallingTime.Value * 1000);
            int iRisingTime = Convert.ToInt32((nudRisingTime.Value - nudFallingTime.Value) * 1000);
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            double dUSMin = Convert.ToDouble(nudUsmin.Value) * dAttn + dDCOffset;
            double dFallingLevel = Convert.ToDouble(nudFallingLevel.Value) * dAttn + dDCOffset;
            int iTotalTime = Convert.ToInt32(nudTestTime.Value * 1000);
            int iTimes = Convert.ToInt32(nudTimes.Value );

            m_sgIf.SetDCOffset(0);
            for (int j = 0; j < iTimes; j++)
            {
                m_sgIf.SetDC();
                m_sgIf.SetPower(dUSMin, "V");
                m_sgIf.PowerOn();
                int n = iFallingTime / 1000;
                for (int i = 0; i < n; i++)
                {
                    if (backgroundWorker1.CancellationPending)
                        return;
                    System.Threading.Thread.Sleep(1000);
                    backgroundWorker1.ReportProgress(0);
                }

                m_sgIf.SetPower(dFallingLevel, "V");
                System.Threading.Thread.Sleep(iRisingTime);

                m_sgIf.SetPower(dUSMin, "V");
                int iEndingTime = iTotalTime - iFallingTime - iRisingTime;
                n = iEndingTime / 1000;
                for (int i = 0; i < n; i++)
                {
                    if (backgroundWorker1.CancellationPending)
                        return;
                    System.Threading.Thread.Sleep(1000);
                    backgroundWorker1.ReportProgress(0);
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
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }
    }
}