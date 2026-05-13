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
    public partial class CurrentProbeForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public CurrentProbeForm(MainForm mf, TreeView tv)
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strCurrentProbeName);//获取strCurrentProbeName节点
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadCurrentProbe(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strCurrentProbeName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadCurrentProbe(tbTmplName.Text);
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

        private void DelCurrentProbe(string tmplName)
        {
            string fileName = MainForm.strCurrentProbeDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strCurrentProbeName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddCurrentProbe(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddCurrentProbe(tmplName, false);
            else
                AddCurrentProbe(tmplName, true);
        }

        public void AddCurrentProbe(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCurrentProbeDir + "\\" + tmplName + MainForm.strDeviceSuffix;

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
            xe2.InnerText = tbCorrectionTbl.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("COUPLE");
            xe2.InnerText = cbxCouple.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strCurrentProbeName);
                int iImageIdx = MainForm.GetImageIndex( MainForm.strDeviceName );
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadCurrentProbe()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strCurrentProbeName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCurrentProbeDir, MainForm.strDeviceSuffix, MainForm.GetImageIndex(MainForm.strDeviceName));
        }

        string m_strRoot = "DEVICE";
        string m_strNode = "DEVICEINFO";
        public void LoadCurrentProbe(string tmplName)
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
                xmlFileName = MainForm.strCurrentProbeDir + "\\" + tmplName + MainForm.strDeviceSuffix;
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
                if (xe_1.Name == "COUPLE")
                {
                    cbxCouple.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "CORRECTION")
                {
                    tbCorrectionTbl.Text = xe_1.InnerText;
                    continue;
                }
            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCurrentProbeDir, tbTmplName.Text, MainForm.strDeviceSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelCurrentProbe(saveForm1.m_strSavedTmplName);
                AddCurrentProbe(saveForm1.m_strSavedTmplName);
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

        public void GetCommParms(ref structComm st)
        {
            general1.GetCommParms(ref st);
            st.stCurrentProbe = new structCurrentProbe();
            st.stCurrentProbe.dScale = Convert.ToDouble(nudScale.Value);
            CorrectionTableForm ctf = m_mf.GetCorrectionTable();
            st.stCurrentProbe.stblCorrectionTbl = ctf.GetFactor(tbCorrectionTbl.Text);
            st.stCurrentProbe.strCoupleMode = cbxCouple.Text;
            st.strCoupleMode = cbxCouple.Text;
            st.dCurrentRange = Convert.ToDouble(nudRange.Value);
            
        }

        public void Save(string dir, string tmplname)
        {
            if (tmplname == "")
                return;

            LoadCurrentProbe(tmplname);
            string mydir = dir + "\\" + MainForm.strDeviceName + "\\" + MainForm.strCurrentProbeName;
            Utils.CreateDir(mydir, tmplname);
            string filename = mydir + "\\" + tmplname + MainForm.strCurrentProbeSuffix;
            AddCurrentProbe( filename );

            /*CorrectionTableForm ctf = m_mf.GetCorrectionTableForm();
            ctf.Save(dir, tbFactor.Text);*/
        }

        private void btnOpenCorrectionTbl_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCorrectionTableDir, tbCorrectionTbl.Text, MainForm.strCorrectionTableSuffix);
            if (openForm1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                tbCorrectionTbl.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewCorrectionTbl_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, "System", MainForm.strCorrectionTableName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCorrectionTableDir, tnRoot, tbCorrectionTbl.Text);
            if (tn != null)
            {
                CorrectionTableForm ctf = m_mf.GetCorrectionTable();
                ctf.Edit(tn);
            }
        }
    }
}