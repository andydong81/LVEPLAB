using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using LFILAB;
using LFILAB.Devices;
using System.Xml;
using DriverIf;

namespace LFILAB.HwSetup
{
    public partial class PowerSupply : Form
    {
        MainForm m_mf;
        TreeView m_tv;

        public PowerSupply()
        {
            InitializeComponent();
            btnSG.Tag = "";
            btnAmp1.Tag = "";
            btnAmp2.Tag = "";
            btnVP.Tag = "";
            btnOsc.Tag = "";
            btn7637_2.Tag = "";
        }

        public void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;

            this.MdiParent = mf;
        }

        private string GetTmplName(Button btn)
        {
            string dir = btn.Tag.ToString();
            string tmpl = btn.Text;
            if (dir != "")
                tmpl = dir + "\\" + tmpl;

            return tmpl;
        }

        private void btnSG_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSignalGeneratorDir, "", MainForm.strDeviceSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openForm1.m_strTmplName;
                btnSG.Tag = Path.GetDirectoryName(tmpl);
                btnSG.Text = Path.GetFileName(tmpl);
            }
        }

        private void picSignalGenerator_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnSG);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strSignalGeneratorName);
            TreeNode tn = Utils.FindLeaf(MainForm.strSignalGeneratorDir, tnRoot, tmpl);
            if (tn != null)
            {
                SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
                sgf.Edit(tn);
            }
        }

        private void btnAmp_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strAmplifierDir, "", MainForm.strDeviceSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openForm1.m_strTmplName;
                btnAmp1.Text = Path.GetFileName(tmpl);
                btnAmp1.Tag = Path.GetDirectoryName(tmpl);
            }
        }

        private void picAmplfier_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName( btnAmp1 );
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);
            TreeNode tn = Utils.FindLeaf(MainForm.strAmplifierDir, tnRoot, tmpl);
            if (tn != null)
            {
                AmplifierForm af = m_mf.GetAmplifierForm();
                af.Edit(tn);
            }
        }

        private void btnVoltageProbe_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strVoltageProbeDir, "", MainForm.strDeviceSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openForm1.m_strTmplName;
                btnVP.Text = Path.GetFileName(tmpl);
                btnVP.Tag = Path.GetDirectoryName(tmpl);
            }
        }

        private void picVoltageProbe_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnAmp1);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageProbeName);
            TreeNode tn = Utils.FindLeaf(MainForm.strVoltageProbeDir, tnRoot, tmpl);
            if (tn != null)
            {
                VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
                vpf.Edit(tn);
            }
        }

        private void btnOsc_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strOcsilloscopeDir, "", MainForm.strDeviceSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openForm1.m_strTmplName;
                btnOsc.Tag = Path.GetDirectoryName(tmpl);
                btnOsc.Text = Path.GetFileName(tmpl);
            }
        }

        private void picOscilloscope_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnOsc);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
            TreeNode tn = Utils.FindLeaf(MainForm.strOcsilloscopeDir, tnRoot, tmpl);
            if (tn != null)
            {
                OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
                of.Edit(tn);
            }
        }

        private void SetTmpl(Button btn, string text)
        {
            if (text.Contains("<none>"))
            {
                btn.Tag = "";
                btn.Text = text;
            }
            else
            {
                btn.Tag = Path.GetDirectoryName(text);
                btn.Text = Path.GetFileName(text);
            }
        }

        public void LoadSetup1(XmlNodeList nls)
        {
            for (int i = 0; i < nls.Count; i++)
            {
                XmlElement xe = (XmlElement)nls.Item(i);
                if (xe.Name == "SG")
                {
                    SetTmpl(btnSG, xe.InnerText);
                }
                else if (xe.Name == "AMP1")
                {
                    SetTmpl(btnAmp1, xe.InnerText);
                }
                else if (xe.Name == "VP")
                {
                    SetTmpl(btnVP, xe.InnerText);
                }
                else if (xe.Name == "OSC")
                {
                    SetTmpl(btnOsc, xe.InnerText);
                }
            }
        }

        public void AddSetup1(XmlDocument xmlDoc, XmlElement xe2)
        {
            XmlElement xe3 = xmlDoc.CreateElement("SG");
            xe3.InnerText = GetTmplName(btnSG);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("AMP");
            xe3.InnerText = GetTmplName(btnAmp1);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("VP");
            xe3.InnerText = GetTmplName(btnVP);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("OSC");
            xe3.InnerText = GetTmplName(btnOsc);
            xe2.AppendChild(xe3);
        }

        private void btnAmp2_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strAmplifierDir, GetTmplName(btnAmp2), MainForm.strAmplifierSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                btnAmp2.Tag = Path.GetDirectoryName(openForm1.m_strTmplName);
                btnAmp2.Text = Path.GetFileName(openForm1.m_strTmplName);
            }
        }

        private void picAmp2_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnAmp2);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strAmplifierName);
            TreeNode tn = Utils.FindLeaf(MainForm.strAmplifierDir, tnRoot, tmpl);
            if (tn != null)
            {
                AmplifierForm af = m_mf.GetAmplifierForm();
                af.Edit(tn);
            }
        }

        private void btn7637_2_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strSignalGeneratorDir, GetTmplName(btn7637_2), MainForm.strSignalGeneratorSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                btn7637_2.Tag = Path.GetDirectoryName(openForm1.m_strTmplName);
                btn7637_2.Text = Path.GetFileName(openForm1.m_strTmplName);
            }
        }

        private void pic7637_2_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btn7637_2);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strSignalGeneratorName);
            TreeNode tn = Utils.FindLeaf(MainForm.strSignalGeneratorDir, tnRoot, tmpl);
            if (tn != null)
            {
                SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
                sgf.Edit(tn);
            }
        }

        private SgIf LoadSG( string tmpl )
        {
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            sgf.LoadSignalGenerator(tmpl);
            structComm st = new structComm();
            sgf.GetCommParms(ref st);
            SgIf sgIf = Drivers.LoadSGDriver(st);
            if (sgIf != null && sgIf.Online())
            {
                return sgIf;
            }
            else
            {
                MessageBox.Show(tmpl + " not online!");
                return null;
            }
        }

        public bool IsSg3020()
        {
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            sgf.LoadSignalGenerator(GetTmplName(btnSG));
            structComm st = new structComm();
            sgf.GetCommParms(ref st);
            SgIf sgIf = Drivers.LoadSGDriver(st);
            if (sgIf != null && sgIf.GetMyName() == "ESC3020")
            {
                return true;
            }
            return false;
        }

        private void btnPowerOn1_Click(object sender, EventArgs e)
        {
            SgIf sgIf = LoadSG(GetTmplName(btnSG));
            if (sgIf == null)
            {
                return;
            }
            AmplifierForm afm = m_mf.GetAmplifierForm();
            afm.LoadAmplifier(GetTmplName(btnAmp1));
            structComm st1 = new structComm();
            afm.GetCommParms(ref st1);

            if (st1.bHighZ)
                sgIf.SetImpedence(1000000);
            else
                sgIf.SetImpedence(50);
            if (btnPowerOn1.Text.Contains("On"))
            {
                double level = Convert.ToDouble(nudPowerSupply1.Value / nudAmp1Factor.Value);
                sgIf.SetDCOffset(level);
                sgIf.PowerOn();
                btnPowerOn1.Text = "Power Off";
                pnl1.BackColor = Color.LimeGreen;
            }
            else
            {
                sgIf.PowerOff();
                btnPowerOn1.Text = "Power On";
                pnl1.BackColor = Color.DarkGray;
            }

            if (!btn7637_2.Text.Contains("<none>"))
            {
                sgIf = LoadSG(GetTmplName(btn7637_2));
                if (sgIf == null)
                {
                    return;
                }
                else
                    sgIf.PowerOn();
            }
        }

        private void btnPowerOn2_Click(object sender, EventArgs e)
        {
            SgIf sgIf = LoadSG(GetTmplName(btnSG));
            if (sgIf == null)
            {
                return;
            }
            AmplifierForm afm = m_mf.GetAmplifierForm();
            afm.LoadAmplifier(GetTmplName(btnAmp2));
            structComm st1 = new structComm();
            afm.GetCommParms(ref st1);

            if (st1.bHighZ)
                sgIf.SetImpedence_Port2(1000000);
            else
                sgIf.SetImpedence_Port2(50);
            if (btnPowerOn2.Text.Contains("On"))
            {
                double level = Convert.ToDouble(nudPowerSupply1.Value / nudAmp2Factor.Value);
                sgIf.SetDCOffset_Port2(level);
                sgIf.PowerOn_Port2();
                btnPowerOn2.Text = "Power Off";
                pnl2.BackColor = Color.LimeGreen;
            }
            else
            {
                sgIf.PowerOff_Port2();
                btnPowerOn2.Text = "Power On";
                pnl2.BackColor = Color.DarkGray;
            }
        }

        private MonitorIf LoadOsc()
        {
            OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
            osc.LoadOcsilloscope(GetTmplName(btnOsc));
            structComm st = new structComm();
            MonitorIf monIf = Drivers.LoadMonitorDriver(ref st);
            if (monIf == null || monIf.Online() != "")
            {
                monIf = null;
                MessageBox.Show(btnOsc.Text + " not online!");
            }
            return monIf;
        }

        private void btnCal_Click(object sender, EventArgs e)
        {
            SgIf sgIf = LoadSG(GetTmplName(btnSG));
            if (sgIf == null)
                return;

            MonitorIf monIf = LoadOsc();
            if (monIf == null)
                return;
        }

        public void Save(string strFileName)
        {
            StreamWriter sw = new StreamWriter(strFileName);
            sw.WriteLine("SG=" + GetTmplName(btnSG));
            sw.WriteLine("7637-2=" + GetTmplName(btn7637_2));
            sw.WriteLine("AMP1=" + GetTmplName(btnAmp1));
            sw.WriteLine("AMP2=" + GetTmplName(btnAmp2));
            sw.WriteLine("OSC=" + GetTmplName(btnOsc));
            sw.WriteLine("VP=" + GetTmplName(btnVP));
            sw.WriteLine("POWERSUPPLY1=" + nudPowerSupply1.Value.ToString());
            sw.WriteLine("POWERSUPPLY2=" + nudPowerSupply2.Value.ToString());
            sw.WriteLine("AMP1FACTOR=" + nudAmp1Factor.Value.ToString());
            sw.WriteLine("AMP2FACTOR=" + nudAmp2Factor.Value.ToString());
            sw.Close();
        }

        public void LoadCfg()
        {
            string strFileName = MainForm.m_DataDir + "\\" + MainForm.strPowerSupplyConfigFileName;
            if (File.Exists(strFileName))
            {
                StreamReader sr = new StreamReader(strFileName);
                string text = sr.ReadLine();
                while (text != null)
                {
                    string[] strs = text.Split('=');
                    switch (strs[0])
                    {
                        case "SG":
                            SetTmpl(btnSG, strs[1]);
                            break;
                        case "7637-2":
                            SetTmpl(btn7637_2, strs[1]);
                            break;
                        case "AMP1":
                            SetTmpl(btnAmp1, strs[1]);
                            break;
                        case "AMP2":
                            SetTmpl(btnAmp2, strs[1]);
                            break;
                        case "OSC":
                            SetTmpl(btnOsc, strs[1]);
                            break;
                        case "VP":
                            SetTmpl(btnVP, strs[1]);
                            break;
                        case "POWERSUPPLY1":
                            nudPowerSupply1.Value = Convert.ToDecimal(strs[1]);
                            break;
                        case "POWERSUPPLY2":
                            nudPowerSupply2.Value = Convert.ToDecimal(strs[1]);
                            break;
                        case "AMP1FACTOR":
                            nudAmp1Factor.Value = Convert.ToDecimal(strs[1]);
                            break;
                        case "AMP2FACTOR":
                            nudAmp2Factor.Value = Convert.ToDecimal(strs[1]);
                            break;
                        default:
                            break;
                    }

                    text = sr.ReadLine();
                }
                sr.Close();
            }
        }

        private void PowerSupply_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string strFileName = MainForm.m_DataDir + "\\" + MainForm.strPowerSupplyConfigFileName;
            Save(strFileName);
            this.Hide();
        }

        public void SetVol(double dV)
        {
            SgIf sgIf = LoadSG(GetTmplName(btnSG));
            if (sgIf != null)
            {
                double level = dV / Convert.ToDouble( nudAmp1Factor.Value);
                sgIf.SetDCOffset(level);
            }
        }

        private void btnSetPower1_Click(object sender, EventArgs e)
        {
            SgIf sgIf = LoadSG(GetTmplName(btnSG));
            if (sgIf != null)
            {
                double level = Convert.ToDouble( nudPowerSupply1.Value / nudAmp1Factor.Value );
                sgIf.SetDCOffset(level);
                sgIf.PowerOn();

            }
        }
        private void btnSetPower2_Click(object sender, EventArgs e)
        {
            SgIf sgIf = LoadSG(GetTmplName(btnSG));
            if (sgIf != null)
            {
                double level = Convert.ToDouble(nudPowerSupply2.Value / nudAmp2Factor.Value);
                sgIf.SetDCOffset_Port2(level);
                sgIf.PowerOn();
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btn7637_2.Tag = "";
            btn7637_2.Text = "<none>";
        }

        public double GetPowerSupplyVoltage()
        {
            return Convert.ToDouble(nudPowerSupply1.Value);
        }

        public double GetAmpFactor()
        {
            return Convert.ToDouble(nudAmp1Factor.Value);
        }
    }
}
