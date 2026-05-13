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
using LFILAB.WaveForms.FMC1278;

namespace LFILAB
{
    public partial class NavigateForm : Form
    {
        MainForm m_mf;

        AmplifierForm Amplifier;
        SignalGeneratorForm SignalGenerator;
        OcsilloscopeForm Oscilloscope;

        WaveForm sav_f;
        WaveForm md_f;
        WaveForm vd_f;
        WaveForm sp_f;
        WaveForm ld_f;

        WaveForm ci210_f;
        WaveForm ci220_Mode1_f;
        WaveForm ci220_Mode2_f;
        WaveForm ci220_Mode3_f;
        WaveForm ci230_f;
        WaveForm ci231_f;
        WaveForm ci250_f;
        WaveForm ci260_f;
        WaveForm ci260_V3_f;
        WaveForm ri130_Mode2_f;
        WaveForm ri130_Mode3_f;
        WaveForm re321_f;
        WaveForm ttg_a12c_f;
        WaveForm pfs3001_f;
        WaveForm awgCI230_f;
        WaveForm sigCI250_f;

        WaveForm vw_ehv_9_f;
        WaveForm vw_ehv_10_f;

        WaveForm iso7637_2_pulse_1_f;
        WaveForm iso7637_2_pulse_2b_f;
        WaveForm iso7637_2_pulse_4_f;

        WaveForm gmw3172_swl_f;
        WaveForm gmw3172_bvd_f;
        WaveForm gmw3172_dtv_f;
        WaveForm gmw3172_cw_f;

        WaveForm pulse7C_f;
        WaveForm pulse7D_f;

        WaveForm hd_prf_f;

        WaveForm catl_sv_f;
        WaveForm catl_7637_4_f;
        WaveForm catl_Ripple_f;

        WaveForm renault_eq_ic_04;
        WaveForm renault_heq_ic_07;

        WaveForm vinFastPulseHV1;

        WaveForm changChengHVRipple;
        WaveForm changChengShortTimeInterruption;
        WaveForm ccOverVoltage;
        WaveForm ccSuperImposedAV;
        WaveForm ccSlowIncreaseDecrease;
        WaveForm ccMomentaryInterrupt;
        WaveForm ccShortTimeInterrupt_E10;
        WaveForm ccVoltageDropReset;
        WaveForm ccStartProfile;
        WaveForm ccLoadDump;
        WaveForm ccReverseVoltage;
        WaveForm ccGroundSupplyDeviation;
        WaveForm ccOpenTest;
        WaveForm ccShortProtect;
        WaveForm ccOverCurrent;
        WaveForm ccFastCCC;
        WaveForm ccSlowICC;

        WaveForm obd_kl30_kl87;
        WaveForm obd_endurance;

        WaveForm cs00054_SLSC_f;

        CustomWaveFormTest cwft;

        TestDeviceTmpl tdt;
        SampleInfoTmpl sit;

        ReportCI220Tmpl rpt;
        ChangChengReportTmpl ccrpt;
        DCTestTmpl cc_dc;
        OverVoltageTmpl ov;
        SuperImposedACTmpl siac;
        SlowDecreaseIncreaseTmpl sdit;
        MomentaryDropTmpl mdt;
        DropResetTmpl dr;
        StartProfileTmpl spt;
        CCLoadDumpTmpl ccld;
        ReverseVoltageTmpl rvt;
        DeviationTmpl dt;
        OpenTestTmpl ott;

        
        public NavigateForm(MainForm mf )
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

            /* if (treeView1.Nodes.Count > 8)
            {
                treeView1.Nodes.RemoveAt(8);
            }*/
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
            //this.Hide();
        }

        private void NavigateForm_Load(object sender, EventArgs e)
        {
            treeView1.AllowDrop = true;

            Amplifier = new AmplifierForm(m_mf, treeView1);
            Amplifier.LoadAmplifier();
            SignalGenerator = new SignalGeneratorForm(m_mf, treeView1);
            SignalGenerator.LoadSignalGenerator();
            Oscilloscope = new OcsilloscopeForm(m_mf, treeView1);
            Oscilloscope.LoadOcsilloscope();
            DeviceRefresh();

            sav_f = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                  MainForm.strSuperImposedAVName,  MainForm.strTestSuffix, false, 
                                     Const.ISO16750.SupperImposedAV.TestLevel.str12V, Const.ISO16750.SupperImposedAV.TestSeverity.strSeverity1);
            md_f = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                  MainForm.strMomentoryDropName, MainForm.strTestSuffix, false, 
                                     Const.ISO16750.MomentoryDrop.TestLevel._12V, Const.ISO16750.MomentoryDrop.Code.strCodeA);
            vd_f = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                  MainForm.strVoltageDropName,  MainForm.strTestSuffix, false,
                                     Const.ISO16750.VoltageDrop.TestLevel._12V, Const.ISO16750.VoltageDrop.Code.strCodeA);
            sp_f = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                  MainForm.strStartingProfileName, MainForm.strTestSuffix, false, 
                                     Const.ISO16750.StartingProfile.TestLevel._12V, Const.ISO16750.StartingProfile.TestSeverity.strLevel1);
            ld_f = new WaveForm(m_mf, treeView1, MainForm.strISO16750TestStandardName,
                                  MainForm.strLoadDumpName, MainForm.strTestSuffix, false,
                                     Const.ISO16750.LoadDump.TestLevel._12V, Const.ISO16750.LoadDump.TestSeverity.strTestA);

            ci210_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI210Name, MainForm.strTestSuffix, false, Const.FMC1278.CI210.strLevel1, "");
            ci220_Mode1_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI220_Mode1_Name,  MainForm.strTestSuffix, false, Const.FMC1278.CI220_Mode1.strPulseA1, "");
            ci220_Mode2_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                 MainForm.strCI220_Mode2_Name, MainForm.strTestSuffix, false, Const.FMC1278.CI220_Mode2.strPulseA1, "");
            ci220_Mode3_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                      MainForm.strCI220_Mode3_Name,  MainForm.strTestSuffix, false, Const.FMC1278.CI220_Mode3.strPulseA2_1, "");
            ci230_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI230Name, MainForm.strTestSuffix, false, Const.FMC1278.CI230.strGeneral, "");
            ci231_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI231Name,MainForm.strTestSuffix, false, Const.FMC1278.CI231.str24V, "");
            ci250_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI250Name, MainForm.strTestSuffix, false, Const.FMC1278.CI250.strCategoryOther_Sequence1, "");
            ci260_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI260Name, MainForm.strTestSuffix, false, Const.FMC1278.CI260.TestLevel.strWaveA_12V, Const.FMC1278.CI260.T.str100uS);
            ci260_V3_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strCI260_V3_Name, MainForm.strTestSuffix, false, Const.FMC1278.CI260.TestLevel_V3.strWave_12V, "");
            ri130_Mode2_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strRI130_Mode2_Name, MainForm.strTestSuffix, false, Const.FMC1278.RI130_MODE2.strPulseA2_1, "");
            ri130_Mode3_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strRI130_Mode3_Name, MainForm.strTestSuffix, false, Const.FMC1278.RI130_MODE3.strPulseA2_1, "");
            re321_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strRE321Name, MainForm.strTestSuffix, false, "", "");
            ttg_a12c_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strTTG_A12CName, MainForm.strTestSuffix, false, "", "");
            pfs3001_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strPFS3001_Name, MainForm.strTestSuffix, false, "", "");
            awgCI230_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strAWG_CI230_Name, MainForm.strTestSuffix, false, "", "");
            sigCI250_f = new WaveForm(m_mf, treeView1, MainForm.strFMC1278StandardName,
                                  MainForm.strSIG_CI250_Name, MainForm.strTestSuffix, false, "", "");

            vw_ehv_9_f = new WaveForm(m_mf, treeView1, MainForm.strVolksWagenStandardName,
                                  MainForm.strVW_EHV_9_Name, MainForm.strTestSuffix, false, Const.VolksWagen.EHV_9.strTestCase1_450VDC, "");
            vw_ehv_10_f = new WaveForm(m_mf, treeView1, MainForm.strVolksWagenStandardName,
                                  MainForm.strVW_EHV_10_Name, MainForm.strTestSuffix, false, Const.VolksWagen.EHV_10.strSeverity_1, "");

            iso7637_2_pulse_1_f = new WaveForm( m_mf, treeView1, MainForm.strISO7637_2_StandardName,
                                  MainForm.strIOS7637_2_Pulse1Name, MainForm.strTestSuffix, false, Const.ISO7637_2.Pulse_2B.str24V, "");
            iso7637_2_pulse_2b_f = new WaveForm(m_mf, treeView1, MainForm.strISO7637_2_StandardName,
                                  MainForm.strIOS7637_2_Pulse2BName, MainForm.strTestSuffix, false, Const.ISO7637_2.Pulse_2B.str24V, "");
            iso7637_2_pulse_4_f = new WaveForm(m_mf, treeView1, MainForm.strISO7637_2_StandardName,
                                  MainForm.strIOS7637_2_Pulse4Name, MainForm.strTestSuffix, false, "", "");

            gmw3172_swl_f = new WaveForm(m_mf, treeView1, MainForm.strGMW3172_StandardName,
                                  MainForm.strSwitchedBatteryLineName, MainForm.strTestSuffix, false, "", "");
            gmw3172_bvd_f = new WaveForm(m_mf, treeView1, MainForm.strGMW3172_StandardName,
                                  MainForm.strBatteryVoltageDropName, MainForm.strTestSuffix, false, "", "");
            gmw3172_dtv_f = new WaveForm(m_mf, treeView1, MainForm.strGMW3172_StandardName,
                                  MainForm.strDiscreteThresholdVoltageName, MainForm.strTestSuffix, false, "", "");
            gmw3172_cw_f = new WaveForm(m_mf, treeView1, MainForm.strGMW3172_StandardName,
                                  MainForm.strCrankWaveFormsName, MainForm.strTestSuffix, false, "", "");

            pulse7C_f = new WaveForm(m_mf, treeView1, MainForm.strChangAnMobile_StandardName,
                                  MainForm.strChangAnPulse7CName, MainForm.strTestSuffix, false, "", "");
            pulse7D_f = new WaveForm(m_mf, treeView1, MainForm.strChangAnMobile_StandardName,
                                  MainForm.strChangAnPulse7DName, MainForm.strTestSuffix, false, "", "");

            hd_prf_f = new WaveForm(m_mf, treeView1, MainForm.strHyundaiMoto_StandardName,
                                  MainForm.strPowerResponseFeatureName, MainForm.strTestSuffix, false, "", "");

            catl_sv_f = new WaveForm(m_mf, treeView1, MainForm.strCATL_StandardName,
                                  MainForm.strCATLSquareVoltageName, MainForm.strTestSuffix, false, "", "");
            catl_7637_4_f = new WaveForm(m_mf, treeView1, MainForm.strCATL_StandardName,
                                  MainForm.strCATL_7637_4Name, MainForm.strTestSuffix, false, "", "");
            catl_Ripple_f = new WaveForm(m_mf, treeView1, MainForm.strCATL_StandardName,
                                  MainForm.strCATLRippleName, MainForm.strTestSuffix, false, "", "");
                
            renault_eq_ic_04 = new WaveForm(m_mf, treeView1, MainForm.strRENAULT_StandardName,
                                  MainForm.strRENAULT_EQ_IC_04_Name, MainForm.strTestSuffix, false, "", "");
            renault_heq_ic_07 = new WaveForm(m_mf, treeView1, MainForm.strRENAULT_StandardName,
                                  MainForm.strRENAULT_HEQ_IC_07_Name, MainForm.strTestSuffix, false, "", "");

            vinFastPulseHV1 = new WaveForm(m_mf, treeView1, MainForm.strVinFast_StandardName,
                                  MainForm.strVinFastPulseHV1Name, MainForm.strTestSuffix, false, "", "");

            changChengHVRipple = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strChangChengHVRippleName, MainForm.strTestSuffix, false, "", "");
            changChengShortTimeInterruption = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strChangchengShortTimeInterruptionName, MainForm.strTestSuffix, false, "", "");

            ccOverVoltage = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCOverVoltageName, MainForm.strTestSuffix, false, "", "");
            ccSuperImposedAV = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCSuperImposedAVName, MainForm.strTestSuffix, false, "", "");
            ccSlowIncreaseDecrease = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCSlowIncreaseDecreaseName, MainForm.strTestSuffix, false, "", "");
            ccMomentaryInterrupt = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCMomentaryInterruptName, MainForm.strTestSuffix, false, "", "");
            ccShortTimeInterrupt_E10 = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCShortTimeInterruppt_E10Name, MainForm.strTestSuffix, false, "", "");
            ccVoltageDropReset = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCVoltageDropResetName, MainForm.strTestSuffix, false, "", "");
            ccStartProfile = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCStartProfileName, MainForm.strTestSuffix, false, "", "");
            ccLoadDump = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCLoadDumpName, MainForm.strTestSuffix, false, "", "");
            ccReverseVoltage = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCReverseVoltageName, MainForm.strTestSuffix, false, "", "");
            ccGroundSupplyDeviation = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                                  MainForm.strCCGroundSupplyDeviationName, MainForm.strTestSuffix, false, "", "");
            ccOpenTest = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                      MainForm.strCCOpenTestName, MainForm.strTestSuffix, false, "", "");
            ccShortProtect = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                      MainForm.strCCShortProtectName, MainForm.strTestSuffix, false, "", "");
            ccOverCurrent = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                      MainForm.strCCOverCurrentName, MainForm.strTestSuffix, false, "", "");
            ccFastCCC = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                      MainForm.strCCFastCCCName, MainForm.strTestSuffix, false, "", "");
            ccSlowICC = new WaveForm(m_mf, treeView1, MainForm.strChangCheng_StandardName,
                      MainForm.strCCSlowICCName, MainForm.strTestSuffix, false, "", "");

            obd_kl30_kl87 = new WaveForm(m_mf, treeView1, MainForm.strOBD_StandardName,
                                  MainForm.strOBD_KL30_KL87_Name, MainForm.strTestSuffix, false, "", "");
            obd_endurance = new WaveForm(m_mf, treeView1, MainForm.strOBD_StandardName,
                                  MainForm.strOBD_Endurance_Name, MainForm.strTestSuffix, false, "", "");

            cs00054_SLSC_f = new WaveForm(m_mf, treeView1, MainForm.strCS00054_StandardName,
                                  MainForm.strCS00054_SignalLineShortCircuit_Name, MainForm.strTestSuffix, false, "", "");

            tdt = new TestDeviceTmpl(m_mf, treeView1);
            sit = new SampleInfoTmpl(m_mf, treeView1);
            rpt = new ReportCI220Tmpl(m_mf, treeView1);
            ccrpt = new ChangChengReportTmpl(m_mf, treeView1);
            cc_dc = new DCTestTmpl(m_mf, treeView1);
            ov = new OverVoltageTmpl(m_mf, treeView1);
            siac = new SuperImposedACTmpl(m_mf, treeView1);
            sdit = new SlowDecreaseIncreaseTmpl(m_mf, treeView1);
            mdt = new MomentaryDropTmpl(m_mf, treeView1);
            dr = new DropResetTmpl(m_mf, treeView1);
            spt = new StartProfileTmpl(m_mf, treeView1);
            ccld = new CCLoadDumpTmpl( m_mf, treeView1 );
            rvt = new ReverseVoltageTmpl(m_mf, treeView1);
            dt = new DeviationTmpl(m_mf, treeView1);
            ott = new OpenTestTmpl(m_mf, treeView1);
            
            UserTestRefresh();

            cwft = new CustomWaveFormTest(m_mf, treeView1);
            CustomWaveFormTestRefresh();

            TestDeviceListRefresh();
            TestReportRefresh();
            SampleInfoRefresh();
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
            if (tn.Tag.ToString() == "leaf_1" || tn.Tag.ToString() == "subroot_1" || tn.Tag.ToString() == "root_1")
            {
                e.CancelEdit = true;
                return;
            }

            if ((label == null) || (label == ""))
            {
                e.CancelEdit = true;
                if( bNewFolder )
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

                if ((tn.Tag.ToString() == "root") || (tn.Tag.ToString() == "subroot") )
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

            while (tnFolder != null )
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

            // 1.目标节点不是空, 2.目标节点不是被拖拽接点的子节点, 3.目标节点不是被拖拽节点本身
            // 4.目标节点是文件夹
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

        private void treeView1_MouseUp(object sender, MouseEventArgs e)
        {
            TreeView treev = sender as TreeView;
            Point point = treev.PointToClient(Cursor.Position);
            TreeViewHitTestInfo info = treev.HitTest(point.X, point.Y);
            TreeNode node = info.Node;

            if (node != null && MouseButtons.Right == e.Button)
            {
                treev.SelectedNode = node;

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
                }
                else if( node.Tag.ToString() == "subroot")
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
                }

                if (node.Level == 0)         
                    refreshToolStripMenuItem.Enabled = true;
                else
                    refreshToolStripMenuItem.Enabled = false;

                if( (node.Level > 0) && (Ancestor(node) == "SavedTest"))
                {
                    if (node.Tag == "leaf")
                    {
                        newToolStripMenuItem.Enabled = false;
                        editToolStripMenuItem.Enabled = true;
                        removeToolStripMenuItem.Enabled = true;
                        folderToolStripMenuItem.Enabled = false;
                        renameToolStripMenuItem.Enabled = false;
                        copyToolStripMenuItem.Enabled = false;
                        pasteToolStripMenuItem.Enabled = false;
                    }
                    else if (node.Tag == "folder")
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

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode tn = e.Node;

            if (tn == null)
                return;

            if (tn.Tag.ToString() != "leaf" && tn.Tag.ToString() != "leaf_1")
                return;

            if (tn.Tag.ToString() == "leaf_1")
            {
                EditStandardTest(tn);
                return;
            }

            TreeNode tnAncestor = GetAncestor(tn);
            switch (tnAncestor.Name)
            {
                case MainForm.strAmplifierName:
                    Amplifier.Edit(tn);
                    break;
                case MainForm.strSignalGeneratorName:
                    SignalGenerator.Edit(tn);
                    break;
                case MainForm.strOcsilloscopeName:
                    Oscilloscope.Edit(tn);
                    break;

                case MainForm.strSuperImposedAVName:
                    sav_f.Edit(tn);
                    sav_f.sav.DrawWave();
                    break;
                case MainForm.strMomentoryDropName:
                    md_f.Edit(tn);
                    md_f.md.DrawWave();
                    break;
                case MainForm.strVoltageDropName:
                    vd_f.Edit(tn);
                    vd_f.vd.DrawWave();
                    break;
                case MainForm.strStartingProfileName:
                    sp_f.Edit(tn);
                    sp_f.sp.DrawWave();
                    break;
                case MainForm.strLoadDumpName:
                    ld_f.Edit(tn);
                    ld_f.ld.DrawWave();
                    break;

                case MainForm.strCI210Name:
                    ci210_f.Edit(tn);
                    ci210_f.fmc_ci210.DrawWave();
                    break;
                case MainForm.strCI220_Mode1_Name:
                    ci220_Mode1_f.Edit(tn);
                    ci220_Mode1_f.fmc_ci220_Mode1.DrawWave();
                    break;
                case MainForm.strCI220_Mode2_Name:
                    ci220_Mode2_f.Edit(tn);
                    ci220_Mode2_f.fmc_ci220_Mode2.DrawWave();
                    break;
                case MainForm.strCI220_Mode3_Name:
                    ci220_Mode3_f.Edit(tn);
                    ci220_Mode3_f.fmc_ci220_Mode3.DrawWave();
                    break;
                case MainForm.strCI230Name:
                    ci230_f.Edit(tn);
                    break;
                case MainForm.strCI231Name:
                    ci231_f.Edit(tn);
                    ci231_f.fmc_ci231.DrawWave();
                    break;
                case MainForm.strCI250Name:
                    ci250_f.Edit(tn);
                    ci250_f.fmc_ci250.DrawWave();
                    break;
                case MainForm.strCI260Name:
                    ci260_f.Edit(tn);
                    ci260_f.fmc_ci260.DrawWave();
                    break;
                case MainForm.strCI260_V3_Name:
                    ci260_V3_f.Edit(tn);
                    ci260_V3_f.fmc_ci260_v3.DrawWave();
                    break;
                case MainForm.strRI130_Mode2_Name:
                    ri130_Mode2_f.Edit(tn);
                    ri130_Mode2_f.fmc_ri130_Mode2.DrawWave();
                    break;
                case MainForm.strRI130_Mode3_Name:
                    ri130_Mode3_f.Edit(tn);
                    ri130_Mode3_f.fmc_ri130_Mode3.DrawWave();
                    break;
                case MainForm.strRE321Name:
                    re321_f.Edit(tn);
                    re321_f.DrawWave();
                    break;
                case MainForm.strTTG_A12CName:
                    ttg_a12c_f.Edit(tn);
                    ttg_a12c_f.DrawWave();
                    break;
                case MainForm.strPFS3001_Name:
                    pfs3001_f.Edit(tn);
                    pfs3001_f.DrawWave();
                    break;
                case MainForm.strAWG_CI230_Name:
                    awgCI230_f.Edit(tn);
                    awgCI230_f.DrawWave();
                    break;
                case MainForm.strSIG_CI250_Name:
                    sigCI250_f.Edit(tn);
                    sigCI250_f.DrawWave();
                    break;

                case MainForm.strVW_EHV_9_Name:
                    vw_ehv_9_f.Edit(tn);
                    vw_ehv_9_f.vw_ehv9.DrawWave();
                    break;
                case MainForm.strVW_EHV_10_Name:
                    vw_ehv_10_f.Edit(tn);
                    vw_ehv_10_f.vw_ehv10_Rapid.DrawWave();
                    break;

                case MainForm.strIOS7637_2_Pulse1Name:
                    iso7637_2_pulse_1_f.Edit(tn);
                    iso7637_2_pulse_1_f.iso7637_2_pulse1.DrawWave();
                    break;
                case MainForm.strIOS7637_2_Pulse2BName:
                    iso7637_2_pulse_2b_f.Edit(tn);
                    iso7637_2_pulse_2b_f.iso7637_2_pulse2b.DrawWave();
                    break;
                case MainForm.strIOS7637_2_Pulse4Name:
                    iso7637_2_pulse_4_f.Edit(tn);
                    iso7637_2_pulse_4_f.iso7637_2_pulse4.DrawWave();
                    break;

                case MainForm.strSwitchedBatteryLineName:
                    gmw3172_swl_f.Edit(tn);
                    gmw3172_swl_f.gmw3172_batteryline.DrawWave();
                    break;
                case MainForm.strBatteryVoltageDropName:
                    gmw3172_bvd_f.Edit(tn);
                    gmw3172_bvd_f.gmw3172_batteryVlotageDropout.DrawWave();
                    break;
                case MainForm.strDiscreteThresholdVoltageName:
                    gmw3172_dtv_f.Edit(tn);
                    gmw3172_dtv_f.gmw3172_discreteThresholdVoltage.DrawWave();
                    break;
                case MainForm.strCrankWaveFormsName:
                    gmw3172_cw_f.Edit(tn);
                    gmw3172_cw_f.gmw3172_crankWaveforms.DrawWave();
                    break;

                case MainForm.strChangAnPulse7CName:
                    pulse7C_f.Edit(tn);
                    pulse7C_f.changAnPulse7C.DrawWave();
                    break;
                case MainForm.strChangAnPulse7DName:
                    pulse7D_f.Edit(tn);
                    pulse7D_f.changAnPulse7D.DrawWave();
                    break;

                case MainForm.strPowerResponseFeatureName:
                    hd_prf_f.Edit(tn);
                    hd_prf_f.hyundai_PowerResponse.DrawWave();
                    break;

                case MainForm.strCATLSquareVoltageName:
                    catl_sv_f.Edit(tn);
                    catl_sv_f.catl_square_voltage.DrawWave();
                    break;
                case MainForm.strCATL_7637_4Name:
                    catl_7637_4_f.Edit(tn);
                    catl_7637_4_f.DrawWave();
                    break;
                case MainForm.strCATLRippleName:
                    catl_Ripple_f.Edit(tn);
                    catl_Ripple_f.DrawWave();
                    break;

                case MainForm.strRENAULT_EQ_IC_04_Name:
                    renault_eq_ic_04.Edit(tn);
                    renault_eq_ic_04.DrawWave();
                    break;
                case MainForm.strRENAULT_HEQ_IC_07_Name:
                    renault_heq_ic_07.Edit(tn);
                    renault_heq_ic_07.DrawWave();
                    break;

                case MainForm.strVinFastPulseHV1Name:
                    vinFastPulseHV1.Edit(tn);
                    vinFastPulseHV1.DrawWave();
                    break;

                case MainForm.strChangChengHVRippleName:
                    changChengHVRipple.Edit(tn);
                    changChengHVRipple.DrawWave();
                    break;
                case MainForm.strChangchengShortTimeInterruptionName:
                    changChengShortTimeInterruption.Edit(tn);
                    changChengShortTimeInterruption.DrawWave();
                    break;
                case MainForm.strCCOverVoltageName:
                    ccOverVoltage.Edit(tn);
                    ccOverVoltage.DrawWave();
                    break;
                case MainForm.strCCSuperImposedAVName:
                    ccSuperImposedAV.Edit(tn);
                    ccSuperImposedAV.DrawWave();
                    break;
                case MainForm.strCCSlowIncreaseDecreaseName:
                    ccSlowIncreaseDecrease.Edit(tn);
                    ccSlowIncreaseDecrease.DrawWave();
                    break;
                case MainForm.strCCMomentaryInterruptName:
                    ccMomentaryInterrupt.Edit(tn);
                    ccMomentaryInterrupt.DrawWave();
                    break;
                case MainForm.strCCShortTimeInterruppt_E10Name:
                    ccShortTimeInterrupt_E10.Edit(tn);
                    ccShortTimeInterrupt_E10.DrawWave();
                    break;
                case MainForm.strCCVoltageDropResetName:
                    ccVoltageDropReset.Edit(tn);
                    ccVoltageDropReset.DrawWave();
                    break;
                case MainForm.strCCStartProfileName:
                    ccStartProfile.Edit(tn);
                    ccStartProfile.DrawWave();
                    break;
                case MainForm.strCCLoadDumpName:
                    ccLoadDump.Edit(tn);
                    ccLoadDump.DrawWave();
                    break;
                case MainForm.strCCReverseVoltageName:
                    ccReverseVoltage.Edit(tn);
                    ccReverseVoltage.DrawWave();
                    break;
                case MainForm.strCCGroundSupplyDeviationName:
                    ccGroundSupplyDeviation.Edit(tn);
                    ccGroundSupplyDeviation.DrawWave();
                    break;
                case MainForm.strCCOpenTestName:
                    ccOpenTest.Edit(tn);
                    ccOpenTest.DrawWave();
                    break;
                case MainForm.strCCShortProtectName:
                    ccShortProtect.Edit(tn);
                    ccShortProtect.DrawWave();
                    break;
                case MainForm.strCCOverCurrentName:
                    ccOverCurrent.Edit(tn);
                    ccOverCurrent.DrawWave();
                    break;
                case MainForm.strCCFastCCCName:
                    ccFastCCC.Edit(tn);
                    ccFastCCC.DrawWave();
                    break;
                case MainForm.strCCSlowICCName:
                    ccSlowICC.Edit(tn);
                    ccSlowICC.DrawWave();
                    break;

                case MainForm.strOBD_KL30_KL87_Name:
                    obd_kl30_kl87.Edit(tn);
                    obd_kl30_kl87.DrawWave();
                    break;
                case MainForm.strOBD_Endurance_Name:
                    obd_endurance.Edit(tn);
                    obd_endurance.DrawWave();
                    break;

                case MainForm.strCS00054_SignalLineShortCircuit_Name:
                    cs00054_SLSC_f.Edit(tn);
                    cs00054_SLSC_f.DrawWave();
                    break;

                case MainForm.strCustomWaveFormTestName:
                    cwft.Edit(tn);
                    break;

                case MainForm.strTestDeviceListName:
                    tdt.Edit(tn);
                    break;

                case MainForm.strFMC1278ReportName:
                    rpt.Edit(tn);
                    break;
                case MainForm.strCCReportName:
                    ccrpt.Edit(tn);
                    break;
                case MainForm.strCC_DCTestName:
                    cc_dc.Edit(tn);
                    break;
                case MainForm.strCC_OverVoltageName:
                    ov.Edit(tn);
                    break;
                case MainForm.strCC_SuperImposedACName:
                    siac.Edit(tn);
                    break;
                case MainForm.strCC_SlowDecreaseIncreaseName:
                    sdit.Edit(tn);
                    break;
                case MainForm.strCC_MomentaryDropName:
                    mdt.Edit(tn);
                    break;
                case MainForm.strCC_DropResetName:
                    dr.Edit(tn);
                    break;
                case MainForm.strCC_StartProfileName:
                    spt.Edit(tn);
                    break;
                case MainForm.strCC_LoadDumpName:
                    ccld.Edit(tn);
                    break;
                case MainForm.strCC_ReverseVoltageName:
                    rvt.Edit(tn);
                    break;
                case MainForm.strCC_DeviationName:
                    dt.Edit(tn);
                    break;
                case MainForm.strCC_OpenTestName:
                    ott.Edit(tn);
                    break;


                case MainForm.strSampleInfoName:
                    sit.Edit(tn);
                    break;

                default:
                    break;
            }
        }

        TreeNode GetAncestor(TreeNode tn)
        {
            TreeNode parent = tn;

            while ((parent.Tag.ToString() != "subroot")  && (parent.Tag.ToString() != "subroot_1")
                 && parent.Tag.ToString() != "root_1")
            {
                parent = parent.Parent;
                if (parent == null)
                    break;
            }

            return parent;
        }

        TreeNode CopyNode = null;
        private bool CheckCopy(TreeNode folderNode)
        {
            if ((CopyNode == null) || (folderNode == null) )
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
            TreeNode tnAncestor = GetAncestor( tn );

            return  MainForm.GetSuffix(tnAncestor.Name);
        }

        private void contextMenuStrip_Click(object sender, EventArgs e)
        {
            TreeNode NodeID = treeView1.SelectedNode;
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            TreeNode tnAncestor = GetAncestor( NodeID );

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
                    switch (tnAncestor.Name)
                    {
                        case MainForm.strAmplifierName:
                            Amplifier.New(NodeID);
                            break;
                        case MainForm.strSignalGeneratorName:
                            SignalGenerator.New(NodeID);
                            break;
                        case MainForm.strOcsilloscopeName:
                            Oscilloscope.New(NodeID);
                            break;
                            
                        case MainForm.strSuperImposedAVName:
                            sav_f.New(NodeID);
                            sav_f.sav.DrawWave();
                            break;
                        case MainForm.strMomentoryDropName:
                            md_f.New(NodeID);
                            md_f.md.DrawWave();
                            break;
                        case MainForm.strVoltageDropName:
                            vd_f.New(NodeID);
                            vd_f.vd.DrawWave();
                            break;
                        case MainForm.strStartingProfileName:
                            sp_f.New(NodeID);
                            sp_f.sp.DrawWave();
                            break;
                        case MainForm.strLoadDumpName:
                            ld_f.New( NodeID);
                            ld_f.ld.DrawWave();
                            break;

                        case MainForm.strCI210Name:
                            ci210_f.New(NodeID);
                            ci210_f.fmc_ci210.DrawWave();
                            break;
                        case MainForm.strCI220_Mode1_Name:
                            ci220_Mode1_f.New(NodeID);
                            ci220_Mode1_f.fmc_ci220_Mode1.DrawWave();
                            break;
                        case MainForm.strCI220_Mode2_Name:
                            ci220_Mode2_f.New(NodeID);
                            ci220_Mode2_f.fmc_ci220_Mode2.DrawWave();
                            break;
                        case MainForm.strCI220_Mode3_Name:
                            ci220_Mode3_f.New(NodeID);
                            ci220_Mode3_f.fmc_ci220_Mode3.DrawWave();
                            break;
                        case MainForm.strCI230Name:
                            ci230_f.New(NodeID);
                            ci230_f.fmc_ci230.DrawWave();
                            break;
                        case MainForm.strCI231Name:
                            ci231_f.New(NodeID);
                            ci231_f.fmc_ci231.DrawWave();
                            break;
                        case MainForm.strCI250Name:
                            CI250ParmsSelect ci250dialog1 = new CI250ParmsSelect();
                            if (ci250dialog1.ShowDialog() == DialogResult.OK)
                            {
                                ci250_f.New(NodeID);
                                ci250_f.SetCI250TestLevel( ci250dialog1.GetTestItem());
                                ci250_f.fmc_ci250.DrawWave();
                            }
                            break;
                        case MainForm.strCI260Name:
                            CI260ParmsSelect ci260dialog1 = new CI260ParmsSelect();
                            if (ci260dialog1.ShowDialog() == DialogResult.OK)
                            {
                                ci260_f.New(NodeID);
                                ci260_f.SetCI260TestLevel(ci260dialog1.GetTestItem());
                                ci260_f.fmc_ci260.DrawWave();
                            }
                            break;
                        case MainForm.strCI260_V3_Name:
                            ci260_V3_f.New(NodeID);
                            ci260_V3_f.DrawWave();
                            break;
                        case MainForm.strRI130_Mode2_Name:
                            ri130_Mode2_f.New(NodeID);
                            ri130_Mode2_f.fmc_ri130_Mode2.DrawWave();
                            break;
                        case MainForm.strRI130_Mode3_Name:
                            ri130_Mode3_f.New(NodeID);
                            ri130_Mode3_f.fmc_ri130_Mode3.DrawWave();
                            break;
                        case MainForm.strRE321Name:
                            re321_f.New(NodeID);
                            re321_f.DrawWave();
                            break;
                        case MainForm.strTTG_A12CName:
                            ttg_a12c_f.New(NodeID);
                            ttg_a12c_f.DrawWave();
                            break;
                        case MainForm.strPFS3001_Name:
                            pfs3001_f.New(NodeID);
                            pfs3001_f.DrawWave();
                            break;
                        case MainForm.strAWG_CI230_Name:
                            awgCI230_f.New(NodeID);
                            awgCI230_f.DrawWave();
                            break;
                        case MainForm.strSIG_CI250_Name:
                            sigCI250_f.New(NodeID);
                            sigCI250_f.DrawWave();
                            break;

                        case MainForm.strVW_EHV_9_Name:
                            vw_ehv_9_f.New(NodeID);
                            vw_ehv_9_f.vw_ehv9.DrawWave();
                            break;
                        case MainForm.strVW_EHV_10_Name:
                            vw_ehv_10_f.New(NodeID);
                            vw_ehv_10_f.vw_ehv10_Rapid.DrawWave();
                            break;

                        case MainForm.strIOS7637_2_Pulse1Name:
                            iso7637_2_pulse_1_f.New(NodeID);
                            iso7637_2_pulse_1_f.iso7637_2_pulse1.DrawWave();
                            break;
                        case MainForm.strIOS7637_2_Pulse2BName:
                            iso7637_2_pulse_2b_f.New(NodeID);
                            iso7637_2_pulse_2b_f.iso7637_2_pulse2b.DrawWave();
                            break;
                        case MainForm.strIOS7637_2_Pulse4Name:
                            iso7637_2_pulse_4_f.New(NodeID);
                            iso7637_2_pulse_4_f.iso7637_2_pulse4.DrawWave();
                            break;

                        case MainForm.strSwitchedBatteryLineName:
                            gmw3172_swl_f.New(NodeID);
                            gmw3172_swl_f.gmw3172_batteryline.DrawWave();
                            break;
                        case MainForm.strBatteryVoltageDropName:
                            gmw3172_bvd_f.New(NodeID);
                            gmw3172_bvd_f.gmw3172_batteryVlotageDropout.DrawWave();
                            break;
                        case MainForm.strDiscreteThresholdVoltageName:
                            gmw3172_dtv_f.New(NodeID);
                            gmw3172_dtv_f.gmw3172_discreteThresholdVoltage.DrawWave();
                            break;
                        case MainForm.strCrankWaveFormsName:
                            gmw3172_cw_f.New(NodeID);
                            gmw3172_cw_f.gmw3172_crankWaveforms.DrawWave();
                            break;

                        case MainForm.strChangAnPulse7CName:
                            pulse7C_f.New(NodeID);
                            pulse7C_f.changAnPulse7C.DrawWave();
                            break;
                        case MainForm.strChangAnPulse7DName:
                            pulse7D_f.New(NodeID);
                            pulse7D_f.changAnPulse7D.DrawWave();
                            break;

                        case MainForm.strPowerResponseFeatureName:
                            hd_prf_f.New(NodeID);
                            hd_prf_f.hyundai_PowerResponse.DrawWave();
                            break;

                        case MainForm.strCATLSquareVoltageName:
                            catl_sv_f.New(NodeID);
                            catl_sv_f.catl_square_voltage.DrawWave();
                            break;
                        case MainForm.strCATL_7637_4Name:
                            catl_7637_4_f.New(NodeID);
                            catl_7637_4_f.DrawWave();
                            break;
                        case MainForm.strCATLRippleName:
                            catl_Ripple_f.New(NodeID);
                            catl_Ripple_f.DrawWave();
                            break;

                        case MainForm.strRENAULT_EQ_IC_04_Name:
                            renault_eq_ic_04.New(NodeID);
                            renault_eq_ic_04.DrawWave();
                            break;

                        case MainForm.strRENAULT_HEQ_IC_07_Name:
                            renault_heq_ic_07.New(NodeID);
                            renault_heq_ic_07.DrawWave();
                            break;

                        case MainForm.strVinFastPulseHV1Name:
                            vinFastPulseHV1.New(NodeID);
                            vinFastPulseHV1.DrawWave();
                            break;

                        case MainForm.strChangChengHVRippleName:
                            changChengHVRipple.New(NodeID);
                            changChengHVRipple.DrawWave();
                            break;
                        case MainForm.strChangchengShortTimeInterruptionName:
                            changChengShortTimeInterruption.New(NodeID);
                            changChengShortTimeInterruption.DrawWave();
                            break;
                        case MainForm.strCCOverVoltageName:
                            ccOverVoltage.New(NodeID);
                            ccOverVoltage.DrawWave();
                            break;
                        case MainForm.strCCSuperImposedAVName:
                            ccSuperImposedAV.New(NodeID);
                            ccSuperImposedAV.DrawWave();
                            break;
                        case MainForm.strCCSlowIncreaseDecreaseName:
                            ccSlowIncreaseDecrease.New(NodeID);
                            ccSlowIncreaseDecrease.DrawWave();
                            break;
                        case MainForm.strCCMomentaryInterruptName:
                            ccMomentaryInterrupt.New(NodeID);
                            ccMomentaryInterrupt.DrawWave();
                            break;
                        case MainForm.strCCShortTimeInterruppt_E10Name:
                            ccShortTimeInterrupt_E10.New(NodeID);
                            ccShortTimeInterrupt_E10.DrawWave();
                            break;
                        case MainForm.strCCVoltageDropResetName:
                            ccVoltageDropReset.New(NodeID);
                            ccVoltageDropReset.DrawWave();
                            break;
                        case MainForm.strCCStartProfileName:
                            ccStartProfile.New(NodeID);
                            ccStartProfile.DrawWave();
                            break;
                        case MainForm.strCCLoadDumpName:
                            ccLoadDump.New(NodeID);
                            ccLoadDump.DrawWave();
                            break;
                        case MainForm.strCCReverseVoltageName:
                            ccReverseVoltage.New(NodeID);
                            ccReverseVoltage.DrawWave();
                            break;
                        case MainForm.strCCGroundSupplyDeviationName:
                            ccGroundSupplyDeviation.New(NodeID);
                            ccGroundSupplyDeviation.DrawWave();
                            break;
                        case MainForm.strCCOpenTestName:
                            ccOpenTest.New(NodeID);
                            ccOpenTest.DrawWave();
                            break;
                        case MainForm.strCCShortProtectName:
                            ccShortProtect.New(NodeID);
                            ccShortProtect.DrawWave();
                            break;
                        case MainForm.strCCOverCurrentName:
                            ccOverCurrent.New(NodeID);
                            ccOverCurrent.DrawWave();
                            break;
                        case MainForm.strCCFastCCCName:
                            ccFastCCC.New(NodeID);
                            ccFastCCC.DrawWave();
                            break;
                        case MainForm.strCCSlowICCName:
                            ccSlowICC.New(NodeID);
                            ccSlowICC.DrawWave();
                            break;

                        case MainForm.strOBD_KL30_KL87_Name:
                            obd_kl30_kl87.New(NodeID);
                            obd_kl30_kl87.DrawWave();
                            break;
                        case MainForm.strOBD_Endurance_Name:
                            obd_endurance.New(NodeID);
                            obd_endurance.DrawWave();
                            break;

                        case MainForm.strCS00054_SignalLineShortCircuit_Name:
                            cs00054_SLSC_f.New(NodeID);
                            cs00054_SLSC_f.DrawWave();
                            break;

                        case MainForm.strCustomWaveFormTestName:
                            cwft.New(NodeID);
                            break;

                        case MainForm.strTestDeviceListName:
                            tdt.New(NodeID);
                            break;
                        case MainForm.strFMC1278ReportName:
                            rpt.New(NodeID);
                            break;
                        case MainForm.strCCReportName:
                            ccrpt.New(NodeID);
                            break;
                        case MainForm.strCC_DCTestName:
                            cc_dc.New(NodeID);
                            break;
                        case MainForm.strCC_OverVoltageName:
                            ov.New(NodeID);
                            break;
                        case MainForm.strCC_SuperImposedACName:
                            siac.New(NodeID);
                            break;
                        case MainForm.strCC_SlowDecreaseIncreaseName:
                            sdit.New(NodeID);
                            break;
                        case MainForm.strCC_MomentaryDropName:
                            mdt.New(NodeID);
                            break;
                        case MainForm.strCC_DropResetName:
                            dr.New(NodeID);
                            break;
                        case MainForm.strCC_StartProfileName:
                            spt.New(NodeID);
                            break;
                        case MainForm.strCC_LoadDumpName:
                            ccld.New(NodeID);
                            break;
                        case MainForm.strCC_ReverseVoltageName:
                            rvt.New(NodeID);
                            break;
                        case MainForm.strCC_DeviationName:
                            dt.New(NodeID);
                            break;
                        case MainForm.strCC_OpenTestName:
                            ott.New(NodeID);
                            break;

                        case MainForm.strSampleInfoName:
                            sit.New(NodeID);
                            break;

                        default:
                            break;
                    }
                }
                else if (str.StartsWith("Edit") || str.StartsWith("打开"))
                {
                    if (NodeID.Tag.ToString() == "leaf_1")
                    {
                        EditStandardTest(NodeID);
                    }
                    else
                    {
                        switch (tnAncestor.Name)
                        {
                            case MainForm.strAmplifierName:
                                Amplifier.Edit(NodeID);
                                break;
                            case MainForm.strSignalGeneratorName:
                                SignalGenerator.Edit(NodeID);
                                break;
                            case MainForm.strOcsilloscopeName:
                                Oscilloscope.Edit(NodeID);
                                break;

                            case MainForm.strSuperImposedAVName:
                                sav_f.Edit(NodeID);
                                sav_f.sav.DrawWave();
                                break;
                            case MainForm.strMomentoryDropName:
                                md_f.Edit(NodeID);
                                md_f.md.DrawWave();
                                break;
                            case MainForm.strVoltageDropName:
                                vd_f.Edit(NodeID);
                                vd_f.vd.DrawWave();
                                break;
                            case MainForm.strStartingProfileName:
                                sp_f.Edit(NodeID);
                                sp_f.sp.DrawWave();
                                break;
                            case MainForm.strLoadDumpName:
                                ld_f.Edit(NodeID);
                                ld_f.ld.DrawWave();
                                break;

                            case MainForm.strCI210Name:
                                ci210_f.Edit(NodeID);
                                ci210_f.fmc_ci210.DrawWave();
                                break;
                            case MainForm.strCI220_Mode1_Name:
                                ci220_Mode1_f.Edit(NodeID);
                                ci220_Mode1_f.fmc_ci220_Mode1.DrawWave();
                                break;
                            case MainForm.strCI220_Mode2_Name:
                                ci220_Mode2_f.Edit(NodeID);
                                ci220_Mode2_f.fmc_ci220_Mode2.DrawWave();
                                break;
                            case MainForm.strCI220_Mode3_Name:
                                ci220_Mode3_f.Edit(NodeID);
                                ci220_Mode3_f.fmc_ci220_Mode3.DrawWave();
                                break;
                            case MainForm.strCI230Name:
                                ci230_f.Edit(NodeID);
                                ci230_f.fmc_ci230.DrawWave();
                                break;
                            case MainForm.strCI231Name:
                                ci231_f.Edit(NodeID);
                                ci231_f.fmc_ci231.DrawWave();
                                break;
                            case MainForm.strCI250Name:
                                ci250_f.Edit(NodeID);
                                ci250_f.fmc_ci250.DrawWave();
                                break;
                            case MainForm.strCI260Name:
                                ci260_f.Edit(NodeID);
                                ci260_f.fmc_ci260.DrawWave();
                                break;
                            case MainForm.strCI260_V3_Name:
                                ci260_V3_f.Edit(NodeID);
                                ci260_V3_f.DrawWave();
                                break;
                            case MainForm.strRI130_Mode2_Name:
                                ri130_Mode2_f.Edit(NodeID);
                                ri130_Mode2_f.fmc_ri130_Mode2.DrawWave();
                                break;
                            case MainForm.strRI130_Mode3_Name:
                                ri130_Mode3_f.Edit(NodeID);
                                ri130_Mode3_f.fmc_ri130_Mode3.DrawWave();
                                break;
                            case MainForm.strRE321Name:
                                re321_f.Edit(NodeID);
                                re321_f.DrawWave();
                                break;
                            case MainForm.strTTG_A12CName:
                                ttg_a12c_f.Edit(NodeID);
                                ttg_a12c_f.DrawWave();
                                break;
                            case MainForm.strPFS3001_Name:
                                pfs3001_f.Edit(NodeID);
                                pfs3001_f.DrawWave();
                                break;
                            case MainForm.strAWG_CI230_Name:
                                awgCI230_f.Edit(NodeID);
                                awgCI230_f.DrawWave();
                                break;
                            case MainForm.strSIG_CI250_Name:
                                sigCI250_f.Edit(NodeID);
                                sigCI250_f.DrawWave();
                                break;

                            case MainForm.strVW_EHV_9_Name:
                                vw_ehv_9_f.Edit(NodeID);
                                vw_ehv_9_f.vw_ehv9.DrawWave();
                                break;
                            case MainForm.strVW_EHV_10_Name:
                                vw_ehv_10_f.Edit(NodeID);
                                vw_ehv_10_f.vw_ehv10_Rapid.DrawWave();
                                break;

                            case MainForm.strIOS7637_2_Pulse1Name:
                                iso7637_2_pulse_1_f.Edit(NodeID);
                                iso7637_2_pulse_1_f.iso7637_2_pulse1.DrawWave();
                                break;
                            case MainForm.strIOS7637_2_Pulse2BName:
                                iso7637_2_pulse_2b_f.Edit(NodeID);
                                iso7637_2_pulse_2b_f.iso7637_2_pulse2b.DrawWave();
                                break;
                            case MainForm.strIOS7637_2_Pulse4Name:
                                iso7637_2_pulse_4_f.Edit(NodeID);
                                iso7637_2_pulse_4_f.iso7637_2_pulse4.DrawWave();
                                break;

                            case MainForm.strSwitchedBatteryLineName:
                                gmw3172_swl_f.Edit(NodeID);
                                gmw3172_swl_f.gmw3172_batteryline.DrawWave();
                                break;
                            case MainForm.strBatteryVoltageDropName:
                                gmw3172_bvd_f.Edit(NodeID);
                                gmw3172_bvd_f.gmw3172_batteryVlotageDropout.DrawWave();
                                break;
                            case MainForm.strDiscreteThresholdVoltageName:
                                gmw3172_dtv_f.Edit(NodeID);
                                gmw3172_dtv_f.gmw3172_discreteThresholdVoltage.DrawWave();
                                break;
                            case MainForm.strCrankWaveFormsName:
                                gmw3172_cw_f.Edit(NodeID);
                                gmw3172_cw_f.gmw3172_crankWaveforms.DrawWave();
                                break;

                            case MainForm.strChangAnPulse7CName:
                                pulse7C_f.Edit(NodeID);
                                pulse7C_f.changAnPulse7C.DrawWave();
                                break;
                            case MainForm.strChangAnPulse7DName:
                                pulse7D_f.Edit(NodeID);
                                pulse7D_f.changAnPulse7D.DrawWave();
                                break;

                            case MainForm.strPowerResponseFeatureName:
                                hd_prf_f.Edit(NodeID);
                                hd_prf_f.hyundai_PowerResponse.DrawWave();
                                break;

                            case MainForm.strCATLSquareVoltageName:
                                catl_sv_f.Edit(NodeID);
                                catl_sv_f.catl_square_voltage.DrawWave();
                                break;
                            case MainForm.strCATL_7637_4Name:
                                catl_7637_4_f.Edit(NodeID);
                                catl_7637_4_f.DrawWave();
                                break;
                            case MainForm.strCATLRippleName:
                                catl_Ripple_f.Edit(NodeID);
                                catl_Ripple_f.DrawWave();
                                break;

                            case MainForm.strRENAULT_EQ_IC_04_Name:
                                renault_eq_ic_04.Edit(NodeID);
                                renault_eq_ic_04.DrawWave();
                                break;
                            case MainForm.strRENAULT_HEQ_IC_07_Name:
                                renault_heq_ic_07.Edit(NodeID);
                                renault_heq_ic_07.DrawWave();
                                break;

                            case MainForm.strVinFastPulseHV1Name:
                                vinFastPulseHV1.Edit(NodeID);
                                vinFastPulseHV1.DrawWave();
                                break;
                            case MainForm.strChangChengHVRippleName:
                                changChengHVRipple.Edit(NodeID);
                                changChengHVRipple.DrawWave();
                                break;
                            case MainForm.strCCOverVoltageName:
                                ccOverVoltage.Edit(NodeID);
                                ccOverVoltage.DrawWave();
                                break;
                            case MainForm.strCCSuperImposedAVName:
                                ccSuperImposedAV.Edit(NodeID);
                                ccSuperImposedAV.DrawWave();
                                break;
                            case MainForm.strCCSlowIncreaseDecreaseName:
                                ccSlowIncreaseDecrease.Edit(NodeID);
                                ccSlowIncreaseDecrease.DrawWave();
                                break;
                            case MainForm.strCCShortTimeInterruppt_E10Name:
                                ccShortTimeInterrupt_E10.Edit(NodeID);
                                ccShortTimeInterrupt_E10.DrawWave();
                                break;
                            case MainForm.strCCMomentaryInterruptName:
                                ccMomentaryInterrupt.Edit(NodeID);
                                ccMomentaryInterrupt.DrawWave();
                                break;
                            case MainForm.strCCVoltageDropResetName:
                                ccVoltageDropReset.Edit(NodeID);
                                ccVoltageDropReset.DrawWave();
                                break;
                            case MainForm.strCCStartProfileName:
                                ccStartProfile.Edit(NodeID);
                                ccStartProfile.DrawWave();
                                break;
                            case MainForm.strCCLoadDumpName:
                                ccLoadDump.Edit(NodeID);
                                ccLoadDump.DrawWave();
                                break;
                            case MainForm.strCCReverseVoltageName:
                                ccReverseVoltage.New(NodeID);
                                ccReverseVoltage.DrawWave();
                                break;
                            case MainForm.strCCGroundSupplyDeviationName:
                                ccGroundSupplyDeviation.Edit(NodeID);
                                ccGroundSupplyDeviation.DrawWave();
                                break;
                            case MainForm.strCCOpenTestName:
                                ccOpenTest.Edit(NodeID);
                                ccOpenTest.DrawWave();
                                break;
                            case MainForm.strCCShortProtectName:
                                ccShortProtect.Edit(NodeID);
                                ccShortProtect.DrawWave();
                                break;
                            case MainForm.strCCOverCurrentName:
                                ccOverCurrent.Edit(NodeID);
                                ccOverCurrent.DrawWave();
                                break;
                            case MainForm.strCCFastCCCName:
                                ccFastCCC.Edit(NodeID);
                                ccFastCCC.DrawWave();
                                break;
                            case MainForm.strCCSlowICCName:
                                ccSlowICC.Edit(NodeID);
                                ccSlowICC.DrawWave();
                                break;

                            case MainForm.strOBD_KL30_KL87_Name:
                                obd_kl30_kl87.Edit(NodeID);
                                obd_kl30_kl87.DrawWave();
                                break;
                            case MainForm.strOBD_Endurance_Name:
                                obd_endurance.Edit(NodeID);
                                obd_endurance.DrawWave();
                                break;

                            case MainForm.strCS00054_SignalLineShortCircuit_Name:
                                cs00054_SLSC_f.Edit(NodeID);
                                cs00054_SLSC_f.DrawWave();
                                break;

                            case MainForm.strCustomWaveFormTestName:
                                cwft.Edit(NodeID);
                                break;

                            case MainForm.strTestDeviceListName:
                                tdt.Edit(NodeID);
                                break;
                            case MainForm.strFMC1278ReportName:
                                rpt.Edit(NodeID);
                                break;
                            case MainForm.strCCReportName:
                                ccrpt.Edit(NodeID);
                                break;
                            case MainForm.strCC_DCTestName:
                                cc_dc.Edit(NodeID);
                                break;
                            case MainForm.strCC_OverVoltageName:
                                ov.Edit(NodeID);
                                break;
                            case MainForm.strCC_SuperImposedACName:
                                siac.Edit(NodeID);
                                break;
                            case MainForm.strCC_SlowDecreaseIncreaseName:
                                sdit.Edit(NodeID);
                                break;
                            case MainForm.strCC_MomentaryDropName:
                                mdt.Edit(NodeID);
                                break;
                            case MainForm.strCC_DropResetName:
                                dr.Edit(NodeID);
                                break;
                            case MainForm.strCC_StartProfileName:
                                spt.Edit(NodeID);
                                break;
                            case MainForm.strCC_LoadDumpName:
                                ccld.Edit(NodeID);
                                break;
                            case MainForm.strCC_ReverseVoltageName:
                                rvt.Edit(NodeID);
                                break;
                            case MainForm.strCC_DeviationName:
                                dt.Edit(NodeID);
                                break;
                            case MainForm.strCC_OpenTestName:
                                ott.Edit(NodeID);
                                break;
                            case MainForm.strSampleInfoName:
                                sit.Edit(NodeID);
                                break;

                            default:
                                break;
                        }
                    }
                }
                else if (str.StartsWith("Copy") || str.StartsWith("复制"))
                {
                    CopyNode = NodeID;
                }
                else if (str.StartsWith("Paste") || str.StartsWith("粘贴"))
                {
                    string suffix = GetSuffix(NodeID);
                    CopyFile(NodeID, suffix);
                }
                else if (str.StartsWith("Remove") || str.StartsWith("删除"))
                {
                    string str1 = "Are you sure to remove this item?";
                    string str2 = "Alert";
                    if(MainForm.iLan == 1 )
                    {
                        str1 = "确定要删除该项？";
                        str2 = "提示";
                    }
                    if (MessageBox.Show( str1, str2,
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
                            case MainForm.strUserTestName:
                                UserTestRefresh();
                                break;

                            case "CustomWaveFormTest":
                                CustomWaveFormTestRefresh();
                                break;

                            case MainForm.strTestDeviceListName:
                                TestDeviceListRefresh();
                                break;

                            case MainForm.strFMC1278ReportName:
                                TestReportRefresh();
                                break;

                            case MainForm.strSampleInfoName:
                                SampleInfoRefresh();
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
        }

        public void DeviceRefresh()
        {
            TreeNode tn = treeView1.Nodes[0];

            tn.Nodes[0].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[0], MainForm.strSignalGeneratorDir, MainForm.strSignalGeneratorSuffix, MainForm.GetImageIndex(MainForm.strSignalGeneratorName));
            tn.Nodes[1].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[1], MainForm.strOcsilloscopeDir, MainForm.strOcsilloscopeSuffix, MainForm.GetImageIndex(MainForm.strOcsilloscopeName));
            tn.Nodes[2].Nodes.Clear();
            Utils.BuildNodes(tn.Nodes[2], MainForm.strAmplifierDir, MainForm.strAmplifierSuffix, MainForm.GetImageIndex(MainForm.strAmplifierName));
        }

        public void UserTestRefresh()
        {
            TreeNode tn = treeView1.Nodes[2]; // Uer Test

            TreeNode tn1 = tn.Nodes[0]; // ISO 16750
            TreeNode tn2 = tn1.Nodes[0]; // SuperImposed AC
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strSuperImposedAVDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];  // Momentory Drop
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strMomentoryDropDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[2];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strVoltageDropDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[3];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strStartingProfileDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[4];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strLoadDumpDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[1]; // FMC 1278
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI210Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI220_Mode1_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[2];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI220_Mode2_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[3];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI220_Mode3_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[4];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI230Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[5];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI231Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[6];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI250Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[7];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI260Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[8];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCI260_V3_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[9];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strRI130_Mode2_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[10];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strRI130_Mode3_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[11];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strRE321Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[12];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strTTG_A12CDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[13];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strPFS3001_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[14];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2 ,MainForm.strAWG_CI230_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[15];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strSIG_CI250_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[2];  //VolksWagon
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strVW_EHV_9_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strVW_EHV_10_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[3]; // ISO7637-2
            tn2 = tn.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strIOS7637_2_Pulse1Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strIOS7637_2_Pulse2BDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strIOS7637_2_Pulse4Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[4]; //GMW3172
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strSwitchedBatteryLineDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strBatteryVoltageDropDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[2];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strDiscreteThresholdVoltageDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[3];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCrankWaveFormsDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[5];  //ChangAnMobile
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strChangAnPulse7CDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strChangAnPulse7DDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[6]; // HD
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strPowerResponseFeatureDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[7]; // CATL
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCATLSquareVoltageDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCATL_7637_4Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[2];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCATLRippleDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[8]; // RENAULT
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strRENAULT_EQ_IC_04_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strRENAULT_HEQ_IC_07_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[9]; // VinFast
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strVinFastPulseHV1Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[10]; // ChangCheng
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strChangChengHVRippleDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strChangchengShortTimeInterruptionDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[2].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[2], MainForm.strCCOverVoltageDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[3].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[3], MainForm.strCCSuperImposedAVDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[4].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[4], MainForm.strCCSlowIncreaseDecreaseDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[5].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[5], MainForm.strCCMomentaryInterruptDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1.Nodes[6].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[6], MainForm.strCCShortTimeInterruppt_E10Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1.Nodes[7].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[7], MainForm.strCCVoltageDropResetDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[8].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[8], MainForm.strCCStartProfileDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[9].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[9], MainForm.strCCLoadDumpDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[10].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[10], MainForm.strCCReverseVoltageDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[11].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[11], MainForm.strCCGroundSupplyDeviationDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[12].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[12], MainForm.strCCOpenTestDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[13].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[13], MainForm.strCCShortProtectDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[14].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[14], MainForm.strCCOverCurrentDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[15].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[15], MainForm.strCCFasCCCDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn1.Nodes[16].Nodes.Clear();
            Utils.BuildNodes(tn1.Nodes[16], MainForm.strCCSlowICCDir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[11];  // 超力OBD
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strOBD_KL30_KL87_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
            tn2 = tn1.Nodes[1];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strOBD_Endurance_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));

            tn1 = tn.Nodes[12];   //CS.00054
            tn2 = tn1.Nodes[0];
            tn2.Nodes.Clear();
            Utils.BuildNodes(tn2, MainForm.strCS00054_SignalLineShortCircuit_Dir, MainForm.strTestSuffix, MainForm.GetImageIndex(""));
        }

        public void ElectricalLoadTestRefresh()
        {
        }

        public void CustomWaveFormTestRefresh()
        {
            TreeNode tn = treeView1.Nodes[3];

            tn.Nodes.Clear();
            Utils.BuildNodes(tn, MainForm.strCustomWaveFormTestDir, MainForm.strCustomWaveFormTestSuffix, MainForm.GetImageIndex(MainForm.strCustomWaveFormTestName));
        }

        public void TestDeviceListRefresh()
        {
            TreeNode tn = treeView1.Nodes[4];

            tn.Nodes.Clear();
            Utils.BuildNodes(tn, MainForm.strTestDeviceListDir, MainForm.strTestDeviceListSuffix, MainForm.GetImageIndex(MainForm.strTestDeviceListName));
        }


        public void TestReportRefresh()
        {
            TreeNode tn = treeView1.Nodes[5];

            TreeNode tn1 = tn.Nodes[0]; // FMC1278
            tn1.Nodes.Clear();
            Utils.BuildNodes(tn1, MainForm.strFMC1278ReportDir, MainForm.strFMC1278ReportSuffix, MainForm.GetImageIndex(""));
            
            tn1 = tn.Nodes[1]; // ChangCheng
            tn1.Nodes.Clear();
            Utils.BuildNodes(tn1, MainForm.strCCReportDir, MainForm.strCCReportSuffix, MainForm.GetImageIndex(""));

            TreeNode tn2 = tn.Nodes[2];  //长城报告分项
            tn2.Nodes[0].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[0], MainForm.strCC_DCTestDir, MainForm.strCC_DCTestSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[1].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[1], MainForm.strCC_OverVoltageDir, MainForm.strCC_OverVoltageSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[2].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[2], MainForm.strCC_SuperImposedACDir, MainForm.strCC_SuperImposedACSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[3].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[3], MainForm.strCC_SlowDecreaseIncreaseDir, MainForm.strCC_SlowDecreaseIncreaseSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[4].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[4], MainForm.strCC_MomentaryDropDir, MainForm.strCC_MomentaryDropSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[5].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[5], MainForm.strCC_DropResetDir, MainForm.strCC_DropResetSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[6].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[6], MainForm.strCC_StartProfileDir, MainForm.strCC_StartProfileSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[7].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[7], MainForm.strCC_LoadDumpDir, MainForm.strCC_LoadDumpSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[8].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[8], MainForm.strCC_ReverseVoltageDir, MainForm.strCC_ReverseVoltageSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[9].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[9], MainForm.strCC_DeviationDir, MainForm.strCC_DeviationSuffix, MainForm.GetImageIndex(""));
            tn2.Nodes[10].Nodes.Clear();
            Utils.BuildNodes(tn2.Nodes[10], MainForm.strCC_OpenTestDir, MainForm.strCC_OpenTestSuffix, MainForm.GetImageIndex(""));

        }

        public void SampleInfoRefresh()
        {
            TreeNode tn = treeView1.Nodes[6];

            tn.Nodes.Clear();
            Utils.BuildNodes(tn, MainForm.strSampleInfoDir, MainForm.strSampleInfoSuffix, MainForm.GetImageIndex(MainForm.strSampleInfoName));
        }

        public AmplifierForm GetAmplifierForm()
        {
            return Amplifier;
        }
        public SignalGeneratorForm GetSignalGeneratorForm()
        {
            return SignalGenerator;
        }
        public OcsilloscopeForm GetOscilloscopeForm()
        {
            return Oscilloscope;
        }
        public WaveForm GetSAV_Form()
        {
            return sav_f;
        }
        public SampleInfoTmpl GetSampleInfoTmpl()
        {
            return sit;
        }
        public TestDeviceTmpl GetTestDeviceList()
        {
            return tdt;
        }
        public ReportCI220Tmpl GetReportCI220Tmpl()
        {
            return rpt;
        }
        public DCTestTmpl GetDCTestTmpl()
        {
            return cc_dc;
        }
        public OverVoltageTmpl GetOverVoltageTmpl()
        {
            return ov;
        }
        public SuperImposedACTmpl GetSuperImposedACTmpl()
        {
            return siac;
        }
        public SlowDecreaseIncreaseTmpl GetSlowDecreaseIncreaseTmpl()
        {
            return sdit;
        }
        public MomentaryDropTmpl GetMomentaryDropTmpl()
        {
            return mdt;
        }
        public DropResetTmpl GetDropResetTmpl()
        {
            return dr;
        }
        public StartProfileTmpl GetStartProfileTmpl()
        {
            return spt;
        }
        public CCLoadDumpTmpl GetLoadDumpTmpl()
        {
            return ccld;
        }
        public ReverseVoltageTmpl GetReverseVoltageTmpl()
        {
            return rvt;
        }
        public DeviationTmpl GetDeviationTmpl()
        {
            return dt;
        }
        public OpenTestTmpl GetOpenTestTmpl()
        {
            return ott;
        }


        public void EditStandardTest(TreeNode tn)
        {
            string testStandard = "";
            string testItem = "";
            string testLevel = "";
            string testSeverity = "";

            if (tn.Parent.Tag.ToString() == "subroot_1")
            {
                testSeverity = tn.Text;
                testLevel = tn.Parent.Name;
                testItem = tn.Parent.Parent.Name;
                testStandard = tn.Parent.Parent.Parent.Name;
            }
            else
            {
                testLevel = tn.Text;
                testItem = tn.Parent.Name;
                testStandard = tn.Parent.Parent.Name;
            }
            WaveForm wf = new WaveForm(m_mf, treeView1, testStandard, testItem, MainForm.strTestSuffix, true, testLevel, testSeverity);
            wf.LoadDefault();
            wf.DrawWave();
        }

        public void HideAll()
        {
            this.Hide();
            Amplifier.Hide();
            SignalGenerator.Hide();
            Oscilloscope.Hide();
            sav_f.Hide();
            md_f.Hide();
            vd_f.Hide();
            sp_f.Hide();
            ld_f.Hide();
            ci210_f.Hide();
            ci220_Mode1_f.Hide();
            ci220_Mode2_f.Hide();
            ci220_Mode3_f.Hide();
            ci230_f.Hide();
            ci231_f.Hide();
            ci250_f.Hide();
            ci260_f.Hide();
            ci260_V3_f.Hide();
            ri130_Mode2_f.Hide();
            ri130_Mode3_f.Hide();
            re321_f.Hide();
            vw_ehv_9_f.Hide();
            vw_ehv_10_f.Hide();
            iso7637_2_pulse_2b_f.Hide();
            iso7637_2_pulse_4_f.Hide();
            gmw3172_swl_f.Hide();
            gmw3172_bvd_f.Hide();
            gmw3172_dtv_f.Hide();
            gmw3172_cw_f.Hide();
            pulse7C_f.Hide();
            pulse7D_f.Hide();
            hd_prf_f.Hide();
            catl_sv_f.Hide();
            catl_7637_4_f.Hide();
            catl_Ripple_f.Hide();
            renault_eq_ic_04.Hide();
            obd_kl30_kl87.Hide();
            obd_endurance.Hide();
            cs00054_SLSC_f.Hide();
            tdt.Hide();
            rpt.Hide();
            sit.Hide();
        }
    }
}