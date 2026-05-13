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
using System.IO.Ports;

namespace SGDRV
{
    public class NSG5500 : SgIf
    {
        public structDev m_stDev;
        System.Threading.Thread thread1;
        System.Threading.Semaphore sem1;

        public NSG5500(string strAlias)
        {
            m_stDev.m_dev = null;
            Device m_dev;

            sem1 = new System.Threading.Semaphore(0, 1);
            sem1.Release();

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
                    m_stDev.Write("*IDN?\r");
                    m_stDev.Read("");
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
                        m_dev_2.IO.WriteString("*IDN?\r");
                        m_dev_2.ReadString();
                        //m_dev_2.IO.WriteString("G2REMOTE\r");
                        m_stDev.m_dev_2 = m_dev_2;
                    }
                    else
                    {
                        m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                        m_stDev.m_dev_1.DefaultBufferSize = 1024 * 1024;
                        m_stDev.m_dev_1.Timeout = 20000;
                        m_stDev.m_dev_1.Write("*IDN?\r");
                        m_stDev.m_dev_1.ReadString();
                    }
                }
                catch (SystemException ex)
                {
                    m_stDev.m_dev_1 = null;
                    return;
                }
            }
            else if (strs[0].StartsWith("RS232"))
            {
                try
                {
                    string strComPort = strs[1];
                    string strBaudRate = strs[2];
                    m_stDev.sp = new SerialPort(strComPort, Convert.ToInt32(strBaudRate));
                    m_stDev.sp.Open();
                }
                catch (Exception ex)
                {
                    m_stDev.sp = null;
                    MessageBox.Show(ex.Message);
                    return;
                }
            }

            thread1 = new System.Threading.Thread(pollFunc);
            thread1.Start();
        }

        private void pollFunc()
        {
            bool bInitDone = false;

            while (true)
            {
                sem1.WaitOne();
                m_stDev.Write(":SYST:ERR?\r");
                System.Threading.Thread.Sleep(50);
                m_stDev.Read("");
                sem1.Release();
                System.Threading.Thread.Sleep(2000);

                /*if (!bInitDone)
                {
                    sem1.WaitOne();
                    m_stDev.Write("OUTP:OFFS OFF\r");
                    m_stDev.Write("MDEB:AUTO ON");
                    sem1.Release();
                    bInitDone = true;
                }*/
            }
        }

        public string GetMyName()
        {
            return "NSG5500";
        }

        public void Write(string str)
        {
            m_stDev.Write(str);
        }

        public string Read(string str)
        {
            return m_stDev.Read(str);
        }
        public string Query(string str)
        {
            sem1.WaitOne();
            m_stDev.Write(str);
            System.Threading.Thread.Sleep(50);
            string result = m_stDev.Read("");
            sem1.Release();
            return result;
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
        }

        public void PowerOn()
        {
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
            for (int i = 0; i < alAnywave.Count; i++)
            {
                string command = (string)alAnywave[i];
                if (command.Contains("?"))
                {
                    sem1.WaitOne();
                    Write(command);
                    System.Threading.Thread.Sleep(50);
                    Read("");
                    System.Threading.Thread.Sleep(50);
                    sem1.Release();
                }
                else
                {
                    sem1.WaitOne();
                    Write(command);
                    System.Threading.Thread.Sleep(50);
                    sem1.Release();
                }
            }

            System.Threading.Thread.Sleep(50);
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

        public void SetDCOffset(double dVolt)
        {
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
                m_stDev.Write("*IDEN?\r");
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
