using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using LFILAB.Devices;
using LFILAB.CustomWaveForms;
using LFILAB.WaveForms;
using LFILAB.HwSetup;

namespace LFILAB
{
    public partial class NavigateForm : Form
    {
        MainForm m_mf;

        LimitLineForm llf;
        CorrectionTableForm ctf;

        AmplifierForm Amplifier;
        SignalGeneratorForm SignalGenerator;
        OcsilloscopeForm Oscilloscope;
        CurrentProbeForm currentProbe;
        VoltageProbeForm voltageProbe;
        VoltageMeterForm voltageMeter;
        WarmBoxForm warmBox;
      
        WaveForm benz_PowerSupplyRange;
        WaveForm benz_LongTermOvervoltage;
        WaveForm benz_TransientOvervoltage;
        WaveForm benz_JumpStart;
        WaveForm benz_LoadDump;
        WaveForm benz_TransientUndervoltage;
        WaveForm benz_VoltDecreaseAndIncrease;
        WaveForm benz_StartPulsesColdStart;
        WaveForm benz_DynamicReversePolarity;
        WaveForm benz_StartPulsesHotStart;
        WaveForm benz_StaticReversePolarity;
        WaveForm benz_ResetBehavior;
        WaveForm benz_SuperimposedAcVoltage;
        WaveForm benz_PinInterruption;
        WaveForm benz_ShortTermInterruption;

        WaveForm vw_LoadDump;
        WaveForm vw_LongTermOvervoltage;
        WaveForm vw_TransientOvervoltage;
        WaveForm vw_JumpStart;
        WaveForm vw_ResetBehavior;
        WaveForm vw_SlowDecreAndIncreVolt;
        WaveForm vw_SlowDecreQuickIncreVolt;
        WaveForm vw_StartPulsesColdStart;
        WaveForm vw_TransientUndervoltage;
        WaveForm vw_TransientUndervoltage03b;
        WaveForm vw_DynamicReversePolarity;
        WaveForm vw_StartPulsesHotStart;
        WaveForm vw_StaticReversePolarity;
        WaveForm vw_VehicleElectricalControl;
        WaveForm vw_SuperimposedAcVoltage;
        WaveForm vw_PinInterruptions;
        WaveForm vw_BriefInterruptions;
        WaveForm vw_QuiescentCurrentTest;

        WaveForm bmw_LoadDump;
        WaveForm bmw_LongTermOvervoltage;
        WaveForm bmw_TransientOvervoltage;
        WaveForm bmw_JumpStartFromZero;
        WaveForm bmw_JumpStartFromNotZero;
        WaveForm bmw_ResetBehavior;
        WaveForm bmw_SlowDecreAndIncreVolt;
        WaveForm bmw_SlowDecreQuickIncreVolt;
        WaveForm bmw_StartPulsesColdStart;
        WaveForm bmw_TransientUndervoltage;
        WaveForm bmw_TransientUndervoltage03b;
        WaveForm bmw_DynamicReversePolarity;
        WaveForm bmw_StartPulsesHotStart;
        WaveForm bmw_StaticReversePolarity;
        WaveForm bmw_VehicleElectricalControl;
        WaveForm bmw_SuperimposedAcVoltage;
        WaveForm bmw_PinOpenCircuit;
        WaveForm bmw_ShortTermOpenCircuit;

        WaveForm jili_LoadDump;
        WaveForm jili_LongTermOvervoltage;
        WaveForm jili_TransientOvervoltage;
        WaveForm jili_JumpStart;
        WaveForm jili_ResetBehavior;
        WaveForm jili_SlowDecreAndIncreVolt;
        WaveForm jili_SlowDecreQuickIncreVolt;
        WaveForm jili_StartPulsesColdStart;
        WaveForm jili_TransientUndervoltage;
        WaveForm jili_DynamicReversePolarity;
        WaveForm jili_StartPulsesHotStart;
        WaveForm jili_StaticReversePolarity;
        WaveForm jili_VehicleElectricalControl;
        WaveForm jili_SuperimposedAcVoltage;
        WaveForm jili_PinInterruption;
        WaveForm jili_ShortTermInterruption;

        WaveForm iso16750_LoadDump;
        WaveForm iso16750_LongTermOvervoltage;
        WaveForm iso16750_TransientOvervoltage;
        WaveForm iso16750_DirectDcSupplyVoltage;
        WaveForm iso16750_MicroInterruption;
        WaveForm iso16750_ResetBehavior;
        WaveForm iso16750_SlowDecreAndIncreVolt;
        WaveForm iso16750_OpenCircuit;
        WaveForm iso16750_ShortVoltageDrop;
        WaveForm iso16750_ReversePolarity;
        WaveForm iso16750_StartProfile;
        WaveForm iso16750_SuperimposedAcVoltage;

        WaveForm gb28046_LoadDump;
        WaveForm gb28046_LongTermOvervoltage;
        WaveForm gb28046_PowerSupply;
        WaveForm gb28046_ResetBehavior;
        WaveForm gb28046_SlowDecreAndIncreVolt;
        WaveForm gb28046_ShortVoltageDrop;
        WaveForm gb28046_StartProfile;
        WaveForm gb28046_SuperimposedAcVoltage;

        WaveForm iso21780_LoadDump;
        WaveForm iso21780_LongTermOvervoltage;
        WaveForm iso21780_ShortTimeOvervoltage;
        WaveForm iso21780_NominalVoltageRange;
        WaveForm iso21780_MicroInterruption;
        WaveForm iso21780_ResetBehavior;
        WaveForm iso21780_SlowDecreAndIncreVolt;
        WaveForm iso21780_TransitoryVoltageRange;
        WaveForm iso21780_OverVoltageWithConsumer;
        WaveForm iso21780_StartProfile;
        WaveForm iso21780_SuperimposedAcVoltage;

        WaveForm ford_CI210ContinuousPowerLineDisturbances;
        WaveForm ford_CI220TransientDisturbances;
        WaveForm ford_M1CI220TransientDisturbances;
        WaveForm ford_CI222LoadDump;
        WaveForm ford_CI230PowerCycling;
        WaveForm ford_CI250GroundVoltageImmunity;
        WaveForm ford_CI260VoltageDropoutImmunity;
        WaveForm ford_V3CI260VoltageDropoutImmunity;
        WaveForm ford_V5CI260VoltageDropoutImmunity;


        WaveForm renault_TE02SlowDecreAndIncreVolt;
        WaveForm renault_TE03ResetBehavior;
        WaveForm renault_TE04NonUsualVoltage;
        WaveForm renault_IC03Pulse5b5c;
        WaveForm renault_IC04MicroInterruption;
        WaveForm renault_IC05StartProfile;
        WaveForm renault_IC06SuperimposedAcVoltage;


        WaveForm changAn_DCPowerSupply;
        WaveForm changAn_OverVoltage;
        WaveForm changAn_Pulse10a;
        WaveForm changAn_Pulse10b;
        WaveForm changAn_Pulse10c;
        WaveForm changAn_Pulse4a4d;
        WaveForm changAn_Pulse4e;
        WaveForm changAn_Pulse4f4k;
        WaveForm changAn_Pulse7a;
        WaveForm changAn_Pulse7b;
        WaveForm changAn_Pulse7c;
        WaveForm changAn_Pulse7d;
        WaveForm changAn_Pulse7e;
        WaveForm changAn_Pulse8a;
        WaveForm changAn_Pulse8b;
        WaveForm changAn_Pulse8c;
        WaveForm changAn_Pulse8d;
        WaveForm changAn_Pulse8e;
        WaveForm changAn_Pulse9a;
        WaveForm changAn_Pulse9b;
        WaveForm changAn_Pulse9c;
        WaveForm changAn_ReverseVoltage;

        WaveForm changCheng_LoadDump;
        WaveForm changCheng_LongTermOvervoltage;
        WaveForm changCheng_ResetBehavior;
        WaveForm changCheng_ShortVoltageDrop;
        WaveForm changCheng_SlowDecreAndIncreVolt;
        WaveForm changCheng_StartProfile;
        WaveForm changCheng_StaticReversePolarity;
        WaveForm changCheng_DynamicReversePolarity;
        WaveForm changCheng_SuperimposedAcVoltage;


        WaveForm psa_EQIC01;
        WaveForm psa_EQIC02Pulse2a;
        WaveForm psa_EQIC02Pulse3a3b;
        WaveForm psa_EQIC02;
        WaveForm psa_EQIC03;
        WaveForm psa_EQIC04;
        WaveForm psa_EQIC05;
        WaveForm psa_EQIC06;
        WaveForm psa_EQIC10;
        WaveForm psa_EQIC12_1;
        WaveForm psa_EQIC12_2;
        WaveForm psa_EQIC13;
        WaveForm psa_EQTE01TmaxEF;
        WaveForm psa_EQTE01TminEF;
        WaveForm psa_EQTE02;
        WaveForm psa_EQTE03;
        WaveForm psa_EQTE04;
        WaveForm psa_EQTE05;
        WaveForm psa_EQTE06;
        WaveForm psa_EQTE07;
        WaveForm psa_EQTE08;

        CustomWaveFormTest_1 cwft;
        SampleTestForm stf;

        public NavigateForm(MainForm mf)
        {
            InitializeComponent();
            m_mf = mf;
            this.MdiParent = mf;
            this.Dock = DockStyle.Left;

            newToolStripMenuItem.Click += new EventHandler(contextMenuStrip_Click);
            editToolStripMenuItem.Click += new EventHandler(contextMenuStrip_Click);
            removeToolStripMenuItem.Click += new EventHandler(contextMenuStrip_Click);
            folderToolStripMenuItem.Click += new EventHandler(contextMenuStrip_Click);
            renameToolStripMenuItem.Click += new EventHandler(contextMenuStrip_Click);
            refreshToolStripMenuItem.Click += new System.EventHandler(this.contextMenuStrip_Click);
            copyToolStripMenuItem.Click += new System.EventHandler(this.contextMenuStrip_Click);
            pasteToolStripMenuItem.Click += new System.EventHandler(this.contextMenuStrip_Click);
            addToSampleTestToolStripMenuItem.Click += new EventHandler(this.contextMenuStrip_Click);

            TreeNode tnStandartTest = null;
            for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                if (treeView1.Nodes[i].Name == MainForm.strStandardTestName)
                    tnStandartTest = treeView1.Nodes[i];
            }
            TreeNode tn0,tn1;
            tn0 = AddNode(tnStandartTest, MainForm.strBenzTestStandardName, "奔驰", "root_1");
            tn1 = AddNode(tn0, MainForm.strBenzTestVersion24, MainForm.strBenzTestVersion24, "root_1");
            TreeNode tn2 = AddNode(tn1, MainForm.strBenzCommonParmsName, MainForm.strBenzCommonParmsName, "leaf_2");

            tn2 = AddNode(tn1, MainForm.strBenzPowerSupplyRangeName, "7.1供电范围测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzLongTermOvervoltageName, "7.2长期过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzTransientOvervoltageName, "7.3瞬态过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzTransientUndervoltageName, "7.4瞬态欠压试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzJumpStartName, "7.5跳跃启动测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzLoadDumpName, "7.6抛负载试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzSuperimposedAcVoltageName, "7.7叠加交流电压试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            AddNode(tn2, "Case_4", "Case_4", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzVoltDecreaseAndIncreaseName, "7.8电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzStartPulsesColdStartName, "7.9脉冲冷启动试验", "root_1");
            AddNode(tn2, "Normal", "Normal", "leaf_1");
            AddNode(tn2, "Severe", "Severe", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzStartPulsesHotStartName, "7.9脉冲热启动试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzResetBehaviorName, "7.10复位行为试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzPinInterruptionName, "7.11引脚中断试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzShortTermInterruptionName, "7.12短时中断试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBenzVwDynamicReversePolarityName, "7.14动态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strBenzStaticReversePolarityName, "7.14静态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            
            
            


            tn0 = AddNode(tnStandartTest, MainForm.strVwTestStandardName, "大众", "root_1");
            tn1 = AddNode(tn0, MainForm.strVwTestVersion22, MainForm.strVwTestVersion22, "root_1");
            tn2 = AddNode(tn1, MainForm.strVwCommonParmsName, MainForm.strVwCommonParmsName, "leaf_2");
            
            tn2 = AddNode(tn1, MainForm.strVwLongTermOvervoltageName, "E01长期过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwTransientOvervoltageName, "E02瞬态过电压试验", "root_1");
            AddNode(tn2, "Tmax", "Tmax", "leaf_1");
            AddNode(tn2, "Tmin", "Tmin", "leaf_1");
            AddNode(tn2, "Trt", "Trt", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwTransientUndervoltageName, "E03瞬态欠电压试验03a", "root_1");
            AddNode(tn2, "Tmax", "Tmax", "leaf_1");
            AddNode(tn2, "Tmin", "Tmin", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwTransientUndervoltage03bName, "E03瞬态欠电压试验03b", "root_1");
            AddNode(tn2, "Tmax", "Tmax", "leaf_1");
            AddNode(tn2, "Tmin", "Tmin", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwJumpStartName, "E04跳跃启动测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwLoadDumpName, "E05抛负载试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwSuperimposedAcVoltageName, "E06叠加交流电压试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            AddNode(tn2, "Case_4", "Case_4", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwSlowDecreAndIncreVoltName, "E07电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");            
            
            tn2 = AddNode(tn1, MainForm.strVwSlowDecreQuickIncreVoltName, "E08电源电压缓降和急升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwResetBehaviorName, "E09复位行为试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwBriefInterruptionsName, "E10短时中断试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwStartPulsesColdStartName, "E11脉冲冷启动试验", "root_1");
            AddNode(tn2, "Normal", "Normal", "leaf_1");
            AddNode(tn2, "Severe", "Severe", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strVwStartPulsesHotStartName, "E11脉冲热启动试验", "root_1");
            AddNode(tn2, "Short", "Short", "leaf_1");
            AddNode(tn2, "Long", "Long", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwVehicleElectricalControlName, "E12车辆电子系统控制试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwPinInterruptionsName, "E13引脚中断试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwVwDynamicReversePolarityName, "E15动态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwStaticReversePolarityName, "E15静态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwQuiescentCurrentName, "E19静态电流试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            
            
            
            

            tn0 = AddNode(tnStandartTest, MainForm.strBmwTestStandardName, "宝马", "root_1");
            tn1 = AddNode(tn0, MainForm.strBmwTestVersion24, MainForm.strBmwTestVersion24, "root_1");
            tn2 = AddNode(tn1, MainForm.strBmwCommonParmsName, MainForm.strBmwCommonParmsName, "leaf_2");
            
            tn2 = AddNode(tn1, MainForm.strBmwLongTermOvervoltageName, "E01长期过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwTransientOvervoltageName, "E02瞬态过电压试验", "root_1");
            AddNode(tn2, "Tmax", "Tmax", "leaf_1");
            AddNode(tn2, "Tmin", "Tmin", "leaf_1");
            AddNode(tn2, "Trt", "Trt", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwTransientUndervoltageName, "E03瞬态欠电压试验", "root_1");
            AddNode(tn2, "Tmax_Case_A", "Tmax_Case_A", "leaf_1");
            AddNode(tn2, "Tmax_Case_B", "Tmax_Case_B", "leaf_1");
            AddNode(tn2, "Tmin_Case_A", "Tmin_Case_A", "leaf_1");
            AddNode(tn2, "Tmin_Case_B", "Tmin_Case_B", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwJumpStartFromNotZeroName, "E04a跳跃从非零启动测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwJumpStartFromZeroName, "E04b跳跃从零启动测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwLoadDumpName, "E05抛负载试验", "root_1");
            AddNode(tn2, "Severity_level_1", "Severity_level_1", "leaf_1");
            AddNode(tn2, "Severity_level_2", "Severity_level_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwSuperimposedAcVoltageName, "E06叠加交流电压试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            AddNode(tn2, "Case_4", "Case_4", "leaf_1");
            AddNode(tn2, "Case_5", "Case_5", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwSlowDecreAndIncreVoltName, "E07电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "E-07a", "E-07a", "leaf_1");
            AddNode(tn2, "E-07b", "E-07b", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwSlowDecreQuickIncreVoltName, "E08电源电压缓降和急升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwResetBehaviorName, "E09复位行为试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwShortTermOpenCircuitName, "E10短时短路试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwStartPulsesColdStartName, "E11脉冲冷启动试验", "root_1");
            AddNode(tn2, "Normal", "Normal", "leaf_1");
            AddNode(tn2, "Severe", "Severe", "leaf_1");
            AddNode(tn2, "48V", "48V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwStartPulsesHotStartName, "E11脉冲热启动试验", "root_1");
            AddNode(tn2, "Short", "Short", "leaf_1");
            AddNode(tn2, "Long", "Long", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwVehicleElectricalControlName, "E12车辆电子系统控制试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwPinOpenCircuitName, "E13引脚短路试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwVwDynamicReversePolarityName, "E15动态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strBmwStaticReversePolarityName, "E15静态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            
            
            
            //AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            
            

            tn1 = AddNode(tn0, MainForm.strBmwTestVersion21, MainForm.strBmwTestVersion21, "root_1");
            tn2 = AddNode(tn1, MainForm.strBmwCommonParmsName, MainForm.strBmwCommonParmsName, "leaf_2");
            
            tn2 = AddNode(tn1, MainForm.strBmwLongTermOvervoltageName, "E01长期过电压试验", "root_1");
            AddNode(tn2, "General_2021", "General_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwTransientOvervoltageName, "E02瞬态过电压试验", "root_1");
            AddNode(tn2, "Tmax_2021", "Tmax_2021", "leaf_1");
            AddNode(tn2, "Tmin_2021", "Tmin_2021", "leaf_1");
            AddNode(tn2, "Trt_2021", "Trt_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwTransientUndervoltageName, "E03瞬态欠电压试验", "root_1");
            AddNode(tn2, "Tmax_Case_A_2021", "Tmax_Case_A_2021", "leaf_1");
            AddNode(tn2, "Tmin_Case_A_2021", "Tmin_Case_A_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwTransientUndervoltage03bName, "E03b瞬态欠电压试验03b", "root_1");
            AddNode(tn2, "Tmax_Case_1_2021", "Tmax_Case_1_2021", "leaf_1");
            AddNode(tn2, "Tmax_Case_2_2021", "Tmax_Case_2_2021", "leaf_1");
            AddNode(tn2, "Tmin_Case_1_2021", "Tmin_Case_1_2021", "leaf_1");
            AddNode(tn2, "Tmin_Case_2_2021", "Tmin_Case_2_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwJumpStartFromNotZeroName, "E04a跳跃从非零启动测试", "root_1");
            AddNode(tn2, "General_2021", "General_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwJumpStartFromZeroName, "E04b跳跃从零启动测试", "root_1");
            AddNode(tn2, "General_2021", "General_2021", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strBmwLoadDumpName, "E05抛负载试验", "root_1");
            AddNode(tn2, "Severity_level_1_2021", "Severity_level_1_2021", "leaf_1");
            AddNode(tn2, "Severity_level_2_2021", "Severity_level_2_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwSuperimposedAcVoltageName, "E06叠加交流电压试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            AddNode(tn2, "Case_4", "Case_4", "leaf_1");
            AddNode(tn2, "Case_5", "Case_5", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwSlowDecreAndIncreVoltName, "E07电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "E-07a_2021", "E-07a_2021", "leaf_1");
            AddNode(tn2, "E-07b_2021", "E-07b_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwSlowDecreQuickIncreVoltName, "E08电源电压缓降和急升试验", "root_1");
            AddNode(tn2, "General_2021", "General_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwResetBehaviorName, "E09复位行为试验", "root_1");
            AddNode(tn2, "Case_1_2021", "Case_1_2021", "leaf_1");
            AddNode(tn2, "Case_2_2021", "Case_2_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwShortTermOpenCircuitName, "E10短时短路试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwStartPulsesColdStartName, "E11脉冲冷启动试验", "root_1");
            AddNode(tn2, "Normal_2021", "Normal_2021", "leaf_1");
            AddNode(tn2, "Severe_2021", "Severe_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwStartPulsesHotStartName, "E11脉冲热启动试验", "root_1");
            AddNode(tn2, "Short_2021", "Shor_2021t", "leaf_1");
            AddNode(tn2, "Long_2021", "Long_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwVehicleElectricalControlName, "E12车辆电子系统控制试验", "root_1");
            AddNode(tn2, "Case_1_2021", "Case_1_2021", "leaf_1");
            AddNode(tn2, "Case_2_2021", "Case_2_2021", "leaf_1");
            AddNode(tn2, "Case_3_2021", "Case_3_2021", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strBmwPinOpenCircuitName, "E13引脚短路试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strBmwVwDynamicReversePolarityName, "E15动态反极性试验", "root_1");
            AddNode(tn2, "General_2021", "General_2021", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strBmwStaticReversePolarityName, "E15静态反极性试验", "root_1");
            AddNode(tn2, "General_2021", "General_2021", "leaf_1");
            
            
            
            //AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            


            tn0 = AddNode(tnStandartTest, MainForm.strJiLiTestStandardName, "吉利", "root_1");
            tn1 = AddNode(tn0, MainForm.strJiLiTestVersion24, MainForm.strJiLiTestVersion24, "root_1");
            tn2 = AddNode(tn1, MainForm.strJiLiCommonParmsName, MainForm.strJiLiCommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strJiLiLoadDumpName, "抛负载试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Severity_level_2", "Severity_level_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiLiLongTermOvervoltageName, "长期过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiLiTransientOvervoltageName, "瞬态过电压试验", "root_1");
            AddNode(tn2, "Tmax", "Tmax", "leaf_1");
            AddNode(tn2, "Tmin", "Tmin", "leaf_1");
            AddNode(tn2, "Trt", "Trt", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiLiJumpStartName, "跳跃启动测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliResetBehaviorName, "复位行为试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliSlowDecreAndIncreVoltName, "电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliSlowDecreQuickIncreVoltName, "电源电压缓降和急升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliStartPulsesColdStartName, "脉冲冷启动试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Severe", "Severe", "leaf_1");
            //AddNode(tn2, "48V", "48V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliTransientUndervoltageName, "瞬态欠电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Tmax_Case_B", "Tmax_Case_B", "leaf_1");
            //AddNode(tn2, "Tmin_Case_A", "Tmin_Case_A", "leaf_1");
            //AddNode(tn2, "Tmin_Case_B", "Tmin_Case_B", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliDynamicReversePolarityName, "动态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliStartPulsesHotStartName, "脉冲热启动试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Long", "Long", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliStaticReversePolarityName, "静态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliVehicleElectricalControlName, "车辆电子系统控制试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            AddNode(tn2, "Case_3", "Case_3", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliSuperimposedAcVoltageName, "叠加交流电压试验", "root_1");
            AddNode(tn2, "Generator", "Generator", "leaf_1");
            AddNode(tn2, "DCDC", "DCDC", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliPinInterruptionName, "引脚中断试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strJiliShortTermInterruptionName, "短时中断试验", "root_1");
            AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            AddNode(tn2, "Case_2", "Case_2", "leaf_1");
 

            tn0 = AddNode(tnStandartTest, MainForm.strISO16750TestStandardName, "ISO16750", "root_1");
            tn1 = AddNode(tn0, MainForm.strISO16750TestVersion23, MainForm.strISO16750TestVersion23, "root_1");
            tn2 = AddNode(tn1, MainForm.strISO16750CommonParmsName, MainForm.strISO16750CommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strISO16750LoadDumpName, "抛负载试验", "root_1");
            AddNode(tn2, "12V_Suppression_level_1", "12V_Suppression_level_1", "leaf_1");
            AddNode(tn2, "12V_Suppression_level_2", "12V_Suppression_level_2", "leaf_1");
            AddNode(tn2, "12V_Suppression_level_3", "12V_Suppression_level_3", "leaf_1");
            AddNode(tn2, "12V_Suppression_level_4", "12V_Suppression_level_4", "leaf_1");
            AddNode(tn2, "12V_NoSuppression", "12V_NoSuppression", "leaf_1");
            AddNode(tn2, "24V_NoSuppression", "24V_NoSuppression", "leaf_1");
            AddNode(tn2, "24V_Suppression", "24V_Suppression", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750LongTermOvervoltageName, "长期过电压试验", "root_1");
            AddNode(tn2, "12V_Tmin", "12V_Tmin", "leaf_1");
            AddNode(tn2, "12V_Trt", "12V_Trt", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750TransientOvervoltageName, "瞬态过电压试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750DirectDcSupplyVoltageName, "直流供电电压测试", "root_1");
            AddNode(tn2, "12V_CodeA", "12V_CodeA", "leaf_1");
            AddNode(tn2, "12V_CodeB", "12V_CodeB", "leaf_1");
            AddNode(tn2, "12V_CodeC", "12V_CodeC", "leaf_1");
            AddNode(tn2, "12V_CodeD", "12V_CodeD", "leaf_1");
            AddNode(tn2, "24V_CodeE", "24V_CodeE", "leaf_1");
            AddNode(tn2, "24V_CodeF", "24V_CodeF", "leaf_1");
            AddNode(tn2, "24V_CodeG", "24V_CodeG", "leaf_1");
            AddNode(tn2, "24V_CodeH", "24V_CodeH", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750MicroInterruption, "电源电压微中断测试", "root_1");
            AddNode(tn2, "12V_Variable_Micro", "12V_Variable_Micro", "leaf_1");
            AddNode(tn2, "12V_Variable_Recovery", "12V_Variable_Recovery", "leaf_1");
            AddNode(tn2, "24V_Variable_Micro", "24V_Variable_Micro", "leaf_1");
            AddNode(tn2, "24V_Variable_Recovery", "24V_Variable_Recovery", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750ResetBehaviorName, "复位行为试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750SlowDecreAndIncreVoltName, "电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750OpenCircuitName, "开路试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750ShortVoltageDropName, "瞬态跌落电压试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750ReversePolarityName, "反极性试验", "root_1");
            AddNode(tn2, "Case1_12V", "Case1_12V", "leaf_1");
            AddNode(tn2, "Case2_12V", "Case2_12V", "leaf_1");
            AddNode(tn2, "Case2_24V", "Case2_24V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750StartProfileName, "启动试验", "root_1");
            AddNode(tn2, "12V_Level_I", "12V_Level_I", "leaf_1");
            AddNode(tn2, "12V_Level_II", "12V_Level_II", "leaf_1");
            AddNode(tn2, "12V_Level_III", "12V_Level_III", "leaf_1");
            AddNode(tn2, "12V_Level_IV", "12V_Level_IV", "leaf_1");
            AddNode(tn2, "24V_Level_I", "24V_Level_I", "leaf_1");
            AddNode(tn2, "24V_Level_II", "24V_Level_II", "leaf_1");
            AddNode(tn2, "24V_Level_III", "24V_Level_III", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO16750SuperimposedAcVoltageName, "叠加交流电压", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");

            tn0 = AddNode(tnStandartTest, MainForm.strGB28046TestStandardName, "GB28046", "root_1");
            tn1 = AddNode(tn0, MainForm.strGB28046TestVersion19, MainForm.strGB28046TestVersion19, "root_1");
            tn2 = AddNode(tn1, MainForm.strGB28046CommonParmsName, MainForm.strGB28046CommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strGB28046LoadDumpName, "抛负载试验", "root_1");
            AddNode(tn2, "12V_Suppression", "12V_Suppression", "leaf_1");
            AddNode(tn2, "12V_NoSuppression", "12V_NoSuppression", "leaf_1");
            AddNode(tn2, "24V_NoSuppression", "24V_NoSuppression", "leaf_1");
            AddNode(tn2, "24V_Suppression", "24V_Suppression", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046LongTermOvervoltageName, "长期过电压试验", "root_1");
            AddNode(tn2, "12V_Tmax-20", "12V_Tmax-20", "leaf_1");
            AddNode(tn2, "12V_Trt", "12V_Trt", "leaf_1");
            AddNode(tn2, "24V_Tmax-20", "24V_Tmax-20", "leaf_1");
            AddNode(tn2, "12V_Trt", "12V_Trt", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046PowerSupplyName, "直流供电电压测试", "root_1");
            AddNode(tn2, "12V_CodeA", "12V_CodeA", "leaf_1");
            AddNode(tn2, "12V_CodeB", "12V_CodeB", "leaf_1");
            AddNode(tn2, "12V_CodeC", "12V_CodeC", "leaf_1");
            AddNode(tn2, "12V_CodeD", "12V_CodeD", "leaf_1");
            AddNode(tn2, "24V_CodeE", "24V_CodeE", "leaf_1");
            AddNode(tn2, "24V_CodeF", "24V_CodeF", "leaf_1");
            AddNode(tn2, "24V_CodeG", "24V_CodeG", "leaf_1");
            AddNode(tn2, "24V_CodeH", "24V_CodeH", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046ResetBehaviorName, "复位行为试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046SlowDecreAndIncreVoltName, "电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046ShortVoltageDropName, "瞬态跌落电压试验", "root_1");
            AddNode(tn2, "12V_General", "12V_General", "leaf_1");
            AddNode(tn2, "24V_General", "24V_General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046StartProfileName, "启动试验", "root_1");
            AddNode(tn2, "12V_Level_I", "12V_Level_I", "leaf_1");
            AddNode(tn2, "12V_Level_II", "12V_Level_II", "leaf_1");
            AddNode(tn2, "12V_Level_III", "12V_Level_III", "leaf_1");
            AddNode(tn2, "12V_Level_IV", "12V_Level_IV", "leaf_1");
            AddNode(tn2, "24V_Level_I", "24V_Level_I", "leaf_1");
            AddNode(tn2, "24V_Level_II", "24V_Level_II", "leaf_1");
            AddNode(tn2, "24V_Level_III", "24V_Level_III", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strGB28046SuperimposedAcVoltageName, "叠加交流电压", "root_1");
            AddNode(tn2, "Case_1_12V", "Case_1_12V", "leaf_1");
            AddNode(tn2, "Case_2_12V", "Case_2_12V", "leaf_1");
            AddNode(tn2, "Case_1_24V", "Case_1_24V", "leaf_1");
            AddNode(tn2, "Case_2_24V", "Case_2_24V", "leaf_1");
            AddNode(tn2, "Case_3_24V", "Case_3_24V", "leaf_1");
            AddNode(tn2, "Case_4_12V", "Case_4_12V", "leaf_1");

            tn0 = AddNode(tnStandartTest, MainForm.strISO21780TestStandardName, "ISO21780", "root_1");
            tn1 = AddNode(tn0, MainForm.strGB28046TestVersion19, MainForm.strGB28046TestVersion19, "root_1");
            tn2 = AddNode(tn1, MainForm.strISO21780CommonParmsName, MainForm.strISO21780CommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strISO21780LoadDumpName, "抛负载试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780LongTermOvervoltageName, "长时过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780ShortTimeOvervoltageName, "瞬态过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780NominalVoltageRangeName, "标称电压范围测试", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780MicroInterruption, "短时中断供电", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780ResetBehaviorName, "复位特性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780SlowDecreAndIncreVoltName, "电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780TransitoryVoltageRangeName, "低暂压范围和高暂压范围试验", "root_1");
            AddNode(tn2, "lower", "lower", "leaf_1");
            AddNode(tn2, "upper", "upper", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780OverVoltageWithConsumerName, "耗能部件过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780StartProfileName, "启动特性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strISO21780SuperimposedAcVoltageName, "叠加交流电压试验", "root_1");
            AddNode(tn2, "f1", "f1", "leaf_1");
            AddNode(tn2, "f2", "f2", "leaf_1");
            AddNode(tn2, "f3", "f3", "leaf_1");

            tn0 = AddNode(tnStandartTest, MainForm.strFordTestStandardName, "Ford", "root_1");
            tn1 = AddNode(tn0, MainForm.strFordTestVersion24, MainForm.strFordTestVersion24, "root_1");
            tn2 = AddNode(tn1, MainForm.strFordCommonParmsName, MainForm.strFordCommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strFordCI210ContinuousPowerLineDisturbancesName, "CI210持续电力线干扰的抗扰性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strFordM1CI220TransientDisturbancesName, "CI220瞬态干抗扰试验模式1", "root_1");
            AddNode(tn2, "CI220_Mode_1_Pulse_A1", "CI220_Mode_1_Pulse_A1", "leaf_1");
            AddNode(tn2, "CI220_Mode_1_Pulse_A2_1", "CI220_Mode_1_Pulse_A2_1", "leaf_1");
            AddNode(tn2, "CI220_Mode_1_Pulse_A2_2", "CI220_Mode_1_Pulse_A2_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strFordCI220TransientDisturbancesName, "CI220瞬态干抗扰试验模式2和3", "root_1");
            AddNode(tn2, "CI220_Mode_2_Pulse_A1", "CI220_Mode_2_Pulse_A1", "leaf_1");
            AddNode(tn2, "CI220_Mode_2_Pulse_A2_1", "CI220_Mode_2_Pulse_A2_1", "leaf_1");
            AddNode(tn2, "CI220_Mode_2_Pulse_A2_2", "CI220_Mode_2_Pulse_A2_2", "leaf_1");
            AddNode(tn2, "CI220_Mode_2_Pulse_C1", "CI220_Mode_2_Pulse_C1", "leaf_1");
            AddNode(tn2, "CI220_Mode_2_Pulse_C2", "CI220_Mode_2_Pulse_C2", "leaf_1");
            AddNode(tn2, "CI220_Mode_3_Pulse_A2_1", "CI220_Mode_3_Pulse_A2_1", "leaf_1");
            AddNode(tn2, "CI220_Mode_3_Pulse_A2_2", "CI220_Mode_3_Pulse_A2_2", "leaf_1");
            AddNode(tn2, "CI220_Mode_3_Pulse_C1", "CI220_Mode_3_Pulse_C1", "leaf_1");
            AddNode(tn2, "CI220_Mode_3_Pulse_C2", "CI220_Mode_3_Pulse_C2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strIFordCI222LoadDumpName, "CI222抛负载抗扰度试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strFordCI230PowerCyclingName, "CI230启动特性试验", "root_1");
            AddNode(tn2, "Wave_A", "Wave_A", "leaf_1");
            AddNode(tn2, "Wave_B", "Wave_B", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strFordCI250GroundVoltageImmunityName, "CI250对地电压偏移抗扰度试验", "root_1");
            AddNode(tn2, "CategoryAS_Sequence1", "CategoryAS_Sequence1", "leaf_1");
            AddNode(tn2, "CategoryAS_Sequence2", "CategoryAS_Sequence2", "leaf_1");
            AddNode(tn2, "CategoryAS_Sequence3", "CategoryAS_Sequence3", "leaf_1");
            AddNode(tn2, "CategoryAS_Sequence4", "CategoryAS_Sequence4", "leaf_1");
            AddNode(tn2, "CategoryOther_Sequence1", "CategoryOther_Sequence1", "leaf_1");
            AddNode(tn2, "CategoryOther_Sequence2", "CategoryOther_Sequence2", "leaf_1");
            AddNode(tn2, "CategoryOther_Sequence3", "CategoryOther_Sequence3", "leaf_1");
            AddNode(tn2, "CategoryOther_Sequence4", "CategoryOther_Sequence4", "leaf_1");
            //tn2 = AddNode(tn1, MainForm.strFordCI260VoltageDropoutImmunityName, "CI260电压下降抗扰度试验", "root_1");
            //TreeNode tn3 = AddNode(tn2, "WaveA_12V", "WaveA_12V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            //AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            //AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            //AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            //AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            //tn3 = AddNode(tn2, "WaveB_12V", "WaveB_12V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            //AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            //AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            //AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            //AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            //tn3 = AddNode(tn2, "WaveC_12V", "WaveC_12V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //tn3 = AddNode(tn2, "WaveD_12V", "WaveD_12V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            //AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            //AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            //AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            //AddNode(tn3, "_50mS", "_50mS", "leaf_1");

            //tn3 = AddNode(tn2, "WaveA_24V", "WaveA_24V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            //AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            //AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            //AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            //AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            //tn3 = AddNode(tn2, "WaveB_24V", "WaveB_24V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            //AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            //AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            //AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            //AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            //tn3 = AddNode(tn2, "WaveC_24V", "WaveC_24V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //tn3 = AddNode(tn2, "WaveD_24V", "WaveD_24V", "subroot_1");
            //AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            //AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            //AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            //AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            //AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            //AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            //AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            //AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strFordV3CI260VoltageDropoutImmunityName, "CI260电压下降抗扰度试验_V3", "root_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            AddNode(tn2, "_24V", "_24V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strFordV5CI260VoltageDropoutImmunityName, "CI260电压下降抗扰度试验_V5", "root_1");
            TreeNode tn3 = AddNode(tn2, "WaveA_3V", "WaveA_3V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveA_5V", "WaveA_5V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveA_12V", "WaveA_12V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveA_48V", "WaveA_48V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveB_3V", "WaveB_3V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveB_5V", "WaveB_5V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveB_12V", "WaveB_12V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveB_48V", "WaveB_48V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveC_3V", "WaveC_3V", "subroot_1");
            AddNode(tn3, "_20uS", "_20uS", "leaf_1");
            AddNode(tn3, "_30uS", "_30uS", "leaf_1");
            AddNode(tn3, "_50uS", "_50uS", "leaf_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            tn3 = AddNode(tn2, "WaveC_5V", "WaveC_5V", "subroot_1");
            AddNode(tn3, "_20uS", "_20uS", "leaf_1");
            AddNode(tn3, "_30uS", "_30uS", "leaf_1");
            AddNode(tn3, "_50uS", "_50uS", "leaf_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            tn3 = AddNode(tn2, "WaveC_12V", "WaveC_12V", "subroot_1");
            AddNode(tn3, "_20uS", "_20uS", "leaf_1");
            AddNode(tn3, "_30uS", "_30uS", "leaf_1");
            AddNode(tn3, "_50uS", "_50uS", "leaf_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            tn3 = AddNode(tn2, "WaveC_48V", "WaveC_48V", "subroot_1");
            AddNode(tn3, "_20uS", "_20uS", "leaf_1");
            AddNode(tn3, "_30uS", "_30uS", "leaf_1");
            AddNode(tn3, "_50uS", "_50uS", "leaf_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            tn3 = AddNode(tn2, "WaveD_3V", "WaveD_3V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveD_5V", "WaveD_5V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveD_12V", "WaveD_12V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");
            tn3 = AddNode(tn2, "WaveD_48V", "WaveD_48V", "subroot_1");
            AddNode(tn3, "_100uS", "_100uS", "leaf_1");
            AddNode(tn3, "_300uS", "_300uS", "leaf_1");
            AddNode(tn3, "_500uS", "_500uS", "leaf_1");
            AddNode(tn3, "_2mS", "_2mS", "leaf_1");
            AddNode(tn3, "_5mS", "_5mS", "leaf_1");
            AddNode(tn3, "_10mS", "_10mS", "leaf_1");
            AddNode(tn3, "_30mS", "_30mS", "leaf_1");
            AddNode(tn3, "_50mS", "_50mS", "leaf_1");

       

            tn0 = AddNode(tnStandartTest, MainForm.strRenaultTestStandardName, "Renault", "root_1");
            tn1 = AddNode(tn0, MainForm.strRenaultTestVersion20, MainForm.strRenaultTestVersion20, "root_1");
            tn2 = AddNode(tn1, MainForm.strRenaultCommonParmsName, MainForm.strRenaultCommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strRenaultTE02SlowDecreAndIncreVoltName, "TE02电源电压缓升缓降试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strRenaultTE03ResetBehaviorName, "TE03重新初始化试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strRenaultTE04NonUsualVoltageName, "TE04非正常电源电压试验", "root_1");
            AddNode(tn2, "Failure_Of_Alternator_Regulator", "Failure_Of_Alternator_Regulator", "leaf_1");
            AddNode(tn2, "Jump_Start", "Jump_Start", "leaf_1");
            AddNode(tn2, "Reversed_Voltage", "Reversed_Voltage", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strRenaultIC03Pulse5b5cName, "IC03对脉冲5b和5c的抗扰度试验", "root_1");
            AddNode(tn2, "Pulse5b", "Pulse5b", "leaf_1");
            AddNode(tn2, "Pulse5c", "Pulse5c", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strRenaultIC04MicroInterruptionName, "IC04短时中断供电试验", "root_1");
            AddNode(tn2, "10µs_Micro_Interruption_5V", "10µs_Micro_Interruption_5V", "leaf_1");
            AddNode(tn2, "10µs_Micro_Interruption_14V", "10µs_Micro_Interruption_14V", "leaf_1");
            AddNode(tn2, "100µs_Micro_Interruption", "100µs_Micro_Interruption", "leaf_1");
            AddNode(tn2, "5ms_Micro_Interruption", "5ms_Micro_Interruption", "leaf_1");
            AddNode(tn2, "50ms_Micro_Interruption", "50ms_Micro_Interruption", "leaf_1");
            AddNode(tn2, "300ms_Micro_Interruption", "300ms_Micro_Interruption", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strRenaultIC05StartProfileName, "IC05启动特性试验", "root_1");
            AddNode(tn2, "Case_I", "Case_I", "leaf_1");
            AddNode(tn2, "Case_I(star)", "Case_I(star)", "leaf_1");
            AddNode(tn2, "Case_II", "Case_II", "leaf_1");
            AddNode(tn2, "Case_III", "Case_III", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strRenaultIC06SuperimposedAcVoltageName, "IC06动力系统电压纹波", "root_1");
            AddNode(tn2, "Case_I", "Case_I", "leaf_1");
            AddNode(tn2, "Case_II", "Case_II", "leaf_1");


            tn0 = AddNode(tnStandartTest, MainForm.strChangAnTestStandardName, "长安", "root_1");
            tn1 = AddNode(tn0, MainForm.strChangAnTestVersion20, MainForm.strChangAnTestVersion20, "root_1");
            tn2 = AddNode(tn1, MainForm.strChangAnCommonParmsName, MainForm.strChangAnCommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strChangAnDCPowerSupplyName, "直流供电电压", "root_1");
            tn3 = AddNode(tn2, "_12V", "_12V", "subroot_1");
            AddNode(tn3, "Usmin_A", "Usmin_A", "leaf_1");
            AddNode(tn3, "Usmin_B", "Usmin_B", "leaf_1");
            AddNode(tn3, "Usmin_C", "Usmin_C", "leaf_1");
            AddNode(tn3, "Usmin_D", "Usmin_D", "leaf_1");
            AddNode(tn3, "Usmax", "Usmax", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnOverVoltageName, "过电压试验", "root_1");
            AddNode(tn2, "LongTime", "LongTime", "leaf_1");
            AddNode(tn2, "ShortTime", "ShortTime", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnReverseVoltageName, "反向电压试验", "root_1");
            AddNode(tn2, "LongTime", "LongTime", "leaf_1");
            AddNode(tn2, "ShortTime_Par1", "ShortTime_Par1", "leaf_1");
            AddNode(tn2, "ShortTime_Par2", "ShortTime_Par2", "leaf_1");            
            tn2 = AddNode(tn1, MainForm.strChangAnPulse4a4dName, "Pulse4a4d", "root_1");
            AddNode(tn2, "Pulse4a", "Pulse4a", "leaf_1");
            AddNode(tn2, "Pulse4b", "Pulse4b", "leaf_1");
            AddNode(tn2, "Pulse4c", "Pulse4c", "leaf_1");
            AddNode(tn2, "Pulse4d", "Pulse4d", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse4eName, "Pulse4e", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse4f4kName, "Pulse4f4k", "root_1");
            AddNode(tn2, "Pulse4f", "Pulse4f", "leaf_1");
            AddNode(tn2, "Pulse4g", "Pulse4g", "leaf_1");
            AddNode(tn2, "Pulse4h", "Pulse4h", "leaf_1");
            AddNode(tn2, "Pulse4i", "Pulse4i", "leaf_1");
            AddNode(tn2, "Pulse4j", "Pulse4j", "leaf_1");
            AddNode(tn2, "Pulse4k", "Pulse4k", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse7aName, "Pulse7a", "root_1");
            AddNode(tn2, "_5V", "_5V", "leaf_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse7bName, "Pulse7b", "root_1");
            AddNode(tn2, "_5V", "_5V", "leaf_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse7cName, "Pulse7c", "root_1");
            AddNode(tn2, "_5V", "_5V", "leaf_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse7dName, "Pulse7d", "root_1");
            AddNode(tn2, "_5V", "_5V", "leaf_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse7eName, "Pulse7e", "root_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse8aName, "Pulse8a", "root_1");
            AddNode(tn2, "Pulse8a1", "Pulse8a1", "leaf_1");
            AddNode(tn2, "Pulse8a2", "Pulse8a2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse8bName, "Pulse8b", "root_1");            
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse8cName, "Pulse8c", "root_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse8dName, "Pulse8d", "root_1");
            AddNode(tn2, "_12V", "_12V", "leaf_1");
            AddNode(tn2, "_24V", "_24V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse8eName, "Pulse8e", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse9aName, "Pulse9a", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse9bName, "Pulse9b", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse9cName, "Pulse9c", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse10aName, "Pulse10a", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse10bName, "Pulse10b", "root_1");
            AddNode(tn2, "20Hz~2kHz", "20Hz~2kHz", "leaf_1");
            AddNode(tn2, "2kHz~100kHz", "2kHz~100kHz", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse10cName, "Pulse10c", "root_1");
            AddNode(tn2, "Positive", "Positive", "leaf_1");
            AddNode(tn2, "Negtive", "Negtive", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangAnPulse10dName, "Pulse10d", "root_1");
            AddNode(tn2, "Sequence1", "Sequence1", "leaf_1");
            AddNode(tn2, "Sequence2", "Sequence2", "leaf_1");
            AddNode(tn2, "Sequence3", "Sequence3", "leaf_1");
            AddNode(tn2, "Sequence4", "Sequence4", "leaf_1");


            tn0 = AddNode(tnStandartTest, MainForm.strChangChengTestStandardName, "长城", "root_1");
            tn1 = AddNode(tn0, MainForm.strChangChengTestVersion20, MainForm.strChangChengTestVersion20, "root_1");
            tn2 = AddNode(tn1, MainForm.strChangChengCommonParmsName, MainForm.strChangChengCommonParmsName, "leaf_2");
            tn2 = AddNode(tn1, MainForm.strChangChengLongTermOvervoltageName, "过电压试验", "root_1");
            AddNode(tn2, "Short", "Short", "leaf_1");
            AddNode(tn2, "Long", "Long", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengLoadDumpName, "抛负载试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengSlowDecreAndIncreVoltName, "电源电压缓降和缓升试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengShortVoltageDropName, "电源电压的间断性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Normal", "Normal", "leaf_1");
            //AddNode(tn2, "Severe", "Severe", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengResetBehaviorName, "电压骤降的复位性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            //AddNode(tn2, "Case_2", "Case_2", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengDynamicReversePolarityName, "动态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengStartProfileName, "启动特性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengStaticReversePolarityName, "静态反极性试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strChangChengSuperimposedAcVoltageName, "叠加交流电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //AddNode(tn2, "Case_1", "Case_1", "leaf_1");
            //AddNode(tn2, "Case_2", "Case_2", "leaf_1");

            tn0 = AddNode(tnStandartTest, MainForm.strPsaTestStandardName, "标致", "root_1");
            tn1 = AddNode(tn0, MainForm.strPsaTestVersion19, MainForm.strPsaTestVersion19, "root_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE01TminEFName, MainForm.strPsaEQTE01TminEFName, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE01TmaxEFName, MainForm.strPsaEQTE01TmaxEFName, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE02Name, MainForm.strPsaEQTE02Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE03Name, MainForm.strPsaEQTE03Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE04Name, MainForm.strPsaEQTE04Name, "root_1");
            AddNode(tn2, "Maximum", "Maximum", "leaf_1");
            AddNode(tn2, "Reverse", "Reverse", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE05Name, MainForm.strPsaEQTE05Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            //tn2 = AddNode(tn1, MainForm.strPsaEQTE06Name, MainForm.strPsaEQTE06Name, "root_1");
            //AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE07Name, MainForm.strPsaEQTE07Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQTE08Name, MainForm.strPsaEQTE08Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC01Name, MainForm.strPsaEQIC01Name, "root_1");
            AddNode(tn2, "Pulse1-12V", "Pulse1-12V", "leaf_1");
            AddNode(tn2, "Pulse1-48V", "Pulse1-48V", "leaf_1");
            AddNode(tn2, "Pulse2-12V", "Pulse2-12V", "leaf_1");
            AddNode(tn2, "Pulse2-48V", "Pulse2-48V", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC02Pulse2aName, MainForm.strPsaEQIC02Pulse2aName, "root_1");
            AddNode(tn2, "Pulse2a", "Pulse2a", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC02Pulse3a3bName, MainForm.strPsaEQIC02Pulse3a3bName, "root_1");
            AddNode(tn2, "Pulse3a", "Pulse3a", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC03Name, MainForm.strPsaEQIC03Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC04Name, MainForm.strPsaEQIC04Name, "root_1");
            AddNode(tn2, "ByConnectors", "ByConnectors", "leaf_1");
            AddNode(tn2, "ByRelays", "ByRelays", "leaf_1");
            AddNode(tn2, "BySwitches", "BySwitches", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC05Name, MainForm.strPsaEQIC05Name, "root_1");
            AddNode(tn2, "Pulse I", "Pulse I", "leaf_1");
            AddNode(tn2, "Pulse II", "Pulse II", "leaf_1");
            AddNode(tn2, "Pulse III", "Pulse III", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC06Name, MainForm.strPsaEQIC06Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC10Name, MainForm.strPsaEQIC10Name, "root_1");
            AddNode(tn2, "Mode1", "Mode1", "leaf_1");
            AddNode(tn2, "Mode2", "Mode2", "leaf_1");
            AddNode(tn2, "Mode3", "Mode3", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC12_1Name, MainForm.strPsaEQIC12_1Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC12_2Name, MainForm.strPsaEQIC12_2Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strPsaEQIC13Name, MainForm.strPsaEQIC13Name, "root_1");
            AddNode(tn2, "General", "General", "leaf_1");

            treeView1_Save();
        }

        private TreeNode SearchNode(TreeNode node, string name)
        {
            for (int i = 0; i < node.Nodes.Count; i++)
            {
                if (node.Nodes[i].Name == name)
                {
                    return node.Nodes[i];
                }
            }
            return null;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
        }


        public TreeView GetTreeView()
        {
            return treeView1;
        }

        private void NavigateForm_LocationChanged(object sender, EventArgs e)
        {
            this.Location = new Point(0, 0);
        }

        private void NavigateForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void NavigateForm_Load(object sender, EventArgs e)
        {
            treeView1.AllowDrop = true;

            llf = new LimitLineForm(m_mf, treeView1);
            ctf = new CorrectionTableForm(m_mf, treeView1);
            ctf.LoadTransducers();
            Amplifier = new AmplifierForm(m_mf, treeView1);
            Amplifier.LoadAmplifier();
            SignalGenerator = new SignalGeneratorForm(m_mf, treeView1);
            SignalGenerator.LoadSignalGenerator();
            Oscilloscope = new OcsilloscopeForm(m_mf, treeView1);
            Oscilloscope.LoadOcsilloscope();
            currentProbe = new CurrentProbeForm(m_mf, treeView1);
            currentProbe.LoadCurrentProbe();
            voltageProbe = new VoltageProbeForm(m_mf, treeView1);
            voltageProbe.LoadVoltageProbe();
            voltageMeter = new VoltageMeterForm(m_mf, treeView1);
            voltageMeter.LoadVoltageMeter();
            warmBox = new WarmBoxForm(m_mf, treeView1);
            warmBox.LoadWarmBox();

            stf = new SampleTestForm(m_mf, treeView1);
            stf.LoadSampleTest();

            cwft = new CustomWaveFormTest_1(m_mf, treeView1);

            SystemRefresh();
            DeviceRefresh();
            SampleTestRefresh();
            CustomWaveFormTestRefresh();
        }

        private void NewWaveform(string str)
        {
            switch (str)
            {
                case MainForm.strBenzPowerSupplyRangeName:
                    if (benz_PowerSupplyRange == null )
                        benz_PowerSupplyRange = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzPowerSupplyRangeName, MainForm.strTestSuffix, false, "General", "General" );
                    break;

                case MainForm.strBenzLongTermOvervoltageName:
                    if (benz_LongTermOvervoltage == null)
                        benz_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzLongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBenzTransientOvervoltageName:
                    if (benz_TransientOvervoltage == null)
                        benz_TransientOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzTransientOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzJumpStartName:
                    if (benz_JumpStart == null)
                        benz_JumpStart = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzJumpStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBenzLoadDumpName:
                    if (benz_LoadDump == null)
                        benz_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzLoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBenzTransientUndervoltageName:
                    if (benz_TransientUndervoltage == null)
                        benz_TransientUndervoltage = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzTransientUndervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzVoltDecreaseAndIncreaseName:
                    if (benz_VoltDecreaseAndIncrease == null)
                        benz_VoltDecreaseAndIncrease = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzVoltDecreaseAndIncreaseName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBenzStartPulsesColdStartName:
                    if (benz_StartPulsesColdStart == null)
                        benz_StartPulsesColdStart = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzStartPulsesColdStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzVwDynamicReversePolarityName:
                    if (benz_DynamicReversePolarity == null)
                        benz_DynamicReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzVwDynamicReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBenzStartPulsesHotStartName:
                    if (benz_StartPulsesHotStart == null)
                        benz_StartPulsesHotStart = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzStartPulsesHotStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBenzStaticReversePolarityName:
                    if (benz_StaticReversePolarity == null)
                        benz_StaticReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzStaticReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzResetBehaviorName:
                    if (benz_ResetBehavior == null)
                        benz_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzSuperimposedAcVoltageName:
                    if (benz_SuperimposedAcVoltage == null)
                        benz_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzSuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzPinInterruptionName:
                    if (benz_PinInterruption == null)
                        benz_PinInterruption = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzPinInterruptionName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBenzShortTermInterruptionName:
                    if (benz_ShortTermInterruption == null)
                        benz_ShortTermInterruption = new WaveForm(m_mf, treeView1, MainForm.strBenzTestStandardName,
                                     MainForm.strBenzShortTermInterruptionName, MainForm.strTestSuffix, false, "General", "General");
                    break;



                case MainForm.strVwLoadDumpName:
                    if (vw_LoadDump == null)
                        vw_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwLoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwLongTermOvervoltageName:
                    if (vw_LongTermOvervoltage == null)
                        vw_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwLongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwTransientOvervoltageName:
                    if (vw_TransientOvervoltage == null)
                        vw_TransientOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwTransientOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwJumpStartName:
                    if (vw_JumpStart == null)
                        vw_JumpStart = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwJumpStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwResetBehaviorName:
                    if (vw_ResetBehavior == null)
                        vw_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwSlowDecreAndIncreVoltName:
                    if (vw_SlowDecreAndIncreVolt == null)
                        vw_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwSlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwSlowDecreQuickIncreVoltName:
                    if (vw_SlowDecreQuickIncreVolt == null)
                        vw_SlowDecreQuickIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwSlowDecreQuickIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwStartPulsesColdStartName:
                    if (vw_StartPulsesColdStart == null)
                        vw_StartPulsesColdStart = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwStartPulsesColdStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwTransientUndervoltageName:
                    if (vw_TransientUndervoltage == null)
                        vw_TransientUndervoltage = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwTransientUndervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strVwTransientUndervoltage03bName:
                    if (vw_TransientUndervoltage03b == null)
                        vw_TransientUndervoltage03b = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwTransientUndervoltage03bName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strVwVwDynamicReversePolarityName:
                    if (vw_DynamicReversePolarity == null)
                        vw_DynamicReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwVwDynamicReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwStartPulsesHotStartName:
                    if (vw_StartPulsesHotStart == null)
                        vw_StartPulsesHotStart = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwStartPulsesHotStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwStaticReversePolarityName:
                    if (vw_StaticReversePolarity == null)
                        vw_StaticReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwStaticReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strVwVehicleElectricalControlName:
                    if (vw_VehicleElectricalControl == null)
                        vw_VehicleElectricalControl = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwVehicleElectricalControlName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strVwSuperimposedAcVoltageName:
                    if (vw_SuperimposedAcVoltage == null)
                        vw_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwSuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strVwPinInterruptionsName:
                    if (vw_VehicleElectricalControl == null)
                        vw_VehicleElectricalControl = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwPinInterruptionsName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strVwBriefInterruptionsName:
                    if (vw_BriefInterruptions == null)
                        vw_BriefInterruptions = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwBriefInterruptionsName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strVwQuiescentCurrentName:
                    if (vw_QuiescentCurrentTest == null)
                        vw_QuiescentCurrentTest = new WaveForm(m_mf, treeView1, MainForm.strVwTestStandardName,
                                     MainForm.strVwQuiescentCurrentName, MainForm.strTestSuffix, false, "General", "General");
                    break;


                case MainForm.strBmwLoadDumpName:
                    if (bmw_LoadDump == null)
                        bmw_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwLoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwLongTermOvervoltageName:
                    if (bmw_LongTermOvervoltage == null)
                        bmw_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwLongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwTransientOvervoltageName:
                    if (bmw_TransientOvervoltage == null)
                        bmw_TransientOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwTransientOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwJumpStartFromZeroName:
                    if (bmw_JumpStartFromZero == null)
                        bmw_JumpStartFromZero = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwJumpStartFromZeroName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwJumpStartFromNotZeroName:
                    if (bmw_JumpStartFromNotZero == null)
                        bmw_JumpStartFromNotZero = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwJumpStartFromNotZeroName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwResetBehaviorName:
                    if (bmw_ResetBehavior == null)
                        bmw_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwSlowDecreAndIncreVoltName:
                    if (bmw_SlowDecreAndIncreVolt == null)
                        bmw_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwSlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwSlowDecreQuickIncreVoltName:
                    if (bmw_SlowDecreQuickIncreVolt == null)
                        bmw_SlowDecreQuickIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwSlowDecreQuickIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwStartPulsesColdStartName:
                    if (bmw_StartPulsesColdStart == null)
                        bmw_StartPulsesColdStart = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwStartPulsesColdStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwTransientUndervoltageName:
                    if (bmw_TransientUndervoltage == null)
                        bmw_TransientUndervoltage = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwTransientUndervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBmwTransientUndervoltage03bName:
                    if (bmw_TransientUndervoltage03b == null)
                        bmw_TransientUndervoltage03b = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwTransientUndervoltage03bName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBmwVwDynamicReversePolarityName:
                    if (bmw_DynamicReversePolarity == null)
                        bmw_DynamicReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwVwDynamicReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwStartPulsesHotStartName:
                    if (bmw_StartPulsesHotStart == null)
                        bmw_StartPulsesHotStart = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwStartPulsesHotStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwStaticReversePolarityName:
                    if (bmw_StaticReversePolarity == null)
                        bmw_StaticReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwStaticReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwVehicleElectricalControlName:
                    if (bmw_VehicleElectricalControl == null)
                        bmw_VehicleElectricalControl = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwVehicleElectricalControlName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBmwSuperimposedAcVoltageName:
                    if (bmw_SuperimposedAcVoltage == null)
                        bmw_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwSuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strBmwPinOpenCircuitName:
                    if (bmw_PinOpenCircuit == null)
                        bmw_PinOpenCircuit = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwPinOpenCircuitName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strBmwShortTermOpenCircuitName:
                    if (bmw_ShortTermOpenCircuit == null)
                        bmw_ShortTermOpenCircuit = new WaveForm(m_mf, treeView1, MainForm.strBmwTestStandardName,
                                     MainForm.strBmwShortTermOpenCircuitName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiLiLoadDumpName:
                    if (jili_LoadDump == null)
                        jili_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiLiLoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiLiLongTermOvervoltageName:
                    if (jili_LongTermOvervoltage == null)
                        jili_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiLiLongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiLiTransientOvervoltageName:
                    if (jili_TransientOvervoltage == null)
                        jili_TransientOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiLiTransientOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiLiJumpStartName:
                    if (jili_JumpStart == null)
                        jili_JumpStart = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiLiJumpStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliResetBehaviorName:
                    if (jili_ResetBehavior == null)
                        jili_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliSlowDecreAndIncreVoltName:
                    if (jili_SlowDecreAndIncreVolt == null)
                        jili_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliSlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliSlowDecreQuickIncreVoltName:
                    if (jili_SlowDecreQuickIncreVolt == null)
                        jili_SlowDecreQuickIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliSlowDecreQuickIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliStartPulsesColdStartName:
                    if (jili_StartPulsesColdStart == null)
                        jili_StartPulsesColdStart = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliStartPulsesColdStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliTransientUndervoltageName:
                    if (jili_TransientUndervoltage == null)
                        jili_TransientUndervoltage = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliTransientUndervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliDynamicReversePolarityName:
                    if (jili_DynamicReversePolarity == null)
                        jili_DynamicReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliDynamicReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliStartPulsesHotStartName:
                    if (jili_StartPulsesHotStart == null)
                        jili_StartPulsesHotStart = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliStartPulsesHotStartName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliStaticReversePolarityName:
                    if (jili_StaticReversePolarity == null)
                        jili_StaticReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliStaticReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strJiliVehicleElectricalControlName:
                    if (jili_VehicleElectricalControl == null)
                        jili_VehicleElectricalControl = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliVehicleElectricalControlName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strJiliSuperimposedAcVoltageName:
                    if (jili_SuperimposedAcVoltage == null)
                        jili_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliSuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;


                
                case MainForm.strJiliPinInterruptionName:
                    if (jili_SuperimposedAcVoltage == null)
                        jili_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliPinInterruptionName, MainForm.strTestSuffix, false, "General", "General");
                    break;


                case MainForm.strJiliShortTermInterruptionName:
                    if (iso16750_LoadDump == null)
                        iso16750_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strJiLiTestStandardName,
                                     MainForm.strJiliShortTermInterruptionName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750LoadDumpName:
                    if (iso16750_LoadDump == null)
                        iso16750_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750LoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750LongTermOvervoltageName:
                    if (iso16750_LongTermOvervoltage == null)
                        iso16750_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750LongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750TransientOvervoltageName:
                    if (iso16750_TransientOvervoltage == null)
                        iso16750_TransientOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750TransientOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750DirectDcSupplyVoltageName:
                    if (iso16750_DirectDcSupplyVoltage == null)
                        iso16750_DirectDcSupplyVoltage = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750DirectDcSupplyVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750MicroInterruption:
                    if (iso16750_MicroInterruption == null)
                        iso16750_MicroInterruption = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750MicroInterruption, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750ResetBehaviorName:
                    if (iso16750_ResetBehavior == null)
                        iso16750_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750ResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750SlowDecreAndIncreVoltName:
                    if (iso16750_SlowDecreAndIncreVolt == null)
                        iso16750_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750SlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750OpenCircuitName:
                    if (iso16750_OpenCircuit == null)
                        iso16750_OpenCircuit = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750OpenCircuitName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750ShortVoltageDropName:
                    if (iso16750_ShortVoltageDrop == null)
                        iso16750_ShortVoltageDrop = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750ShortVoltageDropName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO16750ReversePolarityName:
                    if (iso16750_ReversePolarity == null)
                        iso16750_ReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strBmwTransientUndervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strISO16750StartProfileName:
                    if (iso16750_StartProfile == null)
                        iso16750_StartProfile = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750StartProfileName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strISO16750SuperimposedAcVoltageName:
                    if (iso16750_SuperimposedAcVoltage == null)
                        iso16750_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                     MainForm.strISO16750SuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strGB28046LoadDumpName:
                    if (gb28046_LoadDump == null)
                        gb28046_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046LoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strGB28046LongTermOvervoltageName:
                    if (gb28046_LongTermOvervoltage == null)
                        gb28046_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046LongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strGB28046PowerSupplyName:
                    if (gb28046_PowerSupply == null)
                        gb28046_PowerSupply = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046PowerSupplyName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strGB28046ResetBehaviorName:
                    if (gb28046_ResetBehavior == null)
                        gb28046_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046ResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strGB28046SlowDecreAndIncreVoltName:
                    if (gb28046_SlowDecreAndIncreVolt == null)
                        gb28046_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046SlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strGB28046ShortVoltageDropName:
                    if (gb28046_ShortVoltageDrop == null)
                        gb28046_ShortVoltageDrop = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046ShortVoltageDropName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strGB28046StartProfileName:
                    if (gb28046_StartProfile == null)
                        gb28046_StartProfile = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046StartProfileName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strGB28046SuperimposedAcVoltageName:
                    if (gb28046_SuperimposedAcVoltage == null)
                        gb28046_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strGB28046TestStandardName,
                                     MainForm.strGB28046SuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780LoadDumpName:
                    if (iso21780_LoadDump == null)
                        iso21780_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780LoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780LongTermOvervoltageName:
                    if (iso21780_LongTermOvervoltage == null)
                        iso21780_LongTermOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780LongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780ShortTimeOvervoltageName:
                    if (iso21780_ShortTimeOvervoltage == null)
                        iso21780_ShortTimeOvervoltage = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780ShortTimeOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780NominalVoltageRangeName:
                    if (iso21780_NominalVoltageRange == null)
                        iso21780_NominalVoltageRange = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780NominalVoltageRangeName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780MicroInterruption:
                    if (iso21780_MicroInterruption == null)
                        iso21780_MicroInterruption = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780MicroInterruption, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780ResetBehaviorName:
                    if (iso21780_ResetBehavior == null)
                        iso21780_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780ResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780SlowDecreAndIncreVoltName:
                    if (iso21780_SlowDecreAndIncreVolt == null)
                        iso21780_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780SlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780TransitoryVoltageRangeName:
                    if (iso21780_TransitoryVoltageRange == null)
                        iso21780_TransitoryVoltageRange = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780TransitoryVoltageRangeName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780OverVoltageWithConsumerName:
                    if (iso21780_OverVoltageWithConsumer == null)
                        iso21780_OverVoltageWithConsumer = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780OverVoltageWithConsumerName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780StartProfileName:
                    if (iso21780_StartProfile == null)
                        iso21780_StartProfile = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780StartProfileName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strISO21780SuperimposedAcVoltageName:
                    if (iso21780_SuperimposedAcVoltage == null)
                        iso21780_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strISO21780TestStandardName,
                                     MainForm.strISO21780SuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;


                case MainForm.strFordCI210ContinuousPowerLineDisturbancesName:
                    if (ford_CI210ContinuousPowerLineDisturbances == null)
                        ford_CI210ContinuousPowerLineDisturbances = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordCI210ContinuousPowerLineDisturbancesName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strFordCI220TransientDisturbancesName:
                    if (ford_CI220TransientDisturbances == null)
                        ford_CI220TransientDisturbances = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordCI220TransientDisturbancesName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strFordM1CI220TransientDisturbancesName:
                    if (ford_M1CI220TransientDisturbances == null)
                        ford_M1CI220TransientDisturbances = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordM1CI220TransientDisturbancesName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strIFordCI222LoadDumpName:
                    if (ford_CI222LoadDump == null)
                        ford_CI222LoadDump = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strIFordCI222LoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strFordCI230PowerCyclingName:
                    if (ford_CI230PowerCycling == null)
                        ford_CI230PowerCycling = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordCI230PowerCyclingName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strFordCI250GroundVoltageImmunityName:
                    if (ford_CI250GroundVoltageImmunity == null)
                        ford_CI250GroundVoltageImmunity = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordCI250GroundVoltageImmunityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strFordCI260VoltageDropoutImmunityName:
                    if (ford_CI260VoltageDropoutImmunity == null)
                        ford_CI260VoltageDropoutImmunity = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordCI260VoltageDropoutImmunityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strFordV3CI260VoltageDropoutImmunityName:
                    if (ford_V3CI260VoltageDropoutImmunity == null)
                        ford_V3CI260VoltageDropoutImmunity = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordV3CI260VoltageDropoutImmunityName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strFordV5CI260VoltageDropoutImmunityName:
                    if (ford_V5CI260VoltageDropoutImmunity == null)
                        ford_V5CI260VoltageDropoutImmunity = new WaveForm(m_mf, treeView1, MainForm.strFordTestStandardName,
                                     MainForm.strFordV5CI260VoltageDropoutImmunityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strRenaultTE02SlowDecreAndIncreVoltName:
                    if (renault_TE02SlowDecreAndIncreVolt == null)
                        renault_TE02SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strRenaultTE02SlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;


                case MainForm.strRenaultTE03ResetBehaviorName:
                    if (renault_TE03ResetBehavior == null)
                        renault_TE03ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strRenaultTE03ResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strRenaultTE04NonUsualVoltageName:
                    if (renault_TE04NonUsualVoltage == null)
                        renault_TE04NonUsualVoltage = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strRenaultTE04NonUsualVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strRenaultIC03Pulse5b5cName:
                    if (renault_IC03Pulse5b5c == null)
                        renault_IC03Pulse5b5c = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strIFordCI222LoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strRenaultIC04MicroInterruptionName:
                    if (renault_IC04MicroInterruption == null)
                        renault_IC04MicroInterruption = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strRenaultIC04MicroInterruptionName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strRenaultIC05StartProfileName:
                    if (renault_IC05StartProfile == null)
                        renault_IC05StartProfile = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strRenaultIC05StartProfileName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strRenaultIC06SuperimposedAcVoltageName:
                    if (renault_IC06SuperimposedAcVoltage == null)
                        renault_IC06SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strRenaultTestStandardName,
                                     MainForm.strRenaultIC06SuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnDCPowerSupplyName:
                    if (changAn_DCPowerSupply == null)
                        changAn_DCPowerSupply = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnDCPowerSupplyName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnOverVoltageName:
                    if (changAn_OverVoltage == null)
                        changAn_OverVoltage = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnOverVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse10aName:
                    if (changAn_Pulse10a == null)
                        changAn_Pulse10a = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse10aName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse10bName:
                    if (changAn_Pulse10b == null)
                        changAn_Pulse10b = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse10bName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse10cName:
                    if (changAn_Pulse10c == null)
                        changAn_Pulse10c = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse10cName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse4a4dName:
                    if (changAn_Pulse4a4d == null)
                        changAn_Pulse4a4d = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse4a4dName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse4eName:
                    if (changAn_Pulse4e == null)
                        changAn_Pulse4e = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse4eName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse4f4kName:
                    if (changAn_Pulse4f4k == null)
                        changAn_Pulse4f4k = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse4f4kName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse7aName:
                    if (changAn_Pulse7a == null)
                        changAn_Pulse7a = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse7aName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse7bName:
                    if (changAn_Pulse7b == null)
                        changAn_Pulse7b = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse7bName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse7cName:
                    if (changAn_Pulse7c == null)
                        changAn_Pulse7c = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse7cName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strChangAnPulse7dName:
                    if (changAn_Pulse7d == null)
                        changAn_Pulse7d = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse7dName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse7eName:
                    if (changAn_Pulse7e == null)
                        changAn_Pulse7e = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse7eName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse8aName:
                    if (changAn_Pulse8a == null)
                        changAn_Pulse8a = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse8aName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse8bName:
                    if (changAn_Pulse8b == null)
                        changAn_Pulse8b = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse8bName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse8cName:
                    if (changAn_Pulse8c == null)
                        changAn_Pulse8c = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse8cName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse8dName:
                    if (changAn_Pulse8d == null)
                        changAn_Pulse8d = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse8dName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse8eName:
                    if (changAn_Pulse8e == null)
                        changAn_Pulse8e = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse8eName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse9aName:
                    if (changAn_Pulse9a == null)
                        changAn_Pulse9a = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse9aName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse9bName:
                    if (changAn_Pulse9b == null)
                        changAn_Pulse9b = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse9bName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnPulse9cName:
                    if (changAn_Pulse9c == null)
                        changAn_Pulse9c = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse9cName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangAnReverseVoltageName:
                    if (changAn_ReverseVoltage == null)
                        changAn_ReverseVoltage = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnReverseVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strChangAnPulse10dName:
                    if (ford_CI250GroundVoltageImmunity == null)
                        ford_CI250GroundVoltageImmunity = new WaveForm(m_mf, treeView1, MainForm.strChangAnTestStandardName,
                                     MainForm.strChangAnPulse10dName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengDynamicReversePolarityName:
                    if (changCheng_DynamicReversePolarity == null)
                        changCheng_DynamicReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengDynamicReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;


                case MainForm.strChangChengLoadDumpName:
                    if (changCheng_LoadDump == null)
                        changCheng_LoadDump = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengLoadDumpName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengLongTermOvervoltageName:
                    if (changCheng_ResetBehavior == null)
                        changCheng_ResetBehavior = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengLongTermOvervoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengResetBehaviorName:
                    if (renault_IC03Pulse5b5c == null)
                        renault_IC03Pulse5b5c = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengResetBehaviorName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengShortVoltageDropName:
                    if (changCheng_ShortVoltageDrop == null)
                        changCheng_ShortVoltageDrop = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengShortVoltageDropName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengSlowDecreAndIncreVoltName:
                    if (changCheng_SlowDecreAndIncreVolt == null)
                        changCheng_SlowDecreAndIncreVolt = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengSlowDecreAndIncreVoltName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengStartProfileName:
                    if (changCheng_StartProfile == null)
                        changCheng_StartProfile = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengStartProfileName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengStaticReversePolarityName:
                    if (changCheng_StaticReversePolarity == null)
                        changCheng_StaticReversePolarity = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengStaticReversePolarityName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strChangChengSuperimposedAcVoltageName:
                    if (changCheng_SuperimposedAcVoltage == null)
                        changCheng_SuperimposedAcVoltage = new WaveForm(m_mf, treeView1, MainForm.strChangChengTestStandardName,
                                     MainForm.strChangChengSuperimposedAcVoltageName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC01Name:
                    if (psa_EQIC01 == null)
                        psa_EQIC01 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC01Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC02Pulse2aName:
                    if (psa_EQIC02Pulse2a == null)
                        psa_EQIC02Pulse2a = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC02Pulse2aName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC02Pulse3a3bName:
                    if (psa_EQIC02Pulse3a3b == null)
                        psa_EQIC02Pulse3a3b = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC02Pulse3a3bName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC02Name:
                    if (psa_EQIC02 == null)
                        psa_EQIC02 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC02Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC03Name:
                    if (psa_EQIC03 == null)
                        psa_EQIC03 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC03Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC04Name:
                    if (psa_EQIC04 == null)
                        psa_EQIC04 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC04Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC05Name:
                    if (psa_EQIC05 == null)
                        psa_EQIC05 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC05Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC06Name:
                    if (psa_EQIC06 == null)
                        psa_EQIC06 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC06Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC10Name:
                    if (psa_EQIC10 == null)
                        psa_EQIC10 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC10Name, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strPsaEQIC12_1Name:
                    if (psa_EQIC12_1 == null)
                        psa_EQIC12_1 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC12_1Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC12_2Name:
                    if (psa_EQIC12_2 == null)
                        psa_EQIC12_2 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC12_2Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQIC13Name:
                    if (psa_EQIC13 == null)
                        psa_EQIC13 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQIC13Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE01TmaxEFName:
                    if (psa_EQTE01TmaxEF == null)
                        psa_EQTE01TmaxEF = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE01TmaxEFName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE01TminEFName:
                    if (psa_EQTE01TminEF == null)
                        psa_EQTE01TminEF = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE01TminEFName, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE02Name:
                    if (psa_EQTE02 == null)
                        psa_EQTE02 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE02Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE03Name:
                    if (psa_EQTE03 == null)
                        psa_EQTE03 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE03Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE04Name:
                    if (psa_EQTE04 == null)
                        psa_EQTE04 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE04Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE05Name:
                    if (psa_EQTE05 == null)
                        psa_EQTE05 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE05Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE06Name:
                    if (psa_EQTE06 == null)
                        psa_EQTE06 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE06Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                case MainForm.strPsaEQTE07Name:
                    if (psa_EQTE07 == null)
                        psa_EQTE07 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE07Name, MainForm.strTestSuffix, false, "General", "General");
                    break;
                case MainForm.strPsaEQTE08Name:
                    if (psa_EQTE08 == null)
                        psa_EQTE08 = new WaveForm(m_mf, treeView1, MainForm.strPsaTestStandardName,
                                     MainForm.strPsaEQTE08Name, MainForm.strTestSuffix, false, "General", "General");
                    break;

                default:
                    break;
            }

        }


        //add node
        private TreeNode AddNode(TreeNode parent, string name, string text, string tag)
        {
            TreeNode tn = parent.Nodes.Add(text);
            tn.Name = name;
            if (MainForm.iLan == 1)
                tn.Text = text;
            else
                tn.Text = name;

            tn.Tag = tag;
            if (tag == "leaf_1" || tag == "leaf_2" )
            {
                tn.ImageIndex = 2;
                tn.SelectedImageIndex = 2;
            }
            return tn;
        }

        private void treeView1_AfterExpand(object sender, TreeViewEventArgs e)
        {
            e.Node.ImageIndex = 1;
            e.Node.SelectedImageIndex = 1;
        }

        private void treeView1_AfterCollapse(object sender, TreeViewEventArgs e)
        {
            e.Node.ImageIndex = 0;
            e.Node.SelectedImageIndex = 0;
        }

        bool bNewFolder;
        private void treeView1_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            TreeNode tn = e.Node;
            string label = e.Label;
            TreeNode parent = tn.Parent;

            if (tn.Level == 0)
            {
                e.CancelEdit = true;
                return;
            }
            if (tn.Tag.ToString() == "leaf_1" || tn.Tag.ToString() == "subroot_1" || tn.Tag.ToString() == "root_1" || tn.Tag.ToString() == "leaf_2" )
            {
                e.CancelEdit = true;
                return;
            }

            if ((label == null) || (label == ""))
            {
                e.CancelEdit = true;
                if (bNewFolder)
                    tn.Remove();
                bNewFolder = false;
                return;
            }

            for (int i = 0; i < parent.Nodes.Count; i++)
            {
                if (parent.Nodes[i].Text == label)
                {
                    e.CancelEdit = true;
                    bNewFolder = false;
                    return;
                }
            }

            label = Utils.TrimEndSpaces(label);
            if ((label == "") || (label == tn.Text))
            {
                e.CancelEdit = true;
                return;
            }

            if (bNewFolder)
            {
                tn.Name = tn.Text = label;
                string path = "";
                TreeNode tnTmp = tn;
                while ((tnTmp != null) && (tnTmp.Level >= 0))
                {
                    if (path != "")
                        path = "\\" + path;
                    path = tnTmp.Name + path;
                    tnTmp = tnTmp.Parent;
                }
                Directory.CreateDirectory(MainForm.m_DataDir + "\\" + path);
            }
            else // Rename
            {
                TreeNode tnAncestor = GetAncestor(tn);

                if ((tn.Tag.ToString() == "root") || (tn.Tag.ToString() == "subroot"))
                {
                    e.CancelEdit = true;
                    return;
                }
                string strSuffix = MainForm.GetSuffix(tnAncestor.Name);
                RenameNode(tn, label, strSuffix);
            }
            bNewFolder = false;
        }

        private void RenameNode(TreeNode tn, string newName, string suffix)
        {
            if (newName == null)
                return;

            if (tn.Tag.ToString() == "leaf")
            {
                string oldFileName = "";
                TreeNode parent = tn.Parent;
                while (parent != null)
                {
                    if (oldFileName != "")
                        oldFileName = "\\" + oldFileName;
                    oldFileName = parent.Name + oldFileName;
                    parent = parent.Parent;
                }
                string newFileName = oldFileName;
                oldFileName += ("\\" + tn.Name + suffix);
                newFileName += ("\\" + newName + suffix);
                oldFileName = MainForm.m_DataDir + "\\" + oldFileName;
                newFileName = MainForm.m_DataDir + "\\" + newFileName;
                File.Copy(oldFileName, newFileName);
                File.Delete(oldFileName);
                tn.Name = newName;
                tn.Text = newName;
            }
            else if (tn.Tag.ToString() == "folder")
            {
                string srcDir = "";
                TreeNode parent = tn;
                while (parent != null)
                {
                    if (srcDir != "")
                        srcDir = "\\" + srcDir;
                    srcDir = parent.Name + srcDir;
                    parent = parent.Parent;
                }
                srcDir = MainForm.m_DataDir + "\\" + srcDir;
                string[] strs = srcDir.Split('\\');
                string dstDir = "";
                for (int i = 0; i < strs.Length - 1; i++)
                {
                    if (dstDir != "")
                        dstDir += "\\";
                    dstDir += strs[i];
                }
                dstDir += ("\\" + newName);
                Directory.Move(srcDir, dstDir);
                tn.Name = newName;
            }
        }

        private string GetDir(TreeNode tn)
        {
            TreeNode tnFolder = tn;
            string strDir = "";

            while (tnFolder != null)
            {
                strDir = tnFolder.Name + "\\" + strDir;
                tnFolder = tnFolder.Parent;
            }

            strDir = MainForm.m_DataDir + "\\" + strDir;
            strDir = strDir.TrimEnd("\\".ToCharArray());
            return strDir;
        }

        private void MoveDirectory(string strSrcDir, string strDstDir)
        {
            DirectoryInfo diroot = new DirectoryInfo(strSrcDir);
            if (!Directory.Exists(strDstDir))
                Directory.CreateDirectory(strDstDir);

            FileInfo[] fileinfo = diroot.GetFiles();
            foreach (FileInfo fi in fileinfo)
            {
                string fileName = fi.FullName;
                string[] strs = fileName.Split('\\');
                string dstFileName = strDstDir + "\\" + strs[strs.Length - 1];
                File.Copy(fi.FullName, dstFileName);
            }
            DirectoryInfo[] dirinfo = diroot.GetDirectories();
            foreach (DirectoryInfo di in dirinfo)
            {
                string dirName = di.FullName;
                string[] strs = dirName.Split('\\');
                string dstDirName = strDstDir + "\\" + strs[strs.Length - 1];
                if (!Directory.Exists(dstDirName))
                    Directory.CreateDirectory(dstDirName);
                MoveDirectory(di.FullName, dstDirName);
            }
        }

        private string GetFileName(TreeNode tn)
        {
            TreeNode tnAncestor = GetAncestor(tn);
            string fileName = "";
            TreeNode tn1 = tn;

            while (tn1 != null)
            {
                fileName = tn1.Name + "\\" + fileName;
                tn1 = tn1.Parent;
            }
            fileName = fileName.TrimEnd("\\".ToCharArray());
            fileName = MainForm.m_DataDir + "\\" + fileName + MainForm.GetSuffix(tnAncestor.Name);
            return fileName;
        }

        private Point Position = new Point(0, 0);
        private void treeView1_DragDrop(object sender, DragEventArgs e)
        {
            TreeNode myNode = null;
            if (e.Data.GetDataPresent(typeof(TreeNode)))
            {
                myNode = (TreeNode)(e.Data.GetData(typeof(TreeNode)));
            }
            else
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("出错");
                else
                    MessageBox.Show("error");
            }
            Position.X = e.X;
            Position.Y = e.Y;
            Position = treeView1.PointToClient(Position);
            TreeNode DropNode = this.treeView1.GetNodeAt(Position);

            if (myNode == null || (myNode.Tag != "folder" && myNode.Tag != "leaf") || myNode.Level < 2)
                return;

            TreeNode srcTnAncestor = GetAncestor(myNode);

            
            if (DropNode != null)
            {
                if (DropNode.Parent != myNode)
                {
                    if (DropNode != myNode)
                    {
                        if ((DropNode.Tag.ToString() == "folder") || (DropNode.Tag.ToString() == "subroot"))
                        {
                            TreeNode dstTnAncestor = GetAncestor(DropNode);
                            if (srcTnAncestor.Name != dstTnAncestor.Name)
                                return;

                            string dstDir = GetDir(DropNode);

                            if (myNode.Tag == "leaf")
                            {
                                string fileName = GetFileName(myNode);
                                string newFileName = dstDir + "\\" + Path.GetFileName(fileName);
                                File.Copy(fileName, newFileName);
                                File.Delete(fileName);
                                myNode.Remove();
                                TreeNode newTn = new TreeNode();
                                newTn.Text = myNode.Text;
                                newTn.SelectedImageIndex = MainForm.GetImageIndex(srcTnAncestor.Name);
                                newTn.ImageIndex = MainForm.GetImageIndex(srcTnAncestor.Name);
                                DropNode.Nodes.Add(newTn);
                            }
                            else if (myNode.Tag == "folder")
                            {
                                string srcDir = GetDir(myNode);
                                string tmpDir = MainForm.m_DataDir + "\\" + myNode.Text;
                                MoveDirectory(srcDir, tmpDir);
                                Directory.Delete(srcDir, true);
                                MoveDirectory(tmpDir, dstDir + "\\" + myNode.Text);
                                Directory.Delete(tmpDir, true);

                                myNode.Remove();
                                DropNode.Nodes.Clear();
                                Utils.BuildNodes(DropNode, dstDir, MainForm.GetSuffix(dstTnAncestor.Name), MainForm.GetImageIndex(dstTnAncestor.Name));
                            }
                        }
                    }
                }
            }
        }

        private void treeView1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TreeNode)))
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.None;
        }

        private void treeView1_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DoDragDrop(e.Item, DragDropEffects.Move);
            }
        }

        /// <summary>
        /// mouseup eventargs(arguments)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeView1_MouseUp(object sender, MouseEventArgs e)
        {
            TreeView treev = sender as TreeView;//get the treeview from sender as treeview 
            Point point = treev.PointToClient(Cursor.Position);//get the point from cursor.position 
            TreeViewHitTestInfo info = treev.HitTest(point.X, point.Y);//get the treeviewhittestinfo from treview.hittest method
            TreeNode node = info.Node; //get node from treeviewhittestinfo

            if (node != null && MouseButtons.Right == e.Button)//node not null and right clicked
            {
                treev.SelectedNode = node;//info.node as/is the selectednode

                if (node.Tag.ToString() == "leaf")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = false;
                    editToolStripMenuItem.Enabled = true;
                    removeToolStripMenuItem.Enabled = true;
                    folderToolStripMenuItem.Enabled = false;
                    renameToolStripMenuItem.Enabled = true;
                    copyToolStripMenuItem.Enabled = true;
                    pasteToolStripMenuItem.Enabled = false;
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }
                else if (node.Tag.ToString() == "folder")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = true;
                    editToolStripMenuItem.Enabled = false;
                    removeToolStripMenuItem.Enabled = true;
                    folderToolStripMenuItem.Enabled = true;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = CheckCopy(node);
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }
                else if (node.Tag.ToString() == "subroot")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = true;
                    editToolStripMenuItem.Enabled = false;
                    removeToolStripMenuItem.Enabled = false;
                    folderToolStripMenuItem.Enabled = true;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = CheckCopy(node);
                    if (node.Name == "SavedTest")
                    {
                        newToolStripMenuItem.Enabled = false;
                        editToolStripMenuItem.Enabled = false;
                        removeToolStripMenuItem.Enabled = false;
                        folderToolStripMenuItem.Enabled = true;
                        renameToolStripMenuItem.Enabled = false;
                        copyToolStripMenuItem.Enabled = false;
                        pasteToolStripMenuItem.Enabled = CheckCopy(node);
                    }
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }
                else if (node.Tag.ToString() == "root")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = false;
                    editToolStripMenuItem.Enabled = false;
                    removeToolStripMenuItem.Enabled = false;
                    folderToolStripMenuItem.Enabled = false;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = CheckCopy(node);
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }
                else if (node.Tag.ToString() == "root_1")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = false;
                    editToolStripMenuItem.Enabled = false;
                    removeToolStripMenuItem.Enabled = false;
                    folderToolStripMenuItem.Enabled = false;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = false;
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }
                else if (node.Tag.ToString() == "subroot_1")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = false;
                    editToolStripMenuItem.Enabled = false;
                    removeToolStripMenuItem.Enabled = false;
                    folderToolStripMenuItem.Enabled = false;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = false;
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }
                else if (node.Tag.ToString() == "leaf_1")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = false;
                    editToolStripMenuItem.Enabled = true;
                    removeToolStripMenuItem.Enabled = false;
                    folderToolStripMenuItem.Enabled = false;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = false;
                    addToSampleTestToolStripMenuItem.Enabled = true;
                }
                else if (node.Tag.ToString() == "leaf_2")
                {
                    treev.ContextMenuStrip = contextMenuStrip;
                    newToolStripMenuItem.Enabled = false;
                    editToolStripMenuItem.Enabled = true;
                    removeToolStripMenuItem.Enabled = false;
                    folderToolStripMenuItem.Enabled = false;
                    renameToolStripMenuItem.Enabled = false;
                    copyToolStripMenuItem.Enabled = false;
                    pasteToolStripMenuItem.Enabled = false;
                    addToSampleTestToolStripMenuItem.Enabled = false;
                }

                if (node.Level == 0)
                    refreshToolStripMenuItem.Enabled = true;
                else
                    refreshToolStripMenuItem.Enabled = false;

                if ((node.Level > 0) && (Ancestor(node) == "SavedTest"))
                {
                    if (node.Tag.ToString() == "leaf")
                    {
                        newToolStripMenuItem.Enabled = false;
                        editToolStripMenuItem.Enabled = true;
                        removeToolStripMenuItem.Enabled = true;
                        folderToolStripMenuItem.Enabled = false;
                        renameToolStripMenuItem.Enabled = false;
                        copyToolStripMenuItem.Enabled = false;
                        pasteToolStripMenuItem.Enabled = false;
                    }
                    else if (node.Tag.ToString() == "folder")
                    {
                        newToolStripMenuItem.Enabled = false;
                        editToolStripMenuItem.Enabled = false;
                        removeToolStripMenuItem.Enabled = true;
                        folderToolStripMenuItem.Enabled = true;
                        renameToolStripMenuItem.Enabled = false;
                        copyToolStripMenuItem.Enabled = false;
                        pasteToolStripMenuItem.Enabled = CheckCopy(node);
                    }
                }

                this.contextMenuStrip.Show(treev, point);
            }
        }

        private string Ancestor(TreeNode node)
        {
            TreeNode tn1 = node;

            while (tn1.Level > 0)
            {
                tn1 = tn1.Parent;
            }
            return tn1.Name;
        }
        /// <summary>
        /// treeview nodemouse doubleclick event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode tn = e.Node;//the current node 

            if (tn == null)
                return;

            if (tn.Tag.ToString() != "leaf" && tn.Tag.ToString() != "leaf_1" && tn.Tag.ToString() != "leaf_2")
                return;

            if (tn.Tag.ToString() == "leaf_1")
            {
                EditStandardTest(tn);//edit the standart test 
                return;
            }
            else if (tn.Tag.ToString() == "leaf_2")
            {
                EditStandardCommonInfo(tn);
            }

            TreeNode tnAncestor = GetAncestor(tn);

            NewWaveform(tnAncestor.Name);//fisrt , instantiate form from the str 

            switch (tnAncestor.Name)//select the user test form
            {
                case MainForm.strLimitName:
                    llf.Edit(tn);
                    break;
                case MainForm.strCorrectionTableName:
                    ctf.Edit(tn);
                    break;
                case MainForm.strAmplifierName:
                    Amplifier.Edit(tn);
                    break;
                case MainForm.strSignalGeneratorName:
                    SignalGenerator.Edit(tn);
                    break;
                case MainForm.strOcsilloscopeName:
                    Oscilloscope.Edit(tn);
                    break;
                case MainForm.strCurrentProbeName:
                    currentProbe.Edit(tn);
                    break;
                case MainForm.strVoltageProbeName:
                    voltageProbe.Edit(tn);
                    break;
                case MainForm.strVoltageMeterName:
                    voltageMeter.Edit(tn);
                    break;
                case MainForm.strWarmBoxName:
                    warmBox.Edit(tn);
                    break;

                case MainForm.strCustomWaveFormTestName:
                    cwft.Edit(tn);
                    break;

                case MainForm.strSampleTestName:
                    stf.Edit(tn);
                    break;

                default:
                    break;
            }
        }

        TreeNode GetAncestor(TreeNode tn)
        {
            TreeNode parent = tn;

            while ((parent.Tag.ToString() != "subroot") && (parent.Tag.ToString() != "subroot_1")
                 && parent.Tag.ToString() != "root_1")
            {
                parent = parent.Parent;
                if (parent == null)
                    break;
            }

            return parent;
        }

        private void Remove(TreeNode tn)
        {
            string path = "";
            TreeNode tnTmp = tn;

            if (tn.Text == "")
            {
                tn.Remove();
                return;
            }

            while ((tnTmp != null) && (tnTmp.Level >= 0))
            {
                if (path != "")
                    path = "\\" + path;
                path = tnTmp.Name + path;
                tnTmp = tnTmp.Parent;
            }

            path = MainForm.m_DataDir + "\\" + path;
            string suffix = GetSuffix(tn);
            if (File.Exists(path + suffix))
                File.Delete(path + suffix);
            else if (Directory.Exists(path))
                Directory.Delete(path, true);

            tn.Remove();
            return;
        }

        private string GetSuffix(TreeNode tn)
        {
            TreeNode tnAncestor = GetAncestor(tn);

            return MainForm.GetSuffix(tnAncestor.Name);
        }
        
        private void contextMenuStrip_Click(object sender, EventArgs e)
        {
            TreeNode NodeID = treeView1.SelectedNode;
           
            TreeNode tnAncestor = GetAncestor(NodeID);

            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item != null)
            {
                string str = item.Text.ToString();

                if (str.StartsWith("New Folder") || str.StartsWith("新建文件夹"))
                {
                    TreeNode tnNew = new TreeNode();
                    tnNew.Text = "";
                    tnNew.Tag = "folder";
                    tnNew.ImageIndex = 1;
                    tnNew.SelectedImageIndex = 1;
                    NodeID.Nodes.Add(tnNew);
                    NodeID.Expand();
                    bNewFolder = true;
                    tnNew.BeginEdit();
                }
                else if (str.StartsWith("New") || str.StartsWith("新建"))
                {
                  
                    NewWaveform(tnAncestor.Name);

                   
                    switch (tnAncestor.Name)
                    {
                        case MainForm.strLimitName:
                            llf.New(NodeID);
                            break;
                        case MainForm.strCorrectionTableName:
                            ctf.New(NodeID);
                            break;
                        case MainForm.strAmplifierName:
                            Amplifier.New(NodeID);
                            break;
                        case MainForm.strSignalGeneratorName:
                            SignalGenerator.New(NodeID);
                            break;
                        case MainForm.strOcsilloscopeName:
                            Oscilloscope.New(NodeID);
                            break;
                        case MainForm.strCurrentProbeName:
                            currentProbe.New(NodeID);
                            break;
                        case MainForm.strVoltageProbeName:
                            voltageProbe.New(NodeID);
                            break;
                        case MainForm.strVoltageMeterName:
                            voltageMeter.New(NodeID);
                            break;
                        case MainForm.strWarmBoxName:
                            warmBox.New(NodeID);
                            break;

                        case MainForm.strSampleTestName:
                            stf.New(NodeID);
                            break;

                        case MainForm.strCustomWaveFormTestName:
                            cwft.New(NodeID);
                            break;

                        default:
                            break;
                    }
                }
                else if (str.StartsWith("Edit") || str.StartsWith("打开"))
                {
                    if (NodeID.Tag.ToString() == "leaf_1")
                    {
                        EditStandardTest(NodeID);//edit standart test 
                    }
                    else
                    {
                        NewWaveform(tnAncestor.Name);//new waveform from str name 
                        //open the true form from str name 
                        switch (tnAncestor.Name)
                        {
                            case MainForm.strLimitName:
                                llf.Edit(NodeID);
                                break;
                            case MainForm.strCorrectionTableName:
                                ctf.Edit(NodeID);
                                break;
                            case MainForm.strAmplifierName:
                                Amplifier.Edit(NodeID);
                                break;
                            case MainForm.strSignalGeneratorName:
                                SignalGenerator.Edit(NodeID);
                                break;
                            case MainForm.strOcsilloscopeName:
                                Oscilloscope.Edit(NodeID);
                                break;
                            case MainForm.strVoltageProbeName:
                                voltageProbe.Edit(NodeID);
                                break;
                            case MainForm.strCurrentProbeName:
                                currentProbe.Edit(NodeID);
                                break;
                            case MainForm.strVoltageMeterName:
                                voltageMeter.Edit(NodeID);
                                break;
                            case MainForm.strWarmBoxName:
                                warmBox.Edit(NodeID);
                                break;

                            case MainForm.strSampleTestName:
                                stf.Edit(NodeID);
                                break;
                            case MainForm.strCustomWaveFormTestName:
                                cwft.Edit(NodeID);
                                break;

                            default:
                                break;
                        }
                    }
                }
                else if (str.StartsWith("Copy") || str.StartsWith("复制"))
                {
                    CopyNode = NodeID;//复制节点信息treenode
                }
                else if (str.StartsWith("Paste") || str.StartsWith("粘贴"))
                {
                    string suffix = GetSuffix(NodeID);//get the suffix
                    CopyFile(NodeID, suffix);
                }
                else if (str.StartsWith("Remove") || str.StartsWith("删除"))
                {
                    string str1 = "Are you sure to remove this item?";
                    string str2 = "Alert";
                    if (MainForm.iLan == 1)
                    {
                        str1 = "确定要删除该项？";
                        str2 = "提示";
                    }
                    if (MessageBox.Show(str1, str2,
                                        MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        Remove(NodeID);
                    }
                }
                else if (str.StartsWith("Rename") || str.StartsWith("重命名"))
                {
                    NodeID.BeginEdit();
                }
                else if (str.StartsWith("Refresh") || str.StartsWith("刷新"))
                {
                    if (NodeID.Level == 0)
                    {
                        switch (NodeID.Name)
                        {
                            case "Device":
                                DeviceRefresh();
                                break;
                            case "CustomWaveFormTest":
                                CustomWaveFormTestRefresh();
                                break;
                            case MainForm.strSampleTestName:
                                SampleTestRefresh();
                                break;

                            default:
                                break;
                        }
                    }
                }
                else if (str.StartsWith("Add") || str.StartsWith("添加"))
                {
                    string testStandard = "";
                    string testItem = "";
                    string testLevel = "";
                    string testSeverity = "";

                    if (NodeID.Parent.Tag.ToString() == "subroot_1")//4级结构
                    {
                        testSeverity = NodeID.Text;
                        testLevel = NodeID.Parent.Name;
                        testItem = NodeID.Parent.Parent.Name;
                        testStandard = NodeID.Parent.Parent.Parent.Name;
                        stf.AddTestSequence(testStandard + "\\" + testItem + "\\" + testLevel + "\\" + testSeverity);
                    }
                    else//3级结构
                    {
                        testLevel = NodeID.Text;
                        testItem = NodeID.Parent.Name;
                        testStandard = NodeID.Parent.Parent.Name;
                        stf.AddTestSequence(testStandard + "\\" + testItem + "\\" + testLevel);
                    }
                }
            }
        }

        TreeNode CopyNode = null;
        private bool CheckCopy(TreeNode folderNode)
        {
            if ((CopyNode == null) || (folderNode == null))
                return false;

            TreeNode tnAncestor_1 = GetAncestor(CopyNode);
            TreeNode tnAncestor_2 = GetAncestor(folderNode);

            if ((tnAncestor_1 == null) || (tnAncestor_2 == null))
                return false;

            if (tnAncestor_1.Name.ToString() == tnAncestor_2.Name.ToString())
                return true;

            return false;
        }

        private void CopyFile(TreeNode dstNode, string strSuffix)
        {
            string dstName = CopyNode.Text;
            ArrayList al = new ArrayList();
            for (int i = 0; i < dstNode.Nodes.Count; i++)
            {
                if (dstNode.Nodes[i].Tag.ToString() == "leaf")
                    al.Add(dstNode.Nodes[i].Name);
            }

            int iNum = 0;
            bool bGoOn;
            while (true)
            {
                bGoOn = false;
                iNum++;
                for (int i = 0; i < al.Count; i++)
                {
                    if (dstName == (string)al[i])
                    {
                        dstName = "Copy" + iNum.ToString() + " " + CopyNode.Text;
                        bGoOn = true;
                        break;
                    }
                }
                if (!bGoOn)
                    break;
            }

            string srcFileName = GetDir(CopyNode) + strSuffix;
            string dstFileName = GetDir(dstNode) + "\\" + dstName + strSuffix;
            if (File.Exists(srcFileName))
                File.Copy(srcFileName, dstFileName, true);

            TreeNode tnNew = new TreeNode();
            tnNew.Name = tnNew.Text = dstName;
            tnNew.ImageIndex = tnNew.SelectedImageIndex = CopyNode.ImageIndex;
            tnNew.Tag = "leaf";
            dstNode.Nodes.Insert(0, tnNew);
        }

        public void SystemRefresh()
        {
            TreeNode tn = treeView1.Nodes[0];

            TreeNode tn1 = tn.Nodes[0];
            tn1.Nodes.Clear();
            Utils.BuildNodes(tn, MainForm.strCorrectionTableDir, MainForm.strCorrectionTableSuffix, MainForm.GetImageIndex(MainForm.strCorrectionTableName));
        }

        public void DeviceRefresh()
        {
            TreeNode tn = treeView1.Nodes[1];

            tn.Nodes[0].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[0], MainForm.strSignalGeneratorDir, MainForm.strSignalGeneratorSuffix, MainForm.GetImageIndex(MainForm.strSignalGeneratorName));
            tn.Nodes[1].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[1], MainForm.strOcsilloscopeDir, MainForm.strOcsilloscopeSuffix, MainForm.GetImageIndex(MainForm.strOcsilloscopeName));
            tn.Nodes[2].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[2], MainForm.strAmplifierDir, MainForm.strAmplifierSuffix, MainForm.GetImageIndex(MainForm.strAmplifierName));
            tn.Nodes[3].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[3], MainForm.strCurrentProbeDir, MainForm.strCurrentProbeSuffix, MainForm.GetImageIndex(MainForm.strCurrentProbeName));
            tn.Nodes[4].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[4], MainForm.strVoltageProbeDir, MainForm.strVoltageProbeSuffix, MainForm.GetImageIndex(MainForm.strVoltageProbeName));
        }

        public void SampleTestRefresh()
        {
            TreeNode tn = treeView1.Nodes[3];

            tn.Nodes.Clear();
            Utils.BuildNodes(tn, MainForm.strSampleTestDir, MainForm.strSampleTestSuffix, MainForm.GetImageIndex(MainForm.strSampleTestName));
        }

        public void CustomWaveFormTestRefresh()
        {
            TreeNode tn = treeView1.Nodes[4];

            tn.Nodes.Clear();
            Utils.BuildNodes(tn, MainForm.strCustomWaveFormTestDir, MainForm.strCustomWaveFormTestSuffix, MainForm.GetImageIndex(MainForm.strCustomWaveFormTestName));
        }

        public LimitLineForm GetLimitLineForm()
        {
            return llf;
        }
        public CorrectionTableForm GetCorrectionTable()
        {
            return ctf;
        }
        public AmplifierForm GetAmplifierForm()
        {
            return Amplifier;
        }
        public CurrentProbeForm GetCurrentProbeForm()
        {
            return currentProbe;
        }
        public VoltageProbeForm GetVoltageProbeForm()
        {
            return voltageProbe;
        }
        public VoltageMeterForm GetVoltageMeterForm()
        {
            return voltageMeter;
        }
        public WarmBoxForm GetWarmBox()
        {
            return warmBox;
        }

        public SignalGeneratorForm GetSignalGeneratorForm()
        {
            return SignalGenerator;
        }
        public OcsilloscopeForm GetOscilloscopeForm()
        {
            return Oscilloscope;
        }
        public WaveForm GetBenz_PowerSupplyRange()
        {
            return benz_PowerSupplyRange;
        }

        public void EditStandardTest(TreeNode tn)
        {
            string testStandard = "";
            string testItem = "";
            string testLevel = "";
            string testSeverity = "";

            if (tn.Parent.Tag.ToString() == "subroot_1")//4级结构
            {
                testSeverity = tn.Text;
                testLevel = tn.Parent.Name;
                testItem = tn.Parent.Parent.Name;
                testStandard = tn.Parent.Parent.Parent.Parent.Name;
            }
            else//3级结构
            {
                testLevel = tn.Text;
                testItem = tn.Parent.Name;
                testStandard = tn.Parent.Parent.Parent.Name;
            }
            WaveForm wf = new WaveForm(m_mf, treeView1, testStandard, testItem, MainForm.strTestSuffix, true, testLevel, testSeverity);
            wf.LoadDefault();//窗体显示参数获取
        }

        public void EditStandardCommonInfo(TreeNode tn)
        {
            if (tn.Name == MainForm.strBenzCommonParmsName)
            {
                BenzCommonParmsForm bbf = new BenzCommonParmsForm(m_mf);
                bbf.Show();
            }
            else if (tn.Name == MainForm.strVwCommonParmsName)
            {
                VwnCommonParmsForm bbf = new VwnCommonParmsForm(m_mf);
                bbf.Show();
            }
            else if (tn.Name == MainForm.strBmwCommonParmsName)
            {
                BmwCommonParmsForm bbf = new BmwCommonParmsForm(m_mf);
                bbf.Show();
            }
        }

        public void ShowStf()
        {
            if (stf != null)
                stf.Show();
        }

        public void HideAll()
        {
            this.Hide();
            if (llf != null)
                llf.Hide();
            if (ctf != null)
                ctf.Hide();
            if (Amplifier != null)
                Amplifier.Hide();
            if (SignalGenerator != null)
                SignalGenerator.Hide();
            if (Oscilloscope != null)
                Oscilloscope.Hide();
            if (currentProbe != null)
                currentProbe.Hide();
            if (voltageProbe != null)
                voltageProbe.Hide();
            if (voltageMeter != null)
                voltageMeter.Hide();
            if (warmBox != null)
                warmBox.Hide();

            if (stf != null)
                stf.Hide();

            if (benz_PowerSupplyRange != null)
                benz_PowerSupplyRange.Hide();
            if (benz_LongTermOvervoltage != null)
                benz_LongTermOvervoltage.Hide();
            if (benz_TransientOvervoltage != null)
                benz_TransientOvervoltage.Hide();
            if (benz_JumpStart != null)
                benz_JumpStart.Hide();
            if (benz_LoadDump != null)
                benz_LoadDump.Hide();
            if (benz_TransientUndervoltage != null)
                benz_TransientUndervoltage.Hide();
            if (benz_VoltDecreaseAndIncrease != null)
                benz_VoltDecreaseAndIncrease.Hide();
            if (benz_StartPulsesColdStart != null)
                benz_StartPulsesColdStart.Hide();
            if (benz_DynamicReversePolarity != null)
                benz_DynamicReversePolarity.Hide();
            if (benz_StartPulsesHotStart != null)
                benz_StartPulsesHotStart.Hide();
            if (benz_StaticReversePolarity != null)
                benz_StaticReversePolarity.Hide();
            if (benz_ResetBehavior != null)
                benz_ResetBehavior.Hide();
            if (benz_SuperimposedAcVoltage != null)
                benz_SuperimposedAcVoltage.Hide();
            if (benz_PinInterruption != null)
                benz_PinInterruption.Hide();
            if (benz_ShortTermInterruption != null)
                benz_ShortTermInterruption.Hide();

            if (vw_LoadDump != null)
                vw_LoadDump.Hide();
            if (vw_LongTermOvervoltage != null)
                vw_LongTermOvervoltage.Hide();
            if (vw_TransientOvervoltage != null)
                vw_TransientOvervoltage.Hide();
            if (vw_JumpStart != null)
                vw_JumpStart.Hide();
            if (vw_ResetBehavior != null)
                vw_ResetBehavior.Hide();
            if (vw_SlowDecreAndIncreVolt != null)
                vw_SlowDecreAndIncreVolt.Hide();
            if (vw_SlowDecreQuickIncreVolt != null)
                vw_SlowDecreQuickIncreVolt.Hide();
            if (vw_StartPulsesColdStart != null)
                vw_StartPulsesColdStart.Hide();
            if (vw_TransientUndervoltage != null)
                vw_TransientUndervoltage.Hide();
            if (vw_TransientUndervoltage03b != null)
                vw_TransientUndervoltage03b.Hide();
            if (vw_DynamicReversePolarity != null)
                vw_DynamicReversePolarity.Hide();
            if (vw_StartPulsesHotStart != null)
                vw_StartPulsesHotStart.Hide();
            if (vw_StaticReversePolarity != null)
                vw_StaticReversePolarity.Hide();
            if (vw_VehicleElectricalControl != null)
                vw_VehicleElectricalControl.Hide();
            if (vw_SuperimposedAcVoltage != null)
                vw_SuperimposedAcVoltage.Hide();
            if (vw_PinInterruptions != null)
                vw_PinInterruptions.Hide();
            if (vw_BriefInterruptions != null)
                vw_BriefInterruptions.Hide();
            if (vw_QuiescentCurrentTest != null)
                vw_QuiescentCurrentTest.Hide();

            if (bmw_LoadDump != null)
                bmw_LoadDump.Hide();
            if (bmw_LongTermOvervoltage != null)
                bmw_LongTermOvervoltage.Hide();
            if (bmw_TransientOvervoltage != null)
                bmw_TransientOvervoltage.Hide();
            if (bmw_JumpStartFromZero != null)
                bmw_JumpStartFromZero.Hide();
            if (bmw_JumpStartFromNotZero != null)
                bmw_JumpStartFromNotZero.Hide();
            if (bmw_ResetBehavior != null)
                bmw_ResetBehavior.Hide();
            if (bmw_SlowDecreAndIncreVolt != null)
                bmw_SlowDecreAndIncreVolt.Hide();
            if (bmw_SlowDecreQuickIncreVolt != null)
                bmw_SlowDecreQuickIncreVolt.Hide();
            if (bmw_StartPulsesColdStart != null)
                bmw_StartPulsesColdStart.Hide();
            if (bmw_TransientUndervoltage != null)
                bmw_TransientUndervoltage.Hide();
            if (bmw_TransientUndervoltage03b != null)
                bmw_TransientUndervoltage03b.Hide();
            if (bmw_DynamicReversePolarity != null)
                bmw_DynamicReversePolarity.Hide();
            if (bmw_StartPulsesHotStart != null)
                bmw_StartPulsesHotStart.Hide();
            if (bmw_StaticReversePolarity != null)
                bmw_StaticReversePolarity.Hide();
            if (bmw_VehicleElectricalControl != null)
                bmw_VehicleElectricalControl.Hide();
            if (bmw_SuperimposedAcVoltage != null)
                bmw_SuperimposedAcVoltage.Hide();
            if (bmw_PinOpenCircuit != null)
                bmw_PinOpenCircuit.Hide();
            if (bmw_ShortTermOpenCircuit != null)
                bmw_ShortTermOpenCircuit.Hide();

            if (jili_LongTermOvervoltage != null)
                jili_LongTermOvervoltage.Hide();
            if (jili_TransientOvervoltage != null)
                jili_TransientOvervoltage.Hide();
            if (jili_JumpStart != null)
                jili_JumpStart.Hide();
            if (jili_ResetBehavior != null)
                jili_ResetBehavior.Hide();
            if (jili_SlowDecreAndIncreVolt != null)
                jili_SlowDecreAndIncreVolt.Hide();
            if (jili_SlowDecreQuickIncreVolt != null)
                jili_SlowDecreQuickIncreVolt.Hide();
            if (jili_StartPulsesColdStart != null)
                jili_StartPulsesColdStart.Hide();
            if (jili_TransientUndervoltage != null)
                jili_TransientUndervoltage.Hide();
            if (jili_DynamicReversePolarity != null)
                jili_DynamicReversePolarity.Hide();
            if (jili_LoadDump != null)
                jili_LoadDump.Hide();
            if (jili_StartPulsesHotStart != null)
                jili_StartPulsesHotStart.Hide();
            if (jili_StaticReversePolarity != null)
                jili_StaticReversePolarity.Hide();
            if (jili_VehicleElectricalControl != null)
                jili_VehicleElectricalControl.Hide();
            if (jili_SuperimposedAcVoltage != null)
                jili_SuperimposedAcVoltage.Hide();
            if (jili_PinInterruption != null)
                jili_PinInterruption.Hide();
            if (jili_ShortTermInterruption != null)
                jili_ShortTermInterruption.Hide();

            if (iso16750_LoadDump != null)
                iso16750_LoadDump.Hide();
            if (iso16750_LongTermOvervoltage != null)
                iso16750_LongTermOvervoltage.Hide();
            if (iso16750_TransientOvervoltage != null)
                iso16750_TransientOvervoltage.Hide();
            if (iso16750_DirectDcSupplyVoltage != null)
                iso16750_DirectDcSupplyVoltage.Hide();
            if (iso16750_MicroInterruption != null)
                iso16750_MicroInterruption.Hide();
            if (iso16750_ResetBehavior != null)
                iso16750_ResetBehavior.Hide();
            if (iso16750_SlowDecreAndIncreVolt != null)
                iso16750_SlowDecreAndIncreVolt.Hide();
            if (iso16750_OpenCircuit != null)
                iso16750_OpenCircuit.Hide();
            if (iso16750_ShortVoltageDrop != null)
                iso16750_ShortVoltageDrop.Hide();
            if (iso16750_ReversePolarity != null)
                iso16750_ReversePolarity.Hide();
            if (iso16750_StartProfile != null)
                iso16750_StartProfile.Hide();
            if (iso16750_SuperimposedAcVoltage != null)
                iso16750_SuperimposedAcVoltage.Hide();

            if (gb28046_LoadDump != null)
                gb28046_LoadDump.Hide();
            if (gb28046_LongTermOvervoltage != null)
                gb28046_LongTermOvervoltage.Hide();
            if (gb28046_PowerSupply != null)
                gb28046_PowerSupply.Hide();
            if (gb28046_ResetBehavior != null)
                gb28046_ResetBehavior.Hide();
            if (gb28046_SlowDecreAndIncreVolt != null)
                gb28046_SlowDecreAndIncreVolt.Hide();
            if (gb28046_ShortVoltageDrop != null)
                gb28046_ShortVoltageDrop.Hide();
            if (gb28046_StartProfile != null)
                gb28046_StartProfile.Hide();
            if (gb28046_SuperimposedAcVoltage != null)
                gb28046_SuperimposedAcVoltage.Hide();

            if (iso21780_LoadDump != null)
                iso21780_LoadDump.Hide();
            if (iso21780_LongTermOvervoltage != null)
                iso21780_LongTermOvervoltage.Hide();
            if (iso21780_ShortTimeOvervoltage != null)
                iso21780_ShortTimeOvervoltage.Hide();
            if (iso21780_NominalVoltageRange != null)
                iso21780_NominalVoltageRange.Hide();
            if (iso21780_MicroInterruption != null)
                iso21780_MicroInterruption.Hide();
            if (iso21780_ResetBehavior != null)
                iso21780_ResetBehavior.Hide();
            if (iso21780_SlowDecreAndIncreVolt != null)
                iso21780_SlowDecreAndIncreVolt.Hide();
            if (iso21780_TransitoryVoltageRange != null)
                iso21780_TransitoryVoltageRange.Hide();
            if (iso21780_OverVoltageWithConsumer != null)
                iso21780_OverVoltageWithConsumer.Hide();
            if (iso21780_StartProfile != null)
                iso21780_StartProfile.Hide();
            if (iso21780_SuperimposedAcVoltage != null)
                iso21780_SuperimposedAcVoltage.Hide();

            if (ford_CI210ContinuousPowerLineDisturbances != null)
                ford_CI210ContinuousPowerLineDisturbances.Hide();
            if (ford_CI220TransientDisturbances != null)
                ford_CI220TransientDisturbances.Hide();
            if (ford_CI222LoadDump != null)
                ford_CI222LoadDump.Hide();
            if (ford_CI230PowerCycling != null)
                ford_CI230PowerCycling.Hide();
            if (ford_CI250GroundVoltageImmunity != null)
                ford_CI250GroundVoltageImmunity.Hide();
            if (ford_CI260VoltageDropoutImmunity != null)
                ford_CI260VoltageDropoutImmunity.Hide();
            if (ford_V3CI260VoltageDropoutImmunity != null)
                ford_V3CI260VoltageDropoutImmunity.Hide();
            if (ford_V5CI260VoltageDropoutImmunity != null)
                ford_V5CI260VoltageDropoutImmunity.Hide();

            if (renault_TE02SlowDecreAndIncreVolt != null)
                renault_TE02SlowDecreAndIncreVolt.Hide();
            if (renault_TE03ResetBehavior != null)
                renault_TE03ResetBehavior.Hide();
            if (renault_TE04NonUsualVoltage != null)
                renault_TE04NonUsualVoltage.Hide();
            if (renault_IC03Pulse5b5c != null)
                renault_IC03Pulse5b5c.Hide();
            if (renault_IC04MicroInterruption != null)
                renault_IC04MicroInterruption.Hide();
            if (renault_IC05StartProfile != null)
                renault_IC05StartProfile.Hide();
            if (renault_IC06SuperimposedAcVoltage != null)
                renault_IC06SuperimposedAcVoltage.Hide();

            if (changAn_DCPowerSupply != null)
                changAn_DCPowerSupply.Hide();
            if (changAn_OverVoltage != null)
                changAn_OverVoltage.Hide();
            if (changAn_Pulse10a != null)
                changAn_Pulse10a.Hide();
            if (changAn_Pulse10b != null)
                changAn_Pulse10b.Hide();
            if (changAn_Pulse10c != null)
                changAn_Pulse10c.Hide();
            if (changAn_Pulse4a4d != null)
                changAn_Pulse4a4d.Hide();
            if (changAn_Pulse4e != null)
                changAn_Pulse4e.Hide();
            if (changAn_Pulse4f4k != null)
                changAn_Pulse4f4k.Hide();
            if (changAn_Pulse7a != null)
                changAn_Pulse7a.Hide();
            if (changAn_Pulse7b != null)
                changAn_Pulse7b.Hide();
            if (changAn_Pulse7c != null)
                changAn_Pulse7c.Hide();
            if (changAn_Pulse7d != null)
                changAn_Pulse7d.Hide();
            if (changAn_Pulse7e != null)
                changAn_Pulse7e.Hide();
            if (changAn_Pulse8a != null)
                changAn_Pulse8a.Hide();
            if (changAn_Pulse8b != null)
                changAn_Pulse8b.Hide();
            if (changAn_Pulse8c != null)
                changAn_Pulse8c.Hide();
            if (changAn_Pulse8d != null)
                changAn_Pulse8d.Hide();
            if (changAn_Pulse8e != null)
                changAn_Pulse8e.Hide();
            if (changAn_Pulse9a != null)
                changAn_Pulse9a.Hide();
            if (changAn_Pulse9b != null)
                changAn_Pulse9b.Hide();
            if (changAn_Pulse9c != null)
                changAn_Pulse9c.Hide();
            if (changAn_ReverseVoltage != null)
                changAn_ReverseVoltage.Hide();

            if (changCheng_LoadDump != null)
                changCheng_LoadDump.Hide();
            if (changCheng_LongTermOvervoltage != null)
                changCheng_LongTermOvervoltage.Hide();
            if (changCheng_ResetBehavior != null)
                changCheng_ResetBehavior.Hide();
            if (changCheng_ShortVoltageDrop != null)
                changCheng_ShortVoltageDrop.Hide();
            if (changCheng_SlowDecreAndIncreVolt != null)
                changCheng_SlowDecreAndIncreVolt.Hide();
            if (changCheng_StartProfile != null)
                changCheng_StartProfile.Hide();
            if (changCheng_StaticReversePolarity != null)
                changCheng_StaticReversePolarity.Hide();
            if (changCheng_DynamicReversePolarity != null)
                changCheng_DynamicReversePolarity.Hide();
            if (changCheng_SuperimposedAcVoltage != null)
                changCheng_SuperimposedAcVoltage.Hide();

            if (psa_EQIC01 != null)
                psa_EQIC01.Hide();
            if (psa_EQIC02Pulse2a != null)
                psa_EQIC02Pulse2a.Hide();
            if (psa_EQIC02Pulse3a3b != null)
                psa_EQIC02Pulse3a3b.Hide();
            if (psa_EQIC02 != null)
                psa_EQIC02.Hide();
            if (psa_EQIC03 != null)
                psa_EQIC03.Hide();
            if (psa_EQIC04 != null)
                psa_EQIC04.Hide();
            if (psa_EQIC05 != null)
                psa_EQIC05.Hide();
            if (psa_EQIC06 != null)
                psa_EQIC06.Hide();
            if (psa_EQIC10 != null)
                psa_EQIC10.Hide();
            if (psa_EQIC12_1 != null)
                psa_EQIC12_1.Hide();
            if (psa_EQIC12_2 != null)
                psa_EQIC12_2.Hide();
            if (psa_EQIC13 != null)
                psa_EQIC13.Hide();
            if (psa_EQTE01TmaxEF != null)
                psa_EQTE01TmaxEF.Hide();
            if (psa_EQTE01TminEF != null)
                psa_EQTE01TminEF.Hide();
            if (psa_EQTE02 != null)
                psa_EQTE02.Hide();
            if (psa_EQTE03 != null)
                psa_EQTE03.Hide();
            if (psa_EQTE04 != null)
                psa_EQTE04.Hide();
            if (psa_EQTE05 != null)
                psa_EQTE05.Hide();
            if (psa_EQTE06 != null)
                psa_EQTE06.Hide();
            if (psa_EQTE07 != null)
                psa_EQTE07.Hide();
            if (psa_EQTE08 != null)
                psa_EQTE08.Hide();

        }

        private void setChildNodeCheckedState(TreeNode currNode, bool state)
        {
            TreeNodeCollection nodes=currNode.Nodes;
            if (nodes.Count > 0)
            {
                foreach (TreeNode tn in nodes)
                {
                    tn.Checked = state;
                    setChildNodeCheckedState(tn, state);
                }
            } 
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            
        }

        private void addToSampleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void GothroughNodes(TreeNode tn, string rowstr)
        {
            rowstr += "," + tn.Name;
            if (tn.Nodes.Count == 0)
            {
                
                swr.WriteLine(rowstr);
            }
            else
            {
                foreach (TreeNode tn2 in tn.Nodes)
                {
                    //rowstr += "," + tn2.Name;
                    GothroughNodes(tn2, rowstr);
                }
            }
        }
        StreamWriter swr;
        private void treeView1_Save()
        {
            swr = new StreamWriter("D:\\TestCase.csv");
            
            foreach (TreeNode tn in treeView1.Nodes)
            {
                if (tn.Name == MainForm.strStandardTestName)
                {
                    string rowstr;
                    rowstr = tn.Name;
                    GothroughNodes(tn, rowstr);
                }
            }
            swr.Close();

        }
    }
}