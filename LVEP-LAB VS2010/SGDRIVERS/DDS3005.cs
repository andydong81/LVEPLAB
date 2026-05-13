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
using System.Runtime.InteropServices;

//using Ivi.Visa.Interop;

namespace SGDRV
{
    public class DDS3005 : SgIf
    {
        public structDev m_stDev;

        bool bOnline = false;
        private void LoadDevice()
        {
            int len = 0;
            int[] addr = new int[127]; ;
            int res = DDSCon.GetItemNum(ref addr[0], ref len);

            if (res == 0)
            {
                DDSCon.SetCON(0x00, 0);           //Constant  waveform,Timing Trigger,Fall Trigger,FRQ_TEST on,COUT_NOT LATCH
                DDSCon.SetRelay(0x80, 0);               //frequency DC coupling
                //DDSCon.SetRelay(0x04, 0);                //output attenuate 20dB
                DDSCon.SetRelay(0x10, 0);               //normal scope
                DDSCon.SetRelay(0x01, 0);                //Filter cut-off frequency less than 5M
                DDSCon.SetFinSource(0x01, 0);            //Select low frequency input
                DDSCon.SetFir(0x04, 0);                  //Set output filter cut-off frequency  10KHz
                //label2.Text = len.ToString();
                bOnline = true;
            }
            else
                bOnline = false;
        }

        public DDS3005(string strAlias)
        {
            LoadDevice();
        }

        public void Write(string str)
        {
            LoadDevice();

            if (!bOnline)
                MessageBox.Show("DDS3005 not online");
        }
        public string GetMyName()
        {
            return "DDS3005";
        }

        public string Read(string str)
        {
            LoadDevice();

            if (!bOnline)
            {
                MessageBox.Show("DDS3005 not online");
                return "";
            }
            else
                return "DDS3005";
        }

        public string Initialize()
        {
            LoadDevice();

            uint temp = 0;
            uint dat = 256;
            DDSCon.Write24C01(0, dat, 0);
            System.Threading.Thread.Sleep(100);
            DDSCon.Read24C01(0, ref temp, 0);
            if (temp == dat)
            {
                return "";
            }
            else
            {
                return "Initialization failed";
            }
        }

        public void SetImpedence(double dR)
        {
        }

        double dCarrierFreq = 1000;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            dCarrierFreq = dFreq * 1000000.0;
        }

        double dAmpl = 0.1;
        public void SetPower(double dPower, string strUnit)
        {
            if (strUnit.EndsWith("dBm"))
            {
                double dPower_W = Math.Pow( 10, dPower/10 ) / 1000; // W
                double dVrms = Math.Sqrt(dPower_W * 50); 
                dAmpl = dVrms * 1.414;
            }
            else if (strUnit == "VPP")
            {
                dAmpl = dPower / 2;
            }
            else if (strUnit == "VOLT")
            {
                dAmpl = dPower;
            }
            else // RMMS
            {
                dAmpl = dPower * 1.414;
            }

            DownloadData();
        }

        public void SetACPower(double dPower, string strUnit)
        {
        }
        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }

        public void PowerOff()
        {
            DDSCon.SetRelay(0x04, 0);                                             //close DDS
        }

        public void PowerOn()
        {
            DownloadData();
            DDSCon.SetRelay(0x08, 0);                                             //open DDS
        }

        public void SetDC()
        {
        }

        bool bCW = true;
        bool bAM = false;
        bool bPM = false;
        public void SetNoneModulation()
        {
            bCW = true;
            bAM = false;
            bPM = false;
        }

        public void SetOuterModulatioin()
        {
        }

        double dModuFreq = 100; // Hz
        double dModuFactor = 0.5;
        double dModuDepth = 0.8;
        public void SetAM(string strShape, double dModuFreq_1, int iDepth, int iFactor, ArrayList alAnywave)
        {
            dModuFreq = dModuFreq_1 * 1000000;
            dModuDepth = (double)iDepth / 100.0;
            dModuFactor = (double)iFactor / 100.0;
            if (strShape == "Sine")
            {
                bCW = false;
                bAM = true;
                bPM = false;

                DownloadAM();
            }
            else if (strShape == "Pulse")
            {
                bCW = false;
                bAM = true;
                bPM = false;

                DownloadPM();
            }
            else if (strShape == "Anywave")
            {
            }
        }

        private void DownloadData()
        {
            if (bCW)
                DownloadCW();
            else if (bAM)
                DownloadAM();
            else if (bPM)
                DownloadPM();
        }

        private void DownloadCW()
        {
            uint te;
            uint WavePointNumber = 1000;               //output sample Point Number=100
            if (dCarrierFreq * 1000 > 50000000)
            {
                WavePointNumber = (uint)((double)(50000000) / dCarrierFreq);
                te = 2147483647;
            }
            else
            {
                te = (uint)(dCarrierFreq * WavePointNumber / 0.023283);
            }

            byte[] Buf = new byte[WavePointNumber*2];
            uint Temp;
            double m_EY = 0.0f;					//Offset
            double m_EA = dAmpl;				//Amplitude
            double fun = 0;
            DDSCon.SetAD9850(te, 0);              //Set frequency of output sample point
            for (int i = 0; i < WavePointNumber; i++)                  //calculate sine wave                
            {
                double dTime = i * 1.0 / WavePointNumber;
                fun = m_EA * Math.Sin( 2 * Math.PI * dTime);
                fun += m_EY;
                fun /= 10;

                Temp = (uint)(8192 *( 1.0 - fun) );
                if (Temp > 16383)
                    Temp = 16383;
                else if (Temp < 0)
                    Temp = 0;
                Buf[2 * i] = (byte)(Temp % 256);
                Buf[2 * i + 1] = (byte)(Temp / 256);
            }
            DDSCon.SetEndAddr(WavePointNumber - 1, 0);                         //Set address counter's last address
            DDSCon.SendDataPackage64(ref Buf[0], WavePointNumber * 2, 0);      //Transfers Wave form data to the signal fountain
            DDSCon.FrameNegtivePulse(0);                     //Clear the address counter and start        
        }

        private void DownloadAM()
        {
            uint te;
            uint WavePointNumber = 1000;               //output sample Point Number=100
            if (dCarrierFreq * 1000 > 50000000)
            {
                WavePointNumber = (uint)((double)(50000000) / dCarrierFreq);
                te = 2147483647;
            }
            else
            {
                te = (uint)(dCarrierFreq * WavePointNumber / 0.023283);
            }

            byte[] Buf = new byte[WavePointNumber*2];
            uint Temp;
            double m_EA = dAmpl;			//Amplitude
            double fun = 0;
            DDSCon.SetAD9850(te, 0);              //Set frequency of output sample point
            for (int i = 0; i < WavePointNumber; i++)                  //calculate sine wave                
            {
                double dTime = 1 / dModuFreq;
                dTime = i * dTime / WavePointNumber;
                fun = (1 + dModuDepth * Math.Cos(dModuFreq * 2 * Math.PI * dTime)) * Math.Sin(dCarrierFreq * Math.PI * dTime);
                fun *= m_EA;
                fun /= 10;
                Temp = (uint)(8192 *( 1.0 - fun) );
                if (Temp > 16383)
                    Temp = 16383;
                else if (Temp < 0)
                    Temp = 0;
                Buf[2 * i] = (byte)(Temp % 256);
                Buf[2 * i + 1] = (byte)(Temp / 256);
            }
            DDSCon.SetEndAddr(WavePointNumber - 1, 0);                         //Set address counter's last address
            DDSCon.SendDataPackage64(ref Buf[0], WavePointNumber * 2, 0);      //Transfers Wave form data to the signal fountain
            DDSCon.FrameNegtivePulse(0);                    //Clear the address counter and start    
        }

        private void DownloadPM()
        {
            uint te;
            uint WavePointNumber = 1000;               //output sample Point Number=100
            if (dCarrierFreq * 1000 > 50000000)
            {
                WavePointNumber = (uint)((double)(50000000) / dCarrierFreq);
                te = 2147483647;
            }
            else
            {
                te = (uint)(dCarrierFreq * WavePointNumber / 0.023283);
            }

            byte[] Buf = new byte[WavePointNumber * 2];
            uint Temp;
            double m_EA = dAmpl;			//Amplitude
            double fun = 0;
            DDSCon.SetAD9850(te, 0);              //Set frequency of output sample point
            for (int i = 0; i < WavePointNumber; i++)                  //calculate sine wave                
            {
                double dTime = 1 / dModuFreq;
                dTime = i * dTime / WavePointNumber;
                fun = Math.Sin(dCarrierFreq * Math.PI * dTime);
                fun *= m_EA;
                if (dTime > (dModuFactor / dModuFreq))
                    fun = 0;

                fun /= 10;
                Temp = (uint)(8192 * (1.0 - fun));
                if (Temp > 16383)
                    Temp = 16383;
                else if (Temp < 0)
                    Temp = 0;
                Buf[2 * i] = (byte)(Temp % 256);
                Buf[2 * i + 1] = (byte)(Temp / 256);
            }
            DDSCon.SetEndAddr(WavePointNumber - 1, 0);                         //Set address counter's last address
            DDSCon.SendDataPackage64(ref Buf[0], WavePointNumber * 2, 0);      //Transfers Wave form data to the signal fountain
            DDSCon.FrameNegtivePulse(0);                    //Clear the address counter and start             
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
            return 0;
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

    public class DDSCon  //DDS Dll
    {
        [DllImport("DDSCON.dll", EntryPoint = "SetCON", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SetCON(byte d, int index);                          //Control memory setting

        [DllImport("DDSCON.dll", EntryPoint = "DigitalInOut", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DigitalInOut(byte InVal, ref byte OutVal, int index);//8 bits digital I/O control

        [DllImport("DDSCON.dll", EntryPoint = "SetAD9850", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SetAD9850(uint Frq, int index);                    //Set frequency of output sample point

        [DllImport("DDSCON.dll", EntryPoint = "SetRelay", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SetRelay(byte RelVal, int index);                   //Set relay state

        [DllImport("DDSCON.dll", EntryPoint = "SetFinSource", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SetFinSource(byte SVal, int index);                 //Select frequency counter input

        [DllImport("DDSCON.dll", EntryPoint = "StartFrqMeasure", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool StartFrqMeasure(int index);                       //Reset counter and startup frequency one time test

        [DllImport("DDSCON.dll", EntryPoint = "SetEndAddr", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SetEndAddr(uint AddrVal, int index);               //Set address counter's last address

        [DllImport("DDSCON.dll", EntryPoint = "SetFir", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SetFir(byte FirVal, int index);                     // Set output filter cut-off frequency

        [DllImport("DDSCON.dll", EntryPoint = "FrameNegtivePulse", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool FrameNegtivePulse(int index);                     //Clear the address counter and start

        [DllImport("DDSCON.dll", EntryPoint = "GetFrqMeasureResult", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern ulong GetFrqMeasureResult(int index);                  //Read the value of the counter

        [DllImport("DDSCON.dll", EntryPoint = "SendDataPackage64", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool SendDataPackage64(ref byte buf, uint n, int index);  //Transfers Wave form data to the signal fountain

        [DllImport("DDSCON.dll", EntryPoint = "GetItemNum", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetItemNum(ref int addr, ref int len);  //Initlize USB Device

        [DllImport("DDSCON.dll", EntryPoint = "Write24C01", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Write24C01(byte addr, uint dat, int index);  //Write Address

        [DllImport("DDSCON.dll", EntryPoint = "Read24C01", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Read24C01(byte addr, ref uint dat, int index);  //Read Address
    }
}
