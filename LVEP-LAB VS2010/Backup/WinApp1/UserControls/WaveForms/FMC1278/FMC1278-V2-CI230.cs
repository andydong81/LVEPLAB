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
    public partial class FMC1278_V2_CI230 : UserControl
    {
        SgIf m_sgIf = null;
        double dSampleInterval = 0.0001; //Second
        double dSampleRate = 10000; // Hz

        double dAttn;
        double dU1, dU2, dU3;
        double dUa, dUb;
        double dVpp;

        double dTpre, dT1, dT2, dT3, dT4, dT5, dT6, dTafter;
        double dFreq;

        Form progressForm1;
        ProgressBar bar1;

        public FMC1278_V2_CI230( string testLevel )
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            waveChart2.SetYAxisTitle("U(V)");
            waveChart2.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;

            //DrawWave();
        }

        public void DrawWave()
        {
            DrawWave_1();
            DrawWave_2();
        }

        private void CalcParms_1()
        {
            dAttn = Convert.ToDouble(nudAttn.Value) / 100;
            dU1 = Convert.ToDouble(nudU1.Value) * dAttn;
            dU2 = Convert.ToDouble(nudU2.Value) * dAttn;
            dU3 = Convert.ToDouble(nudU3.Value) / 2.0 * dAttn;
            dUa = Convert.ToDouble(nudUa.Value) * dAttn;
            dUb = Convert.ToDouble(nudUb.Value) * dAttn;
            dVpp = dUb;

            dTpre = Convert.ToDouble(nudTpre.Value);
            dT1 = Convert.ToDouble(nudT1.Value) / 1000.0;
            dT2 = Convert.ToDouble(nudT2.Value) / 1000.0;
            dT3 = Convert.ToDouble(nudT3.Value) / 1000.0;
            dT4 = Convert.ToDouble(nudT4.Value) / 1000.0;
            dT5 = Convert.ToDouble(nudT5.Value);
            dT6 = Convert.ToDouble(nudT6.Value) / 1000.0;
            dTafter = Convert.ToDouble(nudTafter.Value) / 1000.0;

            dFreq = Convert.ToDouble(nudU3Freq.Value);
        }

        private void CalcParms_2()
        {
            dAttn = Convert.ToDouble(nudAttn_2.Value) / 100;
            dU1 = Convert.ToDouble(nudU1_2.Value) * dAttn;
            dU2 = Convert.ToDouble(nudU2_2.Value) * dAttn;
            dU3 = Convert.ToDouble(nudU3_2.Value) / 2.0 * dAttn;
            dUa = Convert.ToDouble(nudUa_2.Value) * dAttn;
            dUb = Convert.ToDouble(nudUb_2.Value) * dAttn;
            dVpp = dUb - dU1;

            dTpre = Convert.ToDouble(nudTpre_2.Value);
            dT1 = Convert.ToDouble(nudT1_2.Value) / 1000.0;
            dT2 = Convert.ToDouble(nudT2_2.Value) / 1000.0;
            dT3 = Convert.ToDouble(nudT3_2.Value) / 1000.0;
            dT4 = Convert.ToDouble(nudT4_2.Value) / 1000.0;
            dT5 = Convert.ToDouble(nudT5_2.Value);
            dT6 = Convert.ToDouble(nudT6_2.Value) / 1000.0;
            dTafter = Convert.ToDouble(nudTafter_2.Value) / 1000.0;

            dFreq = Convert.ToDouble(nudU3Freq_2.Value);
        }

        private void DrawWave_1()
        {
            CalcParms_1();

            SimpleTable stbl = new SimpleTable(2);
            double dTpre_1 = 0.1;
            stbl.AddRow(0.0, 0.0);
            stbl.AddRow(dTpre_1, 0.0);
            stbl.AddRow(dTpre_1, dUb);
            stbl.AddRow(dTpre_1 + dT1, dUb);
            stbl.AddRow(dTpre_1 + dT1 + dT2, dU1);
            stbl.AddRow(dTpre_1 + dT1 + dT2 + dT3, dU1);
            stbl.AddRow(dTpre_1 + dT1 + dT2 + dT3 + dT4, dU2);
            double dT = dTpre_1 + dT1 + dT2 + dT3 + dT4;
            double dTInterval = 0.001;
            int iPoints = Convert.ToInt32(dT5 / dTInterval);
            double _dT = 0;
            for (int i = 0; i < iPoints; i++)
            {
                double dVal = dU3 * Math.Sin(2.0 * Math.PI * dFreq * _dT) + dU2;
                stbl.AddRow(_dT + dT, dVal);
                _dT += dTInterval;
            }
            stbl.AddRow(dTpre_1 + dT1 + dT2 + dT3 + dT4 + dT5, dU2);
            stbl.AddRow(dTpre_1 + dT1 + dT2 + dT3 + dT4 + dT5 + dT6, dUa);
            stbl.AddRow(dTpre_1 + dT1 + dT2 + dT3 + dT4 + dT5 + dT6 + dTafter, dUa);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        private void DrawWave_2()
        {
            CalcParms_2();

            SimpleTable stbl = new SimpleTable(2);
            double dTPre_1 = 0.1;
            stbl.AddRow(0.0, dUb);
            stbl.AddRow(dTPre_1, dUb);
            stbl.AddRow(dTPre_1 + dT1, dUb);
            stbl.AddRow(dTPre_1 + dT1 + dT2, dU1);
            stbl.AddRow(dTPre_1 + dT1 + dT2 + dT3, dU1);
            stbl.AddRow(dTPre_1 + dT1 + dT2 + dT3 + dT4, dU2);
            double dT = dTPre_1 + dT1 + dT2 + dT3 + dT4;
            double dTInterval = 0.001;
            int iPoints = Convert.ToInt32(dT5 / dTInterval);
            double _dT = 0;
            for (int i = 0; i < iPoints; i++)
            {
                double dVal = dU3 * Math.Sin(2.0 * Math.PI * dFreq * _dT) + dU2;
                stbl.AddRow(_dT + dT, dVal);
                _dT += dTInterval;
            }
            stbl.AddRow(dTPre_1 + dT1 + dT2 + dT3 + dT4 + dT5, dU2);
            stbl.AddRow(dTPre_1 + dT1 + dT2 + dT3 + dT4 + dT5 + dT6, dUa);
            stbl.AddRow(dTPre_1 + dT1 + dT2 + dT3 + dT4 + dT5 + dT6 + dTafter, dUa);

            waveChart2.ClearLine();
            waveChart2.ShowLine(stbl);
            waveChart2.Refresh();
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

            xe2 = xmlDoc.CreateElement("T1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T2");
            xe2.InnerText = nudT2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T3");
            xe2.InnerText = nudT3.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T4");
            xe2.InnerText = nudT4.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T5");
            xe2.InnerText = nudT5.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T6");
            xe2.InnerText = nudT6.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudU1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudU2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U3");
            xe2.InnerText = nudU3.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U3_FREQ");
            xe2.InnerText = nudU3Freq.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUa.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UB");
            xe2.InnerText = nudUb.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TPRE");
            xe2.InnerText = nudTpre.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TAFTER");
            xe2.InnerText = nudTafter.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("SGENABLE");
            xe2.InnerText = cbSGPort.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("SGPORT");
            xe2.InnerText = dudSGPort.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("T1_2");
            xe2.InnerText = nudT1_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T2_2");
            xe2.InnerText = nudT2_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T3_2");
            xe2.InnerText = nudT3_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T4_2");
            xe2.InnerText = nudT4_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T5_2");
            xe2.InnerText = nudT5_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("T6_2");
            xe2.InnerText = nudT6_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U1_2");
            xe2.InnerText = nudU1_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2_2");
            xe2.InnerText = nudU2_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U3_2");
            xe2.InnerText = nudU3_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U3_FREQ_2");
            xe2.InnerText = nudU3Freq_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UA_2");
            xe2.InnerText = nudUa_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UB_2");
            xe2.InnerText = nudUb_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TPRE_2");
            xe2.InnerText = nudTpre_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TAFTER_2");
            xe2.InnerText = nudTafter_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN_2");
            xe2.InnerText = nudAttn_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CYCLES_2");
            xe2.InnerText = nudCycles_2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("SGENABLE_2");
            xe2.InnerText = cbSGPort_2.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("SGPORT_2");
            xe2.InnerText = dudSGPort_2.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                switch (xe_1.Name)
                {
                    case "T1":
                        nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T2":
                        nudT2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T3":
                        nudT3.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T4":
                        nudT4.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T5":
                        nudT5.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T6":
                        nudT6.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U1":
                        nudU1.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U2":
                        nudU2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U3":
                        nudU3.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U3_FREQ":
                        nudU3Freq.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "UA":
                        nudUa.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "UB":
                        nudUb.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "TPRE":
                        nudTpre.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "TAFTER":
                        nudTafter.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "ATTN":
                        nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "CYCLES":
                        nudCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "SGENABLE":
                        cbSGPort.Checked = (xe_1.InnerText == "true") ? true : false;
                        break;
                    case "SGPORT":
                        dudSGPort.Text = xe_1.InnerText;
                        break;

                    case "T1_2":
                        nudT1_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T2_2":
                        nudT2_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T3_2":
                        nudT3_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T4_2":
                        nudT4_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T5_2":
                        nudT5_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "T6_2":
                        nudT6_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U1_2":
                        nudU1_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U2_2":
                        nudU2_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U3_2":
                        nudU3_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "U3_FREQ_2":
                        nudU3Freq_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "UA_2":
                        nudUa_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "UB_2":
                        nudUb_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "TPRE_2":
                        nudTpre_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "TAFTER_2":
                        nudTafter_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "ATTN_2":
                        nudAttn_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "CYCLES_2":
                        nudCycles_2.Value = Convert.ToDecimal(xe_1.InnerText);
                        break;
                    case "SGENABLE_2":
                        cbSGPort_2.Checked = (xe_1.InnerText == "true") ? true : false;
                        break;
                    case "SGPORT_2":
                        dudSGPort_2.Text = xe_1.InnerText;
                        break;

                }
            }
        }
        
        public double GetTotalTime_1()
        {
            double dT = Convert.ToDouble(nudTpre.Value) * 1000.0;
            dT += Convert.ToDouble(nudT1.Value);
            dT += Convert.ToDouble(nudT2.Value);
            dT += Convert.ToDouble(nudT3.Value);
            dT += Convert.ToDouble(nudT4.Value);
            dT += Convert.ToDouble(nudT5.Value) * 1000;
            dT += Convert.ToDouble(nudT6.Value);
            dT += Convert.ToDouble(nudTafter.Value);
            dT *= Convert.ToDouble(nudCycles.Value);

            return (dT / 1000) ;
        }

        public double GetTotalTime_2()
        {
            double dT = Convert.ToDouble(nudTpre_2.Value) * 1000.0;
            dT += Convert.ToDouble(nudT1_2.Value);
            dT += Convert.ToDouble(nudT2_2.Value);
            dT += Convert.ToDouble(nudT3_2.Value);
            dT += Convert.ToDouble(nudT4_2.Value);
            dT += Convert.ToDouble(nudT5_2.Value) * 1000;
            dT += Convert.ToDouble(nudT6_2.Value);
            dT += Convert.ToDouble(nudTafter_2.Value);
            dT *= Convert.ToDouble(nudCycles_2.Value);

            return (dT / 1000);
        }

        public double GetTotalTime()
        {
            double dTotalTime1 = GetTotalTime_1();
            double dTotaltime2 = GetTotalTime_2();
            if (cbSGPort.Checked && cbSGPort_2.Checked)
            {
                return Math.Max(dTotalTime1, dTotaltime2);
            }
            else if (cbSGPort.Checked)
            {
                return dTotalTime1;
            }
            else if (cbSGPort_2.Checked)
            {
                return dTotaltime2;
            }
            else
                return 1;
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

            if (cbSGPort.Checked && cbSGPort_2.Checked && (dudSGPort.Text == dudSGPort_2.Text))
            {
                MessageBox.Show("SG port set conflicks with each other");
                return false;
            }

            //m_sgIf.ClearNonVolatile(1);
            //m_sgIf.ClearNonVolatile(2);

            if (cbSGPort.Checked)
            {
                int iPort = Convert.ToInt32(dudSGPort.Text );
                DownLoadWave_1( iPort );
            }
            if (cbSGPort_2.Checked)
            {
                int iPort = Convert.ToInt32( dudSGPort_2.Text );
                DownLoadWave_2( iPort);
            }

            if( cbSGPort.Checked && cbSGPort_2.Checked )
            {
                m_sgIf.ARBSync();
                PowerOn( 1 );
                PowerOn( 2 );
            }
            else if (cbSGPort.Checked)
            {
                PowerOn(Convert.ToInt32(dudSGPort.Text));
            }
            else if (cbSGPort_2.Checked)
            {
                PowerOn(Convert.ToInt32(dudSGPort_2.Text));
            }

            progressForm1 = new Form();
            progressForm1.Size = new Size(800, 70);
            progressForm1.StartPosition = FormStartPosition.CenterScreen;
            bar1 = new ProgressBar();
            int powerOnTime = 0;
            if (cbSGPort.Checked && cbSGPort_2.Checked)
            {
                powerOnTime = Convert.ToInt32(nudTpre_2.Value);
            }
            else if (cbSGPort.Checked)
            {
                powerOnTime = Convert.ToInt32(nudTpre.Value);
            }
            else if (cbSGPort_2.Checked)
            {
                powerOnTime = Convert.ToInt32(nudTpre_2.Value);
            }

            bar1.Maximum = powerOnTime;
            progressForm1.Text = "Power on ...";
            progressForm1.Controls.Add(bar1);
            bar1.Dock = DockStyle.Fill;
            progressForm1.Show();
            timer1.Start();

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private void DownLoadWave_1(int iPort)
        {
            CalcParms_1();

            DownLoadWave(0, iPort);
        }

        string[] strsTPre = new string[2] { "Tpre_1", "Tpre_2" };
        string[] strsT1 = new string[2] { "T1_1", "T1_2" };
        string[] strsT2 = new string[2] { "T2_1", "T2_2" };
        string[] strsT3 = new string[2] { "T3_1", "T3_2" };
        string[] strsT4 = new string[2] { "T4_1", "T4_2" };
        string[] strsT5 = new string[2] { "T5_1", "T5_2" };
        string[] strsT6 = new string[2] { "T6_1", "T6_2" };
        string[] strsTAfter = new string[2] { "Taft_1", "Taft_2" };

        private void DownLoadWave( int iWaveIDx, int iPort )
        {
            ArrayList alWaveData = new ArrayList();
            ArrayList alWaveNames = new ArrayList();

            double d_1ms = 0.001;
            ArrayList alPre = new ArrayList();
            int iPontsPerMs = Convert.ToInt32( d_1ms / dSampleInterval);
            int iPointsPerS = Convert.ToInt32(1.0 / dSampleInterval);
            for (int i = 0; i < iPointsPerS; i++)
            {
                if (iWaveIDx == 0)
                    alPre.Add(0.0);
                else
                    alPre.Add(dUb);
            }
            alWaveData.Add( alPre );
            alWaveNames.Add( strsTPre[iWaveIDx] );

            ArrayList alT1 = new ArrayList();
            for( int i = 0; i < iPontsPerMs; i ++ )
            {
                alT1.Add(dUb);
            }
            alWaveData.Add( alT1 );
            alWaveNames.Add( strsT1[iWaveIDx] );

            ArrayList alT2 = new ArrayList();
            int iPoints = Convert.ToInt32( dT2 / dSampleInterval);
            for( int i = 0; i < iPoints; i ++ )
            {
                alT2.Add( dUb + (dU1 - dUb ) * i / iPoints );
            }
            alWaveData.Add( alT2 );
            alWaveNames.Add( strsT2[iWaveIDx] );

            ArrayList alT3 = new ArrayList();
            for( int i = 0; i < iPontsPerMs; i ++ )
            {
                alT3.Add( dU1 );
            }
            alWaveData.Add( alT3 );
            alWaveNames.Add( strsT3[iWaveIDx]);

            ArrayList alT4 = new ArrayList();
            iPoints = Convert.ToInt32( dT4 / dSampleInterval );
            for( int i = 0; i < iPoints; i ++ )
            {
                alT4.Add(  dU1 + (dU2 - dU1 ) * i / iPoints );
            }
            alWaveData.Add( alT4 );
            alWaveNames.Add( strsT4[iWaveIDx] );

            ArrayList alT5 = new ArrayList();
            double dTPerSine = 1.0 / dFreq; 
            iPoints = Convert.ToInt32( dTPerSine / dSampleInterval );
            double dT = 0;
            for( int i = 0; i < iPoints; i ++ )
            {
                alT5.Add( dU3 * Math.Sin( 2.0 * Math.PI * dFreq * dT ) + dU2);
                dT += dSampleInterval;
            }
            alWaveData.Add( alT5 );
            alWaveNames.Add( strsT5[iWaveIDx] );

            ArrayList alT6 = new ArrayList();
            iPoints = Convert.ToInt32( dT6 / dSampleInterval );
            for( int i = 0; i < iPoints; i ++ )
            {
                alT6.Add(  dU2 + (dUa - dU2 ) * i / iPoints );
            }
            alWaveData.Add( alT6 );
            alWaveNames.Add( strsT6[iWaveIDx] );

            alWaveData.Add( alPre );
            alWaveNames.Add( strsTAfter[iWaveIDx] );

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            int num = Convert.ToInt32( dTpre / 10 );
            for (int i = 0; i < 10; i++)
            {
                alPlayWaveNames.Add((string)alWaveNames[0]);
                alPlayWaveRepeatTimes.Add( num );
                alPlayWaveMarkPoints.Add(10);
            }
            alPlayWaveNames.Add( (string)alWaveNames[1] );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32( dT1 / d_1ms));
            alPlayWaveMarkPoints.Add( 10 );
            alPlayWaveNames.Add( (string)alWaveNames[2]);
            alPlayWaveRepeatTimes.Add( 1 );
            alPlayWaveMarkPoints.Add( 10 );
            alPlayWaveNames.Add( (string)alWaveNames[3] );
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(dT3 / d_1ms));
            alPlayWaveMarkPoints.Add( 10 );
            alPlayWaveNames.Add( (string)alWaveNames[4] );
            alPlayWaveRepeatTimes.Add( 1 );
            alPlayWaveMarkPoints.Add( 10 );
            alPlayWaveNames.Add( (string)alWaveNames[5]);
            alPlayWaveRepeatTimes.Add( Convert.ToInt32( dT5 * dFreq));
            alPlayWaveMarkPoints.Add( 10 );
            alPlayWaveNames.Add( (string)alWaveNames[6] );
            alPlayWaveRepeatTimes.Add( 1 );
            alPlayWaveMarkPoints.Add( 10 );
            alPlayWaveNames.Add( (string)alWaveNames[7]);
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(dTafter)); 
            alPlayWaveMarkPoints.Add( 10 );

            if (iPort == 1)
            {
                m_sgIf.SetSequence("myseq1", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);
            }
            else if (iPort == 2)
            {
                m_sgIf.SetSequence_Port2( "myseq2", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);
            }
            SetPower(iPort, dVpp);
        }

        private void DownLoadWave_2(int iPort)
        {           
            CalcParms_2();

            DownLoadWave(1, iPort);
        }

        private void SetPower(int iPort, double dVpp)
        {
            if (iPort == 1)
                m_sgIf.SetACPower(dVpp, "VPP");
            else if (iPort == 2)
                m_sgIf.SetPower_Port2(dVpp, "VPP");
        }

        private void PowerOn(int iPort)
        {
            if (iPort == 1)
                m_sgIf.PowerOn();
            else if (iPort == 2)
                m_sgIf.PowerOn_Port2();
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            double dTotalTime = GetTotalTime();
            int iTotalTime = Convert.ToInt32( dTotalTime * 10 );
            for (int i = 0; i < iTotalTime; i++)
            {
                System.Threading.Thread.Sleep(100);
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

        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100;
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }

        private void nudT1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT3_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT4_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT5_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT6_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU3_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU3Freq_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUa_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUb_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTpre_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTafter_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_ValueChanged_1(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void cbSGPort_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void dudSGPort_SelectedItemChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT1_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT2_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT3_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT4_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT5_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudT6_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU1_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU2_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU3_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU3Freq_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUa_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudUb_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTpre_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTafter_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudAttn_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudCycles_2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void dudSGPort_2_SelectedItemChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void cbSGPort_2_CheckedChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            bar1.Value++;
            if (bar1.Value >= bar1.Maximum)
            {
                timer1.Stop();
                bar1.Dispose();
                progressForm1.Dispose();
            }
        }

    }
}