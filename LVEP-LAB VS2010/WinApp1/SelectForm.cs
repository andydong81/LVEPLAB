using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class SelectForm : Form
    {
        public SelectForm(SampleTestForm stfin)
        {
            InitializeComponent();

            TreeNode tnStandartTest = null;
            for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                if (treeView1.Nodes[i].Name == MainForm.strStandardTestName)
                    tnStandartTest = treeView1.Nodes[i];
            }
            stf = stfin; ;
            TreeNode tn0, tn1;
            tn0 = AddNode(tnStandartTest, MainForm.strBenzTestStandardName, "奔驰", "root_1");
            tn1 = AddNode(tn0, MainForm.strBenzTestVersion24, MainForm.strBenzTestVersion24, "root_1");
            //TreeNode tn2 = AddNode(tn1, MainForm.strBenzCommonParmsName, MainForm.strBenzCommonParmsName, "leaf_2");

            TreeNode  tn2 = AddNode(tn1, MainForm.strBenzPowerSupplyRangeName, "7.1供电范围测试", "root_1");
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
            //tn2 = AddNode(tn1, MainForm.strVwCommonParmsName, MainForm.strVwCommonParmsName, "leaf_2");

            tn2 = AddNode(tn1, MainForm.strVwLongTermOvervoltageName, "E01长期过电压试验", "root_1");
            AddNode(tn2, "General", "General", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwTransientOvervoltageName, "E02瞬态过电压试验", "root_1");
            AddNode(tn2, "Tmax", "Tmax", "leaf_1");
            AddNode(tn2, "Tmin", "Tmin", "leaf_1");
            AddNode(tn2, "Trt", "Trt", "leaf_1");
            tn2 = AddNode(tn1, MainForm.strVwTransientUndervoltageName, "E03瞬态欠电压试验", "root_1");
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
            //tn2 = AddNode(tn1, MainForm.strBmwCommonParmsName, MainForm.strBmwCommonParmsName, "leaf_2");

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
            //tn2 = AddNode(tn1, MainForm.strBmwCommonParmsName, MainForm.strBmwCommonParmsName, "leaf_2");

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
            //tn2 = AddNode(tn1, MainForm.strJiLiCommonParmsName, MainForm.strJiLiCommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strISO16750CommonParmsName, MainForm.strISO16750CommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strGB28046CommonParmsName, MainForm.strGB28046CommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strISO21780CommonParmsName, MainForm.strISO21780CommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strFordCommonParmsName, MainForm.strFordCommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strRenaultCommonParmsName, MainForm.strRenaultCommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strChangAnCommonParmsName, MainForm.strChangAnCommonParmsName, "leaf_2");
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
            //tn2 = AddNode(tn1, MainForm.strChangChengCommonParmsName, MainForm.strChangChengCommonParmsName, "leaf_2");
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
        }
        SampleTestForm stf;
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
            if (tag == "leaf_1" || tag == "leaf_2")
            {
                tn.ImageIndex = 2;
                tn.SelectedImageIndex = 2;
            }
            return tn;
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                AddSequence(treeView1.Nodes[i]);
                //    TreeNode tnStandartTest = treeView1.Nodes[i];
            }
            Close();
        }

        void AddSequence(TreeNode NodeID)
        {
            string testStandard = "";
            string testVersion = "";
            string testItem = "";
            string testLevel = "";
            string testSeverity = "";
            
            if (NodeID.Tag.ToString() == "leaf_1" && NodeID.Checked == true)//3级结构
            {
                if (NodeID.Parent.Tag.ToString() == "subroot_1")//4级结构
                {
                    testSeverity = NodeID.Text;
                    testLevel = NodeID.Parent.Name;
                    testItem = NodeID.Parent.Parent.Name;
                    testVersion = NodeID.Parent.Parent.Parent.Name;
                    testStandard = NodeID.Parent.Parent.Parent.Parent.Name;
                    stf.AddTestSequence(testStandard + "\\" + testVersion + "\\" + testItem + "\\" + testLevel + "\\" + testSeverity);
                }
                else
                {
                    testLevel = NodeID.Text;
                    testItem = NodeID.Parent.Name;
                    testVersion = NodeID.Parent.Parent.Name;
                    testStandard = NodeID.Parent.Parent.Parent.Name;
                    stf.AddTestSequence(testStandard + "\\" + testVersion + "\\" + testItem + "\\" + testLevel);
                }
                
            }
            foreach(TreeNode node in NodeID.Nodes)
            {
                AddSequence(node);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void setChildNodeCheckedState(TreeNode currNode, bool state)
        {
            TreeNodeCollection nodes = currNode.Nodes;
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

        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;

            if (e.Action == TreeViewAction.ByMouse)
            {
                //textBox1.Text = e.Node.Text;
                if (e.Node.Checked == true)
                {
                    //选中节点之后，选中该节点所有的子节点
                    setChildNodeCheckedState(e.Node, true);
                }
                else if (e.Node.Checked == false)
                {
                    //取消节点选中状态之后，取消该节点所有子节点选中状态
                    setChildNodeCheckedState(e.Node, false);

                }
            } 
        }
    }
}
