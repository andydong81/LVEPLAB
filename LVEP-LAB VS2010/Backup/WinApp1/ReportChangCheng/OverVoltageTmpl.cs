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
    public partial class OverVoltageTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public OverVoltageTmpl(MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);
            
            AddRow(dataGridView3);
            AddRow(dataGridView3);
            AddRow(dataGridView3);

            SetTestSteps("");
        }

        private void SetTestSteps(string workMode)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(1, "将DUT 通过线束与电源及相应负载进行连接");
            dataGridView1.Rows.Add(2, "将DUT 放置在环境箱中。DUT 距箱壁距离≥10cm");
            dataGridView1.Rows.Add(3, "设定环境箱温度(60℃-20)℃，温度保持稳定后接通电源，保证DUT端电压18V，试验时间60min。工作模式：" + workMode);
            dataGridView1.Rows.Add(4, "试验后电源电压恢复至 14V 进行功能性能检测");

            dataGridView5.Rows.Clear();
            dataGridView5.Rows.Add( 1, "将DUT 通过线束与电源及相应负载进行连接" );
            dataGridView5.Rows.Add( 2, "将DUT 放置在环境箱中。DUT 距箱壁距离≥10cm" );
            dataGridView5.Rows.Add( 3, "温度保持稳定后接通电源，保证DUT端电压 24V，试验时间60s±6s，工作模式:" + workMode );
            dataGridView5.Rows.Add( 4, "试验后电源电压恢复至 14V 进行功能性能检测" );
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_OverVoltageName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadOverVoltage(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_OverVoltageName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadOverVoltage(tbTmplName.Text);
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

        private void DelOverVoltage(string tmplName)
        {
            string fileName = MainForm.strCC_OverVoltageDir + "\\" + tmplName + MainForm.strCC_OverVoltageSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_OverVoltageName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddOverVoltage(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddOverVoltage(tmplName, false);
            else
                AddOverVoltage(tmplName, true);
        }

        public void AddOverVoltage(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCC_OverVoltageDir + "\\" + tmplName + MainForm.strCC_OverVoltageSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("LONGTTIMEPARMS");
            xe2.InnerText = tbLongParm.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("SHORTTIMEPARMS");
            xe2.InnerText = tbShortParm.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CRETIARIA");
            xe2.InnerText = tbCretieria.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("WORKMODE");
            xe2.InnerText = tbWorkMode.Text;
            xe1.AppendChild(xe2);
            AddDgv(dataGridView1, xmlDoc, xe1, "TESTSTEPS");
            AddDgv(dataGridView5, xmlDoc, xe1, "TESTSTEPS_1" );

            AddTestWave(cb9V.Checked, tbLong.Text, "LONGTIME", xmlDoc, xe1);
            AddTestWave(cb16V.Checked, tbShort.Text, "SHORTTIME", xmlDoc, xe1);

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
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_OverVoltageName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCC_OverVoltageName);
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


        public void LoadOverVoltage()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_OverVoltageName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCC_OverVoltageDir, MainForm.strCC_OverVoltageSuffix, MainForm.GetImageIndex(MainForm.strCC_OverVoltageName));
        }

        string m_strRoot = "OVERVOLAGE";
        string m_strNode = "OVERVOLAGEINFO";
        public void LoadOverVoltage(string tmplName)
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
                xmlFileName = MainForm.strCC_OverVoltageDir + "\\" + tmplName + MainForm.strCC_OverVoltageSuffix;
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
            dataGridView5.Rows.Clear();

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
                if (xe_1.Name == "LONGTTIMEPARMS")
                {
                    tbLongParm.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "SHORTTIMEPARMS")
                {
                    tbShortParm.Text = xe_1.InnerText;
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
                if (xe_1.Name == "TESTSTEPS_1")
                {
                    LoadDgv(dataGridView5, xe_1);
                }
                if (xe_1.Name == "LONGTIME")
                {
                    LoadTestWave(xe_1, ref cb9V, ref tbLong);
                    continue;
                }
                if (xe_1.Name == "SHORTTIME")
                {
                    LoadTestWave(xe_1, ref cb16V, ref tbShort);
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
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCC_OverVoltageDir, tbTmplName.Text, MainForm.strCC_OverVoltageSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelOverVoltage(saveForm1.m_strSavedTmplName);
                AddOverVoltage(saveForm1.m_strSavedTmplName);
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
                tbLong.Text = openFileDialog1.FileName;
            }
        }

        private void btnOpen16VPowerSupply_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if( openFileDialog1.ShowDialog() == DialogResult.OK )
            {
                tbShort.Text = openFileDialog1.FileName;
            }
        }

        private void btnView9VPowerSupply_Click(object sender, EventArgs e)
        {
            ShowImageForm sif = new ShowImageForm( tbLong.Text );
            sif.Show();
        }

        private void btnView16VPowerSupply_Click(object sender, EventArgs e)
        {
            ShowImageForm sif = new ShowImageForm( tbShort.Text );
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
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "长时过电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "40℃，18V";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "60min";
                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "短时过电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "室温，24V";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "1min";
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

        private void btnUpdateLong_Click(object sender, EventArgs e)
        {
            SetTestSteps(tbWorkMode.Text);
        }

        private void btnUpdateShort_Click(object sender, EventArgs e)
        {
            SetTestSteps(tbWorkMode.Text);
        }

        private void btnAddLong_Click(object sender, EventArgs e)
        {
            dataGridView5.Rows.Add("", "");
        }

        private void btnRemoveLong_Click(object sender, EventArgs e)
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
            Table tbl = sec.AddTable(true);
            tbl.ResetCells(5, 3);
            float tableWidth = SpireDoc.GetTableWidth(tbl);
            SpireDoc.SetTableHightToAuto(tbl);
            SpireDoc.SetTableCellWidth(tbl, 0, 10, CellWidthType.Percentage);
            for (int i = 1; i < tbl.Rows[0].Cells.Count; i++)
            {
                SpireDoc.SetTableCellWidth(tbl, i, 45, CellWidthType.Percentage);
            }
            SpireDoc.SetCellContent(tbl, 0, 0, "试验参数", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 0, 1, tbLongParm.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 0, 1, tbShortParm.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 1, 0, "判断标准", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 1, 1, tbCretieria.Text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 2, 0, "试验步骤", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 2, 1, "长时过电压：", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                SpireDoc.SetCellContent(tbl, 2, 1, "    " + dataGridView1.Rows[i].Cells[0].Value.ToString() + ")"
                                                   + dataGridView1.Rows[i].Cells[1].Value.ToString(),
                                                    10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            }
            SpireDoc.SetCellContent(tbl, 2, 1, "短时时过电压：", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            for (int i = 0; i < dataGridView5.RowCount; i++)
            {
                SpireDoc.SetCellContent(tbl, 2, 1, "    " + dataGridView5.Rows[i].Cells[0].Value.ToString() + ")"
                                                   + dataGridView5.Rows[i].Cells[1].Value.ToString(),
                                                    10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            }

            SpireDoc.SetCellContent( tbl, 3, 0, "试验波形", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            SpireDoc.SetCellContent(tbl, 4, 0, "试验波形", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            if (File.Exists(tbLong.Text))
            {
                Image img = Image.FromFile( tbLong.Text );
                SpireDoc.SetCellContent(tbl, 3, 1, img, tableWidth * 0.4F);
                SpireDoc.SetCellContent(tbl, 4, 1, "长时过电压", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            }
            if (File.Exists(tbShort.Text))
            {
                Image img = Image.FromFile(tbShort.Text);
                SpireDoc.SetCellContent(tbl, 3, 2, img, tableWidth * 0.4F);
                SpireDoc.SetCellContent(tbl, 4, 2, "短时过电压", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            }

            SpireDoc.FillCells(tbl);
            SpireDoc.MergeColumn(tbl, 0, 0);
            tbl.ApplyHorizontalMerge(0, 1, 2);
            tbl.ApplyHorizontalMerge(1, 1, 2);
            tbl.ApplyHorizontalMerge(2, 1, 2);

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

        public bool GetTestState_LongTime()
        {
            bool bPass = true;
            for (int i = 3; i < dataGridView2.RowCount; i++)
            {
                string text = dataGridView2.Rows[i].Cells[0].Value.ToString();
                if (text.StartsWith("样件"))
                    continue;

                if (text.StartsWith("长时"))
                {
                    string text1 = dataGridView2.Rows[i].Cells[3].Value.ToString();
                    string text2 = dataGridView2.Rows[i].Cells[4].Value.ToString();
                    if (text1 != "" || !text.StartsWith("正常"))
                    {
                        bPass = false;
                    }
                }
            }
            return bPass;
        }
        public bool GetTestState_ShortTime()
        {
            bool bPass = true;
            for (int i = 3; i < dataGridView2.RowCount; i++)
            {
                string text = dataGridView2.Rows[i].Cells[0].Value.ToString();
                if (text.StartsWith("样件"))
                    continue;

                if (text.StartsWith("短时"))
                {
                    string text1 = dataGridView2.Rows[i].Cells[3].Value.ToString();
                    string text2 = dataGridView2.Rows[i].Cells[4].Value.ToString();
                    if (text1 != "" || !text.StartsWith("正常"))
                    {
                        bPass = false;
                    }
                }
            }
            return bPass;
        }

    }
}