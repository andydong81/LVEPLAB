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
    public class SGGeneric : SgIf
    {
        public structDev m_stDev;
        private ArrayList alCmds;

        public SGGeneric(string strAlias)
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
                catch (SystemException ex)
                {
                    return;
                }
            }
        }
        public string GetMyName()
        {
            return "SGGeneric";
        }

        public void SetFileName(string filename)
        {
            try
            {
                alCmds = new ArrayList();
                StreamReader sr = new StreamReader( filename );
                string text = sr.ReadLine();
                while (text != null)
                {
                    alCmds.Add(text);
                    text = sr.ReadLine();
                }
                sr.Close();
            }
            catch
            {
                MessageBox.Show("Command file not found");
                return;
            }

            try
            {
                ArrayList al = Utils.FindCmds("SetUnit", alCmds);
                Utils.Replace(al, "VAL", "DBM");
                Write(al);
            }
            catch
            {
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

        private void Write(ArrayList al)
        {
            for (int i = 0; i < al.Count; i++)
                m_stDev.Write((string)al[i]);
        }

        public string Initialize()
        {
            try
            {
                ArrayList al = Utils.FindCmds("Initialize", alCmds);
                Write(al);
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
            dFreq *= 1000000.0;
            ArrayList al = Utils.FindCmds("SetCarrierFrequency", alCmds);
            Utils.Replace(al, "VAL", (Convert.ToInt32(dFreq)).ToString());
            Write(al);
        }

        public void SetPower(double dPower, string strUnit)
        {
            ArrayList al = Utils.FindCmds("SetUnit", alCmds);
            if (strUnit.EndsWith("dBm"))
            {
                Utils.Replace(al, "VAL", "DBM");
                Write(al);
                al = Utils.FindCmds("SetPower", alCmds);
                Utils.Replace(al, "VAL", dPower.ToString(""));
                Write(al);
            }
            else
            {
                Utils.Replace(al, "VAL", "VRMS");
                Write(al);
                al = Utils.FindCmds("SetPower", alCmds);
                double dVolt = Utils.GetVolt(dPower, strUnit);
                Utils.Replace(al, "VAL", dVolt.ToString(""));
                Write(al);
            }
        }

        public void SetACPower(double dPower, string strUnit)
        {
            ArrayList al = Utils.FindCmds("SetUnit", alCmds);
            if (strUnit.EndsWith("dBm"))
            {
                Utils.Replace(al, "VAL", "DBM");
                Write(al);
                al = Utils.FindCmds("SetPower", alCmds);
                Utils.Replace(al, "VAL", dPower.ToString(""));
                Write(al);
            }
            else
            {
                Utils.Replace(al, "VAL", "VRMS");
                Write(al);
                al = Utils.FindCmds("SetPower", alCmds);
                double dVolt = Utils.GetVolt(dPower, strUnit);
                Utils.Replace(al, "VAL", dVolt.ToString(""));
                Write(al);
            }
        }

        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }

        public void PowerOff()
        {
            ArrayList al = Utils.FindCmds("PowerOff", alCmds);
            Write(al);
        }

        public void PowerOn()
        {
            ArrayList al = Utils.FindCmds("PowerOn", alCmds);
            Write(al);
        }

        public void SetDC()
        {
            ArrayList al = Utils.FindCmds("SetDC", alCmds);
            Write(al);
        }

        public void SetNoneModulation()
        {
            ArrayList al = Utils.FindCmds("NoneModulation", alCmds);
            Write(al);
        }

        public void SetOuterModulatioin()
        {
        }

        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
            if (strShape == "Sine")
            {
                ArrayList al = Utils.FindCmds("AMSine", alCmds);
                Write(al);
                al = Utils.FindCmds("AMFrequency", alCmds);
                Utils.Replace( al, "VAL", (Convert.ToInt32(dModuFreq * 1000.0)).ToString() );
                Write( al );
                al = Utils.FindCmds("AMDepth", alCmds);
                Utils.Replace( al, "VAL", iDepth.ToString() );
                Write( al );
                al = Utils.FindCmds("AMON", alCmds);
                Write( al );
            }
            else if (strShape == "Pulse")
            {
                ArrayList al = Utils.FindCmds("AMPulse", alCmds);
                Write(al);
                al = Utils.FindCmds("AMFrequency", alCmds);
                Utils.Replace(al, "VAL", (Convert.ToInt32(dModuFreq * 1000.0)).ToString());
                Write(al);
                al = Utils.FindCmds("AMDepth", alCmds);
                Utils.Replace(al, "VAL", iFactor.ToString());
                Write(al);
                al = Utils.FindCmds("AMON", alCmds);
                Write(al);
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
                al.Add( dVal );
            }
            for (int i = 0; i < al.Count; i++)
            {
                double dVal = (double)al[i];
                al.Add(dVal/dMax);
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

            DownloadData(String.Join(",", strs));
            Copy2NonVolatile( name);
            UseArb(name);
            return dMax;
        }

        private void DownloadData( string str )
        {
            ArrayList al = Utils.FindCmds("DownloadArb", alCmds);
            Utils.Replace( al, "VAL", str );
            Write( al );
        }

        private void Copy2NonVolatile(string name)
        {
            ArrayList al = Utils.FindCmds("Copy2NonVolatile", alCmds);
            Utils.Replace( al, "VAL", name );
            Write( al );
        }

        private void UseArb(string name)
        {
            ArrayList al = Utils.FindCmds("UseArb", alCmds);
            Utils.Replace(al, "VAL", name);
            Write(al);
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
            ArrayList al = Utils.FindCmds("FreqSweep", alCmds);
            Utils.Replace(al, "VAL1", dFreq1.ToString());
            Utils.Replace(al, "VAL2", dFreq2.ToString());
            Utils.Replace(al, "VAL3", dTime.ToString());
            Write(al);
        }

        public void StartFreqSweep()
        {
            ArrayList al = Utils.FindCmds("StartFreqSweep", alCmds);
            Write(al);
        }

        public void StopFreqSweep()
        {
            ArrayList al = Utils.FindCmds("StopFreqSweep", alCmds);
            Write(al);
        }

        public void SetDCOffset(double dVolt)
        {
            ArrayList al = Utils.FindCmds("SetDCOffset", alCmds);
            Utils.Replace(al, "VAL", dVolt.ToString());
            Write(al);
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
