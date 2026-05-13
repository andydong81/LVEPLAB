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
using System.IO.Ports;
using Ivi.Visa.Interop;

namespace AMPLIFIER
{
    public class AmpGeneric : AmplifierIf
    {
        public structDev m_stDev = new structDev();
        private string m_strAlias = "";

        public AmpGeneric(string strAlias)
        {
            m_strAlias = strAlias;
            return;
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
                ArrayList al = FindCmds("Initialize", alCmds);
                Write(al);
                return "";
            }
            catch
            {
            }
            return "Amplifier generic driver initialization failed";
        }

        public string Initialize(int iPort)
        {
            return "";
        }

        public string GetMyName()
        {
            return "Generic Amplifier";
        }

        public void PowerOn()
        {
            ArrayList al = FindCmds("PowerOn", alCmds);
            Write(al);
        }

        public void PowerOff()
        {
            ArrayList al = FindCmds("PowerOff", alCmds);
            Write(al);
        }

        public string GetTemprature()
        {
            return "35.2";
        }

        private bool bOverCurrent = false;
        private bool bOverTempr = false;
        public string GetStatus()
        {
            ArrayList al = FindCmds("Status?", alCmds);
            Write(al);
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

        ArrayList alCmds;
        public void SetFileName(string filename)
        {
            try
            {
                alCmds = new ArrayList();
                StreamReader sr = new StreamReader(filename);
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

            ArrayList al = FindCmds("Initialize", alCmds);

            m_stDev.m_dev = null;
            Device m_dev;

            string[] strs = m_strAlias.Split('/');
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
                    Write(al);
                }
                catch
                {
                    m_dev = null;
                    return;
                }
            }
            else if (strs[0].StartsWith("LAN"))
            {
#if false
                m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                m_stDev.m_dev_1.SendEndEnabled = false;
                try
                {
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
                    Write(al);
                }
                catch
                {
                    return;
                }
#endif
            }
            else if (strs[0].StartsWith("COM"))
            {
                try
                {
                    m_stDev.sp = new SerialPort(strs[0]);
                    m_stDev.sp.BaudRate = Convert.ToInt32(strs[1]);
                    m_stDev.sp.Open();
                    Write(al);
                }
                catch
                {
                    return;
                }
            }
       }

        private void Write(ArrayList al)
        {
            for (int i = 0; i < al.Count; i++)
            {
                string[] strs = ((string)al[i]).Split(';');
                for (int j = 0; j < strs.Length; j++)
                {
                    string str = strs[j];
                    if (str.EndsWith("\\r"))
                    {
                        str = str.TrimEnd("\\r".ToCharArray());
                        str += "\r";
                    }
                    else if (str.EndsWith("\\n"))
                    {
                        str = str.TrimEnd("\\n".ToCharArray());
                        str += "\n";
                    }

                    m_stDev.Write(str);
                }
            }
        }

        private ArrayList FindCmds(string strKey, ArrayList al)
        {
            bool bAdd = false;
            ArrayList alCmds = new ArrayList();
            for (int i = 0; i < al.Count; i++)
            {
                if (((string)al[i]).StartsWith("</" + strKey + ">"))
                    break;
                if (bAdd)
                    alCmds.Add(al[i]);
                if (((string)al[i]).StartsWith("<" + strKey + ">"))
                    bAdd = true;
            }

            return alCmds;
        }

        public void Write(string str)
        {
            ArrayList al = new ArrayList();
            al.Add(str);
            Write(al);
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
