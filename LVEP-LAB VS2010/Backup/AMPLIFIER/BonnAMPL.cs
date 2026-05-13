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
using Ivi.Visa.Interop;

namespace AMPLIFIER
{
    public class BonnAMPL : AmplifierIf
    {
        public structDev m_stDev = new structDev();

        public BonnAMPL(string strAlias)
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
                    m_stDev.Write("*RST\n");
                }
                catch (SystemException ex)
                {
                    m_dev = null;
                    return;
                }
            }
            else if (strs[0].StartsWith("LAN"))
            {
#if false
                m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                try
                {
                    m_stDev.m_dev_1.SendEndEnabled = false;
                    m_stDev.m_dev_1.DefaultBufferSize = 1024 * 1024;
                    m_stDev.m_dev_1.Write("*RST\n");
                }
                catch (SystemException ex)
                {
                    return;
                }
#else
                try
                {
                    m_stDev.m_dev_2 = new FormattedIO488Class();
                    Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
                    m_stDev.m_dev_2.IO = (IMessage)rm.Open(strs[1], AccessMode.NO_LOCK, 3000, "");
                    m_stDev.m_dev_2.IO.SetAttribute(1073676342, 0);
                    m_stDev.m_dev_2.IO.WriteString("*RST\n");
                }
                catch
                {
                    return;
                }
#endif
            }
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
            try
            {
                m_stDev.Write("*IDN?\n");
                m_stDev.Read("");
                return "";
            }
            catch
            {
            }

            return "Bonn amplifier initialize failed";
        }

        public string Initialize(int iPort)
        {
            try
            {
                m_stDev.Write("*IDN?\n");
                m_stDev.Read("");
                return "";
            }
            catch
            {
            }

            return "Bonn amplifier initialize failed";
        }

        public string GetMyName()
        {
            return "Bonn Amplifier";
        }

        public void PowerOn()
        {
            m_stDev.Write("REMOTE\n");
            m_stDev.Write("AMP_ON\n");
        }

        public void PowerOff()
        {
            m_stDev.Write("REMOTE\n");
            m_stDev.Write("AMP_OFF\n");
        }

        public string GetTemprature()
        {
            return "35.2";
        }

        private bool bOverCurrent = false;
        private bool bOverTempr = false;
        public string GetStatus()
        {
            m_stDev.Write("STATUS?\n");
            return m_stDev.Read("");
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
            m_stDev.Write(str);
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
