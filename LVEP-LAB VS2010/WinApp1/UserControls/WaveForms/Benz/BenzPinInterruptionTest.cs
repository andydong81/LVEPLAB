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
using LFILAB.HwSetup;

namespace LFILAB.WaveForms
{
    public partial class BenzPinInterruptionTest : UserControl
    {
        bool IsCase1;
        public BenzPinInterruptionTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_PFS_1_Test";
            tbTest.Text = "_PFS_1_Test";

            if (strTestLevel.Contains("Case_1"))
            {
                nudTd.Value = 10M;
                nudT1.Value = 20M;
                nudT2.Value = 5M;
            }
            else
            {
                nudTd.Value = 0.0001M;
                nudT1.Value = 0.001M;
                nudT2.Value = 4000M;
            }

            //switch (strTestLevel)
            //{
            //    case Const.RENAULT.EQ_IC_04.str10us_Micro_Interruptions_14V:
            //        nudU1.Value = 14M;
            //        nudTd.Value = 0.01M;
            //        nudT1.Value = 1M;
            //        nudT2.Value = 4M;
            //        nudT3.Value = 10M;
            //        //nudAttn.Value = 10M;
            //        break;
            //    case Const.RENAULT.EQ_IC_04.str10us_Micro_Interruptions_5V:
            //        nudU1.Value = 5M;
            //        nudTd.Value = 0.01M;
            //        nudT1.Value = 1M;
            //        nudT2.Value = 4M;
            //        nudT3.Value = 10M;
            //        //nudAttn.Value = 30M;
            //        break;
            //    case Const.RENAULT.EQ_IC_04.str100us_Micro_Interruptions:
            //        nudU1.Value = 14M;
            //        nudTd.Value = 0.1M;
            //        nudT1.Value = 1M;
            //        nudT2.Value = 4M;
            //        nudT3.Value = 10M;
            //        //nudAttn.Value = 10M;
            //        break;
            //    case Const.RENAULT.EQ_IC_04.str5ms_Micro_Interruptions:
            //        nudU1.Value = 14M;
            //        nudTd.Value = 5M;
            //        nudT1.Value = 10M;
            //        nudT2.Value = 0.1M;
            //        nudT3.Value = 10M;
            //        //nudAttn.Value = 10M;
            //        break;
            //    case Const.RENAULT.EQ_IC_04.str50ms_Micro_Interruptions:
            //        nudU1.Value = 14M;
            //        nudTd.Value = 50M;
            //        nudT1.Value = 100M;
            //        nudT2.Value = 1M;
            //        nudT3.Value = 10M;
            //        //nudAttn.Value = 10M;
            //        break;
            //    case Const.RENAULT.EQ_IC_04.str300ms_Micro_Interruptions:
            //        nudU1.Value = 14M;
            //        nudTd.Value = 300M;
            //        nudT1.Value = 600M;
            //        nudT2.Value = 6M;
            //        nudT3.Value = 10M;
            //        //nudAttn.Value = 10M;
            //        break;
            //    default:
            //        break;
            //}

        }

        public SimpleTable GetWaveData()
        {
            InitParms();
            BuildWave();
            SimpleTable stbl = new SimpleTable(2);
            double time = 0;
            double varlue;
            int j, k;
            for (int i = 0; i < iTestCycles; i++)
            {
                ArrayList al = (ArrayList)alWaves[0];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[1];
                for (k = 0; k < Convert.ToInt32(d_t1 / dT) ; k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }
                

                al = (ArrayList)alWaves[2];
                for (j = 0; j < al.Count; j++)
                {
                    time += dSampleTime;
                    varlue = (double)al[j] + dPowerSupply;
                    stbl.AddRow(time, varlue);
                }

                al = (ArrayList)alWaves[3];
                for (k = 0; k < Convert.ToInt32(d_tb / dT) / 1000; k++)
                {
                    for (j = 0; j < al.Count; j++)
                    {
                        time += dSampleTime * 1000;
                        varlue = (double)al[j] + dPowerSupply;
                        stbl.AddRow(time, varlue);
                    }
                }
            }
            return stbl;
        }

        public void DrawWave()
        {
            double dTd = 50;
            double dT1 = 100;
            double dT2 = 1000;
            double dT3 = 10000;
            double dUa = Convert.ToDouble(nudU1.Value * 100) / 100.0;
            SimpleTable stbl = new SimpleTable(2);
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

            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudU1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudU2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nudT1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nudT3.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nudTd.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FUNCTIONLEVEL");
            xe2.InnerText = cbxFunctionLevel.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);
                if (xe_1.Name == "U1")
                {
                    nudU1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U2")
                {
                    nudU2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t1")
                {
                    nudT1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "tr")
                {
                    nudT3.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nudTd.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FUNCTIONLEVEL")
                {
                    cbxFunctionLevel.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            //InitParms();

            return (Convert.ToDouble((dT2 + dT3) * Convert.ToInt32(nudTestCycles.Value))) + 10;
        }

        double dU1, dU2, d_t1, d_tr, d_tf, d_tb;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            dU1 = Convert.ToDouble(nudU1.Value);
            dU2 = Convert.ToDouble(nudU2.Value);
            dTd = Convert.ToDouble(nudTd.Value) ;
            dT1 = Convert.ToDouble(nudT1.Value);
            dT2 = Convert.ToDouble(nudT2.Value) * dT1;
            dT3 = Convert.ToDouble(nudT3.Value);
            iCycles = Convert.ToInt32(nudTestCycles.Value);
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            if (dTd <= 0.000010) // 10uS
            {
                //Connector_micro_interruption_AWG();
                dSampleRate = 10000000;
            }
            else if (dTd <= 0.000100) //100uS
            {
                dSampleRate = 10000000;
            }
            else if (dTd <= 0.005) // 5ms
            {
                dSampleRate = 5000000;
            }
            else
            {
                dSampleRate = 1000000; // 50mS, 300mS
            }
            dSampleTime = 1.0 / dSampleRate;
        }

        ArrayList alWaves = new ArrayList();
        ArrayList alWaveNames = new ArrayList();
        ArrayList alPlayWaveNames = new ArrayList();
        ArrayList alPlayWaveRepeatTimes = new ArrayList();
        ArrayList alPlayWaveMarkPoints = new ArrayList();

        structCalDevices stCalDevices;
        private bool LoadCalDevices()
        {
            stCalDevices = new structCalDevices();
            return WaveUtils.LoadCalDevices(m_mf, tbCal.Text, ref stCalDevices);
        }

        structTestDevices stTestDevices;
        private bool LoadTestDevices()
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            return WaveUtils.LoadTestDevices(m_mf, tbTest.Text, "", true, true, true, ref stTestDevices);
        }

        private void BuildWave()
        {
            alWaves = new ArrayList();
            alWaveNames = new ArrayList();
            alPlayWaveNames = new ArrayList();
            alPlayWaveRepeatTimes = new ArrayList();
            alPlayWaveMarkPoints = new ArrayList();

            dSampleRate = 1000000;
            InitParms();
            
            dStep = 1.0 / dSampleRate;
            dTd = Convert.ToDouble(nudTd.Value) ;
            dT1 = Convert.ToDouble(nudT1.Value) ;
            dT2 = Convert.ToDouble(nudT2.Value) * dT1;
            dT3 = Convert.ToDouble(nudT3.Value);
            iCycles = Convert.ToInt32(nudTestCycles.Value);

            dT = 0.001;
            int iPoints = Convert.ToInt32(dT * dSampleRate);
            var al = Utils.GetRamp(dU1, dU1, iPoints);
            alWaves.Add(al);
            alWaveNames.Add("u1");

            alPlayWaveNames.Add("u1");
            alPlayWaveMarkPoints.Add(10);
            alPlayWaveRepeatTimes.Add(Convert.ToInt32(2 / dT));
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

            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
            Utils.AddU0(dSampleRate, ref alWaves, ref alWaveNames, 
                        ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);

            dOutputVpp = Utils.GetWaveOutputVpp(alWaves);
            dAmpFactor = ps.GetAmpFactor();
        }
        bool bUseAWG = false;
        double dStep;
        double dTd;
        double dT1;
        double dT2;
        double dT3;
        int iCycles;
        private void Connector_micro_interruption()
        {
            bUseAWG = false;

            dSampleRate = 10000000;
            dStep = 1.0 / dSampleRate;
            double dT_Power = 0.005;  //Second;
            ArrayList alHigh_Power = new ArrayList();
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh_Power.Add(1.0 * dU1);
            }

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32(dTd / dStep);
            alT1.Add(0.9 * dU1);
            alT1.Add(0.8 * dU1);
            alT1.Add(0.7 * dU1);
            alT1.Add(0.6 * dU1);
            alT1.Add(0.5 * dU1);
            alT1.Add(0.4 * dU1);
            alT1.Add(0.3 * dU1);
            alT1.Add(0.2 * dU1);
            alT1.Add(0.1 * dU1);
            for (int i = 0; i < n - 9; i++)
            {
                alT1.Add(0.0);
            }
            alT1.Add(0.1 * dU1);
            alT1.Add(0.2 * dU1);
            alT1.Add(0.3 * dU1);
            alT1.Add(0.4 * dU1);
            alT1.Add(0.5 * dU1);
            alT1.Add(0.6 * dU1);
            alT1.Add(0.7 * dU1);
            alT1.Add(0.8 * dU1);
            alT1.Add(0.9 * dU1);
            n = Convert.ToInt32((dT1 - dTd) / dStep);
            for (int i = 0; i < n - 9; i++)
            {
                alT1.Add(1.0 * dU1);
            }

            //ArrayList alWaveNames = new ArrayList();
            //ArrayList alWaveData = new ArrayList();
            alWaveNames.Add("POWER");
            alWaveNames.Add("T1DAT");
            alWaves.Add(alHigh_Power);
            alWaves.Add(alT1);

            //ArrayList alPlayWaveNames = new ArrayList();
            //ArrayList alPlayWaveRepeatTimes = new ArrayList();
            //ArrayList alPlayWaveMarkPoints = new ArrayList();

            for (int i = 0; i < iCycles; i++)
            {
                alPlayWaveNames.Add("T1DAT");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT1) + 1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("POWER");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_Power));
                alPlayWaveMarkPoints.Add(10);
            }

            dTotalTime = GetTotalTime();
            //Utils.CorrectWaveForm(1.0, ref alWaveData);
            //Utils.AddU0(dSampleRate, ref alWaveData, ref alWaveNames,
            //                          ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);


        }

        //private void Connector_micro_interruption_AWG()
        //{
        //    bUseAWG = true;

        //    viAWG = AWG.LoadAWG(viAWG, m_strAWGAddr);
        //    if (viAWG <= 0)
        //    {
        //        MessageBox.Show("AWG2500 not online!");
        //        return;
        //    }
        //    AWG.InitAWG(viAWG, true);

        //    dSampleRate = 1E+8;
        //    dStep = 1.0 / dSampleRate;
        //    AWG.SetSampleRate(viAWG, dSampleRate);

        //    ArrayList alPower = new ArrayList();
        //    double dT_Power = 0.001;  //Second;  
        //    int n = Convert.ToInt32(dT_Power / dStep);
        //    for (int i = 0; i < n; i++)
        //    {
        //        alPower.Add(1.0);
        //    }
        //    AWG.Download(viAWG, alPower, 1, 100);   //Wave1: Power

        //    ArrayList alT1 = new ArrayList();
        //    n = Convert.ToInt32(dTd / dStep);
        //    for (int i = 0; i < n; i++)
        //    {
        //        alT1.Add(0.0);
        //    }
        //    n = Convert.ToInt32((dT1 - dTd) / dStep);
        //    for (int i = 0; i < n; i++)
        //    {
        //        alT1.Add(1.0);
        //    }
        //    AWG.Download(viAWG, alT1, 2, 100);   //Wave2: T1

        //    int num = iCycles * 2 + 2;

        //    AWG.Write(viAWG, "SEQuence:CHANnel1:LENGth " + num.ToString());
        //    AWG.Write(viAWG, "SEQuence:CHANnel2:LENGth " + num.ToString());

        //    int iCurElement = 0;
        //    int iNextElement = 1;
        //    int iRepeatNum;
        //    for (int i = 0; i < iCycles; i++)
        //    {
        //        iCurElement++;
        //        iNextElement++;
        //        iRepeatNum = Convert.ToInt32(dT2 / dT1);
        //        AWG.SetSeq(viAWG, iCurElement, 2, iRepeatNum, iNextElement);

        //        iCurElement++;
        //        iNextElement++;
        //        iRepeatNum = Convert.ToInt32(dT3 / dT_Power);
        //        AWG.SetSeq(viAWG, iCurElement, 1, iRepeatNum, iNextElement);
        //    }

        //    double dAttn = Convert.ToDouble(nudAttn.Value);
        //    AWG.Write(viAWG, "AWGControl:UPDATEdata");
        //    AWG.Write(viAWG, "SOURce1:AMPlitudeScale " + dAttn.ToString());
        //    AWG.Write(viAWG, "AWGControl:RUN");
        //}

        private void Relay_micro_interruption()
        {
            bUseAWG = false;

            dSampleRate = 10000000;
            dStep = 1.0 / dSampleRate;
            double dT_Power = 0.005;  //Second;
            ArrayList alHigh_Power = new ArrayList();
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh_Power.Add(1.0 * dU1);
            }

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32(dTd / dStep);
            alT1.Add(0.9 * dU1);
            alT1.Add(0.8 * dU1);
            alT1.Add(0.7 * dU1);
            alT1.Add(0.6 * dU1);
            alT1.Add(0.5 * dU1);
            alT1.Add(0.4 * dU1);
            alT1.Add(0.3 * dU1);
            alT1.Add(0.2 * dU1);
            alT1.Add(0.1 * dU1);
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
                alT1.Add(1.0 * dU1);
            }

            
            alWaveNames.Add("POWER");
            alWaveNames.Add("T1DAT");
            alWaves.Add(alHigh_Power);
            alWaves.Add(alT1);

            //ArrayList alPlayWaveNames = new ArrayList();
            //ArrayList alPlayWaveRepeatTimes = new ArrayList();
            //ArrayList alPlayWaveMarkPoints = new ArrayList();

            for (int i = 0; i < iCycles; i++)
            {
                alPlayWaveNames.Add("T1DAT");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT1) + 1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("POWER");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_Power));
                alPlayWaveMarkPoints.Add(10);
            }

            dTotalTime = GetTotalTime();
            //Utils.CorrectWaveForm(1.0, ref alWaveData);
            //Utils.AddU0(dSampleRate, ref alWaveData, ref alWaveNames,
            //                          ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
        }

        private void Contactor_micro_interruption()
        {
            bUseAWG = false;

            dSampleRate = 5000000;
            dStep = 1.0 / dSampleRate;
            double dT_Power = 0.005;  //Second;
            ArrayList alHigh_Power = new ArrayList();
            int n = Convert.ToInt32(dT_Power / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh_Power.Add(1.0 * dU1);
            }

            ArrayList alT1 = new ArrayList();
            n = Convert.ToInt32(dTd / dStep);
            for (int i = 0; i < n; i++)
            {
                alT1.Add(0.0);
            }
            n = Convert.ToInt32((dT1 - dTd) / dStep);
            for (int i = 0; i < n; i++)
            {
                alT1.Add(1.0 * dU1);
            }

            //ArrayList alWaveNames = new ArrayList();
            //ArrayList alWaveData = new ArrayList();
            alWaveNames.Add("POWER");
            alWaveNames.Add("T1DAT");
            alWaves.Add(alHigh_Power);
            alWaves.Add(alT1);



            for (int i = 0; i < iCycles; i++)
            {
                alPlayWaveNames.Add("T1DAT");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT2 / dT1) + 1);
                alPlayWaveMarkPoints.Add(10);

                alPlayWaveNames.Add("POWER");
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(dT3 / dT_Power));
                alPlayWaveMarkPoints.Add(10);
            }

            dTotalTime = GetTotalTime();

            
        }

        double dTotalTime;
        private void Classical_ignition_switch_interruption()
        {
            bUseAWG = false;

            dSampleRate = 1000000;
            dStep = 1.0 / dSampleRate;
            double dT = 0.05; // Secnod;
            ArrayList alHigh = new ArrayList();
            int n = Convert.ToInt32(dT / dStep);
            for (int i = 0; i < n; i++)
            {
                alHigh.Add(1.0 * dU1);
            }
            ArrayList alLow = new ArrayList();
            n = Convert.ToInt32(dT / dStep);
            for (int i = 0; i < n; i++)
            {
                alLow.Add(0.0);
            }


            alWaveNames.Add("HIGHDAT");
            alWaveNames.Add("LOWDATA");
            alWaves.Add(alHigh);
            alWaves.Add(alLow);

            int iSubCycles = Convert.ToInt32(dT2 / dT1);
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

            dTotalTime = GetTotalTime();

        }


        MainForm m_mf;
        TreeView m_tv;
        internal void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
        }

        private void btnViewCal_Click(object sender, EventArgs e)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(tbCal.Text);
            hsf.Show();
        }

        private void btnViewTest_Click(object sender, EventArgs e)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(tbTest.Text);
            hsf.Show();
        }

        public void SetCommonParms(BenzCommonParmsForm bbf)
        {
        }
        private WaveForm m_wf;
        public void SetWaveForm( WaveForm wf)
        {
            m_wf = wf;
        }

        private void nudU1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nud_t1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void tb_tr_TextChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void tb_tf_TextChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void GetTestParms(ref structARBParms st, ref string strHwTest, ref Image img)
        {
            BuildWave();
            st.alWaves = alWaves;
            st.alWaveNames = alWaveNames;
            st.alPlayWaveNames = alPlayWaveNames;
            st.alPlayWaveRepeatTimes = alPlayWaveRepeatTimes;
            st.alPlayWaveMarkPoints = alPlayWaveMarkPoints;
            st.dSampleRate = dSampleRate;
            st.dFrontTime = 3;
            st.dEndTime = 3;
            st.dTotalTime = GetTotalTime();
            st.dVpp = dOutputVpp;
            st.dMaxV = dMaxV;
            st.dMinV = dMinV;
            st.bMonV = false;
            st.bMonI = false;
            st.bCapture = false;

            st.isPfs = true;
            st.dTd = dTd;
            st.dT1 = dT1;
            st.dT2 = dT2;
            st.dT3 = dT3;
            st.iTestCycles = iTestCycles;
            strHwTest = tbTest.Text;
            img = pictureBox1.Image;
        }

        private bool LoadCalDevices(ref structCalDevices st)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            string name = tbCal.Text;
            return WaveUtils.LoadCalDevices(m_mf, tbCal.Text, ref st);
        }

        public bool GetCalParms( string strDir, 
                                ref structARBParms stARBParms, ref string strHwCal, 
                                ref ArrayList alOscCalParms, ref Image img)
        {
            BuildWave();
            stARBParms.alWaves = alWaves;
            stARBParms.alWaveNames = alWaveNames;
            stARBParms.alPlayWaveNames = alPlayWaveNames;
            stARBParms.alPlayWaveRepeatTimes = alPlayWaveRepeatTimes;
            stARBParms.alPlayWaveMarkPoints = alPlayWaveMarkPoints;
            stARBParms.dSampleRate = dSampleRate;
            stARBParms.dFrontTime = 3;
            stARBParms.dEndTime = 3;
            stARBParms.dTotalTime = GetTotalTime();
            stARBParms.dVpp = dOutputVpp;
            stARBParms.dMaxV = dMaxV;
            stARBParms.dMinV = dMinV;

            strHwCal = tbCal.Text;
            img = pictureBox1.Image;

            int iCalPort = 0;
            string strCalCoupleMode = "";
            double dCalProbeScale = 1;
            WaveUtils.GetCalParms(m_mf, tbCal.Text, ref iCalPort, ref strCalCoupleMode, ref dCalProbeScale);

            structOscCalParms st = new structOscCalParms();
            st.strTriggerSource = "CH" + (iCalPort + 1);
            st.dProbeScale = dCalProbeScale;
            st.strCoupleMode = strCalCoupleMode;

            st.strCalTitle = "Rise";
            st.strTriggerType = "Auto";
            st.strTriggerMode = "Rise";
            st.dTriggerLevel = (dU1 + dU2) / 2;
            st.dTimeRange = d_tr * 4;
            st.strSaveFileName = strDir + "\\Rise.png";
            alOscCalParms.Add( st );

            structOscCalParms st1 = new structOscCalParms();
            st1.strTriggerSource = "CH" + (iCalPort + 1);
            st1.dProbeScale = dCalProbeScale;
            st1.strCoupleMode = strCalCoupleMode;

            st1.strCalTitle = "Fall";
            st1.strTriggerType = "Auto";
            st1.strTriggerMode = "Fall";
            st1.dTriggerLevel = (dU1 + dU2) / 2;
            st1.dTimeRange = d_tf * 4;
            st1.strSaveFileName = strDir + "\\Fall.png";
            alOscCalParms.Add( st1 );

            structOscCalParms st2 = new structOscCalParms();
            st2.strTriggerSource = "CH" + (iCalPort + 1);
            st2.dProbeScale = dCalProbeScale;
            st2.strCoupleMode = strCalCoupleMode;

            st2.strCalTitle = "Full";
            st2.dFrontTime = 3;
            st2.dEndTime = 3;
            st2.strTriggerType = "Roll";
            st2.strTriggerMode = "";
            st2.dTriggerLevel = 0;
            st2.dTimeRange = GetTotalTime() + st.dFrontTime + st.dEndTime;
            st2.strSaveFileName = strDir + "\\Wave.png";
            alOscCalParms.Add(st2);

            return true;
        }

        public Panel GetPanel()
        {
            return panel2;
        }

        private void waveChart1_Load(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void nude_tbreak_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}