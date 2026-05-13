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
    public partial class RENAULT_EQ_IC_04 : UserControl
    {
        SgIf m_sgIf;
        int viAWG = 0;
        string m_strAWGAddr = "TCPIP0::127.0.0.1::inst0::INSTR";
        bool bUseAWG = false;

        public RENAULT_EQ_IC_04(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(ms)");
            //waveChart1.SetXLog(true);
            this.Dock = DockStyle.Fill;
            //DrawWave();

            switch (testLevel)
            {
                case Const.RENAULT.EQ_IC_04.str10us_Micro_Interruptions_14V:
                    nudUA.Value = 14M;
                    nudTd.Value = 0.01M;
                    nudT1.Value = 1M;
                    nudT2.Value = 4M;
                    nudT3.Value = 10M;
                    nudAttn.Value = 10M;
                    break;
                case Const.RENAULT.EQ_IC_04.str10us_Micro_Interruptions_5V:
                    nudUA.Value = 5M;
                    nudTd.Value = 0.01M;
                    nudT1.Value = 1M;
                    nudT2.Value = 4M;
                    nudT3.Value = 10M;
                    nudAttn.Value = 30M;
                    break;
                case Const.RENAULT.EQ_IC_04.str100us_Micro_Interruptions:
                    nudUA.Value = 14M;
                    nudTd.Value = 0.1M;
                    nudT1.Value = 1M;
                    nudT2.Value = 4M;
                    nudT3.Value = 10M;
                    nudAttn.Value = 10M;
                    break;
                case Const.RENAULT.EQ_IC_04.str5ms_Micro_Interruptions:
                    nudUA.Value = 14M;
                    nudTd.Value = 5M;
                    nudT1.Value = 10M;
                    nudT2.Value = 0.1M;
                    nudT3.Value = 10M;
                    nudAttn.Value = 10M;
                    break;
                case Const.RENAULT.EQ_IC_04.str50ms_Micro_Interruptions:
                    nudUA.Value = 14M;
                    nudTd.Value = 50M;
                    nudT1.Value = 100M;
                    nudT2.Value = 1M;
                    nudT3.Value = 10M;
                    nudAttn.Value = 10M;
                    break;
                case Const.RENAULT.EQ_IC_04.str300ms_Micro_Interruptions:
                    nudUA.Value = 14M;
                    nudTd.Value = 300M;
                    nudT1.Value = 600M;
                    nudT2.Value = 6M;
                    nudT3.Value = 10M;
                    nudAttn.Value = 10M;
                    break;
                default:
                    break;
            }
        }

        public void DrawWave()
        {
            SimpleTable stbl = new SimpleTable(2);
            /*double dTd = Convert.ToDouble(nudTd.Value);
            double dT1 = Convert.ToDouble(nudT1.Value);
            double dT2 = Convert.ToDouble(nudT2.Value) * 1000;
            double dT3 = Convert.ToDouble(nudT3.Value) * 1000;*/
            double dTd = 50;
            double dT1 = 100;
            double dT2 = 1000;
            double dT3 = 10000;
            double dUa = Convert.ToDouble(nudUA.Value * nudAttn.Value) / 100.0;

            double dPowerOnTime = 1000;
            double dPowerOffTime = 1000;
            double dT = 0;
            stbl.AddRow(0, dUa);
            stbl.AddRow(dPowerOnTime, dUa);
            dT += dPowerOnTime;
            int n = Convert.ToInt32(dT2 / dT1);
            for (int i = 0; i < n; i++)
            {
                stbl.AddRow(dT, 0);
                dT += dTd;
                stbl.AddRow(dT, 0);
                stbl.AddRow(dT, dUa);
                dT += (dT1 - dTd);
                stbl.AddRow(dT, dUa);
            }

            stbl.AddRow(dT, 0);
            dT += dTd;
            stbl.AddRow(dT, 0);
            stbl.AddRow(dT, dUa);
            dT += (dT3 - dTd);
            stbl.AddRow(dT, dUa);
            stbl.AddRow(dT, 0);
            dT += dTd;
            stbl.AddRow(dT, 0);
            stbl.AddRow(dT, dUa);
            dT += dPowerOffTime;
            stbl.AddRow(dT, dUa);

            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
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
            xe2 = xmlDoc.CreateElement("Td");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("UA");
            xe2.InnerText = nudUA.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("POWWERONTIME");
            xe2.InnerText = nudPowerOnTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("POWEROFFTIME");
            xe2.InnerText = nudPowerOffTime.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CYCLES");
            xe2.InnerText = nudCycles.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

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
                if (xe_1.Name == "Td")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "UA")
                {
                    nudUA.Value = Convert.ToDecimal(xe_1.InnerText);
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
                if (xe_1.Name == "POWWERONTIME")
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
            return Convert.ToDouble((nudT2.Value + nudT3.Value) * nudCycles.Value
                                     + nudPowerOnTime.Value + nudPowerOffTime.Value);
        }

        WaveForm m_wf;
        double dSampleRate;
        double dStep;
        double dTd;
        double dT1;
        double dT2;
        double dT3;
        double dPowerOnTime;
        double dPowerOffTime;
        int iCycles;

        public bool Start(SgIf sg, WaveForm wf)
        {
            m_sgIf = sg;
            m_wf = wf;

            dSampleRate = 1000000;
            dStep = 1.0 / dSampleRate;
            dTd = Convert.ToDouble(nudTd.Value) / 1000;
            dT1 = Convert.ToDouble(nudT1.Value) / 1000;
            dT2 = Convert.ToDouble(nudT2.Value);
            dT3 = Convert.ToDouble(nudT3.Value);
            dPowerOnTime = Convert.ToDouble(nudPowerOnTime.Value);
            dPowerOffTime = Convert.ToDouble(nudPowerOffTime.Value);
            iCycles = Convert.ToInt32(nudCycles.Value);

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            if (bUseAWG)
            {
                AWG.StopAWG(viAWG);
                if (backgroundWorker1.IsBusy)
                    backgroundWorker1.CancelAsync();
            }
            else
            {
                m_sgIf.PowerOff();
                if (backgroundWorker1.IsBusy)
                    backgroundWorker1.CancelAsync();
            }
        }

        bool bDataErr = false;
        bool bSupportSequencyErr = false;

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (dTd <= 0.000010) // 10uS
            {
                //Connector_micro_interruption_AWG();
                Connector_micro_interruption();
            }
            else if (dTd <= 0.000100) //100uS
            {
                Relay_micro_interruption();
            }
            else if (dTd <= 0.005) // 5ms
            {
                Contactor_micro_interruption();
            }
            else
            {
                Classical_ignition_switch_interruption(); // 50mS, 300mS
            }
        }

        private void Connector_micro_interruption()
        {
            bUseAWG = false;

            if (!m_sgIf.SupportARBSequence())
            {
                bSupportSequencyErr = true;
                return;
            }

            dSampleRate = 10000000;
            dStep = 1.0 / dSampleRate;
            double dT_Power = 0.005;  //Second;
            ArrayList alHigh_Power = new ArrayList();
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh_Power.Add(1.0);
            }

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32(dTd / dStep);
            alT1.Add(0.9);
            alT1.Add(0.8);
            alT1.Add(0.7);
            alT1.Add(0.6);
            alT1.Add(0.5);
            alT1.Add(0.4);
            alT1.Add(0.3);
            alT1.Add(0.2);
            alT1.Add(0.1);
            for (int i = 0; i < n - 9; i++)
            {
                alT1.Add(0.0);
            }
            alT1.Add(0.1);
            alT1.Add(0.2);
            alT1.Add(0.3);
            alT1.Add(0.4);
            alT1.Add(0.5);
            alT1.Add(0.6);
            alT1.Add(0.7);
            alT1.Add(0.8);
            alT1.Add(0.9);
            n = Convert.ToInt32((dT1 - dTd) / dStep);
            for (int i = 0; i < n - 9; i++)
            {
                alT1.Add(1.0);
            }

            ArrayList alWaveNames = new ArrayList();
            ArrayList alWaveData = new ArrayList();
            alWaveNames.Add("POWER");
            alWaveNames.Add("T1DAT");
            alWaveData.Add(alHigh_Power);
            alWaveData.Add(alT1);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("POWER");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOnTime / dT_Power));
            alPlayWaveMarkPoints.Add(10);

            for (int i = 0; i < iCycles; i++)
            {
                alPlayWaveNames.Add("T1DAT");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT1) + 1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("POWER");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_Power));
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("POWER");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOffTime / dT_Power));
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = Convert.ToDouble(nudUA.Value * nudAttn.Value) / 100.0;
            m_sgIf.SetACPower(dVpp, "VPP");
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

        private void Connector_micro_interruption_AWG()
        {
            bUseAWG = true;

            viAWG = AWG.LoadAWG(viAWG, m_strAWGAddr);
            if( viAWG <= 0)
            {
                MessageBox.Show("AWG2500 not online!");
                return;
            }
            AWG.InitAWG(viAWG, true);

            dSampleRate = 1E+8;
            dStep = 1.0 / dSampleRate;
            AWG.SetSampleRate(viAWG, dSampleRate);

            ArrayList alPower = new ArrayList();
            double dT_Power = 0.001;  //Second;  
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alPower.Add(1.0);
            }
            AWG.Download(viAWG, alPower, 1, 100);   //Wave1: Power

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32(dTd / dStep);
            for (int i = 0; i < n; i++)
            {
                alT1.Add(0.0);
            }
            n = Convert.ToInt32((dT1 - dTd) / dStep);
            for (int i = 0; i < n; i++)
            {
                alT1.Add(1.0);
            }
            AWG.Download(viAWG, alT1, 2, 100);   //Wave2: T1

            int num = iCycles * 2 + 2;

            AWG.Write(viAWG, "SEQuence:CHANnel1:LENGth " + num.ToString());
            AWG.Write(viAWG, "SEQuence:CHANnel2:LENGth " + num.ToString());

            int iRepeatNum = Convert.ToInt32(dPowerOnTime / dT_Power);
            AWG.SetSeq(viAWG, 1, 1, iRepeatNum, 2);

            int iCurElement = 1;
            int iNextElement = 2;
            for (int i = 0; i < iCycles; i++)
            {
                iCurElement ++;
                iNextElement ++;
                iRepeatNum = Convert.ToInt32(dT2 / dT1);
                AWG.SetSeq(viAWG, iCurElement, 2, iRepeatNum, iNextElement);

                iCurElement++;
                iNextElement++;
                iRepeatNum = Convert.ToInt32(dT3 / dT_Power);
                AWG.SetSeq(viAWG, iCurElement, 1, iRepeatNum, iNextElement);
            }

            iCurElement++;
            iNextElement++;
            iRepeatNum = Convert.ToInt32(dPowerOffTime / dT_Power);
            AWG.SetSeq(viAWG, iCurElement, 1, iRepeatNum, 1);

            double dAttn = Convert.ToDouble(nudAttn.Value);
            AWG.Write(viAWG, "AWGControl:UPDATEdata");
            AWG.Write(viAWG, "SOURce1:AMPlitudeScale " + dAttn.ToString());
            AWG.Write(viAWG, "AWGControl:RUN");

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

        private void Relay_micro_interruption()
        {
            bUseAWG = false;

            if (!m_sgIf.SupportARBSequence())
            {
                bSupportSequencyErr = true;
                return;
            }

            dSampleRate = 10000000;
            dStep = 1.0 / dSampleRate;
            double dT_Power = 0.005;  //Second;
            ArrayList alHigh_Power = new ArrayList();
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh_Power.Add(1.0);
            }

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32( dTd / dStep );
            alT1.Add(0.9);
            alT1.Add(0.8);
            alT1.Add(0.7);
            alT1.Add(0.6);
            alT1.Add(0.5);
            alT1.Add(0.4);
            alT1.Add(0.3);
            alT1.Add(0.2);
            alT1.Add(0.1);
            for (int i = 0; i < n-9; i++)
            {
                alT1.Add(0.0);
            }
            alT1.Add(0.1);
            alT1.Add(0.2);
            alT1.Add(0.3);
            alT1.Add(0.4);
            alT1.Add(0.5);
            alT1.Add(0.6);
            alT1.Add(0.7);
            alT1.Add(0.8);
            alT1.Add(0.9);
            n = Convert.ToInt32( (dT1-dTd)  /dStep);
            for( int i = 0; i < n - 9; i ++ )
            {
                alT1.Add( 1.0 );
            }

            ArrayList alWaveNames = new ArrayList();
            ArrayList alWaveData = new ArrayList();
            alWaveNames.Add("POWER");
            alWaveNames.Add( "T1DAT" );
            alWaveData.Add(alHigh_Power);
            alWaveData.Add( alT1);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("POWER");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOnTime / dT_Power));
            alPlayWaveMarkPoints.Add( 10 );
 
            for( int i = 0; i < iCycles; i ++ )
            {
                alPlayWaveNames.Add( "T1DAT" );
                alPlayWaveRepeatTimes.Add( Convert.ToInt32( dT2/dT1) + 1 );
                alPlayWaveMarkPoints.Add( 10 );

                alPlayWaveNames.Add("POWER");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_Power));
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("POWER");
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(dPowerOffTime / dT_Power));
            alPlayWaveMarkPoints.Add( 10 );

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = Convert.ToDouble(nudUA.Value * nudAttn.Value ) / 100.0;
            m_sgIf.SetACPower(dVpp, "VPP");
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

        private void Contactor_micro_interruption()
        {
            bUseAWG = false;

            if (!m_sgIf.SupportARBSequence())
            {
                bSupportSequencyErr = true;
                return;
            }

            dSampleRate = 5000000;
            dStep = 1.0 / dSampleRate;
            double dT_Power = 0.005;  //Second;
            ArrayList alHigh_Power = new ArrayList();
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh_Power.Add(1.0);
            }

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32( dTd / dStep );
            for (int i = 0; i < n; i++)
            {
                alT1.Add(0.0);
            }
            n = Convert.ToInt32( (dT1-dTd)  /dStep);
            for( int i = 0; i < n; i ++ )
            {
                alT1.Add( 1.0 );
            }

            ArrayList alWaveNames = new ArrayList();
            ArrayList alWaveData = new ArrayList();
            alWaveNames.Add("POWER");
            alWaveNames.Add( "T1DAT" );
            alWaveData.Add(alHigh_Power);
            alWaveData.Add( alT1);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("POWER");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOnTime / dT_Power));
            alPlayWaveMarkPoints.Add( 10 );
 
            for( int i = 0; i < iCycles; i ++ )
            {
                alPlayWaveNames.Add( "T1DAT" );
                alPlayWaveRepeatTimes.Add( Convert.ToInt32( dT2/dT1) + 1 );
                alPlayWaveMarkPoints.Add( 10 );

                alPlayWaveNames.Add("POWER");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_Power));
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("POWER");
            alPlayWaveRepeatTimes.Add( Convert.ToInt32(dPowerOffTime / dT_Power));
            alPlayWaveMarkPoints.Add( 10 );

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                                alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = Convert.ToDouble(nudUA.Value * nudAttn.Value ) / 100.0;
            m_sgIf.SetACPower(dVpp, "VPP");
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

        private void Classical_ignition_switch_interruption()
        {
            bUseAWG = false;

            if (!m_sgIf.SupportARBSequence())
            {
                bSupportSequencyErr = true;
                return;
            }

            dSampleRate = 1000000;
            dStep = 1.0 / dSampleRate;
            double dT = 0.05; // Secnod;
            ArrayList alHigh = new ArrayList();
            int n = Convert.ToInt32(dT / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh.Add(1.0);
            }
            ArrayList alLow = new ArrayList();
            n = Convert.ToInt32(dT / dStep);
            for (int i = 0; i < n; i++)
            {
                alLow.Add(0.0);
            }

            ArrayList alWaveNames = new ArrayList();
            ArrayList alWaveData = new ArrayList();
            alWaveNames.Add("HIGHDAT");
            alWaveNames.Add("LOWDATA");
            alWaveData.Add(alHigh);
            alWaveData.Add(alLow);

            ArrayList alPlayWaveNames = new ArrayList();
            ArrayList alPlayWaveRepeatTimes = new ArrayList();
            ArrayList alPlayWaveMarkPoints = new ArrayList();

            alPlayWaveNames.Add("HIGHDAT");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOnTime / dT));
            alPlayWaveMarkPoints.Add( 10 );

            int iSubCycles = Convert.ToInt32( dT2 / dT1 );
            for (int i = 0; i < iCycles; i++)
            {
                for (int j = 0; j < iSubCycles; j++)
                {
                    alPlayWaveNames.Add("LOWDATA");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTd / dT));
                    alPlayWaveMarkPoints.Add(10);
                    alPlayWaveNames.Add("HIGHDAT");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32((dT1 - dTd) / dT));
                    alPlayWaveMarkPoints.Add(10);
                }
                alPlayWaveNames.Add("LOWDATA");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dTd / dT));
                alPlayWaveMarkPoints.Add(10);
                alPlayWaveNames.Add("HIGHDAT");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32((dT3 - dTd) / dT));
                alPlayWaveMarkPoints.Add(10);
            }

            alPlayWaveNames.Add("HIGHDAT");
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(dPowerOffTime / dT));
            alPlayWaveMarkPoints.Add(10);

            m_sgIf.SetSequence("myseq", dSampleRate, alWaveData, alWaveNames,
                    alPlayWaveNames, alPlayWaveRepeatTimes, alPlayWaveMarkPoints);

            double dVpp = Convert.ToDouble(nudUA.Value * nudAttn.Value) / 100.0;
            m_sgIf.SetACPower(dVpp, "VPP");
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

        private void nudUA_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTd_ValueChanged(object sender, EventArgs e)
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

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}