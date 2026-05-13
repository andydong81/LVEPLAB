using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace LFILAB
{
    public partial class TestCondition_US : UserControl
    {
        public TestCondition_US()
        {
            InitializeComponent();
        }

        public void AddTestCondition(XmlDocument xmlDoc, XmlElement xe2)
        {
            XmlElement xe3 = xmlDoc.CreateElement("LOCATION");
            xe3.InnerText = tbTestLocation.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("STARTTIME");
            xe3.InnerText = tbStartTime.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("ENDTIME");
            xe3.InnerText = tbEndTime.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("TEMPR");
            xe3.InnerText = tbTmpr.Text;
            xe2.AppendChild(xe3);
            xe3 = xmlDoc.CreateElement("HUMIDITY");
            xe3.InnerText = tbHumidity.Text;
            xe2.AppendChild(xe3);
        }

        public void LoadTestCondition(XmlNodeList nls)
        {
            for (int i = 0; i < nls.Count; i++)
            {
                XmlElement xe = (XmlElement)nls.Item(i);
                if (xe.Name == "LOCATION")
                {
                    tbTestLocation.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "STARTTIME")
                {
                    tbStartTime.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "ENDTIME")
                {
                    tbEndTime.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "TEMPR")
                {
                    tbTmpr.Text = xe.InnerText;
                    continue;
                }
                if (xe.Name == "HUMIDITY")
                {
                    tbHumidity.Text = xe.InnerText;
                    continue;
                }
            }
        }

        public void GetData(ref string location, ref string startTime, ref string strEndTime, ref string strTmpr, ref string strHumidity)
        {
            location = tbTestLocation.Text;
            startTime = tbStartTime.Text;
            strEndTime = tbEndTime.Text;
            strTmpr = tbTmpr.Text;
            strHumidity = tbHumidity.Text;
        }
    }
}
