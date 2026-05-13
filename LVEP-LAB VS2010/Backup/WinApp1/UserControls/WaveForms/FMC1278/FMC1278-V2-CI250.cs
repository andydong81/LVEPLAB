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
    public partial class FMC1278_V2_CI250 : UserControl
    {
        SgIf m_sgIf = null;

        private double[] dVoltages = new double[10];
        private double[] dVoltages_Other = new double[10] { 5, 3.65, 2.67, 1.95, 1.42, 1.04, 0.76, 0.55, 0.41, 0.30};
        private double[] dVoltages_AS = new double[10] { 0.5, 0.365, 0.267, 0.195, 0.142, 0.104, 0.076, 0.055, 0.041, 0.030 };

        private double dT = 0.000010;  // 10us

        private double[] dDelays_1 = new double[20] { 0.1, 0.5, 0.2, 0.7, 0.5, 0.4, 0.3, 0.4, 0.6, 0.6,
                                                      0.2, 0.3, 0.6, 0.5, 0.3, 0.1, 0.1, 0.3, 0.4, 0.2 };
        private double[] dDelays_2 = new double[20] { 0.2, 1.0, 0.4, 1.4, 1.0, 0.8, 0.6, 0.8, 1.2, 1.2,
                                                      0.4, 0.6, 1.2, 1.0, 0.6, 0.2, 0.2, 0.6, 0.8, 0.4};
        private double[] dDelays_3 = new double[20] { 0.5, 2.5, 1.0, 3.5, 2.5, 2.0, 1.5, 2.0, 3.0, 3.0,
                                                      1.0, 1.5, 3.0, 2.5, 1.5, 0.5, 0.5, 1.5, 2.0, 1.0};
        private double[] dDelays_4 = new double[20] { 1, 5, 2, 7, 5, 4, 3, 4, 6, 6,
                                                      2, 3, 6, 5, 3, 1, 1, 3, 4, 2 };
        private double[] dDelays = new double[20];

        private double[] dPosVoltages = new double[]{ 5, 5, 5, 5, 5, 5, 5, 5, 5, 5};
        private double[] dNegVoltages = new double[]{ 5, 5, 5, 5, 5, 5, 5, 5, 5, 5};


        public FMC1278_V2_CI250( string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            SetCI250TestLevel(testLevel);
            //DrawWave();
        }

        public void SetCI250TestLevel(string testLevel)
        {
            if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence1)
                SetCI250TestLevel(dDelays_1, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence2)
                SetCI250TestLevel(dDelays_2, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence3)
                SetCI250TestLevel(dDelays_3, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryAS_Sequence4)
                SetCI250TestLevel(dDelays_4, dVoltages_AS);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence1)
                SetCI250TestLevel(dDelays_1, dVoltages_Other);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence2)
                SetCI250TestLevel(dDelays_2, dVoltages_Other);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence3)
                SetCI250TestLevel(dDelays_3, dVoltages_Other);
            else if (testLevel == Const.FMC1278.CI250.strCategoryOther_Sequence4)
                SetCI250TestLevel(dDelays_4, dVoltages_Other);
        }

        public void SetCI250TestLevel( double[] _dDelays, double[] _dVoltages )
        {
            for (int i = 0; i < _dDelays.Length; i++)
            {
                dDelays[i] = _dDelays[i];
            }
            for (int i = 0; i < _dVoltages.Length; i++)
            {
                dVoltages[i] = _dVoltages[i];
            }
            for (int i = 0; i < dDelays.Length; i++)
            {
                dDelays[i] /= 1000.0;
            }
            DrawWave();
        }

        private double GetPeriod()
        {
            double dTotalTime = dT * dVoltages.Length * dDelays.Length;
            for (int i = 0; i < dDelays.Length; i++)
            {
                dTotalTime += dDelays[i];
            }
            return dTotalTime;
        }

        int iSamplesPerSine = 50;
        private SimpleTable GetSineWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            int iPoints = 0;
            for (int j = 0; j < dVoltages.Length; j++)
            {
                double dV = dVoltages[j] * dPosVoltages[j] / 5.0;
                double dVNeg = dVoltages[j] * dNegVoltages[j] / 5.0;

                for (int k = 0; k < iSamplesPerSine; k++)
                {
                    double dLevel = 0.0;
                    if( k < iSamplesPerSine / 2 )
                        dLevel = dV * Math.Sin(2 * Math.PI * k / iSamplesPerSine);
                    else
                        dLevel = dVNeg * Math.Sin(2 * Math.PI * k / iSamplesPerSine);

                    stbl.AddRow(iPoints, dLevel);
                    iPoints++;
                }
            }

            return stbl;
        }

        private SimpleTable GetIntervalWave(double dTime)
        {
            double dSampleInterval = dT / iSamplesPerSine;
            int iNum = Convert.ToInt32(dTime / dSampleInterval);
            SimpleTable stbl = new SimpleTable(2);
            int iPoints = 0;

            for (int i = 0; i < iNum; i++)
            {
                stbl.AddRow(iPoints, 0);
                iPoints++;
            }
            return stbl;
        }


        public SimpleTable GetWaveData()
        {
            SimpleTable stbl = new SimpleTable(2);
            SimpleTable stbl_1 = GetSineWave();
            SimpleTable stbl_2 = new SimpleTable( 2 );
            for (int i = 0; i < dDelays.Length; i++)
            {
                for (int j = 0; j < stbl_1.RowCount; j++)
                {
                    stbl.AddRow(stbl_1.GetValue(j, 0), stbl_1.GetValue(j, 1));
                }
                stbl_2 = GetIntervalWave(dDelays[i]);
                for (int j = 0; j < stbl_2.RowCount; j++)
                {
                    stbl.AddRow(stbl_2.GetValue(j, 0), stbl_2.GetValue(j, 1));
                }
            }

            double dSampleRate = dT / iSamplesPerSine;
            for (int i = 0; i < stbl.RowCount; i++)
            {
                stbl.SetValue(i, 0, dSampleRate * i);
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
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

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("PV_DATA");
            string[] strs = new string[dPosVoltages.Length];
            for( int i = 0; i < strs.Length; i ++ )
            {
                strs[i] = dPosVoltages[i].ToString();
            }
            xe2.InnerText = String.Join( ",", strs );
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("NV_DATA");
            for( int i = 0; i < strs.Length; i ++ )
            {
                strs[i] = dNegVoltages[i].ToString();
            }
            xe2.InnerText = String.Join( ",", strs );
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudTime.Value = Convert.ToInt32(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "PV_DATA")
                {
                    string[] strs = xe_1.InnerText.Split( ',' );
                    for( int m = 0; m < strs.Length; m ++ )
                    {
                        dPosVoltages[m] = Convert.ToDouble( strs[m] );
                    }
                    continue;
                }

                if (xe_1.Name == "NV_DATA")
                {
                    string[] strs = xe_1.InnerText.Split( ',' );
                    for( int m = 0; m < strs.Length; m ++ )
                    {
                        dNegVoltages[m] = Convert.ToDouble( strs[m] );
                    }
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            return Convert.ToDouble(nudTime.Value);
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

            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;

            SimpleTable stbl_1 = GetSineWave();
            ArrayList alData_Sine = new ArrayList();
            for( int i = 0; i < stbl_1.RowCount; i ++ )
            {
                double dLevel = dAttn * Convert.ToDouble( stbl_1.GetValue( i, 1 ));
                alData_Sine.Add( dLevel );
            }

            alWaveNames.Add( "mysine" );
            alWaveData.Add(alData_Sine);

            SimpleTable stbl_2 = GetIntervalWave(GetIntervalTime());
            ArrayList alData_interval = new ArrayList();
            for (int i = 0; i < stbl_2.RowCount; i++)
            {
                double dLevel = dAttn * Convert.ToDouble(stbl_2.GetValue(i, 1));
                alData_interval.Add(dLevel);
            }

            alWaveNames.Add("myint");
            alWaveData.Add(alData_interval);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();
            for (int i = 0; i < dDelays.Length; i++)
            {
                alPlayWaveNames.Add("mysine");
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("myint");
                int iNum = Convert.ToInt32(dDelays[i] / GetIntervalTime());
                alPlayWaveRepeatTimes.Add(iNum);
                alPlayWaveMarkPoints.Add(10);
            }

            double dSampleRate = 1.0 / dT * iSamplesPerSine;
            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = 2.0 * dVoltages[0] * dAttn;
            m_sgIf.SetACPower( dVpp, "VPP");

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private double GetIntervalTime()
        {
            return dDelays[0];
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
                System.Threading.Thread.Sleep(10);
                if( i % 10 == 0 )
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

        private void cbxFrequencyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                double dFreq = Convert.ToDouble(cbxFrequencyList.Text) * 1000.0;
                dT = 1.0 / dFreq;

                DrawWave();
            }
            catch
            {
            }
        }

        private void nudPositiveVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudNegtiveVoltage_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void btnVoltageConfig_Click(object sender, EventArgs e)
        {
            CI250_Correction ci250Correction = new CI250_Correction( dPosVoltages, dNegVoltages );
            if( ci250Correction.ShowDialog() == DialogResult.OK )
            {
                dPosVoltages = ci250Correction.GetPos();
                dNegVoltages = ci250Correction.GetNeg();
                DrawWave();
            }
        }
    }
}