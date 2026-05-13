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
using System.Reflection;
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
using LFILAB.WaveForms;
using DriverIf;
using LFILAB.HwSetup;

namespace LFILAB
{
    public partial class MainForm : Form
    {
        LoginForm lf;
        public static string strVersion = "2.1";

        TreeView m_tv;
        NavigateForm nf;
       

        public static string m_WorkDir = Directory.GetCurrentDirectory();
        public static string m_DataDir = "D:\\CDIL\\LVEPLAB-New";

        public static string currentUser = "";
        public static int currentUserLevel = 1;

        public static string strAccountFileName = "Account.txt";

        public static string strCustomWaveFormTestDir = "\\CustomWaveFormTest";
        public const string strCustomWaveFormTestName = "CustomWaveFormTest";
        public const string strCustomWaveFormTestSuffix = ".cwf";

        public static string strSystemDir = "\\System";
        public static string strLimitDir = "\\System\\Limit";
        public const string strLimitName = "Limit";
        public static string strLimitSuffix = ".lmt";
        public static string strCorrectionTableDir = "\\System\\CorrectionTable";
        public const string strCorrectionTableName = "CorrectionTable";
        public static string strCorrectionTableSuffix = ".ct";
        public static string strHardwareSetupDir = "\\System\\HardwareSetup";
        public const string strHardwareSetupName = "HardwareSetup";
        public static string strHardwareSetupSuffix = ".hs";
        public static string strHardwareSetupFileName = "";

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
        public static string strCurrentProbeDir = "\\Device\\CurrentProbe";
        public const string strCurrentProbeName = "CurrentProbe";
        public static string strCurrentProbeSuffix = ".dev";
        public static string strVoltageProbeDir = "\\Device\\VoltageProbe";
        public const string strVoltageProbeName = "VoltageProbe";
        public static string strVoltageProbeSuffix = ".dev";
        public static string strVoltageMeterDir = "\\Device\\VoltageMeter";
        public const string strVoltageMeterName = "VoltageMeter";
        public static string strVoltageMeterSuffix = ".dev";
        public static string strWarmBoxDir = "\\Device\\WarmBox";
        public const string strWarmBoxName = "WarmBox";
        public static string strWarmBoxSuffix = ".dev";

        public static string strStandardTestName = "StandardTest";
        public static string strStandardTestBaseDir = "";

        public const string strBenzTestStandardName = "Benz"; // Test Standard
        public const string strBenzTestVersion24 = "MBN 10567-2024";
        public const string strBenzCommonParmsName = "BenzCommonParms";
        public const string strTestSuffix = ".tst";
        public const string strBenzCommonParmsSuffix = ".txt";
        public const string strBenzPowerSupplyRangeName = "7.1BenzPowerSupplyRange"; // Test Item
        public const string strBenzLongTermOvervoltageName = "7.2BenzLongTermOvervoltage"; // Test Item
        public const string strBenzTransientOvervoltageName = "7.3BenzTransientOvervoltage"; // Test Item
        public const string strBenzTransientUndervoltageName = "7.4BenzTransientUndervoltage"; // Test Item
        public const string strBenzJumpStartName = "7.5BenzJumpStart"; // Test Item
        public const string strBenzLoadDumpName = "7.6BenzLoadDump"; // Test Item
        public const string strBenzSuperimposedAcVoltageName = "7.7BenzSuperimposedAcVoltage"; // Test Item
        public const string strBenzVoltDecreaseAndIncreaseName = "7.8BenzVoltDecreaseAndIncrease"; // Test Item
        public const string strBenzStartPulsesColdStartName = "7.9BenzStartPulsesColdStart"; // Test Item
        public const string strBenzStartPulsesHotStartName = "7.9BenzStartPulsesHotStart"; // Test Item
        public const string strBenzResetBehaviorName = "7.10BenzResetBehavior"; // Test Item
        public const string strBenzShortTermInterruptionName = "7.11BenzShortTermInterruption"; // Test Item
        public const string strBenzPinInterruptionName = "7.12BenzPinInterruption"; // Test Item
        public const string strBenzVwDynamicReversePolarityName = "7.14BenzDynamicReversePolarity"; // Test Item        
        public const string strBenzStaticReversePolarityName = "7.14BenzStaticReversePolarity"; // Test Item
        
        
        
        

        public const string strVwTestStandardName = "VolksWagen"; // Test Standard
        public const string strVwTestVersion22 = "VW 80000-2022";
        public const string strVwCommonParmsName = "VwCommonParms";
        public const string strVwTestSuffix = ".tst";
        public const string strVwCommonParmsSuffix = ".txt";
        
        public const string strVwLongTermOvervoltageName = "E01VwLongTermOvervoltage"; // Test Item
        public const string strVwTransientOvervoltageName = "E02VwTransientOvervoltage"; // Test Item
        public const string strVwTransientUndervoltageName = "E03VwTransientUndervoltage03a"; // Test Item
        public const string strVwTransientUndervoltage03bName = "E03VwTransientUndervoltage03b"; // Test Item
        public const string strVwJumpStartName = "E04VwJumpStart"; // Test Item
        public const string strVwLoadDumpName = "E05VwLoadDump"; // Test Item
        public const string strVwSuperimposedAcVoltageName = "E06VwRippleVoltage"; // Test Item        
        public const string strVwSlowDecreAndIncreVoltName = "E07VwSlowDecreAndIncreVolt"; // Test Item
        public const string strVwSlowDecreQuickIncreVoltName = "E08VwSlowDecreQuickIncreVolt"; // Test Item
        public const string strVwResetBehaviorName = "E09VwResetBehavior"; // Test Item
        public const string strVwBriefInterruptionsName = "E10VwBriefInterruptions"; // Test Item
        public const string strVwStartPulsesColdStartName = "E11VwStartPulsesColdStart"; // Test Item  
        public const string strVwStartPulsesHotStartName = "E11VwStartPulsesHotStart"; // Test Item
        public const string strVwVehicleElectricalControlName = "E12VwVehicleElectricalControl"; // Test Item
        public const string strVwPinInterruptionsName = "E13VwPinInterruptions"; // Test Item
        public const string strVwVwDynamicReversePolarityName = "E15VwDynamicReversePolarity"; // Test Item        
        public const string strVwStaticReversePolarityName = "E15VwStaticReversePolarity"; // Test Item
        public const string strVwQuiescentCurrentName = "E19VwQuiescentCurrent"; // Test Item
        
        
        
        

        public const string strBmwTestStandardName = "BMW"; // Test Standard
        public const string strBmw2021TestStandardName = "BMW2021"; // Test Standard
        public const string strBmwTestVersion24 = "GS 95024-2-2024";
        public const string strBmwTestVersion21 = "GS 95024-2-2021";
        public const string strBmwCommonParmsName = "BmwCommonParms";
        public const string strBmwTestSuffix = ".tst";
        public const string strBmwCommonParmsSuffix = ".txt";        
        public const string strBmwLongTermOvervoltageName = "E01BmwLongTermOvervoltage"; // Test Item
        public const string strBmwTransientOvervoltageName = "E02BmwTransientOvervoltage"; // Test Item
        public const string strBmwTransientUndervoltageName = "E03BmwTransientUndervoltage"; // Test Item
        public const string strBmwTransientUndervoltage03bName = "E03BmwTransientUndervoltage03b"; // Test Item
        public const string strBmwJumpStartFromZeroName = "E04bBmwJumpStartFromZero"; // Test Item
        public const string strBmwJumpStartFromNotZeroName = "E04aBmwJumpStartFromNotZero"; // Test Item
        public const string strBmwLoadDumpName = "E05BmwLoadDump"; // Test Item
        public const string strBmwSuperimposedAcVoltageName = "E06BmwSuperimposedAcVoltage"; // Test Item        
        public const string strBmwSlowDecreAndIncreVoltName = "E07BmwSlowDecreAndIncreVolt"; // Test Item
        public const string strBmwSlowDecreQuickIncreVoltName = "E08BmwSlowDecreQuickIncreVolt"; // Test Item
        public const string strBmwResetBehaviorName = "E09BmwResetBehavior"; // Test Item
        public const string strBmwShortTermOpenCircuitName = "E10BmwShortTermOpenCircuit"; // Test Item
        public const string strBmwStartPulsesColdStartName = "E11BmwStartPulsesColdStart"; // Test Item       
        public const string strBmwStartPulsesHotStartName = "E11BmwStartPulsesHotStart"; // Test Item
        public const string strBmwVehicleElectricalControlName = "E12BmwVehicleElectricalControl"; // Test Item
        public const string strBmwPinOpenCircuitName = "E13BmwPinOpenCircuit"; // Test Item
        public const string strBmwVwDynamicReversePolarityName = "E15BmwDynamicReversePolarity"; // Test Item        
        public const string strBmwStaticReversePolarityName = "E15BmwStaticReversePolarity"; // Test Item
        
        
        
        



        public const string strJiLiTestStandardName = "JiLi"; // Test Standard
        public const string strJiLiTestVersion24 = "JLY J7111029E-2024";
        public const string strJiLiCommonParmsName = "JiLiCommonParms";
        public const string strJiLiTestSuffix = ".tst";
        public const string strJiLiCommonParmsSuffix = ".txt";
        public const string strJiLiLoadDumpName = "JiLiLoadDump"; // Test Item
        public const string strJiLiLongTermOvervoltageName = "JiLiLongTermOvervoltage"; // Test Item
        public const string strJiLiTransientOvervoltageName = "JiLiTransientOvervoltage"; // Test Item
        public const string strJiLiJumpStartName = "JiLiJumpStart"; // Test Item
        //public const string strBmwJumpStartFromNotZeroName = "BmwJumpStartFromNotZero"; // Test Item
        public const string strJiliResetBehaviorName = "JiLiResetBehavior"; // Test Item
        public const string strJiliSlowDecreAndIncreVoltName = "JiLiSlowDecreAndIncreVolt"; // Test Item
        public const string strJiliSlowDecreQuickIncreVoltName = "JiLiSlowDecreQuickIncreVolt"; // Test Item
        public const string strJiliStartPulsesColdStartName = "JiLiStartPulsesColdStart"; // Test Item
        public const string strJiliTransientUndervoltageName = "JiLiTransientUndervoltage"; // Test Item
        public const string strJiliDynamicReversePolarityName = "JiLiDynamicReversePolarity"; // Test Item
        public const string strJiliStartPulsesHotStartName = "JiLiStartPulsesHotStart"; // Test Item
        public const string strJiliStaticReversePolarityName = "JiLiStaticReversePolarity"; // Test Item
        public const string strJiliVehicleElectricalControlName = "JiLiVehicleElectricalControl"; // Test Item
        public const string strJiliSuperimposedAcVoltageName = "JiLiSuperimposedAcVoltage"; // Test Item
        public const string strJiliPinInterruptionName = "JiliPinInterruption"; // Test Item
        public const string strJiliShortTermInterruptionName = "JiliShortTermInterruption"; // Test Item

        public const string strISO16750TestStandardName = "ISO16750"; // Test Standard
        public const string strISO16750TestVersion23 = "ISO 16750-2-2023";
        public const string strISO16750CommonParmsName = "ISO16750CommonParms";
        public const string strISO16750TestSuffix = ".tst";
        public const string strISO16750CommonParmsSuffix = ".txt";
        public const string strISO16750LoadDumpName = "ISO16750LoadDump"; // Test Item
        public const string strISO16750LongTermOvervoltageName = "ISO16750LongTermOvervoltage"; // Test Item
        public const string strISO16750TransientOvervoltageName = "ISO16750TransientOvervoltage"; // Test Item
        public const string strISO16750DirectDcSupplyVoltageName = "ISO16750DirectDcSupplyVoltage"; // Test Item
        public const string strISO16750MicroInterruption = "ISO16750MicroInterruption"; // Test Item
        public const string strISO16750ResetBehaviorName = "ISO16750ResetBehavior"; // Test Item
        public const string strISO16750SlowDecreAndIncreVoltName = "ISO16750SlowDecreAndIncreVolt"; // Test Item
        public const string strISO16750OpenCircuitName = "ISO16750OpenCircuit"; // Test Item
        public const string strISO16750ShortVoltageDropName = "ISO16750ShortVoltageDrop"; // Test Item
        public const string strISO16750ReversePolarityName = "ISO16750ReversePolarity"; // Test Item
        public const string strISO16750StartProfileName = "ISO16750StartProfile"; // Test Item
        public const string strISO16750SuperimposedAcVoltageName = "ISO16750SuperimposedAcVoltage"; // Test Item

        public const string strGB28046TestStandardName = "GB28046"; // Test Standard
        public const string strGB28046TestVersion19 = "GB-T 28046.2-2019";
        public const string strGB28046CommonParmsName = "GB28046CommonParms";
        public const string strGB28046TestSuffix = ".tst";
        public const string strGB28046CommonParmsSuffix = ".txt";
        public const string strGB28046LoadDumpName = "GB28046LoadDump"; // Test Item
        public const string strGB28046LongTermOvervoltageName = "GB28046LongTermOvervoltage"; // Test Item
        public const string strGB28046PowerSupplyName = "GB28046DirectDcSupplyVoltage"; // Test Item
        public const string strGB28046ResetBehaviorName = "GB28046ResetBehavior"; // Test Item
        public const string strGB28046SlowDecreAndIncreVoltName = "GB28046SlowDecreAndIncreVolt"; // Test Item
        public const string strGB28046ShortVoltageDropName = "GB28046ShortVoltageDrop"; // Test Item
        public const string strGB28046StartProfileName = "GB28046StartProfile"; // Test Item
        public const string strGB28046SuperimposedAcVoltageName = "GB28046SuperimposedAcVoltage"; // Test Item

        public const string strISO21780TestStandardName = "ISO21780"; // Test Standard
        public const string strISO21780TestVersion20 = "ISO 21780-2020";
        public const string strISO21780CommonParmsName = "ISO21780CommonParms";
        public const string strISO21780TestSuffix = ".tst";
        public const string strISO21780CommonParmsSuffix = ".txt";
        public const string strISO21780LoadDumpName = "ISO21780LoadDump"; // Test Item
        public const string strISO21780LongTermOvervoltageName = "ISO21780LongTermOvervoltage"; // Test Item
        public const string strISO21780ShortTimeOvervoltageName = "ISO21780ShortTimeOvervoltage"; // Test Item
        public const string strISO21780NominalVoltageRangeName = "ISO21780NominalVoltageRange"; // Test Item
        public const string strISO21780MicroInterruption = "ISO21780MicroInterruption"; // Test Item
        public const string strISO21780ResetBehaviorName = "ISO21780ResetBehavior"; // Test Item
        public const string strISO21780SlowDecreAndIncreVoltName = "ISO21780SlowDecreAndIncreVolt"; // Test Item
        public const string strISO21780TransitoryVoltageRangeName = "ISO21780TransitoryVoltageRange"; // Test Item
        public const string strISO21780OverVoltageWithConsumerName = "ISO21780OverVoltageWithConsumer"; // Test Item
        public const string strISO21780StartProfileName = "ISO21780StartProfile"; // Test Item
        public const string strISO21780SuperimposedAcVoltageName = "ISO21780SuperimposedAcVoltage"; // Test Item

        public const string strFordTestStandardName = "Ford"; // Test Standard
        public const string strFordTestVersion24 = "FMC1278-V5-2024";
        public const string strFordCommonParmsName = "FordCommonParms";
        public const string strFordTestSuffix = ".tst";
        public const string strFordCommonParmsSuffix = ".txt";
        public const string strFordCI210ContinuousPowerLineDisturbancesName = "FordCI210ContinuousPowerLineDisturbances"; // Test Item
        public const string strFordCI220TransientDisturbancesName = "FordM2CI220TransientDisturbances"; // Test Item
        public const string strFordM3CI220TransientDisturbancesName = "FordM3CI220TransientDisturbances"; // Test Item
        public const string strFordM1CI220TransientDisturbancesName = "FordM1CI220TransientDisturbances"; // Test Item
        public const string strIFordCI222LoadDumpName = "FordCI222LoadDump"; // Test Item
        public const string strFordCI230PowerCyclingName = "FordCI230PowerCycling"; // Test Item
        public const string strFordCI250GroundVoltageImmunityName = "FordCI250GroundVoltageImmunity"; // Test Item
        public const string strFordCI260VoltageDropoutImmunityName = "FordCI260VoltageDropoutImmunity"; // Test Item
        public const string strFordV3CI260VoltageDropoutImmunityName = "FordV3CI260VoltageDropoutImmunity"; // Test Item
        public const string strFordV5CI260VoltageDropoutImmunityName = "FordV5CI260VoltageDropoutImmunity"; // Test Item

        public const string strRenaultTestStandardName = "Renault"; // Test Standard
        public const string strRenaultTestVersion20 = "RNDS-C-00517-V3.0-2020";
        public const string strRenaultCommonParmsName = "RenaultCommonParms";
        public const string strRenaultTestSuffix = ".tst";
        public const string strRenaultCommonParmsSuffix = ".txt";
        public const string strRenaultTE02SlowDecreAndIncreVoltName = "RenaultTE02SlowDecreAndIncreVolt"; // Test Item
        public const string strRenaultTE03ResetBehaviorName = "RenaultTE03ResetBehavior"; // Test Item
        public const string strRenaultTE04NonUsualVoltageName = "RenaultTE04NonUsualVoltage"; // Test Item
        public const string strRenaultIC03Pulse5b5cName = "RenaultIC03Pulse5b5c"; // Test Item
        public const string strRenaultIC04MicroInterruptionName = "RenaultIC04MicroInterruption"; // Test Item
        public const string strRenaultIC05StartProfileName = "RenaultIC05StartProfile"; // Test Item
        public const string strRenaultIC06SuperimposedAcVoltageName = "RenaultIC06SuperimposedAcVoltage"; // Test Item

        public const string strChangAnTestStandardName = "ChangAn"; // Test Standard
        public const string strChangAnTestVersion20 = "VS-00.34-2020";
        public const string strChangAnCommonParmsName = "ChangAnCommonParms";
        public const string strChangAnTestSuffix = ".tst";
        public const string strChangAnCommonParmsSuffix = ".txt";
        public const string strChangAnDCPowerSupplyName = "ChangAnDCPowerSupply"; // Test Item
        public const string strChangAnOverVoltageName = "ChangAnOverVoltage"; // Test Item
        public const string strChangAnPulse10aName = "ChangAnPulse10a"; // Test Item
        public const string strChangAnPulse10bName = "ChangAnPulse10b"; // Test Item
        public const string strChangAnPulse10cName = "ChangAnPulse10c"; // Test Item
        public const string strChangAnPulse10dName = "ChangAnPulse10d"; // Test Item
        public const string strChangAnPulse4a4dName = "ChangAnPulse4a4d"; // Test Item
        public const string strChangAnPulse4eName = "ChangAnPulse4e"; // Test Item
        public const string strChangAnPulse4f4kName = "ChangAnPulse4f4k"; // Test Item
        public const string strChangAnPulse7aName = "ChangAnPulse7a"; // Test Item
        public const string strChangAnPulse7bName = "ChangAnPulse7b"; // Test Item
        public const string strChangAnPulse7cName = "ChangAnPulse7c"; // Test Item
        public const string strChangAnPulse7dName = "ChangAnPulse7d"; // Test Item
        public const string strChangAnPulse7eName = "ChangAnPulse7e"; // Test Item
        public const string strChangAnPulse8aName = "ChangAnPulse8a"; // Test Item
        public const string strChangAnPulse8bName = "ChangAnPulse8b"; // Test Item
        public const string strChangAnPulse8cName = "ChangAnPulse8c"; // Test Item
        public const string strChangAnPulse8dName = "ChangAnPulse8d"; // Test Item
        public const string strChangAnPulse8eName = "ChangAnPulse8e"; // Test Item
        public const string strChangAnPulse9aName = "ChangAnPulse9a"; // Test Item
        public const string strChangAnPulse9bName = "ChangAnPulse9b"; // Test Item
        public const string strChangAnPulse9cName = "ChangAnPulse9c"; // Test Item
        public const string strChangAnReverseVoltageName = "ChangAnReverseVoltage"; // Test Item

        public const string strChangChengTestStandardName = "ChangCheng"; // Test Standard
        public const string strChangChengTestVersion20 = "GWT A D01-01-2020";
        public const string strChangChengCommonParmsName = "ChangChengCommonParms";
        public const string strChangChengTestSuffix = ".tst";
        public const string strChangChengCommonParmsSuffix = ".txt";
        public const string strChangChengDynamicReversePolarityName = "ChangChengDynamicReversePolarity"; // Test Item
        public const string strChangChengLoadDumpName = "ChangChengLoadDump"; // Test Item
        public const string strChangChengLongTermOvervoltageName = "ChangChengLongTermOvervoltage"; // Test Item
        public const string strChangChengResetBehaviorName = "ChangChengResetBehavior"; // Test Item
        public const string strChangChengShortVoltageDropName = "ChangChengShortVoltageDrop"; // Test Item
        public const string strChangChengSlowDecreAndIncreVoltName = "ChangChengSlowDecreAndIncreVolt"; // Test Item
        public const string strChangChengStartProfileName = "ChangChengStartProfile"; // Test Item
        public const string strChangChengStaticReversePolarityName = "ChangChengStaticReversePolarity"; // Test Item
        public const string strChangChengSuperimposedAcVoltageName = "ChangChengSuperimposedAcVoltage"; // Test Item


        public const string strPsaTestStandardName = "Psa"; // Test Standard
        public const string strPsaTestVersion19 = "B21 7110-2019";
        public const string strPsaCommonParmsName = "PsaCommonParms";
        public const string strPsaTestSuffix = ".tst";
        public const string strPsaCommonParmsSuffix = ".txt";
        public const string strPsaEQIC01Name = "PsaEQIC01"; // Test Item
        public const string strPsaEQIC02Pulse2aName = "PsaEQIC02Pulse2a"; // Test Item
        public const string strPsaEQIC02Pulse3a3bName = "PsaEQIC02Pulse3a3b"; // Test Item
        public const string strPsaEQIC02Name = "PsaEQIC02"; // Test Item
        public const string strPsaEQIC03Name = "PsaEQIC03"; // Test Item
        public const string strPsaEQIC04Name = "PsaEQIC04"; // Test Item
        public const string strPsaEQIC05Name = "PsaEQIC05"; // Test Item
        public const string strPsaEQIC06Name = "PsaEQIC06"; // Test Item
        public const string strPsaEQIC10Name = "PsaEQIC10"; // Test Item
        public const string strPsaEQIC12_1Name = "PsaEQIC12_1"; // Test Item
        public const string strPsaEQIC12_2Name = "PsaEQIC12_2"; // Test Item
        public const string strPsaEQIC13Name = "PsaEQIC13"; // Test Item
        public const string strPsaEQTE01TmaxEFName = "PsaEQTE01TmaxEF"; // Test Item
        public const string strPsaEQTE01TminEFName = "PsaEQTE01TminEF"; // Test Item
        public const string strPsaEQTE02Name = "PsaEQTE02"; // Test Item
        public const string strPsaEQTE03Name = "PsaEQTE03"; // Test Item
        public const string strPsaEQTE04Name = "PsaEQTE04"; // Test Item
        public const string strPsaEQTE05Name = "PsaEQTE05"; // Test Item
        public const string strPsaEQTE06Name = "PsaEQTE06"; // Test Item
        public const string strPsaEQTE07Name = "PsaEQTE07"; // Test Item
        public const string strPsaEQTE08Name = "PsaEQTE08"; // Test Item




        public const string strSampleTestName = "SampleTest";
        public static string strSampleTestDir = "";
        public const string strSampleTestSuffix = ".si";


        public const string strPowerSupplyConfigFileName = "PowerSupply.txt";
        
        public static string strNone = "<none>";
        public static int iLan = 0;

        static Semaphore semUSB = new Semaphore(0, 1);
        public GlobalCfgForm gcf;

        private static bool bDefaultComputer = false;
        public PowerSupply powerSupplyForm;
        public HardwareSetupForm hardwareSetupForm;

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
            strLimitDir = m_DataDir + strLimitDir;
            strCorrectionTableDir = m_DataDir + "\\" + strCorrectionTableDir;
            strHardwareSetupDir = m_DataDir + "\\" + strHardwareSetupDir;
            strHardwareSetupFileName = strHardwareSetupDir + "\\Setup" + MainForm.strHardwareSetupSuffix; 

            strDeviceDir = m_DataDir + "\\" + strDeviceDir;
            strAmplifierDir = m_DataDir + "\\" + strAmplifierDir;
            strSignalGeneratorDir = m_DataDir + "\\" + strSignalGeneratorDir;
            strOcsilloscopeDir = m_DataDir + "\\" + strOcsilloscopeDir;
            //str7637Dir = m_DataDir + "\\" + str7637Dir;
            strCurrentProbeDir = m_DataDir + "\\" + strCurrentProbeDir;
            strVoltageProbeDir = m_DataDir + "\\" + strVoltageProbeDir;
            strVoltageMeterDir = m_DataDir + "\\" + strVoltageMeterDir;
            strWarmBoxDir = m_DataDir + "\\" + strWarmBoxDir;

            strStandardTestBaseDir = m_DataDir + "\\" + strStandardTestName;

            strSampleTestDir = m_DataDir + "\\" + strSampleTestName;
            strCustomWaveFormTestDir = m_DataDir + strCustomWaveFormTestDir;

            if (!File.Exists(strAccountFileName))
            {
                StreamWriter sw = new StreamWriter(strAccountFileName);
                sw.WriteLine("Admin,111111,0");
                sw.WriteLine("Normal,111111,1");
                sw.Close();
            }
            FileInfo finfo = new FileInfo( strAccountFileName);
            finfo.Attributes = FileAttributes.Hidden;

            CreateDir(strLimitDir);
            CreateDir(strCorrectionTableDir);
            CreateDir(strHardwareSetupDir);

            CreateDir(strDeviceDir);
            CreateDir(strAmplifierDir);
            CreateDir(strSignalGeneratorDir);
            CreateDir(strOcsilloscopeDir);
           // CreateDir(str7637Dir);
            CreateDir(strCurrentProbeDir);
            CreateDir(strVoltageProbeDir);
            CreateDir(strVoltageMeterDir);
            CreateDir(strWarmBoxDir);

            CreateDir(strStandardTestBaseDir);

            CreateDir(strSampleTestDir);
            CreateDir(strCustomWaveFormTestDir);
            try
            {
                string strBIOSNumber = GetBIOSNumber();
                string strComputerName = GetComputerName();
                if (((strBIOSNumber == "YX08MQLC") && (strComputerName == "Ellen"))
                    ||((strBIOSNumber == "PF0MNYCZ") && (strComputerName == "Ellen-PC"))
                    || ((strBIOSNumber == "PF2FJYP5") && (strComputerName == "DESKTOP-TDNSM55"))
                    || ((strBIOSNumber == "G5N0CV06V382193     ") && (strComputerName == "DESKTOP-6AVLMI2"))
                    || ((strBIOSNumber == "MP2MV6JN") && (strComputerName == "T")))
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

            this.Text = "LVEP-LAB";
        }

        private string GetBIOSNumber() 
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
                if (currentUserLevel == 0) 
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
            powerSupplyForm = new PowerSupply();
            powerSupplyForm.SetMainForm(this, nf.GetTreeView());
            powerSupplyForm.LoadCfg();

            hardwareSetupForm = new HardwareSetupForm(this, m_tv);

            this.Focus();
            return;
        }

        public PowerSupply GetPowerSupply()
        {
            return powerSupplyForm;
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
                case strCorrectionTableName:
                    return strCorrectionTableSuffix;
                case strHardwareSetupName:
                    return strHardwareSetupSuffix;

                case strDeviceName:
                case strAmplifierName:
                case strSignalGeneratorName:
                case strOcsilloscopeName:
                case strCurrentProbeName:
                case strVoltageProbeName:
                case strVoltageMeterName:
                case strWarmBoxName:
                    return strDeviceSuffix;

                case strSampleTestName:
                    return strSampleTestSuffix;
                case strCustomWaveFormTestName:
                    return strCustomWaveFormTestSuffix;

  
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

                case strSampleTestName:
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
        private static bool bKeyValid = false;
        private void NewUSBCheck()
        {
            myAllKey = new CDSI.CDSI_USBKey();
            bKeyValid = myAllKey.SupportLF();
        }

        public static bool USBKeyValid()
        {
            return bKeyValid || bDefaultComputer;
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
            sdf.ShowDialog();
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
        public LimitLineForm GetLimitLineForm()
        {
            return nf.GetLimitLineForm();
        }
        public CorrectionTableForm GetCorrectionTable()
        {
            return nf.GetCorrectionTable();
        }
        public HardwareSetupForm GetHardwareSetupForm()
        {
            return hardwareSetupForm;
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
        public VoltageProbeForm GetVoltageProbeForm()
        {
            return nf.GetVoltageProbeForm();
        }
        public CurrentProbeForm GetCurrentProbeForm()
        {
            return nf.GetCurrentProbeForm();
        }
        public VoltageMeterForm GetVoltageMeterForm()
        {
            return nf.GetVoltageMeterForm();
        }
        public WarmBoxForm GetWarmBoxForm()
        {
            return nf.GetWarmBox();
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

        public void ShowStf()
        {
            nf.ShowStf();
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
            /*PowerSupplyDialog psd = new PowerSupplyDialog(this, nf.GetTreeView(),0);
            psd.ShowDialog();*/
            powerSupplyForm.LoadCfg();
            powerSupplyForm.Show();
        }

        private void aVFCVFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoubleExpForm def = new DoubleExpForm();
            def.Show();
        }
        public MonitorIf m_monIf;
        public int monIf_Port = 0;
        public bool LoadOSC()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(this, m_tv);
            gcf.LoadGlobalCfg();
            string oscTmpl = gcf.GetOscilloscopeTmpl();
            OcsilloscopeForm of = GetOscilloscopeForm();
            of.LoadOcsilloscope(oscTmpl);
            structComm stComm = new structComm();
            of.GetCommParms(ref stComm);
            m_monIf = Drivers.LoadMonitorDriver(ref stComm);
            monIf_Port = stComm.iInternalPort;
            try
            {
                m_monIf.Write("*IDN?\n");
                m_monIf.Read("");
            }
            catch
            {
                MessageBox.Show("Oscilloscope not online!");
                return false;
            }

            return true;
        }

        private void GetPictureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!LoadOSC())
                return;

            CaptureFrm ctf = new CaptureFrm(m_monIf, this, m_tv);
            ctf.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void hardwareSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hardwareSetupForm.Show();
            hardwareSetupForm.LoadHardwareSetup("");
        }
    }
}