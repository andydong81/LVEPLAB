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
    public partial class GMW3172_DiscreteThresholdVoltage : UserControl
    {
        SgIf m_sgIf;
        int iSinePeriod = 5;  //second
        double dUStep = 0.25;
        double dUSine = 0.125;
        double dSineFreq = 50;
        double dSampleRate;
        int iSamplePointsPerSine = 100;

        public GMW3172_DiscreteThresholdVoltage(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        public void DrawWave()
        {
            double dFreq = 1;
            double dTStep = 1 / dFreq / 100;
            int iSineNum = 10;
            double dU = 1;

            double[] dOffSet = new double[] { 0, 2, 4, 2, 0 };
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            for (int i = 0; i < dOffSet.Length; i++)
            {
                for (int j = 0; j < iSineNum; j++)
                {
                    double dT = 0;
                    while (dT <= 1)
                    {
                        stbl.AddRow(dTime, dU * Math.Sin(2 * Math.PI * dFreq * dT) + dOffSet[i]);
                        dT += dTStep;
                        dTime += dTStep;
                    }
                }
            }

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.ClearXLables();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("UMIN");
            xe2.InnerText = nudUmin.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UMAX");
            xe2.InnerText = nudUmax.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UIHRISE");
            xe2.InnerText = nudUih_rise.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UILFALL");
            xe2.InnerText = nudUil_fall.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "UMIN")
                {
                    nudUmin.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UMAX")
                {
                    nudUmax.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UIHRISE")
                {
                    nudUih_rise.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UILFALL")
                {
                    nudUil_fall.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
            }
        }

        public double GetTotalTime()  //s
        {
            double dT = 0;
            int num = Convert.ToInt32( Convert.ToDouble(nudUmin.Value) / dUStep );
            for( int i = 0; i <= 2 *num; i ++ )
            {
                dT += iSinePeriod;
            }

            num = Convert.ToInt32( Convert.ToDouble(nudUmax.Value) / dUStep );
            for( int i = 0; i < 2 *num; i ++ )
            {
                dT += iSinePeriod;
            }

            dT += iSinePeriod;

            return dT;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (!m_sgIf.SupportARBSequence())
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("不支持任意波形的序列化");
                else
                    MessageBox.Show("Sequence not supported");
                return false;
            }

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
            double dAttn = GetAttn();
            dUStep = 0.25 * dAttn;
            dUSine = 0.125 * dAttn;
            dSampleRate = dSineFreq * iSamplePointsPerSine;

            double dUmin = Convert.ToDouble( nudUmin.Value ) * dAttn;
            double dUmax = Convert.ToDouble( nudUmax.Value ) * dAttn;
            double dEnd = Convert.ToDouble( nudUih_rise.Value + nudUil_fall.Value) / 2 * dAttn;
            ArrayList alUSine = new ArrayList();
            double dU = 0;
            while( dU <= dUmin )
            {
                alUSine.Add( dU );
                dU += dUStep;
            }
            dU = dUmin - dUStep;
            while( dU >= 0 )
            {
                alUSine.Add( dU );
                dU -= dUStep;
            }
            dU = dUStep;
            while( dU <= dUmax )
            {
                alUSine.Add( dU );
                dU += dUStep;
            }
            dU = dUmax - dUStep;
            while( dU >= 0 )
            {
                alUSine.Add( dU );
                dU -= dUStep;
            }
            alUSine.Add( dEnd );

            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();
            for( int i = 0; i < alUSine.Count; i ++ )
            {
                ArrayList al = new ArrayList();
                dU = (double)alUSine[i];
                for( int j = 0; j < iSamplePointsPerSine; j ++ )
                {
                    al.Add( dU + dUSine * Math.Sin( 2 * Math.PI / iSamplePointsPerSine * j ));
                }
                alWaveData.Add( al );
                alWaveNames.Add( "a" + i );
            }

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            for( int i = 0; i < alWaveNames.Count; i ++ )
            {
                alPlayWaveNames.Add( (string)alWaveNames[i] );
                alPlayWaveRepeatTimes.Add( iSinePeriod * Convert.ToInt32(dSineFreq ));
                alPlayWaveMarkPoints.Add( 10 );
            }

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = (Convert.ToDouble(nudUmax.Value) + dUStep) * GetAttn();
            m_sgIf.SetACPower(dVpp, "VPP");
            m_sgIf.PowerOn();

            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32(dTotalTime * 10);
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if( i % 10 == 0 )
                    backgroundWorker1.ReportProgress(i/10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private ArrayList GetData(double dUStart, double dUEnd)
        {
            ArrayList al = new ArrayList();
            double dU = dUStart;
            double dSampleInterval = 1 / dSampleRate;
            while (true)
            {
                double dT = 0;
                while (dT < iSinePeriod)
                {
                    double val = dU + dUSine * Math.Sin(2 * Math.PI * dSineFreq * dT);
                    al.Add(val);
                    dT += dSampleInterval;
                }

                if (dUStart <= dUEnd)
                {
                    dU += dUStep;
                    if (dU > dUEnd)
                        break;
                }
                else
                {
                    dU -= dUStep;
                    if (dU < dUEnd)
                        break;
                }
            }

            return al;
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