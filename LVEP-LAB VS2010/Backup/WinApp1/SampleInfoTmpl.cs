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

namespace LFILAB
{
    public partial class SampleInfoTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public SampleInfoTmpl(MainForm mf, TreeView tv)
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleInfoName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadSampleInfo(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleInfoName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadSampleInfo(tbTmplName.Text);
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

        private void DelSampleInfo(string tmplName)
        {
            string fileName = MainForm.strSampleInfoDir + "\\" + tmplName + MainForm.strSampleInfoSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleInfoName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddSampleInfo(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddSampleInfo(tmplName, false);
            else
                AddSampleInfo(tmplName, true);
        }

        public void AddSampleInfo(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strSampleInfoDir + "\\" + tmplName + MainForm.strSampleInfoSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("PRODUCTNAME");
            xe2.InnerText = tbProductName.Text;
            xe1.AppendChild(xe2);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("SAMPLEINFO");
                string[] strs = new string[dataGridView1.ColumnCount];
                for (int j = 0; j < dataGridView1.ColumnCount; j++)
                {
                    strs[j] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                }
                xe2.InnerText = String.Join(",", strs);
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleInfoName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strSampleInfoName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadSampleInfo()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strSampleInfoName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strSampleInfoDir, MainForm.strSampleInfoSuffix, MainForm.GetImageIndex(MainForm.strSampleInfoName));
        }

        string m_strRoot = "SAMPLE";
        string m_strNode = "SAMPLEINFO";
        public void LoadSampleInfo(string tmplName)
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
                xmlFileName = MainForm.strSampleInfoDir + "\\" + tmplName + MainForm.strSampleInfoSuffix;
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
                XmlNodeList nls_1 = xn1.ChildNodes;

                if (xe_1.Name == "")
                {
                    tbProductName.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "SAMPLEINFO")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    dataGridView1.Rows.Add(strs);
                    continue;
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strSampleInfoDir, tbTmplName.Text, MainForm.strSampleInfoSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelSampleInfo(saveForm1.m_strSavedTmplName);
                AddSampleInfo(saveForm1.m_strSavedTmplName);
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(tbOperationMode.Text, tbSampleID.Text, tbSig.Text);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.RemoveAt(i);
                    return;
                }
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            for (int i = 1; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    for (int j = 0; j < dataGridView1.ColumnCount; j++)
                    {
                        object tmp = dataGridView1.Rows[i].Cells[j].Value;
                        dataGridView1.Rows[i].Cells[j].Value = dataGridView1.Rows[i - 1].Cells[j].Value;
                        dataGridView1.Rows[i - 1].Cells[j].Value = tmp;
                    }
                    break;
                }
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount-1; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    for (int j = 0; j < dataGridView1.ColumnCount; j++)
                    {
                        object tmp = dataGridView1.Rows[i].Cells[j].Value;
                        dataGridView1.Rows[i].Cells[j].Value = dataGridView1.Rows[i + 1].Cells[j].Value;
                        dataGridView1.Rows[i + 1].Cells[j].Value = tmp;
                    }
                    break;
                }
            }
        }

        public SimpleTable GetSampleInfo()
        {
            return new SimpleTable( dataGridView1 );
        }

        public string GetProductName()
        {
            return tbProductName.Text;
        }
    }
}