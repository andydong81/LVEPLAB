using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Xml;
using System.IO;
using DriverIf;

namespace LFILAB
{
    public partial class CustomWaveFormTest : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        ArrayList alCustomWaves = new ArrayList();

        public CustomWaveFormTest(MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.ShowIcon = false;

            this.MdiParent = mf;

            m_mf = mf;
            m_tv = tv;

            SetBtnStatus(true, true, true, false);
            btnPowerOn.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!btnAddWaveForm.Enabled)
                return;

            CustomWave_UC uc1 = new CustomWave_UC( m_mf, m_tv );
            tabControl1.TabPages.Add("CustomWave" + (tabControl1.TabPages.Count+1).ToString());
            tabControl1.TabPages[tabControl1.TabPages.Count - 1].Controls.Add(uc1);
            alCustomWaves.Add(uc1);
        }

        private void btnRemoveWaveForm_Click(object sender, EventArgs e)
        {
            if( !btnRemoveWaveForm.Enabled )
                return;

            int iIndex = tabControl1.SelectedIndex;
            tabControl1.TabPages.RemoveAt(iIndex);
            alCustomWaves.RemoveAt(iIndex);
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

        public void AddCustomWaveFormTest(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddCustomWaveFormTest(tmplName, false);
            else
                AddCustomWaveFormTest(tmplName, true);
        }

        public void AddCustomWaveFormTest(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCustomWaveFormTestDir + "\\" + tmplName + MainForm.strCustomWaveFormTestSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                uc1.AddCustomWaveForm(xmlDoc, xe1, "WAVEFORM");
            }

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCustomWaveFormTestName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
        }

        public void LoadCustomWaveFormTest()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCustomWaveFormTestDir, MainForm.strCustomWaveFormTestSuffix, MainForm.GetImageIndex(MainForm.strCustomWaveFormTestName));
        }

        string m_strRoot = "CUSTOMWAVEFORM";
        string m_strNode = "CUSTOMWAVEFORMINFO";
        public void LoadCustomWaveFormTest(string tmplname)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplname))
            {
                if (!File.Exists(tmplname))
                    return;
                xmlFileName = tmplname;
            }
            else
                xmlFileName = MainForm.strCustomWaveFormTestDir + "\\" + tmplname + MainForm.strCustomWaveFormTestSuffix;

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            alCustomWaves.Clear();
            XmlNodeList xnl = node.ChildNodes;
            XmlElement xe = (XmlElement)xnl.Item(0);
            XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 

            tabControl1.TabPages.Clear();
            for (int j = 0; j < nls.Count; j++)
            {
                XmlElement xe1 = (XmlElement)nls.Item(j);
                if (xe1.Name == "WAVEFORM")
                {
                    CustomWave_UC uc1 = new CustomWave_UC(m_mf, m_tv);
                    tabControl1.TabPages.Add( "CustomWave" + (tabControl1.TabPages.Count+1).ToString());
                    tabControl1.TabPages[tabControl1.TabPages.Count - 1].Controls.Add(uc1);
                    alCustomWaves.Add(uc1);
                    uc1.LoadCustomWaveFormTest(xe1);
                    continue;
                }
            }
        }

        public void DelCustomWaveForm(string tmplName)
        {
            string fileName = MainForm.strCustomWaveFormTestDir + "\\" + tmplName + MainForm.strCustomWaveFormTestSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void Edit(TreeNode tn)
        {
            if (tn == null)
                return;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
            tbTemplateName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadCustomWaveFormTest(tbTemplateName.Text);
            m_mf.LayoutMdi(MdiLayout.TileHorizontal);
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();

            tbTemplateName.Text = "";
            tabControl1.TabPages.Clear();
            alCustomWaves.Clear();
            m_mf.LayoutMdi(MdiLayout.TileHorizontal);
        }

        bool bCanceled = false;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            PowerOn();
            for (int i = 0; i < iProgressNumm; i++)
            {
                System.Threading.Thread.Sleep(1000);
                backgroundWorker1.ReportProgress(i);
                if (bCanceled)
                {
                    return;
                }
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value++;
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!bCanceled)
            {
                if (btnPowerOn.Text == "下电" || btnPowerOn.Text == "Power Off")
                {
                    for (int i = 0; i < alCustomWaves.Count; i++)
                    {
                        CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                        uc1.SetFinishLevel();
                    }
                }
                else
                    PowerOff();

                MessageBox.Show("Test finished");
            }
            else
            {
                PowerOff();
                MessageBox.Show("Test interrupted");
            }

            bCanceled = false;
            ClearSG();
            SetBtnStatus(true, true, true, false);
        }

        private void btnSaveTmpl_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCustomWaveFormTestDir, tbTemplateName.Text, MainForm.strCustomWaveFormTestSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelCustomWaveForm(saveForm1.m_strSavedTmplName);
                AddCustomWaveFormTest(saveForm1.m_strSavedTmplName);
                tbTemplateName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void btnCancelTmpl_Click(object sender, EventArgs e)
        {
            this.Hide();
            m_mf.ShowNavitateForm();
            try
            {
                PowerOff();
            }
            catch
            {
            }
        }

        private void CustomWaveFormTest_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            m_mf.ShowNavitateForm();

            try
            {
                PowerOff();
            }
            catch
            {
            }
        }

        private void PowerOn()
        {
            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                uc1.PowerOn();
            }
        }

        private void PowerOff()
        {
            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                uc1.PowerOff();
            }
        }

        private void ClearSG()
        {
            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                uc1.ClearSG();
            }
        }

        int iProgressNumm = 0;
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!btnStart.Enabled)
                return;

            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                if (!uc1.DownloadWave("mywave"))
                {
                    return;
                }
            }
            if (alCustomWaves.Count >= 2)
            {
                CustomWave_UC uc = (CustomWave_UC)alCustomWaves[0];
                uc.ARBSync();
            }

            double dTotalTime = 0;
            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                double dTime = uc1.GetTestTime();
                if (dTotalTime < dTime)
                    dTotalTime = dTime;
            }

            iProgressNumm = Convert.ToInt32(dTotalTime);
            progressBar1.Maximum = iProgressNumm;
            progressBar1.Value = 0;
            SetBtnStatus(false, false, false, true);

            timer1.Interval = Convert.ToInt32(dTotalTime * 1000);
            timer1.Start();
            backgroundWorker1.RunWorkerAsync();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!btnStop.Enabled)
                return;

            PowerOff();
            timer1.Stop();
            if (backgroundWorker1.IsBusy)
                bCanceled = true;

        }

        private void SetBtnStatus(bool b1, bool b2, bool b3, bool b4)
        {
            btnAddWaveForm.Enabled = b1;
            btnRemoveWaveForm.Enabled = b2;
            btnStart.Enabled = b3;
            btnStop.Enabled = b4;
        }

        private void btnPowerOn_Click(object sender, EventArgs e)
        {
            if (!btnPowerOn.Enabled)
                return;

            if (btnPowerOn.Text == "Power On" || btnPowerOn.Text == "上电")
            {
                for (int i = 0; i < alCustomWaves.Count; i++)
                {
                    CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                    try
                    {
                        uc1.SetPowerOnLevel();
                        uc1.PowerOn();
                    }
                    catch
                    {
                        MessageBox.Show("Signal generator not online");
                        return;
                    }
                }

                if (MainForm.iLan == 1)
                {
                    btnPowerOn.Text = "下电";
                }
                else
                {
                    btnPowerOn.Text = "Power Off";
                }
            }
            else
            {
                for (int i = 0; i < alCustomWaves.Count; i++)
                {
                    CustomWave_UC uc1 = (CustomWave_UC)alCustomWaves[i];
                    try
                    {
                        uc1.PowerOff();
                    }
                    catch
                    {
                        MessageBox.Show("Signal generator not online");
                        return;
                    }
                }

                if (MainForm.iLan == 1)
                {
                    btnPowerOn.Text = "上电";
                }
                else
                {
                    btnPowerOn.Text = "Power On";
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }
    }
}