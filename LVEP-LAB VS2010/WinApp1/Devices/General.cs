using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace LFILAB.Devices
{
    public partial class General : UserControl
    {
        public General()
        {
            InitializeComponent();
        }

        public void GetCommParms(ref structComm st)
        {
            st.bHighZ = cbHighZ.Checked;
            st.stblFactor = new SimpleTable(2);

            st.dMinAmpl = Convert.ToDouble(nudStartAmpl.Value);
            st.dMaxAmpl = Convert.ToDouble(nudStopAmpl.Value);
            st.strAmplUnit = cbxAmplUnit.Text;
            if (cbxAmplUnit.Text == "VPP")
            {
                st.strAmplUnit = "V";
                st.dMinAmpl = st.dMinAmpl / 2 / 1.414;
                st.dMaxAmpl = st.dMaxAmpl / 2 / 1.414;
            }
            st.strMode = "AC";
        }

        public void SetAmplName(string strName_EN, string strName_CN)
        {
            if (MainForm.iLan == 1)
                lblAmplRange.Text = strName_CN;
            else
                lblAmplRange.Text = strName_EN;
        }

        public void LoadGeneral(XmlNodeList nls)
        {
            for (int i = 0; i < nls.Count; i++)
            {
                XmlElement xe = (XmlElement)nls.Item(i);
                switch (xe.Name)
                {
                    case "DEVNAME":
                        tbDevName.Text = xe.InnerText;
                        break;
                    case "DESCRIPTION":
                        tbDescription.Text = xe.InnerText;
                        break;
                    case "MANUFACTURER":
                        tbManufacture.Text = xe.InnerText;
                        break;
                    case "MODEL":
                        tbModel.Text = xe.InnerText;
                        break;
                    case "ASSETNUMBER":
                        tbAssetNumber.Text = xe.InnerText;
                        break;
                    case "CALIED":
                        cbxCalied.Text = xe.InnerText;
                        break;
                    case "CALIEXPIREDATE":
                        tbCaliExpireDate.Text = xe.InnerText;
                        break;
                    case "STARTFREQ":
                        nudStartFreq.Value = Convert.ToDecimal(xe.InnerText);
                        break;
                    case "STOPFREQ":
                        nudStopFreq.Value = Convert.ToDecimal(xe.InnerText);
                        break;
                    case "STARTAMPL":
                        nudStartAmpl.Value = Convert.ToDecimal(xe.InnerText);
                        break;
                    case "STOPAMPL":
                        nudStopAmpl.Value = Convert.ToDecimal(xe.InnerText);
                        break;
                    case "AMPLUNIT":
                        cbxAmplUnit.Text = xe.InnerText;
                        break;
                    case "HIGHZ":
                        cbHighZ.Checked = (xe.InnerText == "true") ? true : false;
                        break;
                    case "POWER":
                        nudPower.Value = Convert.ToDecimal(xe.InnerText);
                        break;
                    default:
                        break;
                }
            }
        }

        public void AddGeneral(XmlDocument xmlDoc, XmlElement xe2)
        {
            XmlElement xe3 = xmlDoc.CreateElement("DEVNAME");
            xe3.InnerText = tbDevName.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("DESCRIPTION");
            xe3.InnerText = tbDescription.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("MANUFACTURER");
            xe3.InnerText = tbManufacture.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("MODEL");
            xe3.InnerText = tbModel.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("ASSETNUMBER");
            xe3.InnerText = tbAssetNumber.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("CALIED");
            xe3.InnerText = cbxCalied.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("CALIEXPIREDATE");
            xe3.InnerText = tbCaliExpireDate.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("STARTFREQ");
            xe3.InnerText = nudStartFreq.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("STOPFREQ");
            xe3.InnerText = nudStopFreq.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("STARTAMPL");
            xe3.InnerText = nudStartAmpl.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("STOPAMPL");
            xe3.InnerText = nudStopAmpl.Value.ToString();
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("AMPLUNIT");
            xe3.InnerText = cbxAmplUnit.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("HIGHZ");
            xe3.InnerText = cbHighZ.Checked ? "true" : "false";
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("POWER");
            xe3.InnerText = nudPower.Value.ToString();
            xe2.AppendChild(xe3);
            xe2.AppendChild(xe3);
        }

        public double GetMaxInput()
        {
            if (cbxAmplUnit.Text == "VPP")
            {
                double dVpp = Convert.ToDouble(nudStopAmpl.Value);
                double dV = dVpp / 2.0 / Math.Sqrt(2.0);
                return dV;
            }
            else
                return Convert.ToDouble(nudStopAmpl.Value);
        }

        public string GetMaxInputUnit()
        {
            if (cbxAmplUnit.Text == "VPP")
                return "V";
            else
                return cbxAmplUnit.Text;
        }
    }
}
