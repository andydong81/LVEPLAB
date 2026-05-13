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
    public class PBZR2 : SgIf
    {
        public structDev m_stDev;
        private double m_iPulseModulationPeriod = 0.01; // 10 vs
        private double m_iPulseModulationDelay = 0.001; // 1 vs
        private double m_iPulseModulationWidth = 0.001; // 1 vs
        private string dir = Directory.GetCurrentDirectory();
        private string filename;
        private bool InitDone = false;
        Ivi.Visa.Interop.FormattedIO488 m_dev_2;

        public PBZR2(string strAlias)
        {
            m_stDev.m_dev = null;
            Device m_dev;
            string str;
            alCmds = new ArrayList();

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
                    m_stDev.Write("*IDN?");
                    m_stDev.Read("");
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
                    m_stDev.Write("*IDN?");
                    m_stDev.Read("");
                }
                catch (SystemException ex)
                {
                    return;
                }
            }
            else if (strs[0].StartsWith("USB"))
            {
                //string[] strs_1 = strs[1].Split('-');
                //string addr = "Vid_" + strs_1[0] + "&Pid_" + strs_1[1];
                //try
                //{
                //    m_stDev.m_dev_USB = new USBCtrl(addr);
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show(ex.Message);
                //}
                Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
                m_dev_2 = new Ivi.Visa.Interop.FormattedIO488();
                m_dev_2.IO = (Ivi.Visa.Interop.IMessage)rm.Open("USB0::0x0B3E::0x1012::FU004274::INSTR", Ivi.Visa.Interop.AccessMode.NO_LOCK, 2000, "");
                m_dev_2.IO.TerminationCharacterEnabled = false;
                m_dev_2.IO.SendEndEnabled = true;
                m_dev_2.IO.SetAttribute(1073676342, 0);
                m_dev_2.IO.Timeout = 5000;
                m_dev_2.IO.WriteString("*IDN?\n");
                str = m_dev_2.ReadString();
                //m_dev_2.IO.WriteString("G2REMOTE\r");
                m_stDev.m_dev_2 = m_dev_2;
            }
        }


        bool bAllowRead = false;
        private void WriteStringToUSB(string str)
        {
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(str);
            byte[] newbytes = new byte[65];
            for (int i = 0; i < newbytes.Length; i++)
                newbytes[i] = 0xFF;

            newbytes[0] = 0x00;
            newbytes[1] = 0x0C;
            for (int i = 0; i < bytes.Length; i++)
                newbytes[i + 2] = bytes[i];

            m_stDev.Write(newbytes);
            if (!str.StartsWith("*CLRQUE"))
                bAllowRead = true;
        }

        private string GetStringFromUSB()
        {
            if (!bAllowRead)
                return "You should send a command first";

            byte[] bytes = m_stDev.ReadByteArray(65);
            byte[] newbytes = new byte[bytes.Length - 2];
            for (int i = 0; i < newbytes.Length; i++)
                newbytes[i] = bytes[i + 2];

            bAllowRead = false;
            return System.Text.Encoding.ASCII.GetString(newbytes);
        }
        private void Write(ArrayList al)
        {
            for (int i = 0; i < al.Count; i++)
                m_stDev.Write((string)al[i]);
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
                //m_stDev.Write("*RST");
                //m_stDev.Write("C1:BSWV WVTP,SINE");
                //m_stDev.Write("C1:MDWV STATE,OFF");
                //m_stDev.Write("C2:BSWV WVTP,PULSE");
                //m_stDev.Write("C2:BSWV AMP,20");
                bPM = false;
                bAM = false;
                InitDone = true;
                //Write("*IDN?");
                m_stDev.Write("FUNC:MODE CV");
                m_stDev.Write("FUNC:SOURCE INT");
                m_stDev.Write("*IDN?");
                string str = m_stDev.Read("");
                //Read("*IDN?");
                return str;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "";
        }

        public void SetImpedence(double dR)
        {
            
        }

        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            m_stDev.Write( "FREQ " + (Convert.ToInt32(dFreq * 1000000)).ToString() );
            //double freq = dFreq * 1000000;
            //WriteStringToUSB("FREQ " + freq.ToString());
        }

        public void SetPower(double dPower, string unit)
        {
            //double amp = 0;

            //if (unit.StartsWith("dBm"))
            //{
            //    amp = Math.Pow(10, (dPower + 107 - 120) / 20) * 2.828;
            //}
            //else
            //    amp = dPower * 2.828;

            //m_stDev.Write("C1:BSWV AMP," + amp.ToString());
        }

        public void SetACPower(double dPower, string unit)
        {
            //double amp = 0;

            //if (unit.StartsWith("dBm"))
            //{
            //    amp = Math.Pow(10, (dPower + 107 - 120) / 20) * 2.828;
            //}
            //else
            //    amp = dPower * 2.828;

            m_stDev.Write("VOLT:AC " + dPower.ToString());
        }

        public void SetPower(double dPower)
        {
            //double amp = Math.Pow(10, (dPower + 107 - 120) / 20) * 2.828;
            //m_stDev.Write("C1:BSWV AMP," + amp.ToString());
        }

        public void SetPowerInt(int iPower)
        {
            //double amp = Math.Pow(10, (iPower + 107 - 120) / 20) * 2.828;
            //m_stDev.Write("C1:BSWV AMP," + amp.ToString());
        }

        public void PowerOff()
        {
            //m_stDev.Write("C1:OUTP OFF");
            // m_stDev.Write("C2:OUTP OFF");
            m_stDev.Write("OUTP OFF");
        }

        public void PowerOn()
        {
            //m_stDev.Write("C1:OUTP ON");
            //if (bPM)
            //    m_stDev.Write("C2:OUTP ON");
            m_stDev.Write("OUTP ON");
            //WriteStringToUSB("OUTP ON");
        }


        public void SetNoneModulation()
        {
            /*if (bPM || bAM)
            {
                m_stDev.Write("C1:MDWV STATE,OFF");
                bPM = false;
                bAM = false;
            }*/
        }

        public void SetOuterModulatioin()
        {
        }

        private void TurnOffModu()
        {
            bAM = false;
            bPM = false;
            m_stDev.Write("C1:MDWV STATE,OFF");
        }

        bool bAM, bPM;
        public void SetAM(string strShape, double dModuFreq, int iDepth, double dFactor, double dDoublePulseDelay, double dDoublePulseWidth, string strPulseTrainName, ArrayList alAnywave)
        {
            // TurnOffModu();


        }

        private bool ModuOn()
        {
            m_stDev.Write("C1:MDWV?");
            string text = m_stDev.Read("");
            if (text.Contains("STATE,ON"))
                return true;
            else
                return false;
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
            return 1.0;
        }

        public bool GetCorrectResponse()
        {
            return true;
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

        public void SetFreqSweep(double dFreq1, double dFreq2, double dTime, bool bLog, string strWaveForm)
        {
        }

        public void StopFreqSweep()
        {
        }
        private ArrayList alCmds;
        public void SetDC()
        {
            //ArrayList al = Utils.FindCmds("SetDC", alCmds);
            Write("C1:BSWV WVTP,DC\r");
        }

        public void StartFreqSweep()
        {
        }

        public void SetDCOffset(double dVolt)
        {
            //ArrayList al = Utils.FindCmds("SetDCOffset", alCmds);
            //Utils.Replace(al, "VAL", dVolt.ToString());
            //Write("C1:BSWV WVTP,DC\r");
            //Write("C1:BSWV OFST," + dVolt.ToString() + "\r");

            m_stDev.Write("VOLT " + dVolt.ToString());
            //Write(al);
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
            // m_stDev.Write("C1:OUTP OFF");
            m_stDev.Write("C2:OUTP OFF");
        }
        public void PowerOn_Port2()
        {
            m_stDev.Write("C2:OUTP ON");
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
            m_stDev.Write("*RST");
        }
        public void SetDC_Port2()
        {
            Write("C2:BSWV WVTP,DC\r");
        }
        public void SetDCOffset_Port2(double dVolt)
        {
            Write("C2:BSWV WVTP,DC\r");
            Write("C2:BSWV OFST," + dVolt.ToString() + "\r");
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
        public void SetTSPower(double power)
        {
        }
        public void SetPulseEdge(int iPort, double dLeading, double dTrail)
        {
        }
        public void SetTestID(string text)
        {
        }
        public void SetPolarity(bool bNormal)
        {
        }
        public void SetPolarity_Port2(bool bNormal)
        {
        }
        public void SetImpedence_Port2(double dR)
        {
        }
        public void SetACPower_Port2(double dLevel, string strUnit)
        {
        }
        public string Query(string str)
        {
            return "";
        }
        public void SetFreqSweep(double dFreq1, double dFreq2, double dTime, bool bLog, string strWaveForm, double dDutycyle)
        {
        }
        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
        }
        public string GetMyName()
        {
            return "PBZR2";
        }



        public void SetOffset(double dVolt)
        {
            throw new NotImplementedException();
        }
    }
}
