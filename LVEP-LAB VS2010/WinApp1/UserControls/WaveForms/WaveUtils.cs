using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DriverIf;
using LFILAB.HwSetup;
using System.Windows.Forms;

namespace LFILAB
{
    public static class WaveUtils
    {
        public static bool LoadCalDevices( MainForm m_mf, string strTmplName, ref structCalDevices st)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            st = new structCalDevices();

            if (strTmplName == "_16750_2_Cal")
            {
                _16750_2_Cali _16750 = hsf.Get_16750_2_Cal();

                SgIf m_sgIf = _16750.GetSGIf();
                if (m_sgIf == null)
                    return false;

                MonitorIf monIfCal = _16750.GetOscIf_Voltage();
                if (monIfCal == null)
                    return false;

                st.sgIf = m_sgIf;
                st.monIfCal = monIfCal;

                st.iCalInternalPort = _16750.GetOscInternalPort_Voltage();
                st.strCalCoupleMode = Utils.GetCoupleMode(_16750.IsVoltageProbeHighZ(), _16750.GetVoltageProbeCoupleMode());
                st.dCalProbeFactor = _16750.GetVoltageProbeFactor();

                return true;
            }
            else if (strTmplName == "_7637_2_Cal")
            {
                _7637_2_Cali _7637_2_cal = hsf.Get_7637_2_Cal();

                SgIf m_sgIf = _7637_2_cal.GetSGIf();
                if (m_sgIf == null)
                    return false;

                MonitorIf monIfCal = _7637_2_cal.GetOscIf_Voltage();
                if (monIfCal == null)
                    return false;

                st.sgIf_2 = m_sgIf;
                st.monIfCal = monIfCal;

                st.iCalInternalPort = _7637_2_cal.GetOscInternalPort_Voltage();
                st.strCalCoupleMode = Utils.GetCoupleMode(_7637_2_cal.IsVoltageProbeHighZ(), _7637_2_cal.GetVoltageProbeCoupleMode());
                st.dCalProbeFactor = _7637_2_cal.GetVoltageProbeFactor();

                return true;
            }

            return false;
        }

        public static void GetCalParms(MainForm m_mf, string strTmplName, ref int iCalPort, ref string strCalCoupleMode, ref double dProbeFactor)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();

            if (strTmplName == "_16750_2_Cal")
            {
                _16750_2_Cali _16750 = hsf.Get_16750_2_Cal();

                iCalPort = _16750.GetOscInternalPort_Voltage();
                strCalCoupleMode = Utils.GetCoupleMode(_16750.IsVoltageProbeHighZ(), _16750.GetVoltageProbeCoupleMode());
                dProbeFactor = _16750.GetVoltageProbeFactor();
            }
            else if (strTmplName == "_7637_2_Cal")
            {
                _7637_2_Cali _7637_2_cal = hsf.Get_7637_2_Cal();

                iCalPort = _7637_2_cal.GetOscInternalPort_Voltage();
                strCalCoupleMode = Utils.GetCoupleMode(_7637_2_cal.IsVoltageProbeHighZ(), _7637_2_cal.GetVoltageProbeCoupleMode());
                dProbeFactor = _7637_2_cal.GetVoltageProbeFactor();
            }
        }

        public static bool LoadTestDevices(MainForm mf, string tmplName, string strSg_2, bool bMonV, bool bMonI, bool bCapture, ref structTestDevices st)
        {
            HardwareSetupForm hsf = mf.GetHardwareSetupForm();
            st = new structTestDevices();
            hsf.LoadHardwareSetup("");
            if (tmplName == "_16750_2_Test")
            {
                _16750_2_Test _16750 = hsf.Get_16750_2_Test();
                 //_16750.lo
                st.sgIf = _16750.GetSGIf();
                if (st.sgIf == null)
                    return false;

                if (bMonV)
                {
                    st.monIf_Voltage = _16750.GetOscIf_Voltage();
                    if (st.monIf_Voltage == null)
                        return false;

                    st.iVoltageInternalPort = _16750.GetOscInternalPort_Voltage();
                    st.strVoltageCoupleMode = Utils.GetCoupleMode(_16750.IsVoltageProbeHighZ(), _16750.GetVoltageProbeCoupleMode());
                    st.dVoltageProbeFactor = _16750.GetVoltageProbeFactor();
                }

                if (bMonI)
                {
                    st.monIf_Current = _16750.GetOscIf_Current();
                    if (st.monIf_Current == null)
                        return false;

                    structComm stComm = _16750.GetCurrentProbeParms();
                    st.iCurrentInternalPort = _16750.GetOscInternalPort_Current();
                    st.strCurrentCoupleMode = Utils.GetCoupleMode(stComm.bHighZ, stComm.stCurrentProbe.strCoupleMode);
                    st.dCurrentProbeFactor = stComm.stCurrentProbe.dScale;
                    st.dCurrentRange = stComm.dCurrentRange;
                }

                if (bCapture)
                {
                    st.monIf_Capture = _16750.GetOscIf_Capture();
                    if (st.monIf_Current == null)
                        return false;

                    st.iCaptrueInternalPort = _16750.GetOscInternalPort_Capture();
                    st.strCaptureCoupleMode = Utils.GetCoupleMode(_16750.IsCaptureProbeHighZ(), _16750.GetCaptureProbeCoupleMode());
                    st.dCaptureProbeFactor = _16750.GetCaptureProbeFactor();
                    st.iCaptureTriggerPort = _16750.GetOscInternalPort_Capture();
                }
                st.tmprChamberIf = _16750.GetTmprChamberIf();
                return true;
            }
            else if (tmplName == "_7637_2_Test")
            {
                _7637_2_Test __7637_2_Test1 = hsf.Get_7637_2_Test();

                SgIf m_sgIf = __7637_2_Test1.GetSGIf();
                if (m_sgIf == null)
                    return false;

                if (bMonV)
                {
                    st.monIf_Voltage = __7637_2_Test1.GetOscIf_Voltage();
                    if (st.monIf_Voltage == null)
                        return false;

                    st.iVoltageInternalPort = __7637_2_Test1.GetOscInternalPort_Voltage();
                    st.strVoltageCoupleMode = Utils.GetCoupleMode(__7637_2_Test1.IsVoltageProbeHighZ(), __7637_2_Test1.GetVoltageProbeCoupleMode());
                    st.dVoltageProbeFactor = __7637_2_Test1.GetVoltageProbeFactor();
                }

                if (bMonI)
                {
                    st.monIf_Current = __7637_2_Test1.GetOscIf_Current();
                    if (st.monIf_Current == null)
                        return false;

                    structComm stComm = __7637_2_Test1.GetCurrentProbeParms();
                    st.iCurrentInternalPort = stComm.iInternalPort;
                    st.strCurrentCoupleMode = Utils.GetCoupleMode(stComm.bHighZ, stComm.stCurrentProbe.strCoupleMode);
                    st.dCurrentProbeFactor = stComm.stCurrentProbe.dScale;
                    st.dCurrentRange = stComm.dCurrentRange;
                }

                if (bCapture)
                {
                    st.monIf_Current = __7637_2_Test1.GetOscIf_Capture();
                    if (st.monIf_Current == null)
                        return false;

                    st.iCaptrueInternalPort = __7637_2_Test1.GetOscInternalPort_Capture();
                    st.strCaptureCoupleMode = Utils.GetCoupleMode(__7637_2_Test1.IsCaptureProbeHighZ(), __7637_2_Test1.GetCaptureProbeCoupleMode());
                    st.dCaptureProbeFactor = __7637_2_Test1.GetCaptureProbeFactor();
                    st.iCaptureTriggerPort = __7637_2_Test1.GetOscInternalPort_Capture();
                }

                return true;
            }
            else if (tmplName == "_PFS_1_Test")
            {
                _PFS_1_Test __PFS_1_Test1 = hsf.Get_PFS_1_Test();

                SgIf m_sgIf = __PFS_1_Test1.GetSGIf();
                if (m_sgIf == null)
                    return false;
                st.sgIf = m_sgIf;
                if (bMonV)
                {
                    st.monIf_Voltage = __PFS_1_Test1.GetOscIf_Voltage();
                    if (st.monIf_Voltage == null)
                        return false;

                    st.iVoltageInternalPort = __PFS_1_Test1.GetOscInternalPort_Voltage();
                    st.strVoltageCoupleMode = Utils.GetCoupleMode(__PFS_1_Test1.IsVoltageProbeHighZ(), __PFS_1_Test1.GetVoltageProbeCoupleMode());
                    st.dVoltageProbeFactor = __PFS_1_Test1.GetVoltageProbeFactor();
                }

                if (bMonI)
                {
                    st.monIf_Current = __PFS_1_Test1.GetOscIf_Current();
                    if (st.monIf_Current == null)
                        return false;

                    structComm stComm = __PFS_1_Test1.GetCurrentProbeParms();
                    st.iCurrentInternalPort = __PFS_1_Test1.GetOscInternalPort_Current();
                    st.strCurrentCoupleMode = Utils.GetCoupleMode(stComm.bHighZ, stComm.stCurrentProbe.strCoupleMode);
                    st.dCurrentProbeFactor = stComm.stCurrentProbe.dScale;
                    st.dCurrentRange = stComm.dCurrentRange;
                }

                if (bCapture)
                {
                    st.monIf_Capture = __PFS_1_Test1.GetOscIf_Capture();
                    if (st.monIf_Capture == null)
                        return false;

                    st.iCaptrueInternalPort = __PFS_1_Test1.GetOscInternalPort_Capture();
                    st.strCaptureCoupleMode = Utils.GetCoupleMode(__PFS_1_Test1.IsCaptureProbeHighZ(), __PFS_1_Test1.GetCaptureProbeCoupleMode());
                    st.dCaptureProbeFactor = __PFS_1_Test1.GetCaptureProbeFactor();
                    st.iCaptureTriggerPort = __PFS_1_Test1.GetOscInternalPort_Capture();
                }

                return true;
            }

            else if (tmplName == "_PBZ_1_Test")
            {
                _PBZ_1_Test __PBZ_1_Test1 = hsf.Get_PBZ_1_Test();

                SgIf m_sgIf = __PBZ_1_Test1.GetSGIf();
                if (m_sgIf == null)
                    return false;
                st.sgIf = m_sgIf;
                if (bMonV)
                {
                    st.monIf_Voltage = __PBZ_1_Test1.GetOscIf_Voltage();
                    if (st.monIf_Voltage == null)
                        return false;

                    st.iVoltageInternalPort = __PBZ_1_Test1.GetOscInternalPort_Voltage();
                    st.strVoltageCoupleMode = Utils.GetCoupleMode(__PBZ_1_Test1.IsVoltageProbeHighZ(), __PBZ_1_Test1.GetVoltageProbeCoupleMode());
                    st.dVoltageProbeFactor = __PBZ_1_Test1.GetVoltageProbeFactor();
                }

                if (bMonI)
                {
                    st.monIf_Current = __PBZ_1_Test1.GetOscIf_Current();
                    if (st.monIf_Current == null)
                        return false;

                    structComm stComm = __PBZ_1_Test1.GetCurrentProbeParms();
                    st.iCurrentInternalPort = __PBZ_1_Test1.GetOscInternalPort_Current();
                    st.strCurrentCoupleMode = Utils.GetCoupleMode(stComm.bHighZ, stComm.stCurrentProbe.strCoupleMode);
                    st.dCurrentProbeFactor = stComm.stCurrentProbe.dScale;
                    st.dCurrentRange = stComm.dCurrentRange;
                }

                if (bCapture)
                {
                    st.monIf_Capture = __PBZ_1_Test1.GetOscIf_Capture();
                    if (st.monIf_Capture == null)
                        return false;

                    st.iCaptrueInternalPort = __PBZ_1_Test1.GetOscInternalPort_Capture();
                    st.strCaptureCoupleMode = Utils.GetCoupleMode(__PBZ_1_Test1.IsCaptureProbeHighZ(), __PBZ_1_Test1.GetCaptureProbeCoupleMode());
                    st.dCaptureProbeFactor = __PBZ_1_Test1.GetCaptureProbeFactor();
                    st.iCaptureTriggerPort = __PBZ_1_Test1.GetOscInternalPort_Capture();
                }

                return true;
            }

            return false;
        }

        public static void InitTestDevices(structTestDevices st, structOscCalParms st1, double dMinV, double dMaxV)
        {
            if (st.monIf_Voltage != null)
                st.monIf_Voltage.Initialize();
            if (st.monIf_Current != null)
                st.monIf_Current.Initialize();
            if (st.monIf_Capture != null)
                st.monIf_Capture.Initialize();

            for (int i = 0; i < 4; i++)
            {
                if (st.monIf_Voltage != null)
                    st.monIf_Voltage.SetChannel(i, false);
                if (st.monIf_Current != null)
                    st.monIf_Current.SetChannel(i, false);
                if (st.monIf_Capture != null)
                    st.monIf_Capture.SetChannel(i, false);
            }

            if (st.monIf_Voltage != null)
            {
                st.monIf_Voltage.SetChannel(st.iVoltageInternalPort, true);
                st.monIf_Voltage.SetProbeScale(st.iVoltageInternalPort, st.dVoltageProbeFactor);
                st.monIf_Voltage.SetProbeUnit(st.iVoltageInternalPort, "V");
                st.monIf_Voltage.SetCoupleMode(st.iVoltageInternalPort, st.strVoltageCoupleMode);
                st.monIf_Voltage.SetVoltageRange(st.iVoltageInternalPort, GetVoltageRange(dMinV, dMaxV));
                if (dMaxV >= 25 && st.dVoltageProbeFactor == 1)
                {
                    st.monIf_Voltage.Write("CHANnel" + (st.iVoltageInternalPort + 1).ToString() + ":POSition -3");
                }
                else if (dMinV <= -25 && st.dVoltageProbeFactor == 1)
                {
                    st.monIf_Voltage.Write("CHANnel" + (st.iVoltageInternalPort + 1).ToString() + ":POSition 3");
                }
                else
                {
                    st.monIf_Voltage.Write("CHANnel" + (st.iVoltageInternalPort + 1).ToString() + ":POSition 0");
                }
                st.monIf_Voltage.SetTimeRange(10);
            }
            if (st.monIf_Current != null)
            {
                st.monIf_Current.SetChannel(st.iCurrentInternalPort, true);
                st.monIf_Current.SetProbeScale(st.iCurrentInternalPort, st.dCurrentProbeFactor);
                st.monIf_Current.SetProbeUnit(st.iCurrentInternalPort, "A");
                st.monIf_Current.SetCoupleMode(st.iCurrentInternalPort, st.strCurrentCoupleMode);
                st.monIf_Current.SetVoltageRange(st.iCurrentInternalPort, st.dCurrentRange);
                st.monIf_Current.SetTimeRange(10);
            }
            if (st.monIf_Capture != null)
            {
                st.monIf_Capture.SetChannel(st.iCaptrueInternalPort, true);
                st.monIf_Capture.SetProbeScale(st.iCaptrueInternalPort, st1.dProbeScale);
                st.monIf_Capture.SetCoupleMode(st.iCaptrueInternalPort, st1.strCoupleMode);
                st.monIf_Capture.SetTimeRange(st1.dTimeRange);
                st.monIf_Capture.SetTriggerType(st1.strTriggerType);
                st.monIf_Capture.SetTriggerMode(st1.strTriggerMode);
                st.monIf_Capture.SetTriggerSource(GetTriggerCh(st1.strTriggerSource));
                st.monIf_Capture.SetTriggerLevel(st1.dTriggerLevel);
            }

            if (st.monIf_Voltage != null)
                st.monIf_Voltage.Stop();
            if (st.monIf_Current != null)
                st.monIf_Current.Stop();
            if (st.monIf_Capture != null)
                st.monIf_Capture.Stop();
        }

        public static int GetTriggerCh(string strCh)
        {
            string text = Utils.TrimStart(strCh, "CH");
            return Convert.ToInt32(text);
        }

        public static double GetVoltageRange(double min, double max)
        {
            double dMax = Math.Max(Math.Abs(max), Math.Abs(min));
            return dMax * 2 * 1.3;
        }
    }

    public struct structCalDevices
    {
        public SgIf sgIf;
        public SgIf sgIf_2;
        public MonitorIf monIfCal;
        public int iCalInternalPort;
        public string strCalCoupleMode;
        public double dCalProbeFactor;
    }

    public struct structTestDevices
    {
        public SgIf sgIf;
        public SgIf sgIf_2;
        public MonitorIf monIf_Voltage;
        public int iVoltageInternalPort;
        public string strVoltageCoupleMode;
        public double dVoltageProbeFactor;
        public MonitorIf monIf_Current;
        public int iCurrentInternalPort;
        public string strCurrentCoupleMode;
        public double dCurrentProbeFactor;
        public double dCurrentRange;
        public MonitorIf monIf_Capture;
        public int iCaptrueInternalPort;
        public int iCaptureTriggerPort;
        public string strCaptureCoupleMode;
        public double dCaptureProbeFactor;
        public TmprChamberIf tmprChamberIf;
    }
}
