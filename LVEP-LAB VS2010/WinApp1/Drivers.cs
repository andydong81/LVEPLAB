using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.IO;
using System.Collections;
using System.Reflection;
using System.Resources;
using System.Diagnostics;
using Ivi.Visa.Interop;
using System.IO.Ports;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using SGDRV;
using DriverIf;

namespace LFILAB
{
    public struct structDevDrv
    {
        public string strDevTypeName;
        public string strDevName;
        public structComm stComm;
        public structDev stDev;
        public CLSAnalyzer anaIf;
        public MonitorIf monitorIf;
        public SgIf sgIf;
        public MonitorIf perfmonitorIf;
        public AmplifierIf ampIf;
        public TmprChamberIf tmpChamberIf;
    }

    public class Drivers
    {
        public static ArrayList alDev = new ArrayList();

        private static int Search(string DevTypeName, string DevName, structComm stComm)
        {
            for (int i = 0; i < alDev.Count; i++)
            {
                structDevDrv st = (structDevDrv)alDev[i];
                if ((DevTypeName == st.strDevTypeName)
                    && (DevName == st.strDevName) && CommMatch(st.stComm, stComm))
                {
                    return i;
                }
            }

            for (int i = 0; i < alDev.Count; i++)
            {
                structDevDrv st = (structDevDrv)alDev[i];
                if (CommMatch(st.stComm, stComm))
                {
                    Release(st);
                    alDev.RemoveAt(i);
                    return -1;  
                }
            }

            return -1;  
        }

        private static bool CommMatch(structComm st1, structComm st2)
        {
            if ((st1.bNone != st2.bNone)
                || (st1.bExist != st2.bExist)
                || (st1.bLogic != st2.bLogic)
                || (st1.bGPIB != st2.bGPIB)
                || (st1.bLAN != st2.bLAN)
                || (st1.bSerial != st2.bSerial)
                || (st1.bUSB != st2.bUSB))
            {
                return false;
            }

            if (st1.bLogic == true)
                return true;

            if (st1.bGPIB == true)
            {
                if (st1.strGPIBAddr == st2.strGPIBAddr)
                    return true;
                else
                    return false;
            }

            if (st1.bLAN == true)
            {
                if (st1.strLANAddr == st2.strLANAddr)
                    return true;
                else
                    return false;
            }

            if (st1.bSerial == true)
            {
                if ((st1.strComNumber == st2.strComNumber)
                    && (st1.iBaudRate == st2.iBaudRate)
                    && (st1.iDataBits == st2.iDataBits)
                    && (st1.strParity == st2.strParity)
                    && (st1.strStopBit == st2.strStopBit)
                    && (st1.strFlowCtrl == st2.strFlowCtrl))
                {
                    return true;
                }
                else
                    return false;
            }

            if (st1.bUSB == true)
            {
                if ((st1.strUSBVid == st2.strUSBVid)
                    && (st1.strUSBPid == st2.strUSBPid))
                {
                    return true;
                }
                else
                    return false;
            }

            return false;

        }

        private static void Release(structDevDrv stDevDrv)
        {
            structDev stDev = stDevDrv.stDev;
            if (stDev.m_dev != null)
                stDev.m_dev.Dispose();
            if (stDev.m_dev_1 != null)
                stDev.m_dev_1.Dispose();
            if (stDev.sp != null)
                stDev.sp.Dispose();

            switch (stDevDrv.strDevTypeName)
            {
                case MainForm.strAmplifierName:
                    if (stDevDrv.ampIf != null)
                        stDevDrv.ampIf.Close();
                    break;
                case MainForm.strSignalGeneratorName:
                    if (stDevDrv.sgIf != null)
                        stDevDrv.sgIf.Close();
                    break;
                case MainForm.strOcsilloscopeName:
                    if (stDevDrv.monitorIf != null)
                        stDevDrv.monitorIf.Close();
                    break;
                default:
                    break;
            }
        }
        
        private static structDevDrv CreateDevDrv(string devTypeName, string devName, structComm stComm, structDev stDev, object driverPerformer)
        {
            structDevDrv stDevDrv = new structDevDrv();
            stDevDrv.strDevTypeName = devTypeName;
            stDevDrv.strDevName = devName;
            stDevDrv.stComm = stComm;
            stDevDrv.stDev = stDev;
            switch (devTypeName)
            {
                case MainForm.strSignalGeneratorName:
                    stDevDrv.sgIf = (SgIf)driverPerformer;
                    break;

                case MainForm.strOcsilloscopeName:
                    stDevDrv.monitorIf = (MonitorIf)driverPerformer;
                    break;

                case MainForm.strAmplifierName:
                    stDevDrv.ampIf = (AmplifierIf)driverPerformer;
                    break;

                case MainForm.strWarmBoxName:
                    stDevDrv.tmpChamberIf = (TmprChamberIf)driverPerformer;
                    break;

                default:
                    break;

            }
            return stDevDrv;
        }
       
        public static MonitorIf LoadMonitorDriver(string path, string DevType, string DevName, string Address, structComm stComm)
        {
            MonitorIf driverPerformer = null;
            try
            {
                Assembly a = Assembly.LoadFrom(path);

                if (stComm.bCustom)
                    DevName = "MonGeneric";

                if (a != null)
                {
                    Type dType = null;
                    Type[] types = Array.FindAll<Type>(a.GetTypes(), delegate(Type type) { return type.GetInterface("MonitorIf") != null; });

                    for (int i = 0; i < types.Length; i++)
                    {
                        if (types[i].Name == DevName)
                        {
                            dType = types[i];
                            break;
                        }
                    }

                   
                    if (dType != null)
                    {
                        driverPerformer = (MonitorIf)Activator.CreateInstance(dType, Address);
                        driverPerformer.SetFileName(stComm.strDriverName);
                        driverPerformer.SetWaitTime(stComm.dgvWaitTime);
                    }
                }
            }
            catch (Exception ex)
            {
                /*Utils.ProcessEx(ex.Message);
                if (MainForm.iLan == 1)
                    MessageBox.Show("监视设备未装载");
                else
                    MessageBox.Show("Monitor not loaded");*/
                return null;
            }
            structDev stDev = new structDev();
            structDevDrv stDevDrv = CreateDevDrv(DevType, stComm.strDriverName, stComm, stDev, driverPerformer);
            stDevDrv.monitorIf = driverPerformer;
            alDev.Add(stDevDrv);
            return driverPerformer;
        }

        public static MonitorIf LoadMonitorDriver(ref structComm stComm)
        {
            MonitorIf driverPerformer = null;
            string path = MainForm.m_WorkDir + "\\MonitorDrivers\\MonitorDrivers.dll";
            string DevName = stComm.strDriverName;
            string addr = GetAddress(stComm);
            int iResult = Search(MainForm.strMonitorName, DevName, stComm);
            if (iResult == -2)
                return null;
            else if (iResult == -1)
            {
                driverPerformer = LoadMonitorDriver(path, "Monitor", DevName, addr, stComm);
            }
            else
            {
                structDevDrv stDevDrv1 = ((structDevDrv)alDev[iResult]);
                driverPerformer = stDevDrv1.monitorIf;
            }

            if (driverPerformer == null)
                return null;

            stComm.iResponseTime = driverPerformer.GetResponsTime();
            if (driverPerformer.Online() == "")
            {
                return driverPerformer;
            }

            driverPerformer.Close();
            if (iResult >= 0)
                alDev.RemoveAt(iResult);
            driverPerformer = LoadMonitorDriver(path, MainForm.strMonitorName, DevName, addr, stComm);

            return driverPerformer;
        }

        public static SgIf LoadSGDriver(structComm stComm)
        {
            SgIf driverPerformer = null;
            string path = MainForm.m_WorkDir + "\\SGDrivers\\SGDRIVERS.dll";
            string devName = stComm.strDriverName;
            string address = GetAddress(stComm);

            int iResult = Search(MainForm.strSignalGeneratorName, stComm.strDriverName, stComm);
            if (iResult == -2)
                return null;
            else if (iResult == -1)
            {
                try
                {
                    Assembly a = Assembly.LoadFrom(path);
                    if (stComm.bCustom)
                        devName = "SGGeneric";

                    if (a != null)
                    {
                        Type dType = null;
                        Type[] types = Array.FindAll<Type>(a.GetTypes(), delegate(Type type) { return type.GetInterface("SgIf") != null; });

                        for (int i = 0; i < types.Length; i++)
                        {
                            if (types[i].Name == devName)
                            {
                                dType = types[i];
                                break;
                            }
                        }

                        if (dType != null)
                        {
                            driverPerformer = (SgIf)Activator.CreateInstance(dType, address);

                            if (driverPerformer != null)
                            {
                            }
                            else
                            {
                                MessageBox.Show("SG Driver implementation was not successfully loaded!!");
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    //MessageBox.Show("SG: 1." + ex.Message);
                    return null;
                }

                try
                {
                    driverPerformer.SetFileName(stComm.strDriverName);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("SG: 2." + ex.Message);
                    return null;
                }

                structDev stDev = new structDev();
                structDevDrv stDevDrv = CreateDevDrv(MainForm.strSignalGeneratorName, stComm.strDriverName, stComm, stDev, driverPerformer);
                alDev.Add(stDevDrv);
                return driverPerformer;
            }

            return ((structDevDrv)alDev[iResult]).sgIf;
        }

        public static AmplifierIf LoadAmpDriver(structComm stComm)
        {
            AmplifierIf driverPerformer = null;
            string path = MainForm.m_WorkDir + "\\AmplifierDrivers\\AMPLIFIER.dll";
            string devName = stComm.strDriverName;
            string address = GetAddress(stComm);

            int iResult = Search(MainForm.strAmplifierName, stComm.strDriverName, stComm);
            if (iResult == -2)
                return null;
            else if (iResult == -1)
            {
                try
                {
                    Assembly a = Assembly.LoadFrom(path);
                    if (stComm.bCustom)
                        devName = "AmpGeneric";

                    if (a != null)
                    {
                        Type dType = null;
                        Type[] types = Array.FindAll<Type>(a.GetTypes(), delegate(Type type) { return type.GetInterface("AmplifierIf") != null; });

                        for (int i = 0; i < types.Length; i++)
                        {
                            if (types[i].Name == devName)
                            {
                                dType = types[i];
                                break;
                            }
                        }

                        if (dType != null)
                        {
                            driverPerformer = (AmplifierIf)Activator.CreateInstance(dType, address);

                            if (driverPerformer != null)
                            {
                                Trace.Write("Driver implementation has been successfully loaded!");
                            }
                            else
                            {
                                Trace.Write("Driver implementation was not successfully loaded!!");
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Trace.Write(ex.Message);
                    return null;
                }

                try
                {
                    driverPerformer.SetFileName(stComm.strDriverName);
                }
                catch
                {
                    return null;
                }

                structDev stDev = new structDev();
                structDevDrv stDevDrv = CreateDevDrv(MainForm.strAmplifierName, stComm.strDriverName, stComm, stDev, driverPerformer);
                alDev.Add(stDevDrv);
                return driverPerformer;
            }

            return ((structDevDrv)alDev[iResult]).ampIf;
        }

        public static TmprChamberIf LoadTmprChamberDriver(structComm stComm)
        {
            TmprChamberIf driverPerformer = null;
            string path = MainForm.m_WorkDir + "\\TmprChamberDrivers\\TmprChamber.dll";
            string devName = stComm.strDriverName;
            string address = GetAddress(stComm);

            int iResult = Search(MainForm.strWarmBoxName, stComm.strDriverName, stComm);
            if (iResult == -2)
                return null;
            else if (iResult == -1)
            {
                try
                {
                    Assembly a = Assembly.LoadFrom(path);

                    if (a != null)
                    {
                        Type dType = null;
                        Type[] types = Array.FindAll<Type>(a.GetTypes(), delegate(Type type) { return type.GetInterface("TmprChamberIf") != null; });

                        for (int i = 0; i < types.Length; i++)
                        {
                            if (types[i].Name == devName)
                            {
                                dType = types[i];
                                break;
                            }
                        }

                        if (dType != null)
                        {
                            driverPerformer = (TmprChamberIf)Activator.CreateInstance(dType, address);

                            if (driverPerformer != null)
                            {
                                Trace.Write("Driver implementation has been successfully loaded!");
                            }
                            else
                            {
                                Trace.Write("Driver implementation was not successfully loaded!!");
                            }
                        }
                    }

                }
                
                catch (Exception ex)
                {
                    Trace.Write(ex.Message);
                    return null;
                }

                structDev stDev = new structDev();
                structDevDrv stDevDrv = CreateDevDrv(MainForm.strWarmBoxName, stComm.strDriverName, stComm, stDev, driverPerformer);
                alDev.Add(stDevDrv);
                return driverPerformer;
            }

            return ((structDevDrv)alDev[iResult]).tmpChamberIf;
        }

        public static void Remove(structComm st)
        {
            for (int i = 0; i < alDev.Count; i++)
            {
                structDevDrv stDevDrvs = (structDevDrv)alDev[i];
                structComm stComm = stDevDrvs.stComm;
                if ((st.bGPIB == true) && (stComm.bGPIB == true))
                {
                    if (st.strGPIBAddr == stComm.strGPIBAddr)
                    {
                        alDev.RemoveAt(i);
                        break;
                    }
                }

                if ((st.bLAN == true) && (stComm.bLAN == true))
                {
                    if (st.strLANAddr == stComm.strLANAddr)
                    {
                        alDev.RemoveAt(i);
                        break;
                    }
                }

                if ((st.bSerial == true) && (stComm.bSerial == true))
                {
                    if (st.strComNumber == stComm.strComNumber)
                    {
                        alDev.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        public static string GetAddress(structComm st)
        {
            string address = "";
            if (st.bGPIB)
                address = st.strGPIBAddr;
            else if (st.bLAN)
                address = st.strLANAddr;
            else if (st.bSerial)
                address = "RS232/" + st.strComNumber + "/" + st.iBaudRate.ToString();
            else if (st.bUSB)
                address = "USB/" + st.strUSBVid + "-" + st.strUSBPid;

            return address;
        }

        public static string[] strReceivers = new string[] { "RSESR", "RSESU", "RSESCI", "RSESL", "RSFSV", "N9038A", "E4440A", "E7405A", "RSFSL", "N9010A", "RSESIB26", "LOGICANA", "RTM1052_FFT", "RTO1022_FFT" };
        public static bool IsReceiver(string str)
        {
            for (int i = 0; i < strReceivers.Length; i++)
            {
                if (strReceivers[i] == str)
                    return true;
            }

            return false;
        }

        public static string[] strMonitors = new string[] { "LogicVM", "Angilent34401A" };

        public static string[] strSG = new string[] { "LogicSG", "Angilent33220A", "Angilent33500B", "HAMEG", "DDS3005", 
                             "RS_HMF2525", "Angilent33521B", "AWG2500","AWG3200", "Hantek1025G", "PFS_3016", "IT_M3902C", "TTG_A12C", "NSG5500",
                             "AWGCI230", "PFS_3001", "Chroma", "Hantek3000B", "SGGeneric", "SDG2XF", "EA_7637", "SDG2042X" , "FY6300","ESC3020","ESC7637", "TTG_7637", "PBZR2"};


        public static string[] strOcsilloscopes = new string[] { "RTM_1054", "RTO_1022", "LogicVM" };

        public static string[] strPerformanceMonitors = new string[] { "" };

        public static string[] strAmplifiers = new string[] { "LogicAMPL", "BonnAMPL" };

        public static string[] strTmprChambers = new string[] { "LogicTmprChamber", "PHR714W" };
    }
}
