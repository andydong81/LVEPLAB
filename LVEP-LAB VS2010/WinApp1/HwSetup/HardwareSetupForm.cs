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

namespace LFILAB.HwSetup
{
    public partial class HardwareSetupForm : Form
    {
        _16750_2_Test _16750_2_Test_1 = new _16750_2_Test();
        _16750_2_Cali _16750_2_Cal_1 = new _16750_2_Cali();
        _7637_2_Test _7637_2_Test_1 = new _7637_2_Test();
        _7637_2_Cali _7637_2_Cal_1 = new _7637_2_Cali();
        _7637_3_CCC_Test _7637_3_CCC_Test_1 = new _7637_3_CCC_Test();
        _7637_3_CCC_Cali _7637_3_CCC_Cal_1 = new _7637_3_CCC_Cali();
        _7637_3_ICC_Test _7637_3_ICC_Test_1 = new _7637_3_ICC_Test();
        _7637_3_ICC_Cali _7637_3_ICC_Cal_1 = new _7637_3_ICC_Cali();
        _7637_3_DCC_Test _7637_3_DCC_Test_1 = new _7637_3_DCC_Test();
        _7637_3_DCC_Cali _7637_3_DCC_Cal_1 = new _7637_3_DCC_Cali();
        _PFS_1_Test _PFS_1_Test_1 = new _PFS_1_Test();
        _PBZ_1_Test _PBZ_1_Test_1 = new _PBZ_1_Test();
        MainForm m_mf;
        TreeView m_tv;
        public HardwareSetupForm(MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);

            m_mf = mf;
            m_tv = tv;
            cbxHwSetups.Items.Add("_16750_2_Test");
            cbxHwSetups.Items.Add("_16750_2_Cal");
            cbxHwSetups.Items.Add("_7637_2_Test");
            cbxHwSetups.Items.Add("_7637_2_Cal");
            cbxHwSetups.Items.Add("_7637_3_CCC_Test");
            cbxHwSetups.Items.Add("_7637_3_CCC_Cal");
            cbxHwSetups.Items.Add("_7637_3_ICC_Test");
            cbxHwSetups.Items.Add("_7637_3_ICC_Cal");
            cbxHwSetups.Items.Add("_7637_3_DCC_Test");
            cbxHwSetups.Items.Add("_7637_3_DCC_Cal");
            cbxHwSetups.Items.Add("_PFS_1_Test");
            cbxHwSetups.Items.Add("_PBZ_1_Test");

            _16750_2_Test_1.SetMainForm(mf, tv);
            _16750_2_Test_1.Visible = false;
            panel1.Controls.Add(_16750_2_Test_1);

            _16750_2_Cal_1.SetMainForm(mf, tv);
            _16750_2_Cal_1.Visible = false;
            panel1.Controls.Add(_16750_2_Cal_1);

            _7637_2_Test_1.SetMainForm(mf, tv);
            _7637_2_Test_1.Visible = false;
            panel1.Controls.Add(_7637_2_Test_1);

            _7637_2_Cal_1.SetMainForm(mf, tv);
            _7637_2_Cal_1.Visible = false;
            panel1.Controls.Add(_7637_2_Cal_1);

            _7637_3_CCC_Test_1.SetMainForm(mf, tv);
            _7637_3_CCC_Test_1.Visible = false;
            panel1.Controls.Add(_7637_3_CCC_Test_1);

            _7637_3_CCC_Cal_1.SetMainForm(mf, tv);
            _7637_3_CCC_Cal_1.Visible = false;
            panel1.Controls.Add(_7637_3_CCC_Cal_1);

            _7637_3_ICC_Test_1.SetMainForm(mf, tv);
            _7637_3_ICC_Test_1.Visible = false;
            panel1.Controls.Add(_7637_3_ICC_Test_1);

            _7637_3_ICC_Cal_1.SetMainForm(mf, tv);
            _7637_3_ICC_Cal_1.Visible = false;
            panel1.Controls.Add(_7637_3_ICC_Cal_1);

            _7637_3_DCC_Test_1.SetMainForm(mf, tv);
            _7637_3_DCC_Test_1.Visible = false;
            panel1.Controls.Add(_7637_3_DCC_Test_1);

            _7637_3_DCC_Cal_1.SetMainForm(mf, tv);
            _7637_3_DCC_Cal_1.Visible = false;
            panel1.Controls.Add(_7637_3_DCC_Cal_1);

            _PFS_1_Test_1.SetMainForm(mf, tv);
            _PFS_1_Test_1.Visible = false;
            panel1.Controls.Add(_PFS_1_Test_1);

            _PBZ_1_Test_1.SetMainForm(mf, tv);
            _PBZ_1_Test_1.Visible = false;
            panel1.Controls.Add(_PBZ_1_Test_1);

        }

        private void cbxHwSetups_SelectedIndexChanged(object sender, EventArgs e)
        {
            _16750_2_Test_1.Visible = false;
            _16750_2_Cal_1.Visible = false;
            _7637_2_Test_1.Visible = false;
            _7637_2_Cal_1.Visible = false;
            _7637_3_CCC_Test_1.Visible = false;
            _7637_3_CCC_Cal_1.Visible = false;
            _7637_3_ICC_Test_1.Visible = false;
            _7637_3_ICC_Cal_1.Visible = false;
            _7637_3_DCC_Test_1.Visible = false;
            _7637_3_DCC_Cal_1.Visible = false;
            _PFS_1_Test_1.Visible = false;
            _PBZ_1_Test_1.Visible = false; 
 
            if (cbxHwSetups.Text == "_16750_2_Test")
            {
                _16750_2_Test_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_16750_2_Cal")
            {
                _16750_2_Cal_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_2_Test")
            {
                _7637_2_Test_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_2_Cal")
            {
                _7637_2_Cal_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_3_CCC_Test")
            {
                _7637_3_CCC_Test_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_3_CCC_Cal")
            {
                _7637_3_CCC_Cal_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_3_ICC_Test")
            {
                _7637_3_ICC_Test_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_3_ICC_Cal")
            {
                _7637_3_ICC_Cal_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_3_DCC_Test")
            {
                _7637_3_DCC_Test_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_7637_3_DCC_Cal")
            {
                _7637_3_DCC_Cal_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_PFS_1_Test")
            {
                _PFS_1_Test_1.Visible = true;
            }
            else if (cbxHwSetups.Text == "_PBZ_1_Test")
            {
                _PBZ_1_Test_1.Visible = true;
            }
        }

        public string GetCalHint(string tmplName)
        {
            if (tmplName == "_16750_2_Cal")
            {
                return "Please connect 2Ω resistance or empty load!";
            }
            else if (tmplName == "_7637_2_Cal")
            {
                return "";
            }
            else if (tmplName == "_7637_3_CCC_Cal")
            {
                return "";
            }
            else if (tmplName == "_7637_3_ICC_Cal")
            {
                return "";
            }
            else if (tmplName == "_7637_3_DCC_Cal")
            {
                return "";
            }
            return "";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void HardwareSetupForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AddHardwareSetup();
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

        public void AddHardwareSetup()
        {
            string xmlFileName = MainForm.strHardwareSetupFileName;
            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", "HwSetup");

            XmlElement xe2 = xmlDoc.CreateElement("_16750_2_Test");
            _16750_2_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_16750_2_Cal");
            _16750_2_Cal_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_2_Test");
            _7637_2_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_2_Cal");
            _7637_2_Cal_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_3_CCC_Test");
            _7637_3_CCC_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_3_CCC_Cal");
            _7637_3_CCC_Cal_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_3_ICC_Test");
            _7637_3_ICC_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_3_ICC_Cal");
            _7637_3_ICC_Cal_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_3_DCC_Test");
            _7637_3_DCC_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_7637_3_DCC_Cal");
            _7637_3_DCC_Cal_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_PFS_1_Test");
            _PFS_1_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_PBZ_1_Test");
            _PBZ_1_Test_1.AddSetup1(xmlDoc, xe2);
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);
        }

        string m_strRoot = "HARDWARE";
        string m_strNode = "HARDWAREINFO";
        public void LoadHardwareSetup(string tmplName)
        {
            SelectIdx(tmplName);

            string xmlFileName = MainForm.strHardwareSetupFileName; 
            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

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

                        if (xe_1.Name == "_16750_2_Test")
                        {
                            _16750_2_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_16750_2_Cal")
                        {
                            _16750_2_Cal_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_2_Test")
                        {
                            _7637_2_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_2_Cal")
                        {
                            _7637_2_Cal_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_3_CCC_Test")
                        {
                            _7637_3_CCC_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_3_CCC_Cal")
                        {
                            _7637_3_CCC_Cal_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_3_ICC_Test")
                        {
                            _7637_3_ICC_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_3_ICC_Cal")
                        {
                            _7637_3_ICC_Cal_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_3_DCC_Test")
                        {
                            _7637_3_DCC_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_7637_3_DCC_Cal")
                        {
                            _7637_3_DCC_Cal_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_PFS_1_Test")
                        {
                            _PFS_1_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "_PBZ_1_Test")
                        {
                            _PBZ_1_Test_1.LoadSetup1(nls_1);
                            continue;
                        }
                        if (xe_1.Name == "CURRENTSETUP")
                        {
                            cbxHwSetups.Text = xe_1.InnerText;
                            continue;
                        }
                    }
                }
            }
        }

        public void SelectIdx(string tmplName)
        {
            if (tmplName == "")
            {
                cbxHwSetups.SelectedIndex = 0;
                return;
            }

            for (int i = 0; i < cbxHwSetups.Items.Count; i++)
            {
                if (cbxHwSetups.Items[i].ToString() == tmplName)
                {
                    cbxHwSetups.SelectedIndex = i;
                    break;
                }
            }
        }

        private void ExportImage(string tmplName)
        {
            string strFileName = MainForm.strHardwareSetupDir + "\\" + tmplName + ".png";
            System.Drawing.Bitmap bitMap = new Bitmap( panel1.Width, panel1.Height );
            System.Drawing.Rectangle rect = new Rectangle( 0, 0, panel1.Width, panel1.Height );
            panel1.DrawToBitmap(bitMap, rect);
            bitMap.Save(strFileName);
        }

        public void ExportImage()
        {
            ExportImage("D:\\1.png");
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportImage();
        }

        public _16750_2_Cali Get_16750_2_Cal()
        {
            return _16750_2_Cal_1;
        }

        public _16750_2_Test Get_16750_2_Test()
        {
            return _16750_2_Test_1;
        }

        public _7637_2_Cali Get_7637_2_Cal()
        {
            return _7637_2_Cal_1;
        }

        public _7637_2_Test Get_7637_2_Test()
        {
            return _7637_2_Test_1;
        }

        public _7637_3_CCC_Cali Get_7637_3_CCC_Cal()
        {
            return _7637_3_CCC_Cal_1;
        }

        public _7637_3_CCC_Test Get_7637_3_CCC_Test()
        {
            return _7637_3_CCC_Test_1;
        }

        public _7637_3_ICC_Cali Get_7637_3_ICC_Cal()
        {
            return _7637_3_ICC_Cal_1;
        }

        public _7637_3_ICC_Test Get_7637_3_ICC_Test()
        {
            return _7637_3_ICC_Test_1;
        }

        public _7637_3_DCC_Cali Get_7637_3_DCC_Cal()
        {
            return _7637_3_DCC_Cal_1;
        }

        public _7637_3_DCC_Test Get_7637_3_DCC_Test()
        {
            return _7637_3_DCC_Test_1;
        }

        public _PFS_1_Test Get_PFS_1_Test()
        {
            return _PFS_1_Test_1;
        }

        public _PBZ_1_Test Get_PBZ_1_Test()
        {
            return _PBZ_1_Test_1;
        }

    }
}
