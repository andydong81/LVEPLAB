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
    public partial class DeviationTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public DeviationTmpl(MainForm mf, TreeView tv)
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

            dataGridView1.Rows.Add(1, "试验前，在室温环境下，将DUT通过线束与电源及相应负载进行连接，在" + workMode +", 检测DUT的各项性能参数");
            dataGridView1.Rows.Add(2, "按照试验参数要求在电源上编程相应的试验电压，试验操作顺序如下");
            dataGridView1.Rows.Add("2.a", "对 DUT 提供电压 UA=14V");
            dataGridView1.Rows.Add("2.b", "通过另外一台电源，对DUT接地/电源线路进行接地/供电线路施加电压偏移，偏移电压±1V（±0.1）");
            dataGridView1.Rows.Add("2.c", "在该条件下进行功能试验");
            dataGridView1.Rows.Add("2.d", "按不同接地/电源组合重复步骤 c 内容");
            dataGridView1.Rows.Add(3, "试验后，电源电压恢复至 14V，在室温下检测 DUT 的功能及各项性能参数");
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DeviationName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadDeviation(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DeviationName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadDeviation(tbTmplName.Text);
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

        private void DelDeviation(string tmplName)
        {
            string fileName = MainForm.strCC_DeviationDir + "\\" + tmplName + MainForm.strCC_DeviationSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DeviationName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddDeviation(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddDeviation(tmplName, false);
            else
                AddDeviation(tmplName, true);
        }

        public void AddDeviation(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCC_DeviationDir + "\\" + tmplName + MainForm.strCC_DeviationSuffix;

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
            AddDgv(dataGridView5, xmlDoc, xe1, "TESTWAVES");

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
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DeviationName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCC_DeviationName);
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


        public void LoadDeviation()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_DeviationName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCC_DeviationDir, MainForm.strCC_DeviationSuffix, MainForm.GetImageIndex(MainForm.strCC_DeviationName));
        }

        string m_strRoot = "DEVIATION";
        string m_strNode = "DEVIATIONINFO";
        public void LoadDeviation(string tmplName)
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
                xmlFileName = MainForm.strCC_DeviationDir + "\\" + tmplName + MainForm.strCC_DeviationSuffix;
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
                if (xe_1.Name == "TESTWAVES")
                {
                    LoadDgv(dataGridView5, xe_1);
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
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCC_DeviationDir, tbTmplName.Text, MainForm.strCC_DeviationSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelDeviation(saveForm1.m_strSavedTmplName);
                AddDeviation(saveForm1.m_strSavedTmplName);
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
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "参考接地和供电偏移";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "地偏移";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "+1V";

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "参考接地和供电偏移";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "地偏移";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "-1V";

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "参考接地和供电偏移";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "供电偏移";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "+1V";

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "参考接地和供电偏移";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "供电地偏移";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "-1V";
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

        private void btnAddWaveForm_Click(object sender, EventArgs e)
        {
            dataGridView5.Rows.Add("", "");
        }

        private void btnRemoveWaveForm_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView5.RowCount; i++)
            {
                if (dataGridView5.Rows[i].Selected)
                {
                    dataGridView5.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        string strFontName = "宋体";
        bool m_bPass = true;
        public void Report(Section sec)
        {
            SpireDoc.AddString(sec, "1)试验参数、要求和验证", 10);

            ArrayList alTestParms = new ArrayList();
            alTestParms.Add( tbTestParameters.Text );

            ArrayList alPowerSupply = new ArrayList();
            alPowerSupply.Add(tbPowerSupply.Text);

            ArrayList alCretiaria = new ArrayList();
            alCretiaria.Add(tbCretieria.Text);

            SimpleTable stblTestSteps = new SimpleTable(dataGridView1);

            SpireDoc.AddTestParms(sec, strFontName,
                                   "试验参数", new SimpleTable(3), alTestParms, new SimpleTable( 2 ),
                                   "试验布置", pictureBox1.BackgroundImage, "接地偏移", pictureBox2.BackgroundImage, "供电偏移",
                                   "判断标准", alCretiaria,
                                    "供电电压", alPowerSupply,
                                    "试验步骤", stblTestSteps,
                                    false,
                                    "试验波形", new SimpleTable( 2 ),
                                    "试验波形", new SimpleTable(2),
                                     new SimpleTable( dataGridView5 ));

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