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
using System.Collections;

namespace LFILAB.HwSetup
{
    public partial class _16750_2_Test : UserControl
    {
        MainForm m_mf;
        TreeView m_tv;

        public _16750_2_Test()
        {
            InitializeComponent();
            btnSG.Tag = "";
            btnAmp.Tag = "";
            btnVoltageProbe.Tag = "";
            btnVoltageOsc.Tag = "";
            btnCurrentOsc.Tag = "";
            btnTmprChamber.Tag = "";
        }

        public void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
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
                btnAmp.Text = Path.GetFileName(tmpl);
                btnAmp.Tag = Path.GetDirectoryName(tmpl);
            }
        }

        private void picAmplfier_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName( btnAmp );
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
                btnVoltageProbe.Text = Path.GetFileName(tmpl);
                btnVoltageProbe.Tag = Path.GetDirectoryName(tmpl);
            }
        }

        private void picVoltageProbe_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnVoltageProbe);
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
            ArrayList al = new ArrayList();
            al.Add( MainForm.strOcsilloscopeName );
            al.Add( MainForm.strVoltageMeterName );
            OpenDeviceForm openDevicForm1 = new OpenDeviceForm( MainForm.strDeviceDir, 
                                            GetTmplName( btnVoltageOsc), MainForm.strOcsilloscopeSuffix, al );
            if (openDevicForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openDevicForm1.m_strTmplName;
                btnVoltageOsc.Tag = Path.GetDirectoryName(tmpl);
                btnVoltageOsc.Text = Path.GetFileName(tmpl);
            }
        }

        private void picOscilloscope_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnVoltageOsc);
            if (tmpl.StartsWith(MainForm.strOcsilloscopeName))
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strOcsilloscopeName + "\\");
                TreeNode tn = Utils.FindLeaf(MainForm.strOcsilloscopeDir, tnRoot, tmpl_1 );
                if (tn != null)
                {
                    OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
                    of.Edit(tn);
                }

                MonitorIf monIf = GetOscIf_Voltage();
            }
            else if (tmpl.StartsWith(MainForm.strVoltageMeterName))
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageMeterName);
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strVoltageMeterName + "\\");
                TreeNode tn = Utils.FindLeaf(MainForm.strVoltageMeterDir, tnRoot, tmpl_1 );
                if (tn != null)
                {
                    VoltageMeterForm vf = m_mf.GetVoltageMeterForm();
                    vf.Edit(tn);
                }
            }
        }

        private void SetTmpl(Button btn, string text)
        {
            if (text.Contains('\\'))
            {
                btn.Tag = Path.GetDirectoryName(text);

                btn.Text = Path.GetFileName(text);
            }
            else
            {
                btn.Tag = "";

                btn.Text = text;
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
                else if (xe.Name == "AMP")
                {
                    SetTmpl(btnAmp, xe.InnerText);
                }
                else if (xe.Name == "VP")
                {
                    SetTmpl(btnVoltageProbe, xe.InnerText);
                }
                else if (xe.Name == "VOSC")
                {
                    SetTmpl(btnVoltageOsc, xe.InnerText);
                }
                else if (xe.Name == "CP")
                {
                    SetTmpl(btnCurrentProbe, xe.InnerText);
                }
                else if (xe.Name == "COSC")
                {
                    SetTmpl(btnCurrentOsc, xe.InnerText);
                }
                else if (xe.Name == "WARMBOX")
                {
                    SetTmpl(btnTmprChamber, xe.InnerText);
                }
            }
        }

        public void AddSetup1(XmlDocument xmlDoc, XmlElement xe2)
        {
            XmlElement xe3 = xmlDoc.CreateElement("SG");
            xe3.InnerText = GetTmplName(btnSG);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("AMP");
            xe3.InnerText = GetTmplName(btnAmp);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("CP");
            xe3.InnerText = GetTmplName(btnCurrentProbe);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("VP");
            xe3.InnerText = GetTmplName(btnVoltageProbe);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("VOSC");
            xe3.InnerText = GetTmplName(btnVoltageOsc);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("COSC");
            xe3.InnerText = GetTmplName(btnCurrentOsc);
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("WARMBOX");
            xe3.InnerText = GetTmplName(btnTmprChamber);
            xe2.AppendChild(xe3);
        }

        public structComm GetSGCommParms()
        {
            structComm st = new structComm();
            SignalGeneratorForm sg = m_mf.GetSignalGeneratorForm();
            sg.LoadSignalGenerator(GetTmplName(btnSG));
            sg.GetCommParms(ref st);
            return st;
        }

        public structComm GetAmpCommParms()
        {
            structComm st = new structComm();
            AmplifierForm af = m_mf.GetAmplifierForm();
            af.LoadAmplifier(GetTmplName(btnAmp));
            af.GetCommParms(ref st);
            return st;
        }

        private void btnCurrentProbe_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strCurrentProbeDir, "", MainForm.strCurrentProbeSuffix); //GetTmplName(btnCurrentProbe)
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                SetTmpl(btnCurrentProbe, openForm1.m_strTmplName);
            }
        }

        private void picCurrentProbe_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnCurrentProbe);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strCurrentProbeName);
            TreeNode tn = Utils.FindLeaf(MainForm.strCurrentProbeDir, tnRoot, tmpl);
            if (tn != null)
            {
                CurrentProbeForm cpf = m_mf.GetCurrentProbeForm();
                cpf.Edit(tn);
            }
        }

        private void btnOsc1_Click(object sender, EventArgs e)
        {
            ArrayList al = new ArrayList();
            al.Add(MainForm.strOcsilloscopeName);
            al.Add(MainForm.strVoltageMeterName);
            OpenDeviceForm openDeviceForm1 = new OpenDeviceForm(MainForm.strDeviceDir, "", MainForm.strDeviceSuffix, al);
            if (openDeviceForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openDeviceForm1.m_strTmplName;
                btnCurrentOsc.Tag = Path.GetDirectoryName(tmpl);
                btnCurrentOsc.Text = Path.GetFileName(tmpl);
            }
        }

        private void picOsc_1_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnCurrentOsc);
            if (tmpl.StartsWith(MainForm.strOcsilloscopeName))
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strOcsilloscopeName + "\\");
                TreeNode tn = Utils.FindLeaf(MainForm.strOcsilloscopeDir, tnRoot, tmpl_1);
                if (tn != null)
                {
                    OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
                    of.Edit(tn);
                }
            }
            else if (tmpl.StartsWith(MainForm.strVoltageMeterName))
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strVoltageMeterName);
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strVoltageMeterName + "\\");
                TreeNode tn = Utils.FindLeaf(MainForm.strVoltageMeterDir, tnRoot, tmpl_1);
                if (tn != null)
                {
                    VoltageMeterForm vf = m_mf.GetVoltageMeterForm();
                    vf.Edit(tn);
                }
            }
        }

        public SgIf GetSGIf()
        {
            structComm st = new structComm();
            SignalGeneratorForm sg = m_mf.GetSignalGeneratorForm();
            sg.LoadSignalGenerator(GetTmplName(btnSG));
            sg.GetCommParms(ref st);
            SgIf sgIf = Drivers.LoadSGDriver(st);
            if (sgIf == null || !sgIf.Online())
            {
                MessageBox.Show(btnSG.Text + " not online!");
                return null;
            }
            return sgIf;
        }

        public bool IsAmpHighZ()
        {
            AmplifierForm af = m_mf.GetAmplifierForm();
            af.LoadAmplifier(GetTmplName(btnAmp));
            structComm st = new structComm();
            af.GetCommParms(ref st);
            return st.bHighZ;
        }

        public structComm GetCurrentProbeParms()
        {
            CurrentProbeForm cpf = m_mf.GetCurrentProbeForm();
            cpf.LoadCurrentProbe(GetTmplName(btnCurrentProbe));
            structComm st = new structComm();
            cpf.GetCommParms(ref st);
            return st;
        }

        public double GetVoltageProbeFactor()
        {
            VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
            vpf.LoadVoltageProbe(GetTmplName(btnVoltageProbe));
            structComm st = new structComm();
            vpf.GetCommParms(ref st);
            return st.stVoltageProbe.dScale;
        }

        public bool IsVoltageProbeHighZ()
        {
            VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
            vpf.LoadVoltageProbe(GetTmplName(btnVoltageProbe));
            structComm st = new structComm();
            vpf.GetCommParms(ref st);
            return st.bHighZ;
        }

        public string GetVoltageProbeCoupleMode()
        {
            VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
            vpf.LoadVoltageProbe(GetTmplName(btnVoltageProbe));
            structComm st = new structComm();
            vpf.GetCommParms(ref st);
            return st.stVoltageProbe.strCoupleMode;
        }

        public MonitorIf GetOscIf_Voltage()
        {
            string tmpl = GetTmplName(btnVoltageOsc);
            MonitorIf monIf = null;
            if (tmpl.StartsWith(MainForm.strOcsilloscopeName))
            {
                OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strOcsilloscopeName + "\\");
                osc.LoadOcsilloscope(tmpl_1);
                structComm st = new structComm();
                osc.GetCommParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(btnVoltageOsc.Text + " not online!");
                    return null;
                }
            }
            else if (tmpl.StartsWith(MainForm.strVoltageMeterName))
            {
                VoltageMeterForm vm = m_mf.GetVoltageMeterForm();
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strVoltageMeterName + "\\");
                vm.LoadVoltageMeter(tmpl);
                structComm st = new structComm();
                vm.GetCommParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(btnVoltageOsc.Text + " not online!");
                    return null;
                }
            }
            return monIf;
        }

        public int GetOscInternalPort_Voltage()
        {
            OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
            osc.LoadOcsilloscope(GetTmplName(btnVoltageOsc));
            structComm st = new structComm();
            osc.GetCommParms(ref st);
            return st.iInternalPort;
        }

        public MonitorIf GetOscIf_Current()
        {
            string tmpl = GetTmplName(btnCurrentOsc);
            MonitorIf monIf = null;
            if (tmpl.StartsWith(MainForm.strOcsilloscopeName))
            {
                OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strOcsilloscopeName + "\\");
                osc.LoadOcsilloscope(tmpl_1);
                structComm st = new structComm();
                osc.GetCommParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(btnCurrentOsc.Text + " not online!");
                    return null;
                }
            }
            else if (tmpl.StartsWith(MainForm.strVoltageMeterName))
            {
                VoltageMeterForm vm = m_mf.GetVoltageMeterForm();
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strVoltageMeterName + "\\");
                vm.LoadVoltageMeter(tmpl_1);
                structComm st = new structComm();
                vm.GetCommParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(btnCurrentOsc.Text + " not online!");
                    return null;
                }
            }
            return monIf;
        }

        public int GetOscInternalPort_Current()
        {
            OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
            osc.LoadOcsilloscope(GetTmplName(btnCurrentOsc));
            structComm st = new structComm();
            osc.GetCommParms(ref st);
            return st.iInternalPort;
        }

        public double GetCaptureProbeFactor()
        {
            VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
            vpf.LoadVoltageProbe(GetTmplName(btnVoltageProbe));
            structComm st = new structComm();
            vpf.GetCommParms(ref st);
            return st.stVoltageProbe.dScale;
        }

        public bool IsCaptureProbeHighZ()
        {
            VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
            vpf.LoadVoltageProbe(GetTmplName(btnVoltageProbe));
            structComm st = new structComm();
            vpf.GetCommParms(ref st);
            return st.bHighZ;
        }

        public string GetCaptureProbeCoupleMode()
        {
            VoltageProbeForm vpf = m_mf.GetVoltageProbeForm();
            vpf.LoadVoltageProbe(GetTmplName(btnVoltageProbe));
            structComm st = new structComm();
            vpf.GetCommParms(ref st);
            return st.stVoltageProbe.strCoupleMode;
        }

        public MonitorIf GetOscIf_Capture()
        {
            string tmpl = GetTmplName(btnVoltageOsc);
            MonitorIf monIf = null;
            if (tmpl.StartsWith(MainForm.strOcsilloscopeName))
            {
                OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strOcsilloscopeName + "\\");
                osc.LoadOcsilloscope(tmpl_1);
                structComm st = new structComm();
                osc.GetCommParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(btnVoltageOsc.Text + " not online!");
                    return null;
                }
            }
            else if (tmpl.StartsWith(MainForm.strVoltageMeterName))
            {
                VoltageMeterForm vm = m_mf.GetVoltageMeterForm();
                string tmpl_1 = Utils.TrimStart(tmpl, MainForm.strVoltageMeterName + "\\");
                vm.LoadVoltageMeter(tmpl);
                structComm st = new structComm();
                vm.GetCommParms(ref st);
                monIf = Drivers.LoadMonitorDriver(ref st);
                if (monIf == null || monIf.Online() != "")
                {
                    MessageBox.Show(btnVoltageOsc.Text + " not online!");
                    return null;
                }
            }
            return monIf;
        }

        public int GetOscInternalPort_Capture()
        {
            OcsilloscopeForm osc = m_mf.GetOscilloscopeForm();
            osc.LoadOcsilloscope(GetTmplName(btnVoltageOsc));
            structComm st = new structComm();
            osc.GetCommParms(ref st);
            return st.iInternalPort;
        }

        public TmprChamberIf GetTmprChamberIf()
        {
            if (!GetTmplName(btnTmprChamber).Contains("none"))
            {
                structComm st = new structComm();
                WarmBoxForm wbf = m_mf.GetWarmBoxForm();
                wbf.LoadWarmBox(GetTmplName(btnTmprChamber));
                wbf.GetCommParms(ref st);

                TmprChamberIf tmprIf = Drivers.LoadTmprChamberDriver(st);
                if (tmprIf == null || !tmprIf.Online())
                {
                    MessageBox.Show(btnTmprChamber.Text + " not online!");
                    return null;
                }
                return tmprIf;
            }
            else
                return null;
        }

        private void picTmprChamber_Click(object sender, EventArgs e)
        {
            string tmpl = GetTmplName(btnTmprChamber);
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strWarmBoxName);
            TreeNode tn = Utils.FindLeaf(MainForm.strWarmBoxDir, tnRoot, tmpl);
            if (tn != null)
            {
                WarmBoxForm wbf = m_mf.GetWarmBoxForm();
                wbf.Edit(tn);
            }
        }

        private void btnTmprChamber_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strWarmBoxDir, "", MainForm.strWarmBoxSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                string tmpl = openForm1.m_strTmplName;
                btnTmprChamber.Tag = Path.GetDirectoryName(tmpl);
                btnTmprChamber.Text = Path.GetFileName(tmpl);
            }
        }
    }
}
