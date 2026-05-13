using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Resources;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Core;
using Microsoft.Office.Interop;
using System.Reflection;
using Word = Microsoft.Office.Interop.Word;
using O2S.Components.PDFRender4NET;
using System.Drawing.Printing;
using O2S.Components.PDFRender4NET.Printing;
using System.Threading;
using System.Collections;
using System.Runtime.InteropServices;
using ICSharpCode.SharpZipLib.BZip2;
using ICSharpCode.SharpZipLib.Zip;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using ICSharpCode.SharpZipLib.GZip;
using System.Net;
using LFILAB.Devices;
using LFILAB.CustomWaveForms;
using System.Security.Cryptography;
using System.Management;

namespace LFILAB
{
    public partial class MainForm : Form
    {
        LoginForm lf;
        public static string strVersion = "2.1";

        TreeView m_tv;
        NavigateForm nf;

        public static string m_WorkDir = Directory.GetCurrentDirectory();
        public static string m_DataDir = "D:\\CDIL\\LFTLAB";

        public static string currentUser = "";
        public static int currentUserLevel = 1;

        public static string strAccountFileName = "Account.txt";

        public static string strCustomWaveFormTestDir = "\\CustomWaveFormTest";
        public const string strCustomWaveFormTestName = "CustomWaveFormTest";
        public const string strCustomWaveFormTestSuffix = ".cwf";

        public static string strMonitorName = "Monitor";
        public static string strDeviceDir = "\\Device";
        public const string strDeviceName = "Device";
        public static string strDeviceSuffix = ".dev";
        public static string strAmplifierDir = "\\Device\\Amplifier";
        public const string strAmplifierName = "Amplifier";
        public static string strAmplifierSuffix = ".dev";
        public static string strSignalGeneratorDir = "\\Device\\SignalGenerator";
        public const string strSignalGeneratorName = "SignalGenerator";
        public static string strSignalGeneratorSuffix = ".dev";
        public static string strOcsilloscopeDir = "\\Device\\Oscilloscope";
        public const string strOcsilloscopeName = "Oscilloscope";
        public static string strOcsilloscopeSuffix = ".dev";

        public static string strStandardTestName = "StandardTest";
        public static string strStandardTestBaseDir = "";
        public const string strUserTestName = "UserTest";
        public static string strUserTestDir = "";
        public const string strTestSuffix = ".elf";

        public const string strISO16750TestStandardName = "ISO16750"; // Test Standard
        public const string strSuperImposedAVName = "SuperImposedAV"; // Test Item
        public static string strSuperImposedAVDir = "";
        public const string strMomentoryDropName = "MomentoryDrop";
        public static string strMomentoryDropDir = "";
        public const string strVoltageDropName = "VoltageDrop";
        public static string strVoltageDropDir = "";
        public const string strStartingProfileName = "StartingProfile";
        public static string strStartingProfileDir = "";
        public const string strLoadDumpName = "LoadDump";
        public static string strLoadDumpDir = "";

        public const string strFMC1278StandardName = "FMC1278";
        public const string strCI210Name = "CI210";
        public static string strCI210Dir = "";
        public const string strCI220_Mode1_Name = "CI220_Mode1";
        public static string strCI220_Mode1_Dir = "";
        public const string strCI220_Mode2_Name = "CI220_Mode2";
        public static string strCI220_Mode2_Dir = "";
        public const string strCI220_Mode3_Name = "CI220_Mode3";
        public static string strCI220_Mode3_Dir = "";
        public const string strCI230Name = "CI230";
        public static string strCI230Dir = "";
        public const string strCI231Name = "CI231";
        public static string strCI231Dir = "";
        public const string strCI250Name = "CI250";
        public static string strCI250Dir = "";
        public const string strCI260Name = "CI260";
        public static string strCI260Dir = "";
        public const string strCI260_V3_Name = "CI260_V3";
        public static string strCI260_V3_Dir = "";
        public const string strRI130_Mode2_Name = "RI130_Mode2";
        public static string strRI130_Mode2_Dir = "";
        public const string strRI130_Mode3_Name = "RI130_Mode3";
        public static string strRI130_Mode3_Dir = "";
        public const string strRE321Name = "RE321";
        public static string strRE321Dir = "";
        public const string strTTG_A12CName = "TTG_A12C";
        public static string strTTG_A12CDir = "";
        public const string strPFS3001_Name = "PFS3001";
        public static string strPFS3001_Dir = "";
        public const string strAWG_CI230_Name = "AWG_CI230";
        public static string strAWG_CI230_Dir = "";
        public const string strSIG_CI250_Name = "SIG_CI250";
        public static string strSIG_CI250_Dir = "";


        public const string strVolksWagenStandardName = "VolksWagen";
        public const string strVW_EHV_9_Name = "VW_EHV_9";
        public static string strVW_EHV_9_Dir = "";
        public const string strVW_EHV_10_Name = "VW_EHV_10";
        public static string strVW_EHV_10_Dir = "";

        public const string strISO7637_2_StandardName = "ISO7637_2";
        public const string strIOS7637_2_Pulse1Name = "Pulse_1";
        public static string strIOS7637_2_Pulse1Dir = "";
        public const string strIOS7637_2_Pulse4Name = "Pulse_4";
        public static string strIOS7637_2_Pulse4Dir = "";
        public const string strIOS7637_2_Pulse2BName = "Pulse_2B";
        public static string strIOS7637_2_Pulse2BDir = "";

        public const string strGMW3172_StandardName = "GMW3172";
        public const string strSwitchedBatteryLineName = "SwitchedBatteryLine";
        public static string strSwitchedBatteryLineDir = "";
        public const string strBatteryVoltageDropName = "BatteryVoltageDrop";
        public static string strBatteryVoltageDropDir = "";
        public const string strDiscreteThresholdVoltageName = "DiscreteThresholdVoltage";
        public static string strDiscreteThresholdVoltageDir = "";
        public const string strCrankWaveFormsName = "CrankWaveForms";
        public static string strCrankWaveFormsDir = "";

        public const string strChangAnMobile_StandardName = "ChangAnMobile";
        public const string strChangAnPulse7CName = "Pulse7C";
        public static string strChangAnPulse7CDir = "";
        public const string strChangAnPulse7DName = "Pulse7D";
        public static string strChangAnPulse7DDir = "";

        public const string strVinFast_StandardName = "VinFast";
        public const string strVinFastPulseHV1Name = "PulseHV1";
        public static string strVinFastPulseHV1Dir = "";

        public const string strHyundaiMoto_StandardName = "HyundaiMoto";
        public const string strPowerResponseFeatureName = "PowerResponseFeature";
        public static string strPowerResponseFeatureDir = "";

        public const string strCATL_StandardName = "CATL";
        public const string strCATLSquareVoltageName = "SquareVoltage";
        public static string strCATLSquareVoltageDir = "";
        public const string strCATL_7637_4Name = "CATL_7637_4";
        public static string strCATL_7637_4Dir = "";
        public const string strCATLRippleName = "CATL_Ripple";
        public static string strCATLRippleDir = "";

        public const string strRENAULT_StandardName = "RENAULT";
        public const string strRENAULT_EQ_IC_04_Name = "EQ_IC_04";
        public static string strRENAULT_EQ_IC_04_Dir = "";
        public const string strRENAULT_HEQ_IC_07_Name = "HEQ_IC_07";
        public static string strRENAULT_HEQ_IC_07_Dir = "";

        public const string strChangCheng_StandardName = "ChangCheng";
        public const string strChangChengHVRippleName = "HV_Ripple";
        public static string strChangChengHVRippleDir = "";
        public const string strChangchengShortTimeInterruptionName = "ShortTimeInterruption";
        public static string strChangchengShortTimeInterruptionDir = "";
        public const string strCCOverVoltageName = "OverVoltage";
        public static string strCCOverVoltageDir = "";
        public const string strCCSuperImposedAVName = "CCSuperImposedAV";
        public static string strCCSuperImposedAVDir = "";
        public const string strCCSlowIncreaseDecreaseName = "SlowIncreaseDecrease";
        public static string strCCSlowIncreaseDecreaseDir = "";
        public const string strCCMomentaryInterruptName = "MomentaryInterrupt";
        public static string strCCMomentaryInterruptDir = "";
        public const string strCCShortTimeInterruppt_E10Name = "ShortTimeInterruppt_E10";
        public static string strCCShortTimeInterruppt_E10Dir = "";
        public const string strCCVoltageDropResetName = "VoltageDropReset";
        public static string strCCVoltageDropResetDir = "";
        public const string strCCStartProfileName = "StartProfile";
        public static string strCCStartProfileDir = "";
        public const string strCCLoadDumpName = "CCLoadDump";
        public static string strCCLoadDumpDir = "";
        public const string strCCReverseVoltageName = "ReverseVoltage";
        public static string strCCReverseVoltageDir = "";
        public const string strCCGroundSupplyDeviationName = "GroundSupplyDeviation";
        public static string strCCGroundSupplyDeviationDir = "";
        public const string strCCOpenTestName = "OpenTest";
        public static string strCCOpenTestDir = "";
        public const string strCCShortProtectName = "ShortProtect";
        public static string strCCShortProtectDir = "";
        public const string strCCOverCurrentName = "OverCurrent";
        public static string strCCOverCurrentDir = "";
        public const string strCCFastCCCName = "FastCCC";
        public static string strCCFasCCCDir = "";
        public const string strCCSlowICCName = "SlowICC";
        public static string strCCSlowICCDir = "";

        public const string strOBD_StandardName = "OBDFunction";
        public const string strOBD_KL30_KL87_Name = "KL30_KL87";
        public static string strOBD_KL30_KL87_Dir = "";
        public const string strOBD_Endurance_Name = "Endurance";
        public static string strOBD_Endurance_Dir = "";

        public const string strCS00054_StandardName = "CS_00054";
        public const string strCS00054_SignalLineShortCircuit_Name = "SignalLineShortCircuit";
        public static string strCS00054_SignalLineShortCircuit_Dir = "";


        public const string strTestDeviceListName = "TestDevices";
        public static string strTestDeviceListDir = "";
        public const string strTestDeviceListSuffix = ".td";

        public const string strSampleInfoName = "SampleInfo";
        public static string strSampleInfoDir = "";
        public const string strSampleInfoSuffix = ".si";

        public const string strTestReportName = "TestReport";
        public const string strFMC1278ReportName = "FMC1278";
        public static string strFMC1278ReportDir = "";
        public const string strFMC1278ReportSuffix = ".tr";
        public const string strCCReportName = "ChangChengReport";
        public static string strCCReportDir = "";
        public const string strCCReportSuffix = ".cc";

        public const string strCCItemsReportName = "ChangChengReportItems";
        public const string strCC_DCTestName = "DCTest_RPT";
        public static string strCC_DCTestDir = "";
        public const string strCC_DCTestSuffix = ".dc";
        public const string strCC_OverVoltageName = "OverVoltage_RPT";
        public static string strCC_OverVoltageDir = "";
        public const string strCC_OverVoltageSuffix = ".ov";
        public const string strCC_SuperImposedACName = "SuperImposedAC_RPT";
        public static string strCC_SuperImposedACDir = "";
        public const string strCC_SuperImposedACSuffix = ".ac";
        public const string strCC_SlowDecreaseIncreaseName = "SlowDeceaseIncrease_RPT";
        public static string strCC_SlowDecreaseIncreaseDir = "";
        public const string strCC_SlowDecreaseIncreaseSuffix = ".sdi";
        public const string strCC_MomentaryDropName = "MomentaryDraop_RPT";
        public static string strCC_MomentaryDropDir = "";
        public const string strCC_MomentaryDropSuffix = ".md";
        public const string strCC_DropResetName = "DropReset_RPT";
        public static string strCC_DropResetDir = "";
        public const string strCC_DropResetSuffix = ".dr";
        public const string strCC_StartProfileName = "StartProfile_RPT";
        public static string strCC_StartProfileDir = "";
        public const string strCC_StartProfileSuffix = ".sp";
        public const string strCC_LoadDumpName = "CCLoadDump_RPT";
        public static string strCC_LoadDumpDir = "";
        public const string strCC_LoadDumpSuffix = ".ld";
        public const string strCC_ReverseVoltageName = "ReverseVoltage_RPT";
        public static string strCC_ReverseVoltageDir = "";
        public const string strCC_ReverseVoltageSuffix = ".rv";
        public const string strCC_DeviationName = "Deviation_RPT";
        public static string strCC_DeviationDir = "";
        public const string strCC_DeviationSuffix = ".dv";
        public const string strCC_OpenTestName = "OpenTest_RPT";
        public static string strCC_OpenTestDir = "";
        public const string strCC_OpenTestSuffix = ".ot";

        
        public static string strChangChengReportDir = "";
        public const string strChangChengReportSuffix = ".cc";
        

        
        public static string strNone = "<none>";
        public static int iLan = 0;

        static Semaphore semUSB = new Semaphore(0, 1);
        public GlobalCfgForm gcf;

        private static bool bDefaultComputer = false;

        public MainForm( )
        {
            if (File.Exists(m_WorkDir + "\\UserDir.txt"))
            {
                try
                {
                    string userdatadir = "";
                    StreamReader sr = new StreamReader(m_WorkDir + "\\UserDir.txt");
                    userdatadir = sr.ReadLine();
                    if (userdatadir != null)
                    {
                        m_DataDir = userdatadir;
                        if (!Directory.Exists(m_DataDir))
                            Directory.CreateDirectory(m_DataDir);
                    }
                    string strLanguage = sr.ReadLine();
                    if (strLanguage != null)
                    {
                        if (strLanguage.StartsWith("zh-CN"))
                            Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-CN");
                        else if (strLanguage.StartsWith("EN"))
                            Thread.CurrentThread.CurrentUICulture = new CultureInfo("EN");
                    }
                    sr.Close();
                }
                catch
                {
                    MessageBox.Show(m_WorkDir + "\\UserDir.txt read failed");
                }
            }
            
            try
            {
                if (!Directory.Exists(m_DataDir))
                    Directory.CreateDirectory(m_DataDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show(m_DataDir + " creation failed");
                Application.Exit();
            }

            InitializeComponent();
            dockManager1.Hide();
            semUSB.Release();

            strAccountFileName = m_DataDir + "\\" + strAccountFileName;

            strDeviceDir = m_DataDir + "\\" + strDeviceDir;
            strAmplifierDir = m_DataDir + "\\" + strAmplifierDir;
            strSignalGeneratorDir = m_DataDir + "\\" + strSignalGeneratorDir;
            strOcsilloscopeDir = m_DataDir + "\\" + strOcsilloscopeDir;

            strStandardTestBaseDir = m_DataDir + "\\" + strStandardTestName;

            strUserTestDir = m_DataDir + "\\" + strUserTestName;

            // ISO 16750
            strSuperImposedAVDir = m_DataDir + "\\" + strUserTestName + "\\" + strISO16750TestStandardName + "\\" + strSuperImposedAVName;
            strMomentoryDropDir = m_DataDir + "\\" + strUserTestName + "\\" + strISO16750TestStandardName + "\\" + strMomentoryDropName;
            strVoltageDropDir = m_DataDir + "\\" + strUserTestName + "\\" + strISO16750TestStandardName + "\\" + strVoltageDropName;
            strStartingProfileDir = m_DataDir + "\\" + strUserTestName + "\\" + strISO16750TestStandardName + "\\" + strStartingProfileName;
            strLoadDumpDir = m_DataDir + "\\" + strUserTestName + "\\" + strISO16750TestStandardName + "\\" + strLoadDumpName;

            // ISO FMC1278
            strCI210Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI210Name;
            strCI220_Mode1_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI220_Mode1_Name;
            strCI220_Mode2_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI220_Mode2_Name;
            strCI220_Mode3_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI220_Mode3_Name;
            strCI230Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI230Name;
            strCI231Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI231Name;
            strCI250Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI250Name;
            strCI260Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI260Name;
            strCI260_V3_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strCI260_V3_Name;
            strRI130_Mode2_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strRI130_Mode2_Name;
            strRI130_Mode3_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strRI130_Mode3_Name;
            strRE321Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strRE321Name;
            strTTG_A12CDir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strTTG_A12CName;
            strPFS3001_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strPFS3001_Name;
            strAWG_CI230_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strAWG_CI230_Name;
            strSIG_CI250_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strFMC1278StandardName + "\\" + strSIG_CI250_Name;

            //Volks Wageon
            strVW_EHV_9_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strVolksWagenStandardName + "\\" + strVW_EHV_9_Name;
            strVW_EHV_10_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strVolksWagenStandardName + "\\" + strVW_EHV_10_Name;

            //ISO 7637-2
            strIOS7637_2_Pulse1Dir = m_DataDir + "\\" + strUserTestName + "\\" + strISO7637_2_StandardName + "\\" + strIOS7637_2_Pulse1Name;
            strIOS7637_2_Pulse2BDir = m_DataDir + "\\" + strUserTestName + "\\" + strISO7637_2_StandardName + "\\" + strIOS7637_2_Pulse2BName;
            strIOS7637_2_Pulse4Dir = m_DataDir + "\\" + strUserTestName + "\\" + strISO7637_2_StandardName + "\\" + strIOS7637_2_Pulse4Name;

            //GMW3172
            strSwitchedBatteryLineDir = m_DataDir + "\\" + strUserTestName + "\\" + strGMW3172_StandardName + "\\" + strSwitchedBatteryLineName;
            strBatteryVoltageDropDir = m_DataDir + "\\" + strUserTestName + "\\" + strGMW3172_StandardName + "\\" + strBatteryVoltageDropName;
            strDiscreteThresholdVoltageDir = m_DataDir + "\\" + strUserTestName + "\\" + strGMW3172_StandardName + "\\" + strDiscreteThresholdVoltageName;
            strCrankWaveFormsDir = m_DataDir + "\\" + strUserTestName + "\\" + strGMW3172_StandardName + "\\" + strCrankWaveFormsName;

            //ChangAnMobile
            strChangAnPulse7CDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangAnMobile_StandardName + "\\" + strChangAnPulse7CName;
            strChangAnPulse7DDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangAnMobile_StandardName + "\\" + strChangAnPulse7DName;

            strPowerResponseFeatureDir = m_DataDir + "\\" + strUserTestName + "\\" + strHyundaiMoto_StandardName + "\\" + strPowerResponseFeatureName;

            // CATL
            strCATLSquareVoltageDir = m_DataDir + "\\" + strUserTestName + "\\" + strCATL_StandardName + "\\" + strCATLSquareVoltageName;
            strCATL_7637_4Dir = m_DataDir + "\\" + strUserTestName + "\\" + strCATL_StandardName + "\\" + strCATL_7637_4Name;
            strCATLRippleDir = m_DataDir + "\\" + strUserTestName + "\\" + strCATL_StandardName + "\\" + strCATLRippleName;

            strRENAULT_EQ_IC_04_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strRENAULT_StandardName + "\\" + strRENAULT_EQ_IC_04_Name;
            strRENAULT_HEQ_IC_07_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strRENAULT_StandardName + "\\" + strRENAULT_HEQ_IC_07_Name;

            strVinFastPulseHV1Dir = m_DataDir + "\\" + strUserTestName + "\\" + strVinFast_StandardName + "\\" + strVinFastPulseHV1Name;

            strChangChengHVRippleDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strChangChengHVRippleName;
            strChangchengShortTimeInterruptionDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strChangchengShortTimeInterruptionName;
            strCCOverVoltageDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCOverVoltageName;
            strCCSuperImposedAVDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCSuperImposedAVName;
            strCCSlowIncreaseDecreaseDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCSlowIncreaseDecreaseName;
            strCCMomentaryInterruptDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCMomentaryInterruptName;
            strCCShortTimeInterruppt_E10Dir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCShortTimeInterruppt_E10Name;
            strCCVoltageDropResetDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCVoltageDropResetName;
            strCCStartProfileDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCStartProfileName;
            strCCLoadDumpDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCLoadDumpName;
            strCCReverseVoltageDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCReverseVoltageName;
            strCCGroundSupplyDeviationDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCGroundSupplyDeviationName;
            strCCOpenTestDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCOpenTestName;
            strCCShortProtectDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCShortProtectName;
            strCCOverCurrentDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCOverCurrentName;
            strCCFasCCCDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCFastCCCName;
            strCCSlowICCDir = m_DataDir + "\\" + strUserTestName + "\\" + strChangCheng_StandardName + "\\" + strCCSlowICCName;


            strOBD_KL30_KL87_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strOBD_StandardName + "\\" + strOBD_KL30_KL87_Name;
            strOBD_Endurance_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strOBD_StandardName + "\\" + strOBD_Endurance_Name;

            strCS00054_SignalLineShortCircuit_Dir = m_DataDir + "\\" + strUserTestName + "\\" + strCS00054_StandardName + "\\" + strCS00054_SignalLineShortCircuit_Name;

            strCustomWaveFormTestDir = m_DataDir + strCustomWaveFormTestDir;

            strTestDeviceListDir = m_DataDir + "\\" + strTestDeviceListName;
            strSampleInfoDir = m_DataDir + "\\" + strSampleInfoName;

            strFMC1278ReportDir = m_DataDir + "\\" + strTestReportName + "\\" + strFMC1278ReportName;
            strCCReportDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCReportName;

            strCC_DCTestDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_DCTestName;
            strCC_OverVoltageDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_OverVoltageName;
            strCC_SuperImposedACDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_SuperImposedACName;
            strCC_SlowDecreaseIncreaseDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_SlowDecreaseIncreaseName;
            strCC_MomentaryDropDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_MomentaryDropName;
            strCC_DropResetDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_DropResetName;
            strCC_StartProfileDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_StartProfileName;
            strCC_LoadDumpDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_LoadDumpName;
            strCC_ReverseVoltageDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_ReverseVoltageName;
            strCC_DeviationDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_DeviationName;
            strCC_OpenTestDir = m_DataDir + "\\" + strTestReportName + "\\" + strCCItemsReportName + "\\" + strCC_OpenTestName;


            if (!File.Exists(strAccountFileName))
            {
                StreamWriter sw = new StreamWriter(strAccountFileName);
                sw.WriteLine("Admin,111111,0");
                sw.WriteLine("Normal,111111,1");
                sw.Close();
            }
            FileInfo finfo = new FileInfo( strAccountFileName);
            finfo.Attributes = FileAttributes.Hidden;

            CreateDir(strDeviceDir);
            CreateDir(strAmplifierDir);
            CreateDir(strSignalGeneratorDir);
            CreateDir(strOcsilloscopeDir);

            CreateDir(strStandardTestBaseDir);

            CreateDir(strUserTestDir);
            CreateDir(strSuperImposedAVDir);
            CreateDir(strMomentoryDropDir );
            CreateDir(strVoltageDropDir );
            CreateDir(strStartingProfileDir );
            CreateDir(strLoadDumpDir );

            CreateDir(strCI210Dir);
            CreateDir(strCI220_Mode1_Dir);
            CreateDir(strCI220_Mode2_Dir);
            CreateDir(strCI220_Mode3_Dir);
            CreateDir(strCI230Dir);
            CreateDir(strCI231Dir);
            CreateDir(strCI250Dir);
            CreateDir(strCI260_V3_Dir);
            CreateDir(strCI260Dir);
            CreateDir(strRI130_Mode2_Dir);
            CreateDir(strRI130_Mode3_Dir);
            CreateDir(strRE321Dir);
            CreateDir(strTTG_A12CDir);
            CreateDir(strPFS3001_Dir);
            CreateDir(strAWG_CI230_Dir);
            CreateDir(strSIG_CI250_Dir);

            CreateDir(strVW_EHV_9_Dir);
            CreateDir(strVW_EHV_10_Dir);

            CreateDir(strIOS7637_2_Pulse1Dir);
            CreateDir(strIOS7637_2_Pulse2BDir);
            CreateDir(strIOS7637_2_Pulse4Dir);

            CreateDir(strSwitchedBatteryLineDir);
            CreateDir(strBatteryVoltageDropDir);
            CreateDir(strDiscreteThresholdVoltageDir);
            CreateDir(strCrankWaveFormsDir);

            CreateDir(strChangAnPulse7CDir);
            CreateDir(strChangAnPulse7DDir);

            CreateDir(strPowerResponseFeatureDir);

            CreateDir(strCATLSquareVoltageDir);
            CreateDir(strCATL_7637_4Dir);
            CreateDir(strCATLRippleDir);

            CreateDir(strRENAULT_EQ_IC_04_Dir);
            CreateDir(strRENAULT_HEQ_IC_07_Dir);

            CreateDir(strVinFastPulseHV1Dir);

            CreateDir(strChangChengHVRippleDir);
            CreateDir(strChangchengShortTimeInterruptionDir);
            CreateDir(strCCOverVoltageDir);
            CreateDir(strCCSuperImposedAVDir);
            CreateDir(strCCSlowIncreaseDecreaseDir);
            CreateDir(strCCMomentaryInterruptDir);
            CreateDir(strCCShortTimeInterruppt_E10Dir);
            CreateDir(strCCVoltageDropResetDir);
            CreateDir(strCCStartProfileDir);
            CreateDir(strCCLoadDumpDir);
            CreateDir(strCCReverseVoltageDir);
            CreateDir(strCCGroundSupplyDeviationDir);
            CreateDir(strCCOpenTestDir);
            CreateDir(strCCShortProtectDir);
            CreateDir(strCCOverCurrentDir);
            CreateDir(strCCFasCCCDir);
            CreateDir(strCCSlowICCDir);

            CreateDir(strOBD_KL30_KL87_Dir);
            CreateDir(strOBD_Endurance_Dir);

            CreateDir(strCS00054_SignalLineShortCircuit_Dir);

            CreateDir(strCustomWaveFormTestDir);

            CreateDir(strTestDeviceListDir);
            CreateDir(strSampleInfoDir);

            CreateDir(strFMC1278ReportDir);
            CreateDir(strCCReportDir);
            CreateDir(strCC_DCTestDir);
            CreateDir(strCC_OverVoltageDir);
            CreateDir(strCC_SuperImposedACDir);
            CreateDir(strCC_SlowDecreaseIncreaseDir);
            CreateDir(strCC_MomentaryDropDir);
            CreateDir(strCC_DropResetDir);
            CreateDir(strCC_StartProfileDir);
            CreateDir(strCC_LoadDumpDir);
            CreateDir(strCC_ReverseVoltageDir);
            CreateDir(strCC_DeviationDir);
            CreateDir(strCC_OpenTestDir);

            try
            {
                string strBIOSNumber = GetBIOSNumber();
                string strComputerName = GetComputerName();
                if ((strBIOSNumber == "PF0MNYCZ") && (strComputerName == "Ellen-PC"))
                {
                    bDefaultComputer = true;
                }
            }
            catch
            {
                bDefaultComputer = false;
            }

            bKeyValid = USBDongleCheck();
            USBWriteInitialTime();
            if( !bKeyValid )
                NewUSBCheck();
            timer2.Start();
        }

        private string GetBIOSNumber() //WB03913481WB01111013
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("Select SerialNumber From Win32_BIOS");
            string biosNumber = string.Empty;
            foreach (ManagementObject mgt in searcher.Get())
            {
                biosNumber += mgt["SerialNumber"].ToString();
            }
            return biosNumber;
        }

        private string GetComputerName()
        {
            return Dns.GetHostName();
        }

        private void CreateDir(string dir)
        {
            try
            {
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
            }
            catch
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show(dir + "目录创建失败");
                else
                    MessageBox.Show(dir + " creation failed");
                Application.Exit();
            }
        }

        public void AppExit()
        {
            if (nf != null)
            {
                nf.Dispose();
            }

            this.Dispose();
            //Application.Exit();
            Environment.Exit(0);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CultureInfo ci = Thread.CurrentThread.CurrentUICulture;
            if( ci.Name.StartsWith( "zh-CN" ))
                iLan = 1;
            else
                iLan = 0;

            lf = new LoginForm(strAccountFileName, false, this);
            if (lf.ShowDialog() == DialogResult.OK)
            {
                currentUser = lf.LoginUser;
                currentUserLevel = lf.LoginUserLevel;
                if (currentUserLevel == 0) // Administrator
                {
                    manageUserToolStripMenuItem.Enabled = true;
                }
                else
                    manageUserToolStripMenuItem.Enabled = false;
            }
            else
            {
                this.Dispose();
                return;
            }

            nf = new NavigateForm(this );
            nf.Show();

            m_tv = nf.GetTreeView();
            //CheckExpireDate();

            this.Focus();
            return;
        }

        private string GetTimeString(DateTime dt)
        {
            string strTime = "";
            strTime += dt.Year.ToString("0000");
            strTime += dt.Month.ToString("00");
            strTime += dt.Day.ToString("00");
            strTime += dt.Hour.ToString("00");
            strTime += dt.Minute.ToString("00");
            return strTime;
        }

        private DateTime ParseTimeString(string strTime)
        {
            string str = "";
            for (int i = 0; i < 4; i++)
            {
                str += strTime[i].ToString();
            }
            int iYear = Convert.ToInt32(str);

            str = "";
            for (int i = 4; i < 6; i++)
            {
                str += strTime[i].ToString();
            }
            int iMonth = Convert.ToInt32(str);

            str = "";
            for (int i = 6; i < 8; i++)
            {
                str += strTime[i].ToString();
            }
            int iDay = Convert.ToInt32(str);

            str = "";
            for (int i = 8; i < 10; i++)
            {
                str += strTime[i].ToString();
            }
            int iHour = Convert.ToInt32(str);

            str = "";
            for (int i = 10; i < 12; i++)
            {
                str += strTime[i].ToString();
            }
            int iMinute = Convert.ToInt32(str);

            DateTime dt = new DateTime(iYear, iMonth, iDay, iHour, iMinute, 0);
            return dt;
        }

        private void USBWriteInitialTime()
        {
            semUSB.WaitOne();
            uint uid = 2012933564;
            uint hid = 0;

            int iMax = 0;
            CRockey2 ry2_Find = new CRockey2();
            iMax = CRockey2.Find();
            if (iMax <= 0)
            {
                semUSB.Release();
                return;
            }

            iMax = CRockey2.Open(CRockey2.UID_MODE, uid, ref hid);
            if (iMax < 0)
            {
                semUSB.Release();
                return;
            }

            int handle = iMax;
            string strDays = ReadBlock(handle, 2);
            if (strDays == "")
            {
                semUSB.Release();
                return;
            }

            string strInitTime = ReadBlock(handle, 3);
            if (strInitTime == "")
                WriteBlock(handle, 3, GetTimeString(DateTime.Now));

            semUSB.Release();
        }

        private string ReadBlock(int handle, int block_index)
        {
            StringBuilder csReadData = new StringBuilder("", 512);
            int iMax = CRockey2.Read(handle, block_index, csReadData);
            if (iMax < 0)
                return "";
            string strData = csReadData.ToString();
            if (strData.Length > 20)
                return "";
            return strData;
        }

        private int WriteBlock(int handle, int block_index, string strData)
        {
            int iMax = CRockey2.Write(handle, block_index, strData);
            return iMax;
        }

        private void CheckExpireDate()
        {
            uint uid = 2012933564;
            uint hid = 0;
            DateTime dtInit, dtLast;

            semUSB.WaitOne();
            int iMax = 0;
            CRockey2 ry2_Find = new CRockey2();
            iMax = CRockey2.Find();
            if (iMax <= 0)
            {
                semUSB.Release();
                return;
            }

            iMax = CRockey2.Open(CRockey2.UID_MODE, uid, ref hid);
            if (iMax < 0)
            {
                semUSB.Release();
                return;
            }

            int handle = iMax;

            int iDays = 0;
            string strReadData = ReadBlock(handle, 2);
            if (strReadData == "")
            {
                semUSB.Release();
                return;
            }
            else
                iDays = Convert.ToInt32(strReadData);

            strReadData = ReadBlock(handle, 3);
            if (strReadData == "")
            {
                WriteBlock(handle, 3, GetTimeString(DateTime.Now));
                semUSB.Release();
                return;
            }
            else
                dtInit = ParseTimeString(strReadData);

            strReadData = ReadBlock(handle, 4);
            if (strReadData == "")
                dtLast = DateTime.Now;
            else
                dtLast = ParseTimeString(strReadData);

            if ((DateTime.Now.Ticks < dtLast.Ticks) || (DateTime.Now.Ticks < dtInit.Ticks))
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("USB密钥无效");
                else
                    MessageBox.Show("Invalid USB Key");
                Application.Exit();
            }

            WriteBlock(handle, 4, GetTimeString(DateTime.Now));

            TimeSpan ts = new TimeSpan(DateTime.Now.Ticks - dtInit.Ticks);
            if (ts.Days > iDays)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("软件已过期");
                else
                    MessageBox.Show("Software Expired");
                Application.Exit();
            }

            semUSB.Release();
            timer1.Enabled = true;
            timer1.Start();
        }

        private void manageUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountForm af = new AccountForm( strAccountFileName );
            af.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm(strAccountFileName, true, this);
            lf.ShowDialog();
        }

        public static string GetSuffix(string text)
        {
            switch (text)
            {
                case strCustomWaveFormTestName:
                    return strCustomWaveFormTestSuffix;

                case strSuperImposedAVName:
                case strMomentoryDropName:
                case strVoltageDropName:
                case strStartingProfileName:
                case strLoadDumpName:
                    return strTestSuffix;

                case strCI210Name:
                case strCI220_Mode1_Name:
                case strCI220_Mode2_Name:
                case strCI220_Mode3_Name:
                case strCI230Name:
                case strCI231Name:
                case strCI250Name:
                case strCI260Name:
                case strCI260_V3_Name:
                case strRI130_Mode2_Name:
                case strRI130_Mode3_Name:
                case strRE321Name:
                case strTTG_A12CName:
                case strPFS3001_Name:
                case strAWG_CI230_Name:
                case strSIG_CI250_Name:
                    return strTestSuffix;
            
                case strVW_EHV_9_Name:
                case strVW_EHV_10_Name:
                    return strTestSuffix;

                case strIOS7637_2_Pulse1Name:
                case strIOS7637_2_Pulse2BName:
                case strIOS7637_2_Pulse4Name:
                    return strTestSuffix;

                case strBatteryVoltageDropName:
                case strSwitchedBatteryLineName:
                case strDiscreteThresholdVoltageName:
                case strCrankWaveFormsName:
                    return strTestSuffix;

                case strChangAnPulse7CName:
                case strChangAnPulse7DName:
                    return strTestSuffix;

                case strPowerResponseFeatureName:
                    return strTestSuffix;

                case strCATLSquareVoltageName:
                case strCATL_7637_4Name:
                case strCATLRippleName:
                    return strTestSuffix;

                case strRENAULT_EQ_IC_04_Name:
                case strRENAULT_HEQ_IC_07_Name:
                    return strTestSuffix;

                case strVinFastPulseHV1Name:
                    return strTestSuffix;

                case strChangChengHVRippleName:
                case strChangchengShortTimeInterruptionName:
                    return strTestSuffix;

                case strDeviceName:
                case strAmplifierName:
                case strSignalGeneratorName:
                case strOcsilloscopeName:
                    return strDeviceSuffix;

                case strTestDeviceListName:
                    return strTestDeviceListSuffix;
                case strSampleInfoName:
                    return strSampleInfoSuffix;

                case strFMC1278ReportName:
                    return strFMC1278ReportSuffix;
                case strCCReportName:
                    return strCCReportSuffix;

                case strCC_DCTestName:
                    return strCC_OverVoltageSuffix;
                case strCC_OverVoltageName:
                    return strCC_DCTestSuffix;
                case strCC_SuperImposedACName:
                    return strCC_SuperImposedACSuffix;
                case strCC_SlowDecreaseIncreaseName:
                    return strCC_SlowDecreaseIncreaseSuffix;
                case strCC_MomentaryDropName:
                    return strCC_MomentaryDropSuffix;
                case strCC_DropResetName:
                    return strCC_DropResetSuffix;
                case strCC_StartProfileName:
                    return strCC_StartProfileSuffix;
                case strCC_LoadDumpName:
                    return strCC_LoadDumpSuffix;
                case strCC_ReverseVoltageName:
                    return strCC_ReverseVoltageSuffix;
                case strCC_DeviationName:
                    return strCC_DeviationSuffix;
                case strCC_OpenTestName:
                    return strCC_OpenTestSuffix;
  
                default:
                    return "";
            }
        }

        public static int GetImageIndex(string text)
        {
            switch (text)
            {
                case strDeviceName:
                    return 2;

                case strCustomWaveFormTestName:
                    return 2;

                default:
                    break;
            }

            return 2;
        }

        public static bool USBDongleCheck()
        {
            if (bDefaultComputer)
                return true;

            semUSB.WaitOne();
            uint uid = 2012933564;

            bool bOK = false;
            int iMax = 0;
            CRockey2 ry2_Find = new CRockey2();
            iMax = CRockey2.Find();
            if (iMax <= 0)
            {
                semUSB.Release();
                return bOK;
            }

            CRockey2 ry2_Open = new CRockey2();

            uint hid = 1860477016;
            iMax = CRockey2.Open(CRockey2.UID_MODE, uid, ref hid);
            if (iMax < 0)
            {
                semUSB.Release();
                return bOK;
            }

            int handle;
            handle = iMax;
            StringBuilder csReadData = new StringBuilder("", 512);
            int block_index = 0;
            CRockey2 ry2_Read = new CRockey2();
            iMax = CRockey2.Read(handle, block_index, csReadData);
            string str1 = csReadData.ToString();

            /*csReadData = new StringBuilder("", 512);
            block_index = 1;
            CRockey2 ry2_Read1 = new CRockey2();
            iMax = CRockey2.Read(handle, block_index, csReadData);
            string str2 = csReadData.ToString();*/

            semUSB.Release();
            if (str1 == "460225")
                return true;

            return false;
        }

        private CDSI.IUSBKey myAllKey = null;
        private bool bKeyValid = false;
        private void NewUSBCheck()
        {
            myAllKey = new CDSI.CDSI_USBKey();
            bKeyValid = myAllKey.SupportLF();
        }

        public bool USBKeyValid()
        {
            return bKeyValid;
        }

        public void USBKeyValidate()
        {
            while (true)
            {
                if (bKeyValid)
                    break;
                MessageBox.Show("Invalid USB key");
                myAllKey = new CDSI.CDSI_USBKey();
                bKeyValid = myAllKey.SupportLF();
            }
        }

        public static string encrypt(string str)
        {
            string cl = str;
            string pwd = "";
            MD5 md5 = MD5.Create();
            byte[] s = md5.ComputeHash(Encoding.UTF8.GetBytes(cl));
            for (int i = 0; i < s.Length; i++)
            {
                pwd = pwd + s[i].ToString("X");
            }
            return pwd;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            bKeyValid = USBDongleCheck();
            if( !bKeyValid )
                NewUSBCheck();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            ShutDownForm sdf = new ShutDownForm(this);
            sdf.TopMost = true;
            sdf.Show();
            e.Cancel = true;
        }

        public void AddControl(Form f)
        {
            f.MdiParent = this;
            int iX = GetLocationX();
            if (f.Location.X <= iX)
            {
                f.Location = new Point(iX, f.Location.Y);
            }
        }

        public void RemoveControl(Form f)
        {
        }

        public int GetLocationX()
        {
            if (nf == null)
                return 0;
            return nf.Width;
        }

        public int GetHeight()
        {
            if (nf == null)
                return 0;

            return nf.Height;
        }

        public AmplifierForm GetAmplifierForm()
        {
            return nf.GetAmplifierForm();
        }
        public SignalGeneratorForm GetSignalGeneratorForm()
        {
            return nf.GetSignalGeneratorForm();
        }
        public OcsilloscopeForm GetOscilloscopeForm()
        {
            return nf.GetOscilloscopeForm();
        }
        public SampleInfoTmpl GetSampleInfoTmpl()
        {
            return nf.GetSampleInfoTmpl();
        }
        public TestDeviceTmpl GetTestDeviceList()
        {
            return nf.GetTestDeviceList();
        }
        public ReportCI220Tmpl GetReportCI220Tmpl()
        {
            return nf.GetReportCI220Tmpl();
        }
        public DCTestTmpl GetDCTestTmpl()
        {
            return nf.GetDCTestTmpl();
        }
        public OverVoltageTmpl GetOverVoltageTmpl()
        {
            return nf.GetOverVoltageTmpl();
        }
        public SuperImposedACTmpl GetSuperImposedACTmpl()
        {
            return nf.GetSuperImposedACTmpl();
        }
        public SlowDecreaseIncreaseTmpl GetSlowDecreaseIncreaseTmpl()
        {
            return nf.GetSlowDecreaseIncreaseTmpl();
        }
        public MomentaryDropTmpl GetMomentaryDropTmpl()
        {
            return nf.GetMomentaryDropTmpl();
        }
        public DropResetTmpl GetDropResetTmpl()
        {
            return nf.GetDropResetTmpl();
        }
        public StartProfileTmpl GetStartProfileTmpl()
        {
            return nf.GetStartProfileTmpl();
        }
        public CCLoadDumpTmpl GetLoadDumpTmpl()
        {
            return nf.GetLoadDumpTmpl();
        }
        public ReverseVoltageTmpl GetReverseVoltageTmpl()
        {
            return nf.GetReverseVoltageTmpl();
        }
        public DeviationTmpl GetDeviationTmpl()
        {
            return nf.GetDeviationTmpl();
        }
        public OpenTestTmpl GetOpenTestTmpl()
        {
            return nf.GetOpenTestTmpl();
        }

        public int GetNavigateWidth()
        {
            return nf.Width;
        }
        public int GetNavigateHeight()
        {
            return nf.Height;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShutDownForm sdf = new ShutDownForm(this);
            sdf.ShowDialog();
        }

        public void HideNavigateForm()
        {
            nf.HideAll();
        }

        public void ShowNavitateForm()
        {
            nf.Show();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers.CompareTo(Keys.Control) == 0 && e.KeyCode == Keys.K)
            {
                NewUSBCheck();
                MessageBox.Show("USB key is " + (bKeyValid ? "valid" : "not valid"));
                return;
            }
            else if (e.Modifiers.CompareTo(Keys.Control) == 0 && e.KeyCode == Keys.M)
            {
            }

            if (e.KeyCode == Keys.Space)
            {
            }
            else if (e.KeyCode == Keys.F12)
            {
            }
        }

        private void versionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VersionForm vf = new VersionForm(strVersion);
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filename = m_WorkDir + "\\Help\\LFT-LAB.chm";
            if (File.Exists(filename))
            {
                System.Diagnostics.Process.Start("C:\\Windows\\hh.exe", "\"" + filename + "\"");
            }
        }

        private void SetLanguage(bool bEN)
        {
            StreamReader sr = new StreamReader(m_WorkDir + "\\UserDir.txt");
            string dir = sr.ReadLine();
            string lan = sr.ReadLine();
            if (bEN)
                lan = "EN";
            else
                lan = "zh-CN";
            sr.Close();

            File.Delete(m_WorkDir + "\\UserDir.txt");
            StreamWriter sw = new StreamWriter(m_WorkDir + "\\UserDir.txt");
            sw.WriteLine(dir);
            sw.WriteLine(lan);
            sw.Close();

            if (bEN)
                MessageBox.Show("Please restart the software to take effect!");
            else
                MessageBox.Show("请重新启动软件！");
        }

        private void SwitchLanguage()
        {
            if (iLan == 1)
            {
                if (MessageBox.Show("Switch to English?", "Alert", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    SetLanguage(true);
                }
            }
            else
            {
                if (MessageBox.Show("切换到中文？", "提示：", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    SetLanguage(false);
                }
            }
        }

        private void globalConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalCfgForm gcf = new GlobalCfgForm(this, nf.GetTreeView());
            gcf.LoadGlobalCfg();
            gcf.ShowDialog();
        }

        private void powerSupplyControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PowerSupplyDialog psd = new PowerSupplyDialog(this, nf.GetTreeView());
            psd.ShowDialog();
        }
    }
}