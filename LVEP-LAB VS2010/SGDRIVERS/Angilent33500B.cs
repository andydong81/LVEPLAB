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
    public class Angilent33500B : SgIf
    {
        public structDev m_stDev;
        bool bCWPulse = false;
        double dCWPulseFactor = 50;

        public Angilent33500B(string strAlias)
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
                catch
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
                    m_stDev.m_dev_1.DefaultBufferSize = 10 * 1024 * 1024;
                    m_stDev.m_dev_1.Timeout = 20000;
                    m_stDev.m_dev_1.Write("*CLS");
                    m_stDev.m_dev_1.Write("*RST");
                }
                catch
                {

                    return;
                }
            }

            m_stDev.Write("VOLT:UNIT DBM");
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
                m_stDev.Write( "*CLS" );
                m_stDev.Write( "*RST" );
                m_stDev.Write( "FUNC SIN" );
                m_stDev.Write("OUTP:LOAD INF");
                m_stDev.Write("OUTP2:LOAD INF");

                bCWPulse = false;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "";
        }
        public string GetMyName()
        {
            return "Angilent33500B";
        }

        bool bHighZ = false;
        public void SetImpedence(double dR)
        {
            if (dR <= 10000.0)
            {
                m_stDev.Write("OUTPut:LOAD " + dR.ToString());
                bHighZ = false;
            }
            else
            {
                m_stDev.Write("OUTPut:LOAD INF");
                bHighZ = true;
            }
        }

        public void SetImpedence_Port2(double dR)
        {
            if (dR <= 10000.0)
                m_stDev.Write("OUTPut2:LOAD " + dR.ToString());
            else
                m_stDev.Write("OUTPut2:LOAD INF");
        }

        double dCarrierFrequency = 0;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
            string prefix = "SOUR1:";

            if (Math.Equals(dFreq, 0.0))
            {
                m_stDev.Write(prefix + "FUNC DC");
                dCarrierFrequency = 0;
            }
            else
            {
                if (bCWPulse)
                {
                    m_stDev.Write(prefix + "FUNC PULS");
                    double dTime = 1.0 / dFreq / 1000000.0;
                    m_stDev.Write(prefix + "PULSe:PERiod " + dTime.ToString());
                    double dWidth = dTime * dCWPulseFactor / 100.0;
                    m_stDev.Write(prefix + "PULSe:WIDTh " + dWidth.ToString());
                }
                else
                {
                    dFreq *= 1000000.0;
                    m_stDev.Write(prefix + "FREQ " + dFreq.ToString());
                }
                dCarrierFrequency = dFreq;
            }
        }
        public void SetCarrierFrequency_Port2(double dFreq) // in Hz
        {
            string prefix = "SOUR2:";

            if (Math.Equals(dFreq, 0.0))
            {
                m_stDev.Write(prefix + "FUNC DC");
                dCarrierFrequency = 0;
            }
            else
            {
                dFreq *= 1000000.0;
                m_stDev.Write(prefix + "FUNC SIN");
                m_stDev.Write(prefix + "FREQ " + dFreq.ToString());
                dCarrierFrequency = dFreq;
            }
        }

        public void SetPower(double dPower, string strUnit)
        {
            string prefix = "SOUR1:";

            if (Math.Equals(dCarrierFrequency, 0.0))
            {
                if (strUnit == "dBm")
                    dPower = Math.Pow(10, (dPower + 107) / 20) / 1000000;
                else if (strUnit == "mV")
                    dPower = dPower / 1000.0;
                else if (strUnit == "uV")
                    dPower = dPower / 1000.0 / 1000.0;

                m_stDev.Write("SOURCE1:FUNCTION DC");
                m_stDev.Write("SOURCE1:VOLT:UNIT VPP");
                m_stDev.Write("SOURCE1:VOLT:OFFSET " + dPower.ToString());
            }
            else
            {
                if (strUnit.EndsWith("dBm"))
                {
                    if (bHighZ)
                    {
                        m_stDev.Write(prefix + "VOLT:UNIT VPP");
                        double level = _dBm_to_Vpp(dPower);
                        m_stDev.Write(prefix + "VOLT " + level.ToString());
                    }
                    else
                    {
                        m_stDev.Write(prefix + "VOLT:UNIT DBM");
                        m_stDev.Write(prefix + "VOLT " + dPower.ToString());
                    }
                }
                else if (strUnit == "VPP")
                {
                    m_stDev.Write(prefix + "VOLT:UNIT VPP");
                    m_stDev.Write(prefix + "VOLT " + dPower.ToString());
                }
                else
                {
                    m_stDev.Write(prefix + "VOLT:UNIT VRMS");
                    m_stDev.Write(prefix + "VOLT " + dPower.ToString());
                }
            }
        }
        private double _dBm_to_Vpp(double dBm)
        {
            double mW = Math.Pow(10, dBm / 10);
            double W = mW / 1000;
            double V = Math.Sqrt(W * 50);
            double Vpp = V * 2 * Math.Sqrt(2);
            return Math.Round(Vpp, 6);
        }
        public void SetACPower(double dPower, string strUnit)
        {
            string prefix = "SOUR1:";

            m_stDev.Write("OUTP:LOAD INF");

            if (strUnit.EndsWith("dBm"))
            {
                m_stDev.Write(prefix + "VOLT:UNIT DBM");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
            else if (strUnit == "VPP" || strUnit == "Vpp" )
            {
                m_stDev.Write(prefix + "VOLT:UNIT VPP");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
            else
            {
                m_stDev.Write(prefix + "VOLT:UNIT VRMS");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
        }
        public void SetACPower_Port2(double dPower, string strUnit)
        {
            string prefix = "SOUR2:";

            if (strUnit.EndsWith("dBm"))
            {
                m_stDev.Write(prefix + "VOLT:UNIT DBM");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
            else if (strUnit == "VPP")
            {
                m_stDev.Write(prefix + "VOLT:UNIT VPP");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
            else
            {
                m_stDev.Write(prefix + "VOLT:UNIT VRMS");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
        }

        public void SetPower_Port2(double dPower, string strUnit)
        {
            string prefix = "SOUR2:";

            if (strUnit.EndsWith("dBm"))
            {
                m_stDev.Write(prefix + "VOLT:UNIT DBM");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
            else if (strUnit == "VPP")
            {
                m_stDev.Write(prefix + "VOLT:UNIT VPP");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
            else
            {
                m_stDev.Write(prefix + "VOLT:UNIT VRMS");
                m_stDev.Write(prefix + "VOLT " + dPower.ToString());
            }
        }

        public void PowerOff()
        {
            m_stDev.Write( "OUTP1:STAT OFF" );
        }
        public void PowerOff_Port2()
        {
          
            m_stDev.Write( "OUTP2:STAT OFF" );
        }

        public void PowerOn()
        {
            m_stDev.Write("OUTP:LOAD INF");
            m_stDev.Write( "OUTP1:STAT ON" );
        }

        public void PowerOn_Port2()
        {
            m_stDev.Write("OUTP2:LOAD INF");
            m_stDev.Write( "OUTP2:STAT ON" );
        }

        public void SetDC()
        {
            m_stDev.Write("OUTP:LOAD INF");
            m_stDev.Write( "FUNC DC" );
        }

        public void SetNoneModulation()
        {
            m_stDev.Write("AM:STAT OFF");
        }

        public void SetOuterModulatioin()
        {
        }

        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
            if (strShape == "Sine")
            {
                m_stDev.Write("AM:INT:FUNC SIN");
                m_stDev.Write("AM:INT:FREQ " + (Convert.ToInt32(dModuFreq * 1000.0)).ToString() );
                m_stDev.Write("AM:DEPT " + iDepth.ToString() );
                m_stDev.Write("AM:STAT ON" );
            }
            else if (strShape == "Pulse")
            {
                m_stDev.Write("AM:INT:FUNC SQU");
                m_stDev.Write("AM:INT:FREQ " + (Convert.ToInt32(dModuFreq * 1000.0)).ToString());
                //m_stDev.Write("AM:DEPT " + iFactor.ToString());
                m_stDev.Write("AM:DEPT 100");
                m_stDev.Write("AM:STAT ON");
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

        public void ClearNonVolatile(int iPort)
        {
            if( iPort == 1 )
                m_stDev.Write("SOUR1:DATA:VOL:CLE");
            else if( iPort == 2 )
                m_stDev.Write("SOUR2:DATA:VOL:CLE");
        }

        private double GetSampleRate(double dFreq, int iSampleNum)
        {
            return dFreq * iSampleNum;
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

            double dSampleRate = GetSampleRate(dCarrierFrequency, alAnywave.Count);
            m_stDev.Write("SOUR1:FUNC:ARB:SRATE " + dSampleRate.ToString());
            m_stDev.Write("SOUR1:FUNC:ARB:FILTER OFF");
            //m_stDev.Write("OUTPut1:LOAD INF");
            SetDCOffset(0);
            DownloadData( name, String.Join(",", strs), 1);
            m_stDev.Write("SOUR1:FUNC ARB");
            m_stDev.Write("SOUR1:FUNC:ARB " + name );
            return dMax;
        }
        public double SetAnywave_Port2(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            dMax = Math.Max(Math.Abs(dMax), Math.Abs(dMin));
            string[] strs = new string[alAnywave.Count];
            for (int i = 0; i < strs.Length; i++)
            {
                double dVal = (double)alAnywave[i];
                strs[i] = (dVal / dMax).ToString("###0.00");
            }

            double dSampleRate = GetSampleRate(dCarrierFrequency, alAnywave.Count);
            m_stDev.Write("SOUR2:FUNC:ARB:SRATE " + dSampleRate.ToString());
            m_stDev.Write("SOUR2:FUNC:ARB:FILTER OFF");
            //m_stDev.Write("OUTPut2:LOAD INF");
            SetDCOffset(0);
            DownloadData(name, String.Join(",", strs), 2);
            m_stDev.Write("SOUR2:FUNC ARB");
            m_stDev.Write("SOUR2:FUNC:ARB " + name);
            return dMax;
        }

        private void DownloadData( string name, string str, int iPort )
        {
            //m_stDev.Write("DATA VOLATILE," + str);
            //m_stDev.Write( "SOUR" + iPort.ToString() + ":" + "DATA VOLATILE," + str );

            m_stDev.Write("SOUR" + iPort.ToString() + ":" + "DATA:ARB " + name + "," + str);
        }

        private void Copy2NonVolatile(string name, int iPort)
        {
            //m_stDev.Write("SOUR" + iPort.ToString() + ":" + "DATA:COPY," + name + ", VOLATILE");
            //m_stDev.Write("DATA:COPY " + name + ", VOLATILE");
        }

        private void UseArb(string name, int iPort)
        {
            string prefix = "SOUR1:";
            if (iPort == 2)
                prefix = "SOUR2:";
            m_stDev.Write( prefix + "FUNC:USER " + name );
            m_stDev.Write( prefix + "FUNC:SHAP USER" );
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
            dFreq1 *= 1000000.0;
            dFreq2 *= 1000000.0;

            if (strWaveForm == "SINE")
            {
                m_stDev.Write("FUNC SIN");
                m_stDev.Write("SWE:TIME " + (dTime * dDutyCycle / 100).ToString());
                m_stDev.Write("SWE:RTIME " + (dTime * (100 - dDutyCycle) / 100).ToString());
            }
            else if (strWaveForm == "SQUARE")
            {
                m_stDev.Write("FUNC SQU");
                m_stDev.Write("FUNC:SQU:DCYC " + dDutyCycle.ToString());
                m_stDev.Write("SWE:TIME " + (dTime ).ToString());
            }
            
            m_stDev.Write("FREQ:STAR " + dFreq1.ToString() );
            m_stDev.Write("FREQ:STOP " + dFreq2.ToString() );
            if (bLog)
                m_stDev.Write("SWE:SPAC LOG");
            else
                m_stDev.Write("SWE:SPAC LIN");
        }

        public void StartFreqSweep()
        {
            m_stDev.Write("SWE:STAT ON");
        }

        public void StopFreqSweep()
        {
            m_stDev.Write("SWE:STAT OFF");
        }

        public void SetDCOffset(double dVolt)
        {
            m_stDev.Write("OUTP:LOAD INF");
            m_stDev.Write("FUNC DC");
            m_stDev.Write("VOLT:OFFS " + dVolt.ToString());
        }
        public void SetOffset(double dVolt)
        {
            m_stDev.Write("VOLT:OFFS " + dVolt.ToString());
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
        public void SetFileName(string filename)  // Only for Customization
        {
        }
        public bool IsLogic()
        {
            return false;
        }

        
        public void SetSequence(string strSeqName, 
                                double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                                ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
            m_stDev.Write("OUTP:LOAD INF");
            ClearNonVolatile(1);
            m_stDev.Write("FUNC:ARB:SRATE " + dSampleRate.ToString());
            m_stDev.Write("FUNC:ARB:FILTER OFF");
            m_stDev.Write("FUNC:ARB:PTPEAK 10");

            double dMax = -1000;
            double dMin = 1000;
            for (int i = 0; i < alAnyWave.Count; i++)
            {
                ArrayList alData = (ArrayList)alAnyWave[i];
                for (int j = 0; j < alData.Count; j++)
                {
                    double dVal = (double)alData[j];
                    if (dVal > dMax)
                        dMax = dVal;
                    if (dVal < dMin)
                        dMin = dVal;
                }
            }
            dMax = Math.Max(Math.Abs(dMax), Math.Abs(dMin));

            for (int i = 0; i < alAnyWave.Count; i++)
            {
                ArrayList alData = (ArrayList)alAnyWave[i];
                string[] strs = new string[alData.Count];
                for( int j = 0; j < strs.Length; j ++ )
                {
                    strs[j] = ((double)alData[j] / dMax).ToString( "#0.###" );
                }

                string name = (string)alNames[i];
                m_stDev.Write( "DATA:ARB " + name + "," + String.Join(",", strs));
            }

            string strSeq = "\"" + strSeqName + "\"" + ",";
            for (int i = 0; i < alWaveName.Count; i++)
            {
                string name = (string)alWaveName[i];
                int iRepeatTimes = Convert.ToInt32(alRepeatTimes[i]);
                int iMarkPoints = Convert.ToInt32(alMarkPoints[i]);

                strSeq += "\"" + name + "\"";
                strSeq += ",";
                strSeq += (iRepeatTimes).ToString();
                strSeq += ",";
                strSeq += "repeat";
                strSeq += ",";
                strSeq += "maintain";
                strSeq += ",";
                strSeq += "1"; //iMarkPoints.ToString();
                strSeq += ",";
            }

            strSeq = strSeq.TrimEnd( ",".ToString().ToCharArray() );
            int iSeqLen = strSeq.Length;
            string strCtrol = "#" + (iSeqLen.ToString()).Length.ToString() + iSeqLen.ToString() + strSeq;

            //MessageBox.Show(strCtrol + "\n" + strCtrol.Length.ToString());
            m_stDev.Write("DATA:SEQuence " + strCtrol);

            m_stDev.Write( "FUNC ARB" );
            m_stDev.Write( "FUNC:ARB " + strSeqName );
        }
        public void SetSequence_Port2(string strSeqName,
                        double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                        ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
            ClearNonVolatile(2);
            m_stDev.Write("OUTP2:LOAD INF");
            m_stDev.Write("SOUR2:FUNC:ARB:SRATE " + dSampleRate.ToString());
            m_stDev.Write("SOUR2:FUNC:ARB:FILTER OFF");
            m_stDev.Write("SOUR2:FUNC:ARB:PTPEAK 10");

            double dMax = -1000;
            double dMin = 1000;
            for (int i = 0; i < alAnyWave.Count; i++)
            {
                ArrayList alData = (ArrayList)alAnyWave[i];
                for (int j = 0; j < alData.Count; j++)
                {
                    double dVal = (double)alData[j];
                    if (dVal > dMax)
                        dMax = dVal;
                    if (dVal < dMin)
                        dMin = dVal;
                }
            }
            dMax = Math.Max(Math.Abs(dMax), Math.Abs(dMin));

            for (int i = 0; i < alAnyWave.Count; i++)
            {
                ArrayList alData = (ArrayList)alAnyWave[i];
                string[] strs = new string[alData.Count];
                for (int j = 0; j < strs.Length; j++)
                {
                    strs[j] = ((double)alData[j] / dMax).ToString("#0.###");
                }

                string name = (string)alNames[i];
                m_stDev.Write("SOUR2:DATA:ARB " + name + "," + String.Join(",", strs));
            }

            string strSeq = "\"" + strSeqName + "\"" + ",";
            for (int i = 0; i < alWaveName.Count; i++)
            {
                string name = (string)alWaveName[i];
                int iRepeatTimes = Convert.ToInt32(alRepeatTimes[i]);
                int iMarkPoints = Convert.ToInt32(alMarkPoints[i]);

                strSeq += "\"" + name + "\"";
                strSeq += ",";
                strSeq += (iRepeatTimes).ToString();
                strSeq += ",";
                strSeq += "repeat";
                strSeq += ",";
                strSeq += "maintain";
                strSeq += ",";
                strSeq += "5"; //iMarkPoints.ToString();
                strSeq += ",";
            }

            strSeq = strSeq.TrimEnd(",".ToString().ToCharArray());
            int iSeqLen = strSeq.Length;
            string strCtrol = "#" + (iSeqLen.ToString()).Length.ToString() + iSeqLen.ToString() + strSeq;

            //MessageBox.Show(strCtrol + "\n" + strCtrol.Length.ToString());
            m_stDev.Write("SOUR2:DATA:SEQuence " + strCtrol);

            m_stDev.Write("SOUR2:FUNC ARB");
            m_stDev.Write("SOUR2:FUNC:ARB " + strSeqName);
        }
        public void ARBSync()
        {
            m_stDev.Write("FUNC:ARB:SYNC");
        }
        public void Clear()
        {
            m_stDev.Write("*CLS");
            m_stDev.Write("*RST");
            m_stDev.Write("OUTP:LOAD INF");
        }
        public void SetDC_Port2()
        {
            m_stDev.Write("SOUR2:FUNC DC");
        }
        public void SetDCOffset_Port2(double dVolt)
        {
            m_stDev.Write("SOUR2:VOLT:OFFS " + dVolt.ToString());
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
            return true;
        }
        public void SetCWPulse(double dFactor)
        {
            m_stDev.Write("*CLS");
            m_stDev.Write("FUNC PULSE");
            dCWPulseFactor = dFactor;
            bCWPulse = true;
        }
        public void SetPolarity(bool bNormal)
        {
            if (bNormal)
                m_stDev.Write("OUTP1:POL NORM");
            else
                m_stDev.Write("OUTP1:POL INV");
        }
        public void SetPolarity_Port2(bool bNormal)
        {
            if (bNormal)
                m_stDev.Write("OUTP2:POL NORM");
            else
                m_stDev.Write("OUTP2:POL INV");
        }
        public void SetTestID(string text)
        {
        }
        public string Query(string str)
        {
            return "";
        }

        public void SetPulseEdge(int iPort, double dLeading, double dTrail)
        {
            string prefix = "";
            if( iPort == 0 )
                prefix = "SOUR1:";
            else if (iPort == 1)
                prefix = "SOUR2:";

            m_stDev.Write(prefix + "FUNC:PULSE:TRAN:LEAD " + dLeading.ToString() + " s");
            m_stDev.Write(prefix + "FUNC:PULSE:TRAN:TRA " + dTrail.ToString() + " s");
        }
    }
}
