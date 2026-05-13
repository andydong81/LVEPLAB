using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using LFILAB;
using DriverIf;

namespace LFILAB.Devices
{
    public partial class RemoteCtrl : UserControl
    {
        string strDevice = "";
        TreeView m_tv;
        MainForm m_mf;

        public RemoteCtrl( )
        {
            InitializeComponent();
        }

        public void DisableDriver()
        {
            gbDriver.Visible = false;
        }

        public void SetDevice(string device)
        {
            strDevice = device;
        }

        public void SetTreeView(MainForm mf,TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
        }

        public void AddDrivers(string[] strs)
        {
            cbxDriver.Items.Clear();
            for (int i = 0; i < strs.Length; i++)
                cbxDriver.Items.Add(strs[i]);
        }

        bool bRestore = false;
        string drivername = "";
        public void GetCommParms(ref structComm st)
        {
            st.bGPIB = rbGPIB.Checked;
            st.strGPIBAddr = cbxGpibBus.Text + "/" + nudGpibAddr.Value.ToString();
            st.bLAN = rbLAN.Checked;
            st.strLANAddr = "LAN/" + tbLAN.Text;
            st.bSerial = rbRS232.Checked;
            st.strComNumber = cbxCOMPort.Text;
            st.iBaudRate = Convert.ToInt32(cbxBaudRate.Text);
            st.iDataBits = Convert.ToInt32(nudDataBit.Value);
            st.strParity = cbxParity.Text;
            st.strStopBit = cbxStopBit.Text;
            st.strFlowCtrl = cbxFlowCtrl.Text;
            st.bNone = !(rbGPIB.Checked || rbLAN.Checked || rbRS232.Checked || rbUSB.Checked);
            if (bRestore)
                st.strDriverName = drivername;
            else
            {
                if (rbInner.Checked)
                    st.strDriverName = cbxDriver.Text;
            }
            st.iInternalPort = Convert.ToInt32(nudInternalPort.Value);
            if (st.bNone)
                st.bExist = false;
            else
                st.bExist = true;
            st.bCustom = rbCustom.Checked;
            st.bUSB = rbUSB.Checked;
            st.strUSBVid = tbVid.Text;
            st.strUSBPid = tbPid.Text;
        }

        public void AddRemoteCtrl(XmlDocument xmlDoc, XmlElement xe2)
        {
            XmlElement xe3 = xmlDoc.CreateElement("GPIB");
            xe3.InnerText = rbGPIB.Checked ? "true" : "false";
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("GPIBBUS");
            xe3.InnerText = cbxGpibBus.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("GPIBADDR");
            xe3.InnerText = nudGpibAddr.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("LAN");
            xe3.InnerText = rbLAN.Checked ? "true" : "false";
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("LANADDR");
            xe3.InnerText = tbLAN.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("RS232");
            xe3.InnerText = rbRS232.Checked ? "true" : "false";
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("PORT");
            xe3.InnerText = cbxCOMPort.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("BAUDRATE");
            xe3.InnerText = cbxBaudRate.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("DATABIT");
            xe3.InnerText = nudDataBit.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("PARITY");
            xe3.InnerText = cbxParity.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("STOPBIT");
            xe3.InnerText = cbxStopBit.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("FLOWCTRL");
            xe3.InnerText = cbxFlowCtrl.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("DRIVER");
            if (rbInner.Checked)
                xe3.InnerText = cbxDriver.Text;
            else
                xe3.InnerText = tbCustomDriver.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("INTERNALPORT");
            xe3.InnerText = nudInternalPort.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("INNER");
            xe3.InnerText = rbInner.Checked ? "true" : "false";
            xe2.AppendChild(xe3);

            xe3 = xmlDoc.CreateElement("USBENABLE");
            xe3.InnerText = rbUSB.Checked ? "true" : "false";
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("USBVID");
            xe3.InnerText = tbVid.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("USBPID");
            xe3.InnerText = tbPid.Text;
            xe2.AppendChild(xe3);
        }

        public void LoadRemote(XmlNodeList nls)
        {
            rbInner.Checked = true;

            for (int i = 0; i < nls.Count; i++)
            {
                XmlElement xe = (XmlElement)nls.Item(i);
                if (xe.Name == "GPIB")
                {
                    rbGPIB.Checked = (xe.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe.Name == "GPIBBUS")
                {
                    cbxGpibBus.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "GPIBADDR")
                {
                    nudGpibAddr.Value = Convert.ToDecimal(xe.InnerText);
                    continue;
                }
                if (xe.Name == "LAN")
                {
                    rbLAN.Checked = (xe.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe.Name == "LANADDR")
                {
                    tbLAN.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "RS232")
                {
                    rbRS232.Checked = (xe.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe.Name == "PORT")
                {
                    cbxCOMPort.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "BAUDRATE")
                {
                    cbxBaudRate.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "DATABIT")
                {
                    nudDataBit.Value = Convert.ToDecimal(xe.InnerText);
                    continue;
                }
                if (xe.Name == "PARITY")
                {
                    cbxParity.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "STOPBIT")
                {
                    cbxStopBit.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "FLOWCTRL")
                {
                    cbxFlowCtrl.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "DRIVER")
                {
                    drivername = xe.InnerText;
                    continue;
                }
                if (xe.Name == "INTERNALPORT")
                {
                    nudInternalPort.Value = Convert.ToDecimal(xe.InnerText);
                    continue;
                }
                if (xe.Name == "INNER")
                {
                    rbInner.Checked = (xe.InnerText == "true") ? true : false;
                    if (rbInner.Checked)
                    {
                        cbxDriver.Text = drivername;
                        tbCustomDriver.Text = "";
                        rbCustom.Checked = false;
                    }
                    else
                    {
                        cbxDriver.Text = "";
                        tbCustomDriver.Text = drivername;
                        rbCustom.Checked = true;
                    }
                    continue;
                }
                if (xe.Name == "USBENABLE")
                {
                    rbUSB.Checked = (xe.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe.Name == "USBVID")
                {
                    tbVid.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "USBPID")
                {
                    tbPid.Text = xe.InnerText;
                    continue;
                }
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            structComm st = new structComm();
            GetCommParms(ref st);

            string text = tbWrite.Text;
            if (tbWrite.Text.EndsWith("\\r"))
            {
                text = Utils.TrimEnd(tbWrite.Text, "\\r");
                text += "\r";
            }
            else if (tbWrite.Text.EndsWith("\\n"))
            {
                text = Utils.TrimEnd(tbWrite.Text, "\\n" );
                text += "\n";
            }

            if (strDevice.StartsWith(MainForm.strSignalGeneratorName))
            {
                try
                {
                    SgIf sg = Drivers.LoadSGDriver(st);
                    sg.Write( text );
                }
                catch
                {
                    Drivers.Remove(st);
                    if (MainForm.iLan == 1)
                        MessageBox.Show("信号源不在线");
                    else
                        MessageBox.Show("Signal Generator not online");
                    return;
                }
            }
            else if (strDevice.StartsWith(MainForm.strOcsilloscopeName))
            {
                try
                {
                    MonitorIf monitor = Drivers.LoadMonitorDriver(ref st);
                    monitor.Write(text);
                }
                catch
                {
                    Drivers.Remove(st);
                    if( strDevice.StartsWith(MainForm.strOcsilloscopeName) )
                    {
                        if (MainForm.iLan == 1)
                            MessageBox.Show("示波器不在线");
                        else
                            MessageBox.Show("Ocsilloscope not online");
                    }
                }
            }
            else if (strDevice.StartsWith(MainForm.strAmplifierName))
            {
                try
                {
                    AmplifierIf ampIf = Drivers.LoadAmpDriver(st);
                    ampIf.Write(text);
                }
                catch
                {
                    Drivers.Remove(st);
                    if (MainForm.iLan == 1)
                        MessageBox.Show("功放不在线");
                    else
                        MessageBox.Show("Amplifier not online");
                }
            }
            else if (strDevice.StartsWith(MainForm.strWarmBoxName))
            {
                try
                {
                    TmprChamberIf tmprChamberIf = Drivers.LoadTmprChamberDriver(st);
                    tmprChamberIf.Write(text);
                }
                catch
                {
                    Drivers.Remove(st);
                    if (MainForm.iLan == 1)
                        MessageBox.Show("温箱不在线");
                    else
                        MessageBox.Show("Temperature Chamber not online");
                }
            }
            else
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("不支持远程控制");
                else
                    MessageBox.Show("Remote control not supported");
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            structComm st = new structComm();
            GetCommParms(ref st);

            if (strDevice.StartsWith(MainForm.strSignalGeneratorName))
            {
                try
                {
                    SgIf sg = Drivers.LoadSGDriver(st);
                    if (st.strDriverName=="ESC7637")
                    {
                        tbRead.Text = sg.Read("\r\n");
                    }
                    else
                    {
                        tbRead.Text = sg.Read("");
                    }
                  
                }
                catch
                {
                    if (MainForm.iLan == 1)
                        MessageBox.Show("信号源不在线");
                    else
                        MessageBox.Show("Signal Generator not online");
                    return;
                }
            }
            else if ( strDevice.StartsWith(MainForm.strOcsilloscopeName))
            {
                try
                {
                    MonitorIf monitor = Drivers.LoadMonitorDriver(ref st);
                    tbRead.Text = monitor.Read("");
                }
                catch
                {
                    if (strDevice.StartsWith(MainForm.strOcsilloscopeName))
                    {
                        if (MainForm.iLan == 1)
                            MessageBox.Show("示波器不在线");
                        else
                            MessageBox.Show("Ocsilloscope not online");
                    }
                }
            }
            else if (strDevice.StartsWith(MainForm.strAmplifierName))
            {
                try
                {
                    AmplifierIf ampIf = Drivers.LoadAmpDriver(st);
                    tbRead.Text = ampIf.Read("");
                }
                catch
                {
                    Drivers.Remove(st);
                    if (MainForm.iLan == 1)
                        MessageBox.Show("功放不在线");
                    else
                        MessageBox.Show("Amplifier not online");
                }
            }
            else if (strDevice.StartsWith(MainForm.strWarmBoxName))
            {
                try
                {
                    TmprChamberIf tmprChamberIf = Drivers.LoadTmprChamberDriver(st);
                    tbRead.Text = tmprChamberIf.Read("");
                }
                catch
                {
                    Drivers.Remove(st);
                    if (MainForm.iLan == 1)
                        MessageBox.Show("温箱不在线");
                    else
                        MessageBox.Show("Temperature Chamber not online");
                }
            }
            else
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("不支持远程控制");
                else
                    MessageBox.Show("Remote control not supported");
            }
        }

        public void ClearRead()
        {
            tbRead.Text = "";
        }

        public void SetNoneDriver()
        {
            rbNone.Checked = true;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Custom driver not supported yet");
        }

        private void btnView_Click(object sender, EventArgs e)
        {
        }
    }
}
