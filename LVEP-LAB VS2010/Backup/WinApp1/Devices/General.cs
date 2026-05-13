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
            st.dInternalR = Convert.ToDouble(nudResistance.Value);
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

        public void LoadGeneral(XmlNodeList nls)
        {
            tbDevName.Text = nls.Item(0).InnerText;
            tbDescription.Text = nls.Item(1).InnerText;
            tbManufacture.Text = nls.Item(2).InnerText;
            tbModel.Text = nls.Item(3).InnerText;
            nudStartFreq.Value = Convert.ToDecimal(nls.Item(4).InnerText);
            nudStopFreq.Value = Convert.ToDecimal(nls.Item(5).InnerText);
            nudStartAmpl.Value = Convert.ToDecimal(nls.Item(6).InnerText);
            nudStopAmpl.Value = Convert.ToDecimal(nls.Item(7).InnerText);
            cbxAmplUnit.Text = nls.Item(8).InnerText;
            nudResistance.Value = Convert.ToDecimal(nls.Item(9).InnerText);
            nudPower.Value = Convert.ToDecimal(nls.Item(10).InnerText);
        }

        public void AddGeneral( XmlDocument xmlDoc, XmlElement xe2)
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
            xe3 = xmlDoc.CreateElement("RESISTANCE");
            xe3.InnerText = nudResistance.Value.ToString();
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
