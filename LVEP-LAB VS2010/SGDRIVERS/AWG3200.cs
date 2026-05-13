using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using System.Data.OleDb;
using System.Data;
//using Ivi.Visa.Interop;
using DriverIf;
using System.IO;
using System.Windows.Forms;
using Ivi.Visa.Interop;

namespace SGDRV
{
    public class AWG3200 : SgIf
    {
        public structDev m_stDev;
        bool bCWPulse = false;
        double dCWPulseFactor = 50;

        public AWG3200(string strAlias)
        {
            m_stDev.m_dev = null;
            Device m_dev;

            string[] strs = strAlias.Split('/');
            if (strs[0].StartsWith("GPIB"))
            {
                int iGPIBCard = Convert.ToInt32(strs[0].TrimStart("GPIB".ToCharArray()));
                if (strs[1] == "")
                    return;
                int addr = Convert.ToInt32(strs[1]);
                m_dev = new Device(iGPIBCard, (byte)addr);
                m_stDev.m_dev = m_dev;

                try
                {
                    m_stDev.Write("*CLS");
                    m_stDev.Write("*RST");
                }
                catch
                {
                    m_dev = null;
                    return;
                }
            }
            else if (strs[0].StartsWith("LAN"))
            {
                try
                {
                    if (strs[1].Contains("SOCKET"))
                    {
                        Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
                        Ivi.Visa.Interop.FormattedIO488 m_dev_2 = new Ivi.Visa.Interop.FormattedIO488();
                        m_dev_2.IO = (Ivi.Visa.Interop.IMessage)rm.Open(strs[1], Ivi.Visa.Interop.AccessMode.NO_LOCK, 2000, "");
                        m_dev_2.IO.TerminationCharacterEnabled = false;
                        m_dev_2.IO.SendEndEnabled = false;
                        m_dev_2.IO.SetAttribute(1073676342, 0);
                        m_dev_2.IO.Timeout = 5000;
                        //m_dev_2.IO.WriteString("*IDN?\r");
                        //m_dev_2.ReadString();
                        //m_dev_2.IO.WriteString("G2REMOTE\r");
                        m_stDev.m_dev_2 = m_dev_2;
                    }
                    else
                    {
                        m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                        m_stDev.m_dev_1.DefaultBufferSize = 1024 * 1024;
                        m_stDev.m_dev_1.Timeout = 20000;
                        m_stDev.m_dev_1.Write("*IDN?\r");
                        System.Threading.Thread.Sleep(100);
                        m_stDev.m_dev_1.ReadString();
                    }
                }
                catch (SystemException ex)
                {
                    return;
                }
            }
        }
        public string GetMyName()
        {
            return "AWG3200";
        }

        public void Write(string str)
        {
            str.TrimEnd('\n');
            if (!str.EndsWith("\r"))
                str = str + "\r";
            System.Threading.Thread.Sleep(100);
            m_stDev.Write(str);
            //_stDev.Write(str);
        }

        public string Read(string str)
        {
            System.Threading.Thread.Sleep(100);
            return m_stDev.Read(str);
        }

        public string Initialize()
        {
            return "";
        }

        public void SetImpedence(double dR)
        {
        }

        double dCurFreq = 0.0;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            int ivol = Convert.ToInt32(dFreq * 1);
            Write("SET_WAVE1_FRQ " + ivol.ToString("D7"));
        }

        double dVolt = 0.5;
        public void SetPower(double dPower, string strUnit)
        {
            dVolt = dPower;
        }

        public void SetACPower(double dPower, string strUnit)
        {
            int ivol = Convert.ToInt32(dPower * 1000);
            Write("SET_WAVE1_PP " + ivol.ToString("D4"));
        }

        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }
        public void PowerOff()
        {
            int ivol = 0;
            dVolt = 0;
            string str = "";
            if (ivol >= 0)
            {
                str = "0" + ivol.ToString("D4") + " 2";
            }
            else
            {
                str = "1" + Math.Abs(ivol).ToString("D4") + " 2";
            }
            Write("DUT_ON " + str);
            //volt1 = 0;
            //Write(SetPower(0, volt2));
        }

        public void PowerOn()
        {
            // m_stDev.Write("KStart\r");
            int ivol = Convert.ToInt32(dVolt * 1000);
            string str = "";
            if (ivol >= 0)
            {
                str = "0" + ivol.ToString("D4") + " 2";
            }
            else
            {
                str = "1" + Math.Abs(ivol).ToString("D4") + " 2";
            }
            Write("DUT_ON " + str);
        }

        public void SetDC()
        {
        }

        public void SetNoneModulation()
        {
        }

        public void SetOuterModulatioin()
        {
        }

        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
        }

        public void SetFM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
        }

        public void SetPM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {

        }

        public void SetAnywave(ArrayList alAnywave)
        {
        }

        public double SetAnywave(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            return 0.0;
        }

        private void DownloadData(string str)
        {
        }

        private void Copy2NonVolatile(string name)
        {
        }

        private void UseArb(string name)
        {
        }

        public bool GetCorrectResponse()
        {
            return true;
        }

        public void SetFreqSweep(double dFreq1, double dFreq2, double dTime, bool bLog, string strWaveForm, double dDutyCycle)
        {
        }

        public void StartFreqSweep()
        {
        }

        public void StopFreqSweep()
        {
        }

        public void SetDCOffset(double dVoltOffset)
        {
            volt1 = dVoltOffset;
            dVolt = dVoltOffset;
            int ivolt = Convert.ToInt32(dVoltOffset * 1000);
            if(ivolt >= 0)
                Write("SET_WAVE1_OFFSET " + "0" + ivolt.ToString("D4"));
            else
                Write("SET_WAVE1_OFFSET " + "1" + ivolt.ToString("D4"));
        }

        public void Close()
        {
        }
        public void SetFileName(string filename)  // Only for Customization
        {
        }
        public bool IsLogic()
        {
            return false;
        }

        public void PowerOff_Port2()
        {
            //volt2 = 0;
            //Write(SetPower(volt1, 0));
        }
        public void PowerOn_Port2()
        {
            //Write(SetPower(volt1, volt2));
        }
        public double SetAnywave_Port2(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            return 1.0;
        }
        public void SetCarrierFrequency_Port2(double dFreq)
        {
        }
        public void SetPower_Port2(double dLevel, string strUnit)
        {
        }
        public void ClearNonVolatile(int iPort)
        {
        }
        public void SetSequence(string strSeqName, double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                          ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
            int i = 0;
            for (i = 0; i < alAnyWave.Count; i++)
            {
                string cmd = (string)alAnyWave[i];
                Write(cmd);
            }
            for (i = 0; i < alWaveName.Count; i++)
            {
                string cmd = (string)alWaveName[i];
                Write(cmd);
            }
        }
        public void ARBSync()
        {
        }
        public void Clear()
        {
            Write("WAVE2_SEQ_CLEAR");
        }
        public void SetDC_Port2()
        {
        }
        public void SetDCOffset_Port2(double dVolt)
        {
            volt2 = dVolt;
        }
        public bool Online()
        {
            try
            {
                m_stDev.Write("*IDN?\r");
                System.Threading.Thread.Sleep(100);
                m_stDev.Read("");
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool SupportARBSequence()
        {
            return false;
        }
        public void SetSequence_Port2(string strSeqName, double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                      ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
        }

        public void SetCWPulse(double dFactor)
        {
        }

        public void SetPolarity(bool bNormal)
        {
        }
        public void SetPolarity_Port2(bool bNormal)
        {
        }
        public void SetTestID(string text)
        {
            //if (text == "E10")
            //{
            //    m_stDev.Write("KTestID E10\r");
            //}
            //else if (text == "E13")
            //{
            //    m_stDev.Write("KTestID E13\r");
            //}
        }
        public string Query(string str)
        {
            return "";
        }
        public void SetImpedence_Port2(double dR)
        {
        }
        public void SetPulseEdge(int iPort, double dLeading, double dTrail)
        {
        }


        public void SetOffset(double dVolt)
        {
            int ivol = Convert.ToInt32(dVolt * 1000);
            Write("SET_WAVE1_OFFSET " + ivol.ToString("D4"));
        }

        double volt1 = 0;
        double volt2 = 0;
        public bool IsPowerOn(int iPort)
        {
            if (iPort == 0)
            {
                return volt1 != 0;
            }
            else
                return volt2 != 0;
        }

        public string SetPower(double dv1, double dv2)
        {
            double dpower1 = dv1 / 3;
            double dpower2 = dv2 / 3;
            string strPower1 = dpower1.ToString("0.000");
            string strPower2 = dpower2.ToString("0.000");
            string strCommand = "SetOut " + strPower1 + " " + strPower2; //+ "\r"
            return strCommand;
        }
    }
}
