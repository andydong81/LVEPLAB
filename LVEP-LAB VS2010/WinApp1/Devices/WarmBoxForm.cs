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
    public partial class WarmBoxForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public WarmBoxForm(MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);

            remoteCtrl1.AddDrivers(Drivers.strTmprChambers);
            remoteCtrl1.SetDevice(MainForm.strWarmBoxName);
            remoteCtrl1.SetTreeView(mf, m_tv);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strWarmBoxDir, tbTmplName.Text, MainForm.strDeviceSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelWarmBox(saveForm1.m_strSavedTmplName);
                AddWarmBox(saveForm1.m_strSavedTmplName);
                tbTmplName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void SignalGeneratorForm_FormClosing(object sender, FormClosingEventArgs e)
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strWarmBoxName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadWarmBox(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strWarmBoxName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadWarmBox(tbTmplName.Text);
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

        private void DelWarmBox(string tmplName)
        {
            string fileName = MainForm.strWarmBoxDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strWarmBoxName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddWarmBox(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddWarmBox(tmplName, false);
            else
                AddWarmBox(tmplName, true);
        }

        public void AddWarmBox(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strWarmBoxDir + "\\" + tmplName + MainForm.strDeviceSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);

            XmlElement xe2 = xmlDoc.CreateElement("GENERAL");
            general1.AddGeneral(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("REMOTE");
            remoteCtrl1.AddRemoteCtrl(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("STARTTMPR");
            xe2.InnerText = nudStartTmpr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("STOPTMPR");
            xe2.InnerText = nudStopTmpr.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("RISERATE");
            xe2.InnerText = nudRIseRate.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FALLRATE");
            xe2.InnerText = nudFallRate.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strWarmBoxName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strDeviceName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadWarmBox()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strWarmBoxName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strWarmBoxDir, MainForm.strDeviceSuffix, MainForm.GetImageIndex(MainForm.strDeviceName));
        }

        string m_strRoot = "DEVICE";
        string m_strNode = "DEVICEINFO";
        bool bRestore = false;
        public void LoadWarmBox(string tmplName)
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
                xmlFileName = MainForm.strWarmBoxDir + "\\" + tmplName + MainForm.strDeviceSuffix;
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
                    XmlNodeList nls = xe.ChildNodes;

                    foreach (XmlNode xn1 in nls)
                    {
                        XmlElement xe_1 = (XmlElement)xn1;
                        XmlNodeList nls_1 = xn1.ChildNodes;

                        if (xe_1.Name == "GENERAL")
                        {
                            general1.LoadGeneral(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "REMOTE")
                        {
                            remoteCtrl1.LoadRemote(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "STARTTMPR")
                        {
                            nudStartTmpr.Value = Convert.ToDecimal(xe_1.InnerText);
                            continue;
                        }
                        if (xe_1.Name == "STOPTMPR")
                        {
                            nudStopTmpr.Value = Convert.ToDecimal(xe_1.InnerText);
                            continue;
                        }
                        if (xe_1.Name == "RISERATE")
                        {
                            nudRIseRate.Value = Convert.ToDecimal(xe_1.InnerText);
                            continue;
                        }
                        if (xe_1.Name == "FALLRATE")
                        {
                            nudFallRate.Value = Convert.ToDecimal(xe_1.InnerText);
                            continue;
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
            st.stTmprChamber = new structTmprChamber();
            st.stTmprChamber.dStartTmpr = Convert.ToDouble(nudStartTmpr.Value);
            st.stTmprChamber.dStopTmpr = Convert.ToDouble(nudStopTmpr.Value);
            st.stTmprChamber.dRisingRate = Convert.ToDouble(nudRIseRate.Value);
            st.stTmprChamber.dFallRate = Convert.ToDouble(nudFallRate.Value);
        }

        public void Save(string dir, string tmplname)
        {
            if (tmplname == "")
                return;

            LoadWarmBox(tmplname);
            string mydir = dir + "\\" + MainForm.strDeviceName + "\\" + MainForm.strWarmBoxName;
            Utils.CreateDir(mydir, tmplname);
            string filename = mydir + "\\" + tmplname + MainForm.strWarmBoxSuffix;
            AddWarmBox(filename);
        }
    }
}