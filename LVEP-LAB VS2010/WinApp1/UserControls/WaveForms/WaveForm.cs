using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using System.IO;
using System.Xml;
using System.Collections;
using LFILAB.Devices;
using LFILAB;

namespace LFILAB.WaveForms
{
    public partial class WaveForm : Form
    {
        private MainForm m_mf;
        private TreeView m_tv;
        private bool m_bStandard;
        private string m_strTestLevel;
        private string m_strTestSeverity;
        private string m_userTestDir;
        private string m_standardTestBaseDir;
        private string m_testStandardName;
        private string m_testItemName;
        private string m_testSuffix;

        public BenzPowerSupplyRangeTest benz_PowerSupplyRange;
        public BenzLongTermOvervoltageTest benz_LongTermOvervoltage;
        public BenzTransientOvervoltageTest benz_TransientOvervoltage;
        public BenzJumpStartTest benz_JumpStart;
        public BenzLoadDumpTest benz_LoadDump;
        public BenzTransientUndervoltageTest benz_TransientUndervoltage;
        public BenzVoltDecreaseAndIncreaseTest benz_VoltDecreaseAndIncrease;
        public BenzStartPulsesColdStartTest benz_StartPulsesColdStart;
        public BenzDynamicReversePolarityTest benz_DynamicReversePolarity;
        public BenzStartPulsesHotStartTest benz_StartPulsesHotStart;
        public BenzStaticReversePolarityTest benz_StaticReversePolarity;
        public BenzResetBehaviorTest benz_ResetBehavior;
        public BenzSuperimposedAcVoltageTest benz_SuperimposedAcVoltage;
        public BenzPinInterruptionTest benz_PinInterruption;
        public BenzShortTermInterruptionTest benz_ShortTermInterruption;

        public VwLoadDumpTest vw_LoadDump;
        public VwLongTermOvervoltageTest vw_LongTermOvervoltage;
        public VwTransientOvervoltageTest vw_TransientOvervoltage;
        public VwJumpStartTest vw_JumpStart;
        public VwResetBehaviorTest vw_ResetBehavior;
        public VwSlowDecreAndIncreVoltTest vw_SlowDecreAndIncreVolt;
        public VwSlowDecreQuickIncreVoltTest vw_SlowDecreQuickIncreVolt;
        public VwStartPulsesColdStartTest vw_StartPulsesColdStart;
        public VwTransientUndervoltageTest vw_TransientUndervoltage;
        public VwTransientUndervoltage03bTest vw_TransientUndervoltage03b;
        public VwDynamicReversePolarityTest vw_DynamicReversePolarity;
        public VwStartPulsesHotStartTest vw_StartPulsesHotStart;
        public VwStaticReversePolarityTest vw_StaticReversePolarity;
        public VwVehicleElectricalControlTest vw_VehicleElectricalControl;
        public VwSuperimposedAcVoltageTest vw_SuperimposedAcVoltage;
        public VwPinInterruptionsTest vw_PinInterruptions;
        public VwBriefInterruptionsTest vw_BriefInterruptions;
        public VwQuiescentCurrentTest vw_QuiescentCurrentTest;

        public BmwLoadDumpTest bmw_LoadDump;
        public BmwLongTermOvervoltageTest bmw_LongTermOvervoltage;
        public BmwTransientOvervoltageTest bmw_TransientOvervoltage;
        public BmwJumpStartFromZeroTest bmw_JumpStartFromZero;
        public BmwJumpStartFromNotZeroTest bmw_JumpStartFromNotZero;
        public BmwResetBehaviorTest bmw_ResetBehavior;
        public BmwSlowDecreAndIncreVoltTest bmw_SlowDecreAndIncreVolt;
        public BmwSlowDecreQuickIncreVoltTest bmw_SlowDecreQuickIncreVolt;
        public BmwStartPulsesColdStartTest bmw_StartPulsesColdStart;
        public BmwTransientUndervoltageTest bmw_TransientUndervoltage;
        public BmwTransientUndervoltage03bTest bmw_TransientUndervoltage03b;
        public BmwDynamicReversePolarityTest bmw_DynamicReversePolarity;
        public BmwStartPulsesHotStartTest bmw_StartPulsesHotStart;
        public BmwStaticReversePolarityTest bmw_StaticReversePolarity;
        public BmwVehicleElectricalControlTest bmw_VehicleElectricalControl;
        public BmwSuperimposedAcVoltageTest bmw_SuperimposedAcVoltage;
        public BmwPinOpenCircuitTest bmw_PinOpenCircuit;
        public BmwShortTermOpenCircuitTest bmw_ShortTermOpenCircuit;


        public JiLiLoadDumpTest jili_LoadDump;
        public JiLiLongTermOvervoltageTest jili_LongTermOvervoltage;
        public JiLiTransientOvervoltageTest jili_TransientOvervoltage;
        public JiLiJumpStartTest jili_JumpStart;
        public JiLiResetBehaviorTest jili_ResetBehavior;
        public JiLiSlowDecreAndIncreVoltTest jili_SlowDecreAndIncreVolt;
        public JiLiSlowDecreQuickIncreVoltTest jili_SlowDecreQuickIncreVolt;
        public JiLiStartPulsesColdStartTest jili_StartPulsesColdStart;
        public JiLiTransientUndervoltageTest jili_TransientUndervoltage;
        public JiLiDynamicReversePolarityTest jili_DynamicReversePolarity;
        public JiLiStartPulsesHotStartTest jili_StartPulsesHotStart;
        public JiLiStaticReversePolarityTest jili_StaticReversePolarity;
        public JiLiVehicleElectricalControlTest jili_VehicleElectricalControl;
        public JiLiSuperimposedAcVoltageTest jili_SuperimposedAcVoltage;
        public JiLiPinInterruptionTest jili_PinInterruption;
        public JiLiShortTermInterruptionTest jili_ShortTermInterruption;

        public ISO16750LoadDumpTest iso16750_LoadDump;
        public ISO16750LongTermOvervoltageTest iso16750_LongTermOvervoltage;
        public ISO16750TransientOvervoltageTest iso16750_TransientOvervoltage;
        public ISO16750DirectDcSupplyVoltageTest iso16750_DirectDcSupplyVoltage;
        public ISO16750MicroInterruptionTest iso16750_MicroInterruption;
        public ISO16750ResetBehaviorTest iso16750_ResetBehavior;
        public ISO16750SlowDecreAndIncreVoltTest iso16750_SlowDecreAndIncreVolt;
        public ISO16750OpenCircuitTest iso16750_OpenCircuit;
        public ISO16750ShortVoltageDropTest iso16750_ShortVoltageDrop;
        public ISO16750ReversePolarityTest iso16750_ReversePolarity;
        public ISO16750StartProfileTest iso16750_StartProfile;
        public ISO16750SuperimposedAcVoltageTest iso16750_SuperimposedAcVoltage;

        GB28046LoadDumpTest gb28046_LoadDump;
        GB28046LongTermOvervoltageTest gb28046_LongTermOvervoltage;
        GB28046PowerSupplyTest gb28046_PowerSupply;
        GB28046ResetBehaviorTest gb28046_ResetBehavior;
        GB28046SlowDecreAndIncreVoltTest gb28046_SlowDecreAndIncreVolt;
        GB28046ShortVoltageDropTest gb28046_ShortVoltageDrop;
        GB28046StartProfileTest gb28046_StartProfile;
        GB28046SuperimposedAcVoltageTest gb28046_SuperimposedAcVoltage;

        public ISO21780LoadDumpTest iso21780_LoadDump;
        public ISO21780LongTermOvervoltageTest iso21780_LongTermOvervoltage;
        public ISO21780ShortTimeOvervoltageTest iso21780_ShortTimeOvervoltage;
        public ISO21780NominalVoltageRangeTest iso21780_NominalVoltageRange;
        public ISO21780MicroInterruptionTest iso21780_MicroInterruption;
        public ISO21780ResetBehaviorTest iso21780_ResetBehavior;
        public ISO21780SlowDecreAndIncreVoltTest iso21780_SlowDecreAndIncreVolt;
        public ISO21780TransitoryVoltageRangeTest iso21780_TransitoryVoltageRange;
        public ISO21780OverVoltageWithConsumer iso21780_OverVoltageWithConsumer;
        public ISO21780StartProfileTest iso21780_StartProfile;
        public ISO21780SuperimposedAcVoltageTest iso21780_SuperimposedAcVoltage;

        FordCI210ContinuousPowerLineDisturbancesTest ford_CI210ContinuousPowerLineDisturbances;
        FordCI220TransientDisturbancesTest ford_CI220TransientDisturbances;
        FordM1CI220TransientDisturbancesTest ford_M1CI220TransientDisturbances;
        FordCI222LoadDumpTest ford_CI222LoadDump;
        FordCI230PowerCyclingTest ford_CI230PowerCycling;
        FordCI250GroundVoltageImmunityTest ford_CI250GroundVoltageImmunity;
        FordCI260VoltageDropoutImmunityTest ford_CI260VoltageDropoutImmunity;
        FordV3CI260VoltageDropoutImmunityTest ford_V3CI260VoltageDropoutImmunity;
        FordV5CI260VoltageDropoutImmunityTest ford_V5CI260VoltageDropoutImmunity;

        RenaultTE02SlowDecreAndIncreVoltTest renault_TE02SlowDecreAndIncreVolt;
        RenaultTE03ResetBehaviorTest renault_TE03ResetBehavior;
        RenaultTE04NonUsualVoltageTest renault_TE04NonUsualVoltage;
        RenaultIC03Pulse5b5cTest renault_IC03Pulse5b5c;
        RenaultIC04MicroInterruptionTest renault_IC04MicroInterruption;
        RenaultIC05StartProfileTest renault_IC05StartProfile;
        RenaultIC06SuperimposedAcVoltageTest renault_IC06SuperimposedAcVoltage;

        ChangAnDCPowerSupplyTest changAn_DCPowerSupply;
        ChangAnOverVoltageTest changAn_OverVoltage;
        ChangAnPulse10aTest changAn_Pulse10a;
        ChangAnPulse10bTest changAn_Pulse10b;
        ChangAnPulse10cTest changAn_Pulse10c;
        ChangAnPUlse4a4dTest changAn_Pulse4a4d;
        ChangAnPulse4eTest changAn_Pulse4e;
        ChangAnPulse4f4kTest changAn_Pulse4f4k;
        ChangAnPulse7aTest changAn_Pulse7a;
        ChangAnPulse7bTest changAn_Pulse7b;
        ChangAnPulse7CTest changAn_Pulse7c;
        ChangAnPulse7dTest changAn_Pulse7d;
        ChangAnPulse7eTest changAn_Pulse7e;
        ChangAnPulse8aTest changAn_Pulse8a;
        ChangAnPulse8bTest changAn_Pulse8b;
        ChangAnPulse8cTest changAn_Pulse8c;
        ChangAnPulse8dTest changAn_Pulse8d;
        ChangAnPulse8eTest changAn_Pulse8e;
        ChangAnPulse9aTest changAn_Pulse9a;
        ChangAnPulse9bTest changAn_Pulse9b;
        ChangAnPulse9cTest changAn_Pulse9c;
        ChangAnReverseVoltageTest changAn_ReverseVoltage;

        ChangChengLoadDumpTest changCheng_LoadDump;
        ChangChengLongTermOvervoltageTest changCheng_LongTermOvervoltage;
        ChangChengResetBehaviorTest changCheng_ResetBehavior;
        ChangChengShortVoltageDropTest changCheng_ShortVoltageDrop;
        ChangChengSlowDecreAndIncreVoltTest changCheng_SlowDecreAndIncreVolt;
        ChangChengStartProfileTest changCheng_StartProfile;
        ChangChengStaticReversePolarityTest changCheng_StaticReversePolarity;
        ChangChengDynamicReversePolarityTest changCheng_DynamicReversePolarity;
        ChangChengSuperimposedAcVoltageTest changCheng_SuperimposedAcVoltage;


        PsaEQIC01Test psa_EQIC01;
        PsaEQIC02Pulse2aTest psa_EQIC02Pulse2a;
        PsaEQIC02Pulse3a3bTest psa_EQIC02Pulse3a3b;
        PsaEQIC02Test psa_EQIC02;
        PsaEQIC03Test psa_EQIC03;
        PsaEQIC04Test psa_EQIC04;
        PsaEQIC05Test psa_EQIC05;
        PsaEQIC06Test psa_EQIC06;
        PsaEQIC10Test psa_EQIC10;
        PsaEQIC12_1Test psa_EQIC12_1;
        PsaEQIC12_2Test psa_EQIC12_2;
        PsaEQIC13Test psa_EQIC13;
        PsaEQTE01TmaxEFTest psa_EQTE01TmaxEF;
        PsaEQTE01TminEFTest psa_EQTE01TminEF;
        PsaEQTE02Test psa_EQTE02;
        PsaEQTE03Test psa_EQTE03;
        PsaEQTE04Test psa_EQTE04;
        PsaEQTE05Test psa_EQTE05;
        PsaEQTE06Test psa_EQTE06;
        PsaEQTE07Test psa_EQTE07;
        PsaEQTE08Test psa_EQTE08;

        // parameterized constructor
        public WaveForm(MainForm mf, TreeView tv,
                                  string testStandardName, string testItemName, string testSuffix,
                                  bool bStandard, string testLevel, string testLevelSeverity)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;

            m_mf = mf;
            m_tv = tv;

            m_standardTestBaseDir = MainForm.strStandardTestBaseDir;
            m_testStandardName = testStandardName;
            m_testItemName = testItemName;
            m_testSuffix = testSuffix;

            m_bStandard = bStandard;
            m_strTestLevel = testLevel;
            m_strTestSeverity = testLevelSeverity;

            this.MdiParent = m_mf;
            this.Text = testStandardName + "<" + testItemName + ">";

            if (testStandardName == MainForm.strBenzTestStandardName)//standard name 
            {
                BenzCommonParmsForm bbf = new BenzCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strBenzPowerSupplyRangeName)//item name 
                {
                    benz_PowerSupplyRange = new BenzPowerSupplyRangeTest(testLevel, mf, m_tv);
                    benz_PowerSupplyRange.SetMainForm(mf, m_tv);
                    benz_PowerSupplyRange.Dock = DockStyle.Fill;
                    benz_PowerSupplyRange.SetCommonParms(bbf);
                    benz_PowerSupplyRange.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_PowerSupplyRange, 0, 1);
                }
                else if (testItemName == MainForm.strBenzLongTermOvervoltageName)//item name 
                {
                    benz_LongTermOvervoltage = new BenzLongTermOvervoltageTest(testLevel, mf, m_tv);
                    benz_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    benz_LongTermOvervoltage.Dock = DockStyle.Fill;
                    benz_LongTermOvervoltage.SetCommonParms(bbf);
                    benz_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_LongTermOvervoltage, 0, 1);
                    
                }
                else if (testItemName == MainForm.strBenzTransientOvervoltageName)//item name 
                {
                    benz_TransientOvervoltage = new BenzTransientOvervoltageTest(testLevel, mf, m_tv);
                    benz_TransientOvervoltage.SetMainForm(mf, m_tv);
                    benz_TransientOvervoltage.Dock = DockStyle.Fill;
                    benz_TransientOvervoltage.SetCommonParms(bbf);
                    benz_TransientOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_TransientOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strBenzJumpStartName)//item name 
                {
                    benz_JumpStart = new BenzJumpStartTest(testLevel, mf, m_tv);
                    benz_JumpStart.SetMainForm(mf, m_tv);
                    benz_JumpStart.Dock = DockStyle.Fill;
                    benz_JumpStart.SetCommonParms(bbf);
                    benz_JumpStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_JumpStart, 0, 1);

                }
                else if (testItemName == MainForm.strBenzLoadDumpName)//item name 
                {
                    benz_LoadDump = new BenzLoadDumpTest(testLevel, mf, m_tv);
                    benz_LoadDump.SetMainForm(mf, m_tv);
                    benz_LoadDump.Dock = DockStyle.Fill;
                    benz_LoadDump.SetCommonParms(bbf);
                    benz_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strBenzTransientUndervoltageName)//item name 
                {
                    benz_TransientUndervoltage = new BenzTransientUndervoltageTest(testLevel, mf, m_tv);
                    benz_TransientUndervoltage.SetMainForm(mf, m_tv);
                    benz_TransientUndervoltage.Dock = DockStyle.Fill;
                    benz_TransientUndervoltage.SetCommonParms(bbf);
                    benz_TransientUndervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_TransientUndervoltage, 0, 1);

                }
                else if (testItemName == MainForm.strBenzVoltDecreaseAndIncreaseName)//item name 
                {
                    benz_VoltDecreaseAndIncrease = new BenzVoltDecreaseAndIncreaseTest(testLevel, mf, m_tv);
                    benz_VoltDecreaseAndIncrease.SetMainForm(mf, m_tv);
                    benz_VoltDecreaseAndIncrease.Dock = DockStyle.Fill;
                    benz_VoltDecreaseAndIncrease.SetCommonParms(bbf);
                    benz_VoltDecreaseAndIncrease.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_VoltDecreaseAndIncrease, 0, 1);
                }
                else if (testItemName == MainForm.strBenzStartPulsesColdStartName)//item name 
                {
                    benz_StartPulsesColdStart = new BenzStartPulsesColdStartTest(testLevel, mf, m_tv);
                    benz_StartPulsesColdStart.SetMainForm(mf, m_tv);
                    benz_StartPulsesColdStart.Dock = DockStyle.Fill;
                    benz_StartPulsesColdStart.SetCommonParms(bbf);
                    benz_StartPulsesColdStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_StartPulsesColdStart, 0, 1);
                }
                else if (testItemName == MainForm.strBenzVwDynamicReversePolarityName)//item name 
                {
                    benz_DynamicReversePolarity = new BenzDynamicReversePolarityTest(testLevel, mf, m_tv);
                    benz_DynamicReversePolarity.SetMainForm(mf, m_tv);
                    benz_DynamicReversePolarity.Dock = DockStyle.Fill;
                    benz_DynamicReversePolarity.SetCommonParms(bbf);
                    benz_DynamicReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_DynamicReversePolarity, 0, 1);

                }
                else if (testItemName == MainForm.strBenzStartPulsesHotStartName)//item name 
                {
                    benz_StartPulsesHotStart = new BenzStartPulsesHotStartTest(testLevel, mf, m_tv);
                    benz_StartPulsesHotStart.SetMainForm(mf, m_tv);
                    benz_StartPulsesHotStart.Dock = DockStyle.Fill;
                    benz_StartPulsesHotStart.SetCommonParms(bbf);
                    benz_StartPulsesHotStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_StartPulsesHotStart, 0, 1);
                }
                else if (testItemName == MainForm.strBenzStaticReversePolarityName)//item name 
                {
                    benz_StaticReversePolarity = new BenzStaticReversePolarityTest(testLevel, mf, m_tv);
                    benz_StaticReversePolarity.SetMainForm(mf, m_tv);
                    benz_StaticReversePolarity.Dock = DockStyle.Fill;
                    benz_StaticReversePolarity.SetCommonParms(bbf);
                    benz_StaticReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_StaticReversePolarity, 0, 1);

                }
                else if (testItemName == MainForm.strBenzResetBehaviorName)//item name 
                {
                    benz_ResetBehavior = new BenzResetBehaviorTest(testLevel, mf, m_tv);
                    benz_ResetBehavior.SetMainForm(mf, m_tv);
                    benz_ResetBehavior.Dock = DockStyle.Fill;
                    benz_ResetBehavior.SetCommonParms(bbf);
                    benz_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strBenzSuperimposedAcVoltageName)//item name 
                {
                    benz_SuperimposedAcVoltage = new BenzSuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    benz_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    benz_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    benz_SuperimposedAcVoltage.SetCommonParms(bbf);
                    benz_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_SuperimposedAcVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strBenzPinInterruptionName)//item name 
                {
                    benz_PinInterruption = new BenzPinInterruptionTest(testLevel, mf, m_tv);
                    benz_PinInterruption.SetMainForm(mf, m_tv);
                    benz_PinInterruption.Dock = DockStyle.Fill;
                    benz_PinInterruption.SetCommonParms(bbf);
                    benz_PinInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_PinInterruption, 0, 1);
                }
                else if (testItemName == MainForm.strBenzShortTermInterruptionName)//item name 
                {
                    benz_ShortTermInterruption = new BenzShortTermInterruptionTest(testLevel, mf, m_tv);
                    benz_ShortTermInterruption.SetMainForm(mf, m_tv);
                    benz_ShortTermInterruption.Dock = DockStyle.Fill;
                    benz_ShortTermInterruption.SetCommonParms(bbf);
                    benz_ShortTermInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(benz_ShortTermInterruption, 0, 1);
                }
            }
            if (testStandardName == MainForm.strVwTestStandardName)//standard name 
            {
                VwnCommonParmsForm bbf = new VwnCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strVwLoadDumpName)//item name 
                {
                    vw_LoadDump = new VwLoadDumpTest(testLevel, mf, m_tv);
                    vw_LoadDump.SetMainForm(mf, m_tv);
                    vw_LoadDump.Dock = DockStyle.Fill;
                    vw_LoadDump.SetCommonParms(bbf);
                    vw_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strVwLongTermOvervoltageName)//item name 
                {
                    vw_LongTermOvervoltage = new VwLongTermOvervoltageTest(testLevel, mf, m_tv);
                    vw_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    vw_LongTermOvervoltage.Dock = DockStyle.Fill;
                    vw_LongTermOvervoltage.SetCommonParms(bbf);
                    vw_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_LongTermOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strVwTransientOvervoltageName)//item name 
                {
                    vw_TransientOvervoltage = new VwTransientOvervoltageTest(testLevel, mf, m_tv);
                    vw_TransientOvervoltage.SetMainForm(mf, m_tv);
                    vw_TransientOvervoltage.Dock = DockStyle.Fill;
                    vw_TransientOvervoltage.SetCommonParms(bbf);
                    vw_TransientOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_TransientOvervoltage, 0, 1);
                }
                if (testItemName == MainForm.strVwJumpStartName)//item name 
                {
                    vw_JumpStart = new VwJumpStartTest(testLevel, mf, m_tv);
                    vw_JumpStart.SetMainForm(mf, m_tv);
                    vw_JumpStart.Dock = DockStyle.Fill;
                    vw_JumpStart.SetCommonParms(bbf);
                    vw_JumpStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_JumpStart, 0, 1);
                }
                else if (testItemName == MainForm.strVwResetBehaviorName)//item name 
                {
                    vw_ResetBehavior = new VwResetBehaviorTest(testLevel, mf, m_tv);
                    vw_ResetBehavior.SetMainForm(mf, m_tv);
                    vw_ResetBehavior.Dock = DockStyle.Fill;
                    vw_ResetBehavior.SetCommonParms(bbf);
                    vw_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strVwSlowDecreAndIncreVoltName)//item name 
                {
                    vw_SlowDecreAndIncreVolt = new VwSlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    vw_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    vw_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    vw_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    vw_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strVwSlowDecreQuickIncreVoltName)//item name 
                {
                    vw_SlowDecreQuickIncreVolt = new VwSlowDecreQuickIncreVoltTest(testLevel, mf, m_tv);
                    vw_SlowDecreQuickIncreVolt.SetMainForm(mf, m_tv);
                    vw_SlowDecreQuickIncreVolt.Dock = DockStyle.Fill;
                    vw_SlowDecreQuickIncreVolt.SetCommonParms(bbf);
                    vw_SlowDecreQuickIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_SlowDecreQuickIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strVwStartPulsesColdStartName)//item name 
                {
                    vw_StartPulsesColdStart = new VwStartPulsesColdStartTest(testLevel, mf, m_tv);
                    vw_StartPulsesColdStart.SetMainForm(mf, m_tv);
                    vw_StartPulsesColdStart.Dock = DockStyle.Fill;
                    vw_StartPulsesColdStart.SetCommonParms(bbf);
                    vw_StartPulsesColdStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_StartPulsesColdStart, 0, 1);
                }
                else if (testItemName == MainForm.strVwTransientUndervoltageName)//item name 
                {
                    vw_TransientUndervoltage = new VwTransientUndervoltageTest(testLevel, mf, m_tv);
                    vw_TransientUndervoltage.SetMainForm(mf, m_tv);
                    vw_TransientUndervoltage.Dock = DockStyle.Fill;
                    vw_TransientUndervoltage.SetCommonParms(bbf);
                    vw_TransientUndervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_TransientUndervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strVwTransientUndervoltage03bName)//item name 
                {
                    vw_TransientUndervoltage03b = new VwTransientUndervoltage03bTest(testLevel, mf, m_tv);
                    vw_TransientUndervoltage03b.SetMainForm(mf, m_tv);
                    vw_TransientUndervoltage03b.Dock = DockStyle.Fill;
                    vw_TransientUndervoltage03b.SetCommonParms(bbf);
                    vw_TransientUndervoltage03b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_TransientUndervoltage03b, 0, 1);
                }
                else if (testItemName == MainForm.strVwVwDynamicReversePolarityName)//item name 
                {
                    vw_DynamicReversePolarity = new VwDynamicReversePolarityTest(testLevel, mf, m_tv);
                    vw_DynamicReversePolarity.SetMainForm(mf, m_tv);
                    vw_DynamicReversePolarity.Dock = DockStyle.Fill;
                    vw_DynamicReversePolarity.SetCommonParms(bbf);
                    vw_DynamicReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_DynamicReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strVwStartPulsesHotStartName)//item name 
                {
                    vw_StartPulsesHotStart = new VwStartPulsesHotStartTest(testLevel, mf, m_tv);
                    vw_StartPulsesHotStart.SetMainForm(mf, m_tv);
                    vw_StartPulsesHotStart.Dock = DockStyle.Fill;
                    vw_StartPulsesHotStart.SetCommonParms(bbf);
                    vw_StartPulsesHotStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_StartPulsesHotStart, 0, 1);
                }
                else if (testItemName == MainForm.strVwStaticReversePolarityName)//item name 
                {
                    vw_StaticReversePolarity = new VwStaticReversePolarityTest(testLevel, mf, m_tv);
                    vw_StaticReversePolarity.SetMainForm(mf, m_tv);
                    vw_StaticReversePolarity.Dock = DockStyle.Fill;
                    vw_StaticReversePolarity.SetCommonParms(bbf);
                    vw_StaticReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_StaticReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strVwVehicleElectricalControlName)//item name 
                {
                    vw_VehicleElectricalControl = new VwVehicleElectricalControlTest(testLevel, mf, m_tv);
                    vw_VehicleElectricalControl.SetMainForm(mf, m_tv);
                    vw_VehicleElectricalControl.Dock = DockStyle.Fill;
                    vw_VehicleElectricalControl.SetCommonParms(bbf);
                    vw_VehicleElectricalControl.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_VehicleElectricalControl, 0, 1);
                }
                else if (testItemName == MainForm.strVwSuperimposedAcVoltageName)//item name 
                {
                    vw_SuperimposedAcVoltage = new VwSuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    vw_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    vw_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    vw_SuperimposedAcVoltage.SetCommonParms(bbf);
                    vw_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_SuperimposedAcVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strVwPinInterruptionsName)//item name 
                {
                    vw_PinInterruptions = new VwPinInterruptionsTest(testLevel, mf, m_tv);
                    vw_PinInterruptions.SetMainForm(mf, m_tv);
                    vw_PinInterruptions.Dock = DockStyle.Fill;
                    vw_PinInterruptions.SetCommonParms(bbf);
                    vw_PinInterruptions.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_PinInterruptions, 0, 1);
                }
                else if (testItemName == MainForm.strVwBriefInterruptionsName)//item name 
                {
                    vw_BriefInterruptions = new VwBriefInterruptionsTest(testLevel, mf, m_tv);
                    vw_BriefInterruptions.SetMainForm(mf, m_tv);
                    vw_BriefInterruptions.Dock = DockStyle.Fill;
                    vw_BriefInterruptions.SetCommonParms(bbf);
                    vw_BriefInterruptions.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_BriefInterruptions, 0, 1);
                }
                else if (testItemName == MainForm.strVwQuiescentCurrentName)//item name 
                {
                    vw_QuiescentCurrentTest = new VwQuiescentCurrentTest(testLevel, mf, m_tv);
                    vw_QuiescentCurrentTest.SetMainForm(mf, m_tv);
                    vw_QuiescentCurrentTest.Dock = DockStyle.Fill;
                    vw_QuiescentCurrentTest.SetCommonParms(bbf);
                    vw_QuiescentCurrentTest.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(vw_QuiescentCurrentTest, 0, 1);
                }

            }
            if (testStandardName == MainForm.strBmwTestStandardName || testStandardName == MainForm.strBmw2021TestStandardName)//standard name 
            {
                BmwCommonParmsForm bbf = new BmwCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strBmwLoadDumpName)//item name 
                {
                    bmw_LoadDump = new BmwLoadDumpTest(testLevel, mf, m_tv);
                    bmw_LoadDump.SetMainForm(mf, m_tv);
                    bmw_LoadDump.Dock = DockStyle.Fill;
                    bmw_LoadDump.SetCommonParms(bbf);
                    bmw_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strBmwLongTermOvervoltageName)//item name 
                {
                    bmw_LongTermOvervoltage = new BmwLongTermOvervoltageTest(testLevel, mf, m_tv);
                    bmw_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    bmw_LongTermOvervoltage.Dock = DockStyle.Fill;
                    bmw_LongTermOvervoltage.SetCommonParms(bbf);
                    bmw_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_LongTermOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strBmwTransientOvervoltageName)//item name 
                {
                    bmw_TransientOvervoltage = new BmwTransientOvervoltageTest(testLevel, mf, m_tv);
                    bmw_TransientOvervoltage.SetMainForm(mf, m_tv);
                    bmw_TransientOvervoltage.Dock = DockStyle.Fill;
                    bmw_TransientOvervoltage.SetCommonParms(bbf);
                    bmw_TransientOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_TransientOvervoltage, 0, 1);
                }
                if (testItemName == MainForm.strBmwJumpStartFromZeroName)//item name 
                {
                    bmw_JumpStartFromZero = new BmwJumpStartFromZeroTest(testLevel, mf, m_tv);
                    bmw_JumpStartFromZero.SetMainForm(mf, m_tv);
                    bmw_JumpStartFromZero.Dock = DockStyle.Fill;
                    bmw_JumpStartFromZero.SetCommonParms(bbf);
                    bmw_JumpStartFromZero.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_JumpStartFromZero, 0, 1);
                }
                if (testItemName == MainForm.strBmwJumpStartFromNotZeroName)//item name 
                {
                    bmw_JumpStartFromNotZero = new BmwJumpStartFromNotZeroTest(testLevel, mf, m_tv);
                    bmw_JumpStartFromNotZero.SetMainForm(mf, m_tv);
                    bmw_JumpStartFromNotZero.Dock = DockStyle.Fill;
                    bmw_JumpStartFromNotZero.SetCommonParms(bbf);
                    bmw_JumpStartFromNotZero.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_JumpStartFromNotZero, 0, 1);
                }
                else if (testItemName == MainForm.strBmwResetBehaviorName)//item name 
                {
                    bmw_ResetBehavior = new BmwResetBehaviorTest(testLevel, mf, m_tv);
                    bmw_ResetBehavior.SetMainForm(mf, m_tv);
                    bmw_ResetBehavior.Dock = DockStyle.Fill;
                    bmw_ResetBehavior.SetCommonParms(bbf);
                    bmw_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strBmwSlowDecreAndIncreVoltName)//item name 
                {
                    bmw_SlowDecreAndIncreVolt = new BmwSlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    bmw_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    bmw_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    bmw_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    bmw_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strBmwSlowDecreQuickIncreVoltName)//item name 
                {
                    bmw_SlowDecreQuickIncreVolt = new BmwSlowDecreQuickIncreVoltTest(testLevel, mf, m_tv);
                    bmw_SlowDecreQuickIncreVolt.SetMainForm(mf, m_tv);
                    bmw_SlowDecreQuickIncreVolt.Dock = DockStyle.Fill;
                    bmw_SlowDecreQuickIncreVolt.SetCommonParms(bbf);
                    bmw_SlowDecreQuickIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_SlowDecreQuickIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strBmwStartPulsesColdStartName)//item name 
                {
                    bmw_StartPulsesColdStart = new BmwStartPulsesColdStartTest(testLevel, mf, m_tv);
                    bmw_StartPulsesColdStart.SetMainForm(mf, m_tv);
                    bmw_StartPulsesColdStart.Dock = DockStyle.Fill;
                    bmw_StartPulsesColdStart.SetCommonParms(bbf);
                    bmw_StartPulsesColdStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_StartPulsesColdStart, 0, 1);
                }
                else if (testItemName == MainForm.strBmwTransientUndervoltageName)//item name 
                {
                    bmw_TransientUndervoltage = new BmwTransientUndervoltageTest(testLevel, mf, m_tv);
                    bmw_TransientUndervoltage.SetMainForm(mf, m_tv);
                    bmw_TransientUndervoltage.Dock = DockStyle.Fill;
                    bmw_TransientUndervoltage.SetCommonParms(bbf);
                    bmw_TransientUndervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_TransientUndervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strBmwTransientUndervoltage03bName)//item name 
                {
                    bmw_TransientUndervoltage03b = new BmwTransientUndervoltage03bTest(testLevel, mf, m_tv);
                    bmw_TransientUndervoltage03b.SetMainForm(mf, m_tv);
                    bmw_TransientUndervoltage03b.Dock = DockStyle.Fill;
                    bmw_TransientUndervoltage03b.SetCommonParms(bbf);
                    bmw_TransientUndervoltage03b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_TransientUndervoltage03b, 0, 1);
                }
                else if (testItemName == MainForm.strBmwVwDynamicReversePolarityName)//item name 
                {
                    bmw_DynamicReversePolarity = new BmwDynamicReversePolarityTest(testLevel, mf, m_tv);
                    bmw_DynamicReversePolarity.SetMainForm(mf, m_tv);
                    bmw_DynamicReversePolarity.Dock = DockStyle.Fill;
                    bmw_DynamicReversePolarity.SetCommonParms(bbf);
                    bmw_DynamicReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_DynamicReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strBmwStartPulsesHotStartName)//item name 
                {
                    bmw_StartPulsesHotStart = new BmwStartPulsesHotStartTest(testLevel, mf, m_tv);
                    bmw_StartPulsesHotStart.SetMainForm(mf, m_tv);
                    bmw_StartPulsesHotStart.Dock = DockStyle.Fill;
                    bmw_StartPulsesHotStart.SetCommonParms(bbf);
                    bmw_StartPulsesHotStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_StartPulsesHotStart, 0, 1);
                }
                else if (testItemName == MainForm.strBmwStaticReversePolarityName)//item name 
                {
                    bmw_StaticReversePolarity = new BmwStaticReversePolarityTest(testLevel, mf, m_tv);
                    bmw_StaticReversePolarity.SetMainForm(mf, m_tv);
                    bmw_StaticReversePolarity.Dock = DockStyle.Fill;
                    bmw_StaticReversePolarity.SetCommonParms(bbf);
                    bmw_StaticReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_StaticReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strBmwVehicleElectricalControlName)//item name 
                {
                    bmw_VehicleElectricalControl = new BmwVehicleElectricalControlTest(testLevel, mf, m_tv);
                    bmw_VehicleElectricalControl.SetMainForm(mf, m_tv);
                    bmw_VehicleElectricalControl.Dock = DockStyle.Fill;
                    bmw_VehicleElectricalControl.SetCommonParms(bbf);
                    bmw_VehicleElectricalControl.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_VehicleElectricalControl, 0, 1);
                }
                else if (testItemName == MainForm.strBmwSuperimposedAcVoltageName)//item name 
                {
                    bmw_SuperimposedAcVoltage = new BmwSuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    bmw_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    bmw_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    bmw_SuperimposedAcVoltage.SetCommonParms(bbf);
                    bmw_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_SuperimposedAcVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strBmwPinOpenCircuitName)//item name 
                {
                    bmw_PinOpenCircuit = new BmwPinOpenCircuitTest(testLevel, mf, m_tv);
                    bmw_PinOpenCircuit.SetMainForm(mf, m_tv);
                    bmw_PinOpenCircuit.Dock = DockStyle.Fill;
                    bmw_PinOpenCircuit.SetCommonParms(bbf);
                    bmw_PinOpenCircuit.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_PinOpenCircuit, 0, 1);
                }
                else if (testItemName == MainForm.strBmwShortTermOpenCircuitName)//item name 
                {
                    bmw_ShortTermOpenCircuit = new BmwShortTermOpenCircuitTest(testLevel, mf, m_tv);
                    bmw_ShortTermOpenCircuit.SetMainForm(mf, m_tv);
                    bmw_ShortTermOpenCircuit.Dock = DockStyle.Fill;
                    bmw_ShortTermOpenCircuit.SetCommonParms(bbf);
                    bmw_ShortTermOpenCircuit.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(bmw_ShortTermOpenCircuit, 0, 1);
                }

            }

            if (testStandardName == MainForm.strJiLiTestStandardName)//standard name 
            {
                JiLiCommonParmsForm bbf = new JiLiCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strJiLiLoadDumpName)//item name 
                {
                    jili_LoadDump = new JiLiLoadDumpTest(testLevel, mf, m_tv);
                    jili_LoadDump.SetMainForm(mf, m_tv);
                    jili_LoadDump.Dock = DockStyle.Fill;
                    jili_LoadDump.SetCommonParms(bbf);
                    jili_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strJiLiLongTermOvervoltageName)//item name 
                {
                    jili_LongTermOvervoltage = new JiLiLongTermOvervoltageTest(testLevel, mf, m_tv);
                    jili_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    jili_LongTermOvervoltage.Dock = DockStyle.Fill;
                    jili_LongTermOvervoltage.SetCommonParms(bbf);
                    jili_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_LongTermOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strJiLiTransientOvervoltageName)//item name 
                {
                    jili_TransientOvervoltage = new JiLiTransientOvervoltageTest(testLevel, mf, m_tv);
                    jili_TransientOvervoltage.SetMainForm(mf, m_tv);
                    jili_TransientOvervoltage.Dock = DockStyle.Fill;
                    jili_TransientOvervoltage.SetCommonParms(bbf);
                    jili_TransientOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_TransientOvervoltage, 0, 1);
                }
                if (testItemName == MainForm.strJiLiJumpStartName)//item name 
                {
                    jili_JumpStart = new JiLiJumpStartTest(testLevel, mf, m_tv);
                    jili_JumpStart.SetMainForm(mf, m_tv);
                    jili_JumpStart.Dock = DockStyle.Fill;
                    jili_JumpStart.SetCommonParms(bbf);
                    jili_JumpStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_JumpStart, 0, 1);
                }

                else if (testItemName == MainForm.strJiliResetBehaviorName)//item name 
                {
                    jili_ResetBehavior = new JiLiResetBehaviorTest(testLevel, mf, m_tv);
                    jili_ResetBehavior.SetMainForm(mf, m_tv);
                    jili_ResetBehavior.Dock = DockStyle.Fill;
                    jili_ResetBehavior.SetCommonParms(bbf);
                    jili_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strJiliSlowDecreAndIncreVoltName)//item name 
                {
                    jili_SlowDecreAndIncreVolt = new JiLiSlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    jili_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    jili_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    jili_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    jili_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strJiliSlowDecreQuickIncreVoltName)//item name 
                {
                    jili_SlowDecreQuickIncreVolt = new JiLiSlowDecreQuickIncreVoltTest(testLevel, mf, m_tv);
                    jili_SlowDecreQuickIncreVolt.SetMainForm(mf, m_tv);
                    jili_SlowDecreQuickIncreVolt.Dock = DockStyle.Fill;
                    jili_SlowDecreQuickIncreVolt.SetCommonParms(bbf);
                    jili_SlowDecreQuickIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_SlowDecreQuickIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strJiliStartPulsesColdStartName)//item name 
                {
                    jili_StartPulsesColdStart = new JiLiStartPulsesColdStartTest(testLevel, mf, m_tv);
                    jili_StartPulsesColdStart.SetMainForm(mf, m_tv);
                    jili_StartPulsesColdStart.Dock = DockStyle.Fill;
                    jili_StartPulsesColdStart.SetCommonParms(bbf);
                    jili_StartPulsesColdStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_StartPulsesColdStart, 0, 1);
                }
                else if (testItemName == MainForm.strJiliTransientUndervoltageName)//item name 
                {
                    jili_TransientUndervoltage = new JiLiTransientUndervoltageTest(testLevel, mf, m_tv);
                    jili_TransientUndervoltage.SetMainForm(mf, m_tv);
                    jili_TransientUndervoltage.Dock = DockStyle.Fill;
                    jili_TransientUndervoltage.SetCommonParms(bbf);
                    jili_TransientUndervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_TransientUndervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strJiliDynamicReversePolarityName)//item name 
                {
                    jili_DynamicReversePolarity = new JiLiDynamicReversePolarityTest(testLevel, mf, m_tv);
                    jili_DynamicReversePolarity.SetMainForm(mf, m_tv);
                    jili_DynamicReversePolarity.Dock = DockStyle.Fill;
                    jili_DynamicReversePolarity.SetCommonParms(bbf);
                    jili_DynamicReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_DynamicReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strJiliStartPulsesHotStartName)//item name 
                {
                    jili_StartPulsesHotStart = new JiLiStartPulsesHotStartTest(testLevel, mf, m_tv);
                    jili_StartPulsesHotStart.SetMainForm(mf, m_tv);
                    jili_StartPulsesHotStart.Dock = DockStyle.Fill;
                    jili_StartPulsesHotStart.SetCommonParms(bbf);
                    jili_StartPulsesHotStart.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_StartPulsesHotStart, 0, 1);
                }
                else if (testItemName == MainForm.strJiliStaticReversePolarityName)//item name 
                {
                    jili_StaticReversePolarity = new JiLiStaticReversePolarityTest(testLevel, mf, m_tv);
                    jili_StaticReversePolarity.SetMainForm(mf, m_tv);
                    jili_StaticReversePolarity.Dock = DockStyle.Fill;
                    jili_StaticReversePolarity.SetCommonParms(bbf);
                    jili_StaticReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_StaticReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strJiliVehicleElectricalControlName)//item name 
                {
                    jili_VehicleElectricalControl = new JiLiVehicleElectricalControlTest(testLevel, mf, m_tv);
                    jili_VehicleElectricalControl.SetMainForm(mf, m_tv);
                    jili_VehicleElectricalControl.Dock = DockStyle.Fill;
                    jili_VehicleElectricalControl.SetCommonParms(bbf);
                    jili_VehicleElectricalControl.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_VehicleElectricalControl, 0, 1);
                }
                else if (testItemName == MainForm.strJiliSuperimposedAcVoltageName)//item name 
                {
                    jili_SuperimposedAcVoltage = new JiLiSuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    jili_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    jili_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    jili_SuperimposedAcVoltage.SetCommonParms(bbf);
                    jili_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_SuperimposedAcVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strJiliPinInterruptionName)//item name 
                {
                    jili_PinInterruption = new JiLiPinInterruptionTest(testLevel, mf, m_tv);
                    jili_PinInterruption.SetMainForm(mf, m_tv);
                    jili_PinInterruption.Dock = DockStyle.Fill;
                    jili_PinInterruption.SetCommonParms(bbf);
                    jili_PinInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_PinInterruption, 0, 1);
                }
                else if (testItemName == MainForm.strJiliShortTermInterruptionName)//item name 
                {
                    jili_ShortTermInterruption = new JiLiShortTermInterruptionTest(testLevel, mf, m_tv);
                    jili_ShortTermInterruption.SetMainForm(mf, m_tv);
                    jili_ShortTermInterruption.Dock = DockStyle.Fill;
                    jili_ShortTermInterruption.SetCommonParms(bbf);
                    jili_ShortTermInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(jili_ShortTermInterruption, 0, 1);
                }

            }

            if (testStandardName == MainForm.strISO16750TestStandardName)//standard name 
            {
                ISO16750CommonParmsForm bbf = new ISO16750CommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strISO16750LoadDumpName)//item name 
                {
                    iso16750_LoadDump = new ISO16750LoadDumpTest(testLevel, mf, m_tv);
                    iso16750_LoadDump.SetMainForm(mf, m_tv);
                    iso16750_LoadDump.Dock = DockStyle.Fill;
                    iso16750_LoadDump.SetCommonParms(bbf);
                    iso16750_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750LongTermOvervoltageName)//item name 
                {
                    iso16750_LongTermOvervoltage = new ISO16750LongTermOvervoltageTest(testLevel, mf, m_tv);
                    iso16750_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    iso16750_LongTermOvervoltage.Dock = DockStyle.Fill;
                    iso16750_LongTermOvervoltage.SetCommonParms(bbf);
                    iso16750_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_LongTermOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750TransientOvervoltageName)//item name 
                {
                    iso16750_TransientOvervoltage = new ISO16750TransientOvervoltageTest(testLevel, mf, m_tv);
                    iso16750_TransientOvervoltage.SetMainForm(mf, m_tv);
                    iso16750_TransientOvervoltage.Dock = DockStyle.Fill;
                    iso16750_TransientOvervoltage.SetCommonParms(bbf);
                    iso16750_TransientOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_TransientOvervoltage, 0, 1);
                }
                if (testItemName == MainForm.strISO16750DirectDcSupplyVoltageName)//item name 
                {
                    iso16750_DirectDcSupplyVoltage = new ISO16750DirectDcSupplyVoltageTest(testLevel, mf, m_tv);
                    iso16750_DirectDcSupplyVoltage.SetMainForm(mf, m_tv);
                    iso16750_DirectDcSupplyVoltage.Dock = DockStyle.Fill;
                    iso16750_DirectDcSupplyVoltage.SetCommonParms(bbf);
                    iso16750_DirectDcSupplyVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_DirectDcSupplyVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750MicroInterruption)//item name 
                {
                    iso16750_MicroInterruption = new ISO16750MicroInterruptionTest(testLevel, mf, m_tv);
                    iso16750_MicroInterruption.SetMainForm(mf, m_tv);
                    iso16750_MicroInterruption.Dock = DockStyle.Fill;
                    iso16750_MicroInterruption.SetCommonParms(bbf);
                    iso16750_MicroInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_MicroInterruption, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750SlowDecreAndIncreVoltName)//item name 
                {
                    iso16750_SlowDecreAndIncreVolt = new ISO16750SlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    iso16750_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    iso16750_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    iso16750_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    iso16750_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750ResetBehaviorName)//item name 
                {
                    iso16750_ResetBehavior = new ISO16750ResetBehaviorTest(testLevel, mf, m_tv);
                    iso16750_ResetBehavior.SetMainForm(mf, m_tv);
                    iso16750_ResetBehavior.Dock = DockStyle.Fill;
                    iso16750_ResetBehavior.SetCommonParms(bbf);
                    iso16750_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750OpenCircuitName)//item name 
                {
                    iso16750_OpenCircuit = new ISO16750OpenCircuitTest(testLevel, mf, m_tv);
                    iso16750_OpenCircuit.SetMainForm(mf, m_tv);
                    iso16750_OpenCircuit.Dock = DockStyle.Fill;
                    iso16750_OpenCircuit.SetCommonParms(bbf);
                    iso16750_OpenCircuit.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_OpenCircuit, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750ShortVoltageDropName)//item name 
                {
                    iso16750_ShortVoltageDrop = new ISO16750ShortVoltageDropTest(testLevel, mf, m_tv);
                    iso16750_ShortVoltageDrop.SetMainForm(mf, m_tv);
                    iso16750_ShortVoltageDrop.Dock = DockStyle.Fill;
                    iso16750_ShortVoltageDrop.SetCommonParms(bbf);
                    iso16750_ShortVoltageDrop.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_ShortVoltageDrop, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750ReversePolarityName)//item name 
                {
                    iso16750_ReversePolarity = new ISO16750ReversePolarityTest(testLevel, mf, m_tv);
                    iso16750_ReversePolarity.SetMainForm(mf, m_tv);
                    iso16750_ReversePolarity.Dock = DockStyle.Fill;
                    iso16750_ReversePolarity.SetCommonParms(bbf);
                    iso16750_ReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_ReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750StartProfileName)//item name 
                {
                    iso16750_StartProfile = new ISO16750StartProfileTest(testLevel, mf, m_tv);
                    iso16750_StartProfile.SetMainForm(mf, m_tv);
                    iso16750_StartProfile.Dock = DockStyle.Fill;
                    iso16750_StartProfile.SetCommonParms(bbf);
                    iso16750_StartProfile.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_StartProfile, 0, 1);
                }
                else if (testItemName == MainForm.strISO16750SuperimposedAcVoltageName)//item name 
                {
                    iso16750_SuperimposedAcVoltage = new ISO16750SuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    iso16750_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    iso16750_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    iso16750_SuperimposedAcVoltage.SetCommonParms(bbf);
                    iso16750_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso16750_SuperimposedAcVoltage, 0, 1);
                }

            }

            if (testStandardName == MainForm.strGB28046TestStandardName)//standard name 
            {
                GB28046CommonParmsForm bbf = new GB28046CommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strGB28046LoadDumpName)//item name 
                {
                    gb28046_LoadDump = new GB28046LoadDumpTest(testLevel, mf, m_tv);
                    gb28046_LoadDump.SetMainForm(mf, m_tv);
                    gb28046_LoadDump.Dock = DockStyle.Fill;
                    gb28046_LoadDump.SetCommonParms(bbf);
                    gb28046_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strGB28046LongTermOvervoltageName)//item name 
                {
                    gb28046_LongTermOvervoltage = new GB28046LongTermOvervoltageTest(testLevel, mf, m_tv);
                    gb28046_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    gb28046_LongTermOvervoltage.Dock = DockStyle.Fill;
                    gb28046_LongTermOvervoltage.SetCommonParms(bbf);
                    gb28046_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_LongTermOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strGB28046PowerSupplyName)//item name 
                {
                    gb28046_PowerSupply = new GB28046PowerSupplyTest(testLevel, mf, m_tv);
                    gb28046_PowerSupply.SetMainForm(mf, m_tv);
                    gb28046_PowerSupply.Dock = DockStyle.Fill;
                    gb28046_PowerSupply.SetCommonParms(bbf);
                    gb28046_PowerSupply.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_PowerSupply, 0, 1);
                }
                if (testItemName == MainForm.strGB28046ResetBehaviorName)//item name 
                {
                    gb28046_ResetBehavior = new GB28046ResetBehaviorTest(testLevel, mf, m_tv);
                    gb28046_ResetBehavior.SetMainForm(mf, m_tv);
                    gb28046_ResetBehavior.Dock = DockStyle.Fill;
                    gb28046_ResetBehavior.SetCommonParms(bbf);
                    gb28046_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strGB28046SlowDecreAndIncreVoltName)//item name 
                {
                    gb28046_SlowDecreAndIncreVolt = new GB28046SlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    gb28046_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    gb28046_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    gb28046_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    gb28046_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strGB28046ShortVoltageDropName)//item name 
                {
                    gb28046_ShortVoltageDrop = new GB28046ShortVoltageDropTest(testLevel, mf, m_tv);
                    gb28046_ShortVoltageDrop.SetMainForm(mf, m_tv);
                    gb28046_ShortVoltageDrop.Dock = DockStyle.Fill;
                    gb28046_ShortVoltageDrop.SetCommonParms(bbf);
                    gb28046_ShortVoltageDrop.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_ShortVoltageDrop, 0, 1);
                }
                else if (testItemName == MainForm.strGB28046StartProfileName)//item name 
                {
                    gb28046_StartProfile = new GB28046StartProfileTest(testLevel, mf, m_tv);
                    gb28046_StartProfile.SetMainForm(mf, m_tv);
                    gb28046_StartProfile.Dock = DockStyle.Fill;
                    gb28046_StartProfile.SetCommonParms(bbf);
                    gb28046_StartProfile.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_StartProfile, 0, 1);
                }
                else if (testItemName == MainForm.strGB28046SuperimposedAcVoltageName)//item name 
                {
                    gb28046_SuperimposedAcVoltage = new GB28046SuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    gb28046_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    gb28046_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    gb28046_SuperimposedAcVoltage.SetCommonParms(bbf);
                    gb28046_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(gb28046_SuperimposedAcVoltage, 0, 1);
                }

            }

            if (testStandardName == MainForm.strISO21780TestStandardName)//standard name 
            {
                ISO21780CommonParmsForm bbf = new ISO21780CommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strISO21780LoadDumpName)//item name 
                {
                    iso21780_LoadDump = new ISO21780LoadDumpTest(testLevel, mf, m_tv);
                    iso21780_LoadDump.SetMainForm(mf, m_tv);
                    iso21780_LoadDump.Dock = DockStyle.Fill;
                    iso21780_LoadDump.SetCommonParms(bbf);
                    iso21780_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780LongTermOvervoltageName)//item name 
                {
                    iso21780_LongTermOvervoltage = new ISO21780LongTermOvervoltageTest(testLevel, mf, m_tv);
                    iso21780_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    iso21780_LongTermOvervoltage.Dock = DockStyle.Fill;
                    iso21780_LongTermOvervoltage.SetCommonParms(bbf);
                    iso21780_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_LongTermOvervoltage, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780ShortTimeOvervoltageName)//item name 
                {
                    iso21780_ShortTimeOvervoltage = new ISO21780ShortTimeOvervoltageTest(testLevel, mf, m_tv);
                    iso21780_ShortTimeOvervoltage.SetMainForm(mf, m_tv);
                    iso21780_ShortTimeOvervoltage.Dock = DockStyle.Fill;
                    iso21780_ShortTimeOvervoltage.SetCommonParms(bbf);
                    iso21780_ShortTimeOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_ShortTimeOvervoltage, 0, 1);
                }
                if (testItemName == MainForm.strISO21780NominalVoltageRangeName)//item name 
                {
                    iso21780_NominalVoltageRange = new ISO21780NominalVoltageRangeTest(testLevel, mf, m_tv);
                    iso21780_NominalVoltageRange.SetMainForm(mf, m_tv);
                    iso21780_NominalVoltageRange.Dock = DockStyle.Fill;
                    iso21780_NominalVoltageRange.SetCommonParms(bbf);
                    iso21780_NominalVoltageRange.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_NominalVoltageRange, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780MicroInterruption)//item name 
                {
                    iso21780_MicroInterruption = new ISO21780MicroInterruptionTest(testLevel, mf, m_tv);
                    iso21780_MicroInterruption.SetMainForm(mf, m_tv);
                    iso21780_MicroInterruption.Dock = DockStyle.Fill;
                    iso21780_MicroInterruption.SetCommonParms(bbf);
                    iso21780_MicroInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_MicroInterruption, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780SlowDecreAndIncreVoltName)//item name 
                {
                    iso21780_SlowDecreAndIncreVolt = new ISO21780SlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    iso21780_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    iso21780_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    iso21780_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    iso21780_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780ResetBehaviorName)//item name 
                {
                    iso21780_ResetBehavior = new ISO21780ResetBehaviorTest(testLevel, mf, m_tv);
                    iso21780_ResetBehavior.SetMainForm(mf, m_tv);
                    iso21780_ResetBehavior.Dock = DockStyle.Fill;
                    iso21780_ResetBehavior.SetCommonParms(bbf);
                    iso21780_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780TransitoryVoltageRangeName)//item name 
                {
                    iso21780_TransitoryVoltageRange = new ISO21780TransitoryVoltageRangeTest(testLevel, mf, m_tv);
                    iso21780_TransitoryVoltageRange.SetMainForm(mf, m_tv);
                    iso21780_TransitoryVoltageRange.Dock = DockStyle.Fill;
                    iso21780_TransitoryVoltageRange.SetCommonParms(bbf);
                    iso21780_TransitoryVoltageRange.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_TransitoryVoltageRange, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780OverVoltageWithConsumerName)//item name 
                {
                    iso21780_OverVoltageWithConsumer = new ISO21780OverVoltageWithConsumer(testLevel, mf, m_tv);
                    iso21780_OverVoltageWithConsumer.SetMainForm(mf, m_tv);
                    iso21780_OverVoltageWithConsumer.Dock = DockStyle.Fill;
                    iso21780_OverVoltageWithConsumer.SetCommonParms(bbf);
                    iso21780_OverVoltageWithConsumer.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_OverVoltageWithConsumer, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780StartProfileName)//item name 
                {
                    iso21780_StartProfile = new ISO21780StartProfileTest(testLevel, mf, m_tv);
                    iso21780_StartProfile.SetMainForm(mf, m_tv);
                    iso21780_StartProfile.Dock = DockStyle.Fill;
                    iso21780_StartProfile.SetCommonParms(bbf);
                    iso21780_StartProfile.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_StartProfile, 0, 1);
                }
                else if (testItemName == MainForm.strISO21780SuperimposedAcVoltageName)//item name 
                {
                    iso21780_SuperimposedAcVoltage = new ISO21780SuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    iso21780_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    iso21780_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    iso21780_SuperimposedAcVoltage.SetCommonParms(bbf);
                    iso21780_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(iso21780_SuperimposedAcVoltage, 0, 1);
                }

            }

            if (testStandardName == MainForm.strFordTestStandardName)//standard name 
            {
                FordCommonParmsForm bbf = new FordCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strFordCI210ContinuousPowerLineDisturbancesName)//item name 
                {
                    ford_CI210ContinuousPowerLineDisturbances = new FordCI210ContinuousPowerLineDisturbancesTest(testLevel, mf, m_tv);
                    ford_CI210ContinuousPowerLineDisturbances.SetMainForm(mf, m_tv);
                    ford_CI210ContinuousPowerLineDisturbances.Dock = DockStyle.Fill;
                    ford_CI210ContinuousPowerLineDisturbances.SetCommonParms(bbf);
                    ford_CI210ContinuousPowerLineDisturbances.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI210ContinuousPowerLineDisturbances, 0, 1);
                }
                else if (testItemName == MainForm.strFordCI220TransientDisturbancesName)//item name 
                {
                    ford_CI220TransientDisturbances = new FordCI220TransientDisturbancesTest(testLevel, mf, m_tv);
                    ford_CI220TransientDisturbances.SetMainForm(mf, m_tv);
                    ford_CI220TransientDisturbances.Dock = DockStyle.Fill;
                    ford_CI220TransientDisturbances.SetCommonParms(bbf);
                    ford_CI220TransientDisturbances.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI220TransientDisturbances, 0, 1);
                }
                else if (testItemName == MainForm.strFordM1CI220TransientDisturbancesName)//item name 
                {
                    ford_M1CI220TransientDisturbances = new FordM1CI220TransientDisturbancesTest(testLevel, mf, m_tv);
                    ford_M1CI220TransientDisturbances.SetMainForm(mf, m_tv);
                    ford_M1CI220TransientDisturbances.Dock = DockStyle.Fill;
                    ford_M1CI220TransientDisturbances.SetCommonParms(bbf);
                    ford_M1CI220TransientDisturbances.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_M1CI220TransientDisturbances, 0, 1);
                }
                else if (testItemName == MainForm.strIFordCI222LoadDumpName)//item name 
                {
                    ford_CI222LoadDump = new FordCI222LoadDumpTest(testLevel, mf, m_tv);
                    ford_CI222LoadDump.SetMainForm(mf, m_tv);
                    ford_CI222LoadDump.Dock = DockStyle.Fill;
                    ford_CI222LoadDump.SetCommonParms(bbf);
                    ford_CI222LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI222LoadDump, 0, 1);
                }
                if (testItemName == MainForm.strFordCI230PowerCyclingName)//item name 
                {
                    ford_CI230PowerCycling = new FordCI230PowerCyclingTest(testLevel, mf, m_tv);
                    ford_CI230PowerCycling.SetMainForm(mf, m_tv);
                    ford_CI230PowerCycling.Dock = DockStyle.Fill;
                    ford_CI230PowerCycling.SetCommonParms(bbf);
                    ford_CI230PowerCycling.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI230PowerCycling, 0, 1);
                }
                else if (testItemName == MainForm.strFordCI250GroundVoltageImmunityName)//item name 
                {
                    ford_CI250GroundVoltageImmunity = new FordCI250GroundVoltageImmunityTest(testLevel, mf, m_tv);
                    ford_CI250GroundVoltageImmunity.SetMainForm(mf, m_tv);
                    ford_CI250GroundVoltageImmunity.Dock = DockStyle.Fill;
                    ford_CI250GroundVoltageImmunity.SetCommonParms(bbf);
                    ford_CI250GroundVoltageImmunity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI250GroundVoltageImmunity, 0, 1);
                }
                else if (testItemName == MainForm.strFordCI260VoltageDropoutImmunityName)//item name 
                {
                    ford_CI260VoltageDropoutImmunity = new FordCI260VoltageDropoutImmunityTest(testLevel,testLevelSeverity, mf, m_tv);
                    ford_CI260VoltageDropoutImmunity.SetMainForm(mf, m_tv);
                    ford_CI260VoltageDropoutImmunity.Dock = DockStyle.Fill;
                    ford_CI260VoltageDropoutImmunity.SetCommonParms(bbf);
                    ford_CI260VoltageDropoutImmunity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI260VoltageDropoutImmunity, 0, 1);
                }
                else if (testItemName == MainForm.strFordV3CI260VoltageDropoutImmunityName)//item name 
                {
                    ford_V3CI260VoltageDropoutImmunity = new FordV3CI260VoltageDropoutImmunityTest(testLevel,  mf, m_tv);
                    ford_V3CI260VoltageDropoutImmunity.SetMainForm(mf, m_tv);
                    ford_V3CI260VoltageDropoutImmunity.Dock = DockStyle.Fill;
                    ford_V3CI260VoltageDropoutImmunity.SetCommonParms(bbf);
                    ford_V3CI260VoltageDropoutImmunity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_V3CI260VoltageDropoutImmunity, 0, 1);
                }
                else if (testItemName == MainForm.strFordV5CI260VoltageDropoutImmunityName)//item name 
                {
                    ford_V5CI260VoltageDropoutImmunity = new FordV5CI260VoltageDropoutImmunityTest(testLevel, testLevelSeverity, mf, m_tv);
                    ford_V5CI260VoltageDropoutImmunity.SetMainForm(mf, m_tv);
                    ford_V5CI260VoltageDropoutImmunity.Dock = DockStyle.Fill;
                    ford_V5CI260VoltageDropoutImmunity.SetCommonParms(bbf);
                    ford_V5CI260VoltageDropoutImmunity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_V5CI260VoltageDropoutImmunity, 0, 1);
                }

            }

            if (testStandardName == MainForm.strRenaultTestStandardName)//standard name 
            {
                RenaultCommonParmsForm bbf = new RenaultCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strRenaultTE02SlowDecreAndIncreVoltName)//item name 
                {
                    renault_TE02SlowDecreAndIncreVolt = new RenaultTE02SlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    renault_TE02SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    renault_TE02SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    renault_TE02SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    renault_TE02SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_TE02SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strRenaultTE03ResetBehaviorName)//item name 
                {
                    renault_TE03ResetBehavior = new RenaultTE03ResetBehaviorTest(testLevel, mf, m_tv);
                    renault_TE03ResetBehavior.SetMainForm(mf, m_tv);
                    renault_TE03ResetBehavior.Dock = DockStyle.Fill;
                    renault_TE03ResetBehavior.SetCommonParms(bbf);
                    renault_TE03ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_TE03ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strRenaultTE04NonUsualVoltageName)//item name 
                {
                    renault_TE04NonUsualVoltage = new RenaultTE04NonUsualVoltageTest(testLevel, mf, m_tv);
                    renault_TE04NonUsualVoltage.SetMainForm(mf, m_tv);
                    renault_TE04NonUsualVoltage.Dock = DockStyle.Fill;
                    renault_TE04NonUsualVoltage.SetCommonParms(bbf);
                    renault_TE04NonUsualVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_TE04NonUsualVoltage, 0, 1);
                }
                if (testItemName == MainForm.strRenaultIC03Pulse5b5cName)//item name 
                {
                    renault_IC03Pulse5b5c = new RenaultIC03Pulse5b5cTest(testLevel, mf, m_tv);
                    renault_IC03Pulse5b5c.SetMainForm(mf, m_tv);
                    renault_IC03Pulse5b5c.Dock = DockStyle.Fill;
                    renault_IC03Pulse5b5c.SetCommonParms(bbf);
                    renault_IC03Pulse5b5c.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_IC03Pulse5b5c, 0, 1);
                }
                else if (testItemName == MainForm.strRenaultIC04MicroInterruptionName)//item name 
                {
                    renault_IC04MicroInterruption = new RenaultIC04MicroInterruptionTest(testLevel, mf, m_tv);
                    renault_IC04MicroInterruption.SetMainForm(mf, m_tv);
                    renault_IC04MicroInterruption.Dock = DockStyle.Fill;
                    renault_IC04MicroInterruption.SetCommonParms(bbf);
                    renault_IC04MicroInterruption.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_IC04MicroInterruption, 0, 1);
                }
                else if (testItemName == MainForm.strRenaultIC05StartProfileName)//item name 
                {
                    renault_IC05StartProfile = new RenaultIC05StartProfileTest(testLevel,  mf, m_tv);
                    renault_IC05StartProfile.SetMainForm(mf, m_tv);
                    renault_IC05StartProfile.Dock = DockStyle.Fill;
                    renault_IC05StartProfile.SetCommonParms(bbf);
                    renault_IC05StartProfile.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_IC05StartProfile, 0, 1);
                }
                else if (testItemName == MainForm.strRenaultIC06SuperimposedAcVoltageName)//item name 
                {
                    renault_IC06SuperimposedAcVoltage = new RenaultIC06SuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    renault_IC06SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    renault_IC06SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    renault_IC06SuperimposedAcVoltage.SetCommonParms(bbf);
                    renault_IC06SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(renault_IC06SuperimposedAcVoltage, 0, 1);
                }

            }

            if (testStandardName == MainForm.strChangAnTestStandardName)//standard name 
            {
                ChangAnCommonParmsForm bbf = new ChangAnCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strChangAnDCPowerSupplyName)//item name 
                {
                    changAn_DCPowerSupply = new ChangAnDCPowerSupplyTest(testLevel,testLevelSeverity, mf, m_tv);
                    changAn_DCPowerSupply.SetMainForm(mf, m_tv);
                    changAn_DCPowerSupply.Dock = DockStyle.Fill;
                    changAn_DCPowerSupply.SetCommonParms(bbf);
                    changAn_DCPowerSupply.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_DCPowerSupply, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnOverVoltageName)//item name 
                {
                    changAn_OverVoltage = new ChangAnOverVoltageTest(testLevel, mf, m_tv);
                    changAn_OverVoltage.SetMainForm(mf, m_tv);
                    changAn_OverVoltage.Dock = DockStyle.Fill;
                    changAn_OverVoltage.SetCommonParms(bbf);
                    changAn_OverVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_OverVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse10aName)//item name 
                {
                    changAn_Pulse10a = new ChangAnPulse10aTest(testLevel, mf, m_tv);
                    changAn_Pulse10a.SetMainForm(mf, m_tv);
                    changAn_Pulse10a.Dock = DockStyle.Fill;
                    changAn_Pulse10a.SetCommonParms(bbf);
                    changAn_Pulse10a.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse10a, 0, 1);
                }
                if (testItemName == MainForm.strChangAnPulse10bName)//item name 
                {
                    changAn_Pulse10b = new ChangAnPulse10bTest(testLevel, mf, m_tv);
                    changAn_Pulse10b.SetMainForm(mf, m_tv);
                    changAn_Pulse10b.Dock = DockStyle.Fill;
                    changAn_Pulse10b.SetCommonParms(bbf);
                    changAn_Pulse10b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse10b, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse10cName)//item name 
                {
                    changAn_Pulse10c = new ChangAnPulse10cTest(testLevel, mf, m_tv);
                    changAn_Pulse10c.SetMainForm(mf, m_tv);
                    changAn_Pulse10c.Dock = DockStyle.Fill;
                    changAn_Pulse10c.SetCommonParms(bbf);
                    changAn_Pulse10c.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse10c, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse4a4dName)//item name 
                {
                    changAn_Pulse4a4d = new ChangAnPUlse4a4dTest(testLevel, mf, m_tv);
                    changAn_Pulse4a4d.SetMainForm(mf, m_tv);
                    changAn_Pulse4a4d.Dock = DockStyle.Fill;
                    changAn_Pulse4a4d.SetCommonParms(bbf);
                    changAn_Pulse4a4d.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse4a4d, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse4eName)//item name 
                {
                    changAn_Pulse4e = new ChangAnPulse4eTest(testLevel, mf, m_tv);
                    changAn_Pulse4e.SetMainForm(mf, m_tv);
                    changAn_Pulse4e.Dock = DockStyle.Fill;
                    changAn_Pulse4e.SetCommonParms(bbf);
                    changAn_Pulse4e.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse4e, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse4f4kName)//item name 
                {
                    changAn_Pulse4f4k = new ChangAnPulse4f4kTest(testLevel, mf, m_tv);
                    changAn_Pulse4f4k.SetMainForm(mf, m_tv);
                    changAn_Pulse4f4k.Dock = DockStyle.Fill;
                    changAn_Pulse4f4k.SetCommonParms(bbf);
                    changAn_Pulse4f4k.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse4f4k, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse7aName)//item name 
                {
                    changAn_Pulse7a = new ChangAnPulse7aTest(testLevel, mf, m_tv);
                    changAn_Pulse7a.SetMainForm(mf, m_tv);
                    changAn_Pulse7a.Dock = DockStyle.Fill;
                    changAn_Pulse7a.SetCommonParms(bbf);
                    changAn_Pulse7a.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse7a, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse7bName)//item name 
                {
                    changAn_Pulse7b = new ChangAnPulse7bTest(testLevel, mf, m_tv);
                    changAn_Pulse7b.SetMainForm(mf, m_tv);
                    changAn_Pulse7b.Dock = DockStyle.Fill;
                    changAn_Pulse7b.SetCommonParms(bbf);
                    changAn_Pulse7b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse7b, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse7cName)//item name 
                {
                    changAn_Pulse7c = new ChangAnPulse7CTest(testLevel, mf, m_tv);
                    changAn_Pulse7c.SetMainForm(mf, m_tv);
                    changAn_Pulse7c.Dock = DockStyle.Fill;
                    changAn_Pulse7c.SetCommonParms(bbf);
                    changAn_Pulse7c.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse7c, 0, 1);
                }
                if (testItemName == MainForm.strChangAnPulse7dName)//item name 
                {
                    changAn_Pulse7d = new ChangAnPulse7dTest(testLevel, mf, m_tv);
                    changAn_Pulse7d.SetMainForm(mf, m_tv);
                    changAn_Pulse7d.Dock = DockStyle.Fill;
                    changAn_Pulse7d.SetCommonParms(bbf);
                    changAn_Pulse7d.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse7d, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse7eName)//item name 
                {
                    changAn_Pulse7e = new ChangAnPulse7eTest(testLevel, mf, m_tv);
                    changAn_Pulse7e.SetMainForm(mf, m_tv);
                    changAn_Pulse7e.Dock = DockStyle.Fill;
                    changAn_Pulse7e.SetCommonParms(bbf);
                    changAn_Pulse7e.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse7e, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse8aName)//item name 
                {
                    changAn_Pulse8a = new ChangAnPulse8aTest(testLevel, mf, m_tv);
                    changAn_Pulse8a.SetMainForm(mf, m_tv);
                    changAn_Pulse8a.Dock = DockStyle.Fill;
                    changAn_Pulse8a.SetCommonParms(bbf);
                    changAn_Pulse8a.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse8a, 0, 1);
                }
                if (testItemName == MainForm.strChangAnPulse8bName)//item name 
                {
                    changAn_Pulse8b = new ChangAnPulse8bTest(testLevel, mf, m_tv);
                    changAn_Pulse8b.SetMainForm(mf, m_tv);
                    changAn_Pulse8b.Dock = DockStyle.Fill;
                    changAn_Pulse8b.SetCommonParms(bbf);
                    changAn_Pulse8b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse8b, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse8cName)//item name 
                {
                    changAn_Pulse8c = new ChangAnPulse8cTest(testLevel, mf, m_tv);
                    changAn_Pulse8c.SetMainForm(mf, m_tv);
                    changAn_Pulse8c.Dock = DockStyle.Fill;
                    changAn_Pulse8c.SetCommonParms(bbf);
                    changAn_Pulse8c.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse8c, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse8dName)//item name 
                {
                    changAn_Pulse8d = new ChangAnPulse8dTest(testLevel, mf, m_tv);
                    changAn_Pulse8d.SetMainForm(mf, m_tv);
                    changAn_Pulse8d.Dock = DockStyle.Fill;
                    changAn_Pulse8d.SetCommonParms(bbf);
                    changAn_Pulse8d.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse8d, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse8eName)//item name 
                {
                    changAn_Pulse8e = new ChangAnPulse8eTest(testLevel, mf, m_tv);
                    changAn_Pulse8e.SetMainForm(mf, m_tv);
                    changAn_Pulse8e.Dock = DockStyle.Fill;
                    changAn_Pulse8e.SetCommonParms(bbf);
                    changAn_Pulse8e.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse8e, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse9aName)//item name 
                {
                    changAn_Pulse9a = new ChangAnPulse9aTest(testLevel, mf, m_tv);
                    changAn_Pulse9a.SetMainForm(mf, m_tv);
                    changAn_Pulse9a.Dock = DockStyle.Fill;
                    changAn_Pulse9a.SetCommonParms(bbf);
                    changAn_Pulse9a.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse9a, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse9bName)//item name 
                {
                    changAn_Pulse9b = new ChangAnPulse9bTest(testLevel, mf, m_tv);
                    changAn_Pulse9b.SetMainForm(mf, m_tv);
                    changAn_Pulse9b.Dock = DockStyle.Fill;
                    changAn_Pulse9b.SetCommonParms(bbf);
                    changAn_Pulse9b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse9b, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse9cName)//item name 
                {
                    changAn_Pulse9c = new ChangAnPulse9cTest(testLevel, mf, m_tv);
                    changAn_Pulse9c.SetMainForm(mf, m_tv);
                    changAn_Pulse9c.Dock = DockStyle.Fill;
                    changAn_Pulse9c.SetCommonParms(bbf);
                    changAn_Pulse9c.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_Pulse9c, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnReverseVoltageName)//item name 
                {
                    changAn_ReverseVoltage = new ChangAnReverseVoltageTest(testLevel, mf, m_tv);
                    changAn_ReverseVoltage.SetMainForm(mf, m_tv);
                    changAn_ReverseVoltage.Dock = DockStyle.Fill;
                    changAn_ReverseVoltage.SetCommonParms(bbf);
                    changAn_ReverseVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changAn_ReverseVoltage, 0, 1);
                }
                else if (testItemName == MainForm.strChangAnPulse10dName)//item name 
                {
                    ford_CI250GroundVoltageImmunity = new FordCI250GroundVoltageImmunityTest(testLevel, mf, m_tv);
                    ford_CI250GroundVoltageImmunity.SetMainForm(mf, m_tv);
                    ford_CI250GroundVoltageImmunity.Dock = DockStyle.Fill;
                    //ford_CI250GroundVoltageImmunity.SetCommonParms(bbf);
                    ford_CI250GroundVoltageImmunity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(ford_CI250GroundVoltageImmunity, 0, 1);
                }

            }

            if (testStandardName == MainForm.strChangChengTestStandardName)//standard name 
            {
                ChangChengCommonParmsForm bbf = new ChangChengCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strChangChengDynamicReversePolarityName)//item name 
                {
                    changCheng_DynamicReversePolarity = new ChangChengDynamicReversePolarityTest(testLevel, mf, m_tv);
                    changCheng_DynamicReversePolarity.SetMainForm(mf, m_tv);
                    changCheng_DynamicReversePolarity.Dock = DockStyle.Fill;
                    changCheng_DynamicReversePolarity.SetCommonParms(bbf);
                    changCheng_DynamicReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_DynamicReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengLoadDumpName)//item name 
                {
                    changCheng_LoadDump = new ChangChengLoadDumpTest(testLevel, mf, m_tv);
                    changCheng_LoadDump.SetMainForm(mf, m_tv);
                    changCheng_LoadDump.Dock = DockStyle.Fill;
                    changCheng_LoadDump.SetCommonParms(bbf);
                    changCheng_LoadDump.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_LoadDump, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengLongTermOvervoltageName)//item name 
                {
                    changCheng_LongTermOvervoltage = new ChangChengLongTermOvervoltageTest(testLevel, mf, m_tv);
                    changCheng_LongTermOvervoltage.SetMainForm(mf, m_tv);
                    changCheng_LongTermOvervoltage.Dock = DockStyle.Fill;
                    changCheng_LongTermOvervoltage.SetCommonParms(bbf);
                    changCheng_LongTermOvervoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_LongTermOvervoltage, 0, 1);
                }
                if (testItemName == MainForm.strChangChengResetBehaviorName)//item name 
                {
                    changCheng_ResetBehavior = new ChangChengResetBehaviorTest(testLevel, mf, m_tv);
                    changCheng_ResetBehavior.SetMainForm(mf, m_tv);
                    changCheng_ResetBehavior.Dock = DockStyle.Fill;
                    changCheng_ResetBehavior.SetCommonParms(bbf);
                    changCheng_ResetBehavior.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_ResetBehavior, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengShortVoltageDropName)//item name 
                {
                    changCheng_ShortVoltageDrop = new ChangChengShortVoltageDropTest(testLevel, mf, m_tv);
                    changCheng_ShortVoltageDrop.SetMainForm(mf, m_tv);
                    changCheng_ShortVoltageDrop.Dock = DockStyle.Fill;
                    changCheng_ShortVoltageDrop.SetCommonParms(bbf);
                    changCheng_ShortVoltageDrop.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_ShortVoltageDrop, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengSlowDecreAndIncreVoltName)//item name 
                {
                    changCheng_SlowDecreAndIncreVolt = new ChangChengSlowDecreAndIncreVoltTest(testLevel, mf, m_tv);
                    changCheng_SlowDecreAndIncreVolt.SetMainForm(mf, m_tv);
                    changCheng_SlowDecreAndIncreVolt.Dock = DockStyle.Fill;
                    changCheng_SlowDecreAndIncreVolt.SetCommonParms(bbf);
                    changCheng_SlowDecreAndIncreVolt.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_SlowDecreAndIncreVolt, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengStartProfileName)//item name 
                {
                    changCheng_StartProfile = new ChangChengStartProfileTest(testLevel, mf, m_tv);
                    changCheng_StartProfile.SetMainForm(mf, m_tv);
                    changCheng_StartProfile.Dock = DockStyle.Fill;
                    changCheng_StartProfile.SetCommonParms(bbf);
                    changCheng_StartProfile.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_StartProfile, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengStaticReversePolarityName)//item name 
                {
                    changCheng_StaticReversePolarity = new ChangChengStaticReversePolarityTest(testLevel, mf, m_tv);
                    changCheng_StaticReversePolarity.SetMainForm(mf, m_tv);
                    changCheng_StaticReversePolarity.Dock = DockStyle.Fill;
                    changCheng_StaticReversePolarity.SetCommonParms(bbf);
                    changCheng_StaticReversePolarity.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_StaticReversePolarity, 0, 1);
                }
                else if (testItemName == MainForm.strChangChengSuperimposedAcVoltageName)//item name 
                {
                    changCheng_SuperimposedAcVoltage = new ChangChengSuperimposedAcVoltageTest(testLevel, mf, m_tv);
                    changCheng_SuperimposedAcVoltage.SetMainForm(mf, m_tv);
                    changCheng_SuperimposedAcVoltage.Dock = DockStyle.Fill;
                    changCheng_SuperimposedAcVoltage.SetCommonParms(bbf);
                    changCheng_SuperimposedAcVoltage.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(changCheng_SuperimposedAcVoltage, 0, 1);
                }

            }

            if (testStandardName == MainForm.strPsaTestStandardName)//standard name 
            {
                PsaCommonParmsForm bbf = new PsaCommonParmsForm(m_mf);
                bbf.LoadBenz();
                bbf.Dock = DockStyle.Fill;
                bbf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                bbf.TopMost = false;
                tableLayoutPanel1.Controls.Add(bbf, 0, 0);
                bbf.Show();
                tableLayoutPanel1.RowStyles[0].Height = bbf.Height - 30;
                if (testItemName == MainForm.strPsaEQIC01Name)//item name 
                {
                    psa_EQIC01 = new PsaEQIC01Test(testLevel, mf, m_tv);
                    psa_EQIC01.SetMainForm(mf, m_tv);
                    psa_EQIC01.Dock = DockStyle.Fill;
                    psa_EQIC01.SetCommonParms(bbf);
                    psa_EQIC01.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC01, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC02Pulse2aName)//item name 
                {
                    psa_EQIC02Pulse2a = new PsaEQIC02Pulse2aTest(testLevel, mf, m_tv);
                    psa_EQIC02Pulse2a.SetMainForm(mf, m_tv);
                    psa_EQIC02Pulse2a.Dock = DockStyle.Fill;
                    psa_EQIC02Pulse2a.SetCommonParms(bbf);
                    psa_EQIC02Pulse2a.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC02Pulse2a, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC02Pulse3a3bName)//item name 
                {
                    psa_EQIC02Pulse3a3b = new PsaEQIC02Pulse3a3bTest(testLevel, mf, m_tv);
                    psa_EQIC02Pulse3a3b.SetMainForm(mf, m_tv);
                    psa_EQIC02Pulse3a3b.Dock = DockStyle.Fill;
                    psa_EQIC02Pulse3a3b.SetCommonParms(bbf);
                    psa_EQIC02Pulse3a3b.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC02Pulse3a3b, 0, 1);
                }
                if (testItemName == MainForm.strPsaEQIC02Name)//item name 
                {
                    psa_EQIC02 = new PsaEQIC02Test(testLevel, mf, m_tv);
                    psa_EQIC02.SetMainForm(mf, m_tv);
                    psa_EQIC02.Dock = DockStyle.Fill;
                    psa_EQIC02.SetCommonParms(bbf);
                    psa_EQIC02.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC02, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC03Name)//item name 
                {
                    psa_EQIC03 = new PsaEQIC03Test(testLevel, mf, m_tv);
                    psa_EQIC03.SetMainForm(mf, m_tv);
                    psa_EQIC03.Dock = DockStyle.Fill;
                    psa_EQIC03.SetCommonParms(bbf);
                    psa_EQIC03.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC03, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC04Name)//item name 
                {
                    psa_EQIC04 = new PsaEQIC04Test(testLevel, mf, m_tv);
                    psa_EQIC04.SetMainForm(mf, m_tv);
                    psa_EQIC04.Dock = DockStyle.Fill;
                    psa_EQIC04.SetCommonParms(bbf);
                    psa_EQIC04.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC04, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC05Name)//item name 
                {
                    psa_EQIC05 = new PsaEQIC05Test(testLevel, mf, m_tv);
                    psa_EQIC05.SetMainForm(mf, m_tv);
                    psa_EQIC05.Dock = DockStyle.Fill;
                    psa_EQIC05.SetCommonParms(bbf);
                    psa_EQIC05.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC05, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC06Name)//item name 
                {
                    psa_EQIC06 = new PsaEQIC06Test(testLevel, mf, m_tv);
                    psa_EQIC06.SetMainForm(mf, m_tv);
                    psa_EQIC06.Dock = DockStyle.Fill;
                    psa_EQIC06.SetCommonParms(bbf);
                    psa_EQIC06.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC06, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC10Name)//item name 
                {
                    psa_EQIC10 = new PsaEQIC10Test(testLevel, mf, m_tv);
                    psa_EQIC10.SetMainForm(mf, m_tv);
                    psa_EQIC10.Dock = DockStyle.Fill;
                    psa_EQIC10.SetCommonParms(bbf);
                    psa_EQIC10.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC10, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC12_1Name)//item name 
                {
                    psa_EQIC12_1 = new PsaEQIC12_1Test(testLevel, mf, m_tv);
                    psa_EQIC12_1.SetMainForm(mf, m_tv);
                    psa_EQIC12_1.Dock = DockStyle.Fill;
                    psa_EQIC12_1.SetCommonParms(bbf);
                    psa_EQIC12_1.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC12_1, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQIC12_2Name)//item name 
                {
                    psa_EQIC12_2 = new PsaEQIC12_2Test(testLevel, mf, m_tv);
                    psa_EQIC12_2.SetMainForm(mf, m_tv);
                    psa_EQIC12_2.Dock = DockStyle.Fill;
                    psa_EQIC12_2.SetCommonParms(bbf);
                    psa_EQIC12_2.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC12_2, 0, 1);
                }
                if (testItemName == MainForm.strPsaEQIC13Name)//item name 
                {
                    psa_EQIC13 = new PsaEQIC13Test(testLevel, mf, m_tv);
                    psa_EQIC13.SetMainForm(mf, m_tv);
                    psa_EQIC13.Dock = DockStyle.Fill;
                    psa_EQIC13.SetCommonParms(bbf);
                    psa_EQIC13.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQIC13, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE01TmaxEFName)//item name 
                {
                    psa_EQTE01TmaxEF = new PsaEQTE01TmaxEFTest(testLevel, mf, m_tv);
                    psa_EQTE01TmaxEF.SetMainForm(mf, m_tv);
                    psa_EQTE01TmaxEF.Dock = DockStyle.Fill;
                    psa_EQTE01TmaxEF.SetCommonParms(bbf);
                    psa_EQTE01TmaxEF.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE01TmaxEF, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE01TminEFName)//item name 
                {
                    psa_EQTE01TminEF = new PsaEQTE01TminEFTest(testLevel, mf, m_tv);
                    psa_EQTE01TminEF.SetMainForm(mf, m_tv);
                    psa_EQTE01TminEF.Dock = DockStyle.Fill;
                    psa_EQTE01TminEF.SetCommonParms(bbf);
                    psa_EQTE01TminEF.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE01TminEF, 0, 1);
                }
                if (testItemName == MainForm.strPsaEQTE02Name)//item name 
                {
                    psa_EQTE02 = new PsaEQTE02Test(testLevel, mf, m_tv);
                    psa_EQTE02.SetMainForm(mf, m_tv);
                    psa_EQTE02.Dock = DockStyle.Fill;
                    psa_EQTE02.SetCommonParms(bbf);
                    psa_EQTE02.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE02, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE03Name)//item name 
                {
                    psa_EQTE03 = new PsaEQTE03Test(testLevel, mf, m_tv);
                    psa_EQTE03.SetMainForm(mf, m_tv);
                    psa_EQTE03.Dock = DockStyle.Fill;
                    psa_EQTE03.SetCommonParms(bbf);
                    psa_EQTE03.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE03, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE04Name)//item name 
                {
                    psa_EQTE04 = new PsaEQTE04Test(testLevel, mf, m_tv);
                    psa_EQTE04.SetMainForm(mf, m_tv);
                    psa_EQTE04.Dock = DockStyle.Fill;
                    psa_EQTE04.SetCommonParms(bbf);
                    psa_EQTE04.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE04, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE05Name)//item name 
                {
                    psa_EQTE05 = new PsaEQTE05Test(testLevel, mf, m_tv);
                    psa_EQTE05.SetMainForm(mf, m_tv);
                    psa_EQTE05.Dock = DockStyle.Fill;
                    psa_EQTE05.SetCommonParms(bbf);
                    psa_EQTE05.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE05, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE06Name)//item name 
                {
                    psa_EQTE06 = new PsaEQTE06Test(testLevel, mf, m_tv);
                    psa_EQTE06.SetMainForm(mf, m_tv);
                    psa_EQTE06.Dock = DockStyle.Fill;
                    psa_EQTE06.SetCommonParms(bbf);
                    psa_EQTE06.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE06, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE07Name)//item name 
                {
                    psa_EQTE07 = new PsaEQTE07Test(testLevel, mf, m_tv);
                    psa_EQTE07.SetMainForm(mf, m_tv);
                    psa_EQTE07.Dock = DockStyle.Fill;
                    psa_EQTE07.SetCommonParms(bbf);
                    psa_EQTE07.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE07, 0, 1);
                }
                else if (testItemName == MainForm.strPsaEQTE08Name)//item name 
                {
                    psa_EQTE08 = new PsaEQTE08Test(testLevel, mf, m_tv);
                    psa_EQTE08.SetMainForm(mf, m_tv);
                    psa_EQTE08.Dock = DockStyle.Fill;
                    psa_EQTE08.SetCommonParms(bbf);
                    psa_EQTE08.SetWaveForm(this);
                    tableLayoutPanel1.Controls.Add(psa_EQTE08, 0, 1);
                }

            }
            //else

            if (!m_bStandard)//if not the standard
            {
                btnExport.Enabled = false;
            }
            else
            {
                tbTmplName.Enabled = false;
                if (m_strTestSeverity == "")
                    tbTmplName.Text = m_strTestLevel;//temple name 
                else
                    tbTmplName.Text = m_strTestLevel + "\\" + m_strTestSeverity;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (m_bStandard)
            {
                SaveToStandardDir();
            }
            else
            {
                SaveToUserDir(tbTmplName.Text);
            }
        }

        public string GetWavePictureDir()
        {
            string dir = "";

            if (m_bStandard)
            {
                if (m_strTestSeverity == "")
                {
                    dir = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\"
                               + m_strTestLevel;
                }
                else
                {
                    dir = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\"
                               + m_strTestLevel + "\\" + m_strTestSeverity;
                }

                dir = dir.Replace(MainForm.strStandardTestName, MainForm.strStandardTestName + "_Captured");
            }

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            return dir;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!btnExport.Enabled)
                return;

            SaveToUserDir("");
        }

        private void SaveToUserDir(string tmplName)
        {
        }

        private void SaveToStandardDir()
        {
            string fileName = "";
            if (m_strTestSeverity == "")
            {
                fileName = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\"
                           + m_strTestLevel + m_testSuffix;
            }
            else
            {
                fileName = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\"
                           + m_strTestLevel + "\\" + m_strTestSeverity + m_testSuffix;
            }

            string dir = Path.GetDirectoryName(fileName);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            AddTest(fileName);
        }

        public void CreateXmlFile(string xmlFileName)
        {
            XmlDocument xmldoc = new XmlDocument();
            //    XML          ,<?xml version="1.0" encoding="gb2312"?>
            XmlDeclaration xmldecl;
            xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UNICODE", null);
            xmldoc.AppendChild(xmldecl);
            XmlNode root = xmldoc.CreateElement(m_strRoot);
            xmldoc.AppendChild(root);

            xmldoc.Save(xmlFileName);
        }

        //add test datas from temple name 
        public void AddTest(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddTest(tmplName, false);
            else
                AddTest(tmplName, true);
        }


        public void AddTest(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
            {
                xmlFileName = tmplName;
            }
            else
                xmlFileName = m_userTestDir + "\\" + tmplName + m_testSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);

            string dir = Path.GetDirectoryName(xmlFileName);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            CreateXmlFile(xmlFileName);
            if (tmplName.StartsWith(m_standardTestBaseDir))
            {
                if (m_strTestSeverity == "")
                    tmplName = m_strTestLevel;
                else
                    tmplName = m_strTestLevel + "\\" + m_strTestSeverity;
            }

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//   øýڵ genre     

            XmlElement xe2 = xmlDoc.CreateElement("WAVEFORM");

            if (benz_PowerSupplyRange != null)
                benz_PowerSupplyRange.AddToXml(xmlDoc, xe2, "benz_PowerSupplyRange");
            if (benz_LongTermOvervoltage != null)
                benz_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "benz_LongTermOvervoltage");
            if (benz_TransientOvervoltage != null)
                benz_TransientOvervoltage.AddToXml(xmlDoc, xe2, "benz_TransientOvervoltage");
            if (benz_JumpStart != null)
                benz_JumpStart.AddToXml(xmlDoc, xe2, "benz_JumpStart");
            if (benz_LoadDump != null)
                benz_LoadDump.AddToXml(xmlDoc, xe2, "benz_LoadDump");
            if (benz_TransientUndervoltage != null)
                benz_TransientUndervoltage.AddToXml(xmlDoc, xe2, "benz_TransientUndervoltage");
            if (benz_VoltDecreaseAndIncrease != null)
                benz_VoltDecreaseAndIncrease.AddToXml(xmlDoc, xe2, "benz_VoltDecreaseAndIncrease");
            if (benz_StartPulsesColdStart != null)
                benz_StartPulsesColdStart.AddToXml(xmlDoc, xe2, "benz_StartPulsesColdStart");
            if (benz_DynamicReversePolarity != null)
                benz_DynamicReversePolarity.AddToXml(xmlDoc, xe2, "benz_DynamicReversePolarity");
            if (benz_StartPulsesHotStart != null)
                benz_StartPulsesHotStart.AddToXml(xmlDoc, xe2, "benz_StartPulsesHotStart");
            if (benz_StaticReversePolarity != null)
                benz_StaticReversePolarity.AddToXml(xmlDoc, xe2, "benz_StaticReversePolarity");
            if (benz_ResetBehavior != null)
                benz_ResetBehavior.AddToXml(xmlDoc, xe2, "benz_ResetBehavior");
            if (benz_SuperimposedAcVoltage != null)
                benz_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "benz_SuperimposedAcVoltage");
            if (benz_PinInterruption != null)
                benz_PinInterruption.AddToXml(xmlDoc, xe2, "benz_PinInterruption");
            if (benz_ShortTermInterruption != null)
                benz_ShortTermInterruption.AddToXml(xmlDoc, xe2, "benz_ShortTermInterruption");

            if (vw_LoadDump != null)
                vw_LoadDump.AddToXml(xmlDoc, xe2, "vw_LoadDump");
            if (vw_LongTermOvervoltage != null)
                vw_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "vw_LongTermOvervoltage");
            if (vw_TransientOvervoltage != null)
                vw_TransientOvervoltage.AddToXml(xmlDoc, xe2, "vw_TransientOvervoltage");
            if (vw_JumpStart != null)
                vw_JumpStart.AddToXml(xmlDoc, xe2, "vw_JumpStart");
            if (vw_ResetBehavior != null)
                vw_ResetBehavior.AddToXml(xmlDoc, xe2, "vw_ResetBehavior");
            if (vw_SlowDecreAndIncreVolt != null)
                vw_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "vw_SlowDecreAndIncreVolt");
            if (vw_SlowDecreQuickIncreVolt != null)
                vw_SlowDecreQuickIncreVolt.AddToXml(xmlDoc, xe2, "vw_SlowDecreQuickIncreVolt");
            if (vw_StartPulsesColdStart != null)
                vw_StartPulsesColdStart.AddToXml(xmlDoc, xe2, "vw_StartPulsesColdStart");
            if (vw_TransientUndervoltage != null)
                vw_TransientUndervoltage.AddToXml(xmlDoc, xe2, "vw_TransientUndervoltage");
            if (vw_TransientUndervoltage03b != null)
                vw_TransientUndervoltage03b.AddToXml(xmlDoc, xe2, "vw_TransientUndervoltage03b");
            if (vw_DynamicReversePolarity != null)
                vw_DynamicReversePolarity.AddToXml(xmlDoc, xe2, "vw_DynamicReversePolarity");
            if (vw_StartPulsesHotStart != null)
                vw_StartPulsesHotStart.AddToXml(xmlDoc, xe2, "vw_StartPulsesHotStart");
            if (vw_StaticReversePolarity != null)
                vw_StaticReversePolarity.AddToXml(xmlDoc, xe2, "vw_StaticReversePolarity");
            if (vw_VehicleElectricalControl != null)
                vw_VehicleElectricalControl.AddToXml(xmlDoc, xe2, "vw_VehicleElectricalControl");
            if (vw_SuperimposedAcVoltage != null)
                vw_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "vw_SuperimposedAcVoltage");
            if (vw_PinInterruptions != null)
                vw_PinInterruptions.AddToXml(xmlDoc, xe2, "vw_PinInterruptions");
            if (vw_BriefInterruptions != null)
                vw_BriefInterruptions.AddToXml(xmlDoc, xe2, "vw_BriefInterruptions");
            if (vw_QuiescentCurrentTest != null)
                vw_QuiescentCurrentTest.AddToXml(xmlDoc, xe2, "vw_QuiescentCurrentTest");

            if (bmw_LoadDump != null)
                bmw_LoadDump.AddToXml(xmlDoc, xe2, "bmw_LoadDump");
            if (bmw_LongTermOvervoltage != null)
                bmw_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "bmw_LongTermOvervoltage");
            if (bmw_TransientOvervoltage != null)
                bmw_TransientOvervoltage.AddToXml(xmlDoc, xe2, "bmw_TransientOvervoltage");
            if (bmw_JumpStartFromZero != null)
                bmw_JumpStartFromZero.AddToXml(xmlDoc, xe2, "bmw_JumpStartFromZero");
            if (bmw_JumpStartFromNotZero != null)
                bmw_JumpStartFromNotZero.AddToXml(xmlDoc, xe2, "bmw_JumpStartFromNotZero");
            if (bmw_ResetBehavior != null)
                bmw_ResetBehavior.AddToXml(xmlDoc, xe2, "bmw_ResetBehavior");
            if (bmw_SlowDecreAndIncreVolt != null)
                bmw_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "bmw_SlowDecreAndIncreVolt");
            if (bmw_SlowDecreQuickIncreVolt != null)
                bmw_SlowDecreQuickIncreVolt.AddToXml(xmlDoc, xe2, "bmw_SlowDecreQuickIncreVolt");
            if (bmw_StartPulsesColdStart != null)
                bmw_StartPulsesColdStart.AddToXml(xmlDoc, xe2, "bmw_StartPulsesColdStart");
            if (bmw_TransientUndervoltage != null)
                bmw_TransientUndervoltage.AddToXml(xmlDoc, xe2, "bmw_TransientUndervoltage");
            if (bmw_TransientUndervoltage03b != null)
                bmw_TransientUndervoltage03b.AddToXml(xmlDoc, xe2, "bmw_TransientUndervoltage03b");
            if (bmw_DynamicReversePolarity != null)
                bmw_DynamicReversePolarity.AddToXml(xmlDoc, xe2, "bmw_DynamicReversePolarity");
            if (bmw_StartPulsesHotStart != null)
                bmw_StartPulsesHotStart.AddToXml(xmlDoc, xe2, "bmw_StartPulsesHotStart");
            if (bmw_StaticReversePolarity != null)
                bmw_StaticReversePolarity.AddToXml(xmlDoc, xe2, "bmw_StaticReversePolarity");
            if (bmw_VehicleElectricalControl != null)
                bmw_VehicleElectricalControl.AddToXml(xmlDoc, xe2, "bmw_VehicleElectricalControl");
            if (bmw_SuperimposedAcVoltage != null)
                bmw_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "bmw_SuperimposedAcVoltage");
            if (bmw_PinOpenCircuit != null)
                bmw_PinOpenCircuit.AddToXml(xmlDoc, xe2, "bmw_PinOpenCircuit");
            if (bmw_ShortTermOpenCircuit != null)
                bmw_ShortTermOpenCircuit.AddToXml(xmlDoc, xe2, "bmw_ShortTermOpenCircuit");

            if (jili_LoadDump != null)
                jili_LoadDump.AddToXml(xmlDoc, xe2, "jili_LoadDump");
            if (jili_LongTermOvervoltage != null)
                jili_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "jili_LongTermOvervoltage");
            if (jili_TransientOvervoltage != null)
                jili_TransientOvervoltage.AddToXml(xmlDoc, xe2, "jili_TransientOvervoltage");
            if (jili_JumpStart != null)
                jili_JumpStart.AddToXml(xmlDoc, xe2, "jili_JumpStart");
            if (jili_ResetBehavior != null)
                jili_ResetBehavior.AddToXml(xmlDoc, xe2, "jili_ResetBehavior");
            if (jili_SlowDecreAndIncreVolt != null)
                jili_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "jili_SlowDecreAndIncreVolt");
            if (jili_SlowDecreQuickIncreVolt != null)
                jili_SlowDecreQuickIncreVolt.AddToXml(xmlDoc, xe2, "jili_SlowDecreQuickIncreVolt");
            if (jili_StartPulsesColdStart != null)
                jili_StartPulsesColdStart.AddToXml(xmlDoc, xe2, "jili_StartPulsesColdStart");
            if (jili_TransientUndervoltage != null)
                jili_TransientUndervoltage.AddToXml(xmlDoc, xe2, "jili_TransientUndervoltage");
            if (jili_DynamicReversePolarity != null)
                jili_DynamicReversePolarity.AddToXml(xmlDoc, xe2, "jili_DynamicReversePolarity");
            if (jili_StartPulsesHotStart != null)
                jili_StartPulsesHotStart.AddToXml(xmlDoc, xe2, "jili_StartPulsesHotStart");
            if (jili_StaticReversePolarity != null)
                jili_StaticReversePolarity.AddToXml(xmlDoc, xe2, "jili_StaticReversePolarity");
            if (jili_VehicleElectricalControl != null)
                jili_VehicleElectricalControl.AddToXml(xmlDoc, xe2, "jili_VehicleElectricalControl");
            if (jili_SuperimposedAcVoltage != null)
                jili_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "jili_SuperimposedAcVoltage");
            if (jili_PinInterruption != null)
                jili_PinInterruption.AddToXml(xmlDoc, xe2, "jili_PinInterruption");
            if (jili_ShortTermInterruption != null)
                jili_ShortTermInterruption.AddToXml(xmlDoc, xe2, "jili_ShortTermInterruption");

            if (iso16750_LoadDump != null)
                iso16750_LoadDump.AddToXml(xmlDoc, xe2, "iso16750_LoadDump");
            if (iso16750_LongTermOvervoltage != null)
                iso16750_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "iso16750_LongTermOvervoltage");
            if (iso16750_TransientOvervoltage != null)
                iso16750_TransientOvervoltage.AddToXml(xmlDoc, xe2, "iso16750_TransientOvervoltage");
            if (iso16750_DirectDcSupplyVoltage != null)
                iso16750_DirectDcSupplyVoltage.AddToXml(xmlDoc, xe2, "iso16750_DirectDcSupplyVoltage");
            if (iso16750_MicroInterruption != null)
                iso16750_MicroInterruption.AddToXml(xmlDoc, xe2, "iso16750_MicroInterruption");
            if (iso16750_ResetBehavior != null)
                iso16750_ResetBehavior.AddToXml(xmlDoc, xe2, "iso16750_ResetBehavior");
            if (iso16750_SlowDecreAndIncreVolt != null)
                iso16750_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "iso16750_SlowDecreAndIncreVolt");
            if (iso16750_OpenCircuit != null)
                iso16750_OpenCircuit.AddToXml(xmlDoc, xe2, "iso16750_OpenCircuit");
            if (iso16750_ShortVoltageDrop != null)
                iso16750_ShortVoltageDrop.AddToXml(xmlDoc, xe2, "iso16750_ShortVoltageDrop");
            if (iso16750_ReversePolarity != null)
                iso16750_ReversePolarity.AddToXml(xmlDoc, xe2, "iso16750_ReversePolarity");
            if (iso16750_StartProfile != null)
                iso16750_StartProfile.AddToXml(xmlDoc, xe2, "iso16750_StartProfile");
            if (iso16750_SuperimposedAcVoltage != null)
                iso16750_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "iso16750_SuperimposedAcVoltage");

            if (gb28046_LoadDump != null)
                gb28046_LoadDump.AddToXml(xmlDoc, xe2, "gb28046_LoadDump");
            if (gb28046_LongTermOvervoltage != null)
                gb28046_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "gb28046_LongTermOvervoltage");
            if (gb28046_PowerSupply != null)
                gb28046_PowerSupply.AddToXml(xmlDoc, xe2, "gb28046_PowerSupply");
            if (gb28046_ResetBehavior != null)
                gb28046_ResetBehavior.AddToXml(xmlDoc, xe2, "gb28046_ResetBehavior");
            if (gb28046_SlowDecreAndIncreVolt != null)
                gb28046_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "gb28046_SlowDecreAndIncreVolt");
            if (gb28046_ShortVoltageDrop != null)
                gb28046_ShortVoltageDrop.AddToXml(xmlDoc, xe2, "gb28046_ShortVoltageDrop");
            if (gb28046_StartProfile != null)
                gb28046_StartProfile.AddToXml(xmlDoc, xe2, "gb28046_StartProfile");
            if (gb28046_SuperimposedAcVoltage != null)
                gb28046_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "gb28046_SuperimposedAcVoltage");

            if (iso21780_LoadDump != null)
                iso21780_LoadDump.AddToXml(xmlDoc, xe2, "iso21780_LoadDump");
            if (iso21780_LongTermOvervoltage != null)
                iso21780_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "iso21780_LongTermOvervoltage");
            if (iso21780_LongTermOvervoltage != null)
                iso21780_ShortTimeOvervoltage.AddToXml(xmlDoc, xe2, "iso21780_ShortTimeOvervoltage");
            if (iso21780_NominalVoltageRange != null)
                iso21780_NominalVoltageRange.AddToXml(xmlDoc, xe2, "iso21780_NominalVoltageRange");
            if (iso21780_MicroInterruption != null)
                iso21780_MicroInterruption.AddToXml(xmlDoc, xe2, "iso21780_MicroInterruption");
            if (iso21780_ResetBehavior != null)
                iso21780_ResetBehavior.AddToXml(xmlDoc, xe2, "iso21780_ResetBehavior");
            if (iso21780_SlowDecreAndIncreVolt != null)
                iso21780_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "iso21780_SlowDecreAndIncreVolt");
            if (iso21780_TransitoryVoltageRange != null)
                iso21780_TransitoryVoltageRange.AddToXml(xmlDoc, xe2, "iso21780_TransitoryVoltageRange");
            if (iso21780_OverVoltageWithConsumer != null)
                iso21780_OverVoltageWithConsumer.AddToXml(xmlDoc, xe2, "iso21780_OverVoltageWithConsumer");
            if (iso21780_StartProfile != null)
                iso21780_StartProfile.AddToXml(xmlDoc, xe2, "iso21780_StartProfile");
            if (iso21780_SuperimposedAcVoltage != null)
                iso21780_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "iso21780_SuperimposedAcVoltage");

            if (ford_CI210ContinuousPowerLineDisturbances != null)
                ford_CI210ContinuousPowerLineDisturbances.AddToXml(xmlDoc, xe2, "ford_CI210ContinuousPowerLineDisturbances");
            if (ford_CI220TransientDisturbances != null)
                ford_CI220TransientDisturbances.AddToXml(xmlDoc, xe2, "ford_CI220TransientDisturbances");
            if (ford_M1CI220TransientDisturbances != null)
                ford_M1CI220TransientDisturbances.AddToXml(xmlDoc, xe2, "ford_M1CI220TransientDisturbances");
            if (ford_CI222LoadDump != null)
                ford_CI222LoadDump.AddToXml(xmlDoc, xe2, "ford_CI222LoadDump");
            if (ford_CI230PowerCycling != null)
                ford_CI230PowerCycling.AddToXml(xmlDoc, xe2, "ford_CI230PowerCycling");
            if (ford_CI250GroundVoltageImmunity != null)
                ford_CI250GroundVoltageImmunity.AddToXml(xmlDoc, xe2, "ford_CI250GroundVoltageImmunity");
            if (ford_CI260VoltageDropoutImmunity != null)
                ford_CI260VoltageDropoutImmunity.AddToXml(xmlDoc, xe2, "ford_CI260VoltageDropoutImmunity");
            if (ford_V3CI260VoltageDropoutImmunity != null)
                ford_V3CI260VoltageDropoutImmunity.AddToXml(xmlDoc, xe2, "ford_V3CI260VoltageDropoutImmunity");
            if (ford_V5CI260VoltageDropoutImmunity != null)
                ford_V5CI260VoltageDropoutImmunity.AddToXml(xmlDoc, xe2, "ford_V5CI260VoltageDropoutImmunity");

            if (renault_TE02SlowDecreAndIncreVolt != null)
                renault_TE02SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "renault_TE02SlowDecreAndIncreVolt");
            if (renault_TE03ResetBehavior != null)
                renault_TE03ResetBehavior.AddToXml(xmlDoc, xe2, "renault_TE03ResetBehavior");
            if (renault_TE04NonUsualVoltage != null)
                renault_TE04NonUsualVoltage.AddToXml(xmlDoc, xe2, "renault_TE04NonUsualVoltage");
            if (renault_IC03Pulse5b5c != null)
                renault_IC03Pulse5b5c.AddToXml(xmlDoc, xe2, "renault_IC03Pulse5b5c");
            if (renault_IC04MicroInterruption != null)
                renault_IC04MicroInterruption.AddToXml(xmlDoc, xe2, "renault_IC04MicroInterruption");
            if (renault_IC05StartProfile != null)
                renault_IC05StartProfile.AddToXml(xmlDoc, xe2, "renault_IC05StartProfile");
            if (renault_IC06SuperimposedAcVoltage != null)
                renault_IC06SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "renault_IC06SuperimposedAcVoltage");

            if (changAn_DCPowerSupply != null)
                changAn_DCPowerSupply.AddToXml(xmlDoc, xe2, "changAn_DCPowerSupply");
            if (changAn_OverVoltage != null)
                changAn_OverVoltage.AddToXml(xmlDoc, xe2, "changAn_OverVoltage");
            if (changAn_Pulse10a != null)
                changAn_Pulse10a.AddToXml(xmlDoc, xe2, "changAn_Pulse10a");
            if (changAn_Pulse10b != null)
                changAn_Pulse10b.AddToXml(xmlDoc, xe2, "changAn_Pulse10b");
            if (changAn_Pulse10c != null)
                changAn_Pulse10c.AddToXml(xmlDoc, xe2, "changAn_Pulse10c");
            if (changAn_Pulse4a4d != null)
                changAn_Pulse4a4d.AddToXml(xmlDoc, xe2, "changAn_Pulse4a4d");
            if (changAn_Pulse4e != null)
                changAn_Pulse4e.AddToXml(xmlDoc, xe2, "changAn_Pulse4e");
            if (changAn_Pulse4f4k != null)
                changAn_Pulse4f4k.AddToXml(xmlDoc, xe2, "changAn_Pulse4f4k");
            if (changAn_Pulse7a != null)
                changAn_Pulse7a.AddToXml(xmlDoc, xe2, "changAn_Pulse7a");
            if (changAn_Pulse7b != null)
                changAn_Pulse7b.AddToXml(xmlDoc, xe2, "changAn_Pulse7b");
            if (changAn_Pulse7c != null)
                changAn_Pulse7c.AddToXml(xmlDoc, xe2, "changAn_Pulse7c");
            if (changAn_Pulse7d != null)
                changAn_Pulse7d.AddToXml(xmlDoc, xe2, "changAn_Pulse7d");
            if (changAn_Pulse7e != null)
                changAn_Pulse7e.AddToXml(xmlDoc, xe2, "changAn_Pulse7e");
            if (changAn_Pulse8a != null)
                changAn_Pulse8a.AddToXml(xmlDoc, xe2, "changAn_Pulse8a");
            if (changAn_Pulse8b != null)
                changAn_Pulse8b.AddToXml(xmlDoc, xe2, "changAn_Pulse8b");
            if (changAn_Pulse8c != null)
                changAn_Pulse8c.AddToXml(xmlDoc, xe2, "changAn_Pulse8c");
            if (changAn_Pulse8d != null)
                changAn_Pulse8d.AddToXml(xmlDoc, xe2, "changAn_Pulse8d");
            if (changAn_Pulse8e != null)
                changAn_Pulse8e.AddToXml(xmlDoc, xe2, "changAn_Pulse8e");
            if (changAn_Pulse9a != null)
                changAn_Pulse9a.AddToXml(xmlDoc, xe2, "changAn_Pulse9a");
            if (changAn_Pulse9b != null)
                changAn_Pulse9b.AddToXml(xmlDoc, xe2, "changAn_Pulse9b");
            if (changAn_Pulse9c != null)
                changAn_Pulse9c.AddToXml(xmlDoc, xe2, "changAn_Pulse9c");
            if (changAn_ReverseVoltage != null)
                changAn_ReverseVoltage.AddToXml(xmlDoc, xe2, "changAn_ReverseVoltage");

            if (changCheng_LoadDump != null)
                changCheng_LoadDump.AddToXml(xmlDoc, xe2, "changCheng_LoadDump");
            if (changCheng_LongTermOvervoltage != null)
                changCheng_LongTermOvervoltage.AddToXml(xmlDoc, xe2, "changCheng_LongTermOvervoltage");
            if (changCheng_ResetBehavior != null)
                changCheng_ResetBehavior.AddToXml(xmlDoc, xe2, "changCheng_ResetBehavior");
            if (changCheng_ShortVoltageDrop != null)
                changCheng_ShortVoltageDrop.AddToXml(xmlDoc, xe2, "changCheng_ShortVoltageDrop");
            if (changCheng_SlowDecreAndIncreVolt != null)
                changCheng_SlowDecreAndIncreVolt.AddToXml(xmlDoc, xe2, "changCheng_SlowDecreAndIncreVolt");
            if (changCheng_StartProfile != null)
                changCheng_StartProfile.AddToXml(xmlDoc, xe2, "changCheng_StartProfile");
            if (changCheng_StaticReversePolarity != null)
                changCheng_StaticReversePolarity.AddToXml(xmlDoc, xe2, "changCheng_StaticReversePolarity");
            if (changCheng_DynamicReversePolarity != null)
                changCheng_DynamicReversePolarity.AddToXml(xmlDoc, xe2, "changCheng_DynamicReversePolarity");
            if (changCheng_SuperimposedAcVoltage != null)
                changCheng_SuperimposedAcVoltage.AddToXml(xmlDoc, xe2, "changCheng_SuperimposedAcVoltage");

            if (psa_EQIC01 != null)
                psa_EQIC01.AddToXml(xmlDoc, xe2, "psa_EQIC01");
            if (psa_EQIC02Pulse2a != null)
                psa_EQIC02Pulse2a.AddToXml(xmlDoc, xe2, "psa_EQIC02Pulse2a");
            if (psa_EQIC02Pulse3a3b != null)
                psa_EQIC02Pulse3a3b.AddToXml(xmlDoc, xe2, "psa_EQIC02Pulse3a3b");
            if (psa_EQIC02 != null)
                psa_EQIC02.AddToXml(xmlDoc, xe2, "psa_EQIC02");
            if (psa_EQIC03 != null)
                psa_EQIC03.AddToXml(xmlDoc, xe2, "psa_EQIC03");
            if (psa_EQIC04 != null)
                psa_EQIC04.AddToXml(xmlDoc, xe2, "psa_EQIC04");
            if (psa_EQIC05 != null)
                psa_EQIC05.AddToXml(xmlDoc, xe2, "psa_EQIC05");
            if (psa_EQIC06 != null)
                psa_EQIC06.AddToXml(xmlDoc, xe2, "psa_EQIC06");
            if (psa_EQIC10 != null)
                psa_EQIC10.AddToXml(xmlDoc, xe2, "psa_EQIC10");
            if (psa_EQIC12_1 != null)
                psa_EQIC12_1.AddToXml(xmlDoc, xe2, "psa_EQIC12_1");
            if (psa_EQIC12_2 != null)
                psa_EQIC12_2.AddToXml(xmlDoc, xe2, "psa_EQIC12_2");
            if (psa_EQIC13 != null)
                psa_EQIC13.AddToXml(xmlDoc, xe2, "psa_EQIC13");
            if (psa_EQTE01TmaxEF != null)
                psa_EQTE01TmaxEF.AddToXml(xmlDoc, xe2, "psa_EQTE01TmaxEF");
            if (psa_EQTE01TminEF != null)
                psa_EQTE01TminEF.AddToXml(xmlDoc, xe2, "psa_EQTE01TminEF");
            if (psa_EQTE02 != null)
                psa_EQTE02.AddToXml(xmlDoc, xe2, "psa_EQTE02");
            if (psa_EQTE03 != null)
                psa_EQTE03.AddToXml(xmlDoc, xe2, "psa_EQTE03");
            if (psa_EQTE04 != null)
                psa_EQTE04.AddToXml(xmlDoc, xe2, "psa_EQTE04");
            if (psa_EQTE05 != null)
                psa_EQTE05.AddToXml(xmlDoc, xe2, "psa_EQTE05");
            if (psa_EQTE06 != null)
                psa_EQTE06.AddToXml(xmlDoc, xe2, "psa_EQTE06");
            if (psa_EQTE07 != null)
                psa_EQTE07.AddToXml(xmlDoc, xe2, "psa_EQTE07");
            if (psa_EQTE08 != null)
                psa_EQTE08.AddToXml(xmlDoc, xe2, "psa_EQTE08");

            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

        }

        //  ȡtest    
        string m_strRoot = "WAVEFORMTEST";
        string m_strNode = "WAVEFORMTESTINFO";
        public void LoadTest(string tmplName)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
            {
                xmlFileName = tmplName;
            }
            else
            {
                xmlFileName = m_userTestDir + "\\" + tmplName + m_testSuffix;
            }

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            XmlNodeList xnl = node.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe = (XmlElement)xnl.Item(i);
                //if (xe.GetAttribute("genre") == name)
                {
                    XmlNodeList nls = xe.ChildNodes;//      ȡxe ӽڵ       ӽڵ  

                    foreach (XmlNode xn1 in nls)//     
                    {
                        XmlElement xe_1 = (XmlElement)xn1;
                        XmlNodeList nls_1 = xn1.ChildNodes;

                        if (xe_1.Name == "GENERAL")
                        {
                            XmlNodeList nls_2 = xe_1.ChildNodes;
                            for (int j = 0; j < nls_2.Count; j++)
                            {
                                XmlElement xe_2 = (XmlElement)nls_2.Item(j);
                            }
                        }

                        if (xe_1.Name == "WAVEFORM")
                        {
                            XmlNodeList nls_2 = xe_1.ChildNodes;
                            for (int j = 0; j < nls_2.Count; j++)
                            {
                                XmlElement xe_2 = (XmlElement)nls_2.Item(j);

                                if (xe_2.Name == "benz_PowerSupplyRange")
                                    benz_PowerSupplyRange.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_LongTermOvervoltage")
                                    benz_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_TransientOvervoltage")
                                    benz_TransientOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_JumpStart")
                                    benz_JumpStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_LoadDump")
                                    benz_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_TransientUndervoltage")
                                    benz_TransientUndervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_VoltDecreaseAndIncrease")
                                    benz_VoltDecreaseAndIncrease.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_StartPulsesColdStart")
                                    benz_StartPulsesColdStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_DynamicReversePolarity")
                                    benz_DynamicReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_StartPulsesHotStart")
                                    benz_StartPulsesHotStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_StaticReversePolarity")
                                    benz_StaticReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_ResetBehavior")
                                    benz_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_SuperimposedAcVoltage")
                                    benz_SuperimposedAcVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_PinInterruption")
                                    benz_PinInterruption.LoadFromXml(xe_2);
                                if (xe_2.Name == "benz_ShortTermInterruption")
                                    benz_ShortTermInterruption.LoadFromXml(xe_2);

                                if (xe_2.Name == "vw_LoadDump")
                                    vw_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_LongTermOvervoltage")
                                    vw_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_TransientOvervoltage")
                                    vw_TransientOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_JumpStart")
                                    vw_JumpStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_ResetBehavior")
                                    vw_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_SlowDecreAndIncreVolt")
                                    vw_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_SlowDecreQuickIncreVolt")
                                    vw_SlowDecreQuickIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_StartPulsesColdStart")
                                    vw_StartPulsesColdStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_TransientUndervoltage")
                                    vw_TransientUndervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_TransientUndervoltage03b")
                                    vw_TransientUndervoltage03b.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_DynamicReversePolarity")
                                    vw_DynamicReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_StartPulsesHotStart")
                                    vw_StartPulsesHotStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_StaticReversePolarity")
                                    vw_StaticReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_VehicleElectricalControl")
                                    vw_VehicleElectricalControl.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_SuperimposedAcVoltage")
                                    vw_SuperimposedAcVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_PinInterruptions")
                                    vw_PinInterruptions.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_BriefInterruptions")
                                    vw_BriefInterruptions.LoadFromXml(xe_2);
                                if (xe_2.Name == "vw_QuiescentCurrentTest")
                                    vw_QuiescentCurrentTest.LoadFromXml(xe_2);

                                if (xe_2.Name == "bmw_LoadDump")
                                    bmw_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_LongTermOvervoltage")
                                    bmw_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_TransientOvervoltage")
                                    bmw_TransientOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_JumpStartFromZero")
                                    bmw_JumpStartFromZero.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_JumpStartFromNotZero")
                                    bmw_JumpStartFromNotZero.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_ResetBehavior")
                                    bmw_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_SlowDecreAndIncreVolt")
                                    bmw_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_SlowDecreQuickIncreVolt")
                                    bmw_SlowDecreQuickIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_StartPulsesColdStart")
                                    bmw_StartPulsesColdStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_TransientUndervoltage")
                                    bmw_TransientUndervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_TransientUndervoltage03b")
                                    bmw_TransientUndervoltage03b.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_DynamicReversePolarity")
                                    bmw_DynamicReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_StartPulsesHotStart")
                                    bmw_StartPulsesHotStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_StaticReversePolarity")
                                    bmw_StaticReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_VehicleElectricalControl")
                                    bmw_VehicleElectricalControl.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_SuperimposedAcVoltage")
                                    bmw_SuperimposedAcVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_PinOpenCircuit")
                                    bmw_PinOpenCircuit.LoadFromXml(xe_2);
                                if (xe_2.Name == "bmw_ShortTermOpenCircuit")
                                    bmw_ShortTermOpenCircuit.LoadFromXml(xe_2);

                                if (xe_2.Name == "jili_LoadDump")
                                    jili_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_LongTermOvervoltage")
                                    jili_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_TransientOvervoltage")
                                    jili_TransientOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_JumpStart")
                                    jili_JumpStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_ResetBehavior")
                                    jili_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_SlowDecreAndIncreVolt")
                                    jili_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_SlowDecreQuickIncreVolt")
                                    jili_SlowDecreQuickIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_StartPulsesColdStart")
                                    jili_StartPulsesColdStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_TransientUndervoltage")
                                    jili_TransientUndervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_DynamicReversePolarity")
                                    jili_DynamicReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_StartPulsesHotStart")
                                    jili_StartPulsesHotStart.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_StaticReversePolarity")
                                    jili_StaticReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_VehicleElectricalControl")
                                    jili_VehicleElectricalControl.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_SuperimposedAcVoltage")
                                    jili_SuperimposedAcVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_PinInterruption")
                                    jili_PinInterruption.LoadFromXml(xe_2);
                                if (xe_2.Name == "jili_ShortTermInterruption")
                                    jili_ShortTermInterruption.LoadFromXml(xe_2);

                                if (xe_2.Name == "iso16750_LoadDump")
                                    iso16750_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_LongTermOvervoltage")
                                    iso16750_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_TransientOvervoltage")
                                    iso16750_TransientOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_DirectDcSupplyVoltage")
                                    iso16750_DirectDcSupplyVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_MicroInterruption")
                                    iso16750_MicroInterruption.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_ResetBehavior")
                                    iso16750_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_SlowDecreAndIncreVolt")
                                    iso16750_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_OpenCircuit")
                                    iso16750_OpenCircuit.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_ShortVoltageDrop")
                                    iso16750_ShortVoltageDrop.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_ReversePolarity")
                                    iso16750_ReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_StartProfile")
                                    iso16750_StartProfile.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso16750_SuperimposedAcVoltage")
                                    iso16750_SuperimposedAcVoltage.LoadFromXml(xe_2);

                                if (xe_2.Name == "gb28046_LoadDump")
                                    gb28046_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_LongTermOvervoltage")
                                    gb28046_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_PowerSupply")
                                    gb28046_PowerSupply.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_ResetBehavior")
                                    gb28046_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_SlowDecreAndIncreVolt")
                                    gb28046_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_ShortVoltageDrop")
                                    gb28046_ShortVoltageDrop.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_StartProfile")
                                    gb28046_StartProfile.LoadFromXml(xe_2);
                                if (xe_2.Name == "gb28046_SuperimposedAcVoltage")
                                    gb28046_SuperimposedAcVoltage.LoadFromXml(xe_2);

                                if (xe_2.Name == "iso21780_LoadDump")
                                    iso21780_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_LongTermOvervoltage")
                                    iso21780_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_ShortTimeOvervoltage")
                                    iso21780_ShortTimeOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_NominalVoltageRange")
                                    iso21780_NominalVoltageRange.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_MicroInterruption")
                                    iso21780_MicroInterruption.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_ResetBehavior")
                                    iso21780_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_SlowDecreAndIncreVolt")
                                    iso21780_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_TransitoryVoltageRange")
                                    iso21780_TransitoryVoltageRange.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_OverVoltageWithConsumer")
                                    iso21780_OverVoltageWithConsumer.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_StartProfile")
                                    iso21780_StartProfile.LoadFromXml(xe_2);
                                if (xe_2.Name == "iso21780_SuperimposedAcVoltage")
                                    iso21780_SuperimposedAcVoltage.LoadFromXml(xe_2);

                                if (xe_2.Name == "ford_CI210ContinuousPowerLineDisturbances")
                                    ford_CI210ContinuousPowerLineDisturbances.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_CI220TransientDisturbances")
                                    ford_CI220TransientDisturbances.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_M1CI220TransientDisturbances")
                                    ford_M1CI220TransientDisturbances.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_CI222LoadDump")
                                    ford_CI222LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_CI230PowerCycling")
                                    ford_CI230PowerCycling.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_CI250GroundVoltageImmunity")
                                    ford_CI250GroundVoltageImmunity.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_CI260VoltageDropoutImmunity")
                                    ford_CI260VoltageDropoutImmunity.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_V3CI260VoltageDropoutImmunity")
                                    ford_V3CI260VoltageDropoutImmunity.LoadFromXml(xe_2);
                                if (xe_2.Name == "ford_V5CI260VoltageDropoutImmunity")
                                    ford_V5CI260VoltageDropoutImmunity.LoadFromXml(xe_2);


                                if (xe_2.Name == "renault_TE02SlowDecreAndIncreVolt")
                                    renault_TE02SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "renault_TE03ResetBehavior")
                                    renault_TE03ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "renault_TE04NonUsualVoltage")
                                    renault_TE04NonUsualVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "renault_IC03Pulse5b5c")
                                    renault_IC03Pulse5b5c.LoadFromXml(xe_2);
                                if (xe_2.Name == "renault_IC04MicroInterruption")
                                    renault_IC04MicroInterruption.LoadFromXml(xe_2);
                                if (xe_2.Name == "renault_IC05StartProfile")
                                    renault_IC05StartProfile.LoadFromXml(xe_2);
                                if (xe_2.Name == "renault_IC06SuperimposedAcVoltage")
                                    renault_IC06SuperimposedAcVoltage.LoadFromXml(xe_2);


                                if (xe_2.Name == "changAn_DCPowerSupply")
                                    changAn_DCPowerSupply.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_OverVoltage")
                                    changAn_OverVoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse10a")
                                    changAn_Pulse10a.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse10b")
                                    changAn_Pulse10b.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse10c")
                                    changAn_Pulse10c.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse4a4d")
                                    changAn_Pulse4a4d.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse4e")
                                    changAn_Pulse4e.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse4f4k")
                                    changAn_Pulse4f4k.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse7a")
                                    changAn_Pulse7a.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse7b")
                                    changAn_Pulse7b.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse7c")
                                    changAn_Pulse7c.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse7d")
                                    changAn_Pulse7d.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse7e")
                                    changAn_Pulse7e.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse8a")
                                    changAn_Pulse8a.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse8b")
                                    changAn_Pulse8b.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse8c")
                                    changAn_Pulse8c.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse8d")
                                    changAn_Pulse8d.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse8e")
                                    changAn_Pulse8e.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse9a")
                                    changAn_Pulse9a.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse9b")
                                    changAn_Pulse9b.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_Pulse9c")
                                    changAn_Pulse9c.LoadFromXml(xe_2);
                                if (xe_2.Name == "changAn_ReverseVoltage")
                                    changAn_ReverseVoltage.LoadFromXml(xe_2);

                                if (xe_2.Name == "changCheng_LoadDump")
                                    changCheng_LoadDump.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_LongTermOvervoltage")
                                    changCheng_LongTermOvervoltage.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_ResetBehavior")
                                    changCheng_ResetBehavior.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_ShortVoltageDrop")
                                    changCheng_ShortVoltageDrop.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_SlowDecreAndIncreVolt")
                                    changCheng_SlowDecreAndIncreVolt.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_StartProfile")
                                    changCheng_StartProfile.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_StaticReversePolarity")
                                    changCheng_StaticReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_DynamicReversePolarity")
                                    changCheng_DynamicReversePolarity.LoadFromXml(xe_2);
                                if (xe_2.Name == "changCheng_SuperimposedAcVoltage")
                                    changCheng_SuperimposedAcVoltage.LoadFromXml(xe_2);

                                if (xe_2.Name == "psa_EQIC01")
                                    psa_EQIC01.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC02Pulse2a")
                                    psa_EQIC02Pulse2a.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC02Pulse3a3b")
                                    psa_EQIC02Pulse3a3b.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC02")
                                    psa_EQIC02.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC03")
                                    psa_EQIC03.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC04")
                                    psa_EQIC04.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC05")
                                    psa_EQIC05.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC06")
                                    psa_EQIC06.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC10")
                                    psa_EQIC10.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC12_1")
                                    psa_EQIC12_1.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC12_2")
                                    psa_EQIC12_2.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQIC13")
                                    psa_EQIC13.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE01TmaxEF")
                                    psa_EQTE01TmaxEF.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE02")
                                    psa_EQTE02.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE03")
                                    psa_EQTE03.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE04")
                                    psa_EQTE04.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE05")
                                    psa_EQTE05.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE06")
                                    psa_EQTE06.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE07")
                                    psa_EQTE07.LoadFromXml(xe_2);
                                if (xe_2.Name == "psa_EQTE08")
                                    psa_EQTE08.LoadFromXml(xe_2);
                            }
                        }
                    }
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void WaveFormFrameWork_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!m_bStandard)
                e.Cancel = true;
            this.Hide();
            m_mf.ShowNavitateForm();
        }

        /// <summary>
        /// 窗体显示参数获取
        /// </summary>
        public void LoadDefault()
        {
            LoadDefault_();

            if (m_strTestSeverity == "")
                tbTmplName.Text = m_strTestLevel;
            else
                tbTmplName.Text = m_strTestLevel + "\\" + m_strTestSeverity;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            m_mf.LayoutMdi(MdiLayout.TileHorizontal);
        }

        public void LoadDefault_()
        {
            string fileName = "";//目录地址
            if (m_strTestSeverity == "")
            {
                fileName = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\"
                              + m_strTestLevel + m_testSuffix;
            }
            else
            {
                fileName = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\"
                              + m_strTestLevel + "\\" + m_strTestSeverity + m_testSuffix;
            }

            LoadTest(fileName);
        }

        public void DrawWave()
        {
            if (benz_PowerSupplyRange != null)
                benz_PowerSupplyRange.DrawWave();
            if (benz_LongTermOvervoltage != null)
                benz_LongTermOvervoltage.DrawWave();
            if (benz_TransientOvervoltage != null)
                benz_TransientOvervoltage.DrawWave();
            if (benz_JumpStart != null)
                benz_JumpStart.DrawWave();
            if (benz_LoadDump != null)
                benz_LoadDump.DrawWave();
            if (benz_TransientUndervoltage != null)
                benz_TransientUndervoltage.DrawWave();
            if (benz_VoltDecreaseAndIncrease != null)
                benz_VoltDecreaseAndIncrease.DrawWave();
            if (benz_StartPulsesColdStart != null)
                benz_StartPulsesColdStart.DrawWave();
            if (benz_DynamicReversePolarity != null)
                benz_DynamicReversePolarity.DrawWave();
            if (benz_StartPulsesHotStart != null)
                benz_StartPulsesHotStart.DrawWave();
            if (benz_StaticReversePolarity != null)
                benz_StaticReversePolarity.DrawWave();
            if (benz_ResetBehavior != null)
                benz_ResetBehavior.DrawWave();
            if (benz_SuperimposedAcVoltage != null)
                benz_SuperimposedAcVoltage.DrawWave();
            if (benz_PinInterruption != null)
                benz_PinInterruption.DrawWave();
            if (benz_ShortTermInterruption != null)
                benz_ShortTermInterruption.DrawWave();

            if (vw_LoadDump != null)
                vw_LoadDump.DrawWave();
            if (vw_LongTermOvervoltage != null)
                vw_LongTermOvervoltage.DrawWave();
            if (vw_TransientOvervoltage != null)
                vw_TransientOvervoltage.DrawWave();
            if (vw_JumpStart != null)
                vw_JumpStart.DrawWave();
            if (vw_ResetBehavior != null)
                vw_ResetBehavior.DrawWave();
            if (vw_SlowDecreAndIncreVolt != null)
                vw_SlowDecreAndIncreVolt.DrawWave();
            if (vw_SlowDecreQuickIncreVolt != null)
                vw_SlowDecreQuickIncreVolt.DrawWave();
            if (vw_StartPulsesColdStart != null)
                vw_StartPulsesColdStart.DrawWave();
            if (vw_TransientUndervoltage != null)
                vw_TransientUndervoltage.DrawWave();
            if (vw_TransientUndervoltage03b != null)
                vw_TransientUndervoltage03b.DrawWave();
            if (vw_DynamicReversePolarity != null)
                vw_DynamicReversePolarity.DrawWave();
            if (vw_StartPulsesHotStart != null)
                vw_StartPulsesHotStart.DrawWave();
            if (vw_StaticReversePolarity != null)
                vw_StaticReversePolarity.DrawWave();
            if (vw_VehicleElectricalControl != null)
                vw_VehicleElectricalControl.DrawWave();
            if (vw_SuperimposedAcVoltage != null)
                vw_SuperimposedAcVoltage.DrawWave();
            if (vw_PinInterruptions != null)
                vw_PinInterruptions.DrawWave();
            if (vw_BriefInterruptions != null)
                vw_BriefInterruptions.DrawWave();
            if (vw_QuiescentCurrentTest != null)
                vw_QuiescentCurrentTest.DrawWave();

            if (bmw_LoadDump != null)
                bmw_LoadDump.DrawWave();
            if (bmw_LongTermOvervoltage != null)
                bmw_LongTermOvervoltage.DrawWave();
            if (bmw_TransientOvervoltage != null)
                bmw_TransientOvervoltage.DrawWave();
            if (bmw_JumpStartFromZero != null)
                bmw_JumpStartFromZero.DrawWave();
            if (bmw_JumpStartFromNotZero != null)
                bmw_JumpStartFromNotZero.DrawWave();
            if (bmw_ResetBehavior != null)
                bmw_ResetBehavior.DrawWave();
            if (bmw_SlowDecreAndIncreVolt != null)
                bmw_SlowDecreAndIncreVolt.DrawWave();
            if (bmw_SlowDecreQuickIncreVolt != null)
                bmw_SlowDecreQuickIncreVolt.DrawWave();
            if (bmw_StartPulsesColdStart != null)
                bmw_StartPulsesColdStart.DrawWave();
            if (bmw_TransientUndervoltage != null)
                bmw_TransientUndervoltage.DrawWave();
            if (bmw_TransientUndervoltage03b != null)
                bmw_TransientUndervoltage03b.DrawWave();
            if (bmw_DynamicReversePolarity != null)
                bmw_DynamicReversePolarity.DrawWave();
            if (bmw_StartPulsesHotStart != null)
                bmw_StartPulsesHotStart.DrawWave();
            if (bmw_StaticReversePolarity != null)
                bmw_StaticReversePolarity.DrawWave();
            if (bmw_VehicleElectricalControl != null)
                bmw_VehicleElectricalControl.DrawWave();
            if (bmw_SuperimposedAcVoltage != null)
                bmw_SuperimposedAcVoltage.DrawWave();
            if (bmw_PinOpenCircuit != null)
                bmw_PinOpenCircuit.DrawWave();
            if (bmw_ShortTermOpenCircuit != null)
                bmw_ShortTermOpenCircuit.DrawWave();

            if (jili_LoadDump != null)
                jili_LoadDump.DrawWave();
            if (jili_LongTermOvervoltage != null)
                jili_LongTermOvervoltage.DrawWave();
            if (jili_TransientOvervoltage != null)
                jili_TransientOvervoltage.DrawWave();
            if (jili_JumpStart != null)
                jili_JumpStart.DrawWave();
            if (jili_ResetBehavior != null)
                jili_ResetBehavior.DrawWave();
            if (jili_SlowDecreAndIncreVolt != null)
                jili_SlowDecreAndIncreVolt.DrawWave();
            if (jili_SlowDecreQuickIncreVolt != null)
                jili_SlowDecreQuickIncreVolt.DrawWave();
            if (jili_StartPulsesColdStart != null)
                jili_StartPulsesColdStart.DrawWave();
            if (jili_TransientUndervoltage != null)
                jili_TransientUndervoltage.DrawWave();
            if (jili_DynamicReversePolarity != null)
                jili_DynamicReversePolarity.DrawWave();
            if (jili_StartPulsesHotStart != null)
                jili_StartPulsesHotStart.DrawWave();
            if (jili_StaticReversePolarity != null)
                jili_StaticReversePolarity.DrawWave();
            if (jili_VehicleElectricalControl != null)
                jili_VehicleElectricalControl.DrawWave();
            if (jili_SuperimposedAcVoltage != null)
                jili_SuperimposedAcVoltage.DrawWave();
            if (jili_PinInterruption != null)
                jili_PinInterruption.DrawWave();
            if (jili_ShortTermInterruption != null)
                jili_ShortTermInterruption.DrawWave();


            if (iso16750_LoadDump != null)
                iso16750_LoadDump.DrawWave();
            if (iso16750_LongTermOvervoltage != null)
                iso16750_LongTermOvervoltage.DrawWave();
            if (iso16750_TransientOvervoltage != null)
                iso16750_TransientOvervoltage.DrawWave();
            if (iso16750_DirectDcSupplyVoltage != null)
                iso16750_DirectDcSupplyVoltage.DrawWave();
            if (iso16750_MicroInterruption != null)
                iso16750_MicroInterruption.DrawWave();
            if (iso16750_ResetBehavior != null)
                iso16750_ResetBehavior.DrawWave();
            if (iso16750_SlowDecreAndIncreVolt != null)
                iso16750_SlowDecreAndIncreVolt.DrawWave();
            if (iso16750_OpenCircuit != null)
                iso16750_OpenCircuit.DrawWave();
            if (iso16750_ShortVoltageDrop != null)
                iso16750_ShortVoltageDrop.DrawWave();
            if (iso16750_ReversePolarity != null)
                iso16750_ReversePolarity.DrawWave();
            if (iso16750_StartProfile != null)
                iso16750_StartProfile.DrawWave();
            if (iso16750_SuperimposedAcVoltage != null)
                iso16750_SuperimposedAcVoltage.DrawWave();

            if (gb28046_LoadDump != null)
                gb28046_LoadDump.DrawWave();
            if (gb28046_PowerSupply != null)
                gb28046_PowerSupply.DrawWave();
            if (gb28046_ResetBehavior != null)
                gb28046_ResetBehavior.DrawWave();
            if (gb28046_SlowDecreAndIncreVolt != null)
                gb28046_SlowDecreAndIncreVolt.DrawWave();
            if (gb28046_ShortVoltageDrop != null)
                gb28046_ShortVoltageDrop.DrawWave();
            if (gb28046_LongTermOvervoltage != null)
                gb28046_LongTermOvervoltage.DrawWave();
            if (gb28046_StartProfile != null)
                gb28046_StartProfile.DrawWave();
            if (gb28046_SuperimposedAcVoltage != null)
                gb28046_SuperimposedAcVoltage.DrawWave();

            if (iso21780_LoadDump != null)
                iso21780_LoadDump.DrawWave();
            if (iso21780_LongTermOvervoltage != null)
                iso21780_LongTermOvervoltage.DrawWave();
            if (iso21780_ShortTimeOvervoltage != null)
                iso21780_ShortTimeOvervoltage.DrawWave();
            if (iso21780_NominalVoltageRange != null)
                iso21780_NominalVoltageRange.DrawWave();
            if (iso21780_MicroInterruption != null)
                iso21780_MicroInterruption.DrawWave();
            if (iso21780_ResetBehavior != null)
                iso21780_ResetBehavior.DrawWave();
            if (iso21780_SlowDecreAndIncreVolt != null)
                iso21780_SlowDecreAndIncreVolt.DrawWave();
            if (iso21780_TransitoryVoltageRange != null)
                iso21780_TransitoryVoltageRange.DrawWave();
            if (iso21780_OverVoltageWithConsumer != null)
                iso21780_OverVoltageWithConsumer.DrawWave();
            if (iso21780_StartProfile != null)
                iso21780_StartProfile.DrawWave();
            if (iso21780_SuperimposedAcVoltage != null)
                iso21780_SuperimposedAcVoltage.DrawWave();

            if (ford_CI210ContinuousPowerLineDisturbances != null)
                ford_CI210ContinuousPowerLineDisturbances.DrawWave();
            if (ford_CI220TransientDisturbances != null)
                ford_CI220TransientDisturbances.DrawWave();
            if (ford_M1CI220TransientDisturbances != null)
                ford_M1CI220TransientDisturbances.DrawWave();
            if (ford_CI222LoadDump != null)
                ford_CI222LoadDump.DrawWave();
            if (ford_CI230PowerCycling != null)
                ford_CI230PowerCycling.DrawWave();
            if (ford_CI250GroundVoltageImmunity != null)
                ford_CI250GroundVoltageImmunity.DrawWave();
            if (ford_CI260VoltageDropoutImmunity != null)
                ford_CI260VoltageDropoutImmunity.DrawWave();
            if (ford_V3CI260VoltageDropoutImmunity != null)
                ford_V3CI260VoltageDropoutImmunity.DrawWave();
            if (ford_V5CI260VoltageDropoutImmunity != null)
                ford_V5CI260VoltageDropoutImmunity.DrawWave();

            if (renault_TE02SlowDecreAndIncreVolt != null)
                renault_TE02SlowDecreAndIncreVolt.DrawWave();
            if (renault_TE03ResetBehavior != null)
                renault_TE03ResetBehavior.DrawWave();
            if (renault_TE04NonUsualVoltage != null)
                renault_TE04NonUsualVoltage.DrawWave();
            if (renault_IC03Pulse5b5c != null)
                renault_IC03Pulse5b5c.DrawWave();
            if (renault_IC04MicroInterruption != null)
                renault_IC04MicroInterruption.DrawWave();
            if (renault_IC05StartProfile != null)
                renault_IC05StartProfile.DrawWave();
            if (renault_IC06SuperimposedAcVoltage != null)
                renault_IC06SuperimposedAcVoltage.DrawWave();

            if (changAn_DCPowerSupply != null)
                changAn_DCPowerSupply.DrawWave();
            if (changAn_OverVoltage != null)
                changAn_OverVoltage.DrawWave();
            if (changAn_Pulse10a != null)
                changAn_Pulse10a.DrawWave();
            if (changAn_Pulse10b != null)
                changAn_Pulse10b.DrawWave();
            if (changAn_Pulse10c != null)
                changAn_Pulse10c.DrawWave();
            if (changAn_Pulse4a4d != null)
                changAn_Pulse4a4d.DrawWave();
            if (changAn_Pulse4e != null)
                changAn_Pulse4e.DrawWave();
            if (changAn_Pulse4f4k != null)
                changAn_Pulse4f4k.DrawWave();
            if (changAn_Pulse7a != null)
                changAn_Pulse7a.DrawWave();
            if (changAn_Pulse7b != null)
                changAn_Pulse7b.DrawWave();
            if (changAn_Pulse7c != null)
                changAn_Pulse7c.DrawWave();
            if (changAn_Pulse7d != null)
                changAn_Pulse7d.DrawWave();
            if (changAn_Pulse7e != null)
                changAn_Pulse7e.DrawWave();
            if (changAn_Pulse8a != null)
                changAn_Pulse8a.DrawWave();
            if (changAn_Pulse8b != null)
                changAn_Pulse8b.DrawWave();
            if (changAn_Pulse8c != null)
                changAn_Pulse8c.DrawWave();
            if (changAn_Pulse8d != null)
                changAn_Pulse8d.DrawWave();
            if (changAn_Pulse8e != null)
                changAn_Pulse8e.DrawWave();
            if (changAn_Pulse9a != null)
                changAn_Pulse9a.DrawWave();
            if (changAn_Pulse9b != null)
                changAn_Pulse9b.DrawWave();
            if (changAn_Pulse9c != null)
                changAn_Pulse9c.DrawWave();
            if (changAn_ReverseVoltage != null)
                changAn_ReverseVoltage.DrawWave();

            if (changCheng_LoadDump != null)
                changCheng_LoadDump.DrawWave();
            if (changCheng_LongTermOvervoltage != null)
                changCheng_LongTermOvervoltage.DrawWave();
            if (changCheng_ResetBehavior != null)
                changCheng_ResetBehavior.DrawWave();
            if (changCheng_ShortVoltageDrop != null)
                changCheng_ShortVoltageDrop.DrawWave();
            if (changCheng_SlowDecreAndIncreVolt != null)
                changCheng_SlowDecreAndIncreVolt.DrawWave();
            if (changCheng_StartProfile != null)
                changCheng_StartProfile.DrawWave();
            if (changCheng_StaticReversePolarity != null)
                changCheng_StaticReversePolarity.DrawWave();
            if (changCheng_DynamicReversePolarity != null)
                changCheng_DynamicReversePolarity.DrawWave();
            if (changCheng_SuperimposedAcVoltage != null)
                changCheng_SuperimposedAcVoltage.DrawWave();

            if (psa_EQIC01 != null)
                psa_EQIC01.DrawWave();
            if (psa_EQIC02Pulse2a != null)
                psa_EQIC02Pulse2a.DrawWave();
            if (psa_EQIC02Pulse3a3b != null)
                psa_EQIC02Pulse3a3b.DrawWave();
            if (psa_EQIC02 != null)
                psa_EQIC02.DrawWave();
            if (psa_EQIC03 != null)
                psa_EQIC03.DrawWave();
            if (psa_EQIC04 != null)
                psa_EQIC04.DrawWave();
            if (psa_EQIC05 != null)
                psa_EQIC05.DrawWave();
            if (psa_EQIC06 != null)
                psa_EQIC06.DrawWave();
            if (psa_EQIC10 != null)
                psa_EQIC10.DrawWave();
            if (psa_EQIC12_1 != null)
                psa_EQIC12_1.DrawWave();
            if (psa_EQIC12_2 != null)
                psa_EQIC12_2.DrawWave();
            if (psa_EQIC13 != null)
                psa_EQIC13.DrawWave();
            if (psa_EQTE01TmaxEF != null)
                psa_EQTE01TmaxEF.DrawWave();
            if (psa_EQTE01TminEF != null)
                psa_EQTE01TminEF.DrawWave();
            if (psa_EQTE02 != null)
                psa_EQTE02.DrawWave();
            if (psa_EQTE03 != null)
                psa_EQTE03.DrawWave();
            if (psa_EQTE04 != null)
                psa_EQTE04.DrawWave();
            if (psa_EQTE05 != null)
                psa_EQTE05.DrawWave();
            if (psa_EQTE06 != null)
                psa_EQTE06.DrawWave();
            if (psa_EQTE07 != null)
                psa_EQTE07.DrawWave();
            if (psa_EQTE08 != null)
                psa_EQTE08.DrawWave();

        }

        public void GetTestParms(ref structARBParms st, ref string strHwTest, ref Image img)
        {
            if (benz_PowerSupplyRange != null)
                benz_PowerSupplyRange.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_LongTermOvervoltage != null)
                benz_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_TransientOvervoltage != null)
                benz_TransientOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_JumpStart != null)
                benz_JumpStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_LoadDump != null)
                benz_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_TransientUndervoltage != null)
                benz_TransientUndervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_VoltDecreaseAndIncrease != null)
                benz_VoltDecreaseAndIncrease.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_StartPulsesColdStart != null)
                benz_StartPulsesColdStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_DynamicReversePolarity != null)
                benz_DynamicReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_StartPulsesHotStart != null)
                benz_StartPulsesHotStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_StaticReversePolarity != null)
                benz_StaticReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_ResetBehavior != null)
                benz_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            //if (benz_ResetBehavior != null)
            //    benz_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_SuperimposedAcVoltage != null)
                benz_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_PinInterruption != null)
                benz_PinInterruption.GetTestParms(ref st, ref strHwTest, ref img);
            if (benz_ShortTermInterruption != null)
                benz_ShortTermInterruption.GetTestParms(ref st, ref strHwTest, ref img);

            if (vw_LoadDump != null)
                vw_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_LongTermOvervoltage != null)
                vw_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_TransientOvervoltage != null)
                vw_TransientOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_JumpStart != null)
                vw_JumpStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_ResetBehavior != null)
                vw_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_SlowDecreAndIncreVolt != null)
                vw_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_SlowDecreQuickIncreVolt != null)
                vw_SlowDecreQuickIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_StartPulsesColdStart != null)
                vw_StartPulsesColdStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_TransientUndervoltage != null)
                vw_TransientUndervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_TransientUndervoltage03b != null)
                vw_TransientUndervoltage03b.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_DynamicReversePolarity != null)
                vw_DynamicReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_StartPulsesHotStart != null)
                vw_StartPulsesHotStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_StaticReversePolarity != null)
                vw_StaticReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_VehicleElectricalControl != null)
                vw_VehicleElectricalControl.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_SuperimposedAcVoltage != null)
                vw_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_PinInterruptions != null)
                vw_PinInterruptions.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_BriefInterruptions != null)
                vw_BriefInterruptions.GetTestParms(ref st, ref strHwTest, ref img);
            if (vw_QuiescentCurrentTest != null)
                vw_QuiescentCurrentTest.GetTestParms(ref st, ref strHwTest, ref img);

            if (bmw_LoadDump != null)
                bmw_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_LongTermOvervoltage != null)
                bmw_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_TransientOvervoltage != null)
                bmw_TransientOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_JumpStartFromZero != null)
                bmw_JumpStartFromZero.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_JumpStartFromNotZero != null)
                bmw_JumpStartFromNotZero.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_ResetBehavior != null)
                bmw_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_SlowDecreAndIncreVolt != null)
                bmw_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_SlowDecreQuickIncreVolt != null)
                bmw_SlowDecreQuickIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_StartPulsesColdStart != null)
                bmw_StartPulsesColdStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_TransientUndervoltage != null)
                bmw_TransientUndervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_TransientUndervoltage03b != null)
                bmw_TransientUndervoltage03b.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_DynamicReversePolarity != null)
                bmw_DynamicReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_StartPulsesHotStart != null)
                bmw_StartPulsesHotStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_StaticReversePolarity != null)
                bmw_StaticReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_VehicleElectricalControl != null)
                bmw_VehicleElectricalControl.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_SuperimposedAcVoltage != null)
                bmw_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_PinOpenCircuit != null)
                bmw_PinOpenCircuit.GetTestParms(ref st, ref strHwTest, ref img);
            if (bmw_ShortTermOpenCircuit != null)
                bmw_ShortTermOpenCircuit.GetTestParms(ref st, ref strHwTest, ref img);

            if (jili_LoadDump != null)
                jili_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_LongTermOvervoltage != null)
                jili_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_TransientOvervoltage != null)
                jili_TransientOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_JumpStart != null)
                jili_JumpStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_ResetBehavior != null)
                jili_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_SlowDecreAndIncreVolt != null)
                jili_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_SlowDecreQuickIncreVolt != null)
                jili_SlowDecreQuickIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_StartPulsesColdStart != null)
                jili_StartPulsesColdStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_TransientUndervoltage != null)
                jili_TransientUndervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_DynamicReversePolarity != null)
                jili_DynamicReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_StartPulsesHotStart != null)
                jili_StartPulsesHotStart.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_StaticReversePolarity != null)
                jili_StaticReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_VehicleElectricalControl != null)
                jili_VehicleElectricalControl.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_SuperimposedAcVoltage != null)
                jili_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_PinInterruption != null)
                jili_PinInterruption.GetTestParms(ref st, ref strHwTest, ref img);
            if (jili_ShortTermInterruption != null)
                jili_ShortTermInterruption.GetTestParms(ref st, ref strHwTest, ref img);

            if (iso16750_LoadDump != null)
                iso16750_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_LongTermOvervoltage != null)
                iso16750_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_TransientOvervoltage != null)
                iso16750_TransientOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_DirectDcSupplyVoltage != null)
                iso16750_DirectDcSupplyVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_MicroInterruption != null)
                iso16750_MicroInterruption.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_ResetBehavior != null)
                iso16750_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_SlowDecreAndIncreVolt != null)
                iso16750_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_OpenCircuit != null)
                iso16750_OpenCircuit.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_ShortVoltageDrop != null)
                iso16750_ShortVoltageDrop.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_ReversePolarity != null)
                iso16750_ReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_StartProfile != null)
                iso16750_StartProfile.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso16750_SuperimposedAcVoltage != null)
                iso16750_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);

            if (gb28046_LoadDump != null)
                gb28046_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_LongTermOvervoltage != null)
                gb28046_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_PowerSupply != null)
                gb28046_PowerSupply.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_ResetBehavior != null)
                gb28046_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_SlowDecreAndIncreVolt != null)
                gb28046_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_ShortVoltageDrop != null)
                gb28046_ShortVoltageDrop.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_StartProfile != null)
                gb28046_StartProfile.GetTestParms(ref st, ref strHwTest, ref img);
            if (gb28046_SuperimposedAcVoltage != null)
                gb28046_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);

            if (iso21780_LoadDump != null)
                iso21780_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_LongTermOvervoltage != null)
                iso21780_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_ShortTimeOvervoltage != null)
                iso21780_ShortTimeOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_NominalVoltageRange != null)
                iso21780_NominalVoltageRange.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_MicroInterruption != null)
                iso21780_MicroInterruption.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_ResetBehavior != null)
                iso21780_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_SlowDecreAndIncreVolt != null)
                iso21780_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_TransitoryVoltageRange != null)
                iso21780_TransitoryVoltageRange.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_OverVoltageWithConsumer != null)
                iso21780_OverVoltageWithConsumer.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_StartProfile != null)
                iso21780_StartProfile.GetTestParms(ref st, ref strHwTest, ref img);
            if (iso21780_SuperimposedAcVoltage != null)
                iso21780_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);

            if (ford_CI210ContinuousPowerLineDisturbances != null)
                ford_CI210ContinuousPowerLineDisturbances.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_CI220TransientDisturbances != null)
                ford_CI220TransientDisturbances.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_M1CI220TransientDisturbances != null)
                ford_M1CI220TransientDisturbances.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_CI222LoadDump != null)
                ford_CI222LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_CI230PowerCycling != null)
                ford_CI230PowerCycling.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_CI250GroundVoltageImmunity != null)
                ford_CI250GroundVoltageImmunity.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_CI260VoltageDropoutImmunity != null)
                ford_CI260VoltageDropoutImmunity.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_V3CI260VoltageDropoutImmunity != null)
                ford_V3CI260VoltageDropoutImmunity.GetTestParms(ref st, ref strHwTest, ref img);
            if (ford_V5CI260VoltageDropoutImmunity != null)
                ford_V5CI260VoltageDropoutImmunity.GetTestParms(ref st, ref strHwTest, ref img);

            if (renault_TE02SlowDecreAndIncreVolt != null)
                renault_TE02SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (renault_TE03ResetBehavior != null)
                renault_TE03ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (renault_TE04NonUsualVoltage != null)
                renault_TE04NonUsualVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (renault_IC03Pulse5b5c != null)
                renault_IC03Pulse5b5c.GetTestParms(ref st, ref strHwTest, ref img);
            if (renault_IC04MicroInterruption != null)
                renault_IC04MicroInterruption.GetTestParms(ref st, ref strHwTest, ref img);
            if (renault_IC05StartProfile != null)
                renault_IC05StartProfile.GetTestParms(ref st, ref strHwTest, ref img);
            if (renault_IC06SuperimposedAcVoltage != null)
                renault_IC06SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);

            if (changAn_DCPowerSupply != null)
                changAn_DCPowerSupply.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_OverVoltage != null)
                changAn_OverVoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse10a != null)
                changAn_Pulse10a.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse10b != null)
                changAn_Pulse10b.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse10c != null)
                changAn_Pulse10c.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse4a4d != null)
                changAn_Pulse4a4d.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse4e != null)
                changAn_Pulse4e.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse4f4k != null)
                changAn_Pulse4f4k.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse7a != null)
                changAn_Pulse7a.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse7b != null)
                changAn_Pulse7b.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse7c != null)
                changAn_Pulse7c.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse7d != null)
                changAn_Pulse7d.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse7e != null)
                changAn_Pulse7e.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse8a != null)
                changAn_Pulse8a.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse8b != null)
                changAn_Pulse8b.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse8c != null)
                changAn_Pulse8c.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse8d != null)
                changAn_Pulse8d.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse8e != null)
                changAn_Pulse8e.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse9a != null)
                changAn_Pulse9a.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse9b != null)
                changAn_Pulse9b.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_Pulse9c != null)
                changAn_Pulse9c.GetTestParms(ref st, ref strHwTest, ref img);
            if (changAn_ReverseVoltage != null)
                changAn_ReverseVoltage.GetTestParms(ref st, ref strHwTest, ref img);


            if (changCheng_LoadDump != null)
                changCheng_LoadDump.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_LongTermOvervoltage != null)
                changCheng_LongTermOvervoltage.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_ResetBehavior != null)
                changCheng_ResetBehavior.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_ShortVoltageDrop != null)
                changCheng_ShortVoltageDrop.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_SlowDecreAndIncreVolt != null)
                changCheng_SlowDecreAndIncreVolt.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_StartProfile != null)
                changCheng_StartProfile.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_StaticReversePolarity != null)
                changCheng_StaticReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_DynamicReversePolarity != null)
                changCheng_DynamicReversePolarity.GetTestParms(ref st, ref strHwTest, ref img);
            if (changCheng_SuperimposedAcVoltage != null)
                changCheng_SuperimposedAcVoltage.GetTestParms(ref st, ref strHwTest, ref img);

            if (psa_EQIC01 != null)
                psa_EQIC01.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC02Pulse2a != null)
                psa_EQIC02Pulse2a.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC02Pulse3a3b != null)
                psa_EQIC02Pulse3a3b.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC02 != null)
                psa_EQIC02.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC03 != null)
                psa_EQIC03.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC04 != null)
                psa_EQIC04.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC05 != null)
                psa_EQIC05.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC06 != null)
                psa_EQIC06.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC10 != null)
                psa_EQIC10.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC12_1 != null)
                psa_EQIC12_1.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC12_2 != null)
                psa_EQIC12_2.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQIC13 != null)
                psa_EQIC13.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE01TmaxEF != null)
                psa_EQTE01TmaxEF.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE01TminEF != null)
                psa_EQTE01TminEF.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE02 != null)
                psa_EQTE02.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE03 != null)
                psa_EQTE03.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE04 != null)
                psa_EQTE04.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE05 != null)
                psa_EQTE05.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE06 != null)
                psa_EQTE06.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE07 != null)
                psa_EQTE07.GetTestParms(ref st, ref strHwTest, ref img);
            if (psa_EQTE08 != null)
                psa_EQTE08.GetTestParms(ref st, ref strHwTest, ref img);
     
        }

        public bool GetCalParms( string strDir, ref structARBParms stARBParms, ref string strHwCal,
                                ref ArrayList alOscCalParms, ref Image img)
        {
            if (!Directory.Exists(strDir))
                Directory.CreateDirectory(strDir);

            if (benz_PowerSupplyRange != null)
                return benz_PowerSupplyRange.GetCalParms( strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_LongTermOvervoltage != null)
                return benz_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_TransientOvervoltage != null)
                return benz_TransientOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_JumpStart != null)
                return benz_JumpStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_LoadDump != null)
                return benz_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_TransientUndervoltage != null)
                return benz_TransientUndervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_VoltDecreaseAndIncrease != null)
                return benz_VoltDecreaseAndIncrease.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_StartPulsesColdStart != null)
                return benz_StartPulsesColdStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_DynamicReversePolarity != null)
                return benz_DynamicReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_StartPulsesHotStart != null)
                return benz_StartPulsesHotStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_StaticReversePolarity != null)
                return benz_StaticReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_ResetBehavior != null)
                return benz_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_SuperimposedAcVoltage != null)
                return benz_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_PinInterruption != null)
                return benz_PinInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (benz_ShortTermInterruption != null)
                return benz_ShortTermInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (vw_LoadDump != null)
                return vw_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_LongTermOvervoltage != null)
                return vw_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_TransientOvervoltage != null)
                return vw_TransientOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_JumpStart != null)
                return vw_JumpStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_ResetBehavior != null)
                return vw_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_SlowDecreAndIncreVolt != null)
                return vw_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_SlowDecreQuickIncreVolt != null)
                return vw_SlowDecreQuickIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_StartPulsesColdStart != null)
                return vw_StartPulsesColdStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_TransientUndervoltage != null)
                return vw_TransientUndervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_TransientUndervoltage03b != null)
                return vw_TransientUndervoltage03b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_DynamicReversePolarity != null)
                return vw_DynamicReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_StartPulsesHotStart != null)
                return vw_StartPulsesHotStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_StaticReversePolarity != null)
                return vw_StaticReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_VehicleElectricalControl != null)
                return vw_VehicleElectricalControl.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_SuperimposedAcVoltage != null)
                return vw_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_PinInterruptions != null)
                return vw_PinInterruptions.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_BriefInterruptions != null)
                return vw_BriefInterruptions.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (vw_QuiescentCurrentTest != null)
                return vw_QuiescentCurrentTest.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (bmw_LoadDump != null)
                return bmw_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_LongTermOvervoltage != null)
                return bmw_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_TransientOvervoltage != null)
                return bmw_TransientOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (bmw_JumpStartFromZero != null)
                return bmw_JumpStartFromZero.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_JumpStartFromNotZero != null)
                return bmw_JumpStartFromNotZero.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_ResetBehavior != null)
                return bmw_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_SlowDecreAndIncreVolt != null)
                return bmw_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_SlowDecreQuickIncreVolt != null)
                return bmw_SlowDecreQuickIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_StartPulsesColdStart != null)
                return bmw_StartPulsesColdStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_TransientUndervoltage != null)
                return bmw_TransientUndervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_TransientUndervoltage03b != null)
                return bmw_TransientUndervoltage03b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_DynamicReversePolarity != null)
                return bmw_DynamicReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_StartPulsesHotStart != null)
                return bmw_StartPulsesHotStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_StaticReversePolarity != null)
                return bmw_StaticReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_VehicleElectricalControl != null)
                return bmw_VehicleElectricalControl.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_SuperimposedAcVoltage != null)
                return bmw_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_PinOpenCircuit != null)
                return bmw_PinOpenCircuit.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (bmw_ShortTermOpenCircuit != null)
                return bmw_ShortTermOpenCircuit.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (jili_LoadDump != null)
                return jili_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_LongTermOvervoltage != null)
                return jili_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_TransientOvervoltage != null)
                return jili_TransientOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_JumpStart != null)
                return jili_JumpStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_ResetBehavior != null)
                return jili_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_SlowDecreAndIncreVolt != null)
                return jili_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_SlowDecreQuickIncreVolt != null)
                return jili_SlowDecreQuickIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_StartPulsesColdStart != null)
                return jili_StartPulsesColdStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_TransientUndervoltage != null)
                return jili_TransientUndervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_DynamicReversePolarity != null)
                return jili_DynamicReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_StartPulsesHotStart != null)
                return jili_StartPulsesHotStart.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_StaticReversePolarity != null)
                return jili_StaticReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_VehicleElectricalControl != null)
                return jili_VehicleElectricalControl.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_SuperimposedAcVoltage != null)
                return jili_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_PinInterruption != null)
                return jili_PinInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (jili_ShortTermInterruption != null)
                return jili_ShortTermInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);


            if (iso16750_LoadDump != null)
                return iso16750_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_LongTermOvervoltage != null)
                return iso16750_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_TransientOvervoltage != null)
                return iso16750_TransientOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_DirectDcSupplyVoltage != null)
                return iso16750_DirectDcSupplyVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_MicroInterruption != null)
                return iso16750_MicroInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_ResetBehavior != null)
                return iso16750_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_SlowDecreAndIncreVolt != null)
                return iso16750_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_OpenCircuit != null)
                return iso16750_OpenCircuit.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_ShortVoltageDrop != null)
                return iso16750_ShortVoltageDrop.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_ReversePolarity != null)
                return iso16750_ReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_StartProfile != null)
                return iso16750_StartProfile.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso16750_SuperimposedAcVoltage != null)
                return iso16750_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (gb28046_LoadDump != null)
                return gb28046_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_LongTermOvervoltage != null)
                return gb28046_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_ResetBehavior != null)
                return gb28046_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_SlowDecreAndIncreVolt != null)
                return gb28046_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_ShortVoltageDrop != null)
                return gb28046_ShortVoltageDrop.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_PowerSupply != null)
                return gb28046_PowerSupply.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_StartProfile != null)
                return gb28046_StartProfile.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (gb28046_SuperimposedAcVoltage != null)
                return gb28046_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (iso21780_LoadDump != null)
                return iso21780_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_LongTermOvervoltage != null)
                return iso21780_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_ShortTimeOvervoltage != null)
                return iso21780_ShortTimeOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_NominalVoltageRange != null)
                return iso21780_NominalVoltageRange.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_MicroInterruption != null)
                return iso21780_MicroInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_ResetBehavior != null)
                return iso21780_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_SlowDecreAndIncreVolt != null)
                return iso21780_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_TransitoryVoltageRange != null)
                return iso21780_TransitoryVoltageRange.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_OverVoltageWithConsumer != null)
                return iso21780_OverVoltageWithConsumer.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_StartProfile != null)
                return iso21780_StartProfile.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (iso21780_SuperimposedAcVoltage != null)
                return iso21780_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (ford_CI210ContinuousPowerLineDisturbances != null)
                return ford_CI210ContinuousPowerLineDisturbances.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_CI220TransientDisturbances != null)
                return ford_CI220TransientDisturbances.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_M1CI220TransientDisturbances != null)
                return ford_M1CI220TransientDisturbances.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_CI222LoadDump != null)
                return ford_CI222LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_CI230PowerCycling != null)
                return ford_CI230PowerCycling.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_CI250GroundVoltageImmunity != null)
                return ford_CI250GroundVoltageImmunity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_CI260VoltageDropoutImmunity != null)
                return ford_CI260VoltageDropoutImmunity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_V3CI260VoltageDropoutImmunity != null)
                return ford_V3CI260VoltageDropoutImmunity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (ford_V5CI260VoltageDropoutImmunity != null)
                return ford_V5CI260VoltageDropoutImmunity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (renault_TE02SlowDecreAndIncreVolt != null)
                return renault_TE02SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (renault_TE03ResetBehavior != null)
                return renault_TE03ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (renault_TE04NonUsualVoltage != null)
                return renault_TE04NonUsualVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (renault_IC03Pulse5b5c != null)
                return renault_IC03Pulse5b5c.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (renault_IC04MicroInterruption != null)
                return renault_IC04MicroInterruption.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (renault_IC05StartProfile != null)
                return renault_IC05StartProfile.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (renault_IC06SuperimposedAcVoltage != null)
                return renault_IC06SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (changAn_DCPowerSupply != null)
                return changAn_DCPowerSupply.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_OverVoltage != null)
                return changAn_OverVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse10a != null)
                return changAn_Pulse10a.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse10b != null)
                return changAn_Pulse10b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse10c != null)
                return changAn_Pulse10c.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse4a4d != null)
                return changAn_Pulse4a4d.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse4e != null)
                return changAn_Pulse4e.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse4f4k != null)
                return changAn_Pulse4f4k.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse7a != null)
                return changAn_Pulse7a.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse7b != null)
                return changAn_Pulse7b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse7c != null)
                return changAn_Pulse7c.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse7d != null)
                return changAn_Pulse7d.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse7e != null)
                return changAn_Pulse7e.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse8a != null)
                return changAn_Pulse8a.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse8b != null)
                return changAn_Pulse8b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse8c != null)
                return changAn_Pulse8c.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse8d != null)
                return changAn_Pulse8d.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse8e != null)
                return changAn_Pulse9a.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse9a != null)
                return changAn_Pulse9a.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse9b != null)
                return changAn_Pulse9b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_Pulse9c != null)
                return changAn_Pulse9c.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changAn_ReverseVoltage != null)
                return changAn_ReverseVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (changCheng_LoadDump != null)
                return changCheng_LoadDump.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_LongTermOvervoltage != null)
                return changCheng_LongTermOvervoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_ResetBehavior != null)
                return changCheng_ResetBehavior.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_ShortVoltageDrop != null)
                return changCheng_ShortVoltageDrop.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_SlowDecreAndIncreVolt != null)
                return changCheng_SlowDecreAndIncreVolt.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_StartProfile != null)
                return changCheng_StartProfile.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_StaticReversePolarity != null)
                return changCheng_StaticReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_DynamicReversePolarity != null)
                return changCheng_DynamicReversePolarity.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (changCheng_SuperimposedAcVoltage != null)
                return changCheng_SuperimposedAcVoltage.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);

            if (psa_EQIC01 != null)
                return psa_EQIC01.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC02Pulse2a != null)
                return psa_EQIC02Pulse2a.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC02Pulse3a3b != null)
                return psa_EQIC02Pulse3a3b.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC02 != null)
                return psa_EQIC02.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC03 != null)
                return psa_EQIC03.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC04 != null)
                return psa_EQIC04.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC05 != null)
                return psa_EQIC05.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC06 != null)
                return psa_EQIC06.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC10 != null)
                return psa_EQIC10.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC12_1 != null)
                return psa_EQIC12_1.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC12_2 != null)
                return psa_EQIC12_2.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQIC13 != null)
                return psa_EQIC13.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE01TmaxEF != null)
                return psa_EQTE01TmaxEF.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE01TminEF != null)
                return psa_EQTE01TminEF.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE02 != null)
                return psa_EQTE02.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE03 != null)
                return psa_EQTE03.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE04 != null)
                return psa_EQTE04.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE05 != null)
                return psa_EQTE05.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE06 != null)
                return psa_EQTE06.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE07 != null)
                return psa_EQTE07.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            if (psa_EQTE08 != null)
                return psa_EQTE08.GetCalParms(strDir, ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
            return false;
        }

        public Panel GetPanel()
        {
            if (benz_PowerSupplyRange != null)
                return benz_PowerSupplyRange.GetPanel();
            if (benz_LongTermOvervoltage != null)
                return benz_LongTermOvervoltage.GetPanel();
            if (benz_TransientOvervoltage != null)
                return benz_TransientOvervoltage.GetPanel();
            if (benz_JumpStart != null)
                return benz_JumpStart.GetPanel();
            if (benz_LoadDump != null)
                return benz_LoadDump.GetPanel();
            if (benz_TransientUndervoltage != null)
                return benz_TransientUndervoltage.GetPanel();
            if (benz_VoltDecreaseAndIncrease != null)
                return benz_VoltDecreaseAndIncrease.GetPanel();
            if (benz_StartPulsesColdStart != null)
                return benz_StartPulsesColdStart.GetPanel();
            if (benz_DynamicReversePolarity != null)
                return benz_DynamicReversePolarity.GetPanel();
            if (benz_StartPulsesHotStart != null)
                return benz_StartPulsesHotStart.GetPanel();
            if (benz_StaticReversePolarity != null)
                return benz_StaticReversePolarity.GetPanel();
            if (benz_ResetBehavior != null)
                return benz_ResetBehavior.GetPanel();
            if (benz_SuperimposedAcVoltage != null)
                return benz_SuperimposedAcVoltage.GetPanel();
            if (benz_PinInterruption != null)
                return benz_PinInterruption.GetPanel();
            if (benz_ShortTermInterruption != null)
                return benz_ShortTermInterruption.GetPanel();

            if (vw_LoadDump != null)
                return vw_LoadDump.GetPanel();
            if (vw_LongTermOvervoltage != null)
                return vw_LongTermOvervoltage.GetPanel();
            if (vw_TransientOvervoltage != null)
                return vw_TransientOvervoltage.GetPanel();
            if (vw_JumpStart != null)
                return vw_JumpStart.GetPanel();
            if (vw_ResetBehavior != null)
                return vw_ResetBehavior.GetPanel();
            if (vw_SlowDecreAndIncreVolt != null)
                return vw_SlowDecreAndIncreVolt.GetPanel();
            if (vw_SlowDecreQuickIncreVolt != null)
                return vw_SlowDecreQuickIncreVolt.GetPanel();
            if (vw_StartPulsesColdStart != null)
                return vw_StartPulsesColdStart.GetPanel();
            if (vw_TransientUndervoltage != null)
                return vw_TransientUndervoltage.GetPanel();
            if (vw_TransientUndervoltage03b != null)
                return vw_TransientUndervoltage03b.GetPanel();
            if (vw_DynamicReversePolarity != null)
                return vw_DynamicReversePolarity.GetPanel();
            if (vw_StartPulsesHotStart != null)
                return vw_StartPulsesHotStart.GetPanel();
            if (vw_StaticReversePolarity != null)
                return vw_StaticReversePolarity.GetPanel();
            if (vw_VehicleElectricalControl != null)
                return vw_VehicleElectricalControl.GetPanel();
            if (vw_SuperimposedAcVoltage != null)
                return vw_SuperimposedAcVoltage.GetPanel();
            if (vw_PinInterruptions != null)
                return vw_PinInterruptions.GetPanel();
            if (vw_BriefInterruptions != null)
                return vw_BriefInterruptions.GetPanel();
            if (vw_BriefInterruptions != null)
                return vw_BriefInterruptions.GetPanel();
            if (vw_QuiescentCurrentTest != null)
                return vw_QuiescentCurrentTest.GetPanel();

            if (bmw_LoadDump != null)
                return bmw_LoadDump.GetPanel();
            if (bmw_LongTermOvervoltage != null)
                return bmw_LongTermOvervoltage.GetPanel();
            if (bmw_TransientOvervoltage != null)
                return bmw_TransientOvervoltage.GetPanel();
            if (bmw_JumpStartFromZero != null)
                return bmw_JumpStartFromZero.GetPanel();
            if (bmw_JumpStartFromNotZero != null)
                return bmw_JumpStartFromNotZero.GetPanel();
            if (bmw_ResetBehavior != null)
                return bmw_ResetBehavior.GetPanel();
            if (bmw_SlowDecreAndIncreVolt != null)
                return bmw_SlowDecreAndIncreVolt.GetPanel();
            if (bmw_SlowDecreQuickIncreVolt != null)
                return bmw_SlowDecreQuickIncreVolt.GetPanel();
            if (bmw_StartPulsesColdStart != null)
                return bmw_StartPulsesColdStart.GetPanel();
            if (bmw_TransientUndervoltage != null)
                return bmw_TransientUndervoltage.GetPanel();
            if (bmw_TransientUndervoltage03b != null)
                return bmw_TransientUndervoltage03b.GetPanel();
            if (bmw_DynamicReversePolarity != null)
                return bmw_DynamicReversePolarity.GetPanel();
            if (bmw_StartPulsesHotStart != null)
                return bmw_StartPulsesHotStart.GetPanel();
            if (bmw_StaticReversePolarity != null)
                return bmw_StaticReversePolarity.GetPanel();
            if (bmw_VehicleElectricalControl != null)
                return bmw_VehicleElectricalControl.GetPanel();
            if (bmw_SuperimposedAcVoltage != null)
                return bmw_SuperimposedAcVoltage.GetPanel();
            if (bmw_PinOpenCircuit != null)
                return bmw_PinOpenCircuit.GetPanel();
            if (bmw_ShortTermOpenCircuit != null)
                return bmw_ShortTermOpenCircuit.GetPanel();

            if (jili_LoadDump != null)
                return jili_LoadDump.GetPanel();
            if (jili_LongTermOvervoltage != null)
                return jili_LongTermOvervoltage.GetPanel();
            if (jili_TransientOvervoltage != null)
                return jili_TransientOvervoltage.GetPanel();
            if (jili_JumpStart != null)
                return jili_JumpStart.GetPanel();
            if (jili_ResetBehavior != null)
                return jili_ResetBehavior.GetPanel();
            if (jili_SlowDecreAndIncreVolt != null)
                return jili_SlowDecreAndIncreVolt.GetPanel();
            if (jili_SlowDecreQuickIncreVolt != null)
                return jili_SlowDecreQuickIncreVolt.GetPanel();
            if (jili_StartPulsesColdStart != null)
                return jili_StartPulsesColdStart.GetPanel();
            if (jili_TransientUndervoltage != null)
                return jili_TransientUndervoltage.GetPanel();
            if (jili_DynamicReversePolarity != null)
                return jili_DynamicReversePolarity.GetPanel();
            if (jili_StartPulsesHotStart != null)
                return jili_StartPulsesHotStart.GetPanel();
            if (jili_StaticReversePolarity != null)
                return jili_StaticReversePolarity.GetPanel();
            if (jili_VehicleElectricalControl != null)
                return jili_VehicleElectricalControl.GetPanel();
            if (jili_SuperimposedAcVoltage != null)
                return jili_SuperimposedAcVoltage.GetPanel();
            if (jili_PinInterruption != null)
                return jili_PinInterruption.GetPanel();
            if (jili_ShortTermInterruption != null)
                return jili_ShortTermInterruption.GetPanel();


            if (iso16750_LoadDump != null)
                return iso16750_LoadDump.GetPanel();
            if (iso16750_LongTermOvervoltage != null)
                return iso16750_LongTermOvervoltage.GetPanel();
            if (iso16750_TransientOvervoltage != null)
                return iso16750_TransientOvervoltage.GetPanel();
            if (iso16750_DirectDcSupplyVoltage != null)
                return iso16750_DirectDcSupplyVoltage.GetPanel();
            if (iso16750_MicroInterruption != null)
                return iso16750_MicroInterruption.GetPanel();
            if (iso16750_ResetBehavior != null)
                return iso16750_ResetBehavior.GetPanel();
            if (iso16750_SlowDecreAndIncreVolt != null)
                return iso16750_SlowDecreAndIncreVolt.GetPanel();
            if (iso16750_OpenCircuit != null)
                return iso16750_OpenCircuit.GetPanel();
            if (iso16750_ShortVoltageDrop != null)
                return iso16750_ShortVoltageDrop.GetPanel();
            if (iso16750_ReversePolarity != null)
                return iso16750_ReversePolarity.GetPanel();
            if (iso16750_StartProfile != null)
                return iso16750_StartProfile.GetPanel();
            if (iso16750_SuperimposedAcVoltage != null)
                return iso16750_SuperimposedAcVoltage.GetPanel();

            if (gb28046_LoadDump != null)
                return gb28046_LoadDump.GetPanel();
            if (gb28046_LongTermOvervoltage != null)
                return gb28046_LongTermOvervoltage.GetPanel();
            if (gb28046_PowerSupply != null)
                return gb28046_PowerSupply.GetPanel();
            if (gb28046_ResetBehavior != null)
                return gb28046_ResetBehavior.GetPanel();
            if (gb28046_SlowDecreAndIncreVolt != null)
                return gb28046_SlowDecreAndIncreVolt.GetPanel();
            if (gb28046_ShortVoltageDrop != null)
                return gb28046_ShortVoltageDrop.GetPanel();
            if (gb28046_StartProfile != null)
                return gb28046_StartProfile.GetPanel();
            if (gb28046_SuperimposedAcVoltage != null)
                return gb28046_SuperimposedAcVoltage.GetPanel();

            if (iso21780_LoadDump != null)
                return iso21780_LoadDump.GetPanel();
            if (iso21780_LongTermOvervoltage != null)
                return iso21780_LongTermOvervoltage.GetPanel();
            if (iso21780_ShortTimeOvervoltage != null)
                return iso21780_ShortTimeOvervoltage.GetPanel();
            if (iso21780_NominalVoltageRange != null)
                return iso21780_NominalVoltageRange.GetPanel();
            if (iso21780_MicroInterruption != null)
                return iso21780_MicroInterruption.GetPanel();
            if (iso21780_ResetBehavior != null)
                return iso21780_ResetBehavior.GetPanel();
            if (iso21780_SlowDecreAndIncreVolt != null)
                return iso21780_SlowDecreAndIncreVolt.GetPanel();
            if (iso21780_TransitoryVoltageRange != null)
                return iso21780_TransitoryVoltageRange.GetPanel();
            if (iso21780_OverVoltageWithConsumer != null)
                return iso21780_OverVoltageWithConsumer.GetPanel();
            if (iso21780_StartProfile != null)
                return iso21780_StartProfile.GetPanel();
            if (iso21780_SuperimposedAcVoltage != null)
                return iso21780_SuperimposedAcVoltage.GetPanel();

            if (ford_CI210ContinuousPowerLineDisturbances != null)
                return ford_CI210ContinuousPowerLineDisturbances.GetPanel();
            if (ford_CI220TransientDisturbances != null)
                return ford_CI220TransientDisturbances.GetPanel();
            if (ford_M1CI220TransientDisturbances != null)
                return ford_M1CI220TransientDisturbances.GetPanel();
            if (ford_CI222LoadDump != null)
                return ford_CI222LoadDump.GetPanel();
            if (ford_CI230PowerCycling != null)
                return ford_CI230PowerCycling.GetPanel();
            if (ford_CI250GroundVoltageImmunity != null)
                return ford_CI250GroundVoltageImmunity.GetPanel();
            if (ford_CI260VoltageDropoutImmunity != null)
                return ford_CI260VoltageDropoutImmunity.GetPanel();
            if (ford_V3CI260VoltageDropoutImmunity != null)
                return ford_V3CI260VoltageDropoutImmunity.GetPanel();
            if (ford_V5CI260VoltageDropoutImmunity != null)
                return ford_V5CI260VoltageDropoutImmunity.GetPanel();

            if (renault_TE02SlowDecreAndIncreVolt != null)
                return renault_TE02SlowDecreAndIncreVolt.GetPanel();
            if (renault_TE03ResetBehavior != null)
                return renault_TE03ResetBehavior.GetPanel();
            if (renault_TE04NonUsualVoltage != null)
                return renault_TE04NonUsualVoltage.GetPanel();
            if (renault_IC03Pulse5b5c != null)
                return renault_IC03Pulse5b5c.GetPanel();
            if (renault_IC05StartProfile != null)
                return renault_IC05StartProfile.GetPanel();
            if (renault_IC04MicroInterruption != null)
                return renault_IC04MicroInterruption.GetPanel();
            if (renault_IC06SuperimposedAcVoltage != null)
                return renault_IC06SuperimposedAcVoltage.GetPanel();

            if (changAn_DCPowerSupply != null)
                return changAn_DCPowerSupply.GetPanel();
            if (changAn_OverVoltage != null)
                return changAn_OverVoltage.GetPanel();
            if (changAn_Pulse10a != null)
                return changAn_Pulse10a.GetPanel();
            if (changAn_Pulse10b != null)
                return changAn_Pulse10b.GetPanel();
            if (changAn_Pulse10c != null)
                return changAn_Pulse10c.GetPanel();
            if (changAn_Pulse4a4d != null)
                return changAn_Pulse4a4d.GetPanel();
            if (changAn_Pulse4e != null)
                return changAn_Pulse4e.GetPanel();
            if (changAn_Pulse4f4k != null)
                return changAn_Pulse4f4k.GetPanel();
            if (changAn_Pulse7a != null)
                return changAn_Pulse7a.GetPanel();
            if (changAn_Pulse7b != null)
                return changAn_Pulse7b.GetPanel();
            if (changAn_Pulse7c != null)
                return changAn_Pulse7c.GetPanel();
            if (changAn_Pulse7d != null)
                return changAn_Pulse7d.GetPanel();
            if (changAn_Pulse7e != null)
                return changAn_Pulse7e.GetPanel();
            if (changAn_Pulse8a != null)
                return changAn_Pulse8a.GetPanel();
            if (changAn_Pulse8b != null)
                return changAn_Pulse8b.GetPanel();
            if (changAn_Pulse8c != null)
                return changAn_Pulse8c.GetPanel();
            if (changAn_Pulse8d != null)
                return changAn_Pulse8d.GetPanel();
            if (changAn_Pulse8e != null)
                return changAn_Pulse8e.GetPanel();
            if (changAn_Pulse9a != null)
                return changAn_Pulse9a.GetPanel();
            if (changAn_Pulse9b != null)
                return changAn_Pulse9b.GetPanel();
            if (changAn_Pulse9c != null)
                return changAn_Pulse9c.GetPanel();
            if (changAn_ReverseVoltage != null)
                return changAn_ReverseVoltage.GetPanel();

            if (changCheng_LoadDump != null)
                return changCheng_LoadDump.GetPanel();
            if (changCheng_LongTermOvervoltage != null)
                return changCheng_LongTermOvervoltage.GetPanel();
            if (changCheng_ResetBehavior != null)
                return changCheng_ResetBehavior.GetPanel();
            if (changCheng_ShortVoltageDrop != null)
                return changCheng_ShortVoltageDrop.GetPanel();
            if (changCheng_SlowDecreAndIncreVolt != null)
                return changCheng_SlowDecreAndIncreVolt.GetPanel();
            if (changCheng_StartProfile != null)
                return changCheng_StartProfile.GetPanel();
            if (changCheng_StaticReversePolarity != null)
                return changCheng_StaticReversePolarity.GetPanel();
            if (changCheng_DynamicReversePolarity != null)
                return changCheng_DynamicReversePolarity.GetPanel();
            if (changCheng_SuperimposedAcVoltage != null)
                return changCheng_SuperimposedAcVoltage.GetPanel();

            if (psa_EQIC01 != null)
                return psa_EQIC01.GetPanel();
            if (psa_EQIC02Pulse2a != null)
                return psa_EQIC02Pulse2a.GetPanel();
            if (psa_EQIC02Pulse3a3b != null)
                return psa_EQIC02Pulse3a3b.GetPanel();
            if (psa_EQIC02 != null)
                return psa_EQIC02.GetPanel();
            if (psa_EQIC03 != null)
                return psa_EQIC03.GetPanel();
            if (psa_EQIC04 != null)
                return psa_EQIC04.GetPanel();
            if (psa_EQIC05 != null)
                return psa_EQIC05.GetPanel();
            if (psa_EQIC06 != null)
                return psa_EQIC06.GetPanel();
            if (psa_EQIC10 != null)
                return psa_EQIC10.GetPanel();
            if (psa_EQIC12_1 != null)
                return psa_EQIC12_1.GetPanel();
            if (psa_EQIC12_2 != null)
                return psa_EQIC12_2.GetPanel();
            if (psa_EQIC13 != null)
                return psa_EQIC13.GetPanel();
            if (psa_EQTE01TmaxEF != null)
                return psa_EQTE01TmaxEF.GetPanel();
            if (psa_EQTE01TminEF != null)
                return psa_EQTE01TminEF.GetPanel();
            if (psa_EQTE02 != null)
                return psa_EQTE02.GetPanel();
            if (psa_EQTE03 != null)
                return psa_EQTE03.GetPanel();
            if (psa_EQTE04 != null)
                return psa_EQTE04.GetPanel();
            if (psa_EQTE05 != null)
                return psa_EQTE05.GetPanel();
            if (psa_EQTE06 != null)
                return psa_EQTE06.GetPanel();
            if (psa_EQTE07 != null)
                return psa_EQTE07.GetPanel();
            if (psa_EQTE08 != null)
                return psa_EQTE08.GetPanel();

            return null;
        }

        public void Start()
        {
            if (ford_CI210ContinuousPowerLineDisturbances != null)
                ford_CI210ContinuousPowerLineDisturbances.Start();
            if (psa_EQIC06 != null)
                psa_EQIC06.Start();
        }

        public void Start(SgIf sgif)
        {
            if (changAn_Pulse7c != null)
                changAn_Pulse7c.Start(sgif);
            if (changAn_Pulse7d != null)
                changAn_Pulse7d.Start(sgif);
            if (bmw_ShortTermOpenCircuit != null)
                bmw_ShortTermOpenCircuit.Start(sgif);
            if (benz_ShortTermInterruption != null)
                benz_ShortTermInterruption.Start(sgif);
            if (vw_BriefInterruptions != null)
                vw_BriefInterruptions.Start(sgif);
            if (jili_ShortTermInterruption != null)
                jili_ShortTermInterruption.Start(sgif);
            if (iso16750_MicroInterruption != null)
                iso16750_MicroInterruption.Start(sgif);
            if (iso21780_MicroInterruption != null)
                iso21780_MicroInterruption.Start(sgif);
            //if (vw_QuiescentCurrentTest != null)
            //    vw_QuiescentCurrentTest.Start(sgif);
            
        }

        public void Stop()
        {
            if (ford_CI210ContinuousPowerLineDisturbances != null)
                ford_CI210ContinuousPowerLineDisturbances.Stop();
            if (psa_EQIC06 != null)
                psa_EQIC06.Stop();
            if (changAn_Pulse7c != null)
                changAn_Pulse7c.Stop();
            if (changAn_Pulse7d != null)
                changAn_Pulse7d.Stop();
            if (bmw_ShortTermOpenCircuit != null)
                bmw_ShortTermOpenCircuit.Stop();
            if (benz_ShortTermInterruption != null)
                benz_ShortTermInterruption.Stop();
            if (vw_BriefInterruptions != null)
                vw_BriefInterruptions.Stop();
            if (jili_ShortTermInterruption != null)
                jili_ShortTermInterruption.Stop();
            if (iso16750_MicroInterruption != null)
                iso16750_MicroInterruption.Stop();
            if (iso21780_MicroInterruption != null)
                iso21780_MicroInterruption.Stop();
            //if (vw_QuiescentCurrentTest != null)
            //    vw_QuiescentCurrentTest.Stop();
        }

        bool isFinished;

        public void Finish()
        {
            isFinished = true;
        }

        public bool IsTestDone()
        {
            return isFinished;
        }
    }
}