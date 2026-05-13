using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Collections;
using System.Diagnostics;
using DriverIf;
//using Ivi.Visa.Interop;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;


namespace MONITORDRIVERS
{
    public class Angilent34401A : MonitorIf
    {
        structDev m_stDev = new structDev();
        Device m_dev;
        MessageBasedSession m_dev_1;

        bool bLogic = false;
        double[] dConvertR = new double[16];
        string[] strUnit = new string[16];
        string[] strUnits = new string[16];

      
        Semaphore semaphore;

        public Angilent34401A(string strAlias)
        {
            for (int i = 0; i < dConvertR.Length; i++)
                dConvertR[i] = 1.0;

            string[] strs = strAlias.Split('/');
            if (strs[0].StartsWith("GPIB"))
            {
                string str = strs[0].TrimStart("GPIB".ToCharArray());
                int iPort = Convert.ToInt32(str);
                int addr = Convert.ToInt32(strs[1]);
                try
                {
                    m_dev = new Device(iPort, (byte)addr);
                    m_stDev.m_dev = m_dev;
                    m_stDev.m_dev.EndOfStringCharacter = (byte)'\n';
                }
                catch (SystemException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (strs[0].StartsWith("RS232"))
            {
                try
                {
                    m_dev = null;
                    m_dev_1 = null;
                    string strComPort = strs[1];
                    string strBaudRate = strs[2];
                    m_stDev.sp = new SerialPort(strComPort, Convert.ToInt32(strBaudRate));
                    m_stDev.sp.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (strs[0].StartsWith("LAN"))
            {
                m_dev_1 = new MessageBasedSession(strs[1]);
                try
                {
                    m_dev_1.DefaultBufferSize = 1024 * 1024;
                    m_dev_1.Timeout = 10000;
                    m_stDev.m_dev_1 = m_dev_1;
                }
                catch
                {
                    m_dev_1 = null;
                }
            }
            bLogic = false;
            semaphore = new Semaphore(0, 1);
            semaphore.Release();
        }

        public void SetCalibration(bool b)
        {
        }

        public string Initialize( )
        {
            try
            {
                m_stDev.Write("*RST;*CLS;*OPC?");
                System.Threading.Thread.Sleep(100);
                m_stDev.Write( "*RTS" );
                m_stDev.Write( "*CLS" );
                System.Threading.Thread.Sleep( 100 );
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "";
        }

        public string Initialize(int iPort)
        {
            try
            {
                m_stDev.Write("*RST;*CLS;*OPC?");
                System.Threading.Thread.Sleep(100);
                m_stDev.Write("*RTS");
                m_stDev.Write("*CLS");
                System.Threading.Thread.Sleep(100);
                //IOOUTPUTS(ADDR, "CONF:VOLT:DC 1,0.01,(@FRON1);:CONFVOLT:DC 0.001,MAX,(@FRON2)", 61);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "";
        }
        public void SetOcsilloscope(int iPort, bool bUseProbeAttn, string strUnit, double dAttn)
        {
            int iCh = iPort + 1;

            semaphore.WaitOne();
            if (bUseProbeAttn)
            {
                m_stDev.Write("PROB" + iCh + ":SET:ATT:UNIT " + strUnit);  //PROBe<m>:SETup:ATTenuation:UNIT
                m_stDev.Write("PROB" + iCh + ":SET:ATT:MAN " + dAttn.ToString()); //PROBe<m>:SETup:ATTenuation:MANual <ManualAttenuation 
                strUnits[iPort] = strUnit;
            }
            else
            {
                m_stDev.Write("PROB" + iCh + ":SET:ATT:UNIT V");
                m_stDev.Write("PROB" + iCh + ":SET:ATT:MAN 1");
                strUnits[iPort] = "V";
            }
            semaphore.Release();
        }
        public string GetMyName()
        {
            return "Angilent34401A";
        }

        public double GetLevel(int iPort)
        {
            string str;
            double dLevel;
            ArrayList al;

            semaphore.WaitOne();
            m_stDev.Write( "READ?" );
            System.Threading.Thread.Sleep( 100 );
            str = m_stDev.Read("");
            dLevel = Math.Abs( Convert.ToDouble(str));
            semaphore.Release();

            return dLevel;
        }

        public double GetVoltage(int iPort)
        {
            return GetLevel(iPort);
        }

        public double GetCurrent(int iPort)
        {
            return 1000.0;
        }

        public double GetPower(int iPort)
        {
            return 1000.0;
        }

        public double GetFieldStrength(int iPort)
        {
            return 1000.0;
        }
        public void SetFrequency(int iPort, double dFreq)
        {
            if (dFreq == 0.0)
                SetMode("DC");
            else
                SetMode("AC");
        }

        public void Write(string str)
        {
            m_stDev.Write(str);
        }

        public string Read(string str)
        {
            return m_stDev.Read(str);
        }

        public string Online()
        {
            return "";
        }

        public void Close()
        {
        }

        public void Increase(int iPort, double dStep)
        {
        }

        public Object GetPerformance()
        {
            return null;
        }

        public string GetUnit()
        {
            return "V";
        }

        public void SetMode(string mode)
        {
            ArrayList al;

            semaphore.WaitOne();
            m_stDev.Write( "CONF:VOLT:" + mode.ToString() );
            semaphore.Release();
        }

        public int GetResponsTime()
        {
            return 100;
        }
        public void SetFileName(string filename)  // Only for Customization
        {
        }
        public void ResetOutput(int iPort)
        {
        }
        public void SetMinLevel(int iPort, double dLevel)
        {
        }
        public void SetWaitTime(DataGridView dgv)
        {
        }
        public byte[] ReadByteArray()
        {
            return m_stDev.ReadByteArray(1);
        }
        public void SetParms(int iPort, ArrayList alParmNames, ArrayList alParmValues)
        {
        }


        public double RippleCapture(int iPort)
        {
            throw new NotImplementedException();
        }

        public void Capture(string fileName)
        {
            throw new NotImplementedException();
        }

        public void SetChannel(int iPort, bool bOn)
        {
            return;
        }

        public void StartSingle()
        {
            return;
        }

        public void Start()
        {
            return;
        }

        public void Stop()
        {
            return;
        }

        public void SetTimeRange(double dTimeRange)
        {
            return;
        }

        public void SetVoltageRange(int iPort, double dVoltageRange)
        {
            return;
        }

        public void SetCoupleMode(int iPort, string strCoupleMode)
        {
            return;
        }

        public void SetProbeScale(int iPort, double dScale)
        {
            return;
        }

        public void SetTriggerType(string strType)
        {
            return;
        }

        public void SetTriggerMode(string strMode)
        {
            return;
        }

        public void SetTriggerSource(int iCh)
        {
            return;
        }

        public void SetTriggerLevel(double dLevel)
        {
            return;
        }
        public void SetProbeUnit(int iPort, string strUnit)
        {
        }

        public bool OprationCompleted()
        {
            return true;
        }
    }
}
