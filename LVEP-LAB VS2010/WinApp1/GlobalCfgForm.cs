using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using LFILAB.Devices;
using DriverIf;

namespace LFILAB
{
    public partial class GlobalCfgForm : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        string fileName = MainForm.m_DataDir + "\\GlobalCfg.cfg";

        public GlobalCfgForm(MainForm mf, TreeView tv )
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter(fileName, false);
            sw.WriteLine("SG=" + tbSG.Text);
            sw.WriteLine("SCILLOSCOPE=" + tbOscilloscope.Text);
            sw.WriteLine("POWERSG=" + tbPowerSG.Text);
            sw.WriteLine("MONITORSG=" + tbmonitor.Text);
            sw.WriteLine("SG7637=" + tb7637.Text);
            sw.WriteLine("POWERSGPORT=" + nudInternalPort.Value.ToString());
            sw.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnOpenSG_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSignalGeneratorDir, tbSG.Text, MainForm.strSignalGeneratorSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbSG.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewSG_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strSignalGeneratorName);
            TreeNode tn = Utils.FindLeaf(MainForm.strSignalGeneratorDir, tnRoot, tbSG.Text);
            if (tn != null)
            {
                SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
                sgf.Edit(tn);
            }
        }

        private void btnOpenOscilloscope_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strOcsilloscopeDir, tbOscilloscope.Text, MainForm.strOcsilloscopeSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbOscilloscope.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewOscilloscope_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
            TreeNode tn = Utils.FindLeaf(MainForm.strOcsilloscopeDir, tnRoot, tbOscilloscope.Text);
            if (tn != null)
            {
                OcsilloscopeForm osf = m_mf.GetOscilloscopeForm();
                osf.Edit(tn);
            }
        }

        public void LoadGlobalCfg()
        {
            if( File.Exists( fileName ))
            {
                StreamReader sr = new StreamReader( fileName );
                string text = sr.ReadLine();
                while( text != null )
                {
                    string[] strs = text.Split( '=' );
                    if (strs[0] == "SG")
                        tbSG.Text = strs[1];
                    else if (strs[0] == "SCILLOSCOPE")
                        tbOscilloscope.Text = strs[1];
                    else if (strs[0] == "POWERSG")
                        tbPowerSG.Text = strs[1];
                    else if (strs[0] == "MONITORSG")
                        tbmonitor.Text = strs[1];
                    else if (strs[0] == "SG7637")
                        tb7637.Text = strs[1];
                    else if (strs[0] == "POWERSGPORT")
                        nudInternalPort.Value = Convert.ToDecimal(strs[1]);

                    text = sr.ReadLine();
                }
                sr.Close();
            }
        }

        public string GetSGTmpl()
        {
            return tbSG.Text;
        }
        public string GetSG7637()
        {
            return tb7637.Text;
        }
        public string GetSGPowerTmpl()
        {
            return tbPowerSG.Text;
        }
        public int GetSGPOwerPort()
        {
            return Convert.ToInt32(nudInternalPort.Value);
        }
        public int GetSG7637Port()
        {
            return Convert.ToInt32(nudInternalPort.Value);
        }

        public string GetOscilloscopeTmpl()
        {
            return tbOscilloscope.Text;
        }
        public string GetMonitorTmpl()
        {
            return tbmonitor.Text;
        }

        private void btnOpenPowerSG_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSignalGeneratorDir, tbSG.Text, MainForm.strSignalGeneratorSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbPowerSG.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewPowerSG_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strSignalGeneratorName);
            TreeNode tn = Utils.FindLeaf(MainForm.strSignalGeneratorDir, tnRoot, tbPowerSG.Text);
            if (tn != null)
            {
                SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
                sgf.Edit(tn);
            }

        }

        private void btnOpenmonitor_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSignalGeneratorDir, tbmonitor.Text,MainForm.strSignalGeneratorSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbmonitor.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewMonitor_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strSignalGeneratorName);
            TreeNode tn = Utils.FindLeaf(MainForm.strSignalGeneratorDir, tnRoot, tbmonitor.Text);
            if (tn != null)
            {
                SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
                sgf.Edit(tn);
            }
        }

        private void btn7637_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSignalGeneratorDir, tb7637.Text, MainForm.strSignalGeneratorSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tb7637.Text = openForm1.m_strTmplName;
            }
        }

        private void btn_v7637_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strSignalGeneratorName);
            TreeNode tn = Utils.FindLeaf(MainForm.strSignalGeneratorDir, tnRoot, tb7637.Text);
            if (tn != null)
            {
                SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
                sgf.Edit(tn);
            }
        }
    }
}