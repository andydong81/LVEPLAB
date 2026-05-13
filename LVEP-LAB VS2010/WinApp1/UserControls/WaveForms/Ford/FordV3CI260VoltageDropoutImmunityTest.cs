using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DriverIf;
using System.Collections;
using LFILAB.HwSetup;

namespace LFILAB.WaveForms
{
    public partial class FordV3CI260VoltageDropoutImmunityTest : UserControl
    {
        public FordV3CI260VoltageDropoutImmunityTest(string strTestLevel, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            SetCI260TestLevel(strTestLevel);
        }
        //double dSampleRate = 1E+5;
        double dV1 = 0;
        double dVp = 0;
        private void SetCI260TestLevel(string strTestLevel)
        {
            switch (strTestLevel)
            {
                case Const.FMC1278.CI260.TestLevel_V3.strWave_12V:
                    nudVolt.Value = 13.5M;
                    break;

                case Const.FMC1278.CI260.TestLevel_V3.strWave_24V:
                    nudVolt.Value = 27M;
                    break;

                default:
                    break;
            }

            //DrawWave();
        }

        public ArrayList GetWaveData_Start()
        {
            int iPoints = Convert.ToInt32(dSampleRate) / 10;
            ArrayList al = new ArrayList();
            for (int i = 0; i < iPoints; i++)
            {
                al.Add(dV1);
                //al.Add(0.0);
            }
            return al;
        }

        public ArrayList GetWaveData_End()
        {
            int iPoints = Convert.ToInt32(dSampleRate) / 10;
            ArrayList al = new ArrayList();
            for (int i = 0; i < iPoints; i++)
            {
                al.Add(dV1);
                //al.Add(0.0);
            }
            return al;
        }

        public SimpleTable GetWaveData_1()
        {
            int iPoints = Convert.ToInt32(dSampleRate) / 10;

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iPoints; i++)
            {
                stbl.AddRow(i, dVp);
            }
            return stbl;
        }

        public SimpleTable GetWaveData_2(double dT, string strType)
        {
            SimpleTable stbl = new SimpleTable(2);
            int iSampleNumPerT = Convert.ToInt32(dT / 1E+6 * dSampleRate);
            int iPoints = 0;

            if (strType == "A")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < iSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }

                    for (int j = 0; j < iSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }
            else if (strType == "B")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < iSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }

                    for (int j = 0; j < iSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }
            else if (strType == "C")
            {
                for (int j = 0; j < iSampleNumPerT; j++)
                {
                    stbl.AddRow(iPoints, dV1);
                    iPoints++;
                }
            }
            else if (strType == "D")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < iSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }

                    for (int j = 0; j < iSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData_2(100, "A");
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        private void nudAttn_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("ATTN");
            xe2.InnerText = nudAttn.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("VOLT");
            xe2.InnerText = nudVolt.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("V1");
            xe2.InnerText = nudV1.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("INTERVAL");
            xe2.InnerText = nudInterval.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCyles.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("POWERONTIME");
            xe2.InnerText = nudPowerOnTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("_100US");
            xe2.InnerText = cb100us.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_300US");
            xe2.InnerText = cb300us.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_500US");
            xe2.InnerText = cb500us.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_2MS");
            xe2.InnerText = cb2ms.Checked ? "true" : "fasle";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_5MS");
            xe2.InnerText = cb5ms.Checked ? "true" : "fasle";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_10MS");
            xe2.InnerText = cb10ms.Checked ? "true:" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_30MS");
            xe2.InnerText = cb300us.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("_50MS");
            xe2.InnerText = cb50ms.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("A");
            xe2.InnerText = cbA.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("B");
            xe2.InnerText = cbB.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("C");
            xe2.InnerText = cbC.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("D");
            xe2.InnerText = cbD.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("AUTO_ABC");
            xe2.InnerText = rbAutomatic4ABC.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("AUTO_A");
            xe2.InnerText = rbAutomatic4A.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("AUTO_B");
            xe2.InnerText = rbAutomatic4B.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("AUTO_C");
            xe2.InnerText = rbAutomatic4C.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("AUTO_D");
            xe2.InnerText = rbAutomatic4D.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("USERDEFINED");
            xe2.InnerText = rbUserDefined.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            for (int i = 0; i < stblSampleInfo.RowCount; i++)
            {
                string[] strs = new string[stblSampleInfo.ColumnCount];
                for (int j = 0; j < strs.Length; j++)
                {
                    strs[j] = stblSampleInfo.GetValue(i, j).ToString();
                }
                xe2 = xmlDoc.CreateElement("SAMPLEINFO");
                xe2.InnerText = String.Join(",", strs);
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            stblSampleInfo.Clear();

            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "VOLT")
                {
                    nudVolt.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "V1")
                {
                    nudV1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "INTERVAL")
                {
                    nudInterval.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCyles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "_100US")
                {
                    cb100us.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "POWERONTIME")
                {
                    nudPowerOnTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "_300US")
                {
                    cb300us.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "_500US")
                {
                    cb500us.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "2MS")
                {
                    cb2ms.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "_5MS")
                {
                    cb5ms.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "_10MS")
                {
                    cb10ms.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "_30MS")
                {
                    cb30ms.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "_50MS")
                {
                    cb50ms.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "A")
                {
                    cbA.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "B")
                {
                    cbB.Checked = (xe_1.InnerText == "true") ? true : false;
                }
                if (xe_1.Name == "C")
                {
                    cbC.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "D")
                {
                    cbD.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }

                if (xe_1.Name == "AUTO_ABC")
                {
                    rbAutomatic4ABC.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "AUTO_A")
                {
                    rbAutomatic4A.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "AUTO_B")
                {
                    rbAutomatic4B.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "AUTO_C")
                {
                    rbAutomatic4C.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "AUTO_D")
                {
                    rbAutomatic4D.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "USERDEFINED")
                {
                    rbUserDefined.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }

                if (xe_1.Name == "SAMPLEINFO")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    stblSampleInfo.AddRow(strs);
                    continue;
                }
            }
            DrawWave();
        }

        SimpleTable stbl_interval;

        SimpleTable stbl_100US_A;
        SimpleTable stbl_300US_A;
        SimpleTable stbl_500US_A;
        SimpleTable stbl_2MS_A;
        SimpleTable stbl_5MS_A;
        SimpleTable stbl_10MS_A;
        SimpleTable stbl_30MS_A;
        SimpleTable stbl_50MS_A;

        SimpleTable stbl_100US_B;
        SimpleTable stbl_300US_B;
        SimpleTable stbl_500US_B;
        SimpleTable stbl_2MS_B;
        SimpleTable stbl_5MS_B;
        SimpleTable stbl_10MS_B;
        SimpleTable stbl_30MS_B;
        SimpleTable stbl_50MS_B;

        SimpleTable stbl_20US_C;
        SimpleTable stbl_30US_C;
        SimpleTable stbl_50US_C;
        SimpleTable stbl_100US_C;
        SimpleTable stbl_300US_C;
        SimpleTable stbl_500US_C;

        SimpleTable stbl_100US_D;
        SimpleTable stbl_300US_D;
        SimpleTable stbl_500US_D;
        SimpleTable stbl_2MS_D;
        SimpleTable stbl_5MS_D;
        SimpleTable stbl_10MS_D;
        SimpleTable stbl_30MS_D;
        SimpleTable stbl_50MS_D;

        ArrayList al_Start;
        ArrayList al_End;
        ArrayList al_PowerOn;
        ArrayList al_interval;
        ArrayList al_100US_A, al_300US_A, al_500US_A, al_2MS_A, al_5MS_A, al_10MS_A, al_30MS_A, al_50MS_A;
        ArrayList al_10MS_A_1, al_10MS_A_2;
        ArrayList al_30MS_A_1, al_30MS_A_2, al_30MS_A_3, al_30MS_A_4;
        ArrayList al_50MS_A_1, al_50MS_A_2, al_50MS_A_3, al_50MS_A_4, al_50MS_A_5, al_50MS_A_6;
        ArrayList al_100US_B, al_300US_B, al_500US_B, al_2MS_B, al_5MS_B, al_10MS_B, al_30MS_B, al_50MS_B;
        ArrayList al_10MS_B_1, al_10MS_B_2;
        ArrayList al_30MS_B_1, al_30MS_B_2, al_30MS_B_3, al_30MS_B_4;
        ArrayList al_50MS_B_1, al_50MS_B_2, al_50MS_B_3, al_50MS_B_4, al_50MS_B_5, al_50MS_B_6;
        ArrayList al_20US_C, al_30US_C, al_50US_C,al_100US_C, al_300US_C, al_500US_C;
        ArrayList al_100US_D, al_300US_D, al_500US_D, al_2MS_D, al_5MS_D, al_10MS_D, al_30MS_D, al_50MS_D;
        ArrayList al_10MS_D_1, al_10MS_D_2;
        ArrayList al_30MS_D_1, al_30MS_D_2, al_30MS_D_3, al_30MS_D_4;
        ArrayList al_50MS_D_1, al_50MS_D_2, al_50MS_D_3, al_50MS_D_4, al_50MS_D_5, al_50MS_D_6;

        double dTotalTime = 0;

        SimpleTable stblSampleInfo = new SimpleTable(3);
        string strCurSampleName, strCurWorkMode, strCurHarness;

        public void SetValue(SimpleTable stbl, ref ArrayList al)
        {
            for (int i = 0; i < stbl.RowCount; i++)
            {
                al.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
            }
        }

        private void SetValue(SimpleTable stbl, ref ArrayList al_1, ref ArrayList al_2)
        {
            for (int i = 0; i < stbl.RowCount / 2; i++)
            {
                al_1.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
            }
            for (int i = stbl.RowCount / 2; i < stbl.RowCount; i++)
            {
                al_2.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
            }
        }

        private void SetValue(SimpleTable stbl, ref ArrayList al_1, ref ArrayList al_2, ref ArrayList al_3, ref ArrayList al_4)
        {
            for (int i = 0; i < stbl.RowCount / 4; i++)
            {
                al_1.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
                al_2.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 4, 1)));
                al_3.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 4 * 2, 1)));
                al_4.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 4 * 3, 1)));
            }
        }

        private void SetValue(SimpleTable stbl, ref ArrayList al_1, ref ArrayList al_2, ref ArrayList al_3,
                                                ref ArrayList al_4, ref ArrayList al_5, ref ArrayList al_6)
        {
            for (int i = 0; i < stbl.RowCount / 6; i++)
            {
                al_1.Add(Convert.ToDouble(stbl.GetValue(i, 1)));
                al_2.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 6, 1)));
                al_3.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 6 * 2, 1)));
                al_4.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 6 * 3, 1)));
                al_5.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 6 * 4, 1)));
                al_6.Add(Convert.ToDouble(stbl.GetValue(i + stbl.RowCount / 6 * 5, 1)));
            }
        }

        //ArrayList alPlayWaveNames = new ArrayList();
        //ArrayList alPlayWaveRepeatTimes = new ArrayList();
        //ArrayList alPlayWaveMarkPoints = new ArrayList();
        SimpleTable stblSequencies = new SimpleTable(3);
        long lStartTime;

       

        private double AddData_A()
        {
            double totalTime = 0;
            int iTestCycles = Convert.ToInt32(nudTestCyles.Value);
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb100us.Checked))
            {
                totalTime += AddData(al_100US_A.Count, "interv", "a_100us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "100us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb300us.Checked))
            {
                totalTime += AddData(al_300US_A.Count, "interv", "a_300us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "300us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb500us.Checked))
            {
                totalTime += AddData(al_500US_A.Count, "interv", "a_500us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "500us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb2ms.Checked))
            {
                totalTime += AddData(al_2MS_A.Count, "interv", "a_2ms", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "2ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb5ms.Checked))
            {
                totalTime += AddData(al_5MS_A.Count, "interv", "a_5ms", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "5ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb10ms.Checked))
            {
                totalTime += AddData(al_10MS_A_1.Count, al_10MS_A_2.Count,
                                     "interv", "a_10ms_1", "a_10ms_2",
                                      iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "10ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb30ms.Checked))
            {
                totalTime += AddData(al_30MS_A_1.Count, al_30MS_A_2.Count, al_30MS_A_3.Count, al_30MS_A_4.Count,
                                    "interv", "a_30ms_1", "a_30ms_2", "a_30ms_3", "a_30ms_4",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "30ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb50ms.Checked))
            {
                totalTime += AddData(al_50MS_A_1.Count, al_50MS_A_2.Count, al_50MS_A_3.Count, al_50MS_A_4.Count, al_50MS_A_5.Count, al_50MS_A_6.Count,
                                    "interv", "a_50ms_1", "a_50ms_2", "a_50ms_3", "a_50ms_4", "a_50ms_5", "a_50ms_6",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "A", "50ms");
            }
            return totalTime;
        }

        private double AddData_B()
        {
            double totalTime = 0;
            int iTestCycles = Convert.ToInt32(nudTestCyles.Value);
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb100us.Checked))
            {
                totalTime += AddData(al_100US_B.Count, "interv", "b_100us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "100us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb300us.Checked))
            {
                totalTime += AddData(al_300US_B.Count, "interv", "b_300us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "300us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb500us.Checked))
            {
                totalTime += AddData(al_500US_B.Count, "interv", "b_500us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "500us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb2ms.Checked))
            {
                totalTime += AddData(al_2MS_B.Count, "interv", "b_2ms", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "2ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb5ms.Checked))
            {
                totalTime += AddData(al_5MS_B.Count, "interv", "b_5ms", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "5ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb10ms.Checked))
            {
                totalTime += AddData(al_10MS_B_1.Count, al_10MS_B_2.Count,
                                    "interv", "b_10ms_1", "b_10ms_2",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "10ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb30ms.Checked))
            {
                totalTime += AddData(al_30MS_B_1.Count, al_30MS_B_2.Count, al_30MS_B_3.Count, al_30MS_B_4.Count,
                                    "interv", "b_30ms_1", "b_30ms_2", "b_30ms_3", "b_30ms_4",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "30ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb50ms.Checked))
            {
                totalTime += AddData(al_50MS_B_1.Count, al_50MS_B_2.Count, al_50MS_B_3.Count, al_50MS_B_4.Count, al_50MS_B_5.Count, al_50MS_B_6.Count,
                                    "interv", "b_50ms_1", "b_50ms_2", "b_50ms_3", "b_50ms_4", "b_50ms_5", "b_50ms_6",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "B", "50ms");
            }
            return totalTime;
        }

        private double AddData_C()
        {
            double totalTime = 0;
            int iTestCycles = Convert.ToInt32(nudTestCyles.Value);
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb20us.Checked))
            {
                totalTime += AddData(al_20US_C.Count, "interv", "c_20us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "C", "20us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb30us.Checked))
            {
                totalTime += AddData(al_30US_C.Count, "interv", "c_30us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "C", "30us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb50us.Checked))
            {
                totalTime += AddData(al_50US_C.Count, "interv", "c_50us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "C", "50us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb100us.Checked))
            {
                totalTime += AddData(al_100US_C.Count, "interv", "c_100us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "C", "100us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb300us.Checked))
            {
                totalTime += AddData(al_300US_C.Count, "interv", "c_300us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "C", "300us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb500us.Checked))
            {
                totalTime += AddData(al_500US_C.Count, "interv", "c_500us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "C", "500us");
            }
            return totalTime;
        }

        private double AddData_D()
        {
            double totalTime = 0;
            int iTestCycles = Convert.ToInt32(nudTestCyles.Value);
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb100us.Checked))
            {
                totalTime += AddData(al_100US_D.Count, "interv", "d_100us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "100us");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb300us.Checked))
            {
                totalTime += AddData(al_300US_D.Count, "interv", "d_300us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "300us");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb500us.Checked))
            {
                totalTime += AddData(al_500US_D.Count, "interv", "d_500us", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "500us");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb2ms.Checked))
            {
                totalTime += AddData(al_2MS_D.Count, "interv", "d_2ms", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "2ms");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb5ms.Checked))
            {
                totalTime += AddData(al_5MS_D.Count, "interv", "d_5ms", iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "5ms");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb10ms.Checked))
            {
                totalTime += AddData(al_10MS_D_1.Count, al_10MS_D_2.Count,
                                    "interv", "d_10ms_1", "d_10ms_2",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "10ms");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb30ms.Checked))
            {
                totalTime += AddData(al_30MS_D_1.Count, al_30MS_D_2.Count, al_30MS_D_3.Count, al_30MS_D_4.Count,
                                    "interv", "d_30ms_1", "d_30ms_2", "d_30ms_3", "d_30ms_4",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "30ms");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb50ms.Checked))
            {
                totalTime += AddData(al_50MS_D_1.Count, al_50MS_D_2.Count, al_50MS_D_3.Count, al_50MS_D_4.Count, al_50MS_D_5.Count, al_50MS_D_6.Count,
                                    "interv", "d_50ms_1", "d_50ms_2", "d_50ms_3", "d_50ms_4", "d_50ms_5", "d_50ms_6",
                                    iTestCycles, ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);
                stblSequencies.AddRow(dTotalTime + totalTime, "D", "50ms");
            }
            return totalTime;
        }

        private double AddData(int num, string interv, string name, int testcycles, ref ArrayList alPlayWavenames,
                                                                          ref ArrayList alPlayWaveRepeatTimes,
                                                                          ref ArrayList alPlayWaveMarkPoints)
        {
            double totalTime = 0;

            for (int i = 0; i < testcycles; i++)
            {
                alPlayWaveNames.Add(interv);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudInterval.Value) * 10);
                alPlayWaveMarkPoints.Add(10);
                totalTime += Convert.ToDouble(nudInterval.Value);
                alPlayWavenames.Add(name);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                totalTime += (1.0 / dSampleRate) * num;
            }

            return totalTime;
        }

        private double AddData(int num1, int num2, string interv, string name1, string name2, int testcycles,
                                    ref ArrayList alPlayWavenames,
                                    ref ArrayList alPlayWaveRepeatTimes,
                                    ref ArrayList alPlayWaveMarkPoints)
        {
            double totalTime = 0;

            for (int i = 0; i < testcycles; i++)
            {
                alPlayWaveNames.Add(interv);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudInterval.Value) * 10);
                alPlayWaveMarkPoints.Add(10);
                totalTime += Convert.ToDouble(nudInterval.Value);
                alPlayWavenames.Add(name1);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name2);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                totalTime += (1.0 / dSampleRate) * num1;
                totalTime += (1.0 / dSampleRate) * num2;
            }

            return totalTime;
        }

        private double AddData(int num1, int num2, int num3, int num4, string interv,
                               string name1, string name2, string name3, string name4, int testcycles,
                                    ref ArrayList alPlayWavenames,
                                    ref ArrayList alPlayWaveRepeatTimes,
                                    ref ArrayList alPlayWaveMarkPoints)
        {
            double totalTime = 0;

            for (int i = 0; i < testcycles; i++)
            {
                alPlayWaveNames.Add(interv);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudInterval.Value) * 10);
                alPlayWaveMarkPoints.Add(10);
                totalTime += Convert.ToDouble(nudInterval.Value);
                alPlayWavenames.Add(name1);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name2);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name3);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name4);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                totalTime += (1.0 / dSampleRate) * num1;
                totalTime += (1.0 / dSampleRate) * num2;
                totalTime += (1.0 / dSampleRate) * num3;
                totalTime += (1.0 / dSampleRate) * num4;
            }

            return totalTime;
        }

        private double AddData(int num1, int num2, int num3, int num4, int num5, int num6, string interv,
                       string name1, string name2, string name3, string name4, string name5, string name6, int testcycles,
                            ref ArrayList alPlayWavenames,
                            ref ArrayList alPlayWaveRepeatTimes,
                            ref ArrayList alPlayWaveMarkPoints)
        {
            double totalTime = 0;

            for (int i = 0; i < testcycles; i++)
            {
                alPlayWaveNames.Add(interv);
                alPlayWaveRepeatTimes.Add(Convert.ToInt32(nudInterval.Value) * 10);
                alPlayWaveMarkPoints.Add(10);
                totalTime += Convert.ToDouble(nudInterval.Value);
                alPlayWavenames.Add(name1);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name2);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name3);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name4);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name5);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);
                alPlayWavenames.Add(name6);
                alPlayWaveRepeatTimes.Add(1);
                alPlayWaveMarkPoints.Add(10);

                totalTime += (1.0 / dSampleRate) * num1;
                totalTime += (1.0 / dSampleRate) * num2;
                totalTime += (1.0 / dSampleRate) * num3;
                totalTime += (1.0 / dSampleRate) * num4;
                totalTime += (1.0 / dSampleRate) * num5;
                totalTime += (1.0 / dSampleRate) * num6;
            }

            return totalTime;
        }

        public double GetTotalTime()
        {
            return dTotalTime;
        }

        double dU1, dU2, d_t1, d_tr, d_tf;
        double dSampleRate = 1E+5, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            if(cb20us.Checked || cb20us.Checked || cb20us.Checked)
                dSampleRate = 5E+5;
            else
                dSampleRate = 1E+5;
            dSampleTime = 1.0 / dSampleRate;
        }

        ArrayList alWaves = new ArrayList();
        ArrayList alWaveNames = new ArrayList();
        ArrayList alPlayWaveNames = new ArrayList();
        ArrayList alPlayWaveRepeatTimes = new ArrayList();
        ArrayList alPlayWaveMarkPoints = new ArrayList();

        structCalDevices stCalDevices;
        private bool LoadCalDevices()
        {
            stCalDevices = new structCalDevices();
            return WaveUtils.LoadCalDevices(m_mf, tbCal.Text, ref stCalDevices);
        }

        structTestDevices stTestDevices;
        private bool LoadTestDevices()
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            return WaveUtils.LoadTestDevices(m_mf, tbTest.Text, "", true, true, true, ref stTestDevices);
        }

        private void BuildWave()
        {


            double dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;
            dVp = Convert.ToDouble(nudVolt.Value) * dAttn;
            dV1 = Convert.ToDouble(nudV1.Value) * dAttn;

            double dSeperationTime = Convert.ToDouble(nudInterval.Value); //s
            int iIntervalRepeatTimes = Convert.ToInt32(1.0 / dSampleRate);

            al_Start = GetWaveData_Start();
            al_End = GetWaveData_End();

            stbl_interval = GetWaveData_1();

            stbl_100US_A = GetWaveData_2(100, "A"); // us
            stbl_300US_A = GetWaveData_2(300, "A");
            stbl_500US_A = GetWaveData_2(500, "A");
            stbl_2MS_A = GetWaveData_2(2000, "A");
            stbl_5MS_A = GetWaveData_2(5000, "A");
            stbl_10MS_A = GetWaveData_2(10000, "A");
            stbl_30MS_A = GetWaveData_2(30000, "A");
            stbl_50MS_A = GetWaveData_2(50000, "A");

            stbl_100US_B = GetWaveData_2(100, "B"); // us
            stbl_300US_B = GetWaveData_2(300, "B");
            stbl_500US_B = GetWaveData_2(500, "B");
            stbl_2MS_B = GetWaveData_2(2000, "B");
            stbl_5MS_B = GetWaveData_2(5000, "B");
            stbl_10MS_B = GetWaveData_2(10000, "B");
            stbl_30MS_B = GetWaveData_2(30000, "B");
            stbl_50MS_B = GetWaveData_2(50000, "B");

            stbl_20US_C = GetWaveData_2(20, "C"); // us
            stbl_30US_C = GetWaveData_2(30, "C");
            stbl_50US_C = GetWaveData_2(50, "C");
            stbl_100US_C = GetWaveData_2(100, "C"); // us
            stbl_300US_C = GetWaveData_2(300, "C");
            stbl_500US_C = GetWaveData_2(500, "C");

            stbl_100US_D = GetWaveData_2(100, "D"); // us
            stbl_300US_D = GetWaveData_2(300, "D");
            stbl_500US_D = GetWaveData_2(500, "D");
            stbl_2MS_D = GetWaveData_2(2000, "D");
            stbl_5MS_D = GetWaveData_2(5000, "D");
            stbl_10MS_D = GetWaveData_2(10000, "D");
            stbl_30MS_D = GetWaveData_2(30000, "D");
            stbl_50MS_D = GetWaveData_2(50000, "D");

            al_PowerOn = new ArrayList();
            al_interval = new ArrayList();
            al_100US_A = new ArrayList();
            al_300US_A = new ArrayList();
            al_500US_A = new ArrayList();
            al_2MS_A = new ArrayList();
            al_5MS_A = new ArrayList();
            al_10MS_A = new ArrayList();
            al_30MS_A = new ArrayList();
            al_50MS_A = new ArrayList();
            al_10MS_A_1 = new ArrayList();
            al_10MS_A_2 = new ArrayList();
            al_30MS_A_1 = new ArrayList();
            al_30MS_A_2 = new ArrayList();
            al_30MS_A_3 = new ArrayList();
            al_30MS_A_4 = new ArrayList();
            al_50MS_A_1 = new ArrayList();
            al_50MS_A_2 = new ArrayList();
            al_50MS_A_3 = new ArrayList();
            al_50MS_A_4 = new ArrayList();
            al_50MS_A_5 = new ArrayList();
            al_50MS_A_6 = new ArrayList();

            al_100US_B = new ArrayList();
            al_300US_B = new ArrayList();
            al_500US_B = new ArrayList();
            al_2MS_B = new ArrayList();
            al_5MS_B = new ArrayList();
            al_10MS_B = new ArrayList();
            al_30MS_B = new ArrayList();
            al_50MS_B = new ArrayList();
            al_10MS_B_1 = new ArrayList();
            al_10MS_B_2 = new ArrayList();
            al_30MS_B_1 = new ArrayList();
            al_30MS_B_2 = new ArrayList();
            al_30MS_B_3 = new ArrayList();
            al_30MS_B_4 = new ArrayList();
            al_50MS_B_1 = new ArrayList();
            al_50MS_B_2 = new ArrayList();
            al_50MS_B_3 = new ArrayList();
            al_50MS_B_4 = new ArrayList();
            al_50MS_B_5 = new ArrayList();
            al_50MS_B_6 = new ArrayList();

            al_20US_C = new ArrayList();
            al_30US_C = new ArrayList();
            al_50US_C = new ArrayList();
            al_100US_C = new ArrayList();
            al_300US_C = new ArrayList();
            al_500US_C = new ArrayList();

            al_100US_D = new ArrayList();
            al_300US_D = new ArrayList();
            al_500US_D = new ArrayList();
            al_2MS_D = new ArrayList();
            al_5MS_D = new ArrayList();
            al_10MS_D = new ArrayList();
            al_30MS_D = new ArrayList();
            al_50MS_D = new ArrayList();
            al_10MS_D_1 = new ArrayList();
            al_10MS_D_2 = new ArrayList();
            al_30MS_D_1 = new ArrayList();
            al_30MS_D_2 = new ArrayList();
            al_30MS_D_3 = new ArrayList();
            al_30MS_D_4 = new ArrayList();
            al_50MS_D_1 = new ArrayList();
            al_50MS_D_2 = new ArrayList();
            al_50MS_D_3 = new ArrayList();
            al_50MS_D_4 = new ArrayList();
            al_50MS_D_5 = new ArrayList();
            al_50MS_D_6 = new ArrayList();

            SetValue(stbl_interval, ref al_PowerOn);
            SetValue(stbl_interval, ref al_interval);
            SetValue(stbl_100US_A, ref al_100US_A);
            SetValue(stbl_300US_A, ref al_300US_A);
            SetValue(stbl_500US_A, ref al_500US_A);
            SetValue(stbl_2MS_A, ref al_2MS_A);
            SetValue(stbl_5MS_A, ref al_5MS_A);
            SetValue(stbl_10MS_A, ref al_10MS_A);
            SetValue(stbl_30MS_A, ref al_30MS_A);
            SetValue(stbl_50MS_A, ref al_50MS_A);
            SetValue(stbl_10MS_A, ref al_10MS_A_1, ref al_10MS_A_2);
            SetValue(stbl_30MS_A, ref al_30MS_A_1, ref al_30MS_A_2, ref al_30MS_A_3, ref al_30MS_A_4);
            SetValue(stbl_50MS_A, ref al_50MS_A_1, ref al_50MS_A_2, ref al_50MS_A_3, ref al_50MS_A_4, ref al_50MS_A_5, ref al_50MS_A_6);

            SetValue(stbl_100US_B, ref al_100US_B);
            SetValue(stbl_300US_B, ref al_300US_B);
            SetValue(stbl_500US_B, ref al_500US_B);
            SetValue(stbl_2MS_B, ref al_2MS_B);
            SetValue(stbl_5MS_B, ref al_5MS_B);
            SetValue(stbl_10MS_B, ref al_10MS_B);
            SetValue(stbl_30MS_B, ref al_30MS_B);
            SetValue(stbl_50MS_B, ref al_50MS_B);
            SetValue(stbl_10MS_B, ref al_10MS_B_1, ref al_10MS_B_2);
            SetValue(stbl_30MS_B, ref al_30MS_B_1, ref al_30MS_B_2, ref al_30MS_B_3, ref al_30MS_B_4);
            SetValue(stbl_50MS_B, ref al_50MS_B_1, ref al_50MS_B_2, ref al_50MS_B_3, ref al_50MS_B_4, ref al_50MS_B_5, ref al_50MS_B_6);

            SetValue(stbl_20US_C, ref al_20US_C);
            SetValue(stbl_30US_C, ref al_30US_C);
            SetValue(stbl_50US_C, ref al_50US_C);
            SetValue(stbl_100US_C, ref al_100US_C);
            SetValue(stbl_300US_C, ref al_300US_C);
            SetValue(stbl_500US_C, ref al_500US_C);

            SetValue(stbl_100US_D, ref al_100US_D);
            SetValue(stbl_300US_D, ref al_300US_D);
            SetValue(stbl_500US_D, ref al_500US_D);
            SetValue(stbl_2MS_D, ref al_2MS_D);
            SetValue(stbl_5MS_D, ref al_5MS_D);
            SetValue(stbl_10MS_D, ref al_10MS_D);
            SetValue(stbl_30MS_D, ref al_30MS_D);
            SetValue(stbl_50MS_D, ref al_50MS_D);
            SetValue(stbl_10MS_D, ref al_10MS_D_1, ref al_10MS_D_2);
            SetValue(stbl_30MS_D, ref al_30MS_D_1, ref al_30MS_D_2, ref al_30MS_D_3, ref al_30MS_D_4);
            SetValue(stbl_50MS_D, ref al_50MS_D_1, ref al_50MS_D_2, ref al_50MS_D_3, ref al_50MS_D_4, ref al_50MS_D_5, ref al_50MS_D_6);



            alWaves = new ArrayList();
            alWaveNames = new ArrayList();
            alPlayWaveNames = new ArrayList();
            alPlayWaveRepeatTimes = new ArrayList();
            alPlayWaveMarkPoints = new ArrayList();

            InitParms();
            //ArrayList alWaves = new ArrayList();
            //ArrayList alWaveNames = new ArrayList();

            alWaves.Add(al_Start);
            alWaveNames.Add("start");
            alWaves.Add(al_End);
            alWaveNames.Add("end");

            alWaves.Add(al_interval);
            alWaveNames.Add("interv");

            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb100us.Checked))
            {
                alWaves.Add(al_100US_A);
                alWaveNames.Add("a_100us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb300us.Checked))
            {
                alWaves.Add(al_300US_A);
                alWaveNames.Add("a_300us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb500us.Checked))
            {
                alWaves.Add(al_500US_A);
                alWaveNames.Add("a_500us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb2ms.Checked))
            {
                alWaves.Add(al_2MS_A);
                alWaveNames.Add("a_2ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb5ms.Checked))
            {
                alWaves.Add(al_5MS_A);
                alWaveNames.Add("a_5ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb10ms.Checked))
            {
                alWaves.Add(al_10MS_A_1);
                alWaveNames.Add("a_10ms_1");
                alWaves.Add(al_10MS_A_2);
                alWaveNames.Add("a_10ms_2");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb30ms.Checked))
            {
                alWaves.Add(al_30MS_A_1);
                alWaveNames.Add("a_30ms_1");
                alWaves.Add(al_30MS_A_2);
                alWaveNames.Add("a_30ms_2");
                alWaves.Add(al_30MS_A_3);
                alWaveNames.Add("a_30ms_3");
                alWaves.Add(al_30MS_A_4);
                alWaveNames.Add("a_30ms_4");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4A.Checked || (rbUserDefined.Checked && cbA.Checked && cb50ms.Checked))
            {
                alWaves.Add(al_50MS_A_1);
                alWaveNames.Add("a_50ms_1");
                alWaves.Add(al_50MS_A_2);
                alWaveNames.Add("a_50ms_2");
                alWaves.Add(al_50MS_A_3);
                alWaveNames.Add("a_50ms_3");
                alWaves.Add(al_50MS_A_4);
                alWaveNames.Add("a_50ms_4");
                alWaves.Add(al_50MS_A_5);
                alWaveNames.Add("a_50ms_5");
                alWaves.Add(al_50MS_A_6);
                alWaveNames.Add("a_50ms_6");
            }

            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb100us.Checked))
            {
                alWaves.Add(al_100US_B);
                alWaveNames.Add("b_100us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb300us.Checked))
            {
                alWaves.Add(al_300US_B);
                alWaveNames.Add("b_300us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb500us.Checked))
            {
                alWaves.Add(al_500US_B);
                alWaveNames.Add("b_500us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb2ms.Checked))
            {
                alWaves.Add(al_2MS_B);
                alWaveNames.Add("b_2ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb5ms.Checked))
            {
                alWaves.Add(al_5MS_B);
                alWaveNames.Add("b_5ms");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb10ms.Checked))
            {
                alWaves.Add(al_10MS_B_1);
                alWaveNames.Add("b_10ms_1");
                alWaves.Add(al_10MS_B_2);
                alWaveNames.Add("b_10ms_2");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb30ms.Checked))
            {
                alWaves.Add(al_30MS_B_1);
                alWaveNames.Add("b_30ms_1");
                alWaves.Add(al_30MS_B_2);
                alWaveNames.Add("b_30ms_2");
                alWaves.Add(al_30MS_B_3);
                alWaveNames.Add("b_30ms_3");
                alWaves.Add(al_30MS_B_4);
                alWaveNames.Add("b_30ms_4");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4B.Checked || (rbUserDefined.Checked && cbB.Checked && cb50ms.Checked))
            {
                alWaves.Add(al_50MS_B_1);
                alWaveNames.Add("b_50ms_1");
                alWaves.Add(al_50MS_B_2);
                alWaveNames.Add("b_50ms_2");
                alWaves.Add(al_50MS_B_3);
                alWaveNames.Add("b_50ms_3");
                alWaves.Add(al_50MS_B_4);
                alWaveNames.Add("b_50ms_4");
                alWaves.Add(al_50MS_B_5);
                alWaveNames.Add("b_50ms_5");
                alWaves.Add(al_50MS_B_6);
                alWaveNames.Add("b_50ms_6");
            }

            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb20us.Checked))
            {
                alWaves.Add(al_20US_C);
                alWaveNames.Add("c_20us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb30us.Checked))
            {
                alWaves.Add(al_30US_C);
                alWaveNames.Add("c_30us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb50us.Checked))
            {
                alWaves.Add(al_50US_C);
                alWaveNames.Add("c_50us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb100us.Checked))
            {
                alWaves.Add(al_100US_C);
                alWaveNames.Add("c_100us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb300us.Checked))
            {
                alWaves.Add(al_300US_C);
                alWaveNames.Add("c_300us");
            }
            if (rbAutomatic4ABC.Checked || rbAutomatic4C.Checked || (rbUserDefined.Checked && cbC.Checked && cb500us.Checked))
            {
                alWaves.Add(al_500US_C);
                alWaveNames.Add("c_500us");
            }

            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb100us.Checked))
            {
                alWaves.Add(al_100US_D);
                alWaveNames.Add("d_100us");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb300us.Checked))
            {
                alWaves.Add(al_300US_D);
                alWaveNames.Add("d_300us");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb500us.Checked))
            {
                alWaves.Add(al_500US_D);
                alWaveNames.Add("d_500us");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb2ms.Checked))
            {
                alWaves.Add(al_2MS_D);
                alWaveNames.Add("d_2ms");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb5ms.Checked))
            {
                alWaves.Add(al_5MS_D);
                alWaveNames.Add("d_5ms");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb10ms.Checked))
            {
                alWaves.Add(al_10MS_D_1);
                alWaveNames.Add("d_10ms_1");
                alWaves.Add(al_10MS_D_2);
                alWaveNames.Add("d_10ms_2");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb30ms.Checked))
            {
                alWaves.Add(al_30MS_D_1);
                alWaveNames.Add("d_30ms_1");
                alWaves.Add(al_30MS_D_2);
                alWaveNames.Add("d_30ms_2");
                alWaves.Add(al_30MS_D_3);
                alWaveNames.Add("d_30ms_3");
                alWaves.Add(al_30MS_D_4);
                alWaveNames.Add("d_30ms_4");
            }
            if (rbAutomatic4D.Checked || (rbUserDefined.Checked && cbD.Checked && cb50ms.Checked))
            {
                alWaves.Add(al_50MS_D_1);
                alWaveNames.Add("d_50ms_1");
                alWaves.Add(al_50MS_D_2);
                alWaveNames.Add("d_50ms_2");
                alWaves.Add(al_50MS_D_3);
                alWaveNames.Add("d_50ms_3");
                alWaves.Add(al_50MS_D_4);
                alWaveNames.Add("d_50ms_4");
                alWaves.Add(al_50MS_D_5);
                alWaveNames.Add("d_50ms_5");
                alWaves.Add(al_50MS_D_6);
                alWaveNames.Add("d_50ms_6");
            }

            alPlayWaveNames = new ArrayList();
            alPlayWaveRepeatTimes = new ArrayList();
            alPlayWaveMarkPoints = new ArrayList();

            dTotalTime = 0;
            dTotalTime += AddData_A();
            dTotalTime += AddData_B();
            dTotalTime += AddData_C();
            dTotalTime += AddData_D();
            dTotalTime += 2;
            dMaxV = Utils.GetWaveMax(alWaves);
            dMinV = Utils.GetWaveMin(alWaves);

            PowerSupply ps = m_mf.GetPowerSupply();
            dPowerSupply = ps.GetPowerSupplyVoltage();
            Utils.CorrectWaveForm(dPowerSupply, ref alWaves);
            Utils.AddU0(dSampleRate, ref alWaves, ref alWaveNames, 
                        ref alPlayWaveNames, ref alPlayWaveRepeatTimes, ref alPlayWaveMarkPoints);

            dOutputVpp = Utils.GetWaveOutputVpp(alWaves);
            dAmpFactor = ps.GetAmpFactor();
        }

        struct structDeviation
        {
            public string strSampleInfo;
            public string strWorkMode;
            public string strHarness;
            public DataGridView dgvData;
        }
        private void IntiDgvData(ref DataGridView dgv)
        {
            dgv.ColumnCount = 8;
            dgv.Columns[0].Name = "100us";
            dgv.Columns[1].Name = "300us";
            dgv.Columns[2].Name = "500us";
            dgv.Columns[3].Name = "2ms";
            dgv.Columns[4].Name = "5ms";
            dgv.Columns[5].Name = "10ms";
            dgv.Columns[6].Name = "30ms";
            dgv.Columns[7].Name = "50ms";

            for (int i = 0; i < 4; i++)
            {
                dgv.Rows.Add("", "", "", "", "", "", "", "");
            }
        }
        private void SetDeviationData(ref DataGridView dgvData, string strType, string strT, string deviation)
        {
            int iRowIdx = -1;
            if (strType == "A")
                iRowIdx = 0;
            else if (strType == "B")
                iRowIdx = 1;
            else if (strType == "C")
                iRowIdx = 2;
            else if (strType == "D")
                iRowIdx = 3;

            dgvData.Rows[iRowIdx].Cells[strT].Value = deviation;
        }
        private string GetDeviation(string samplename, string workmode, string harness, string waveform, int iCol)
        {
            int iRowIdx = -1;
            if (waveform == "A")
                iRowIdx = 0;
            else if (waveform == "B")
                iRowIdx = 1;
            else if (waveform == "C")
                iRowIdx = 2;
            else if (waveform == "D")
                iRowIdx = 3;

            if (alData == null || alData.Count <= 0)
                return "";

            for (int i = 0; i < alData.Count; i++)
            {
                structDeviation st1 = (structDeviation)alData[i];
                if ((st1.strSampleInfo == samplename)
                    && (st1.strWorkMode == workmode)
                    && (st1.strHarness == harness))
                {
                    DataGridView dgv = st1.dgvData;
                    return dgv.Rows[iRowIdx].Cells[iCol].Value.ToString();
                }
            }
            return "";
        }
        ArrayList alData;
        MainForm m_mf;
        TreeView m_tv;
        internal void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
        }

        private void btnViewCal_Click(object sender, EventArgs e)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(tbCal.Text);
            hsf.Show();
        }

        private void btnViewTest_Click(object sender, EventArgs e)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            hsf.LoadHardwareSetup(tbTest.Text);
            hsf.Show();
        }

        public void SetCommonParms(FordCommonParmsForm bbf)
        {
        }
        private WaveForm m_wf;
        public void SetWaveForm( WaveForm wf)
        {
            m_wf = wf;
        }

        private void nudU1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudU2_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nud_t1_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void tb_tr_TextChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void tb_tf_TextChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void nudTestCycles_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        public void GetTestParms(ref structARBParms st, ref string strHwTest, ref Image img)
        {
            BuildWave();
            st.alWaves = alWaves;
            st.alWaveNames = alWaveNames;
            st.alPlayWaveNames = alPlayWaveNames;
            st.alPlayWaveRepeatTimes = alPlayWaveRepeatTimes;
            st.alPlayWaveMarkPoints = alPlayWaveMarkPoints;
            st.dSampleRate = dSampleRate;
            st.dFrontTime = 3;
            st.dEndTime = 3;
            st.dTotalTime = GetTotalTime();
            st.dVpp = dOutputVpp;
            st.dMaxV = dMaxV;
            st.dMinV = dMinV;
            st.bMonV = true;
            st.bMonI = true;
            st.bCapture = true;

            strHwTest = tbTest.Text;
            img = pictureBox1.Image;
        }

        private bool LoadCalDevices(ref structCalDevices st)
        {
            HardwareSetupForm hsf = m_mf.GetHardwareSetupForm();
            string name = tbCal.Text;
            return WaveUtils.LoadCalDevices(m_mf, tbCal.Text, ref st);
        }

        public bool GetCalParms( string strDir, 
                                ref structARBParms stARBParms, ref string strHwCal, 
                                ref ArrayList alOscCalParms, ref Image img)
        {
            BuildWave();
            stARBParms.alWaves = alWaves;
            stARBParms.alWaveNames = alWaveNames;
            stARBParms.alPlayWaveNames = alPlayWaveNames;
            stARBParms.alPlayWaveRepeatTimes = alPlayWaveRepeatTimes;
            stARBParms.alPlayWaveMarkPoints = alPlayWaveMarkPoints;
            stARBParms.dSampleRate = dSampleRate;
            stARBParms.dFrontTime = 3;
            stARBParms.dEndTime = 3;
            stARBParms.dTotalTime = GetTotalTime();
            stARBParms.dVpp = dOutputVpp;
            stARBParms.dMaxV = dMaxV;
            stARBParms.dMinV = dMinV;

            strHwCal = tbCal.Text;
            img = pictureBox1.Image;

            int iCalPort = 0;
            string strCalCoupleMode = "";
            double dCalProbeScale = 1;
            WaveUtils.GetCalParms(m_mf, tbCal.Text, ref iCalPort, ref strCalCoupleMode, ref dCalProbeScale);

            structOscCalParms st = new structOscCalParms();
            st.strTriggerSource = "CH" + (iCalPort + 1);
            st.dProbeScale = dCalProbeScale;
            st.strCoupleMode = strCalCoupleMode;

            st.strCalTitle = "Rise";
            st.strTriggerType = "Auto";
            st.strTriggerMode = "Rise";
            st.dTriggerLevel = (dU1 + dU2) / 2;
            st.dTimeRange = d_tr * 4;
            st.strSaveFileName = strDir + "\\Rise.png";
            alOscCalParms.Add( st );

            structOscCalParms st1 = new structOscCalParms();
            st1.strTriggerSource = "CH" + (iCalPort + 1);
            st1.dProbeScale = dCalProbeScale;
            st1.strCoupleMode = strCalCoupleMode;

            st1.strCalTitle = "Fall";
            st1.strTriggerType = "Auto";
            st1.strTriggerMode = "Fall";
            st1.dTriggerLevel = (dU1 + dU2) / 2;
            st1.dTimeRange = d_tf * 4;
            st1.strSaveFileName = strDir + "\\Fall.png";
            alOscCalParms.Add( st1 );

            structOscCalParms st2 = new structOscCalParms();
            st2.strTriggerSource = "CH" + (iCalPort + 1);
            st2.dProbeScale = dCalProbeScale;
            st2.strCoupleMode = strCalCoupleMode;

            st2.strCalTitle = "Full";
            st2.dFrontTime = 3;
            st2.dEndTime = 3;
            st2.strTriggerType = "Roll";
            st2.strTriggerMode = "";
            st2.dTriggerLevel = 0;
            st2.dTimeRange = GetTotalTime() + st.dFrontTime + st.dEndTime;
            st2.strSaveFileName = strDir + "\\Wave.png";
            alOscCalParms.Add(st2);

            return true;
        }

        public Panel GetPanel()
        {
            return panel2;
        }

        private void waveChart1_Load(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void btnCali_Click(object sender, EventArgs e)
        {
            CI260_CaliForm cali = new CI260_CaliForm(this, m_mf, m_tv, dSampleRate, tbTest.Text);
            cali.Show();
        }

        private void btnSampleInfo_Click(object sender, EventArgs e)
        {
            //SamplesForm sf = new SamplesForm(stblSampleInfo);
            //if (sf.ShowDialog() == DialogResult.OK)
            //{
            //    stblSampleInfo = sf.GetData();
            //}
        }

        private void btnDeviation_Click(object sender, EventArgs e)
        {
            if (stblSequencies == null || stblSequencies.RowCount <= 0)
                return;

            long lTime = DateTime.Now.Ticks;
            double dTime = Convert.ToDouble((lTime - lStartTime)) / 1E+7;
            string strType = stblSequencies.GetValue(stblSequencies.RowCount - 1, 1).ToString();
            string strT = stblSequencies.GetValue(stblSequencies.RowCount - 1, 2).ToString();

            for (int i = 0; i < stblSequencies.RowCount; i++)
            {
                double time = Convert.ToDouble(stblSequencies.GetValue(i, 0));
                if (dTime <= time)
                {
                    strType = stblSequencies.GetValue(i, 1).ToString();
                    strT = stblSequencies.GetValue(i, 2).ToString();
                    break;
                }
            }
            DeviationDialogForm ddf = new DeviationDialogForm();
            if (ddf.ShowDialog() == DialogResult.OK)
            {
                if (alData == null)
                {
                    alData = new ArrayList();
                }
                for (int i = 0; i < alData.Count; i++)
                {
                    structDeviation st = (structDeviation)alData[i];
                    if (st.strSampleInfo == strCurSampleName
                        && st.strWorkMode == strCurWorkMode
                        && st.strHarness == strCurHarness)
                    {
                        SetDeviationData(ref st.dgvData, strType, strT, ddf.GetDeviation());

                        return;
                    }
                }
                structDeviation st1 = new structDeviation();
                st1.strSampleInfo = strCurSampleName;
                st1.strWorkMode = strCurWorkMode;
                st1.strHarness = strCurHarness;
                st1.dgvData = new DataGridView();
                st1.dgvData.AllowUserToAddRows = false;
                IntiDgvData(ref st1.dgvData);

                SetDeviationData(ref st1.dgvData, strType, strT, ddf.GetDeviation());
                alData.Add(st1);
            }
        }
    }
}