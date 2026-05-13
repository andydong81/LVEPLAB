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
    public partial class SuperImposedACTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public SuperImposedACTmpl(MainForm mf, TreeView tv)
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

            dataGridView5.Rows.Add("波动电压：Upp=4V（发电机）、Upp=2V（DCDC）");
            dataGridView5.Rows.Add("电源内阻：50mΩ~100mΩ");
            dataGridView5.Rows.Add("频率范围：15Hz~30KHz（发电机）、15Hz~200KHz（DCDC）");
            dataGridView5.Rows.Add("扫频类型：三角、对数");
            dataGridView5.Rows.Add("扫描时间：120s");
            dataGridView5.Rows.Add("扫频次数：5（连续）");

            SetTestSteps("");
        }

        private void SetTestSteps(string workMode)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(1, "将 DUT 通过线束与相应负载和试验设备相连接");
            dataGridView1.Rows.Add(2, "按照试验参数要求使用试验设备设置相应的试验电压波形，并使用示波器进行校验");
            dataGridView1.Rows.Add(3, "然后将输出波形施加到 DUT 电压输入端进行试验，共连续扫频 5 次");
            dataGridView1.Rows.Add(4, "试验过程中使用监控设备监控并记录试验数据");
            dataGridView1.Rows.Add(5, "试验后电源电压恢复至 14V 进行功能性能检测");
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_SuperImposedACName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadSuperImposedAC(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_SuperImposedACName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadSuperImposedAC(tbTmplName.Text);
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

        private void DelSuperImposedAC(string tmplName)
        {
            string fileName = MainForm.strCC_SuperImposedACDir + "\\" + tmplName + MainForm.strCC_SuperImposedACSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_SuperImposedACName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddSuperImposedAC(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddSuperImposedAC(tmplName, false);
            else
                AddSuperImposedAC(tmplName, true);
        }

        public void AddSuperImposedAC(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCC_SuperImposedACDir + "\\" + tmplName + MainForm.strCC_SuperImposedACSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2;
            xe2 = xmlDoc.CreateElement("WORKMODE");
            xe2.InnerText = tbWorkMode.Text;
            xe1.AppendChild(xe2);
            AddDgv(dataGridView5, xmlDoc, xe1, "TESTPARMS");
            xe2 = xmlDoc.CreateElement("CRETIARIA");
            xe2.InnerText = tbCretieria.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = tbPowerSupply.Text;
            xe1.AppendChild(xe2);
            AddDgv(dataGridView1, xmlDoc, xe1, "TESTSTEPS");
            AddDgv(dataGridView6, xmlDoc, xe1, "TESTWAVEFOMRS");
            AddDgv(dataGridView7, xmlDoc, xe1, "TESTWAVEFOMRS_1");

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
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_SuperImposedACName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCC_SuperImposedACName);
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


        public void LoadSuperImposedAC()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strCCItemsReportName, MainForm.strCC_SuperImposedACName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCC_SuperImposedACDir, MainForm.strCC_SuperImposedACSuffix, MainForm.GetImageIndex(MainForm.strCC_SuperImposedACName));
        }

        string m_strRoot = "SUPERIMPOSED";
        string m_strNode = "SUPERIMPOSEDINFO";
        public void LoadSuperImposedAC(string tmplName)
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
                xmlFileName = MainForm.strCC_SuperImposedACDir + "\\" + tmplName + MainForm.strCC_SuperImposedACSuffix;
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
            dataGridView6.Rows.Clear();
            dataGridView7.Rows.Clear();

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
                    LoadDgv(dataGridView5, xe_1);
                    continue;
                }
                if (xe_1.Name == "CRETIARIA")
                {
                    tbCretieria.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "POWERSUPPLY")
                {
                    tbPowerSupply.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTSTEPS")
                {
                    LoadDgv(dataGridView1, xe_1);
                    continue;
                }
                if (xe_1.Name == "TESTWAVEFOMRS")
                {
                    LoadDgv(dataGridView6, xe_1);
                }
                if (xe_1.Name == "TESTWAVEFOMRS_1")
                {
                    LoadDgv(dataGridView7, xe_1);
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
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCC_SuperImposedACDir, tbTmplName.Text, MainForm.strCC_SuperImposedACSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelSuperImposedAC(saveForm1.m_strSavedTmplName);
                AddSuperImposedAC(saveForm1.m_strSavedTmplName);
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
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "叠加交流电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "15Hz – 30kHz";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "4V";

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "叠加交流电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "15Hz – 200kHz";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "2V";

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "叠加交流电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "15Hz – 30kHz";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "4V";

                        AddRow(dataGridView2);
                        iRowIdx = dataGridView2.RowCount - 1;
                        dataGridView2.Rows[iRowIdx].Cells[0].Value = "叠加交流电压试验";
                        dataGridView2.Rows[iRowIdx].Cells[1].Value = "15Hz – 200kHz";
                        dataGridView2.Rows[iRowIdx].Cells[2].Value = "2V";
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

        private void btnAddWaveForm_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog1.FileName;
                string desc = Path.GetFileName(fileName);
                desc = TrimEnd(desc);
                dataGridView6.Rows.Add(desc, fileName);
            }
        }

        private void btnRemoveWaveForm_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView6.RowCount; i++)
            {
                if (dataGridView6.Rows[i].Selected)
                {
                    dataGridView6.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 2)
                {
                    OpenFileDialog openFileDialog1 = new OpenFileDialog();
                    openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        dataGridView6.Rows[e.RowIndex].Cells[2].Value = openFileDialog1.FileName;
                    }
                }
                else if (e.ColumnIndex == 3)
                {
                    ShowImageForm sif = new ShowImageForm(dataGridView6.Rows[e.RowIndex].Cells[1].Value.ToString());
                    sif.Show();
                }
            }
        }

        string strFontName = "宋体";
        bool m_bPass = true;
        public void Report(Section sec)
        {
            SpireDoc.AddString(sec, "1)试验参数、要求和验证", 10);

            ArrayList alTestParms = new ArrayList();
            for (int i = 0; i < dataGridView5.RowCount; i++)
            {
                alTestParms.Add(dataGridView5.Rows[i].Cells[0].Value.ToString());
            }
            SimpleTable stblTestParmPics = new SimpleTable(2);

            ArrayList alPowerSupply = new ArrayList();
            alPowerSupply.Add(tbPowerSupply.Text);

            ArrayList alCretiaria = new ArrayList();
            alCretiaria.Add(tbCretieria.Text);

            SimpleTable stblTestSteps = new SimpleTable(dataGridView1);

            SimpleTable stblTestWaves1 = new SimpleTable(2);
            for (int i = 0; i < dataGridView6.RowCount; i++)
            {
                string fileName = dataGridView6.Rows[i].Cells[1].Value.ToString();
                if (File.Exists(fileName))
                {
                    stblTestWaves1.AddRow(dataGridView6.Rows[i].Cells[0].Value.ToString(), fileName);
                }
            }

            SimpleTable stblTestWaves2 = new SimpleTable(2);
            for (int i = 0; i < dataGridView7.RowCount; i++)
            {
                string fileName = dataGridView7.Rows[i].Cells[1].Value.ToString();
                if (File.Exists(fileName))
                {
                    stblTestWaves2.AddRow(dataGridView7.Rows[i].Cells[0].Value.ToString(), fileName);
                }
            }

            SpireDoc.AddTestParms(sec, strFontName,
                                   "试验参数", new SimpleTable(3), alTestParms, stblTestParmPics,
                                   "", null, null, null, null,
                                   "判断标准", alCretiaria,
                                    "供电电压", alPowerSupply,
                                    "试验步骤", stblTestSteps,
                                    true, 
                                    "试验波形 15Hz-30kHz Upp=4V", stblTestWaves1,
                                    "试验波形 15Hz-200kHz Upp=2V", stblTestWaves2,
                                    new SimpleTable( 2) );     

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

        private void btnAddWaveForm_1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog1.FileName;
                string desc = Path.GetFileName(fileName);
                desc = TrimEnd(desc);
                dataGridView7.Rows.Add(desc, fileName);
            }
        }

        private string TrimEnd(string text)
        {
            string[] strs = text.Split('.');
            string[] strs_1 = new string[strs.Length-1];
            for (int i = 0; i < strs_1.Length; i++)
            {
                strs_1[i] = strs[i];
            }
            return String.Join(",", strs_1);
        }

        private void btnRemoveWaveForm_1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView7.RowCount; i++)
            {
                if (dataGridView7.Rows[i].Selected)
                {
                    dataGridView7.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void dataGridView7_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 2)
                {
                    OpenFileDialog openFileDialog1 = new OpenFileDialog();
                    openFileDialog1.Filter = "PNG|*.png|JPG|*.jpg|BMP|*.bmp";
                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        dataGridView7.Rows[e.RowIndex].Cells[2].Value = openFileDialog1.FileName;
                    }
                }
                else if (e.ColumnIndex == 3)
                {
                    ShowImageForm sif = new ShowImageForm(dataGridView7.Rows[e.RowIndex].Cells[1].Value.ToString());
                    sif.Show();
                }
            }
        }
        public bool GetTestState()
        {
            return m_bPass;
        }
    }
}