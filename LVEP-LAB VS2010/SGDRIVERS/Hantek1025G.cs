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
    public class Hantek1025G : SgIf
    {
        public structDev m_stDev;

        bool bOnline = false;
        private void LoadDevice()
        {
            int num = Hantek1025G_Dll.DDSSearch();
            if (num > 0)
                bOnline = true;
            else
                bOnline = false;
        }

        public Hantek1025G(string strAlias)
        {
            LoadDevice();
        }

        public void SetImpedence(double dR)
        {
        }
        public string GetMyName()
        {
            return "Hantek1025G";
        }

        public void Write(string str)
        {
            LoadDevice();

            if (!bOnline)
                MessageBox.Show("Hantek1025G not online");
        }

        public string Read(string str)
        {
            LoadDevice();

            if (!bOnline)
            {
                MessageBox.Show("Hantek1025G not online");
                return "";
            }
            else
                return "Hantek1025G";
        }

        public string Initialize()
        {
            LoadDevice();
            if( bOnline )
                return "";
            else
                return "Hantek1025G not online";

            //Hantek1025G_Dll.DDSResetCounter(0);
            return "";
        }

        double dCarrierFreq = 0.0;
        double dAmpl = 0.1;
        double dMaxVolt = 1.74;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            dCarrierFreq = dFreq * 1000000.0;
        }

        public void SetPower(double dPower, string strUnit)
        {
            if (strUnit.EndsWith("dBm"))
            {
                double dPower_W = Math.Pow( 10, dPower/10 ) / 1000; // W
                double dVrms = Math.Sqrt(dPower_W * 50); 
                dAmpl = dVrms * 1.414;
                dAmpl /= dMaxVolt;
            }
            else if (strUnit == "VPP")
            {
                dAmpl = dPower / 2.0 / dMaxVolt;
            }
            else if (strUnit == "VOLT")
            {
                dAmpl = dPower / dMaxVolt;
            }
            else // RMMS
            {
                dAmpl = dPower * 1.414 / dMaxVolt;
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
            Hantek1025G_Dll.DDSSetPowerOnOutput(0, false);
        }

        public void PowerOn()
        {
            Hantek1025G_Dll.DDSSetPowerOnOutput(0, true);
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
            int iPoints = 0;
            int iNum = 1;
            bool bResult = Hantek1025G_Dll.DDSSetFrequency(0, dCarrierFreq, ref iPoints, ref iNum);
            if (!bResult)
            {
                MessageBox.Show("DDSSetFrequency failed");
                return;
            }

            double dT = 1 / dCarrierFreq / iPoints;
            double[] dData = new double[iPoints];
            double dTime = 0;
            for (int i = 0; i < iPoints; i++)
            {
                double dVal = dAmpl * Math.Sin(2.0 * Math.PI * dCarrierFreq * dTime);
                dData[i] = dVal;
                dTime += dT;
            }

            ushort[] uData = new ushort[iPoints];
            for (int i = 0; i < iPoints; i++)
            {
                float tmp = Convert.ToSingle(dData[i]);
                tmp = 2048 - 2047 * tmp;
                if (tmp > 4095)
                    tmp = 4095;
                else if (tmp < 0)
                    tmp = 0;
                uData[i] = Convert.ToUInt16(tmp);
            }

            bResult = Hantek1025G_Dll.DDSDownload(0, uData, uData.Length);
            if (!bResult)
            {
                MessageBox.Show("Download failed");
                return;
            }
        }

        private void DownloadAM()
        {
        }

        private void DownloadPM()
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

    public static class Hantek1025G_Dll
    {
        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSearch", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern int DDSSearch();

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSetFrequency", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSSetFrequency(int index, double frequency, ref int wavePointNum, ref int TNum);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSGetMeasure", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSGetMeasure(int index, bool bFreq, ref double measure);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSetSingleWave", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSSetSingleWave(int index, bool bSingle);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSResetCounter", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSResetCounter(int index);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSetTrigger", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSSetTrigger(int index, bool bInter, bool bEdge);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSGetDigitalIn", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSGetDigitalIn(int index, ref ushort In);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSetDigitalOut", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSSetDigitalOut(int index, ushort Out);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSDownload", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSDownload(int index, ushort[] buf, int number);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSetDIOMode", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSSetDIOMode(int index, bool mode);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSCheck", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSCheck(int index);

        [DllImport("HTDDSDll.dll", EntryPoint = "DDSSetPowerOnOutput", ExactSpelling = false, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DDSSetPowerOnOutput(int index, bool bOpen);
    }
}
