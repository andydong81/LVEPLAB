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
//using Ivi.Visa.Interop;

namespace SGDRV
{
    public class RS_HMF2525 : SgIf
    {
        public structDev m_stDev;

        public RS_HMF2525(string strAlias)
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
                catch (SystemException ex)
                {
                    m_dev = null;
                    return;
                }
            }
            else if (strs[0].StartsWith("LAN"))
            {
                m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                try
                {
                    m_stDev.m_dev_1.DefaultBufferSize = 1024 * 1024;
                    m_stDev.m_dev_1.Write("*CLS");
                    m_stDev.m_dev_1.Write("*RST");

                }
                catch
                {
                    return;
                }
            }

            m_stDev.Write("VOLT:UNIT DBM");
        }
        public string GetMyName()
        {
            return "RS_HMF2525";
        }

        public void Write(string str)
        {
            m_stDev.Write(str);
        }

        public string Read(string str)
        {
            return m_stDev.Read(str);
        }

        public string Initialize()
        {
            try
            {
                m_stDev.Write("*CLS");
                m_stDev.Write("*RST");
                m_stDev.Write("FUNC SIN");
                m_stDev.Write("VOLT:UNIT DBM");
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "";
        }

        public void SetImpedence(double dR)
        {
            if (dR <= 10000.0)
                m_stDev.Write("OUTPut:LOAD " + dR.ToString());
            else
                m_stDev.Write("OUTPut:LOAD INF");
        }

        double dCurFreq = 0.0;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            if (Math.Equals(dFreq, 0.0))
            {
            // Not supported by the instrument
            }
            else
            {
                m_stDev.Write("FUNC SIN");
                dFreq *= 1000000.0;
                m_stDev.Write("FREQ " + dFreq.ToString() + " Hz");
            }
            dCurFreq = dFreq;
        }

        public void SetPower(double dPower, string strUnit)
        {
            if (dCurFreq != 0.0)
            {
                if (strUnit.EndsWith("dBm"))
                {
                    //m_stDev.Write("VOLT:UNIT DBM");  !!! 执行该语句会导致信号幅度变成0.66dBm
                    m_stDev.Write("VOLT " + dPower.ToString());
                }
                else if (strUnit == "VPP")
                {
                    //Not supported
                }
                else if (strUnit == "VOLT")
                {
                    dPower *= 1.414;
                    //m_stDev.Write("VOLT:UNIT VOLT");
                    m_stDev.Write("VOLT " + dPower.ToString());
                }
                else
                {
                    dPower *= 1.414;
                    //m_stDev.Write("VOLT:UNIT VOLT");
                    m_stDev.Write("VOLT " + dPower.ToString());
                }
            }
            else
            {
                // Not supported
            }
        }

        public void SetACPower(double dPower, string strUnit)
        {
            if (strUnit.EndsWith("dBm"))
            {
                //m_stDev.Write("VOLT:UNIT DBM");  !!! 执行该语句会导致信号幅度变成0.66dBm
                m_stDev.Write("VOLT " + dPower.ToString());
            }
            else if (strUnit == "VPP")
            {
                //Not supported
            }
            else if (strUnit == "VOLT")
            {
                dPower *= 1.414;
                //m_stDev.Write("VOLT:UNIT VOLT");
                m_stDev.Write("VOLT " + dPower.ToString());
            }
            else
            {
                dPower *= 1.414;
                //m_stDev.Write("VOLT:UNIT VOLT");
                m_stDev.Write("VOLT " + dPower.ToString());
            }
        }

        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }
        public void PowerOff()
        {
            m_stDev.Write("OUTP OFF");
        }

        public void PowerOn()
        {
            m_stDev.Write("OUTP ON");
        }

        public void SetDC()
        {
            // Not supported
        }

        public void SetNoneModulation()
        {
            m_stDev.Write("AM:STAT OFF");
        }

        public void SetOuterModulatioin()
        {
        }

        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
            if (strShape == "Sine")
            {
                m_stDev.Write("AM:INT:FUNC SIN");
                m_stDev.Write("AM:INT:FREQ " + (Convert.ToInt32(dModuFreq * 1000.0)).ToString());
                m_stDev.Write("AM:DEPT " + iDepth.ToString());
                m_stDev.Write("AM:STAT ON");
            }
            else if (strShape == "Pulse")
            {
                m_stDev.Write("AM:INT:FUNC SQU");
                m_stDev.Write("AM:INT:FREQ " + (Convert.ToInt32(dModuFreq * 1000.0)).ToString());
                m_stDev.Write("AM:DEPT 100");
                m_stDev.Write("AM:STAT ON");
            }
            else if (strShape == "Anywave")
            {
            }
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
            try
            {
                m_stDev.Write("*OPC?");
            }
            catch
            {
                return false;
            }
            string result = m_stDev.Read("");
            if (result.Equals("1\n"))
                return true;
            return false;
        }

        public void SetFreqSweep(double dFreq1, double dFreq2, double dTime, bool bLog, string strWaveForm, double dDutyCycle)
        {
            dFreq1 *= 1000000.0;
            dFreq2 *= 1000000.0;

            m_stDev.Write("*RST");
            if (strWaveForm == "SINE")
                m_stDev.Write("FUNC SIN");
            else if (strWaveForm == "SQUARE")
                m_stDev.Write("FUNC SQU");
            m_stDev.Write("SWE:TIME " + dTime.ToString());
            m_stDev.Write("FREQ:STAR " + dFreq1.ToString());
            m_stDev.Write("FREQ:STOP " + dFreq2.ToString());
            if (bLog)
                m_stDev.Write("SWE:SPAC LOG");
            else
                m_stDev.Write("SWE:SPC LIN");
        }

        public void StartFreqSweep()
        {
            m_stDev.Write("SWE:STAT ON");
        }

        public void StopFreqSweep()
        {
            m_stDev.Write("SWE:STAT OFF");
        }

        public void SetDCOffset(double dVolt)
        {
            m_stDev.Write("OUTPut:LOAD 50");
            m_stDev.Write("VOLT:OFFS " + dVolt.ToString());
        }

        public void Close()
        {
            if (m_stDev.m_dev != null)
                m_stDev.m_dev.Dispose();
            if (m_stDev.m_dev_1 != null)
            {
                if (m_stDev.m_dev_1 != null)
                    m_stDev.m_dev_1.Dispose();
            }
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
        }
        public void ARBSync()
        {
        }
        public void Clear()
        {
            m_stDev.Write("*CLS");
            m_stDev.Write("*RST");
        }
        public void SetDC_Port2()
        {
        }
        public void SetDCOffset_Port2(double dVolt)
        {
        }
        public bool Online()
        {
            try
            {
                m_stDev.Write("*IDN?");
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
            if (bNormal)
            {
            }
            else
            {
            }
        }
        public void SetPolarity_Port2(bool bNormal)
        {
            if (bNormal)
            {
            }
            else
            {
            }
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


        public void SetOffset(double dVolt)
        {
            throw new NotImplementedException();
        }
    }
}
