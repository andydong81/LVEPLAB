using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using LFILAB.Devices;
using System.IO;
using System.Xml;

namespace LFILAB
{

    public partial class PowerSupplyDialog : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        SgIf sgIf;
        SgIf sg7637If;
        MonitorIf m_oscIf;
        int iInternalPort;
        public static structDCCaliParms stDCCaliParms;

        public PowerSupplyDialog(MainForm mf, TreeView tv, double dvol)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;
            

            stDCCaliParms = new structDCCaliParms();
            stDCCaliParms.dStartLevel = 0.1;
            stDCCaliParms.dUpperTorlarance = 0.03;
            stDCCaliParms.dLowerTorlarance = -0.03;
            stDCCaliParms.dProbeScale = 10;

            string str = Directory.GetCurrentDirectory() + "\\" + "powerSupply.ps";
            if (!File.Exists(str))
            {
                string dir = Path.GetDirectoryName(str);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                CreateXmlFile(str);
            }
            try
            {
                XmlDocument xmldoc = new XmlDocument();
                xmldoc.Load(str);


                XmlNode root = xmldoc.SelectSingleNode("power");
                XmlNodeList nodelist = root.ChildNodes;
                for (int i = 0; i < nodelist.Count; i++)
                {
                    XmlElement xe = (XmlElement)nodelist.Item(i);
                    if (xe.Name == "powerSupply")
                    {
                        XmlNodeList nlist = xe.ChildNodes;
                        for (int j = 0; j < nlist.Count; j++)
                        {
                            XmlElement xe_1 = (XmlElement)nlist.Item(j);
                            if (xe_1.Name == "PARM")
                            {
                                LoadFromXml(xe_1);
                            }
                        }
                    }
                }
                xmldoc.Save(str);
            }
            catch (Exception ex)
            {
                return;
            }
            if (dvol != 0)
            {
                nudV.Value = Convert.ToDecimal(dvol);
                nudV.Refresh();
            }

        }
        public int Vol
        {
            get { return Convert.ToInt32(nudV.Value); }
            set { nudV.Value = value; }

        }
        string m_strRoot = "power";
        string m_strNode = "powerSupply";
        public void CreateXmlFile(string xmlFileName)
        {
            XmlDocument xmldoc = new XmlDocument();
            //    XML          ,<?xml version="1.0" encoding="gb2312"?>
            XmlDeclaration xmldecl;
            xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UNICODE", null);
            xmldoc.AppendChild(xmldecl);
            XmlNode root = xmldoc.CreateElement(m_strRoot);
            xmldoc.AppendChild(root);

            xmldoc.Save(xmlFileName);
        }
        public double  GetFactor()
        {
            return 100.0 / Convert.ToDouble(nudfactor.Value); 
        }
        public void AddTest(string tmplName)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
            {
                xmlFileName = tmplName;
            }
            else
                xmlFileName = Directory.GetCurrentDirectory() + "\\" + tmplName + ".ps";

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            string dir = Path.GetDirectoryName(xmlFileName);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            CreateXmlFile(xmlFileName);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);


            AddToXml(xmlDoc, xe1, "PARM");


            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);
        }
        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);

            XmlElement xe2;
            xe2 = xmlDoc.CreateElement("FACTOR");
            xe2.InnerText = nudfactor.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("VOL");
            xe2.InnerText = nudV.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("VOL_2");
            xe2.InnerText = nudV_2.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "FACTOR")
                {
                    nudfactor.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "VOL")
                {
                    nudV.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "VOL_2")
                {
                    Decimal dv = Convert.ToDecimal(xe_1.InnerText);
                    nudV_2.Value = dv;
                    continue;
                }
            }
        }
        double dMaxSG = 5;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSGPower();
                SavePowerInfo();

                string strName = sgIf.GetMyName();

                if (strName == "IT_M3902C")
                {
                    sgIf.Write("CURR 80\r");
                    sgIf.Write("OUTPUT 1\r");//先输出电流,要不然电压上升的斜率太小
                    sgIf.Write("FUNCtion CURR\r");

                    sgIf.Write("FUNCtion VOLTage\r");

                    sgIf.Write("VOLTage:SLEW:POSitive 0.001\r");
                    sgIf.Write("VOLTage:SLEW:NEGative 0.001\r");
                    sgIf.Write("OUTPUT 1\r");
                }

                sgIf.SetDC();
                sgIf.SetDCOffset(Convert.ToDouble(numericUpDown1.Value));
                sgIf.SetTestID(cbxTestID.Text);
                sgIf.PowerOn();
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }

        public void SavePowerInfo()
        {
            bool bWritePowerFile = false;
            string Powerfile = Directory.GetCurrentDirectory() + "\\PowerDir.txt";
            if (!File.Exists(Powerfile))
                bWritePowerFile = true;
            else
            {
                StreamWriter sw = new StreamWriter(Powerfile);
                sw.WriteLine(numericUpDown1.Value.ToString());
                sw.Close();
            }
            if (bWritePowerFile)
            {
                FileStream fs = new FileStream(Powerfile, FileMode.Create, FileAccess.ReadWrite);
                StreamWriter sw = new StreamWriter(Powerfile);
                sw.WriteLine(numericUpDown1.Value.ToString());
                sw.Close();
            }
        }
        private int nud;

        public int Nud
        {
            get { return Convert.ToInt32(numericUpDown1.Value); }
            set { numericUpDown1.Value = value; }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSGPower();
                sgIf.PowerOff();
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }

        private bool LoadSGPower()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);//new globlecfgform 
            gcf.LoadGlobalCfg();//get globlecfgform message
            string sgTmpl = gcf.GetSGPowerTmpl();//get message  text name
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();//instantiation devices form
            sgf.LoadSignalGenerator(sgTmpl);//get devices message 
            structComm st = new structComm(); //new Structcomm form
            sgf.GetCommParms(ref st);//get commparm message 
            sgIf = Drivers.LoadSGDriver(st); // instantiation interface devices drivers
            iInternalPort = gcf.GetSGPOwerPort();//get interalport number
            try
            {
                sgIf.Write("*IDN?\r");
                sgIf.Read("");
                //if (st.strDriverName.StartsWith("SDG2042X"))
                //    dMaxSG = 10;
                //else if (st.strDriverName.StartsWith("Angilent33500B"))
                //    dMaxSG = 5;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool LoadSG7637Power()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);//new globlecfgform 
            gcf.LoadGlobalCfg();//get globlecfgform message
            string sgTmpl = gcf.GetSG7637();//get message  text name
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();//instantiation devices form
            sgf.LoadSignalGenerator(sgTmpl);//get devices message 
            structComm st = new structComm(); //new Structcomm form
            sgf.GetCommParms(ref st);//get commparm message 
            sg7637If = Drivers.LoadSGDriver(st); // instantiation interface devices drivers
            iInternalPort = gcf.GetSG7637Port();//get interalport number
            try
            {
                if (sg7637If.GetMyName ()=="ESC7637")
                {
                    sg7637If.Write("*IDN?\r");
                    string str = sg7637If.Read("\r\n");
                }
                else
                {
                    sg7637If.Write("*IDN?");
                    string str = sg7637If.Read("");
                }
               
                if (st.strDriverName.StartsWith("SDG2042X"))
                    dMaxSG = 10;
                else if (st.strDriverName.StartsWith("Angilent33500B"))
                    dMaxSG = 5;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool LoadOsc()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            gcf.LoadGlobalCfg();
            string strOsc = gcf.GetOscilloscopeTmpl();
            OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
            of.LoadOcsilloscope(strOsc);
            structComm st = new structComm();
            of.GetCommParms(ref st);
            m_oscIf = Drivers.LoadMonitorDriver(ref st);

            if (m_oscIf == null)
            {
                MessageBox.Show("Oscilloscope loading failed");
                return false;
            }
            if (m_oscIf.Online() != "")
            {
                MessageBox.Show("Oscilloscope not online");
                return false;
            }

            return true;
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSGPower();
                sgIf.Write("SetPrb " + cbxProbePort.Text + " " + cbxProbeSignalPort.Text + " " + cbxProbeHL.Text + "\r");
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSGPower();
                sgIf.Write("?PrbCtrl\r");
                System.Threading.Thread.Sleep(10);
                string result = sgIf.Read("");
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }
        //public string SetPower(double dv1, double dv2)
        //{
        //    double dpower1 = Convert.ToDouble(dv1 / Convert.ToInt32(nudfactor.Value)) / 3;
        //    double dpower2 = Convert.ToDouble(dv2 / Convert.ToInt32(nudfactor.Value)) / 3;
        //    string strPower1 = dpower1.ToString("0.000");
        //    string strPower2 = dpower2.ToString("0.000");
        //    string strCommand = "SetOut " + strPower1 + " " + strPower2 + "\r";
        //    return strCommand;
        //}
        public string SetPower(double dv1, double dv2)
        {
            double dpower1 = dv1 / 3;
            double dpower2 = dv2 / 3;
            string strPower1 = dpower1.ToString("0.000");
            string strPower2 = dpower2.ToString("0.000");
            string strCommand = "SetOut " + strPower1 + " " + strPower2 + "\r";
            return strCommand;
        }
        private void btnSetDC_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSGPower();
                if (sgIf.GetMyName() == "ESC3020")
                {
                    if (iInternalPort == 0)
                    {
                        sgIf.Write(SetPower(Convert.ToDouble(nudV.Value) / Convert.ToDouble(nudfactor.Value), Convert.ToDouble(nudV_2.Value) / Convert.ToDouble(nudfactor.Value)));
                    }
                    else if (iInternalPort == 1)
                    {
                        sgIf.Write(SetPower(Convert.ToDouble(nudV.Value) / Convert.ToDouble(nudfactor.Value), Convert.ToDouble(nudV_2.Value) / Convert.ToDouble(nudfactor.Value)));
                    }
                }
                else
                {
                    if (iInternalPort == 0)
                    {
                        // sgIf.SetDC();
                        //System.Threading.Thread.Sleep(100);
                        sgIf.SetDCOffset(Convert.ToDouble(nudV.Value / Convert.ToInt32(nudfactor.Value)));
                    }
                    else if (iInternalPort == 1)
                    {
                        //sgIf.SetDC_Port2();
                        //System.Threading.Thread.Sleep(100);
                        sgIf.SetDCOffset_Port2(Convert.ToDouble(nudV.Value / Convert.ToInt32(nudfactor.Value)));
                    }
                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void SetVol(double dVol)
        {
            nudV.Value = Convert.ToDecimal(dVol);
            nudV.Refresh();
            try
            {
                LoadSGPower();
                if (iInternalPort == 0)
                {
                    // sgIf.SetDC();
                    //System.Threading.Thread.Sleep(100);
                    sgIf.SetDCOffset(Convert.ToDouble(nudV.Value / Convert.ToInt32(nudfactor.Value)));
                    sgIf.PowerOn();
                }
                else if (iInternalPort == 1)
                {
                    //sgIf.SetDC_Port2();
                    //System.Threading.Thread.Sleep(100);
                    sgIf.SetDCOffset_Port2(Convert.ToDouble(nudV.Value / Convert.ToInt32(nudfactor.Value)));
                    sgIf.PowerOn_Port2();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            AddTest("powerSupply");
        }
        private void btnSetDC_2_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSGPower();
                if (sgIf .GetMyName ()=="ESC3020")
                {
                    sgIf.Write(SetPower(0, Convert.ToDouble(nudV_2.Value) / Convert.ToDouble(nudfactor.Value)));

                }
                else
                {
                    System.Threading.Thread.Sleep(100);
                    sgIf.SetDC_Port2();
                    System.Threading.Thread.Sleep(100);
                    sgIf.SetDCOffset_Port2(Convert.ToDouble(nudV_2.Value / Convert.ToInt32(nudfactor.Value)));
                }
                

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPowerOn_Click(object sender, EventArgs e)
        {
            if (nudfactor.Value == 0)
            {
                MessageBox.Show("Invalid amp factor!");
                return;
            }

            try
            {
                LoadSGPower();

                if (sgIf.GetMyName() == "ESC3020")
                {
                       sgIf.Write(SetPower(Convert.ToDouble(nudV.Value) / Convert.ToDouble(nudfactor.Value), Convert.ToDouble(nudV_2.Value) / Convert.ToDouble(nudfactor.Value)));

                   
                }
                else
                {
                    if (iInternalPort == 0)
                    {
                        sgIf.SetDC();
                        System.Threading.Thread.Sleep(100);
                        sgIf.PowerOn();
                        System.Threading.Thread.Sleep(100);
                        sgIf.SetDCOffset(Convert.ToDouble(nudV.Value / Convert.ToInt32(nudfactor.Value)));


                    }
                    else if (iInternalPort == 1)
                    {
                        sgIf.SetDC_Port2();
                        System.Threading.Thread.Sleep(100);
                        sgIf.PowerOn_Port2();
                        System.Threading.Thread.Sleep(100);
                        sgIf.SetDCOffset_Port2(Convert.ToDouble(nudV.Value / Convert.ToInt32(nudfactor.Value)));

                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnPowerOn_2_Click(object sender, EventArgs e)
        {
            if (nudfactor.Value == 0)
            {
                MessageBox.Show("Invalid amp factor!");
                return;
            }

            try
            {
                LoadSGPower();
                if (sgIf .GetMyName ()=="ESC3020")
                {
                    sgIf.Write(SetPower(0, Convert.ToDouble(nudV_2.Value) / Convert.ToDouble(nudfactor.Value)));
                }
                else
                {
                    sgIf.SetDC_Port2();
                    System.Threading.Thread.Sleep(100);
                    sgIf.PowerOn_Port2();
                    System.Threading.Thread.Sleep(100);
                    sgIf.SetDCOffset_Port2(Convert.ToDouble(nudV_2.Value / Convert.ToInt32(nudfactor.Value)));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPowerOff_Click(object sender, EventArgs e)
        {
            if (nudfactor.Value == 0)
            {
                MessageBox.Show("Invalid amp factor!");
                return;
            }

            try
            {
                LoadSGPower();

                if (sgIf.GetMyName() == "ESC3020")
                {

                        //sgIf.PowerOff();
                        sgIf.Write(SetPower(0, Convert.ToDouble(nudV_2.Value) / Convert.ToDouble(nudfactor.Value)));

                  
                }
                else
                {
                    if (iInternalPort == 0)
                    {
                        sgIf.PowerOff();
                    }
                    else
                    {
                        sgIf.PowerOff_Port2();
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnPowerOff_2_Click(object sender, EventArgs e)
        {
            if (nudfactor.Value == 0)
            {
                MessageBox.Show("Invalid amp factor!");
                return;
            }

            try
            {
                LoadSGPower();
                if (sgIf .GetMyName ()=="ESC3020")
                {
                    sgIf.Write(SetPower(Convert.ToDouble(nudV.Value) / Convert.ToDouble(nudfactor.Value), 0));
                }
                else
                {
                    sgIf.PowerOff_Port2();
                }
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCali_Click(object sender, EventArgs e)
        {
            if (!LoadSGPower())
                return;

            if (!LoadOsc())
                return;
            if (sgIf.GetMyName()=="ESC3020")
            {
                AttenCailForm3020 vdf = new AttenCailForm3020(10, sgIf, m_oscIf, 1, "DC");
                if (vdf.ShowDialog() == DialogResult.OK)
                {
                    nudfactor.Value = Convert.ToDecimal(vdf.GetAtten());

                    //stDCCaliParms.dTargetLevel = vdf.GetV();
                    //stDCCaliParms.dProbeScale = vdf.GetProbeAttn();
                    //DCCaliForm dcCaliForm = new DCCaliForm(dMaxSG, sgIf, m_oscIf, stDCCaliParms);
                    //dcCaliForm.OnDCCaliFinished += new DCCaliForm.DCCaliFinished(dcCaliForm_OnDCCaliFinished);
                    //dcCaliForm.Show();
                }
            }
            else
            {
                AttenCailForm vdf = new AttenCailForm(10, sgIf, m_oscIf, 1, "DC");
                if (vdf.ShowDialog() == DialogResult.OK)
                {
                    nudfactor.Value = Convert.ToDecimal(vdf.GetAtten());

                    //stDCCaliParms.dTargetLevel = vdf.GetV();
                    //stDCCaliParms.dProbeScale = vdf.GetProbeAttn();
                    //DCCaliForm dcCaliForm = new DCCaliForm(dMaxSG, sgIf, m_oscIf, stDCCaliParms);
                    //dcCaliForm.OnDCCaliFinished += new DCCaliForm.DCCaliFinished(dcCaliForm_OnDCCaliFinished);
                    //dcCaliForm.Show();
                }
            }
           
           
        }
        public double GetAtten()
        {
            return Convert.ToDouble(nudfactor.Value);

        }
        private void dcCaliForm_OnDCCaliFinished(object sender, DCCaliFinishedEventArgs e)
        {
            stDCCaliParms = e.stDCCaliParms;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void PowerSupplyDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            AddTest("powerSupply");
        }

        private void btnEUT_Click(object sender, EventArgs e)
        {
            if (sg7637If==null)
            {
                LoadSG7637Power();
                
            }
            if (sg7637If.GetMyName() == "EA-7637")
            {
                if (btnEUT.Text == "EUT ON")
                {
                    btnEUT.Text = "EUT OFF";
                    sg7637If.Write("OUTPut:POWer" + nudV.Value.ToString() + "\r\n");
                    //string strCMD = "OUTPut:STATe ON;:OUTPut:STATe:VALUe 0\r\n";
                    //char[] charcmd = "\r\n".ToCharArray();
                    //strCMD.TrimEnd(charcmd);
                    sg7637If.Write("OUTPut:STATe ON;:OUTPut:STATe:VALUe 0" + "\r\n");
                    MessageBox.Show("EUT上电成功！");

                }
                else
                {
                    btnEUT.Text = "EUT ON";
                    sg7637If.Write("OUTPut:STATe OFF;:OUTPut:STATe:VALUe 0" + "\r\n");
                    MessageBox.Show("EUT下电成功！");
                }

            }
            else if (sg7637If.GetMyName() == "ESC7637")
            {
                if (btnEUT.Text == "EUT ON")
                {
                    btnEUT.Text = "EUT OFF";

                    sg7637If.Write("@@B0BM04D\r\n");
                    sg7637If.Write("@@B0D210035\r\n");
                    MessageBox.Show("EUT上电成功！");
                }
                else
                {
                    btnEUT.Text = "EUT ON";
                    sg7637If.Write("@@B0D200034\r\n");
                }
            }
        }






    }
}