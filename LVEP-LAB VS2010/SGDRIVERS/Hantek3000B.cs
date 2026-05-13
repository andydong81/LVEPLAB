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
    public class Hantek3000B : SgIf
    {
        public structDev m_stDev;
        bool bCWPulse = false;
        double dCWPulseFactor = 50;

        public Hantek3000B(string strAlias)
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
                    m_stDev.m_dev_1.DefaultBufferSize = 10 * 1024 * 1024;
                    m_stDev.m_dev_1.Write("*IDN?");
                    m_stDev.m_dev_1.ReadString();
                }
                catch
                {
                    return;
                }
            }
            else if (strs[0].StartsWith("COM"))
            {
                //m_stDev.sp = new System.IO.Ports.SerialPort("COM?");
            }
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
                m_stDev.Write("SOUR1:FUNC SIN");
                bCWPulse = false;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "";
        }
        public string GetMyName()
        {
            return "Hantek3000B";
        }

        public void SetImpedence(double dR)
        {
            //手册中未提供设置阻抗的命令，AWG有两种阻抗：50Ω和100Ω
        }

        double dCarrierFrequency = 0;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            string prefix = "SOUR1:";

            if (Math.Equals(dFreq, 0.0))
            {
                m_stDev.Write(prefix + "FUNC DC");
                dCarrierFrequency = 0;
            }
            else
            {
                if (bCWPulse)
                {
                    m_stDev.Write(prefix + "FUNC PULS");
                    m_stDev.Write(prefix + "FREQ " + (dFreq/1000000).ToString());
                    double dTime = 1.0 / dFreq / 1000000.0;
                    double dWidth = dTime * dCWPulseFactor / 100.0;
                    m_stDev.Write(prefix + "PULSe:WIDTh " + dWidth.ToString());
                }
                else
                {
                    dFreq *= 1000000.0;
                    m_stDev.Write(prefix + "FREQ " + dFreq.ToString());
                }
                dCarrierFrequency = dFreq;
            }
        }

        public void SetPulseEdge(int iPort, double dLeading, double dTrail)
        {
            string prefix = "SOUR" + (iPort+1) + ":";
            m_stDev.Write( prefix + "FUNC:PULS:TRAN:LEAD " + dLeading.ToString());
            m_stDev.Write(prefix + "FUNC:PULS:TRAN:TRA " + dTrail.ToString());
        }

        public void SetCarrierFrequency_Port2(double dFreq) // in Hz
        {
        }

        public void SetPower(double dPower, string strUnit)
        {
            double dVpp = 0;
            if( strUnit == "V" )
                dVpp = dPower * 2.828;
            else if( strUnit == "Vpp" )
                dVpp = dPower;

            m_stDev.Write("SOUR1:VOLT " + dVpp.ToString());
        }
        public void SetACPower(double dPower, string strUnit)
        {
            double dVpp = 0;
            if (strUnit == "V")
                dVpp = dPower * 2.828;
            else if (strUnit == "Vpp")
                dVpp = dPower;

            m_stDev.Write("SOUR1:VOLT " + dVpp.ToString());
        }
        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }
        public void SetPower_Port2(double dPower, string strUnit)
        {
        }

        public void PowerOff()
        {
            m_stDev.Write("OUTPUT1 ON\r");
        }
        public void PowerOff_Port2()
        {
            m_stDev.Write("OUTPUT2 ON\r");
        }

        public void PowerOn()
        {
            m_stDev.Write("OUTPUT1 ON\r");
        }

        public void PowerOn_Port2()
        {
            m_stDev.Write("OUTPUT2 ON\r");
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

        public void ClearNonVolatile(int iPort)
        {
        }

        private double GetSampleRate(double dFreq, int iSampleNum)
        {
            return 0;
        }

        public double SetAnywave(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            return 0.0;
        }
        public double SetAnywave_Port2(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            return 0.0;
        }

        private void DownloadData( string name, string str, int iPort )
        {
        }

        private void Copy2NonVolatile(string name, int iPort)
        {
        }

        private void UseArb(string name, int iPort)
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

        double dDCOffset = 0;
        public void SetDCOffset(double dVolt)
        {
            dDCOffset = dVolt;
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

        //注意：任意波形名称应小写
        public void SetSequence(string strSeqName, 
                                double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                                ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
        }
        public void SetSequence_Port2(string strSeqName,
                        double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                        ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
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
            return true;
        }
        public void SetCWPulse(double dFactor)
        {
            m_stDev.Write("*CLS");
            m_stDev.Write("SOUR1:FUNC PULS");
            dCWPulseFactor = dFactor;
            bCWPulse = true;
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


        public void SetOffset(double dVolt)
        {
            throw new NotImplementedException();
        }
    }
}
