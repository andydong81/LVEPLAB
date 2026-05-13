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
    public partial class ISO7637_2_Pulse1 : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleTime = 0.0000001;
        double dSampleRate = 10000000;
        double dAlpha = 1.0;
        double dBeta = 0.1;
        double dK = 1.0;
        string m_strTestLevel;

        public ISO7637_2_Pulse1(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            this.Dock = DockStyle.Fill;

            if (testLevel == Const.ISO7637_2.Pulse_2B.str12V)
            {
                nudUA.Value = 13.5M;
                nudtr.Value = 1M;
                nudtd.Value = 2M;
                nudUS.Value = -100M;
                cbxPS.Text = "12V";
            }
            else if (testLevel == Const.ISO7637_2.Pulse_2B.str24V)
            {
                nudUA.Value = 27M;
                nudtr.Value = 3M;
                nudtd.Value = 1M;
                nudUS.Value = -600M;
                cbxPS.Text = "24V";
            }

            m_strTestLevel = testLevel;
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            double dUA = Convert.ToDouble(nudUA.Value) * dAttn;
            double dUS = Convert.ToDouble(nudUS.Value) * dAttn;
            double dT1 = Convert.ToDouble(nudT1.Value) * 1000;
            double dT2 = Convert.ToDouble(nudT2.Value);
            double dT3 = Convert.ToDouble(nudT3.Value) / 1000;

            double dT = 0;  //ms
            stbl.AddRow(dT, dUA);
            dT += (dT1 - dT2);
            stbl.AddRow(dT, dUA);
            stbl.AddRow(dT, 0);
            dT += dT3;
            stbl.AddRow(dT, 0);

            SimpleTable stblExp = GetPulseData();
            for (int i = 0; i < stblExp.RowCount; i++)
            {
                double t = Convert.ToDouble(stblExp.GetValue(i, 0));
                double val = Convert.ToDouble(stblExp.GetValue(i, 1));
                stbl.AddRow(dT + t, val);
            }
            dT += Convert.ToDouble(stblExp.GetValue(stblExp.RowCount - 1, 0));

            stbl.AddRow(dT, dUA);
            dT += (dT1-dT2);
            stbl.AddRow(dT, dUA);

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

            xe2 = xmlDoc.CreateElement("T1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild( xe2 );

            xe2 = xmlDoc.CreateElement("T2" );
            xe2.InnerText = nudT2.Value.ToString();
            xe1.AppendChild( xe2 );

            xe2 = xmlDoc.CreateElement("T3");
            xe2.InnerText = nudT3.Value.ToString();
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

            xe2 = xmlDoc.CreateElement("PS");
            xe2.InnerText = cbxPS.Text;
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
                if (xe_1.Name == "T1")
                {
                    nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T2")
                {
                    nudT2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "T3")
                {
                    nudT3.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "PS")
                {
                    cbxPS.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        int iTotalCount = 0;
        public double GetTotalTime()
        {
            if (m_sgIf.GetMyName() == "NSG5500")
            {
                if (cbxPS.Text == "12V")
                {
                    iTotalCount = 5000;
                }
                else if (cbxPS.Text == "24V")
                {
                    iTotalCount = 500;
                }
                return iTotalCount;
            }
            else
            {
                double dT = Convert.ToDouble(nudPowerOnTime.Value);
                dT += (Convert.ToDouble(nudT1.Value * nudCycles.Value));
                dT += Convert.ToDouble(nudPowerOffTime.Value);

                return dT;
            }
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            return Start_Pulse1( );
        }

        private bool Start_Pulse1()
        {
            if (m_sgIf.GetMyName() == "NSG5500")
            {
                //m_sgIf.Write("*CLS\r");
                m_sgIf.Query(":INST:IDEN?\r");
                QuerySystemErr();

                ArrayList al = new ArrayList();
                al.Add(":OUTP:OFFS OFF\r");
                al.Add(":MDEB:AUTO ON\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                timer2.Start();
                return true;
            }
            else
            {
                if (!m_sgIf.SupportARBSequence())
                {
                    MessageBox.Show("Sequence not supported");
                    return false;
                }

                ArrayList alWaveData = new ArrayList();
                ArrayList alWaveNames = new ArrayList();

                double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
                double dUA = Convert.ToDouble(nudUA.Value) * dAttn;
                double dT1 = Convert.ToDouble(nudT1.Value);
                double dT2 = Convert.ToDouble(nudT2.Value) / 1000;
                double dT3 = Convert.ToDouble(nudT3.Value) / 1000000;

                ArrayList al_0_100us = new ArrayList();
                int iPoints = Convert.ToInt32(dT3 / dSampleTime);
                for (int i = 0; i < iPoints; i++)
                {
                    al_0_100us.Add(0.0);
                }
                alWaveData.Add(al_0_100us);
                alWaveNames.Add("zero");

                ArrayList alUA_1ms = new ArrayList();
                iPoints = Convert.ToInt32(0.001 / dSampleTime);
                for (int i = 0; i < iPoints; i++)
                {
                    alUA_1ms.Add(dUA);
                }
                alWaveData.Add(alUA_1ms);
                alWaveNames.Add("ua");

                ArrayList alPulse = new ArrayList();
                SimpleTable stbl = GetPulseData();
                for (int i = 0; i < stbl.RowCount; i++)
                {
                    alPulse.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
                }
                alWaveData.Add(alPulse);
                alWaveNames.Add("pulse");

                ArrayList alPlayWaveNames = new ArrayList();
                ArrayList alPlayWaveRepeatTimes = new ArrayList();
                ArrayList alPlayWaveMarkPoints = new ArrayList();

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudPowerOnTime.Value) * 1000);
                alPlayWaveMarkPoints.Add(10);

                int iCycles = Convert.ToInt32(nudCycles.Value);
                for (int i = 0; i < iCycles; i++)
                {
                    alPlayWaveNames.Add("zero");
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);

                    alPlayWaveNames.Add("pulse");
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);

                    alPlayWaveNames.Add("zero");
                    int repeat = Convert.ToInt32((dT1 - dT3 - 0.006) * 1000 * 10);
                    alPlayWaveRepeatTimes.Add(repeat);
                    alPlayWaveMarkPoints.Add(10);

                    repeat = Convert.ToInt32((dT1 - dT2) * 1000);
                    alPlayWaveNames.Add("ua");
                    alPlayWaveRepeatTimes.Add(repeat);
                    alPlayWaveMarkPoints.Add(10);
                }

                alPlayWaveNames.Add("ua");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudPowerOffTime.Value) * 1000);
                alPlayWaveMarkPoints.Add(10);

                m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                    alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

                double dVpp = dAttn * Convert.ToDouble(nudUA.Value - nudUS.Value);
                m_sgIf.SetACPower(dVpp, "VPP");
                backgroundWorker1.RunWorkerAsync();
                timer1.Interval = Convert.ToInt32(GetTotalTime() * 1000);
                timer1.Start();
                return true;
            }
        }

        public SimpleTable GetDoubleExpData()
        {
            if (cbxPS.Text == "12V")
                return GetDoubleExpData_12V();
            else
                return GetDoubleExpData_24V();
        }

        public SimpleTable GetDoubleExpData_12V() // 时间单位为s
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

            dFactor = 0.01;
            dTd *= dFactor;
            dTr *= dFactor;

            double dErr = 1000;

            for (int i = 0; i < 2000; i++)
            {
                dAlpha1 = dAlphaStart;
                for (int j = 0; j < 2000; j++)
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

            double dPeriod = Convert.ToDouble(nudtd.Value * 2 * 1000);  // us
            int iPoints = Convert.ToInt32(dPeriod / 1000000 / dSampleTime);
            double dStep = dPeriod / iPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");
            int count = 0;
            while (true)
            {
                double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                stbl.AddRow(dT/1000, dY);
                if (count++ > 10)
                    dT += dStep;
                else
                    dT += (dStep * 2);

                //dT += dStep;
                if (dT > dPeriod)
                    break;
            }

            return stbl;
        }

        public SimpleTable GetPulseData() // 时间单位为s
        {
            double dTr = Convert.ToDouble(nudtr.Value) / 1000000;
            double dTd = Convert.ToDouble(nudtd.Value) / 1000;
            double dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            double dUS = Convert.ToDouble( nudUS.Value) * dAttn;
            double slope = Math.Abs(dUS) / dTr;

            SimpleTable stbl = new SimpleTable(2);
            int iPoints = Convert.ToInt32( dTr / dSampleTime );
            double dT = 0;
            for( int i = 0; i < iPoints + 1; i ++ )
            {
                stbl.AddRow(dT * 1000, dUS * i / iPoints);
                dT += dSampleTime;
            }

            double dTOffset = dT;
            double dAlpha1 = -Math.Log(0.1, Math.E) / dTd;

            /*double dPeriod = Convert.ToDouble(nudtd.Value * 2) / 1000;*/
            double dPeriod = 0.006;
            while (true)
            {
                double level = dUS * Math.Exp(-dAlpha1 * (dT - dTOffset));
                stbl.AddRow(dT * 1000, level);
                dT += dSampleTime;

                if (dT > (dPeriod + dTOffset))
                    break;
            }

            return stbl;
        }

        public SimpleTable GetDoubleExpData_24V() // 时间单位为s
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

            dFactor = 50 / dTd;
            dTd *= dFactor;
            dTr *= dFactor;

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

            double dPeriod = Convert.ToDouble(nudtd.Value * 2 * 1000);  // us
            int iPoints = Convert.ToInt32(dPeriod / 1000000 / dSampleTime);
            double dStep = dPeriod / iPoints;
            double dT = 0;
            SimpleTable stbl = new SimpleTable(2);
            stbl.SetTag(0, "");
            stbl.SetTag(1, "");
            while (true)
            {
                double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                stbl.AddRow(dT / 1000, dY);
                dT += dStep;
                if (dT > dPeriod)
                    break;
            }

            return stbl;
        }

        public void Stop()
        {
            if (m_sgIf.GetMyName() == "NSG5500")
            {
                ArrayList al = new ArrayList();
                al.Add(":ABOR\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                if (backgroundWorker1.IsBusy)
                    backgroundWorker1.CancelAsync();
            }
            else
            {
                m_sgIf.PowerOff();
                if (backgroundWorker1.IsBusy)
                    backgroundWorker1.CancelAsync();
                timer1.Stop();
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (m_sgIf.GetMyName() == "NSG5500")
            {
                while (true)
                {
                    System.Threading.Thread.Sleep(1000);
                    string text = m_sgIf.Query(":SYST:STAT?\r");
                    string[] strs = text.Split(',');
                    int currentCount = Convert.ToInt32( strs[4]);
                    if( currentCount >= iTotalCount )
                        return;
                    else
                        m_wf.SetProgress(currentCount);

                    if (backgroundWorker1.CancellationPending)
                        return;
                }
            }
            else
            {
                m_sgIf.PowerOn();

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

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
            MessageBox.Show("Done!");
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();

            ArrayList al = new ArrayList();
            if (cbxPS.Text == "12V")
            {
                al.Add(":INST:SEL P1\r");
                m_sgIf.SetAnywave(al);

                m_sgIf.Query(":INST:LOAD?\r");

                al.Clear();
                al.Add(":PULS:TRAN 1E-06\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                al.Clear();
                al.Add(":OUTP:IMP 10\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                al.Clear();
                al.Add( ":PULS:WIDT 0.002\r");
                al.Add( ":PULS:COUP NPAR\r");
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":OUTP:OFFS:OFFM TIME\r" );
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                al.Clear();
                al.Add(":OUPT:OFFS:OFFT 0.200\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                al.Clear();
                al.Add( ":OUTP:OFFS ON\r" );
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":VOLT:MODE FIX\r" );
                al.Add( ":VOLT 100\r" );
                m_sgIf.SetAnywave( al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":TRIG:TIME:MOD FIX\r" );
                al.Add( ":TRIG:TIM:INT 0.5\r" );
                al.Add( ":OUTP:RI OFF\r" );
                al.Add( ":TRIG:COUN 5000\r" );
                m_sgIf.SetAnywave( al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":INIT\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();
            }
            else if (cbxPS.Text == "24V")
            {
                al.Add(":INST:SEL SA1\r");
                m_sgIf.SetAnywave(al);

                m_sgIf.Query(":INST:LOAD?\r");

                al.Clear();
                al.Add( ":PULS:TRAN 3E-6\r");
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":OUTP:IMP 50\r");
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":PULS:WIDT 0.001\r");
                al.Add( ":PULS:COUP NPAR\r" );
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":OUTP:OFFS:OFFM TIME\r");
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":OUTP:OFFS:OFFT 0.2\r");
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":OUTP:OFFS ON\r");
                m_sgIf.SetAnywave(al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":VOLT:MOD FIX\r");
                al.Add( ":VOLT 600\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();

                al.Clear();
                al.Add(":TRIG:TIM:MODE FIX\r");
                al.Add(":TRIG:TIM:INT 1\r");
                al.Add(":OUTP:RI OFF\r");
                al.Add(":TRIG:COUN 500\r");
                m_sgIf.SetAnywave( al );
                QuerySystemErr();

                al.Clear();
                al.Add( ":INIT\r");
                m_sgIf.SetAnywave(al);
                QuerySystemErr();
            }

            backgroundWorker1.RunWorkerAsync();
        }

        private void QuerySystemErr()
        {
            string text = m_sgIf.Query(":SYST:ERR?\r");
            if (!text.StartsWith("0"))
            {
                //MessageBox.Show(text);
            }
        }
    }
}