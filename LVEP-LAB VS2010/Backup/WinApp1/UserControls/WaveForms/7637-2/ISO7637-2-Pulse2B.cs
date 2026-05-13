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
    public partial class ISO7637_2_Pulse2b : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleTime = 0.00002;
        double dSampleRate = 50000;
        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;

        public ISO7637_2_Pulse2b(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            this.Dock = DockStyle.Fill;

            if (testLevel == Const.ISO7637_2.Pulse_2B.str12V)
            {
                nudUA.Value = 13.5M;
                nudUS.Value = 10M;
            }
            else if (testLevel == Const.ISO7637_2.Pulse_2B.str24V)
            {
                nudUA.Value = 27M;
                nudUS.Value = 20M;
            }
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetPulseData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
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

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUS.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T12");
            xe2.InnerText = nudt12.Value.ToString();
            xe1.AppendChild( xe2 );

            xe2 = xmlDoc.CreateElement("T6" );
            xe2.InnerText = nudt6.Value.ToString();
            xe1.AppendChild( xe2 );

            xe2 = xmlDoc.CreateElement("TR");
            xe2.InnerText = nudtr.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TD");
            xe2.InnerText = nudtd.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("POWERONTIME");
            xe2.InnerText = nudPowerOnTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("POWEROFFTIME");
            xe2.InnerText = nudPowerOffTime.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "US")
                {
                    nudUS.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T12")
                {
                    nudt12.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T6")
                {
                    nudt6.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TR")
                {
                    nudtr.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TD")
                {
                    nudtd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "CYCLES")
                {
                    nudCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "POWERONTIME")
                {
                    nudPowerOnTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "POWEROFFTIME")
                {
                    nudPowerOffTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            double dT = Convert.ToDouble( nudt12.Value ) / 1000.0
                        +Convert.ToDouble(nudt6.Value) / 1000.0
                        + Convert.ToDouble(nudtd.Value);
            dT *= Convert.ToDouble(nudCycles.Value);
            dT += Convert.ToDouble(nudPowerOnTime.Value);
            dT += Convert.ToDouble(nudPowerOffTime.Value);

            return dT;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (!m_sgIf.SupportARBSequence())
            {
                MessageBox.Show("Sequence not supported");
                return false;
            }

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            SimpleTable stbl_1 = GetPulseData();
            ArrayList alData = new ArrayList();
            for( int i = 0; i < stbl_1.RowCount; i ++ )
            {
                double dLevel = Convert.ToDouble( stbl_1.GetValue( i, 1 )) ;
                alData.Add(dLevel);
            }
            alWaveNames.Add( "mydata" );
            alWaveData.Add(alData);

            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            ArrayList alData_PowerOn = new ArrayList();
            int iNum = Convert.ToInt32(1.0 / dSampleTime);
            double dPowerLevel = dAttn * Convert.ToDouble(nudUA.Value);
            for (int i = 0; i < iNum; i++)
            {
                alData_PowerOn.Add(dPowerLevel);
            }
            alWaveNames.Add("poweron");
            alWaveData.Add(alData_PowerOn);

            ArrayList alData_PowerOff = (ArrayList)alData_PowerOn.Clone();
            alWaveNames.Add("poweroff");
            alWaveData.Add(alData_PowerOff);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add( "poweron" );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(nudPowerOnTime.Value) );
            alPlayWaveMarkPoints.Add( 10 );

            for (int i = 0; i < Convert.ToInt32(nudCycles.Value); i ++ )
            {
                alPlayWaveNames.Add("mydata");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("poweroff");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudPowerOffTime.Value));
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = dAttn * Convert.ToDouble(nudUA.Value);
            m_sgIf.SetACPower(dVpp, "VPP");
            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private SimpleTable GetPulseData()
        {
            SimpleTable stbl_1 = new SimpleTable(2);
            int iNum = Convert.ToInt32( Convert.ToDouble(nudt12.Value) / 0.8 / dSampleTime / 1000);
            double dT = 0;
            double dUA = Convert.ToDouble( nudUA.Value * nudAttn.Value / 100M );
            for (int i = 0; i < iNum; i++)
            {
                stbl_1.AddRow( dT, dUA * ( 1.0 - Convert.ToDouble(i)/ Convert.ToDouble( iNum)));
                dT += (dSampleTime * 1000);
            }

            SimpleTable stbl_2 = new SimpleTable( 2 );
            iNum = Convert.ToInt32( Convert.ToDouble(nudt6.Value) / dSampleTime / 1000);
            dT = 0;
            for( int i = 0; i < iNum; i ++ )
            {
                stbl_2.AddRow( dT, 0.0 );
                dT += (dSampleTime * 1000);
            }

            SimpleTable stbl_3 = GetDoubleExpData();

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                stbl.AddRow(stbl_1.GetValue(i, 0), stbl_1.GetValue(i, 1));
            }

            double dT1 = dSampleTime * stbl_1.RowCount * 1000;
            for (int i = 0; i < stbl_2.RowCount; i++)
            {
                dT = Convert.ToDouble(stbl_2.GetValue(i, 0));
                stbl.AddRow(dT + dT1, stbl_2.GetValue(i, 1));
            }

            dT1 += (dSampleTime * stbl_2.RowCount * 1000);
            for (int i = 0; i < stbl_3.RowCount; i++)
            {
                dT = Convert.ToDouble(stbl_3.GetValue(i, 0));
                stbl.AddRow(dT + dT1, stbl_3.GetValue(i, 1));
            }

            return stbl;
        }

        public SimpleTable GetDoubleExpData() // 时间单位为ms
        {
            double dAlphaStart = 0.001;
            double dAlphaStep = 0.0001;
            double dXStart = 0.001;
            double dXStep = 0.0002;

            double dAlpha1 = dAlphaStart;
            double dX = 0.0;
            double dX1 = dXStart;
            double dFmax = 0.0;
            double dTr = Convert.ToDouble(nudtr.Value.ToString());
            double dTd = Convert.ToDouble(nudtd.Value.ToString()) * 1000.0;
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

            for (int i = 0; i < 1000; i++)
            {
                dAlpha1 = dAlphaStart;
                for (int j = 0; j < 1000; j++)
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
            double dUs = Convert.ToDouble(nudUS.Value) * dAttn;
            dK = dUs / dFmax;

            double dPeriod = Convert.ToDouble(nudtd.Value * 2 * 1000);
            int iPoints = Convert.ToInt32(dPeriod / 1000 / dSampleTime);
            double dStep = dPeriod / iPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");
            while (true)
            {
                double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                stbl.AddRow(dT, dY);
                dT += dStep;
                if (dT > dPeriod)
                    break;
            }

            return stbl;
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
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

        private void nudUA_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUS_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudt12_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudt6_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudtr_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudtd_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudPowerOnTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudPowerOffTime_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}