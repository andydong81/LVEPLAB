using System;
using System.Collections.Generic;
using System.Text;
using DriverIf;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using Ivi.Visa.Interop;

namespace TmprChamber
{
    public class LogicTmprChamber : TmprChamberIf
    {
        public structDev m_stDev = new structDev();

        public LogicTmprChamber(string strAlias)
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
                }
                catch
                {
                    return;
                }
#endif
            }
        }

        public bool Online()
        {
            return true;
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

        public string GetMyName()
        {
            return "Logic Tmpr Chamber";
        }
        public void TurnOn()
        {
        }

        public void TurnOff()
        {
        }

        public void SetTmpr(double dTmpr)
        {
        }

        public void SetRiseRate(double dRate)
        {
        }

        public void SetFallRate(double dRate)
        {
        }

        public double GetCurTmpr()
        {
            return 23;
        }

        public void Write(string strText)
        {
        }

        public string Read(string strText)
        {
            return "Logic Temperature Chamber";
        }
    }
}
