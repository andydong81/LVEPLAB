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

        SgIf sgIf;
        public Superimposed_alternating_voltage sav;
        public Momentary_drop md;
        public Voltage_Drop vd;
        public Starting_profile sp;
        public Load_dump ld;
        public DataWave dw;

        public VW_EHV_9 fmc_ci210;
        public FMC1278_V2_CI220_MODE1 fmc_ci220_Mode1;
        public FMC1278_V2_CI220_MODE2 fmc_ci220_Mode2;
        public FMC1278_V2_CI220_MODE2 fmc_ci220_Mode3;
        public FMC1278_V2_CI230 fmc_ci230;
        public FMC1278_V2_CI231 fmc_ci231;
        public FMC1278_V2_CI250 fmc_ci250;
        public FMC1278_V2_CI260 fmc_ci260;
        public FMC1278_V3_CI260 fmc_ci260_v3;
        public FMC1278_V2_CI220_MODE2 fmc_ri130_Mode2;
        public FMC1278_V2_CI220_MODE2 fmc_ri130_Mode3;
        public FMC1278_V4_RE321 fmc_re321;
        public TTG_A12C ttg_a12c;
        public PFS3001 pfs3001;
        public AWG_CI230 awgCI230;
        public SIG_CI250 sigCI250;

        public GMW3172_BatteryLine gmw3172_batteryline;
        public GMW3172_BatteryVoltageDropout gmw3172_batteryVlotageDropout;
        public GMW3172_DiscreteThresholdVoltage gmw3172_discreteThresholdVoltage;
        public GMW3172_CrankWaveforms gmw3172_crankWaveforms;

        public ISO7637_2_Pulse1 iso7637_2_pulse1;
        public ISO7637_2_Pulse4 iso7637_2_pulse4;
        public ISO7637_2_Pulse2b iso7637_2_pulse2b;

        public ChangAnPulse7C changAnPulse7C;
        public ChangAnPulse7D changAnPulse7D;

        public VW_EHV_9 vw_ehv9;
        public VW_EHV_10_Load_dump vw_ehv10_Loaddump;
        public VW_EHV_10_Rapid vw_ehv10_Rapid;

        public HyundaiMotoPowerResponseFeature hyundai_PowerResponse;

        public CATL_Square_voltage catl_square_voltage;
        public CATL_7637_4 catl_7637_4;
        public CATL_Ripple catl_Ripple;

        public RENAULT_EQ_IC_04 renault_eq_ic_04;
        public RENAULT_HEQ_IC_07 renault_heq_ic_07;

        public VinFastPulseHV1 vinFastPulseHV1;

        public ChangChengHVRipple changChengPulseHVRipple;
        public ChangChengShortTimeInterruption changChengShortTimeInterruption;
        public CCOverVoltage ccOverVoltage;
        public CCSuperImposedAV ccSuperImposedAV;
        public CCSlowIncreaseDecrease ccSlowIncreaseDecrease;
        public CCMonentaryDrop ccMonentaryDrop;
        public CCShortTimeInterrupt_E10 ccShortTimeInterrupt_E10;
        public CCVoltageDropReset ccVoltageDropReset;
        public CCStartProfile ccStartProfile;
        public CCLoadDump ccLoadDump;
        public CCReversePowerSupply ccReverseVoltage;
        public CCGroundSupplyDeviation ccGroundSupplyDeviation;
        public CCOpenTest ccOpenTest;
        public CCShortProtect ccShortProtect;
        public CCOverCurrent ccOverCurrent;
        public CCFastCCC ccFastCCC;
        public CCSlowICC ccSlowICC;

        public OBD_KL30_KL87 obdKL30KL87;
        public OBD_Endurance obdEndurance;

        public CS00054_SignalLineShortCircuit cs00054_SLSC;

        structTrainsientReport stTransientReport;

        public WaveForm(MainForm mf, TreeView tv,
                                  string testStandardName, string testItemName, string testSuffix,
                                  bool bStandard, string testLevel, string testLevelSeverity )
        {
            InitializeComponent();
            this.ShowInTaskbar = false;

            m_mf = mf;
            m_tv = tv;

            m_userTestDir = MainForm.strUserTestDir + "\\" + testStandardName + "\\" + testItemName;
            m_standardTestBaseDir = MainForm.strStandardTestBaseDir;
            m_testStandardName = testStandardName;
            m_testItemName = testItemName;
            m_testSuffix = testSuffix;

            m_bStandard = bStandard;
            m_strTestLevel = testLevel;
            m_strTestSeverity = testLevelSeverity;

            this.MdiParent = m_mf;

            if (testStandardName == MainForm.strISO16750TestStandardName)
            {
                if (testItemName == MainForm.strSuperImposedAVName)
                {
                    sav = new Superimposed_alternating_voltage(testLevel, testLevelSeverity);
                    tableLayoutPanel1.Controls.Add(sav, 0, 1);
                    sav.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strMomentoryDropName)
                {
                    md = new Momentary_drop(testLevel, testLevelSeverity);
                    tableLayoutPanel1.Controls.Add(md, 0, 1);
                    md.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strVoltageDropName)
                {
                    vd = new Voltage_Drop( testLevel, testLevelSeverity );
                    tableLayoutPanel1.Controls.Add(vd, 0, 1);
                    vd.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strStartingProfileName)
                {
                    sp = new Starting_profile(testLevel, testLevelSeverity);
                    tableLayoutPanel1.Controls.Add(sp, 0, 1);
                    sp.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strLoadDumpName)
                {
                    ld = new Load_dump(testLevel, testLevelSeverity);
                    tableLayoutPanel1.Controls.Add(ld, 0, 1);
                    ld.Dock = DockStyle.Fill;
                }
            }
            if (testStandardName == MainForm.strFMC1278StandardName)
            {
                if (testItemName == MainForm.strCI210Name)
                {
                    fmc_ci210 = new VW_EHV_9(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci210, 0, 1);
                    fmc_ci210.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI220_Mode1_Name)
                {
                    fmc_ci220_Mode1 = new FMC1278_V2_CI220_MODE1(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci220_Mode1, 0, 1);
                    fmc_ci220_Mode1.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI220_Mode2_Name)
                {
                    fmc_ci220_Mode2 = new FMC1278_V2_CI220_MODE2(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci220_Mode2, 0, 1);
                    fmc_ci220_Mode2.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI220_Mode3_Name)
                {
                    fmc_ci220_Mode3 = new FMC1278_V2_CI220_MODE2(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci220_Mode3, 0, 1);
                    fmc_ci220_Mode3.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI230Name)
                {
                    fmc_ci230 = new FMC1278_V2_CI230(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci230, 0, 1);
                    fmc_ci230.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI231Name)
                {
                    fmc_ci231 = new FMC1278_V2_CI231(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci231, 0, 1);
                    fmc_ci231.Dock = DockStyle.Fill;
                    fmc_ci231.Show();
                }
                else if (testItemName == MainForm.strCI250Name)
                {
                    fmc_ci250 = new FMC1278_V2_CI250(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ci250, 0, 1);
                    fmc_ci250.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI260Name)
                {
                    fmc_ci260 = new FMC1278_V2_CI260(testLevel, testLevelSeverity);
                    tableLayoutPanel1.Controls.Add(fmc_ci260, 0, 1);
                    fmc_ci260.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCI260_V3_Name)
                {
                    fmc_ci260_v3 = new FMC1278_V3_CI260(testLevel);
                    fmc_ci260_v3.SetMainFormAndTreeView(m_mf, m_tv);
                    tableLayoutPanel1.Controls.Add(fmc_ci260_v3, 0, 1);
                    fmc_ci260_v3.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strRI130_Mode2_Name)
                {
                    fmc_ri130_Mode2 = new FMC1278_V2_CI220_MODE2(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ri130_Mode2, 0, 1);
                    fmc_ri130_Mode2.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strRI130_Mode3_Name)
                {
                    fmc_ri130_Mode3 = new FMC1278_V2_CI220_MODE2(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_ri130_Mode3, 0, 1);
                    fmc_ri130_Mode3.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strRE321Name)
                {
                    fmc_re321 = new FMC1278_V4_RE321(testLevel);
                    tableLayoutPanel1.Controls.Add(fmc_re321, 0, 1);
                    fmc_re321.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strTTG_A12CName)
                {
                    ttg_a12c = new TTG_A12C(testLevel);
                    ttg_a12c.SetMainForm(m_mf, m_tv);
                    tableLayoutPanel1.Controls.Add(ttg_a12c, 0, 1);
                    ttg_a12c.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strPFS3001_Name)
                {
                    pfs3001 = new PFS3001(testLevel);
                    tableLayoutPanel1.Controls.Add(pfs3001, 0, 1);
                    pfs3001.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strAWG_CI230_Name)
                {
                    awgCI230 = new AWG_CI230(testLevel);
                    tableLayoutPanel1.Controls.Add(awgCI230, 0, 1);
                    awgCI230.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strSIG_CI250_Name)
                {
                    sigCI250 = new SIG_CI250(testLevel);
                    tableLayoutPanel1.Controls.Add(sigCI250, 0, 1);
                    sigCI250.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strVolksWagenStandardName)
            {
                if (testItemName == MainForm.strVW_EHV_9_Name)
                {
                    vw_ehv9 = new VW_EHV_9(testLevel);
                    tableLayoutPanel1.Controls.Add(vw_ehv9, 0, 1);
                    vw_ehv9.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strVW_EHV_10_Name)
                {
                    vw_ehv10_Rapid = new VW_EHV_10_Rapid(testLevel);
                    tableLayoutPanel1.Controls.Add(vw_ehv10_Rapid, 0, 1);
                    vw_ehv10_Rapid.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strISO7637_2_StandardName)
            {
                if (testItemName == MainForm.strIOS7637_2_Pulse1Name)
                {
                    iso7637_2_pulse1 = new ISO7637_2_Pulse1(testLevel);
                    tableLayoutPanel1.Controls.Add(iso7637_2_pulse1, 0, 1);
                    iso7637_2_pulse1.Dock = DockStyle.Fill;
                }
                if (testItemName == MainForm.strIOS7637_2_Pulse2BName)
                {
                    iso7637_2_pulse2b = new ISO7637_2_Pulse2b(testLevel);
                    tableLayoutPanel1.Controls.Add(iso7637_2_pulse2b, 0, 1);
                    iso7637_2_pulse2b.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strIOS7637_2_Pulse4Name)
                {
                    iso7637_2_pulse4 = new ISO7637_2_Pulse4(testLevel);
                    tableLayoutPanel1.Controls.Add(iso7637_2_pulse4, 0, 1);
                    iso7637_2_pulse4.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strGMW3172_StandardName)
            {
                if (testItemName == MainForm.strSwitchedBatteryLineName)
                {
                    gmw3172_batteryline = new GMW3172_BatteryLine(testLevel);
                    tableLayoutPanel1.Controls.Add(gmw3172_batteryline, 0, 1);
                    gmw3172_batteryline.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strBatteryVoltageDropName)
                {
                    gmw3172_batteryVlotageDropout = new GMW3172_BatteryVoltageDropout(testLevel);
                    tableLayoutPanel1.Controls.Add(gmw3172_batteryVlotageDropout, 0, 1);
                    gmw3172_batteryVlotageDropout.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strDiscreteThresholdVoltageName)
                {
                    gmw3172_discreteThresholdVoltage = new GMW3172_DiscreteThresholdVoltage(testLevel);
                    tableLayoutPanel1.Controls.Add(gmw3172_discreteThresholdVoltage, 0, 1);
                    gmw3172_discreteThresholdVoltage.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCrankWaveFormsName)
                {
                    gmw3172_crankWaveforms = new GMW3172_CrankWaveforms(testLevel);
                    tableLayoutPanel1.Controls.Add(gmw3172_crankWaveforms);
                    gmw3172_crankWaveforms.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strChangAnMobile_StandardName)
            {
                if (testItemName == MainForm.strChangAnPulse7CName)
                {
                    changAnPulse7C = new ChangAnPulse7C(testLevel);
                    tableLayoutPanel1.Controls.Add(changAnPulse7C, 0, 1);
                    changAnPulse7C.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strChangAnPulse7DName)
                {
                    changAnPulse7D = new ChangAnPulse7D(testLevel);
                    tableLayoutPanel1.Controls.Add(changAnPulse7D, 0, 1);
                    changAnPulse7D.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strHyundaiMoto_StandardName)
            {
                if (testItemName == MainForm.strPowerResponseFeatureName)
                {
                    hyundai_PowerResponse = new HyundaiMotoPowerResponseFeature(testLevel);
                    tableLayoutPanel1.Controls.Add(hyundai_PowerResponse, 0, 1);
                    hyundai_PowerResponse.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strCATL_StandardName)
            {
                if (testItemName == MainForm.strCATLSquareVoltageName)
                {
                    catl_square_voltage = new CATL_Square_voltage(testLevel);
                    tableLayoutPanel1.Controls.Add(catl_square_voltage, 0, 1);
                    catl_square_voltage.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCATL_7637_4Name)
                {
                    catl_7637_4 = new CATL_7637_4(testLevel);
                    tableLayoutPanel1.Controls.Add(catl_7637_4, 0, 1);
                    catl_7637_4.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCATLRippleName)
                {
                    catl_Ripple = new CATL_Ripple(testLevel);
                    tableLayoutPanel1.Controls.Add(catl_Ripple, 0, 1);
                    catl_Ripple.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strRENAULT_StandardName)
            {
                if (testItemName == MainForm.strRENAULT_EQ_IC_04_Name)
                {
                    renault_eq_ic_04 = new RENAULT_EQ_IC_04(testLevel);
                    tableLayoutPanel1.Controls.Add(renault_eq_ic_04, 0, 1);
                    renault_eq_ic_04.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strRENAULT_HEQ_IC_07_Name)
                {
                    renault_heq_ic_07 = new RENAULT_HEQ_IC_07(testLevel);
                    tableLayoutPanel1.Controls.Add(renault_heq_ic_07, 0, 1);
                    renault_heq_ic_07.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strVinFast_StandardName)
            {
                if (testItemName == MainForm.strVinFastPulseHV1Name)
                {
                    vinFastPulseHV1 = new VinFastPulseHV1(testLevel);
                    tableLayoutPanel1.Controls.Add(vinFastPulseHV1, 0, 1);
                    vinFastPulseHV1.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strChangCheng_StandardName)
            {
                if (testItemName == MainForm.strChangChengHVRippleName)
                {
                    changChengPulseHVRipple = new ChangChengHVRipple(testLevel);
                    tableLayoutPanel1.Controls.Add(changChengPulseHVRipple, 0, 1);
                    changChengPulseHVRipple.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strChangchengShortTimeInterruptionName)
                {
                    changChengShortTimeInterruption = new ChangChengShortTimeInterruption(testLevel);
                    tableLayoutPanel1.Controls.Add(changChengShortTimeInterruption, 0, 1);
                    changChengShortTimeInterruption.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCOverVoltageName)
                {
                    ccOverVoltage = new CCOverVoltage(testLevel);
                    tableLayoutPanel1.Controls.Add(ccOverVoltage, 0, 1);
                    ccOverVoltage.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCSuperImposedAVName)
                {
                    ccSuperImposedAV = new CCSuperImposedAV(testLevel);
                    tableLayoutPanel1.Controls.Add(ccSuperImposedAV, 0, 1);
                    ccSuperImposedAV.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCSlowIncreaseDecreaseName)
                {
                    ccSlowIncreaseDecrease = new CCSlowIncreaseDecrease(testLevel);
                    tableLayoutPanel1.Controls.Add(ccSlowIncreaseDecrease, 0, 1);
                    ccSlowIncreaseDecrease.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCMomentaryInterruptName)
                {
                    ccMonentaryDrop = new CCMonentaryDrop(testLevel);
                    tableLayoutPanel1.Controls.Add(ccMonentaryDrop, 0, 1);
                    ccMonentaryDrop.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCShortTimeInterruppt_E10Name)
                {
                    ccShortTimeInterrupt_E10 = new CCShortTimeInterrupt_E10(testLevel);
                    tableLayoutPanel1.Controls.Add(ccShortTimeInterrupt_E10, 0, 1);
                    ccShortTimeInterrupt_E10.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCVoltageDropResetName)
                {
                    ccVoltageDropReset = new CCVoltageDropReset(testLevel);
                    tableLayoutPanel1.Controls.Add(ccVoltageDropReset, 0, 1);
                    ccVoltageDropReset.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCStartProfileName)
                {
                    ccStartProfile = new CCStartProfile(testLevel);
                    tableLayoutPanel1.Controls.Add(ccStartProfile, 0, 1);
                    ccStartProfile.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCLoadDumpName)
                {
                    ccLoadDump = new CCLoadDump(testLevel);
                    tableLayoutPanel1.Controls.Add(ccLoadDump, 0, 1);
                    ccLoadDump.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCReverseVoltageName)
                {
                    ccReverseVoltage = new CCReversePowerSupply(testLevel);
                    tableLayoutPanel1.Controls.Add(ccReverseVoltage, 0, 1);
                    ccReverseVoltage.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCGroundSupplyDeviationName)
                {
                    ccGroundSupplyDeviation = new CCGroundSupplyDeviation(testLevel);
                    tableLayoutPanel1.Controls.Add(ccGroundSupplyDeviation, 0, 1);
                    ccGroundSupplyDeviation.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCOpenTestName)
                {
                    ccOpenTest = new CCOpenTest(testLevel);
                    tableLayoutPanel1.Controls.Add(ccOpenTest, 0, 1);
                    ccOpenTest.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCShortProtectName)
                {
                    ccShortProtect = new CCShortProtect(testLevel);
                    tableLayoutPanel1.Controls.Add(ccShortProtect, 0, 1);
                    ccShortProtect.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCOverCurrentName)
                {
                    ccOverCurrent = new CCOverCurrent(testLevel);
                    tableLayoutPanel1.Controls.Add(ccOverCurrent, 0, 1);
                    ccOverCurrent.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCFastCCCName)
                {
                    ccFastCCC = new CCFastCCC(testLevel);
                    ccFastCCC.SetMainForm(mf);
                    tableLayoutPanel1.Controls.Add(ccFastCCC, 0, 1);
                    ccFastCCC.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strCCSlowICCName)
                {
                    ccSlowICC = new CCSlowICC(testLevel);
                    tableLayoutPanel1.Controls.Add(ccSlowICC, 0, 1);
                    ccSlowICC.Dock = DockStyle.Fill;
                    ccSlowICC.SetMainForm(mf, tv);
                }
            }
            else if (testStandardName == MainForm.strOBD_StandardName)
            {
                if (testItemName == MainForm.strOBD_KL30_KL87_Name)
                {
                    obdKL30KL87 = new OBD_KL30_KL87(testLevel);
                    tableLayoutPanel1.Controls.Add(obdKL30KL87, 0, 1);
                    obdKL30KL87.Dock = DockStyle.Fill;
                }
                else if (testItemName == MainForm.strOBD_Endurance_Name)
                {
                    obdEndurance = new OBD_Endurance(testLevel);
                    tableLayoutPanel1.Controls.Add(obdEndurance, 0, 1);
                    obdEndurance.Dock = DockStyle.Fill;
                }
            }
            else if (testStandardName == MainForm.strCS00054_StandardName)
            {
                if (testItemName == MainForm.strCS00054_SignalLineShortCircuit_Name)
                {
                    cs00054_SLSC = new CS00054_SignalLineShortCircuit(testLevel);
                    tableLayoutPanel1.Controls.Add(cs00054_SLSC, 0, 1);
                    cs00054_SLSC.Dock = DockStyle.Fill;
                }
            }
            

            if (!m_bStandard)
            {
                btnExport.Enabled = false;
            }
            else
            {
                tbTmplName.Enabled = false;
                if (m_strTestSeverity == "")
                    tbTmplName.Text = m_strTestLevel;
                else
                    tbTmplName.Text = m_strTestLevel + "\\" + m_strTestSeverity;
            }
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = GetUserTnRoot();
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);

            m_mf.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private TreeNode GetUserTnRoot()
        {
            TreeNode tnRoot = null;
            tnRoot = Utils.GetNode(m_tv, MainForm.strUserTestName, m_testStandardName, m_testItemName);
            return tnRoot;
        }

        public void Edit(TreeNode tn)
        {
            if (tn == null)
                return;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            m_mf.LayoutMdi(MdiLayout.TileHorizontal);

            TreeNode tnRoot = GetUserTnRoot();
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadTest(tbTmplName.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (m_bStandard)
            {
                SaveToStandardDir();
            }
            else
            {
                SaveToUserDir();
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!btnExport.Enabled)
                return;

            SaveToUserDir();
        }

        private void SaveToUserDir()
        {
            SaveForm saveForm1 = new SaveForm(m_tv, m_userTestDir, tbTmplName.Text, m_testSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelTest(saveForm1.m_strSavedTmplName);
                AddTest(saveForm1.m_strSavedTmplName);
                tbTmplName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void SaveToStandardDir()
        {
            string fileName = "";
            if( m_strTestSeverity == "" )
            {
                fileName = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\" 
                           + m_strTestLevel + m_testSuffix;
            }
            else
            {
                fileName = m_standardTestBaseDir + "\\" + m_testStandardName + "\\" + m_testItemName + "\\" 
                           + m_strTestLevel +  "\\" + m_strTestSeverity + m_testSuffix;
            }

            string dir = Path.GetDirectoryName(fileName);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            AddTest(fileName);
        }

        private void DelTest(string tmplName)
        {
            string fileName = m_userTestDir + "\\" + tmplName + m_testSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strUserTestName, m_testStandardName, m_testItemName );
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void CreateXmlFile(string xmlFileName)
        {
            XmlDocument xmldoc = new XmlDocument();
            //加入XML的声明段落,<?xml version="1.0" encoding="gb2312"?>
            XmlDeclaration xmldecl;
            xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UNICODE", null);
            xmldoc.AppendChild(xmldecl);
            XmlNode root = xmldoc.CreateElement(m_strRoot);
            xmldoc.AppendChild(root);

            xmldoc.Save(xmlFileName);
        }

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
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("GENERAL");
            enviromentParms_UC1.AddToXml(xmlDoc, xe2, "ENVIRON");
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("WAVEFORM");

            if (sav != null)
                sav.AddToXml(xmlDoc, xe2, "IMPOSEAV");
            else if (md != null)
                md.AddToXml(xmlDoc, xe2, "MOMENTORYDROP");
            else if (vd != null)
                vd.AddToXml(xmlDoc, xe2, "VOLTAGEDRWOP");
            else if (sp != null)
                sp.AddToXml(xmlDoc, xe2, "STARTINGPROFILE");
            else if (ld != null)
                ld.AddToXml(xmlDoc, xe2, "LOADDUMP");
            else if (fmc_ci210 != null)
                fmc_ci210.AddToXml(xmlDoc, xe2, "FMC1278_CI210");
            else if (fmc_ci220_Mode1 != null)
                fmc_ci220_Mode1.AddToXml(xmlDoc, xe2, "FMC1278_CI220_MODE1");
            else if (fmc_ci220_Mode2 != null)
                fmc_ci220_Mode2.AddToXml(xmlDoc, xe2, "FMC1278_CI220_MODE2");
            else if (fmc_ci220_Mode3 != null)
                fmc_ci220_Mode3.AddToXml(xmlDoc, xe2, "FMC1278_CI220_MODE3");
            else if (fmc_ci230 != null)
                fmc_ci230.AddToXml(xmlDoc, xe2, "FMC1278_CI230");
            else if (fmc_ci231 != null)
                fmc_ci231.AddToXml(xmlDoc, xe2, "FMC1278_CI231");
            else if (fmc_ci250 != null)
                fmc_ci250.AddToXml(xmlDoc, xe2, "FMC1278_CI250");
            else if (fmc_ci260 != null)
                fmc_ci260.AddToXml(xmlDoc, xe2, "FMC1278_CI260");
            else if (fmc_ci260_v3 != null)
                fmc_ci260_v3.AddToXml(xmlDoc, xe2, "FMC1278_CI260_V3");
            else if (fmc_ri130_Mode2 != null)
                fmc_ri130_Mode2.AddToXml(xmlDoc, xe2, "FMC1278_RI130_MODE2");
            else if (fmc_ri130_Mode3 != null)
                fmc_ri130_Mode3.AddToXml(xmlDoc, xe2, "FMC1278_RI130_MODE3");
            else if (fmc_re321 != null)
                fmc_re321.AddToXml(xmlDoc, xe2, "FMC1278_RE321");
            else if (ttg_a12c != null)
                ttg_a12c.AddToXml(xmlDoc, xe2, "TTG_A12C");
            else if (pfs3001 != null)
                pfs3001.AddToXml(xmlDoc, xe2, "PFS3001");
            else if (awgCI230 != null)
                awgCI230.AddToXml(xmlDoc, xe2, "AWGCI230");
            else if (sigCI250 != null)
                sigCI250.AddToXml(xmlDoc, xe2, "SIGCI250");
            else if (iso7637_2_pulse1 != null)
                iso7637_2_pulse1.AddToXml(xmlDoc, xe2, "ISO7636_2_PULSE1");
            else if (iso7637_2_pulse2b != null)
                iso7637_2_pulse2b.AddToXml(xmlDoc, xe2, "ISO7636_2_PULSE2B");
            else if (iso7637_2_pulse4 != null)
                iso7637_2_pulse4.AddToXml(xmlDoc, xe2, "ISO7637_2_PULSE4");
            else if (vw_ehv9 != null)
                vw_ehv9.AddToXml(xmlDoc, xe2, "VW_EHV_9");
            else if (vw_ehv10_Rapid != null)
                vw_ehv10_Rapid.AddToXml(xmlDoc, xe2, "VW_EHV_10");
            else if (gmw3172_batteryline != null)
                gmw3172_batteryline.AddToXml(xmlDoc, xe2, "GMW3172_SWITCHEDBATTERYLINE");
            else if (gmw3172_batteryVlotageDropout != null)
                gmw3172_batteryVlotageDropout.AddToXml(xmlDoc, xe2, "GMW3172_BATTERYVOLTAGEDROPOUT");
            else if (gmw3172_discreteThresholdVoltage != null)
                gmw3172_discreteThresholdVoltage.AddToXml(xmlDoc, xe2, "GMW3172_DISCRETETHRESHOLDVOLTAGE");
            else if (gmw3172_crankWaveforms != null)
                gmw3172_crankWaveforms.AddToXml(xmlDoc, xe2, "GMW3172_CRANKWAVEFORMS");
            else if (changAnPulse7C != null)
                changAnPulse7C.AddToXml(xmlDoc, xe2, "CHANGAN_PULSE7C");
            else if (changAnPulse7D != null)
                changAnPulse7D.AddToXml(xmlDoc, xe2, "CHANGAN_PULSE7D");
            else if (hyundai_PowerResponse != null)
                hyundai_PowerResponse.AddToXml(xmlDoc, xe2, "HD_POWERRESPONSEFEATRUE");
            else if (catl_square_voltage != null)
                catl_square_voltage.AddToXml(xmlDoc, xe2, "CATL_SQUAREVOLTAGE");
            else if (catl_7637_4 != null)
                catl_7637_4.AddToXml(xmlDoc, xe2, "CATL_7637_4");
            else if (catl_Ripple != null)
                catl_Ripple.AddToXml(xmlDoc, xe2, "CATL_RIPPLE");
            else if (renault_eq_ic_04 != null)
                renault_eq_ic_04.AddToXml(xmlDoc, xe2, "RENAULT_EQ_IC_04");
            else if (renault_heq_ic_07 != null)
                renault_heq_ic_07.AddToXml(xmlDoc, xe2, "RENAULT_HEQ_IC_07");
            else if (vinFastPulseHV1 != null)
                vinFastPulseHV1.AddToXml(xmlDoc, xe2, "VinFast_PulseHV1");
            else if (changChengPulseHVRipple != null)
                changChengPulseHVRipple.AddToXml(xmlDoc, xe2, "HV_Ripple");
            else if (changChengShortTimeInterruption != null)
                changChengShortTimeInterruption.AddToXml(xmlDoc, xe2, "SHORT_TIME_INT");
            else if (ccOverVoltage != null)
                ccOverVoltage.AddToXml(xmlDoc, xe2, "CC_OVERVOLTAGE");
            else if (ccSuperImposedAV != null)
                ccSuperImposedAV.AddToXml(xmlDoc, xe2, "CC_SUPERIMPOSED_AV");
            else if (ccSlowIncreaseDecrease != null)
                ccSlowIncreaseDecrease.AddToXml(xmlDoc, xe2, "CC_SLOWINCREASEDECREASE");
            else if (ccMonentaryDrop != null)
                ccMonentaryDrop.AddToXml(xmlDoc, xe2, "CC_MOMENTARYDROP");
            else if (ccShortTimeInterrupt_E10 != null)
                ccShortTimeInterrupt_E10.AddToXml(xmlDoc, xe2, "CC_SHORTTIMEINTERRUPT");
            else if (ccVoltageDropReset != null)
                ccVoltageDropReset.AddToXml(xmlDoc, xe2, "CC_VOLTAGEDROPRESET");
            else if (ccStartProfile != null)
                ccStartProfile.AddToXml(xmlDoc, xe2, "CC_STARTPROFILE");
            else if (ccLoadDump != null)
                ccLoadDump.AddToXml(xmlDoc, xe2, "CC_LOADDUMP");
            else if (ccReverseVoltage != null)
                ccReverseVoltage.AddToXml(xmlDoc, xe2, "CC_REVERSEVOLTAGE");
            else if (ccGroundSupplyDeviation != null)
                ccGroundSupplyDeviation.AddToXml(xmlDoc, xe2, "CC_GROUNDSUPPLYDEVIATION");
            else if (ccOpenTest != null)
                ccOpenTest.AddToXml(xmlDoc, xe2, "CC_OPENTEST");
            else if (ccShortProtect != null)
                ccShortProtect.AddToXml(xmlDoc, xe2, "CC_SHORTPROTECT");
            else if (ccOverCurrent != null)
                ccOverCurrent.AddToXml(xmlDoc, xe2, "CC_OVERCURRENT");
            else if (ccFastCCC != null)
                ccFastCCC.AddToXml(xmlDoc, xe2, "CC_FASTCCC");
            else if (ccSlowICC != null)
                ccSlowICC.AddToXml(xmlDoc, xe2, "CC_SLOWICC");
            else if (obdKL30KL87 != null)
                obdKL30KL87.AddToXml(xmlDoc, xe2, "OBD_KL30_KL87");
            else if (obdEndurance != null)
                obdEndurance.AddToXml(xmlDoc, xe2, "OBD_ENDUARANCE");
            else if (cs00054_SLSC != null)
                cs00054_SLSC.AddToXml(xmlDoc, xe2, "CS00054_SLSC");

            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strUserTestName, m_testStandardName, m_testItemName);
                int iImageIdx = MainForm.GetImageIndex("");
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
                tbTmplName.Text = tmplName;
            }
        }

        public void LoadTest()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strUserTestName, m_testStandardName, m_testItemName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, m_userTestDir, m_testSuffix, MainForm.GetImageIndex(m_testStandardName) );
        }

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
                    XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 

                    foreach (XmlNode xn1 in nls)//遍历 
                    {
                        XmlElement xe_1 = (XmlElement)xn1;
                        XmlNodeList nls_1 = xn1.ChildNodes;

                        if (xe_1.Name == "GENERAL")
                        {
                            XmlNodeList nls_2 = xe_1.ChildNodes;
                            for (int j = 0; j < nls_2.Count; j++)
                            {
                                XmlElement xe_2 = (XmlElement)nls_2.Item(j);
                                if (xe_2.Name == "ENVIRON")
                                {
                                    enviromentParms_UC1.LoadFromXml(xe_1);
                                    continue;
                                }
                            }
                        }

                        if (xe_1.Name == "WAVEFORM")
                        {
                            XmlNodeList nls_2 = xe_1.ChildNodes;
                            for (int j = 0; j < nls_2.Count; j++)
                            {
                                XmlElement xe_2 = (XmlElement)nls_2.Item(j);

                                if (xe_2.Name == "IMPOSEAV")
                                    sav.LoadFromXml(xe_2);
                                else if (xe_2.Name == "MOMENTORYDROP")
                                    md.LoadFromXml(xe_2);
                                else if (xe_2.Name == "VOLTAGEDRWOP")
                                    vd.LoadFromXml(xe_2);
                                else if (xe_2.Name == "STARTINGPROFILE")
                                    sp.LoadFromXml(xe_2);
                                else if (xe_2.Name == "LOADDUMP")
                                    ld.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI210")
                                    fmc_ci210.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI220_MODE1")
                                    fmc_ci220_Mode1.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI220_MODE2")
                                    fmc_ci220_Mode2.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI220_MODE3")
                                    fmc_ci220_Mode3.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI230")
                                    fmc_ci230.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI231")
                                    fmc_ci231.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI250")
                                    fmc_ci250.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI260")
                                    fmc_ci260.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_CI260_V3")
                                    fmc_ci260_v3.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_RI130_MODE2")
                                    fmc_ri130_Mode2.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_RI130_MODE3")
                                    fmc_ri130_Mode3.LoadFromXml(xe_2);
                                else if (xe_2.Name == "FMC1278_RE321")
                                    fmc_re321.LoadFromXml(xe_2);
                                else if (xe_2.Name == "TTG_A12C")
                                    ttg_a12c.LoadFromXml(xe_2);
                                else if (xe_2.Name == "PFS3001")
                                    pfs3001.LoadFromXml(xe_2);
                                else if (xe_2.Name == "AWGCI230")
                                    awgCI230.LoadFromXml(xe_2);
                                else if (xe_2.Name == "SIGCI250")
                                    sigCI250.LoadFromXml(xe_2);

                                else if (xe_2.Name == "ISO7636_2_PULSE1")
                                    iso7637_2_pulse1.LoadFromXml(xe_2);
                                else if (xe_2.Name == "ISO7636_2_PULSE2B")
                                    iso7637_2_pulse2b.LoadFromXml(xe_2);
                                else if (xe_2.Name == "ISO7637_2_PULSE4")
                                    iso7637_2_pulse4.LoadFromXml(xe_2);
                                else if (xe_2.Name == "VW_EHV_9")
                                    vw_ehv9.LoadFromXml(xe_2);
                                else if (xe_2.Name == "VW_EHV_10")
                                    vw_ehv10_Rapid.LoadFromXml(xe_2);
                                else if (xe_2.Name == "GMW3172_SWITCHEDBATTERYLINE")
                                    gmw3172_batteryline.LoadFromXml(xe_2);
                                else if (xe_2.Name == "GMW3172_BATTERYVOLTAGEDROPOUT")
                                    gmw3172_batteryVlotageDropout.LoadFromXml(xe_2);
                                else if (xe_2.Name == "GMW3172_DISCRETETHRESHOLDVOLTAGE")
                                    gmw3172_discreteThresholdVoltage.LoadFromXml(xe_2);
                                else if (xe_2.Name == "GMW3172_CRANKWAVEFORMS")
                                    gmw3172_crankWaveforms.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CHANGAN_PULSE7C")
                                    changAnPulse7C.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CHANGAN_PULSE7D")
                                    changAnPulse7D.LoadFromXml(xe_2);
                                else if (xe_2.Name == "HD_POWERRESPONSEFEATRUE")
                                    hyundai_PowerResponse.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CATL_SQUAREVOLTAGE")
                                    catl_square_voltage.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CATL_7637_4")
                                    catl_7637_4.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CATL_RIPPLE")
                                    catl_Ripple.LoadFromXml(xe_2);
                                else if (xe_2.Name == "RENAULT_EQ_IC_04")
                                    renault_eq_ic_04.LoadFromXml(xe_2);
                                else if (xe_2.Name == "RENAULT_HEQ_IC_07")
                                    renault_heq_ic_07.LoadFromXml(xe_2);
                                else if (xe_2.Name == "VinFast_PulseHV1")
                                    vinFastPulseHV1.LoadFromXml(xe_2);

                                else if (xe_2.Name == "HV_Ripple")
                                    changChengPulseHVRipple.LoadFromXml(xe_2);
                                else if (xe_2.Name == "SHORT_TIME_INT")
                                    changChengShortTimeInterruption.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_OVERVOLTAGE")
                                    ccOverVoltage.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_SUPERIMPOSED_AV")
                                    ccSuperImposedAV.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_SLOWINCREASEDECREASE")
                                    ccSlowIncreaseDecrease.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_MOMENTARYDROP")
                                    ccMonentaryDrop.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_SHORTTIMEINTERRUPT")
                                    ccShortTimeInterrupt_E10.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_VOLTAGEDROPRESET")
                                    ccVoltageDropReset.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_STARTPROFILE")
                                    ccStartProfile.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_LOADDUMP")
                                    ccLoadDump.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_REVERSEVOLTAGE")
                                    ccReverseVoltage.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_GROUNDSUPPLYDEVIATION")
                                    ccGroundSupplyDeviation.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_OPENTEST")
                                    ccOpenTest.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_SHORTPROTECT")
                                    ccShortProtect.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_OVERCURRENT")
                                    ccOverCurrent.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CC_FASTCCC")
                                    ccFastCCC.LoadFromXml( xe_2);
                                else if (xe_2.Name == "CC_SLOWICC")
                                    ccSlowICC.LoadFromXml(xe_2);

                                else if (xe_2.Name == "OBD_KL30_KL87")
                                    obdKL30KL87.LoadFromXml(xe_2);
                                else if (xe_2.Name == "OBD_ENDUARANCE")
                                    obdEndurance.LoadFromXml(xe_2);
                                else if (xe_2.Name == "CS00054_SLSC")
                                    cs00054_SLSC.LoadFromXml(xe_2);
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

        private void LoadSG()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            gcf.LoadGlobalCfg();
            string sgTmpl = gcf.GetSGTmpl();
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            sgf.LoadSignalGenerator(sgTmpl);
            structComm st = new structComm();
            sgf.GetCommParms(ref st);
            sgIf = Drivers.LoadSGDriver(st);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!btnStart.Enabled)
                return;

            LoadSG();

            if ((sgIf == null) || (sgIf.Initialize() != ""))
            {
                MessageBox.Show("Signal generator not online");
                return;
            }

            progressBar1.Value = 1;
            progressBar1.Step = 1;
            bool bStartSuccess = false;
            double dTotalTime = 0;

            if (sav != null)
            {
                bStartSuccess = sav.Start(sgIf, this);
                dTotalTime = sav.GetTotalTime();
            }
            else if (md != null)
            {
                bStartSuccess = md.Start(sgIf, this);
                dTotalTime = md.GetTotalTime();
            }
            else if (vd != null)
            {
                bStartSuccess = vd.Start(sgIf, this);
                dTotalTime = vd.GetTotalTime();
            }
            else if (sp != null)
            {
                bStartSuccess = sp.Start(sgIf, this);
                dTotalTime = sp.GetTotalTime();
            }
            else if (ld != null)
            {
                bStartSuccess = ld.Start(sgIf, this);
                dTotalTime = ld.GetTotalTime();
            }
            else if (fmc_ci210 != null)
            {
                bStartSuccess = fmc_ci210.Start(sgIf, this);
                dTotalTime = fmc_ci210.GetTotalTime();
            }
            else if (fmc_ci220_Mode1 != null)
            {
                bStartSuccess = fmc_ci220_Mode1.Start(sgIf, this);
                dTotalTime = fmc_ci220_Mode1.GetTotalTime();
            }
            else if (fmc_ci220_Mode2 != null)
            {
                bStartSuccess = fmc_ci220_Mode2.Start(sgIf, this);
                dTotalTime = fmc_ci220_Mode2.GetTotalTime();
            }
            else if (fmc_ci220_Mode3 != null)
            {
                bStartSuccess = fmc_ci220_Mode3.Start(sgIf, this);
                dTotalTime = fmc_ci220_Mode3.GetTotalTime();
            }
            else if (fmc_ci230 != null)
            {
                bStartSuccess = fmc_ci230.Start(sgIf, this);
                dTotalTime = fmc_ci230.GetTotalTime();
            }
            else if (fmc_ci231 != null)
            {
                bStartSuccess = fmc_ci231.Start(sgIf, this);
                dTotalTime = fmc_ci231.GetTotalTime();
            }
            else if (fmc_ci250 != null)
            {
                bStartSuccess = fmc_ci250.Start(sgIf, this);
                dTotalTime = fmc_ci250.GetTotalTime();
            }
            else if (fmc_ci260 != null)
            {
                bStartSuccess = fmc_ci260.Start(sgIf, this);
                dTotalTime = fmc_ci260.GetTotalTime();
            }
            else if (fmc_ci260_v3 != null)
            {
                bStartSuccess = fmc_ci260_v3.Start(sgIf, this);
                dTotalTime = fmc_ci260_v3.GetTotalTime();
            }
            else if (fmc_ri130_Mode2 != null)
            {
                bStartSuccess = fmc_ri130_Mode2.Start(sgIf, this);
                dTotalTime = fmc_ri130_Mode2.GetTotalTime();
            }
            else if (fmc_ri130_Mode3 != null)
            {
                bStartSuccess = fmc_ri130_Mode3.Start(sgIf, this);
                dTotalTime = fmc_ri130_Mode3.GetTotalTime();
            }
            else if (fmc_re321 != null)
            {
                bStartSuccess = fmc_re321.Start(sgIf, this);
                dTotalTime = fmc_re321.GetTotalTime();
            }
            else if (ttg_a12c != null)
            {
                bStartSuccess = ttg_a12c.Start(sgIf, this);
                dTotalTime = ttg_a12c.GetTotalTime();
            }
            else if (pfs3001 != null)
            {
                bStartSuccess = pfs3001.Start(sgIf, this);
                dTotalTime = pfs3001.GetTotalTime();
            }
            else if (awgCI230 != null)
            {
                bStartSuccess = awgCI230.Start(sgIf, this);
                dTotalTime = awgCI230.GetTotalTime();
            }
            else if (sigCI250 != null)
            {
                bStartSuccess = sigCI250.Start(sgIf, this);
                dTotalTime = sigCI250.GetTotalTime();
            }
            else if (iso7637_2_pulse1 != null)
            {
                bStartSuccess = iso7637_2_pulse1.Start(sgIf, this);
                dTotalTime = iso7637_2_pulse1.GetTotalTime();
            }
            else if (iso7637_2_pulse2b != null)
            {
                bStartSuccess = iso7637_2_pulse2b.Start(sgIf, this);
                dTotalTime = iso7637_2_pulse2b.GetTotalTime();
            }
            else if (iso7637_2_pulse4 != null)
            {
                bStartSuccess = iso7637_2_pulse4.Start(sgIf, this);
                dTotalTime = iso7637_2_pulse4.GetTotalTime();
            }
            else if (vw_ehv9 != null)
            {
                bStartSuccess = vw_ehv9.Start(sgIf, this);
                dTotalTime = vw_ehv9.GetTotalTime();
            }
            else if (vw_ehv10_Rapid != null)
            {
                bStartSuccess = vw_ehv10_Rapid.Start(sgIf, this);
                dTotalTime = vw_ehv10_Rapid.GetTotalTime();
            }
            else if (gmw3172_batteryline != null)
            {
                bStartSuccess = gmw3172_batteryline.Start(sgIf, this);
                dTotalTime = gmw3172_batteryline.GetTotalTime();
            }
            else if (gmw3172_batteryVlotageDropout != null)
            {
                bStartSuccess = gmw3172_batteryVlotageDropout.Start(sgIf, this);
                dTotalTime = gmw3172_batteryVlotageDropout.GetTotalTime();
            }
            else if (gmw3172_discreteThresholdVoltage != null)
            {
                bStartSuccess = gmw3172_discreteThresholdVoltage.Start(sgIf, this);
                dTotalTime = gmw3172_discreteThresholdVoltage.GetTotalTime();
            }
            else if (gmw3172_crankWaveforms != null)
            {
                bStartSuccess = gmw3172_crankWaveforms.Start(sgIf, this);
                dTotalTime = gmw3172_crankWaveforms.GetTotalTime();
            }
            else if (changAnPulse7C != null)
            {
                bStartSuccess = changAnPulse7C.Start(sgIf, this);
                dTotalTime = changAnPulse7C.GetTotalTime();
            }
            else if (changAnPulse7D != null)
            {
                bStartSuccess = changAnPulse7D.Start(sgIf, this);
                dTotalTime = changAnPulse7D.GetTotalTime();
            }
            else if (hyundai_PowerResponse != null)
            {
                bStartSuccess = hyundai_PowerResponse.Start(sgIf, this);
                dTotalTime = hyundai_PowerResponse.GetTotalTime();
            }
            else if (catl_square_voltage != null)
            {
                bStartSuccess = catl_square_voltage.Start(sgIf, this);
                dTotalTime = catl_square_voltage.GetTotalTime();
            }
            else if (catl_7637_4 != null)
            {
                bStartSuccess = catl_7637_4.Start(sgIf, this);
                dTotalTime = catl_7637_4.GetTotalTime();
            }
            else if (catl_Ripple != null)
            {
                bStartSuccess = catl_Ripple.Start(sgIf, this);
                dTotalTime = catl_Ripple.GetTotalTime();
            }
            else if (renault_eq_ic_04 != null)
            {
                bStartSuccess = renault_eq_ic_04.Start(sgIf, this);
                dTotalTime = renault_eq_ic_04.GetTotalTime();
            }
            else if (renault_heq_ic_07 != null)
            {
                bStartSuccess = renault_heq_ic_07.Start(sgIf, this);
                dTotalTime = renault_heq_ic_07.GetTotalTime();
            }
            else if (vinFastPulseHV1 != null)
            {
                bStartSuccess = vinFastPulseHV1.Start(sgIf, this);
                dTotalTime = vinFastPulseHV1.GetTotalTime();
            }
            else if (changChengPulseHVRipple != null)
            {
                bStartSuccess = changChengPulseHVRipple.Start(sgIf, this);
                dTotalTime = changChengPulseHVRipple.GetTotalTime();
            }
            else if (changChengShortTimeInterruption != null)
            {
                bStartSuccess = changChengShortTimeInterruption.Start(sgIf, this);
                dTotalTime = changChengShortTimeInterruption.GetTotalTime();
            }
            else if (ccOverVoltage != null)
            {
                bStartSuccess = ccOverVoltage.Start(sgIf, this);
                dTotalTime = ccOverVoltage.GetTotalTime();
            }
            else if (ccSuperImposedAV != null)
            {
                bStartSuccess = ccSuperImposedAV.Start(sgIf, this);
                dTotalTime = ccSuperImposedAV.GetTotalTime();
            }
            else if (ccSlowIncreaseDecrease != null)
            {
                bStartSuccess = ccSlowIncreaseDecrease.Start(sgIf, this);
                dTotalTime = ccSlowIncreaseDecrease.GetTotalTime();
            }
            else if (ccMonentaryDrop != null)
            {
                bStartSuccess = ccMonentaryDrop.Start(sgIf, this);
                dTotalTime = ccMonentaryDrop.GetTotalTime();
            }
            else if (ccShortTimeInterrupt_E10 != null)
            {
                bStartSuccess = ccShortTimeInterrupt_E10.Start(sgIf, this);
                dTotalTime = ccShortTimeInterrupt_E10.GetTotalTime();
            }
            else if (ccVoltageDropReset != null)
            {
                bStartSuccess = ccVoltageDropReset.Start(sgIf, this);
                dTotalTime = ccVoltageDropReset.GetTotalTime();
            }
            else if (ccStartProfile != null)
            {
                bStartSuccess = ccStartProfile.Start(sgIf, this);
                dTotalTime = ccStartProfile.GetTotalTime();
            }
            else if (ccLoadDump != null)
            {
                bStartSuccess = ccLoadDump.Start(sgIf, this);
                dTotalTime = ccLoadDump.GetTotalTime();
            }
            else if (ccReverseVoltage != null)
            {
                bStartSuccess = ccReverseVoltage.Start(sgIf, this);
                dTotalTime = ccReverseVoltage.GetTotalTime();
            }
            else if (ccGroundSupplyDeviation != null)
            {
                bStartSuccess = ccGroundSupplyDeviation.Start(sgIf, this);
                dTotalTime = ccGroundSupplyDeviation.GetTotalTime();
            }
            else if (ccOpenTest != null)
            {
                bStartSuccess = ccOpenTest.Start(sgIf, this);
                dTotalTime = ccOpenTest.GetTotalTime();
            }
            else if (ccShortProtect != null)
            {
                bStartSuccess = ccShortProtect.Start(sgIf, this);
                dTotalTime = ccShortProtect.GetTotalTime();
            }
            else if (ccOverCurrent != null)
            {
                bStartSuccess = ccOverCurrent.Start(sgIf, this);
                dTotalTime = ccOverCurrent.GetTotalTime();
            }
            else if (ccFastCCC != null)
            {
                bStartSuccess = ccFastCCC.Start(sgIf, this);
                dTotalTime = ccFastCCC.GetTotalTime();
            }
            else if (ccSlowICC != null)
            {
                bStartSuccess = ccSlowICC.Start(sgIf, this);
                dTotalTime = ccSlowICC.GetTotalTime();
            }
            else if (obdKL30KL87 != null)
            {
                bStartSuccess = obdKL30KL87.Start(sgIf, this);
                dTotalTime = obdKL30KL87.GetTotalTime();
            }
            else if (obdEndurance != null)
            {
                bStartSuccess = obdEndurance.Start(sgIf, this);
                dTotalTime = obdEndurance.GetTotalTime();
            }
            else if (cs00054_SLSC != null)
            {
                bStartSuccess = cs00054_SLSC.Start(sgIf, this);
                dTotalTime = cs00054_SLSC.GetTotalTime();
            }

            if (bStartSuccess)
            {
                progressBar1.Maximum = Convert.ToInt32( dTotalTime);
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            else
                MessageBox.Show("Start wave form failed!");
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!btnStop.Enabled)
                return;

            sgIf.PowerOff();
            if (sav != null)
                sav.Stop();
            else if (md != null)
                md.Stop();
            else if (vd != null)
                vd.Stop();
            else if (sp != null)
                sp.Stop();
            else if (ld != null)
                ld.Stop();
            else if (fmc_ci210 != null)
                fmc_ci210.Stop();
            else if (fmc_ci220_Mode1 != null)
                fmc_ci220_Mode1.Stop();
            else if (fmc_ci220_Mode2 != null)
                fmc_ci220_Mode2.Stop();
            else if (fmc_ci220_Mode3 != null)
                fmc_ci220_Mode3.Stop();
            else if (fmc_ci230 != null)
                fmc_ci230.Stop();
            else if (pfs3001 != null)
                pfs3001.Stop();
            else if (awgCI230 != null)
                awgCI230.Stop();
            else if (sigCI250 != null)
                sigCI250.Stop();
            else if (fmc_ci231 != null)
                fmc_ci231.Stop();
            else if (fmc_ci250 != null)
                fmc_ci250.Stop();
            else if (fmc_ci260 != null)
                fmc_ci260.Stop();
            else if (fmc_ci260_v3 != null)
                fmc_ci260_v3.Stop();
            else if (fmc_ri130_Mode2 != null)
                fmc_ri130_Mode2.Stop();
            else if (fmc_ri130_Mode3 != null)
                fmc_ri130_Mode3.Stop();
            else if (fmc_re321 != null)
                fmc_re321.Stop();
            else if (ttg_a12c != null)
                ttg_a12c.Stop();
            else if (vw_ehv9 != null)
                vw_ehv9.Stop();
            else if (vw_ehv10_Rapid != null)
                vw_ehv10_Rapid.Stop();
            else if (iso7637_2_pulse1 != null)
                iso7637_2_pulse1.Stop();
            else if (iso7637_2_pulse2b != null)
                iso7637_2_pulse2b.Stop();
            else if (iso7637_2_pulse4 != null)
                iso7637_2_pulse4.Stop();
            else if (gmw3172_batteryline != null)
                gmw3172_batteryline.Stop();
            else if (gmw3172_batteryVlotageDropout != null)
                gmw3172_batteryVlotageDropout.Stop();
            else if (gmw3172_discreteThresholdVoltage != null)
                gmw3172_discreteThresholdVoltage.Stop();
            else if (gmw3172_crankWaveforms != null)
                gmw3172_crankWaveforms.Stop();
            else if (changAnPulse7C != null)
                changAnPulse7C.Stop();
            else if (changAnPulse7D != null)
                changAnPulse7D.Stop();
            else if (hyundai_PowerResponse != null)
                hyundai_PowerResponse.Stop();
            else if (catl_square_voltage != null)
                catl_square_voltage.Stop();
            else if (catl_7637_4 != null)
                catl_7637_4.Stop();
            else if (catl_Ripple != null)
                catl_Ripple.Stop();
            else if (renault_eq_ic_04 != null)
                renault_eq_ic_04.Stop();
            else if (renault_heq_ic_07 != null)
                renault_heq_ic_07.Stop();
            else if (vinFastPulseHV1 != null)
                vinFastPulseHV1.Stop();
            else if (changChengPulseHVRipple != null)
                changChengPulseHVRipple.Stop();
            else if (changChengShortTimeInterruption != null)
                changChengShortTimeInterruption.Stop();
            else if (ccOverVoltage != null)
                ccOverVoltage.Stop();
            else if (ccSuperImposedAV != null)
                ccSuperImposedAV.Stop();
            else if (ccSlowIncreaseDecrease != null)
                ccSlowIncreaseDecrease.Stop();
            else if (ccMonentaryDrop != null)
                ccMonentaryDrop.Stop();
            else if (ccShortTimeInterrupt_E10 != null)
                ccShortTimeInterrupt_E10.Stop();
            else if (ccVoltageDropReset != null)
                ccVoltageDropReset.Stop();
            else if (ccStartProfile != null)
                ccStartProfile.Stop();
            else if (ccLoadDump != null)
                ccLoadDump.Stop();
            else if (ccReverseVoltage != null)
                ccReverseVoltage.Stop();
            else if (ccGroundSupplyDeviation != null)
                ccGroundSupplyDeviation.Stop();
            else if (ccOpenTest != null)
                ccOpenTest.Stop();
            else if (ccShortProtect != null)
                ccShortProtect.Stop();
            else if (ccOverCurrent != null)
                ccOverCurrent.Stop();
            else if (ccFastCCC != null)
                ccFastCCC.Stop();
            else if (ccSlowICC != null)
                ccSlowICC.Stop();
            else if (obdKL30KL87 != null)
                obdKL30KL87.Stop();
            else if (obdEndurance != null)
                obdEndurance.Stop();
            else if (cs00054_SLSC != null)
                cs00054_SLSC.Stop();

            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        public void SetCI250TestLevel(string testLevel)
        {
            fmc_ci250.SetCI250TestLevel(testLevel);
        }
        public void SetCI260TestLevel(string testLevel)
        {
            fmc_ci260.SetCI260TestLevel(testLevel);
        }

        public void Finished(bool bCanceld)
        {
            progressBar1.Value = 0;
            sgIf.PowerOff();

            btnStart.Enabled = true;
            btnStop.Enabled = false;

            if (bCanceld)
                MessageBox.Show("Test interrupted!");
            else
                MessageBox.Show("Done");
        }

        public void UpdateProgress()
        {
            if (progressBar1.Value >= progressBar1.Maximum)
                progressBar1.Value = 0;
            else
                progressBar1.Value++;
        }

        public void SetProgress(int count)
        {
            this.Invoke(
                         (MethodInvoker)delegate
                         {
                            progressBar1.Value = count % progressBar1.Maximum;
                         });
        }

        public void LoadDefault()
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

            LoadTest(fileName);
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

        public void DrawWave()
        {
            if (sav != null)
                sav.DrawWave();
            else if (md != null)
                md.DrawWave();
            else if (vd != null)
                vd.DrawWave();
            else if (sp != null)
                sp.DrawWave();
            else if (ld != null)
                ld.DrawWave();
            else if (fmc_ci210 != null)
                fmc_ci210.DrawWave();
            else if (fmc_ci220_Mode1 != null)
                fmc_ci220_Mode1.DrawWave();
            else if (fmc_ci220_Mode2 != null)
                fmc_ci220_Mode2.DrawWave();
            else if (fmc_ci220_Mode3 != null)
                fmc_ci220_Mode3.DrawWave();
            else if (fmc_ci230 != null)
                fmc_ci230.DrawWave();
            else if (fmc_ci231 != null)
                fmc_ci231.DrawWave();
            else if (fmc_ci250 != null)
                fmc_ci250.DrawWave();
            else if (fmc_ci260 != null)
                fmc_ci260.DrawWave();
            else if (fmc_ci260_v3 != null)
                fmc_ci260_v3.DrawWave();
            else if (fmc_ri130_Mode2 != null)
                fmc_ri130_Mode2.DrawWave();
            else if (fmc_ri130_Mode3 != null)
                fmc_ri130_Mode3.DrawWave();
            else if (fmc_re321 != null)
                fmc_re321.DrawWave();
            else if (ttg_a12c != null)
                ttg_a12c.DrawWave();
            else if (pfs3001 != null)
                pfs3001.DrawWave();
            else if (awgCI230 != null)
                awgCI230.DrawWave();
            else if (sigCI250 != null)
                sigCI250.DrawWave();
            else if (vw_ehv9 != null)
                vw_ehv9.DrawWave();
            else if (vw_ehv10_Rapid != null)
                vw_ehv10_Rapid.DrawWave();
            else if (iso7637_2_pulse1 != null)
                iso7637_2_pulse1.DrawWave();
            else if (iso7637_2_pulse2b != null)
                iso7637_2_pulse2b.DrawWave();
            else if (iso7637_2_pulse4 != null)
                iso7637_2_pulse4.DrawWave();
            else if (gmw3172_batteryline != null)
                gmw3172_batteryline.DrawWave();
            else if (gmw3172_batteryVlotageDropout != null)
                gmw3172_batteryVlotageDropout.DrawWave();
            else if (gmw3172_discreteThresholdVoltage != null)
                gmw3172_discreteThresholdVoltage.DrawWave();
            else if (gmw3172_crankWaveforms != null)
                gmw3172_crankWaveforms.DrawWave();
            else if (changAnPulse7C != null)
                changAnPulse7C.DrawWave();
            else if (changAnPulse7D != null)
                changAnPulse7D.DrawWave();
            else if (hyundai_PowerResponse != null)
                hyundai_PowerResponse.DrawWave();
            else if (catl_square_voltage != null)
                catl_square_voltage.DrawWave();
            else if (catl_7637_4 != null)
                catl_7637_4.DrawWave();
            else if (catl_Ripple != null)
                catl_Ripple.DrawWave();
            else if (renault_eq_ic_04 != null)
                renault_eq_ic_04.DrawWave();
            else if (renault_heq_ic_07 != null)
                renault_heq_ic_07.DrawWave();
            else if (vinFastPulseHV1 != null)
                vinFastPulseHV1.DrawWave();
            else if (changChengPulseHVRipple != null)
                changChengPulseHVRipple.DrawWave();
            else if (changChengShortTimeInterruption != null)
                changChengShortTimeInterruption.DrawWave();
            else if (ccOverVoltage != null)
                ccOverVoltage.DrawWave();
            else if (ccSuperImposedAV != null)
                ccSuperImposedAV.DrawWave();
            else if (ccSlowIncreaseDecrease != null)
                ccSlowIncreaseDecrease.DrawWave();
            else if (ccMonentaryDrop != null)
                ccMonentaryDrop.DrawWave();
            else if (ccShortTimeInterrupt_E10 != null)
                ccShortTimeInterrupt_E10.DrawWave();
            else if (ccVoltageDropReset != null)
                ccVoltageDropReset.DrawWave();
            else if (ccStartProfile != null)
                ccStartProfile.DrawWave();
            else if (ccLoadDump != null)
                ccLoadDump.DrawWave();
            else if (ccReverseVoltage != null)
                ccReverseVoltage.DrawWave();
            else if (ccGroundSupplyDeviation != null)
                ccGroundSupplyDeviation.DrawWave();
            else if (ccOpenTest != null)
                ccOpenTest.DrawWave();
            else if (ccShortProtect != null)
                ccShortProtect.DrawWave();
            else if (ccOverCurrent != null)
                ccOverCurrent.DrawWave();
            else if (ccFastCCC != null)
                ccFastCCC.DrawWave();
            else if (ccSlowICC != null)
                ccSlowICC.DrawWave();
            else if (obdKL30KL87 != null)
                obdKL30KL87.DrawWave();
            else if (obdEndurance != null)
                obdEndurance.DrawWave();
            else if (cs00054_SLSC != null)
                cs00054_SLSC.DrawWave();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG|*.png";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                WaveFormCapture wfc = new WaveFormCapture(m_mf, m_tv, sfd.FileName);
                bool bResult = wfc.GetResult();
                if (bResult)
                    MessageBox.Show("Done!");
                else
                    MessageBox.Show("Capture failed!");
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (stTransientReport.strDUTTestPulseStandard == "")
                stTransientReport.strDUTTestPulseStandard = m_testStandardName;
            if (stTransientReport.strDUTTestPulseNumber == "")
                stTransientReport.strDUTTestPulseNumber = m_testItemName;

            TransientReportDialog trd = new TransientReportDialog(m_mf, m_tv, m_testStandardName, m_testItemName);
            if (trd.ShowDialog() == DialogResult.OK)
            {
                trd.GetReportData(ref stTransientReport);
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "RTF|*.rtf";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    RTFGenerator rtf = new RTFGenerator(true, "Transient Test Report", true, "Compliance Directed", saveFileDialog1.FileName);
                    rtf.AddReportTitle("Test Report", rtf.GetFont("Sun", 16, "BOLD"));

                    rtf.AddText("", rtf.GetFont("Sun", 10, "NORMAL"));
                    DataGridView dgv = new DataGridView();
                    dgv.AllowUserToAddRows = false;
                    dgv.ColumnCount = 2;
                    dgv.Columns[0].Width = 200;
                    dgv.Columns[1].Width = 500;
                    dgv.Rows.Add("DUT Operating Mode:", stTransientReport.strDUTOperatingMode);
                    dgv.Rows.Add("DUT ID:", stTransientReport.strDUTID);
                    dgv.Rows.Add("DUT Connection Pin:", stTransientReport.strDUTConnectionPin);
                    dgv.Rows.Add("Test Pulse Standerd:", stTransientReport.strDUTTestPulseStandard);
                    dgv.Rows.Add("Test Pulse Number:", stTransientReport.strDUTTestPulseNumber);
                    rtf.AddTable(dgv, 2, false, false, rtf.GetFont("Sun", 12, "NORMAL"), rtf.GetFont("Sun", 12, "NORMAL"), 80);

                    rtf.AddText("", rtf.GetFont("Sun", 10, "NORMAL"));
                    rtf.AddText("Test Setup Photo:", rtf.GetFont("Sun", 10, "Normal"));
                    for (int i = 0; i < stTransientReport.stblTestSetupPhoto.RowCount; i++)
                    {
                        string path = Convert.ToString(stTransientReport.stblTestSetupPhoto.GetValue(i, 0));
                        string desc = Convert.ToString(stTransientReport.stblTestSetupPhoto.GetValue(i, 1));
                        if (File.Exists(path))
                        {
                            rtf.AddText(desc, rtf.GetFont("Sun", 9.5F, "Normal"));
                            rtf.AddImage(Image.FromFile(path));
                        }
                    }

                    rtf.AddText("", rtf.GetFont("Sun", 10, "NORMAL"));
                    rtf.AddText("Test Pulse Picture:", rtf.GetFont("Sun", 10, "Normal"));
                    for (int i = 0; i < stTransientReport.stblPulsePicture.RowCount; i++)
                    {
                        string path = Convert.ToString(stTransientReport.stblPulsePicture.GetValue(i, 0));
                        string desc = Convert.ToString(stTransientReport.stblPulsePicture.GetValue(i, 1));
                        if (File.Exists(path))
                        {
                            rtf.AddText(desc, rtf.GetFont("Sun", 9.5F, "Normal"));
                            rtf.AddImage(Image.FromFile(path));
                        }
                    }

                    rtf.AddText("", rtf.GetFont("Sun", 10, "NORMAL"));
                    string str = "DUT Performance Deviation: ";
                    if (stTransientReport.strPerformanceDeviation != "")
                        str += stTransientReport.strPerformanceDeviation;
                    else
                        str += "None";
                    rtf.AddText(str, rtf.GetFont("Sun", 10, "Normal"));

                    for (int i = 0; i < stTransientReport.stblPerformanceChart.RowCount; i++)
                    {
                        string path = Convert.ToString(stTransientReport.stblPerformanceChart.GetValue(i, 0));
                        string desc = Convert.ToString(stTransientReport.stblPerformanceChart.GetValue(i, 1));
                        if (File.Exists(path))
                        {
                            rtf.AddText(desc, rtf.GetFont("Sun", 9.5F, "Normal"));
                            rtf.AddImage(Image.FromFile(path));
                        }
                    }

                    rtf.EndDoc();
                    MessageBox.Show("Done!");
                }
            }
        }

        ReportCI220Tmpl rptTmpl;
        int iSelectedUCIdx = -1;
        public void LoadTestReportTmpl(string text)
        {
            rptTmpl = m_mf.GetReportCI220Tmpl();
            rptTmpl.LoadTestReport( text );
        }
        public void CreateTestResultUC(structSampleInfo st)
        {
            ReportCI220TestResult_UC _uc1 = new ReportCI220TestResult_UC();
            _uc1.SetOperationMode(st.strOperationMode);
            _uc1.SetSampleID(st.strSampleID);
            _uc1.SetInterfaces(st.strTestInterfaces);
            _uc1.SetRequiredStatus(st.strRequiredStatus);
            rptTmpl.AddTestResult(_uc1);
            iSelectedUCIdx = rptTmpl.GetTestResultNum() - 1;
        }

        public void SaveReportTmpl()
        {
            rptTmpl.Save();
        }

        public void SetWaveForm(string text)
        {
            ReportCI220TestResult_UC _uc1 = rptTmpl.GetTestResultUC(iSelectedUCIdx);
            if (_uc1 != null)
            {
                _uc1.SetWaveForm(text);
            }
        }

        private void btnRecordDeviation_Click(object sender, EventArgs e)
        {
            AddDeviationDialog add = new AddDeviationDialog( DeviationList.alDeviations );
            if (add.ShowDialog() == DialogResult.OK)
            {
                ReportCI220TestResult_UC _uc1 = rptTmpl.GetTestResultUC(iSelectedUCIdx);
                if (_uc1 != null)
                {
                    _uc1.AddDeviation(add.GetName(), add.GetDesc(), add.GetStatus(), add.GetPicPath() );
                    rptTmpl.Save();
                }
            }
        }

        public bool TestExists(string waveForm, structSampleInfo st)
        {
            return rptTmpl.TestExists(waveForm, st);
        }
        public void SelectUC(string waveForm, structSampleInfo st)
        {
            iSelectedUCIdx = rptTmpl.SelectUC(waveForm, st);
            ReportCI220TestResult_UC _uc1 = rptTmpl.GetTestResultUC(iSelectedUCIdx);
            if (_uc1 != null)
            {
                _uc1.ClearDeviations();
            }
        }
    }
}