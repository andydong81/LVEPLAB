using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace LFILAB.WaveForms
{
    public partial class EnviromentParms_UC : UserControl
    {
        public EnviromentParms_UC()
        {
            InitializeComponent();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("CUSTOMERINFO");
            xe2.InnerText = tbCustomerInfo.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DUTINFO");
            xe2.InnerText = tbDUTInfo.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TMPR");
            xe2.InnerText = nudTemperature.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("HUMIDITY");
            xe2.InnerText = nudHumidity.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("AIRPRESSURE");
            xe2.InnerText = nudAirPressure.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("AMPLIFIERGAIN");
            xe2.InnerText = nudAmplifierGain.Value.ToString();
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "CUSTOMERINFO")
                {
                    tbCustomerInfo.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "DUTINFO")
                {
                    tbDUTInfo.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TMPR")
                {
                    nudTemperature.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "HUMIDITY")
                {
                    nudHumidity.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "AIRPRESSURE")
                {
                    nudAirPressure.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "AMPLIFIERGAIN")
                {
                    nudAmplifierGain.Value = Convert.ToDecimal(xe_1.InnerText);
                }
            }
        }

        public string GetCustomerInfo()
        {
            return tbCustomerInfo.Text;
        }
        public string GetDUTInfo()
        {
            return tbDUTInfo.Text;
        }
        public double GetTemprature()
        {
            return Convert.ToDouble(nudTemperature.Value);
        }
        public double GetHumidity()
        {
            return Convert.ToDouble(nudHumidity.Value);
        }
        public double GetAirPressure()
        {
            return Convert.ToDouble(nudAirPressure.Value);
        }
        public double GetAmmplierGain()
        {
            return Convert.ToDouble(nudAmplifierGain.Value);
        }
    }
}
