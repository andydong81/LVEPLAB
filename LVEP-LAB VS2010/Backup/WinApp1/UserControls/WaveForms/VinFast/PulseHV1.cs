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
    public partial class VinFastPulseHV1 : UserControl
    {
        SgIf m_sgIf;
        double dUA = 0;
        double dUs = 0;
        int iTestTimes = 1;
        double dT = 5;
        double dTd = 50;
        double dAttn = 100;
        int viAWG = 0;
        string m_strAWGAddr = "TCPIP0::127.0.0.1::inst0::INSTR";
        double dSampleRate = 2.5E+9;

        public VinFastPulseHV1(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ns)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;

            dAttn = Convert.ToDouble(nudAttn.Value);
            dUA = Convert.ToDouble(nudUA.Value) * dAttn / 100.0;
            dUs = Convert.ToDouble(nudUs.Value) * dAttn / 100.0;
            dT = Convert.ToDouble(nudT.Value);
            dTd = Convert.ToDouble(nudTd.Value);

            InitStblTr();
        }

        private void InitStblTr()
        {
            stblTr = new SimpleTable(2);
            stblTr.AddRow(0, 0.33);
            stblTr.AddRow(0.4, 0.66);
            stblTr.AddRow(0.8, 1);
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

        double dAlpha = 1.0;
        SimpleTable stblTr = null;

        public SimpleTable GetWaveData( int len)
        {
            if( stblTr == null || stblTr.RowCount <= 0 )
            {
                return new SimpleTable(2);
            }

            dAlpha = Math.Log(0.1 / 0.9, Math.E) / Convert.ToDouble(nudTd.Value);
            SimpleTable stblWave = new SimpleTable(2);
            double timeInterval = 1.0 / dSampleRate * 1E+9;
            for (int i = 0; i < stblTr.RowCount; i++)
            {
                stblWave.AddRow(Convert.ToDouble(stblTr.GetValue(i, 0)), Convert.ToDouble(stblTr.GetValue(i, 1)));
            }
            double time = timeInterval * stblTr.RowCount;
            double level = Convert.ToDouble( stblTr.GetValue( stblTr.RowCount-1, 1));

            for (int i = 1; i <= len - stblTr.RowCount; i++)
            {
                double value = level * Math.Exp(dAlpha * timeInterval * i);
                stblWave.AddRow(time, value );
                time += timeInterval;
            }

            /*stblWave.Clear();
            time = 0;
            for (int i = 0; i < len / 2; i++)
            {
                stblWave.AddRow(time, 1.0);
                time += timeInterval;
            }
            for (int i = 0; i < len / 2; i++)
            {
                stblWave.AddRow(time, 0.0);
                time += timeInterval;
            }*/

            return stblWave;
        }

        public SimpleTable GetWaveData() // valid range: 20ms - 1500ms
        {
            dUs = Convert.ToDouble(nudUs.Value) * dAttn;
            dUA = Convert.ToDouble(nudUA.Value) * dAttn;
            dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;

            SimpleTable stblWave = GetWaveData( iWaveLen);
            for (int i = 0; i < stblWave.RowCount; i++)
            {
                double level = Convert.ToDouble(stblWave.GetValue(i, 1));
                level = dAttn * (dUA + dUs * level);
                stblWave.SetValue(i, 1, level);
            }

            return stblWave;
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

            xe2 = xmlDoc.CreateElement("US");
            xe2.InnerText = nudUs.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T");
            xe2.InnerText = nudT.Value.ToString();
            xe1.AppendChild(xe2);

            for (int i = 0; i < stblTr.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("Tr");
                xe2.InnerText = Convert.ToString(stblTr.GetValue(i, 0)) + "," + Convert.ToString(stblTr.GetValue(i, 1));
                xe1.AppendChild(xe2);
            }

            xe2 = xmlDoc.CreateElement("Td");
            xe2.InnerText = nudTd.Value.ToString();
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
            stblTr.Clear();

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
                    nudUs.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "T")
                {
                    nudT.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "Td")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "Tr")
                {
                    try
                    {
                        string[] strs = xe_1.InnerText.Split(',');
                        stblTr.AddRow(Convert.ToDouble(strs[0]), Convert.ToDouble(strs[1]));
                    }
                    catch
                    {
                    }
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
            return Convert.ToDouble(nudT.Value) * Convert.ToDouble(nudTimes.Value);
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

            AWG.InitAWG(viAWG, true);
            AWG.SetSampleRate(viAWG, dSampleRate);

            SimpleTable stblWave = GetWaveData(iWaveLen);
            ArrayList alData = new ArrayList();
            for (int i = 0; i < stblWave.RowCount; i++)
            {
                alData.Add(Math.Round(Convert.ToDouble(stblWave.GetValue(i, 1)), 4));
            }
            AWG.Download(viAWG, alData, 1, 100);

            double dTmp = (double)alData[alData.Count - 1];
            alData = new ArrayList();
            for (int i = 0; i < iWaveLen; i++)
            {
                alData.Add(dTmp);
            }
            AWG.Download(viAWG, alData, 2, 100);

            StartAWG();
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
            double dPreInterval = Convert.ToInt32(Convert.ToDouble(nudT.Value) / 2);

            System.Threading.Thread.Sleep(Convert.ToInt32(dPreInterval * 1000));
            AWG.Write(viAWG, "AWGControl:RUN");

            int iTotalTime = Convert.ToInt32(Convert.ToDouble(nudT.Value) * Convert.ToDouble(nudTimes.Value) - dPreInterval) * 10;
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
                if (i % 10 == 0)
                    backgroundWorker1.ReportProgress(i / 10);

                if (backgroundWorker1.CancellationPending)
                    return;
            }
        }

        long iTotalPoints = 0;
        int iWaveLen = 100000;
        int iWave2RepeatNum = 0;
        private void StartAWG()
        {
            int iWave2Segs = 1;
            iTotalPoints = Convert.ToInt64(dSampleRate * Convert.ToDouble(nudT.Value));
            iWave2RepeatNum = Convert.ToInt32( iTotalPoints / Convert.ToInt64(iWaveLen)) / iWave2Segs;
            //iWave2RepeatNum = 1000;

#if true
            AWG.Write(viAWG, "SEQuence:CHANnel1:LENGth " + (1+iWave2Segs));
            AWG.Write(viAWG, "SEQuence:CHANnel2:LENGth " + (1 + iWave2Segs));

            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent1:WAVeform \"wave1\"");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent1:WAVeform \"wave1\"");
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM1:REP 0");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM1:REP 0");
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM1:GOTO 2");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM1:GOTO 2");

            /*AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent2:WAVeform \"wave2\"");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent2:WAVeform \"wave2\"");
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM2:REP " + iWave2RepeatNum );
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM2:REP " + iWave2RepeatNum);
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM2:GOTO 1");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM2:GOTO 1");*/

            for (int i = 0; i < iWave2Segs; i++)
            {
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent" + (i + 2) + ":WAVeform \"wave2\"");
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent" + (i + 2) + ":WAVeform \"wave2\"");
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + (i+2) + ":REP " + (iWave2RepeatNum -1));
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + (i + 2) + ":REP " + (iWave2RepeatNum -1 ));
                if (i < iWave2Segs - 1)
                {
                    AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + (i + 2) + ":GOTO " + (i+3));
                    AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + (i + 2) + ":GOTO " + (i+3));
                }
                else
                {
                    AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + (i + 2) + ":GOTO 1");
                    AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + (i + 2) + ":GOTO 1");
                }
            }

#else
            int num = 10;

            AWG.Write(viAWG, "SEQuence:CHANnel1:LENGth " + (num+1) );
            AWG.Write(viAWG, "SEQuence:CHANnel2:LENGth " + (num+1) );

            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent1:WAVeform \"wave1\"");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent1:WAVeform \"wave1\"");
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM1:REP 1");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM1:REP 1");
            AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM1:GOTO 2");
            AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM1:GOTO 2");

            for (int i = 0; i < num; i++)
            {
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEMent" + (i + 2) + ":WAVeform \"wave2\"");
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEMent" + (i + 2) + ":WAVeform \"wave2\"");
                AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + (i + 2) + ":REP " + iWave2RepeatNum);
                AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + (i + 2) + ":REP " + iWave2RepeatNum);
                if (i < num - 1)
                {
                    AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + (i + 2) + ":GOTO " + (i + 3));
                    AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + (i + 2) + ":GOTO " + (i + 3));
                }
                else
                {
                    AWG.Write(viAWG, "SEQuence:CHANnel1:ELEM" + (i + 2) + ":GOTO 1");
                    AWG.Write(viAWG, "SEQuence:CHANnel2:ELEM" + (i + 2) + ":GOTO 1");
                }
            }
#endif

            AWG.Write(viAWG, "SOURce1:AMPlitudeScale " + nudAttn.Value.ToString());
            AWG.Write(viAWG, "SOURce2:AMPlitudeScale " + nudAttn.Value.ToString());
            AWG.Write(viAWG, "AWGControl:UPDATEdata");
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
            dT = Convert.ToDouble(nudT.Value);
            DrawWave();
        }

        private void nudUs_ValueChanged(object sender, EventArgs e)
        {
            dUs = Convert.ToDouble(nudUs.Value);
            DrawWave();
        }

        private void nudTd_ValueChanged(object sender, EventArgs e)
        {
            dTd = Convert.ToDouble(nudTd.Value);
            DrawWave();
        }

        private void btnTr_Click(object sender, EventArgs e)
        {
            VinsFast_PulseHV1_RiseData vf = new VinsFast_PulseHV1_RiseData(stblTr);
            if (vf.ShowDialog() == DialogResult.OK)
            {
                stblTr = vf.GetRiseData();
                DrawWave();
            }
        }

        private void btnOutput_Click(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }
    }
}