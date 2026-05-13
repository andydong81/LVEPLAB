using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Collections;
using LFILAB.WaveForms;

namespace LFILAB
{
    public partial class SampleTestForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public SampleTestForm(MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_tv = tv;
            m_mf = mf;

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

            dataGridView1.Rows.Clear();
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleTestName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadSampleTest(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleTestName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadSampleTest(tbTmplName.Text);
        }

        public void CreateXmlFile(string xmlFileName)
        {
            XmlDocument xmldoc = new XmlDocument();

            XmlDeclaration xmldecl;
            xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UNICODE", null);
            xmldoc.AppendChild(xmldecl);
            XmlNode root = xmldoc.CreateElement(m_strRoot);
            xmldoc.AppendChild(root);

            xmldoc.Save(xmlFileName);
        }

        private void DelSampleTest(string tmplName)
        {
            string fileName = MainForm.strSampleTestDir + "\\" + tmplName + MainForm.strSampleTestSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleTestName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddSampleTest(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddSampleTest(tmplName, false);
            else
                AddSampleTest(tmplName, true);
        }

        public void AddSampleTest(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strSampleTestDir + "\\" + tmplName + MainForm.strSampleTestSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);

            XmlElement xe2 = xmlDoc.CreateElement("SAVEDIR");
            xe2.InnerText = tbSaveDir.Text;
            xe1.AppendChild(xe2);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("TESTSEQUENCE");
                string sequence = dataGridView1.Rows[i].Cells[1].Value.ToString();
                string func = "";
                try
                {
                    func = dataGridView1.Rows[i].Cells[2].Value.ToString();
                }
                catch
                {
                }
                xe2.InnerText = sequence + "," + func;
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleTestName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strSampleTestName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadSampleTest()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleTestName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strSampleTestDir, MainForm.strSampleTestSuffix, MainForm.GetImageIndex(MainForm.strSampleTestName));
        }

        string m_strRoot = "SAMPLETEST";
        string m_strNode = "SAMPLETESTINFO";
        public void LoadSampleTest(string tmplName)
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
                xmlFileName = MainForm.strSampleTestDir + "\\" + tmplName + MainForm.strSampleTestSuffix;
            }

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            dataGridView1.Rows.Clear();

            XmlNodeList xnl = node.ChildNodes;
            XmlElement xe = (XmlElement)xnl.Item(0);
            XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 
            foreach (XmlNode xn1 in nls)//遍历 
            {
                XmlElement xe_1 = (XmlElement)xn1;

                if (xe_1.Name == "SAVEDIR")
                {
                    tbSaveDir.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTSEQUENCE")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    dataGridView1.Rows.Add();
                    int idx = dataGridView1.RowCount - 1;
                    dataGridView1.Rows[idx].Cells[1].Value = strs[0];
                    dataGridView1.Rows[idx].Cells[2].Value = strs[1];
                }
            }

            tbTmplName.Text = tmplName;
        }


        private void btnOpenDir_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                tbSaveDir.Text = fbd.SelectedPath;
            }
        }

        LVEP_Test lvep_Test;
        private void btnStart_Click(object sender, EventArgs e)
        {
            ArrayList alTestSeqName = new ArrayList();
            ArrayList alARBParms = new ArrayList();
            ArrayList alHardwave_Test = new ArrayList();
            ArrayList alImages = new ArrayList();
            ArrayList alTestFuncs = new ArrayList();
            ArrayList alPanels = new ArrayList();
            ArrayList waveForms = new ArrayList();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Cells[0].Value == null)
                    continue;

                if ((Boolean)dataGridView1.Rows[i].Cells[0].Value == true)
                {
                    string seqName = dataGridView1.Rows[i].Cells[1].Value.ToString();
                    string func = dataGridView1.Rows[i].Cells[2].Value.ToString();
                    alTestSeqName.Add(seqName);
                    alTestFuncs.Add(func);
                    structARBParms st = new structARBParms();
                    string hwTest = "";
                    Image img = null;
                    string[] strs = seqName.Split('\\');
                    WaveForm wf = null;
                    if (strs.Length == 4)
                        wf = new WaveForm(m_mf, m_tv, strs[0], strs[2], MainForm.strTestSuffix, true, strs[3], "");
                    else if (strs.Length == 5)
                        wf = new WaveForm(m_mf, m_tv, strs[0], strs[2], MainForm.strTestSuffix, true, strs[3], strs[4]);
                    
                    wf.LoadDefault();
                    wf.GetTestParms(ref st, ref hwTest, ref img);
                    Panel p1 = wf.GetPanel();
                    alPanels.Add(p1);
                    alARBParms.Add(st);
                    alHardwave_Test.Add(hwTest);
                    alImages.Add(img);
                    wf.Hide();
                    waveForms.Add(wf);
                }
            }

            if (alARBParms.Count <= 0)
            {
                MessageBox.Show("Please select test sequence!");
                return;
            }

            lvep_Test = new LVEP_Test(m_mf, m_tv, alTestSeqName, tbSaveDir.Text,
                                       alARBParms, alHardwave_Test, alTestFuncs, alImages, alPanels, waveForms, cbUseMonitor.Checked);
            m_mf.HideNavigateForm();
            //this.Hide();
            lvep_Test.MdiParent = m_mf;
            lvep_Test.LayoutMdi(MdiLayout.TileHorizontal);
            lvep_Test.WindowState = FormWindowState.Maximized;
            lvep_Test.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strSampleTestDir, tbTmplName.Text, MainForm.strSampleTestSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelSampleTest(saveForm1.m_strSavedTmplName);
                AddSampleTest(saveForm1.m_strSavedTmplName);
                tbTmplName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void SampleTestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        public void AddTestSequence(string sequence)
        {
            dataGridView1.Rows.Add();
            dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[1].Value = sequence;
            dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[2].Value = "A";
        }

        private void btnStartCal_Click(object sender, EventArgs e)
        {
            structARBParms stARBParms = new structARBParms();
            string strHwCal = "";
            ArrayList alOscCalParms = new ArrayList();
            Image img = null;

            bool bFound = false;
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Cells[0].Value == null)
                    continue;

                if ((Boolean)dataGridView1.Rows[i].Cells[0].Value == true)
                {
                    string seqName = dataGridView1.Rows[i].Cells[1].Value.ToString();
                    string[] strs = seqName.Split('\\');
                    WaveForm wf = null;
                    if (strs.Length == 3)
                        wf = new WaveForm(m_mf, m_tv, strs[0], strs[1], MainForm.strTestSuffix, true, strs[2], "");
                    else if (strs.Length == 4)
                        wf = new WaveForm(m_mf, m_tv, strs[0], strs[1], MainForm.strTestSuffix, true, strs[2], strs[3]);

                    wf.LoadDefault();
                    wf.GetCalParms( tbSaveDir.Text + "\\" + seqName, 
                                    ref stARBParms, ref strHwCal, ref alOscCalParms, ref img);
                    wf.Hide();
                    bFound = true;
                    break;
                }
            }
            if (!bFound)
            {
                MessageBox.Show("Please select one item!");
            }

            CalForm calForm = new CalForm(m_mf, m_tv, stARBParms, strHwCal, alOscCalParms, img);
            calForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new SelectForm(this);
            form.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            for (int i = dataGridView1.RowCount - 1; i >= 0; i--)
            {
                var row = dataGridView1.Rows[i];
                if (row.Cells[0].Value == null)
                    continue;

                if ((bool)row.Cells[0].Value == true)
                {
                    dataGridView1.Rows.Remove(row);
                }
            }


        }
    }
}
