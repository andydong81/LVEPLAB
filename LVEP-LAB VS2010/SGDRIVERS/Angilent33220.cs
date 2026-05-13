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
    public class Angilent33220A : SgIf
    {
        public structDev m_stDev;
        bool bCWPulse = false;
        double dCWPulseFactor = 50;

        public Angilent33220A(string strAlias)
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
                m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                try
                {
                    m_stDev.m_dev_1.DefaultBufferSize = 1024 * 1024;
                    m_stDev.m_dev_1.Timeout = 20000;
                    m_stDev.m_dev_1.Write("*CLS");
                    m_stDev.m_dev_1.Write("*RST");

                }
                catch (SystemException ex)
                {
                    return;
                }
            }

            m_stDev.Write("VOLT:UNIT DBM");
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
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "";
        }

        public string GetMyName()
        {
            return "Angilent33220A";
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
                m_stDev.Write("FUNC DC");
            }
            else
            {
                if (bCWPulse)
                {
                    double dTime = 1.0 / dFreq / 1000000.0;
                    m_stDev.Write("PULSe:PERiod " + dTime.ToString());
                    double dWidth = dTime * dCWPulseFactor / 100.0;
                    m_stDev.Write("PULSe:WIDTh " + dWidth.ToString());
                }
                else
                {
                    dFreq *= 1000000.0;
                    m_stDev.Write("FREQ " + dFreq.ToString() + " Hz");
                }
            }
            dCurFreq = dFreq;
        }

        public void SetPower(double dPower, string strUnit)
        {
            if (dCurFreq != 0.0)
            {
                SetDCOffset(0);
                if (strUnit.EndsWith("dBm"))
                {
                    m_stDev.Write("VOLT:UNIT DBM");
                    m_stDev.Write("VOLT " + dPower.ToString());

                    //double dmW = Math.Pow(10, dPower / 10);
                    //double dW = dmW / 1000;
                    //double dV = Math.Sqrt(dW * 50);
                    //m_stDev.Write("VOLT:UNIT VRMS");
                    //m_stDev.Write("VOLT " + dV.ToString());
                }
                else if (strUnit == "VPP")
                {
                    m_stDev.Write("VOLT:UNIT VPP");
                    m_stDev.Write("VOLT " + dPower.ToString());
                }
                else if (strUnit == "VOLT")
                {
                    m_stDev.Write("VOLT:UNIT V");
                    m_stDev.Write("VOLT " + dPower.ToString());
                }
                else
                {
                    m_stDev.Write("VOLT:UNIT VRMS");
                    m_stDev.Write("VOLT " + dPower.ToString());
                }
            }
            else
            {
                double dVolt = 0;
                if (strUnit.EndsWith("dBm"))
                {
                    double dDBUV = dPower + 107;
                    dVolt = Math.Pow(10, dDBUV / 20) / 1000000;
                }
                else if (strUnit == "VPP")
                {
                    dVolt = dPower / 2;
                }
                else if (strUnit == "VOLT")
                {
                    dVolt = dPower;
                }
                else
                {
                    dVolt = dPower;
                }
                SetDCOffset(dVolt);
            }
        }

        public void SetACPower(double dPower, string strUnit)
        {
            SetDCOffset(0);
            if (strUnit.EndsWith("dBm"))
            {
                m_stDev.Write("VOLT:UNIT DBM");
                m_stDev.Write("VOLT " + dPower.ToString());

                //double dmW = Math.Pow(10, dPower / 10);
                //double dW = dmW / 1000;
                //double dV = Math.Sqrt(dW * 50);
                //m_stDev.Write("VOLT:UNIT VRMS");
                //m_stDev.Write("VOLT " + dV.ToString());
            }
            else if (strUnit == "VPP")
            {
                m_stDev.Write("VOLT:UNIT VPP");
                m_stDev.Write("VOLT " + dPower.ToString());
            }
            else if (strUnit == "VOLT")
            {
                m_stDev.Write("VOLT:UNIT V");
                m_stDev.Write("VOLT " + dPower.ToString());
            }
            else
            {
                m_stDev.Write("VOLT:UNIT VRMS");
                m_stDev.Write("VOLT " + dPower.ToString());
            }
        }

        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }
        public void PowerOff()
        {
            m_stDev.Write("STAT:PRES");
            m_stDev.Write("OUTP:STAT OFF");
        }

        public void PowerOn()
        {
            m_stDev.Write("OUTP:STAT ON");
        }

        public void SetDC()
        {
            m_stDev.Write("FUNC DC");
        }

        public void SetNoneModulation()
        {
            m_stDev.Write("AM:STAT OFF");
            bCWPulse = false;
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
                //m_stDev.Write("AM:DEPT " + iFactor.ToString());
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
            double dMax = -1000.0;
            double dMin = 1000.0;
            ArrayList al = new ArrayList();
            for (int i = 0; i < alAnywave.Count; i++)
            {
                double dVal = (double)alAnywave[i];
                if (dMin > dVal)
                    dMin = dVal;
                if (dMax < dVal)
                    dMax = dVal;
                al.Add(dVal);
            }
            for (int i = 0; i < al.Count; i++)
            {
                double dVal = (double)al[i];
                al.Add(dVal / dMax);
            }

            SetAnywave(al, dMax, dMin, "ANYWAVE");
        }

        public double SetAnywave(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            dMax = Math.Max(Math.Abs(dMax), Math.Abs(dMin));
            string[] strs = new string[alAnywave.Count];
            for (int i = 0; i < strs.Length; i++)
            {
                double dVal = (double)alAnywave[i];
                strs[i] = (dVal / dMax).ToString("###0.00");
            }

            m_stDev.Write("OUTPut:LOAD INF");
            SetDCOffset(0);
            DownloadData(String.Join(",", strs));
            Copy2NonVolatile(name);
            UseArb(name);
            return dMax;
        }

        private void DownloadData(string str)
        {
            m_stDev.Write("DATA VOLATILE," + str);
        }

        private void Copy2NonVolatile(string name)
        {
            m_stDev.Write("DATA:COPY " + name + ", VOLATILE");
        }

        private void UseArb(string name)
        {
            m_stDev.Write("FUNC:USER " + name);
            m_stDev.Write("FUNC:SHAP USER");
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
                m_stDev.Write("SWE:SPAC LIN");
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
            m_stDev.Write("FUNC DC");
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
            m_stDev.Write("DATA:VOL:CLE");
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
            m_stDev.Write("*CLS");
            m_stDev.Write("FUNC PULSE");
            dCWPulseFactor = dFactor;
            bCWPulse = true;
        }

        public void SetPolarity(bool bNormal)
        {
            if (bNormal)
                m_stDev.Write("OUTP1:POL NORM");
            else
                m_stDev.Write("OUTP1:POL INV");
        }
        public void SetPolarity_Port2(bool bNormal)
        {
            if (bNormal)
                m_stDev.Write("OUTP2:POL NORM");
            else
                m_stDev.Write("OUTP2:POL INV");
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
            m_stDev.Write("OUTPut:LOAD 50");
            m_stDev.Write("VOLT:OFFS " + dVolt.ToString());
        }
    }
}
