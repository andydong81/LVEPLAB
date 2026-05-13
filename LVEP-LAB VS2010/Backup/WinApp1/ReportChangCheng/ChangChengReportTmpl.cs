using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LFILAB;
using System.Xml;
using System.IO;

using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.License;
using Spire.Pdf;
using Spire.Doc.Interface;

namespace LFILAB
{
    public partial class ChangChengReportTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public ChangChengReportTmpl(MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCReportName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadCCReport(strFileName);
            this.Show();
            this.Activate();
            btnSave.Enabled = false;
            m_mf.RemoveControl(this);
        }

        public void Edit(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCReportName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadCCReport(tbTmplName.Text);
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

        private void DelCCReport(string tmplName)
        {
            string fileName = MainForm.strCCReportDir + "\\" + tmplName + MainForm.strCCReportSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCReportName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddCCReport(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddCCReport(tmplName, false);
            else
                AddCCReport(tmplName, true);
        }

        public void AddCCReport(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCCReportDir + "\\" + tmplName + MainForm.strCCReportSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("DCTESTENABLE");
            xe2.InnerText = cbDCTest.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("DCTEST");
            xe2.InnerText = tbDCTest.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("OVERVOLTAGENABLE");
            xe2.InnerText = cbOverVoltage.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("OVERVOLTAGE");
            xe2.InnerText = tbOverVoltage.Text;
            xe1.AppendChild(xe2);

            AddCtrl(xmlDoc, xe1, cbSuperImposedAC.Checked, tbSuperImposedAC.Text, "SUPERIMPOSEDAC");
            AddCtrl(xmlDoc, xe1, cbSlowIncreaseDecrease.Checked, tbSlowIncreaseDecrease.Text, "SLOWINCREASEDECREASE");
            AddCtrl(xmlDoc, xe1, cbMomentaryDrop.Checked, tbcbMomentaryDrop.Text, "MOMENTARYDROP");
            AddCtrl(xmlDoc, xe1, cbVoltageDropReset.Checked, tbVoltageDropReset.Text, "VOLTAGEDROPRESET");
            AddCtrl(xmlDoc, xe1, cbStartProfile.Checked, tbStartProfile.Text, "STARTPROFILE");
            AddCtrl(xmlDoc, xe1, cbLoadDump.Checked, tbLoadDump.Text, "LOADDUM");
            AddCtrl(xmlDoc, xe1, cbReverseVoltage.Checked, tbReverseVoltage.Text, "REVERSEVOLTAGE");
            AddCtrl(xmlDoc, xe1, cbDeviation.Checked, tbDeviation.Text, "DEVIATION");
            AddCtrl(xmlDoc, xe1, cbOpenTest.Checked, tbOpenTest.Text, "OPENTEST");

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCReportName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCCReportName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        private void AddCtrl(XmlDocument xmlDoc, XmlElement xe1, bool bChecked, string text, string name)
        {
            XmlElement xe2 = xmlDoc.CreateElement(name);
            xe2.InnerText = (bChecked ? "true" : "false") + "|" + text;
            xe1.AppendChild(xe2);
        }

        public void LoadCCReport()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCReportName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCCReportDir, MainForm.strCCReportSuffix, MainForm.GetImageIndex(MainForm.strCCReportName));
        }

        string m_strRoot = "CCREPORT";
        string m_strNode = "CCREPORTINFO";
        public void LoadCCReport(string tmplName)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
            {
                if (!File.Exists(tmplName))
                    return;
                xmlFileName = tmplName;
            }
            else
            {
                xmlFileName = MainForm.strCCReportDir + "\\" + tmplName + MainForm.strCCReportSuffix;
            }

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;


            XmlNodeList xnl = node.ChildNodes;
            XmlElement xe = (XmlElement)xnl.Item(0);
            XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 
            foreach (XmlNode xn1 in nls)//遍历 
            {
                XmlElement xe_1 = (XmlElement)xn1;
                XmlNodeList nls_1 = xn1.ChildNodes;

                if (xe_1.Name == "DCTESTENABLE")
                {
                    cbDCTest.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "DCTEST")
                {
                    tbDCTest.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "OVERVOLTAGENABLE")
                {
                    cbOverVoltage.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "OVERVOLTAGE")
                {
                    tbOverVoltage.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "SUPERIMPOSEDAC")
                {
                    LoadCtrl( xe_1.InnerText, ref cbSuperImposedAC, ref tbSuperImposedAC );
                    continue;
                }
                if (xe_1.Name == "SLOWINCREASEDECREASE")
                {
                    LoadCtrl( xe_1.InnerText, ref cbSlowIncreaseDecrease, ref tbSlowIncreaseDecrease);
                    continue;
                }
                if (xe_1.Name == "MOMENTARYDROP")
                {
                    LoadCtrl(xe_1.InnerText, ref cbMomentaryDrop, ref tbcbMomentaryDrop);
                    continue;
                }
                if (xe_1.Name == "VOLTAGEDROPRESET")
                {
                    LoadCtrl( xe_1.InnerText, ref cbVoltageDropReset, ref tbVoltageDropReset );
                    continue;
                }
                if (xe_1.Name == "STARTPROFILE")
                {
                    LoadCtrl( xe_1.InnerText, ref cbStartProfile, ref tbStartProfile );
                    continue;
                }
                if (xe_1.Name == "LOADDUM")
                {
                    LoadCtrl( xe_1.InnerText, ref cbLoadDump, ref tbLoadDump );
                    continue;
                }
                if (xe_1.Name == "REVERSEVOLTAGE")
                {
                    LoadCtrl( xe_1.InnerText, ref cbReverseVoltage, ref tbReverseVoltage );
                    continue;
                }
                if (xe_1.Name == "DEVIATION")
                {
                    LoadCtrl( xe_1.InnerText, ref cbDeviation, ref tbDeviation );
                    continue;
                }
                if (xe_1.Name == "OPENTEST")
                {
                    LoadCtrl( xe_1.InnerText, ref cbOpenTest, ref tbOpenTest );
                    continue;
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void LoadCtrl(string text, ref CheckBox cb, ref System.Windows.Forms.TextBox tb)
        {
            string[] strs = text.Split('|');
            cb.Checked = (strs[0] == "true") ? true : false;
            tb.Text = strs[1];
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCCReportDir, tbTmplName.Text, MainForm.strCCReportSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelCCReport(saveForm1.m_strSavedTmplName);
                AddCCReport(saveForm1.m_strSavedTmplName);
                tbTmplName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void Amplifier_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        private void btnOpenDCTest_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_DCTestDir, tbDCTest.Text, MainForm.strCC_DCTestSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbDCTest.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewDCTest_Click(object sender, EventArgs e)
        {
            DCTestTmpl dctt = m_mf.GetDCTestTmpl();
            dctt.LoadDCTest(tbDCTest.Text);
            dctt.Show();
        }

        Document doc;
        Section sec;

        private void btnReport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "DOC|*.doc";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                doc = new Document();
                sec = doc.AddSection();
                sec.PageSetup.Margins.Top = 70;
                sec.PageSetup.Margins.Left = 40f;
                sec.PageSetup.Margins.Bottom = 60f;
                sec.PageSetup.Margins.Right = 40f;

                Table tblResult = sec.AddTable(true);
                int totalLines = 2;
                bool bDCTestPass = false;
                bool bOverVoltage_LongTime_Pass = false;
                bool bOverVoltage_ShortTime_Pass = false;
                bool bSuperImposedACPass = false;
                bool bSlowIncreaseDecreasePass = false;
                bool bMomentaryDropPass = false;
                bool bVoltageDropResetPass = false;
                bool bStartProfilePass = false;
                bool bLoadDumpPass = false;
                bool bReverseVoltagePass = false;
                bool bDeviationPass = false;
                bool bOpenTestSinglePass = false;
                bool bOPenTestMultiPass = false;

                if (cbDCTest.Checked)
                {
                    SpireDoc.AddTitle( sec, "直流电源电压试验", 12 );
                    SpireDoc.AddString(sec, "", 5);
                    DCTestTmpl dctt = m_mf.GetDCTestTmpl();
                    dctt.LoadDCTest(tbDCTest.Text);
                    dctt.Report(sec);
                    totalLines++;
                    bDCTestPass = dctt.GetTestState();
                }
                if (cbOverVoltage.Checked)
                {
                    SpireDoc.AddTitle(sec, "过电压试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    OverVoltageTmpl ovt = m_mf.GetOverVoltageTmpl();
                    ovt.LoadOverVoltage(tbOverVoltage.Text);
                    ovt.Report(sec);
                    totalLines += 2;
                    bOverVoltage_LongTime_Pass = ovt.GetTestState_LongTime();
                    bOverVoltage_ShortTime_Pass = ovt.GetTestState_ShortTime();
                }
                if (cbSuperImposedAC.Checked)
                {
                    SpireDoc.AddTitle(sec, "叠加交流电压试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    SuperImposedACTmpl siact = m_mf.GetSuperImposedACTmpl();
                    siact.LoadSuperImposedAC(tbSuperImposedAC.Text);
                    siact.Report(sec);
                    totalLines++;
                    bSuperImposedACPass = siact.GetTestState();
                }
                if (cbSlowIncreaseDecrease.Checked)
                {
                    SpireDoc.AddTitle(sec, "供电电压缓升缓降试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    SlowDecreaseIncreaseTmpl sdit = m_mf.GetSlowDecreaseIncreaseTmpl();
                    sdit.LoadSlowDecreaseIncrease(tbSlowIncreaseDecrease.Text);
                    sdit.Report(sec);
                    totalLines++;
                    bSlowIncreaseDecreasePass = sdit.GetTestState();
                }
                if (cbMomentaryDrop.Checked)
                {
                    SpireDoc.AddTitle(sec, "电源电压瞬间降低试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    MomentaryDropTmpl mdt = m_mf.GetMomentaryDropTmpl();
                    mdt.LoadMomentaryDrop(tbcbMomentaryDrop.Text);
                    mdt.Report(sec);
                    totalLines++;
                    bMomentaryDropPass = mdt.GetTestState();
                }
                if (cbVoltageDropReset.Checked)
                {
                    SpireDoc.AddTitle(sec, "电压骤降的复位性试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    DropResetTmpl drt = m_mf.GetDropResetTmpl();
                    drt.LoadDropReset(tbVoltageDropReset.Text);
                    drt.Report(sec);
                    totalLines++;
                    bVoltageDropResetPass = drt.GetTestState();
                }
                if (cbStartProfile.Checked)
                {
                    SpireDoc.AddTitle(sec, "启动特性试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    StartProfileTmpl spt = m_mf.GetStartProfileTmpl();
                    spt.LoadStartProfile(tbStartProfile.Text);
                    spt.Report(sec);
                    totalLines++;
                    bStartProfilePass = spt.GetTestState();
                }
                if (cbLoadDump.Checked)
                {
                    SpireDoc.AddTitle(sec, "抛负载试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    CCLoadDumpTmpl ldt = m_mf.GetLoadDumpTmpl();
                    ldt.LoadLoadDump(tbLoadDump.Text);
                    ldt.Report(sec);
                    totalLines++;
                    bLoadDumpPass = ldt.GetTestState();
                }
                if (cbReverseVoltage.Checked)
                {
                    SpireDoc.AddTitle(sec, "反向电压试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    ReverseVoltageTmpl rvt = m_mf.GetReverseVoltageTmpl();
                    rvt.LoadReverseVoltage(tbReverseVoltage.Text);
                    rvt.Report(sec);
                    totalLines++;
                    bReverseVoltagePass = rvt.GetTestState();
                }
                if (cbDeviation.Checked)
                {
                    SpireDoc.AddTitle(sec, "参考接地和供电偏移试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    DeviationTmpl dt = m_mf.GetDeviationTmpl();
                    dt.LoadDeviation(tbDeviation.Text);
                    dt.Report(sec);
                    totalLines++;
                    bDeviationPass = dt.GetTestState();
                }
                if (cbOpenTest.Checked)
                {
                    SpireDoc.AddTitle(sec, "开路试验", 12);
                    SpireDoc.AddString(sec, "", 5);
                    OpenTestTmpl ott = m_mf.GetOpenTestTmpl();
                    ott.LoadOpenTest(tbOpenTest.Text);
                    ott.Report(sec);
                    totalLines += 2;
                    bOPenTestMultiPass = ott.GetTestState_Multi();
                    bOpenTestSinglePass = ott.GetTestState_Single();
                }

                int iRowIdx = 0;
                tblResult.ResetCells(totalLines, 5);
                string strFont = "宋体";
                SpireDoc.SetCellContent(tblResult, iRowIdx, 0, "试验顺序", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "试验描述", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                SpireDoc.SetCellContent(tblResult, iRowIdx, 3, "测试结果（通过/不通过）", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                SpireDoc.SetCellContent(tblResult, iRowIdx, 4, "试验章节", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);

                int iNumber = 1;
                iRowIdx ++;
                if (cbOverVoltage.Checked)
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "过电压试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 2, "长时过电压", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx + 1, 2, "短时时过电压", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult( bOverVoltage_LongTime_Pass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    SpireDoc.SetCellContent(tblResult, iRowIdx+1, 3, GetTestResult(bOverVoltage_ShortTime_Pass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyVerticalMerge(0, 0, 1);
                    tblResult.ApplyVerticalMerge(1, 0, 1);

                    iNumber++;
                    iRowIdx += 2;
                }
                if (cbSuperImposedAC.Checked)
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "叠加交流电压试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bSuperImposedACPass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if (cbSlowIncreaseDecrease.Checked)
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "供电电压缓升缓降试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bSlowIncreaseDecreasePass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if (cbMomentaryDrop.Checked)
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "电源电压的间断性试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 2, "电源电压瞬间降低试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bMomentaryDropPass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if (cbVoltageDropReset.Checked)
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "电源电压的间断性试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 2, "电压骤降的复位性能试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bVoltageDropResetPass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if( cbStartProfile.Checked )
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "电源电压的间断性试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 2, "启动特性试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bStartProfilePass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if( cbLoadDump.Checked )
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "电源电压的间断性试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 2, "抛负载试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bLoadDumpPass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if( cbReverseVoltage.Checked )
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "反向电压试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bReverseVoltagePass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if( cbDeviation.Checked )
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "参考接地和供电偏移试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult(bDeviationPass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyHorizontalMerge(iRowIdx, 1, 2);

                    iNumber++;
                    iRowIdx++;
                }
                if( cbOpenTest.Checked )
                {
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 0, iNumber.ToString(), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 1, "开路试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 2, "单线断开试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx + 1, 2, "多线线断开试验", 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Left);
                    SpireDoc.SetCellContent(tblResult, iRowIdx, 3, GetTestResult( bOpenTestSinglePass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    SpireDoc.SetCellContent(tblResult, iRowIdx+1, 3, GetTestResult(bOPenTestMultiPass), 10, strFont, Spire.Doc.Documents.HorizontalAlignment.Center);
                    tblResult.ApplyVerticalMerge(0, 0, 1);
                    tblResult.ApplyVerticalMerge(1, 0, 1);

                    iNumber++;
                    iRowIdx += 2;
                }

                SpireDoc.FillCells( tblResult );
                SpireDoc.MergeColumn( tblResult, 1, 1 );

                doc.SaveToFile(saveFileDialog1.FileName, Spire.Doc.FileFormat.Docx);
                MessageBox.Show("Done!");
            }
        }

        private string GetTestResult(bool bPass)
        {
            if (bPass)
                return "通过";
            else
                return "不通过";
        }

        private void btnOpenOverVoltage_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_OverVoltageDir, tbOverVoltage.Text, MainForm.strCC_OverVoltageSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbOverVoltage.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewOverVoltage_Click(object sender, EventArgs e)
        {
            OverVoltageTmpl ovt = m_mf.GetOverVoltageTmpl();
            ovt.LoadOverVoltage(tbOverVoltage.Text);
            ovt.Show();
        }

        private void btnOpenSuperImposedAC_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_SuperImposedACDir, tbSuperImposedAC.Text, MainForm.strCC_SuperImposedACSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbSuperImposedAC.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewSuperImposedAC_Click(object sender, EventArgs e)
        {
            SuperImposedACTmpl siact = m_mf.GetSuperImposedACTmpl();
            siact.LoadSuperImposedAC(tbSuperImposedAC.Text);
            siact.Show();
        }

        private void btnOpenSlowIncreaseDecrease_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_SlowDecreaseIncreaseDir, tbSlowIncreaseDecrease.Text, MainForm.strCC_SlowDecreaseIncreaseSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbSlowIncreaseDecrease.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewSlowIncreaseDecrease_Click(object sender, EventArgs e)
        {
            SlowDecreaseIncreaseTmpl sdit = m_mf.GetSlowDecreaseIncreaseTmpl();
            sdit.LoadSlowDecreaseIncrease(tbSlowIncreaseDecrease.Text);
            sdit.Show();
        }

        private void btnOpencbMomentaryDrop_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_MomentaryDropDir, tbcbMomentaryDrop.Text, MainForm.strCC_MomentaryDropSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbcbMomentaryDrop.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewcbMomentaryDrop_Click(object sender, EventArgs e)
        {
            MomentaryDropTmpl mdt = m_mf.GetMomentaryDropTmpl();
            mdt.LoadMomentaryDrop(tbcbMomentaryDrop.Text);
            mdt.Show();
        }

        private void btnOpenVoltageDropReset_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_DropResetDir, tbVoltageDropReset.Text, MainForm.strCC_DropResetSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbVoltageDropReset.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewVoltageDropReset_Click(object sender, EventArgs e)
        {
            DropResetTmpl drt = m_mf.GetDropResetTmpl();
            drt.LoadDropReset(tbVoltageDropReset.Text);
            drt.Show();
        }

        private void btnOpenStartProfile_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_StartProfileDir, tbStartProfile.Text, MainForm.strCC_StartProfileSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbStartProfile.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewStartProfile_Click(object sender, EventArgs e)
        {
            StartProfileTmpl spt = m_mf.GetStartProfileTmpl();
            spt.LoadStartProfile(tbStartProfile.Text);
            spt.Show();
        }

        private void btnOpenLoadDump_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_LoadDumpDir, tbLoadDump.Text, MainForm.strCC_LoadDumpSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbLoadDump.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewLoadDump_Click(object sender, EventArgs e)
        {
            CCLoadDumpTmpl ccldt = m_mf.GetLoadDumpTmpl();
            ccldt.LoadLoadDump(tbLoadDump.Text);
            ccldt.Show();
        }

        private void btnOpenReverseVoltage_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_ReverseVoltageDir, tbReverseVoltage.Text, MainForm.strCC_ReverseVoltageSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbReverseVoltage.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewReverseVoltage_Click(object sender, EventArgs e)
        {
            ReverseVoltageTmpl rvt = m_mf.GetReverseVoltageTmpl();
            rvt.LoadReverseVoltage(tbReverseVoltage.Text);
            rvt.Show();
        }

        private void btnOpenDeviation_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_DeviationDir, tbDeviation.Text, MainForm.strCC_DeviationSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbDeviation.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewDeviation_Click(object sender, EventArgs e)
        {
            DeviationTmpl dt = m_mf.GetDeviationTmpl();
            dt.LoadDeviation(tbDeviation.Text);
            dt.Show();
        }

        private void btnOpenOpenTest_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCC_OpenTestDir, tbOpenTest.Text, MainForm.strCC_OpenTestSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbOpenTest.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewOpenTest_Click(object sender, EventArgs e)
        {
            OpenTestTmpl ott = m_mf.GetOpenTestTmpl();
            ott.LoadOpenTest(tbOpenTest.Text);
            ott.Show();
        }
    }
}