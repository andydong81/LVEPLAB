using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace LFILAB
{
    public partial class RefLevelForm : Form
    {
        int iLabelX = 12, iLabelY = 9, iYIncrease = 27;
        int iRefLevelX = 165, iRefLevelY = 2;

        public RefLevelForm( structTotalRefLevel stTotal )   
        {
            InitializeComponent();

            levelRangeSG.SetInfo(stTotal.stSG);
            levelRangeMonitor.SetInfo(stTotal.stMonitor);
            levelRangeAmplInput.SetInfo(stTotal.stAmplInput);
            levelRangeAmplOutput.SetInfo(stTotal.stAmplOutput);
            levelRangeAmplFwd.SetInfo(stTotal.stAmplFwd);
            levelRangeAmplBwd.SetInfo(stTotal.stAmplBwd);
            levelRangeInjectFwd.SetInfo(stTotal.stInjectFwd);
            levelRangeInjectBwd.SetInfo(stTotal.stInjectBwd);
            levelRangeInjectNet.SetInfo(stTotal.stInjectNet);
            levelRangeEUTPerf1.SetInfo(stTotal.stEUTPerf1);
            levelRangeEUTPerf2.SetInfo(stTotal.stEUTPerf2);
            levelRangeEUTPerf3.SetInfo(stTotal.stEUTPerf3);
        }

        public void SetControls( bool bSG, bool bMonitor, bool bAmplInput, bool bAmplOutput, bool bAmplFwd, bool bAmplBwd,
                            bool bInjectFwd, bool bInjectBwd, bool bInjectNet,
                            bool bEUTPerf1, bool bEUTPerf2, bool bEUTPerf3)
        {

            if (bSG)
            {
                lblSG.Visible = true;
                lblSG.Location = new Point(iLabelX, iLabelY);
                levelRangeSG.Visible = true;
                levelRangeSG.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblSG.Visible = false;
                levelRangeSG.Visible = false;
            }

            if (bMonitor)
            {
                lblMonitor.Visible = true;
                lblMonitor.Location = new Point(iLabelX, iLabelY);
                levelRangeMonitor.Visible = true;
                levelRangeMonitor.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblMonitor.Visible = false;
                levelRangeMonitor.Visible = false;
            }

            if (bAmplInput)
            {
                lblAmplInput.Visible = true;
                lblAmplInput.Location = new Point(iLabelX, iLabelY);
                levelRangeAmplInput.Visible = true;
                levelRangeAmplInput.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblAmplInput.Visible = false;
                levelRangeAmplInput.Visible = false;
            }

            if (bAmplOutput)
            {
                lblAmplOutput.Visible = true;
                lblAmplOutput.Location = new Point(iLabelX, iLabelY);
                levelRangeAmplOutput.Visible = true;
                levelRangeAmplOutput.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblAmplOutput.Visible = false;
                levelRangeAmplOutput.Visible = false;
            }

            if (bAmplFwd)
            {
                lblAmplFwd.Visible = true;
                lblAmplFwd.Location = new Point(iLabelX, iLabelY);
                levelRangeAmplFwd.Visible = true;
                levelRangeAmplFwd.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblAmplFwd.Visible = false;
                levelRangeAmplFwd.Visible = false;
            }

            if (bAmplBwd)
            {
                lblAmplBwd.Visible = true;
                lblAmplBwd.Location = new Point(iLabelX, iLabelY);
                levelRangeAmplBwd.Visible = true;
                levelRangeAmplBwd.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblAmplBwd.Visible = false;
                levelRangeAmplBwd.Visible = false;
            }

            if (bInjectFwd)
            {
                lblInjectFwd.Visible = true;
                lblInjectFwd.Location = new Point(iLabelX, iLabelY);
                levelRangeInjectFwd.Visible = true;
                levelRangeInjectFwd.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblInjectFwd.Visible = false;
                levelRangeInjectFwd.Visible = false;
            }

            if (bInjectBwd)
            {
                lblInjectBwd.Visible = true;
                lblInjectBwd.Location = new Point(iLabelX, iLabelY);
                levelRangeInjectBwd.Visible = true;
                levelRangeInjectBwd.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblInjectBwd.Visible = false;
                levelRangeInjectBwd.Visible = false;
            }

            if (bInjectNet)
            {
                lblInjectNet.Visible = true;
                lblInjectNet.Location = new Point(iLabelX, iLabelY);
                levelRangeInjectNet.Visible = true;
                levelRangeInjectNet.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblInjectNet.Visible = false;
                levelRangeInjectNet.Visible = false;
            }

            if (bEUTPerf1)
            {
                lblEUTPerf1.Visible = true;
                lblEUTPerf1.Location = new Point(iLabelX, iLabelY);
                levelRangeEUTPerf1.Visible = true;
                levelRangeEUTPerf1.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblEUTPerf1.Visible = false;
                levelRangeEUTPerf1.Visible = false;
            }

            if (bEUTPerf2)
            {
                lblEUTPerf2.Visible = true;
                lblEUTPerf2.Location = new Point(iLabelX, iLabelY);
                levelRangeEUTPerf2.Visible = true;
                levelRangeEUTPerf2.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblEUTPerf2.Visible = false;
                levelRangeEUTPerf2.Visible = false;
            }

            if (bEUTPerf3)
            {
                lblEUTPerf3.Visible = true;
                lblEUTPerf3.Location = new Point(iLabelX, iLabelY);
                levelRangeEUTPerf3.Visible = true;
                levelRangeEUTPerf3.Location = new Point(iRefLevelX, iRefLevelY);
                iLabelY += iYIncrease;
                iRefLevelY += iYIncrease;
            }
            else
            {
                lblEUTPerf3.Visible = false;
                levelRangeEUTPerf3.Visible = false;
            }

            btnOK.Location = new Point(btnOK.Location.X, iRefLevelY);
            btnCancel.Location = new Point(btnCancel.Location.X, iRefLevelY);
            iRefLevelY += iYIncrease;

            this.Size = new Size(this.Width, iLabelY + 60);
        }

        public void GetRefLevel(out structTotalRefLevel stTotal)
        {
            stTotal.stSG = new structRefLevel();
            levelRangeSG.GetParms(out stTotal.stSG);
            stTotal.stMonitor = new structRefLevel();
            levelRangeMonitor.GetParms(out stTotal.stMonitor);
            stTotal.stAmplInput = new structRefLevel();
            levelRangeAmplInput.GetParms(out stTotal.stAmplInput);
            stTotal.stAmplOutput = new structRefLevel();
            levelRangeAmplOutput.GetParms(out stTotal.stAmplOutput);
            stTotal.stAmplFwd = new structRefLevel();
            levelRangeAmplFwd.GetParms(out stTotal.stAmplFwd);
            stTotal.stAmplBwd = new structRefLevel();
            levelRangeAmplBwd.GetParms(out stTotal.stAmplBwd);
            stTotal.stInjectFwd = new structRefLevel();
            levelRangeInjectFwd.GetParms(out stTotal.stInjectFwd);
            stTotal.stInjectBwd = new structRefLevel();
            levelRangeInjectBwd.GetParms(out stTotal.stInjectBwd);
            stTotal.stInjectNet = new structRefLevel();
            levelRangeInjectNet.GetParms(out stTotal.stInjectNet);
            stTotal.stEUTPerf1 = new structRefLevel();
            levelRangeEUTPerf1.GetParms(out stTotal.stEUTPerf1);
            stTotal.stEUTPerf2 = new structRefLevel();
            levelRangeEUTPerf2.GetParms(out stTotal.stEUTPerf2);
            stTotal.stEUTPerf3 = new structRefLevel();
            levelRangeEUTPerf3.GetParms(out stTotal.stEUTPerf3);
        }

        public void AddCfgParms(XmlDocument xmlDoc, XmlElement xe )
        {
            XmlElement xe1 = xmlDoc.CreateElement("SG");
            xe1.InnerText = levelRangeSG.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("MONITOR");
            xe1.InnerText = levelRangeMonitor.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("AMPLINPUT");
            xe1.InnerText = levelRangeAmplInput.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("AMPLOUTPUT");
            xe1.InnerText = levelRangeAmplOutput.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("AMPLFWD");
            xe1.InnerText = levelRangeAmplFwd.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("AMPLBWD");
            xe1.InnerText = levelRangeAmplBwd.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("INJECTFWD");
            xe1.InnerText = levelRangeInjectFwd.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("INJECTBWD");
            xe1.InnerText = levelRangeInjectBwd.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("INJECTNET");
            xe1.InnerText = levelRangeInjectNet.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("EUTPERF1");
            xe1.InnerText = levelRangeEUTPerf1.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("EUTPERF2");
            xe1.InnerText = levelRangeEUTPerf2.GetInfo();
            xe.AppendChild(xe1);
            xe1 = xmlDoc.CreateElement("EUTPERF3");
            xe1.InnerText = levelRangeEUTPerf3.GetInfo();
            xe.AppendChild(xe1);
        }

        public void LoadCfgParms(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;

            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe1 = (XmlElement)xnl.Item(i);
                if (xe1.Name == "SG")
                {
                    levelRangeSG.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "MONITOR")
                {
                    levelRangeMonitor.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "AMPLINPUT")
                {
                    levelRangeAmplInput.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "AMPLOUTPUT")
                {
                    levelRangeAmplOutput.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "AMPLFWD")
                {
                    levelRangeAmplFwd.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "AMPLBWD")
                {
                    levelRangeAmplBwd.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "INJECTFWD")
                {
                    levelRangeInjectFwd.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "INJECTBWD")
                {
                    levelRangeInjectBwd.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "INJECTNET")
                {
                    levelRangeInjectNet.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "EUTPERF1")
                {
                    levelRangeEUTPerf1.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "EUTPERF2")
                {
                    levelRangeEUTPerf2.SetInfo(xe1.InnerText);
                    continue;
                }
                if (xe1.Name == "EUTPERF3")
                {
                    levelRangeEUTPerf3.SetInfo(xe1.InnerText);
                    continue;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public void ModifyNameAmplFwd(string name)
        {
            lblAmplFwd.Text = name;
        }

        public void ModifyNameMonitor(string name)
        {
            lblMonitor.Text = name;
        }
    }
}