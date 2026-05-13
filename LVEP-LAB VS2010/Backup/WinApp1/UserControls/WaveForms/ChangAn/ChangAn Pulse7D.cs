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
    public partial class ChangAnPulse7D : UserControl
    {
        SgIf m_sgIf;
        int iPre = 3;
        int iPointsPerTd = 10;
        double dUA = 0;
        int iTestTimes = 0;
        ArrayList al_t1_ms;
        double dWaveTime = 0.1 / 1000.0;
        int iPointsPer_0_1ms = 128;
        double d_t2 = 10;
        double dAttn = 100;
        int viAWG = 0;
        string m_strAWGAddr = "TCPIP0::127.0.0.1::inst0::INSTR";

        public ChangAnPulse7D(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            dAttn = Convert.ToDouble(nudAttn.Value);
            dUA = Convert.ToDouble(nudUA.Value) * dAttn / 100.0;
            d_t2 = Convert.ToDouble(nud_t2.Value);

            al_t1_ms = new ArrayList();
            double dT1 = 0.5;
            double dStep = 0.1;
            while( dT1 < 1.0 )
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }
            dStep = 1.0;
            while (dT1 < 500.0)
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }
            dStep = 10.0;
            while (dT1 <= 2000.0)
            {
                al_t1_ms.Add(dT1);
                dT1 += dStep;
            }

            //DrawWave();
        }

        private void nudUsmin_ValueChanged(object sender, EventArgs e)
        {
            dUA = Convert.ToDouble(nudUA.Value) * Convert.ToDouble(nudAttn.Value) / 100.0;
            DrawWave();
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            dAttn = Convert.ToDouble(nudAttn.Value);
            dUA = Convert.ToDouble(nudUA.Value) * dAttn / 100.0;
            DrawWave();
        }

        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            SimpleTable stbl = new SimpleTable(2);
            double dTime = 0;
            double d_t1 = (double)al_t1_ms[0];
            double dSampleInterval = d_t1 / iPointsPerTd;

            for (int i = 0; i < iPre; i++)  //Pre
            {
                for (int j = 0; j < iPointsPerTd; j++)
                {
                    stbl.AddRow(dTime, dUA);
                    dTime += dSampleInterval;
                }
            }

            for (int i = 0; i < 4; i++)
            {
                d_t1 = (double)al_t1_ms[i];
                int i_t1 = Convert.ToInt32(d_t1 / dSampleInterval);
                for (int j = 0; j < i_t1; j++)
                {
                    stbl.AddRow(dTime, 0);
                    dTime += dSampleInterval;
                }
                int i_t2 = Convert.ToInt32(100 / dSampleInterval);
                for (int j = 0; j < i_t2; j++)
                {
                    stbl.AddRow(dTime, dUA);
                    dTime += dSampleInterval;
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

            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T2");
            xe2.InnerText = nud_t2.Value.ToString();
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

                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "T2")
                {
                    nud_t2.Value = Convert.ToDecimal(xe_1.InnerText);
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

            }
        }

        public double GetTotalTime()
        {
            double dTotalTime = 3;
            for (int i = 0; i < al_t1_ms.Count; i++)
            {
                dTotalTime += (double)al_t1_ms[i] / 1000.0;
                dTotalTime += Convert.ToDouble(nud_t2.Value);
            }
            return dTotalTime;
        }

        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf)
        {
            m_sgIf = sg;
            m_wf = wf;

            viAWG = AWG.LoadAWG(viAWG, m_strAWGAddr);
            if ( viAWG <= 0)
            {
                MessageBox.Show("AWG2500 not online!");
                return false;
            }

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            AWG.StopAWG(viAWG);

            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            AWG.InitAWG(viAWG, true);

            double dSampleTime = dWaveTime / iPointsPer_0_1ms;
            double dSampleFreq = 1.0 / dSampleTime;
            AWG.SetSampleRate(viAWG, dSampleFreq);

            ArrayList alData = new ArrayList();
            for (int i = 0; i < iPointsPer_0_1ms; i++)
            {
                alData.Add(1.0);
            }
            AWG.Download(viAWG, alData, 1, 100);

            alData = new ArrayList();
            for (int i = 0; i < iPointsPer_0_1ms; i++)
            {
                alData.Add(0.0);
            }
            AWG.Download(viAWG, alData, 2, 100);

            StartAWG( );
        }

        private void StartAWG( )
        {
            ArrayList al_t1 = new ArrayList();
            double d_t1 = 0.5 / 1000.0;
            double dStep = 0.0001;

            while (d_t1 < 0.001)
            {
                al_t1.Add(d_t1);
                d_t1 += dStep;
            }
            dStep = 0.001;
            while (d_t1 < 0.5)
            {
                al_t1.Add(d_t1);
                d_t1 += dStep;
            }
            dStep = 0.01;
            while (d_t1 < 2)
            {
                al_t1.Add(d_t1);
                d_t1 += dStep;
            }
            al_t1.Add(2.0);

            AWG.Write(viAWG, "SEQuence:CHANnel1:LENGth " + (al_t1.Count * 2 + 1));
            AWG.Write(viAWG, "SEQuence:CHANnel2:LENGth " + (al_t1.Count * 2 + 1));

            double dTimePre = 60;
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent1:WAVeform \"wave1\"");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent1:WAVeform \"wave1\"");
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM1:REP 60000");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM1:REP 60000");  //60秒
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM1:GOTO 2");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM1:GOTO 2");

            int it2RepeateTimes = Convert.ToInt32(d_t2 / dWaveTime);
            int iElement = 2;
            double dTotalTime = 0;
            for (int i = 0; i < al_t1.Count; i++)
            {
                d_t1 = (double)al_t1[i];
                int it1RepeateTimes = Convert.ToInt32(d_t1 / dWaveTime);
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent" + iElement + ":WAVeform \"wave2\"");
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent" + iElement + ":WAVeform \"wave2\"");
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + iElement + ":REP " + it1RepeateTimes);
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + iElement + ":REP " + it1RepeateTimes);
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + iElement + ":GOTO " + (iElement + 1));
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + iElement + ":GOTO " + (iElement + 1));
                iElement++;
                dTotalTime += d_t1;

                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent" + iElement + ":WAVeform \"wave1\"");
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent" + iElement + ":WAVeform \"wave1\"");
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + iElement + ":REP " + it2RepeateTimes);
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + iElement + ":REP " + it2RepeateTimes);
                if (i == (al_t1.Count - 1))
                {
                    AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + iElement + ":GOTO 1");
                    AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + iElement + ":GOTO 1");
                }
                else
                {
                    AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + iElement + ":GOTO " + (iElement + 1));
                    AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + iElement + ":GOTO " + (iElement + 1));
                }
                iElement++;
                dTotalTime += d_t2;
            }

            AWG.Write(viAWG, "AWGControl:UPDATEdata");
            AWG.Write(viAWG, "SOURce1:AMPlitudeScale " + dAttn.ToString());
            AWG.Write(viAWG, "AWGControl:RUN");

            dTotalTime *= Convert.ToDouble(nudTimes.Value);
            dTotalTime += dTimePre;
            
            int iTotalTime = Convert.ToInt32(dTotalTime ) * 10;
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if( i % 10 == 0 )
                    backgroundWorker1.ReportProgress(i / 10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            AWG.StopAWG(viAWG);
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

        private void nudTimes_ValueChanged(object sender, EventArgs e)
        {
            iTestTimes = Convert.ToInt32(nudTimes.Value);
        }

        private void nudt2_ValueChanged(object sender, EventArgs e)
        {
            d_t2 = Convert.ToDouble(nud_t2.Value);
            DrawWave();
        }
    }
}