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
    public partial class VoltageProbeForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public VoltageProbeForm(MainForm mf, TreeView tv)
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageProbeName);//获取strVoltageProbeName节点
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadVoltageProbe(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageProbeName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadVoltageProbe(tbTmplName.Text);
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

        private void DelVoltageProbe(string tmplName)
        {
            string fileName = MainForm.strVoltageProbeDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageProbeName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddVoltageProbe(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddVoltageProbe(tmplName, false);
            else
                AddVoltageProbe(tmplName, true);
        }

        public void AddVoltageProbe(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strVoltageProbeDir + "\\" + tmplName + MainForm.strDeviceSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);

            XmlElement xe2 = xmlDoc.CreateElement("GENERAL");
            general1.AddGeneral( xmlDoc, xe2);
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SCALE");
            xe2.InnerText = nudScale.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("CORRECTION");
            xe2.InnerText = tbCorrectionTable.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("COUPLE");
            xe2.InnerText = cbxCouple.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageProbeName);
                int iImageIdx = MainForm.GetImageIndex( MainForm.strDeviceName );
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadVoltageProbe()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageProbeName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strVoltageProbeDir, MainForm.strDeviceSuffix, MainForm.GetImageIndex(MainForm.strDeviceName));
        }

        string m_strRoot = "DEVICE";
        string m_strNode = "DEVICEINFO";
        public void LoadVoltageProbe(string tmplName)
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
                xmlFileName = MainForm.strVoltageProbeDir + "\\" + tmplName + MainForm.strDeviceSuffix;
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

                if (xe_1.Name == "GENERAL")
                {
                    general1.LoadGeneral(nls_1);
                    continue;
                }
                if (xe_1.Name == "SCALE")
                {
                    nudScale.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "CORRECTION")
                {
                    tbCorrectionTable.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "COUPLE")
                {
                    cbxCouple.Text = xe_1.InnerText;
                    continue;
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strVoltageProbeDir, tbTmplName.Text, MainForm.strDeviceSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelVoltageProbe(saveForm1.m_strSavedTmplName);
                AddVoltageProbe(saveForm1.m_strSavedTmplName);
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

        public void Save(string dir, string tmplname)
        {
            if (tmplname == "")
                return;

            LoadVoltageProbe(tmplname);
            string mydir = dir + "\\" + MainForm.strDeviceName + "\\" + MainForm.strVoltageProbeName;
            Utils.CreateDir(mydir, tmplname);
            string filename = mydir + "\\" + tmplname + MainForm.strVoltageProbeSuffix;
            AddVoltageProbe( filename );

            /*CorrectionTableForm ctf = m_mf.GetCorrectionTableForm();
            ctf.Save(dir, tbFactor.Text);*/
        }

        public void GetCommParms(ref structComm stComm)
        {
            stComm = new structComm();
            general1.GetCommParms(ref stComm);
            stComm.stVoltageProbe = new structVoltageProbe();
            stComm.stVoltageProbe.dScale = Convert.ToDouble(nudScale.Value);
            stComm.stVoltageProbe.strCoupleMode = cbxCouple.Text;
        }

        private void btnOpenCorrectionTable_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCorrectionTableDir, tbCorrectionTable.Text, MainForm.strCorrectionTableSuffix);
            if (openForm1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                tbCorrectionTable.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewCorrectionTbl_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, "System", MainForm.strCorrectionTableName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCorrectionTableDir, tnRoot, tbCorrectionTable.Text);
            if (tn != null)
            {
                CorrectionTableForm ctf = m_mf.GetCorrectionTable();
                ctf.Edit(tn);
            }
        }
    }
}