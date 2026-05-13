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
    public class TTG_7637 : SgIf
    {
        public structDev m_stDev;
        private bool bPowerOn;

        public TTG_7637(string strAlias)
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
                    m_stDev.m_dev_2 = new FormattedIO488Class();
                    Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
                    m_stDev.m_dev_2.IO = (IMessage)rm.Open(strs[1], AccessMode.NO_LOCK, 3000, "");
                    m_stDev.m_dev_2.IO.SetAttribute(1073676342, 0);
                }
                catch
                {
                    return;
                }
            }
        }

        public void Write(string str)
        {
        }

        public string Read(string str)
        {
            return "";
        }

        public string Initialize()
        {
            return "";
        }

        public string GetMyName()
        {
            return "TTG_7637";
        }

        public void SetImpedence(double dR)
        {
        }

        public void SetCarrierFrequency(double dFreq) // in Hz
        {
        }

        public void SetPower(double dPower, string strUnit)
        {
        }

        public void SetACPower(double dPower, string strUnit)
        {
        }

        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }
        public void PowerOff()
        {
            m_stDev.Write("@@B0D200034\r\n");
            bPowerOn = false;
        }

        public void PowerOn()
        {
            m_stDev.Write("@@B0D210035\r\n");
            bPowerOn = true;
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
            return 0;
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
            m_stDev.Write("@@B0D130034\r\n");
        }

        public void SetDCOffset(double dVolt)
        {
        }

        public void Close()
        {
            if (m_stDev.m_dev != null)
                m_stDev.m_dev.Dispose();
            if (m_stDev.m_dev_1 != null)
                m_stDev.m_dev_1.Dispose();
            if (m_stDev.m_dev_2 != null)
                m_stDev.m_dev_2.IO.Close();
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
        }
        public void PowerOn_Port2()
        {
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
            if (strSeqName == "Pulse1")
                DoPulse1(alNames, alAnyWave);
            else if( strSeqName == "Pulse2a" )
                DoPulse2a(alNames, alAnyWave);
            else if (strSeqName == "Pulse3a")
                DoPulse3a(alNames, alAnyWave);
            else if (strSeqName == "Pulse3b")
                DoPulse3b(alNames, alAnyWave);
        }
        public void ARBSync()
        {
        }
        public void Clear()
        {
        }
        public void SetDC_Port2()
        {
        }
        public void SetDCOffset_Port2(double dVolt)
        {
        }
        public bool Online()
        {
            return true;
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
        private void DoPulse1(ArrayList alParmNames, ArrayList alParms)
        {
            m_stDev.Write("@@B0BM04D\r\n");

            string text = "@@Bxx0";
            for (int i = 0; i < alParmNames.Count; i++)
            {
                string name = (string)alParmNames[i];
                string value = (string)alParms[i];
                if (name == "R")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("000");
                }
                else if (name == "LineOn")
                {
                    int val = Convert.ToInt32(value);  // 1表示LineOff，0表示LineOn
                    text += val.ToString();
                    //text += "1";
                }
                else if (name == "VoltageFlag")
                {
                    text += "0";
                }
                else if (name == "PeakSet")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("00000");
                    text += "B";
                }
                else if (name == "None")
                {
                    text += "1C";
                }
                else if (name == "RiseTime")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                    text += "D";
                }
                else if (name == "PulseWidth")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                    text += "E";
                }
                else if (name == "DCCyle")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("00");
                    text += "F";
                }
                else if (name == "CycleTime")
                {
                    double val = Convert.ToDouble(value);
                    text += val.ToString("0.#");
                    text += "N";
                }
                else if (name == "TestCycles")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0000");
                }
            }

            // @@B240 030 1 0 00225B 1C 2D 2E 15F 1N 0060 79

            SetLength(ref text);
            text += GetXor(text);
            m_stDev.Write(text + "\r\n");
        }
        private void DoPulse2a(ArrayList alParmNames, ArrayList alParms)
        {
            m_stDev.Write("@@B0BM14C\r\n");

            string text = "@@Bxx0";
            for (int i = 0; i < alParmNames.Count; i++)
            {
                string name = (string)alParmNames[i];
                string value = (string)alParms[i];
                if (name == "R")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("000");
                }
                else if (name == "LineOn")
                {
                    int val = Convert.ToInt32(value);  // 1表示LineOff，0表示LineOn
                    text += val.ToString();
                    //text += "1";
                }
                else if (name == "VoltageFlag")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString();
                }
                else if (name == "PeakVoltage")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("00000");
                    text += "B";
                }
                else if (name == "PulseWidth")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("00");
                    text += "C";
                }
                else if (name == "RiseTime")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                    text += "D";
                }
                else if (name == "Period")
                {
                    double val = Convert.ToDouble(value);
                    text += val.ToString();
                    text += "N";
                }
                else if (name == "Cycles")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString();
                }
            }
            // @@B200 020 1 1 00150B 50C 3D 5N 0030 7D

            SetLength(ref text);
            text += GetXor(text);
            m_stDev.Write(text + "\r\n");
        }
        private void DoPulse3a(ArrayList alParmNames, ArrayList alParms)
        {
            m_stDev.Write("@@B0BM24F\r\n");

            string text = "@@Bxx0";
            for (int i = 0; i < alParmNames.Count; i++)
            {
                string name = (string)alParmNames[i];
                string value = (string)alParms[i];

                if (name == "R")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("000");
                }
                else if (name == "LineOn")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                }
                else if (name == "VoltageFlag")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                }
                else if (name == "PeakVoltage")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0000");
                    text += "B";
                }
                else if (name == "t4")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString();
                    text += "C";
                }
                else if (name == "t5")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString();
                    text += "D";
                }
                else if (name == "t1")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString();
                    text += "T";
                }
                else if (name == "TestTime")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0000");
                }
            }

            // @@B220 050 1 0 0120B 25C 60D 100T 0300 67

            SetLength(ref text);
            text += GetXor(text);
            m_stDev.Write(text + "\r\n");
        }
        private void DoPulse3b(ArrayList alParmNames, ArrayList alParms)
        {
            m_stDev.Write("@@B0BM34E\r\n");

            string text = "@@Bxx0";
            for (int i = 0; i < alParmNames.Count; i++)
            {
                string name = (string)alParmNames[i];
                string value = (string)alParms[i];

                if (name == "R")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("000");
                }
                else if (name == "LineOn")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                }
                else if (name == "VoltageFlag")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0");
                }
                else if (name == "PeakVoltage")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0000");
                    text += "B";
                }
                else if (name == "t4")
                {
                    var dval = Convert.ToDouble(value);
                    int val = Convert.ToInt32(dval);
                    text += val.ToString();
                    text += "C";
                }
                else if (name == "t5")
                {
                    var dval = Convert.ToDouble(value);
                    int val = Convert.ToInt32(dval);
                    text += val.ToString();
                    text += "D";
                }
                else if (name == "t1")
                {
                    var dval = Convert.ToDouble(value);
                    int val = Convert.ToInt32(dval);
                    text += val.ToString();
                    text += "T";
                }
                else if (name == "TestTime")
                {
                    int val = Convert.ToInt32(value);
                    text += val.ToString("0000");
                }
            }

            // @@B220 050 1 1 0200B 15C 90D 200T 0060 6D

            SetLength(ref text);
            text += GetXor(text);
            m_stDev.Write(text + "\r\n");
        }
        private string GetXor(string text)
        {
            char[] charArr = text.ToCharArray();
            int sum = Convert.ToInt32( charArr[0] );
            for (int i = 1; i < charArr.Length; i++)
            {
                int int1 = Convert.ToInt32(charArr[i]);
                sum = sum ^ int1;
            }
            return sum.ToString( "X2" );
        }
        private void SetLength(ref string text)
        {
            char[] charArr = text.ToCharArray();
            int len = charArr.Length + 4;
            string strLen = len.ToString("X2");
            char[] charLen = strLen.ToCharArray();
            charArr[3] = charLen[0];
            charArr[4] = charLen[1];

            text = new string(charArr);
        }

        public bool IsPowerOn(int iPort)
        {
            return bPowerOn;
        }

        public void SetOffset(double dVolt)
        {
            throw new NotImplementedException();
        }
    }
}
