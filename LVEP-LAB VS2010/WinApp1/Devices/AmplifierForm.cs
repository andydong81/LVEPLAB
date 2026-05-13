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
    public partial class AmplifierForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public AmplifierForm(MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            remoteCtrl1.AddDrivers(Drivers.strAmplifiers);
            remoteCtrl1.SetDevice(MainForm.strAmplifierName);
            remoteCtrl1.SetTreeView(mf, m_tv);

            general1.SetAmplName("Output Range", "电压输出范围");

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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);//获取strAmplifierName节点
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string strFileName)
        {
            LoadAmplifier(strFileName);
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

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);
            tbTmplName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadAmplifier(tbTmplName.Text);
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

        private void DelAmplifier(string tmplName)
        {
            string fileName = MainForm.strAmplifierDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void AddAmplifier(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddAmplifier(tmplName, false);
            else
                AddAmplifier(tmplName, true);
        }

        public void AddAmplifier(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strAmplifierDir + "\\" + tmplName + MainForm.strDeviceSuffix;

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

            xe2 = xmlDoc.CreateElement("GAINFACTOR");
            xe2.InnerText = tbGainFactor.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("MAXOUTPUTCURRENT");
            xe2.InnerText = tbMaxOutputCurrent.Text;
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("MAXOUTPUTVOLTAGE");
            xe2.InnerText = tbMaxOutputVoltage.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("REMOTE");
            remoteCtrl1.AddRemoteCtrl(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);
                int iImageIdx = MainForm.GetImageIndex( MainForm.strDeviceName );
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
            tbTmplName.Text = tmplName;
        }

        public void LoadAmplifier()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strAmplifierDir, MainForm.strDeviceSuffix, MainForm.GetImageIndex(MainForm.strDeviceName));
        }

        string m_strRoot = "DEVICE";
        string m_strNode = "DEVICEINFO";
        bool bRestore = false;
        public void LoadAmplifier(string tmplName)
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
                xmlFileName = MainForm.strAmplifierDir + "\\" + tmplName + MainForm.strDeviceSuffix;
            }

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            remoteCtrl1.ClearRead();
            remoteCtrl1.SetNoneDriver();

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
                if (xe_1.Name == "GAINFACTOR")
                {
                    tbGainFactor.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "MAXOUTPUTCURRENT")
                {
                    tbMaxOutputCurrent.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "MAXOUTPUTVOLTAGE")
                {
                    tbMaxOutputVoltage.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "REMOTE")
                {
                    remoteCtrl1.LoadRemote(nls_1);
                    continue;
                }

            }

            tbTmplName.Text = tmplName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strAmplifierDir, tbTmplName.Text, MainForm.strDeviceSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelAmplifier(saveForm1.m_strSavedTmplName);
                AddAmplifier(saveForm1.m_strSavedTmplName);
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
            remoteCtrl1.GetCommParms(ref st);
            st.stAmp = new structAmp();
            CorrectionTableForm ctf = m_mf.GetCorrectionTable();
            st.stAmp.stblGainFactor = ctf.GetFactor(tbGainFactor.Text );
            st.stAmp.stblMaxOutputCurrent = ctf.GetFactor(tbMaxOutputCurrent.Text);
            st.stAmp.strMaxOutputCurrentUnit = ctf.GetFactorUnit(tbMaxOutputCurrent.Text);
            st.stAmp.stblMaxOutputVoltage = ctf.GetFactor(tbMaxOutputVoltage.Text);
            st.stAmp.strMaxOutputVoltageUnit = ctf.GetFactorUnit(tbMaxOutputVoltage.Text);
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            /*OpenForm openForm1 = new OpenForm(MainForm.strCorrectionTableDir, tbFactor.Text, MainForm.strCorrectionTableSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbFactor.Text = openForm1.m_strTmplName;
            }*/
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            /*TreeNode tnRoot = Utils.GetNode(m_tv, "System", MainForm.strCorrectionTableName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCorrectionTableDir, tnRoot, tbFactor.Text);
            if (tn != null)
            {
                CorrectionTableForm ctf = m_mf.GetCorrectionTableForm();
                ctf.Edit(tn);
            }*/
        }

        public SimpleTable GetFactor()
        {
            /*CorrectionTableForm ctf = m_mf.GetCorrectionTableForm();
            return ctf.GetFactor(tbFactor.Text);*/
            return null;
        }

        public double GetMaxInput()
        {
            return general1.GetMaxInput();
        }

        public string GetMaxInputUnit()
        {
            return general1.GetMaxInputUnit();
        }

        public void Save(string dir, string tmplname)
        {
            if (tmplname == "")
                return;

            LoadAmplifier(tmplname);
            string mydir = dir + "\\" + MainForm.strDeviceName + "\\" + MainForm.strAmplifierName;
            Utils.CreateDir(mydir, tmplname);
            string filename = mydir + "\\" + tmplname + MainForm.strAmplifierSuffix;
            AddAmplifier( filename );

            /*CorrectionTableForm ctf = m_mf.GetCorrectionTableForm();
            ctf.Save(dir, tbFactor.Text);*/
        }

        private void btnOpenGainFactor_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCorrectionTableDir, tbGainFactor.Text, MainForm.strCorrectionTableSuffix);
            if (openForm1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                tbGainFactor.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewGainFactor_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, "System", MainForm.strCorrectionTableName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCorrectionTableDir, tnRoot, tbGainFactor.Text);
            if (tn != null)
            {
                CorrectionTableForm ctf = m_mf.GetCorrectionTable();
                ctf.Edit(tn);
            }
        }

        private void btnOpenMaxOutputCurrent_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCorrectionTableDir, tbMaxOutputCurrent.Text, MainForm.strCorrectionTableSuffix);
            if (openForm1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                tbMaxOutputCurrent.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewMaxOutputCurrent_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, "System", MainForm.strCorrectionTableName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCorrectionTableDir, tnRoot, tbMaxOutputCurrent.Text);
            if (tn != null)
            {
                CorrectionTableForm ctf = m_mf.GetCorrectionTable();
                ctf.Edit(tn);
            }
        }

        private void btnOpenMaxOutputVoltage_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCorrectionTableDir, tbMaxOutputVoltage.Text, MainForm.strCorrectionTableSuffix);
            if (openForm1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                tbMaxOutputVoltage.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewOutputVoltage_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, "System", MainForm.strCorrectionTableName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCorrectionTableDir, tnRoot, tbMaxOutputVoltage.Text);
            if (tn != null)
            {
                CorrectionTableForm ctf = m_mf.GetCorrectionTable();
                ctf.Edit(tn);
            }
        }
    }
}