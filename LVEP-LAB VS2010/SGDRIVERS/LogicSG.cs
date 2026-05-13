using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using DriverIf;
//using Ivi.Visa.Interop;
using NationalInstruments.NI4882;
using System.Collections;


namespace SGDRV_LOGIC
{
    public class LogicSG : SgIf
    {
        bool bInitialized = true;

        private FileStream fs;
        private StreamWriter m_streamWriter;

        public LogicSG(string strAlias)
        {
        }

        public string Initialize()
        {
            return "";
        }
        public string GetMyName()
        {
            return "Logic";
        }

        public void SetImpedence(double dR)
        {
        }

        private void WriteCommand(string strCmd)
        {
        }

        public void SetCarrierFrequency(double dFreq)
        {
        }

        public void SetPower(double dPower)
        {
        }
        public void SetACPower(double dPower)
        {
        }
        public void SetACPower_Port2(double dPower, string unit)
        {
        }
        public void PowerOff()
        {
        }

        public void PowerOn()
        {
        }

        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
            return;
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

        public void SetPF(double dPF)
        {
        }

        public void SetNoneModulation()
        {
        }

        public void SetOuterModulatioin()
        {
        }

        public void SetPowerInt(int dPower)
        {
        }

        public void SetPower(double dPower, string unit)
        {
        }
        public void SetACPower(double dPower, string unit)
        {
        }
        public void Close()
        {
        }

        public void Write(string str)
        {
            WriteCommand(str);
        }

        public string Read(string str)
        {
            return "0";
        }

        public void SetExpression(string str)
        {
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

        public void SetDC()
        {
        }

        public void SetDCOffset(double dVolt)
        {
        }
        public void SetFileName(string filename)  // Only for Customization
        {
        }
        public bool IsLogic()
        {
            return true;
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
            return true;
        }
        public bool SupportARBSequence()
        {
            return true;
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
            //throw new NotImplementedException();
        }
    }
}
