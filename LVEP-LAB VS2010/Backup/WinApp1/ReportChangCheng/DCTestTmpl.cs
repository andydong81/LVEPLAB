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
using System.Collections;

using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;

using Spire.License;
using Spire.Pdf;

using Spire.Doc.Interface;


namespace LFILAB
{
    public partial class DCTestTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public DCTestTmpl(MainForm mf, TreeView tv )
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);

            SetTestSteps("");

            AddRow(dataGridView3);
            AddRow(dataGridView3);
            AddRow(dataGridView3);
        }

        private void SetTestSteps(string workMode)
        {
            dataGridView1.Rows.Clear();

            dataGridView1.Rows.Add(1, "试验前，在室温环境下，将DUT通过线束与电源及相应负载进行连接，在)" + workMode + "工作模式下，检测DUT的各项性能参数");
            dataGridView1.Rows.Add(2, "常温下对灯具有效输入端分别供电9V和16V电压");
            dataGridView1.Rows.Add(3, "试验后，电源电压恢复至13.5V，在室温下检测DUT的功能及各项性能参数");
        }


        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DCTestName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadDCTest(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DCTestName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadDCTest(tbTmplName.Text);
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

        private void DelDCTest(string tmplName)
        {
            string fileName = MainForm.strCC_DCTestDir + "\\" + tmplName + MainForm.strCC_DCTestSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DCTestName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddDCTest(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddDCTest(tmplName, false);
            else
                AddDCTest(tmplName, true);
        }

        public void AddDCTest(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCC_DCTestDir + "\\" + tmplName + MainForm.strCC_DCTestSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("TESTPARMS");
            xe2.InnerText = tbTestParameters.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CRETIARIA");
            xe2.InnerText = tbCretieria.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("WORKMODE");
            xe2.InnerText = tbWorkMode.Text;
            xe1.AppendChild(xe2);
            AddDgv(dataGridView1, xmlDoc, xe1, "TESTSTEPS");

            AddTestWave(cb9V.Checked, tb9VPowerSupply.Text, "_9V", xmlDoc, xe1);
            AddTestWave(cb16V.Checked, tb16VPowerSupply.Text, "_16V", xmlDoc, xe1);

            xe2 = xmlDoc.CreateElement("SAMPLINFO");
            xe2.InnerText = tbSample.Text;
            xe1.AppendChild(xe2);

            AddDgv(dataGridView2, xmlDoc, xe1, "TESTRESULT");
            AddDgv(dataGridView3, xmlDoc, xe1, "TESTPERFORMANCE");
            AddDgv(dataGridView4, xmlDoc, xe1, "PICTURES" );

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DCTestName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCC_DCTestName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        private void AddDgv(DataGridView dgv, XmlDocument xmlDoc, XmlElement xe1, string name)
        {
            for (int i = 0; i < dgv.RowCount; i++)
            {
                XmlElement xe2 = xmlDoc.CreateElement(name);
                for (int j = 0; j < dgv.ColumnCount; j++)
                {
                    XmlElement xe3 = xmlDoc.CreateElement("COL" + j);
                    object obj = dgv.Rows[i].Cells[j].Value;
                    if (obj == null)
                        xe3.InnerText = "";
                    else
                        xe3.InnerText = obj.ToString();
                    xe2.AppendChild(xe3);
                }
                xe1.AppendChild(xe2);
            }
        }

        private void LoadDgv(DataGridView dgv, XmlElement xe)
        {
            dgv.Rows.Add();
            int iRowIdx = dgv.RowCount - 1;

            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe1 = (XmlElement)xnl.Item(i);
                if (xe1.InnerText.StartsWith("样件编号"))
                {
                    SetShadow(dgv, iRowIdx);
                }
                try
                {
                    dgv.Rows[iRowIdx].Cells[i].Value = xe1.InnerText;
                }
                catch
                {
                }
            }
        }

        private void AddTestWave(bool bChecked, string path, string name, XmlDocument xmlDoc, XmlElement xe1)
        {
            string text = "";
            if (bChecked)
                text = "true|" + path;
            else
                text = "false|" + path;

            XmlElement xe2 = xmlDoc.CreateElement(name);
            xe2.InnerText = text;
            xe1.AppendChild(xe2);
        }

        private void LoadTestWave(XmlElement xe1, ref CheckBox cb, ref System.Windows.Forms.TextBox tb)
        {
            string[] strs = xe1.InnerText.Split('|');
            cb.Checked = (strs[0] == "true") ? true : false;
            tb.Text = strs[1];
        }


        public void LoadDCTest()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DCTestName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCC_DCTestDir, MainForm.strCC_DCTestSuffix, MainForm.GetImageIndex(MainForm.strCC_DCTestName));
        }

        string m_strRoot = "DCTEST";
        string m_strNode = "DCTESTINFO";
        public void LoadDCTest(string tmplName)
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
                xmlFileName = MainForm.strCC_DCTestDir + "\\" + tmplName + MainForm.strCC_DCTestSuffix;
            }

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();
            dataGridView3.Rows.Clear();
            dataGridView4.Rows.Clear();

            XmlNodeList xnl = node.ChildNodes;
            XmlElement xe = (XmlElement)xnl.Item(0);
            XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 
            foreach (XmlNode xn1 in nls)//遍历 
            {
                XmlElement xe_1 = (XmlElement)xn1;
                XmlNodeList nls_1 = xn1.ChildNodes;

                if (xe_1.Name == "WORKMODE")
                {
                    tbWorkMode.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTPARMS")
                {
                    tbTestParameters.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "CRETIARIA")
                {
                    tbCretieria.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTSTEPS")
                {
                    LoadDgv(dataGridView1, xe_1);
                    continue;
                }
                if (xe_1.Name == "_9V")
                {
                    LoadTestWave(xe_1, ref cb9V, ref tb9VPowerSupply);
                    continue;
                }
                if (xe_1.Name == "_16V")
                {
                    LoadTestWave(xe_1, ref cb16V, ref tb16VPowerSupply);
                    continue;
                }
                if (xe_1.Name == "SAMPLINFO")
                {
                    tbSample.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTRESULT")
                {
                    LoadDgv(dataGridView2, xe_1);
                    continue;
                }
                if (xe_1.Name == "TESTPERFORMANCE")
                {
                    LoadDgv(dataGridView3, xe_1);
                    continue;
                }
                if (xe_1.Name == "PICTURES")
                {
                    LoadDgv(dataGridView4, xe_1);
                    continue;
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCC_DCTestDir, tbTmplName.Text, MainForm.strCC_DCTestSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelDCTest(saveForm1.m_strSavedTmplName);
                AddDCTest(saveForm1.m_strSavedTmplName);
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

        private void btnAddCritiria_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add("", "");
        }

        private void btnRemoveCritiria_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void btnOpen9VPowerSupply_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if( openFileDialog1.ShowDialog() == DialogResult.OK )
            {
                tb9VPowerSupply.Text = openFileDialog1.FileName;
            }
        }

        private void btnOpen16VPowerSupply_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if( openFileDialog1.ShowDialog() == DialogResult.OK )
            {
                tb16VPowerSupply.Text = openFileDialog1.FileName;
            }
        }

        private void btnView9VPowerSupply_Click(object sender, EventArgs e)
        {
            ShowImageForm sif = new ShowImageForm( tb9VPowerSupply.Text );
            sif.Show();
        }

        private void btnView16VPowerSupply_Click(object sender, EventArgs e)
        {
            ShowImageForm sif = new ShowImageForm( tb16VPowerSupply.Text );
            sif.Show();
        }

        private void btnLoadSampleID_Click(object sender, EventArgs e)
        {
            if( MessageBox.Show( "试验结果表格将更新，继续？", "", MessageBoxButtons.YesNo ) == DialogResult.Yes )
            {
                dataGridView2.Rows.Clear();

                OpenForm openForm1 = new OpenForm(MainForm.strSampleInfoDir, tbSample.Text, MainForm.strSampleInfoSuffix);
                if (openForm1.ShowDialog() == DialogResult.OK)
                {
                    tbSample.Text = openForm1.m_strTmplName;
                    SampleInfoTmpl sif = m_mf.GetSampleInfoTmpl();
                    sif.LoadSampleInfo(tbSample.Text);
                    SimpleTable stbl = sif.GetSampleInfo();
                    ArrayList alSampleID = Utils.GetSampleID(stbl);

                    for (int i = 0; i < alSampleID.Count; i++)
                    {
                        AddRow(dataGridView2);
                        int iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "样件编号：";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = (string)alSampleID[i];
                        SetShadow(dataGridView2, iRowIdx);

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "直流电源电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "9V";
                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "直流电源电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "16V";
                    }
                }
            }
        }

        private void SetShadow(DataGridView dgv, int iRowIdx)
        {
            for (int i = 0; i < dgv.ColumnCount; i++)
            {
                dgv.Rows[iRowIdx].Cells[i].Style.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private void btnViewSampleID_Click(object sender, EventArgs e)
        {
            SampleInfoTmpl sif = m_mf.GetSampleInfoTmpl();
            sif.LoadSampleInfo( tbSample.Text );
            sif.Show();
        }

        private void AddRow( DataGridView dgv )
        {
            dgv.Rows.Add();
            int iRowIdx = dgv.RowCount - 1;
            for( int j = 0; j < dgv.ColumnCount; j ++ )
            {
                dgv.Rows[iRowIdx].Cells[j].Value = "";
            }
        }

        private void btnOpenPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                tbPicture.Text = openFileDialog1.FileName;
            }
        }

        private void btnViewPicture_Click(object sender, EventArgs e)
        {
            ShowImageForm sif = new ShowImageForm(tbPicture.Text);
            sif.Show();
        }

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            dataGridView4.Rows.Add(tbDesc.Text, tbPicture.Text);
        }

        private void btnRemovePicture_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView4.RowCount; i++)
            {
                if (dataGridView4.Rows[i].Selected)
                {
                    dataGridView4.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.ColumnIndex == 2)
            {
                string path = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
                ShowImageForm sif = new ShowImageForm(path);
                sif.Show();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SetTestSteps(tbWorkMode.Text);
        }

        string strFontName = "宋体";
        bool m_bPass;
        float tableWidth = 0;
        public void Report(Section sec)
        {
            SpireDoc.AddString(sec, "1)试验参数、要求和验证", 10);
            Table tbl = sec.AddTable(true);
            tbl.ResetCells(5, 3);
            tableWidth = SpireDoc.GetTableWidth( tbl);
            SpireDoc.SetTableHightToAuto( tbl );
            SpireDoc.SetTableCellWidth(tbl, 0, 10, CellWidthType.Percentage);
            for (int i = 1; i < tbl.Rows[0].Cells.Count; i++)
            {
                SpireDoc.SetTableCellWidth(tbl, i, 45, CellWidthType.Percentage);
            }

            SpireDoc.SetCellContent(tbl, 0, 0, "试验参数", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 0, 1, tbTestParameters.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 1, 0, "判定标准", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 1, 1, tbCretieria.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            int iRowIdx = 2;
            SpireDoc.SetCellContent(tbl, iRowIdx, 0, "试验步骤", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                string step = dataGridView1.Rows[i].Cells[0].Value.ToString() + ")"
                            + dataGridView1.Rows[i].Cells[1].Value.ToString();
                SpireDoc.SetCellContent(tbl, iRowIdx, 1, step, 10F, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            }

            iRowIdx++;
            SpireDoc.SetCellContent(tbl, iRowIdx, 0, "试验波形", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            if( File.Exists( tb9VPowerSupply.Text ))
            {
                Image img1 = Image.FromFile( tb9VPowerSupply.Text );
                SpireDoc.SetCellContent(tbl, iRowIdx, 1, img1, tableWidth * 0.4F);
            }
            if( File.Exists( tb16VPowerSupply.Text ))
            {
                Image img2 = Image.FromFile( tb16VPowerSupply.Text );
                SpireDoc.SetCellContent( tbl, iRowIdx, 2, img2, tableWidth * 0.4F );
            }
            iRowIdx ++;

            SpireDoc.SetCellContent(tbl, iRowIdx, 0, "试验波形", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, iRowIdx, 1, cb9V.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SpireDoc.SetCellContent( tbl, iRowIdx, 2, cb16V.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Center );

            SpireDoc.FillCells( tbl );

            SpireDoc.MergeColumn( tbl, 0, 0);
            for (int i = 0; i < 3; i++)
            {
                tbl.ApplyHorizontalMerge(i, 1, 2);
            }

            SpireDoc.AddString(sec, "", 10);
            SpireDoc.AddString(sec, "2)试验结果", 10);
            m_bPass = SpireDoc.AddTestResult(sec, dataGridView2, 10, strFontName);
            SpireDoc.AddString(sec, "", 10);
            SpireDoc.AddPerformance(sec, dataGridView3, 10, strFontName);

            SpireDoc.AddString(sec, "", 5);
            SpireDoc.AddString(sec, "3)试验照片", 10);
            SpireDoc.AddPictures(sec, dataGridView4, 10, strFontName);
            SpireDoc.AddString(sec, "", 10);
        }

        public bool GetTestState()
        {
            return m_bPass;
        }
    }
}