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
using LFILAB.Devices;
using System.Collections;

namespace LFILAB
{
    public partial class ReportCI220Tmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public ReportCI220Tmpl(MainForm mf, TreeView tv)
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strFMC1278ReportName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadTestReport(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strFMC1278ReportName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadTestReport(tbTmplName.Text);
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

        private void DelTestReport(string tmplName)
        {
            string fileName = MainForm.strFMC1278ReportDir + "\\" + tmplName + MainForm.strFMC1278ReportSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strFMC1278ReportName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddTestReportDelTestReport(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddTestReportDelTestReport(tmplName, false);
            else
                AddTestReportDelTestReport(tmplName, true);
        }

        public void AddTestReportDelTestReport(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strFMC1278ReportDir + "\\" + tmplName + MainForm.strFMC1278ReportSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("SAMPLEINFO");
            xe2.InnerText = tbSampleInfo.Text;
            xe1.AppendChild( xe2 );

            xe2 = xmlDoc.CreateElement("TESTSTANDARD");
            xe2.InnerText = cbxTestStandard.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCONDITION");
            testCondition_US1.AddTestCondition(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            for (int i = 0; i < tbCtrlTestResult.TabPages.Count; i++)
            {
                ReportCI220TestResult_UC _uc1 = (ReportCI220TestResult_UC)tbCtrlTestResult.TabPages[i].Controls[0];
                xe2 = xmlDoc.CreateElement("TESTRESULT");
                _uc1.AddTestResult(xmlDoc, xe2);
                xe1.AppendChild(xe2);
            }

            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("CALIDATA");
                for (int j = 0; j < dataGridView2.ColumnCount - 1; j++)
                {
                    XmlElement xe3 = xmlDoc.CreateElement("DATA" + j);
                    xe3.InnerText = dataGridView2.Rows[i].Cells[j].Value.ToString();
                    xe2.AppendChild(xe3);
                }
                xe1.AppendChild(xe2);
            }

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("EQUIPMENT");
                for (int j = 0; j < dataGridView1.ColumnCount; j++)
                {
                    XmlElement xe4 = xmlDoc.CreateElement("DATA" + j);
                    xe4.InnerText = dataGridView1.Rows[i].Cells[j].Value.ToString();
                    xe2.AppendChild(xe4);
                }
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strFMC1278ReportName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strFMC1278ReportName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        private string GetString(byte[] buf)
        {
            string str = "";
            for (int i = 0; i < buf.Length; i++)
            {
                str += buf[i].ToString("X2");
            }
            return str;
        }

        private byte[] GetBuf(string text)
        {
            int len = text.Length / 2;
            byte[] buf = new byte[len];
            for (int i = 0; i < len; i++)
            {
                string str1 = text[i*2].ToString() + text[i*2+1].ToString();
                buf[i] = Convert.ToByte(str1);
            }
            return buf;
        }

        public void LoadTestReport()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestReportName, MainForm.strFMC1278ReportName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strFMC1278ReportDir, MainForm.strFMC1278ReportSuffix, MainForm.GetImageIndex(MainForm.strFMC1278ReportName));
        }

        string m_strRoot = "REPORTDelTestReport";
        string m_strNode = "REPORTDelTestReportINFO";
        public void LoadTestReport(string tmplName)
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
                xmlFileName = MainForm.strFMC1278ReportDir + "\\" + tmplName + MainForm.strFMC1278ReportSuffix;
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
            tbCtrlTestResult.TabPages.Clear();

            XmlNodeList xnl = node.ChildNodes;
            XmlElement xe = (XmlElement)xnl.Item(0);
            XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 
            foreach (XmlNode xn1 in nls)//遍历 
            {
                XmlElement xe_1 = (XmlElement)xn1;
                XmlNodeList nls_1 = xn1.ChildNodes;

                if (xe_1.Name == "SAMPLEINFO")
                {
                    tbSampleInfo.Text = xe_1.InnerText;
                    continue;
                }
                else if (xe_1.Name == "TESTSTANDARD")
                {
                    cbxTestStandard.Text = xe_1.InnerText;
                    continue;
                }
                else if (xe_1.Name == "TESTCONDITION")
                {
                    testCondition_US1.LoadTestCondition(xe_1.ChildNodes);
                    continue;
                }
                else if (xe_1.Name == "TESTRESULT")
                {
                    TabPage tabPage1 = new TabPage("Test" + tbCtrlTestResult.TabPages.Count);
                    ReportCI220TestResult_UC _uc = new ReportCI220TestResult_UC();
                    _uc.LoadTestResult(xe_1.ChildNodes);
                    tabPage1.Controls.Add(_uc);
                    tbCtrlTestResult.TabPages.Add(tabPage1);
                }
                else if (xe_1.Name == "CALIDATA")
                {
                    XmlNodeList xnl_1 = xe_1.ChildNodes;
                    string[] strs = new string[xnl_1.Count];
                    for (int m = 0; m < xnl_1.Count; m++)
                    {
                        strs[m] = ((XmlElement)xnl_1.Item(m)).InnerText;
                    }
                    dataGridView2.Rows.Add(strs);
                }
                else if (xe_1.Name == "EQUIPMENT")
                {
                    XmlNodeList xnl_1 = xe_1.ChildNodes;
                    string[] strs = new string[xnl_1.Count];
                    for (int m = 0; m < xnl_1.Count; m++)
                    {
                        strs[m] = ((XmlElement)xnl_1.Item(m)).InnerText;
                    }
                    dataGridView1.Rows.Add(strs);
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strFMC1278ReportDir, tbTmplName.Text, MainForm.strFMC1278ReportSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelTestReport(saveForm1.m_strSavedTmplName);
                AddTestReportDelTestReport(saveForm1.m_strSavedTmplName);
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

        string path = "";
        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            OpenForm openFOrm1 = new OpenForm(MainForm.strTestDeviceListDir, path, MainForm.strTestDeviceListSuffix);
            if (openFOrm1.ShowDialog() == DialogResult.OK)
            {
                path = openFOrm1.m_strTmplName;
                TestDeviceTmpl tdt = m_mf.GetTestDeviceList();
                tdt.LoadTestDevice(openFOrm1.m_strTmplName);
                string[] strs = new string[10];
                tdt.GetEquipmentInfo(ref strs[0], ref strs[1], ref strs[2], ref strs[3], ref strs[4], ref strs[5]);
                dataGridView1.Rows.Add(strs);
            }
        }

        private void btnRemoveEquipment_Click(object sender, EventArgs e)
        {
            for( int i = 0; i < dataGridView1.RowCount; i ++ )
            {
                if( dataGridView1.Rows[i].Selected )
                {
                    dataGridView1.Rows.RemoveAt( i );
                    break;
                }
            }
        }

        private void btnAddCali_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png|JPG|*.jpt|BMP|*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(openFileDialog1.FileName);
                string[] strs = fileName.Split('.');
                string[] strs_1 = new string[strs.Length - 1];
                for (int i = 0; i < strs_1.Length; i++)
                {
                    strs_1[i] = strs[i];
                }
                dataGridView2.Rows.Add(String.Join(".", strs_1), openFileDialog1.FileName);
            }                
       }

        private void btnRemoveCali_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                if (dataGridView2.Rows[i].Selected)
                {
                    dataGridView2.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            for (int i = 1; i < dataGridView2.RowCount; i++)
            {
                if (dataGridView2.Rows[i].Selected)
                {
                    for (int j = 0; j < dataGridView2.ColumnCount - 1; j++)
                    {
                        string tmp = dataGridView2.Rows[i].Cells[j].Value.ToString();
                        dataGridView2.Rows[i].Cells[j].Value = dataGridView2.Rows[i - 1].Cells[j].Value;
                        dataGridView2.Rows[i - 1].Cells[j].Value = tmp;
                    }
                    break;
                }
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView2.RowCount - 1; i++)
            {
                if (dataGridView2.Rows[i].Selected)
                {
                    for (int j = 0; j < dataGridView2.ColumnCount - 1; j++)
                    {
                        string tmp = dataGridView2.Rows[i].Cells[j].Value.ToString();
                        dataGridView2.Rows[i].Cells[j].Value = dataGridView2.Rows[i + 1].Cells[j].Value;
                        dataGridView2.Rows[i + 1].Cells[j].Value = tmp;
                    }
                    break;
                }
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 2)
            {
                string picpath = dataGridView2.Rows[e.RowIndex].Cells[1].Value.ToString();
                if( File.Exists( picpath ))
                {
                    Image img = Image.FromFile(picpath);
                    Form form1 = new Form();
                    form1.Width = img.Width + 50;
                    form1.Height = img.Height + 100;
                    form1.BackgroundImage = img;
                    form1.Show();
                }
            }
        }

        private void btnAddTestResult_Click(object sender, EventArgs e)
        {
            SampleInfoTmpl sf = m_mf.GetSampleInfoTmpl();
            sf.LoadSampleInfo(tbSampleInfo.Text);
            strProductName = sf.GetProductName();
            SampleSelection ss = new SampleSelection(sf.GetSampleInfo());
            if (ss.ShowDialog() == DialogResult.OK)
            {
                structSampleInfo st = ss.GetSampleInfo();
                ReportCI220TestResult_UC _uc = new ReportCI220TestResult_UC();
                _uc.SetOperationMode(st.strOperationMode);
                _uc.SetSampleID(st.strSampleID);
                _uc.SetRequiredStatus(st.strRequiredStatus);
                _uc.SetInterfaces(st.strTestInterfaces);
                _uc.SetWaveForm("");

                TabPage tabPage1 = new TabPage("Test" + (tbCtrlTestResult.TabPages.Count + 1));
                tabPage1.Controls.Add(_uc);
                tbCtrlTestResult.TabPages.Add(tabPage1);
            }
        }

        private void btnRemoveTestResult_Click(object sender, EventArgs e)
        {
            if (tbCtrlTestResult.SelectedIndex >= 0)
            {
                if( MessageBox.Show("Are you sure to remove the test result?", "", MessageBoxButtons.YesNo) == DialogResult.Yes )
                {
                    tbCtrlTestResult.TabPages.RemoveAt( tbCtrlTestResult.SelectedIndex );
                }
            }
        }

        string strTiltes = "";
        private string GetTitles()
        {
            switch (cbxTestStandard.Text)
            {
                case "RI 150":
                    strTiltes = "Frequency/Level";
                    break;
                case "CI 220":
                    strTiltes = "Pulse|Mode";
                    break;
                case "RI 130":
                    strTiltes = "Pulse|Mode";
                    break;
                default:
                    break;
            }

            return strTiltes;
        }

        private void btnOpenSampleInfo_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSampleInfoDir, tbSampleInfo.Text, MainForm.strSampleInfoSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbSampleInfo.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewSampleInfo_Click(object sender, EventArgs e)
        {
            SampleInfoTmpl stf = m_mf.GetSampleInfoTmpl();
            stf.LoadSampleInfo(tbSampleInfo.Text);
            stf.Show();
        }

        public string GetSampleInfoTmplName()
        {
            return tbSampleInfo.Text;
        }

        public void AddTestResult(ReportCI220TestResult_UC _uc)
        {
            TabPage page1 = new TabPage( "Test" + tbCtrlTestResult.TabPages.Count );
            page1.Controls.Add( _uc );
            tbCtrlTestResult.TabPages.Add(page1);
        }

        public void Save()
        {
            DelTestReport(tbTmplName.Text);
            AddTestReportDelTestReport(tbTmplName.Text);
        }

        public int GetTestResultNum()
        {
            return tbCtrlTestResult.TabPages.Count;
        }

        public string strProductName = "";

        public bool TestExists(string waveForm, structSampleInfo st)
        {
            for (int i = 0; i < tbCtrlTestResult.TabPages.Count; i++)
            {
                ReportCI220TestResult_UC _uc = (ReportCI220TestResult_UC)tbCtrlTestResult.TabPages[i].Controls[0];
                if (_uc.GetWaveForm() == waveForm
                    && _uc.SampleInfoSame(st))
                {
                    return true;
                }
            }
            return false;
        }
        public int SelectUC(string waveForm, structSampleInfo st)
        {
            for (int i = 0; i < tbCtrlTestResult.TabPages.Count; i++)
            {
                ReportCI220TestResult_UC _uc = (ReportCI220TestResult_UC)tbCtrlTestResult.TabPages[i].Controls[0];
                if (_uc.GetWaveForm() == waveForm
                    && _uc.SampleInfoSame(st))
                {
                    return i;
                }
            }
            return -1;
        }
        public ReportCI220TestResult_UC GetTestResultUC(int idx)
        {
            return (ReportCI220TestResult_UC)tbCtrlTestResult.TabPages[idx].Controls[0];
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "DOC|*.doc";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string location = "", startTime = "", endTime = "", tmpr = "", humidity = "";
                testCondition_US1.GetData( ref location, ref startTime, ref endTime, ref tmpr, ref humidity );

                ArrayList alOpeationmode = new ArrayList();
                string mode = "";
                for( int i = 0; i < tbCtrlTestResult.TabPages.Count; i ++ )
                {
                    ReportCI220TestResult_UC _uc = (ReportCI220TestResult_UC)tbCtrlTestResult.TabPages[i].Controls[0];
                    mode = _uc.GetOperationMode();

                    bool bFound = false;
                    for( int j = 0; j < alOpeationmode.Count; j ++ )
                    {
                        if( mode == (string)alOpeationmode[j] )
                        {
                            bFound = true;
                            break;
                        }
                    }
                    if( !bFound )
                        alOpeationmode.Add( mode );
                }

                ArrayList[] alTestResults = new ArrayList[alOpeationmode.Count];
                for( int i = 0; i < alTestResults.Length; i ++ )
                {
                    alTestResults[i] = new ArrayList();
                }
                for( int i = 0; i < tbCtrlTestResult.TabPages.Count; i ++ )
                {
                    ReportCI220TestResult_UC _uc = (ReportCI220TestResult_UC)tbCtrlTestResult.TabPages[i].Controls[0];
                    structTestResult st = new structTestResult();
                    st.strOperationMode = _uc.GetOperationMode();
                    st.strSampleID = _uc.GetSampleID();
                    st.strTestInterface = _uc.GetInterfaces();
                    st.strWaverForm = _uc.GetWaveForm();
                    st.strRequiredStatus = _uc.GetRequiredStatus();
                    st.alDeviation = _uc.GetDeviation();

                    int idx = -1;
                    for( int j = 0; j < alOpeationmode.Count; j ++ )
                    {
                        if( st.strOperationMode == (string)alOpeationmode[j] )
                        {
                            idx = j;
                            break;
                        }
                    }

                    alTestResults[idx].Add( st );
                }

                for (int i = 0; i < alTestResults.Length; i++)
                {
                    for (int m = 0; m < alTestResults[i].Count - 1; m++)
                    {
                        for (int n = m + 1; n < alTestResults[i].Count; n++)
                        {
                            structTestResult st = ((structTestResult)alTestResults[i][m]);
                            string text1 = st.strSampleID + st.strWaverForm + st.strTestInterface;
                            st = ((structTestResult)alTestResults[i][n]);
                            string text2 = st.strSampleID + st.strWaverForm + st.strTestInterface;
                            if (String.Compare(text1, text2) > 0)
                            {
                                object tmp = alTestResults[i][m];
                                alTestResults[i][m] = alTestResults[i][n];
                                alTestResults[i][n] = tmp;
                            }
                        }
                    }
                }

                SampleInfoTmpl sit = m_mf.GetSampleInfoTmpl();
                sit.LoadSampleInfo(tbSampleInfo.Text);
                string productname = sit.GetProductName();

                DocGenerate doc = new DocGenerate(
                                  saveFileDialog1.FileName,
                                  cbxTestStandard.Text,
                                  productname,
                                  location, startTime, endTime, tmpr, humidity,
                                  GetTitles() );

                doc.AddString( "Test Result" );
                for( int i = 0; i < alTestResults.Length; i ++ )
                {
                    ArrayList alSampleIDs = new ArrayList();
                    for (int j = 0; j < alTestResults[i].Count; j++)
                    {
                        string id = ((structTestResult)alTestResults[i][j]).strSampleID;
                        bool bFound = false;
                        for (int m = 0; m < alSampleIDs.Count; m++)
                        {
                            if (id == (string)alSampleIDs[m])
                            {
                                bFound = true;
                            }
                        }
                        if (!bFound)
                            alSampleIDs.Add(id);
                    }

                    doc.SetOperationMode((string)alOpeationmode[i]);
                    doc.AddTestResult( alSampleIDs, alTestResults[i] );
                }

                doc.AddString("");
                doc.AddString("");
                doc.AddString("Equipment");
                doc.AddEquipment( dataGridView1 );

                doc.AddString("");
                doc.AddString("");
                doc.AddString("Calibration Data");
                SimpleTable stbl = new SimpleTable(2);
                for (int i = 0; i < dataGridView2.RowCount; i++)
                {
                    stbl.AddRow(dataGridView2.Rows[i].Cells[0].Value.ToString(),
                                 dataGridView2.Rows[i].Cells[1].Value.ToString());
                                 
                }
                doc.AddCaliData(stbl);

                doc.Save();
                MessageBox.Show("Done!");
            }
        }
    }
}