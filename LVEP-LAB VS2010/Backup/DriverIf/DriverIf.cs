using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Data.OleDb;
using System.IO;
using System.Collections;
using System.Reflection;
using System.Resources;
using System.Diagnostics;
using System.IO.Ports;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using System.Windows.Forms;
using Ivi.Visa.Interop;

namespace DriverIf
{
    public struct structDev
    {
        public Device m_dev;
        public MessageBasedSession m_dev_1;
        public Ivi.Visa.Interop.FormattedIO488 m_dev_2;
        public USBCtrl m_dev_USB;
        public SerialPort sp;
        public bool bLogic;

        public int Write(string str)
        {
            if (bLogic)
                return 0;

            if ((m_dev == null) && (m_dev_1 == null) && (sp == null) && (m_dev_2 == null) && (m_dev_USB == null))
            {
                //MessageBox.Show(MainForm.rm.GetString("StringDriverNotLoad"));
                return 1;
            }
            if (m_dev != null)
            {
                m_dev.Write(str);
            }
            else if (m_dev_1 != null)
            {
                m_dev_1.Write(str);
            }
            else if (m_dev_2 != null)
            {
                m_dev_2.WriteString(str, true);
            }
            else if (sp != null)
            {
                if (!sp.IsOpen)
                {
                    /*sp.Dispose();
                    string strName = sp.PortName;
                    int iBaudRate = sp.BaudRate;
                    sp = new SerialPort(strName, iBaudRate);*/
                    sp.Open();
                }
                char[] chaData = str.ToCharArray();
                sp.Write(chaData, 0, str.Length);
            }
            else if (m_dev_USB != null)
            {
                m_dev_USB.Write(str);
            }
            return 0;
        }

        public int Write(byte[] bytes)
        {
            if (bLogic)
                return 0;

            if ((m_dev == null) && (m_dev_1 == null) && (sp == null) && (m_dev_2 == null) && (m_dev_USB == null))
            {
                //MessageBox.Show(MainForm.rm.GetString("StringDriverNotLoad"));
                return 1;
            }
            if (m_dev != null)
            {
                m_dev.Write(bytes);
            }
            else if (m_dev_1 != null)
            {
                m_dev_1.Write(bytes);
            }
            else if (m_dev_2 != null)
            {
                m_dev_2.IO.Write(ref bytes, bytes.Length);
            }
            else if (sp != null)
            {
                if (!sp.IsOpen)
                {
                    /*sp.Dispose();
                    string strName = sp.PortName;
                    int iBaudRate = sp.BaudRate;
                    sp = new SerialPort(strName, iBaudRate);*/
                    sp.Open();
                }
                char[] chaData = System.Text.Encoding.ASCII.GetChars(bytes);
                sp.Write(chaData, 0, chaData.Length);
            }
            else if (m_dev_USB != null)
            {
                m_dev_USB.Write(bytes);
            }
            return 0;
        }

        public IAsyncResult BeginRead(int iCount, AsyncCallback callback, object state)
        {
            try
            {
                if (m_dev != null)
                    return m_dev.BeginRead(iCount, callback, state);
                else if (m_dev_1 != null)
                    return m_dev_1.BeginRead(iCount, callback, state);
                else
                    callback(null);
            }
            catch
            {
            }
            return null;
        }

        public byte[] EndReadByteArray(IAsyncResult ar)
        {
            try
            {
                if (m_dev != null)
                    return m_dev.EndReadByteArray(ar);
                else if (m_dev_1 != null)
                    return m_dev_1.EndReadByteArray(ar);
            }
            catch
            {
            }

            return null;
        }

        public string Read(string str)
        {
            string strResult = "";

            try
            {
                if (m_dev != null)
                {
                    if (str == null || str == "")
                        strResult = m_dev.ReadString();
                    else
                        strResult = m_dev.ReadString(Convert.ToInt32(str));
                }
                else if (m_dev_1 != null)
                {
                    if (str == null || str == "")
                        strResult = m_dev_1.ReadString();
                    else
                        strResult = m_dev_1.ReadString(Convert.ToInt32(str));
                }
                else if (m_dev_2 != null)
                {
                    if (str == null || str == "")
                        strResult = m_dev_2.ReadString();
                    else
                        strResult = Encoding.ASCII.GetString( m_dev_2.IO.Read(Convert.ToInt32(str)));
                }
                else if (sp != null)
                {
                    int iNumber = 64;
                    byte[] bytes = new byte[iNumber];
                    sp.ReadTimeout = 3000;
                    sp.Read(bytes, 0, iNumber);
                    strResult = "";
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        if (bytes[i] == 0)
                            break;
                        char c = Convert.ToChar(bytes[i]);
                        strResult += c.ToString();
                    }
                }
                else if (m_dev_USB != null)
                {
                    if (str == null || str == "")
                        return m_dev_USB.ReadString();
                    else
                        return m_dev_USB.ReadString(Convert.ToInt32(str));
                }
            }
            catch
            {
                return "Read Failed";
            }

            return strResult;
        }

        public byte[] ReadByteArray(int iCount, int iMeathod)
        {
            if (m_dev != null)
            {
                if (iMeathod == 1)
                    return m_dev.ReadByteArray(iCount);
                else
                {
                    IAsyncResult iRes = m_dev.BeginRead();
                    return m_dev.ReadByteArray(iCount);
                }
            }
            else if (m_dev_1 != null)
            {
                return m_dev_1.ReadByteArray(iCount);
            }
            else if (m_dev_2 != null)
            {
                return m_dev_2.IO.Read(iCount);
            }
            else if (m_dev_USB != null)
            {
                return m_dev_USB.ReadByteArray(iCount);
            }
            return null;
        }

        public byte[] ReadByteArray(int iMethod)
        {
            if (m_dev != null)
            {
                if (iMethod == 1)
                    return m_dev.ReadByteArray();
                else
                {
                    IAsyncResult iRes = m_dev.BeginRead();
                    return m_dev.EndReadByteArray(iRes);
                }
            }
            else if (m_dev_1 != null)
            {
                return m_dev_1.ReadByteArray();
            }
            else if (m_dev_2 != null)
            {
                return Encoding.ASCII.GetBytes( m_dev_2.ReadString());
            }
            else if (sp != null)
            {
                MessageBox.Show("Serial doesn't support ReadByteArray()");
                return null;
            }
            else if (m_dev_USB != null)
            {
                return m_dev_USB.ReadByteArray();
            }

            return null;
        }

        public void Reset()
        {
            if (m_dev != null)
                m_dev.Reset();
        }

        public void Wait(GpibStatusFlags iWaitFlag)
        {
            if (m_dev != null)
                m_dev.Wait(iWaitFlag);
        }

        public void Abort()
        {
            if (m_dev != null)
                m_dev.AbortAsynchronousIO();
        }

        public GpibStatusFlags GetCurrentStatus()
        {
            if (m_dev != null)
                return m_dev.GetCurrentStatus();
            return GpibStatusFlags.None;
        }

        public void SetEndOnEndOfString(bool b)
        {
            if (m_dev != null)
                m_dev.SetEndOnEndOfString = b;
        }

        public SerialPollFlags SerialPoll()
        {
            if (m_dev != null)
                return m_dev.SerialPoll();
            return SerialPollFlags.MessageAvailable;
        }

        public void Clear()
        {
            if (m_dev != null)
                m_dev.Clear();
            if (m_dev_1 != null)
                m_dev_1.Dispose();
            if (m_dev_2 != null)
                m_dev_2.IO.Close();
            if (sp != null)
                sp.Close();
            if (m_dev_USB != null)
                m_dev_USB.Close();
        }

        public void Close()
        {
            if (m_dev != null)
            {
                m_dev.Clear();
                m_dev.Dispose();
                m_dev = null;
            }
            if (m_dev_1 != null)
            {
                m_dev_1.Clear();
                m_dev_1.Dispose();
                m_dev_1 = null;
            }
            if (m_dev_2 != null)
            {
                m_dev_2.IO.Close();
                m_dev_2 = null;
            }
            if (sp != null)
            {
                if (sp.IsOpen)
                    sp.Close();
                sp.Dispose();
                sp = null;
            }
            if (m_dev_USB != null)
            {
                m_dev_USB.Close();
                m_dev_USB = null;
            }
        }

        public void WriteTo(string str)
        {
            if (m_dev != null)
            {
                IAsyncResult iRes = m_dev.BeginWrite(str);
                m_dev.EndWrite(iRes);
            }
            else if (m_dev_1 != null)
            {
                m_dev_1.Write(str);
            }
            else if (sp != null)
            {
                sp.Write(str);
            }
            else if (m_dev_USB != null)
            {
                m_dev_USB.Write(str);
            }
        }
    }

    public interface CLSAnalyzer
    {
        void AbortQPSweep();

        void Reset();

        string Online();

        string Initialize();

        void SetXAxisLog();

        void SetXAxisLin();

        void SwitchOffTraces();

        void SetCenterFrequency(double dFreq);

        void SetSpan(double dSpan);

        //void SetBargraphDetectors(bool bPeak, bool bAV, bool bQP);

        void SetBargraphDetectors(bool bPeak, bool bAV, bool bCAV, bool bQP);

        void SetTrace1Detector(string strDet);

        void SetTrace2Detector(string strDet);

        void SetTrace3Detector(string strDet);

        void FinalMeasure(double dFreq);

        double FinalMeasureSweep(double dFreq);

        void FinalMeasureMT(double dFreq, int iTime, string strRBW);

        double GetFinalMeasureQP();

        void SetLISN(string strLISNName);

        void SetLISN_L1();

        void SetLISN_L2();

        void SetLISN_L3();

        void SetLISN_N();

        double GetFinalMeasurePeak();

        void SetRefLevel(int iRefLevel);

        void SetLevelRange(int iLevelRange);

        double GetFinalMeasureAV();

        double GetFinalMeasureCAV();

        double MeasureAverage();

        double MarkPeak(int iTraceID);

        double MarkFreq();

        double MarkValue(int iTraceID);

        void SetStartFreq(double dStart);

        void SetStopFreq(double dStop);

        void SetUnit(string strUnit);

        void SetSweepContinuous(bool bContinuous);

        void SetScanContinuous(bool bContinuous);

        void SetReceiverMode();

        void SetAnalyzer();

        void SendCommand(string strCmd);

        void SetLimits(int iIndex, int iTraceIndex, string strLimitName, Array freqList, Array valList, int ArraySize, bool bLOG);

        bool OperationCompleted();

        void StartSweep();

        void StartScan();

        void SweepOnce();

        void StopScan();

        void SetSweepCount(int iCount);

        void SetSweepPoints(int iPoints);

        ArrayList ReadTrace(int iTraceID);

        ArrayList ReadScanTrace(int iTraceID);

        void SetSweepTime(double dSweepTime);

        void SetMaxHold(int iTrace);

        void SetCLRW(int iTrace);

        void SetDetectorAV(bool bON);

        void SetDetectorPeak(bool bON);

        void SetDetectorQP(bool bON);

        void SetAnalyzerParameters(string strRBW, string strVBW, double dSweepTime, string strInput, string strModu, string strAutoRange, string strAutoPreAmp, string str10dBMinAttn, Decimal dRFAttn, Decimal dRefLevel);

        void SetStepMode(string strMode);

        void SetScanRangeCount(int iCount);

        void SetScanRange(int i, double dStart, double dStop, double dStepSize, string strBW, double dMeasTime, bool bAutoRanging, double dATTn, bool bPAMP, bool bAutoPAMP, bool bMin10dB, string strCouple, string strModu);

        void SetScanRangeLog(int i, double dStart, double dStop, double dStepPercent, string strBW, double dMeasTime, bool bAutoRanging, double dATTn, bool bPAMP, bool bAutoPAMP, bool bMin10dB, string strCouple, string strModu);

        ArrayList ReadSegmentedTrace(int iTraceID);

        void SetInput(string str);

        void SetModu(string str);

        void SetFilter(string str);

        void Close();

        void Write(string str);

        void SetSweepAmpl(bool bAttAuto, double dAtt, bool b10dBAtt, bool bAutoPreAmpl, bool bPreAmpl);

        string GetOverLoad();

        string Read();

        bool IsOscilloscopeFFT();
    }

    public interface SgIf
    {
        void Write(string str);
        string Read(string str);
        string Initialize();
        string GetMyName();
        void SetCarrierFrequency(double dFreq); // in Hz
        //void SetPower(double dPower);
        //void SetPowerInt(int dPower);
        void SetPower(double dLevel, string strUnit);
        void PowerOff();
        void PowerOn();
        void SetNoneModulation();
        void SetOuterModulatioin();
        void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave );
        void SetFM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave );
        void SetPM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave );
        double SetAnywave(ArrayList alAnywave, double dMax, double dMin, string name);
        void SetAnywave(ArrayList alAnywave);
        void SetFreqSweep(double dFreq1, double dFreq2, double dTime, bool bLog, string strWaveForm);
        void StartFreqSweep();
        void StopFreqSweep();
        void SetDC();
        void SetDCOffset(double dVolt);
        void Close();
        void SetFileName(string filename);
        bool IsLogic();
        void ClearNonVolatile(int iPort);
        string Query(string str);

        void SetDC_Port2();
        void SetDCOffset_Port2(double dVolt);
        void PowerOff_Port2();
        void PowerOn_Port2();
        double SetAnywave_Port2(ArrayList alAnywave, double dMax, double dMin, string name);
        void SetCarrierFrequency_Port2(double dFreq);
        void SetPower_Port2(double dLevel, string strUnit);
        void SetSequence(string strSeqName, double dSampleRate, ArrayList alAnyWave,ArrayList alNames,
                          ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints);
        void ARBSync();
        void Clear();
        bool Online();
        bool SupportARBSequence();
        void SetSequence_Port2(string strSeqName, double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                          ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints);
        void SetCWPulse(double dFactor);
        void SetACPower(double dLevel, string strUnit);
        void SetImpedence(double dR);
        void SetACPower_Port2(double dLevel, string strUnit);
        void SetPolarity(bool bNormal);
        void SetPolarity_Port2(bool bNormal);

        void SetTestID(string text);
    }

    public interface MonitorIf
    {
        void Write(string st);
        string Read(string str);
        byte[] ReadByteArray();
        string Initialize();
        string Initialize(int iPort);
        string Online();
        void Close();
        string GetMyName();
        void SetCalibration(bool b);
        void SetFrequency(int iPort, double dFreq);
        double GetVoltage(int iPort);
        double GetCurrent(int iPort);
        double GetPower(int iPort);
        double GetFieldStrength(int iPort);
        double GetLevel(int iPort);
        void Increase(int iPort, double dStep);
        Object GetPerformance();
        string GetUnit();
        void SetMode(string mode);
        int GetResponsTime();
        void SetFileName(string filename);
        void ResetOutput(int iPort);
        void SetMinLevel(int iPort, double dMin);
        void SetWaitTime(DataGridView dgv);
    }

    public interface AmplifierIf
    {
        string Online();
        void Close();
        string Initialize();
        string Initialize(int iPort);
        string GetMyName();
        void PowerOn();
        void PowerOff();
        string GetTemprature();
        string GetStatus();
        bool OverCurrent();
        bool OverTempr();
        bool SystemOK();
        bool IsInterLock();
        void SetFileName(string filename);
        string Read(string str);
        void Write(string str);
    }
}
