using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Collections;
using System.Diagnostics;
//using Ivi.Visa.Interop;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using DriverIf;

namespace AMPLIFIER
{
    public class LogicAMPL : AmplifierIf
    {
        public structDev m_stDev = new structDev();
        bool bON = false;
        public LogicAMPL(string strAlias)
        {
        }

        public string Online()
        {
            return Initialize();
        }

        public void Close()
        {
        }

        public string Initialize()
        {
            return "";
        }

        public string Initialize(int iPort)
        {
            return "";
        }

        public string GetMyName()
        {
            return "Logic Amplifier";
        }

        public void PowerOn()
        {
            bON = true;
        }

        public void PowerOff()
        {
            bON = false;
        }

        public string GetTemprature()
        {
            return "35.2";
        }

        private bool bOverCurrent = false;
        private bool bOverTempr = false;
        public string GetStatus()
        {
            if (bON)
                return "OK";
            else
                return "OFF";
        }

        public bool OverCurrent()
        {
            return bOverCurrent;
        }

        public bool OverTempr()
        {
            return bOverTempr;
        }

        public bool SystemOK()
        {
            return true;
        }

        public bool IsInterLock()
        {
            return false;
        }

        public void SetFileName(string filename)
        {
        }

        public void Write(string str)
        {
            try
            {
                m_stDev.Write(str);
            }
            catch
            {
            }
        }

        public string Read(string str)
        {
            try
            {
                return m_stDev.Read(str);
            }
            catch
            {
            }

            return "Read failed";
        }
    }
}
