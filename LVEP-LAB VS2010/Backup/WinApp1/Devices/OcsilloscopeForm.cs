using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;

namespace LFILAB.Devices
{
    public partial class OcsilloscopeForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public OcsilloscopeForm(MainForm mf, TreeView tv )
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);

            remoteCtrl1.AddDrivers(Drivers.strOcsilloscopes);
            remoteCtrl1.SetDevice(MainForm.strOcsilloscopeName);
            remoteCtrl1.SetTreeView(mf, m_tv);
            factor1.SetParms(mf, tv);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!factor1.CheckFactor())
                return;

            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strOcsilloscopeDir, tbTmplName.Text, MainForm.strOcsilloscopeSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelOcsilloscope(saveForm1.m_strSavedTmplName);
                AddOcsilloscope(saveForm1.m_strSavedTmplName);
                tbTmplName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void OcsilloscopeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void Edit(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadOcsilloscope(tbTmplName.Text);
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

        private void DelOcsilloscope(string tmplName)
        {
            string fileName = MainForm.strOcsilloscopeDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddOcsilloscope(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddOcsilloscope(tmplName, false);
            else
                AddOcsilloscope(tmplName, true);
        }

        public void AddOcsilloscope(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strOcsilloscopeDir + "\\" + tmplName + MainForm.strDeviceSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("GENERAL");
            general1.AddGeneral(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FACTOR");
            factor1.AddFactor(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("REMOTE");
            remoteCtrl1.AddRemoteCtrl(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strDeviceName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadOcsilloscope()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strOcsilloscopeDir, MainForm.strDeviceSuffix, MainForm.GetImageIndex(MainForm.strDeviceName));
        }

        string m_strRoot = "DEVICE";
        string m_strNode = "DEVICEINFO";
        bool bRestore = false;
        public void LoadOcsilloscope(string tmplName)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
            {
                if (!File.Exists(tmplName))
                    return;
                xmlFileName = tmplName;
                bRestore = true;
            }
            else
            {
                bRestore = false;
                xmlFileName = MainForm.strOcsilloscopeDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            }

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            remoteCtrl1.ClearRead();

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
                            general1.LoadGeneral(nls_1);
                            continue;
                        }

                        if (xe_1.Name == "FACTOR")
                        {
                            factor1.LoadFactor(nls_1);
                            continue;
                        }

                        if (xe_1.Name == "REMOTE")
                        {
                            remoteCtrl1.LoadRemote(nls_1);
                        }
                    }
                }
            }

            tbTmplName.Text = tmplName;
        }

        public void GetCommParms(ref structComm st)
        {
            general1.GetCommParms(ref st);
            remoteCtrl1.GetCommParms(ref st);
            st.dgvWaitTime = new DataGridView();
        }

        public string GetFactorOutputUnit()
        {
            return factor1.GetOutputUnit();
        }

        public string GetFactorInputUnit()
        {
            return factor1.GetInputUnit();
        }

        public SimpleTable GetFactor()
        {
            return factor1.GetFactor();
        }
        public double GetDCFactor()
        {
            return factor1.GetDCFactor();
        }

        public void GetOcsilloscopeParms(ref structMonitor st)
        {
            st.stComm = new structComm();
            general1.GetCommParms(ref st.stComm);
            st.dDCFactor = factor1.GetDCFactor();
            st.stblFactor = factor1.GetFactor();
            st.strFactorInputUnit = factor1.GetInputUnit();
            st.strFactorOutputUnit = factor1.GetOutputUnit();
            remoteCtrl1.GetCommParms(ref st.stComm);
        }

        public void Save(string dir, string tmplname)
        {
            if (tmplname == "")
                return;

            LoadOcsilloscope(tmplname);
            string mydir = dir + "\\" + MainForm.strDeviceName + "\\" + MainForm.strOcsilloscopeName;
            Utils.CreateDir(mydir, tmplname);
            string filename = mydir + "\\" + tmplname + MainForm.strOcsilloscopeSuffix;
            AddOcsilloscope(filename);

            factor1.Save(dir);
        }
    }
}