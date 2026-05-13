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

namespace LFILAB.Devices
{
    public partial class TestDeviceTmpl : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public TestDeviceTmpl(MainForm mf, TreeView tv)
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestDeviceListName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadTestDevice(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestDeviceListName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadTestDevice(tbTmplName.Text);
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

        private void DelTestDevice(string tmplName)
        {
            string fileName = MainForm.strTestDeviceListDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestDeviceListName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddTestDevice(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddTestDevice(tmplName, false);
            else
                AddTestDevice(tmplName, true);
        }

        public void AddTestDevice(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strTestDeviceListDir + "\\" + tmplName + MainForm.strTestDeviceListSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            XmlElement xe2 = xmlDoc.CreateElement("EQUIPMENTNAME");
            xe2.InnerText = tbEquipmentName.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("MODEL");
            xe2.InnerText = tbModel.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DECRIPTION");
            xe2.InnerText = tbDescription.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("MANUFACTURE");
            xe2.InnerText = tbManufacturer.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("ASSETCODE");
            xe2.InnerText = tbAssetCode.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("CALSTATUS");
            xe2.InnerText = tbCalStatus.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestDeviceListName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strTestDeviceListName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadTestDevice()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strTestDeviceListName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strTestDeviceListDir, MainForm.strTestDeviceListSuffix, MainForm.GetImageIndex(MainForm.strTestDeviceListName));
        }

        string m_strRoot = "TESTDEVICE";
        string m_strNode = "TESTDEVICEINFO";
        bool bRestore = false;
        public void LoadTestDevice(string tmplName)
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
                xmlFileName = MainForm.strTestDeviceListDir + "\\" + tmplName + MainForm.strTestDeviceListSuffix;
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

                if (xe_1.Name == "EQUIPMENTNAME")
                {
                    tbEquipmentName.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "MODEL")
                {
                    tbModel.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "DECRIPTION")
                {
                    tbDescription.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "MANUFACTURE")
                {
                    tbManufacturer.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "ASSETCODE")
                {
                    tbAssetCode.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "CALSTATUS")
                {
                    tbCalStatus.Text = xe_1.InnerText;
                    continue;
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strTestDeviceListDir, tbTmplName.Text, MainForm.strTestDeviceListSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelTestDevice(saveForm1.m_strSavedTmplName);
                AddTestDevice(saveForm1.m_strSavedTmplName);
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

        public void GetEquipmentInfo(ref string name, ref string model, ref string desc, ref string manf, ref string asses, ref string cal)
        {
            name = tbEquipmentName.Text;
            model = tbModel.Text;
            desc = tbDescription.Text;
            manf = tbManufacturer.Text;
            asses = tbManufacturer.Text;
            cal = tbCalStatus.Text;
        }
    }
}