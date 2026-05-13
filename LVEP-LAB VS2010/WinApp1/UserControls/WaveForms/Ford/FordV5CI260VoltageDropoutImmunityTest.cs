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
    public partial class FordV5CI260VoltageDropoutImmunityTest : UserControl
    {
        public FordV5CI260VoltageDropoutImmunityTest(string strTestLevel, string strTestSeverity, MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            m_mf = mf;
            m_tv = tv;
            tbCal.Text = "_16750_2_Cal";
            tbTest.Text = "_16750_2_Test";
            if (strTestLevel.Contains("WaveA"))
                pictureBox1.Image = LFILAB.Properties.Resources.CI260_WaveA;
            if (strTestLevel.Contains("WaveB"))
                pictureBox1.Image = LFILAB.Properties.Resources.CI260_WaveB;
            if (strTestLevel.Contains("WaveC"))
                pictureBox1.Image = LFILAB.Properties.Resources.CI260_WaveC;
            if (strTestLevel.Contains("WaveD"))
                pictureBox1.Image = LFILAB.Properties.Resources.CI260_WaveD;
            SetCI260TestLevel(strTestLevel, strTestSeverity);

        }
        string m_strType = "A";
        private void SetCI260TestLevel(string strTestLevel, string strTestSeverity)
        {
            cbxT.Items.Clear();
            if (strTestSeverity == "")
            {
                if ((strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveC_12V || strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveC_48V
                    || strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveC_5V || strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveC_3V))
                {
                    cbxT.Items.Add("20µs");
                    cbxT.Items.Add("30µs");
                    cbxT.Items.Add("50µs");
                    cbxT.Items.Add("100µs");
                    cbxT.Items.Add("300µs");
                    cbxT.Items.Add("500µs");
                }
                else
                {
                    cbxT.Items.Add("100µs");
                    cbxT.Items.Add("300µs");
                    cbxT.Items.Add("500µs");
                    cbxT.Items.Add("2ms");
                    cbxT.Items.Add("5ms");
                    cbxT.Items.Add("10ms");
                    cbxT.Items.Add("30ms");
                    cbxT.Items.Add("50ms");
                }

                cbxT.Text = "100µs";
            }
            else
            {
                if (strTestSeverity == Const.FMC1278.CI260.T.str20uS)
                    cbxT.Items.Add("20µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str30uS)
                    cbxT.Items.Add("30µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str50uS)
                    cbxT.Items.Add("50µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str100uS)
                    cbxT.Items.Add("100µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str300uS)
                    cbxT.Items.Add("300µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str500uS)
                    cbxT.Items.Add("500µs");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str2mS)
                    cbxT.Items.Add("2ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str5mS)
                    cbxT.Items.Add("5ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str10mS)
                    cbxT.Items.Add("10ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str30mS)
                    cbxT.Items.Add("30ms");
                else if (strTestSeverity == Const.FMC1278.CI260.T.str50mS)
                    cbxT.Items.Add("50ms");

                cbxT.SelectedIndex = 0;
            }

            m_strType = "A";
            switch (strTestLevel)
            {
                case Const.FMC1278.CI260.TestLevel.strWaveA_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveA_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveA_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveA_48V:
                    m_strType = "A";
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveB_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_48V:
                    m_strType = "B";
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveC_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_48V:
                    m_strType = "C";
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveD_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_48V:
                    m_strType = "D";
                    break;

                default:
                    break;
            }

            switch (strTestLevel)
            {
                case Const.FMC1278.CI260.TestLevel.strWaveA_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_3V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_3V:
                    nudU1.Value = 3M;
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveA_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_5V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_5V:
                    nudU1.Value = 5M;
                    break;
                case Const.FMC1278.CI260.TestLevel.strWaveA_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_12V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_12V:
                    nudU1.Value = 13.5M;
                    break;

                case Const.FMC1278.CI260.TestLevel.strWaveA_48V:
                case Const.FMC1278.CI260.TestLevel.strWaveB_48V:
                case Const.FMC1278.CI260.TestLevel.strWaveC_48V:
                case Const.FMC1278.CI260.TestLevel.strWaveD_48V:
                    nudU1.Value = 48M;
                    break;

                default:
                    break;
            }
            if (strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveD_12V || strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveD_48V)
                nudU2.Value = 5M;
            if (strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveD_5V)
                nudU2.Value = 4M;
            if (strTestLevel == Const.FMC1278.CI260.TestLevel.strWaveD_3V)
                nudU2.Value = 2.4M;
            //DrawWave();
        }

        public void SetCI260TestLevel(string testLevel)
        {
            SetCI260TestLevel(testLevel, "");
        }

        private double GetT()
        {
            string text = cbxT.Text;

            if (text.EndsWith("µs"))
            {
                text = text.TrimEnd("µs".ToCharArray());
                return Convert.ToDouble(text) / 1000000;
            }
            else if (text.EndsWith("ms"))
            {
                text = text.TrimEnd("ms".ToCharArray());
                return Convert.ToDouble(text) / 1000;
            }

            return 0;
        }

        double dSampleNumPerT = 20;

        public double selectSamlpeNumPerT()
        {
            string text = cbxT.Text;
            double dT = 0;
            if (text.EndsWith("µs"))
            {
                text = text.TrimEnd("µs".ToCharArray());
                dT = Convert.ToDouble(text) / 1000000;
            }
            else if (text.EndsWith("ms"))
            {
                text = text.TrimEnd("ms".ToCharArray());
                dT = Convert.ToDouble(text) / 1000;
            }
            return dT * dsampleNum;
        }
        const double dsampleT = 1.0 / 2000000;
        const double dsampleNum = 1.0 / dsampleT;


        public SimpleTable GetWaveData_1()//一个周期的点大于0.001s是1/10周期的点
        {
            double dLevel = Convert.ToDouble(nudU1.Value);
            //  dSampleNumPerT = selectSamlpeNumPerT();//一个周期的点
            int iSamplePoints = 0;
            if (GetT() > 0.001)
            {
                iSamplePoints = Convert.ToInt32((GetT() / 10) * dsampleNum);
            }
            iSamplePoints = Convert.ToInt32(GetT() * dsampleNum);

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iSamplePoints; i++)
            {
                stbl.AddRow(i, dLevel);
            }
            return stbl;
        }

        public SimpleTable GetUp_1()//一个周期的点大于0.001s是1/10周期的点
        {
            double dLevel = Convert.ToDouble(nudU1.Value);
            //  dSampleNumPerT = selectSamlpeNumPerT();//一个周期的点
            int iSamplePoints = 0;
            if (GetT() > 0.001)
            {
                iSamplePoints = Convert.ToInt32((GetT() / 10) * dsampleNum);
            }
            iSamplePoints = Convert.ToInt32(GetT() * dsampleNum);

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iSamplePoints; i++)
            {
                stbl.AddRow(i, dLevel);
            }
            return stbl;
        }

        public SimpleTable GetU1_1()//一个周期的点大于0.001s是1/10周期的点
        {
            double dLevel = Convert.ToDouble(nudU2.Value);
            //  dSampleNumPerT = selectSamlpeNumPerT();//一个周期的点
            int iSamplePoints = 0;
            if (GetT() > 0.001)
            {
                iSamplePoints = Convert.ToInt32((GetT() / 10) * dsampleNum);
            }
            iSamplePoints = Convert.ToInt32(GetT() * dsampleNum);

            SimpleTable stbl = new SimpleTable(2);
            for (int i = 0; i < iSamplePoints; i++)
            {
                stbl.AddRow(i, dLevel);
            }
            return stbl;
        }

        public SimpleTable GetWaveData_2()//us
        {
            double dVp = Convert.ToDouble(nudU1.Value);
            double dV1 = Convert.ToDouble(nudU2.Value);
            dSampleNumPerT = selectSamlpeNumPerT();//一个周期的点

            SimpleTable stbl = new SimpleTable(2);
            int iPoints = 0;

            if (m_strType == "A")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(iPoints, dVp - (dVp - dV1) * (j / 10.0));
                        iPoints++;
                    }

                    for (int j = 0; j < dSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(iPoints, dV1 + (dVp - dV1) * (j / 10.0));
                        iPoints++;
                    }

                    for (int j = 0; j < dSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }
            else if (m_strType == "B")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(iPoints, dVp - (dVp - dV1) * (j / 10.0));
                        iPoints++;
                    }
                    for (int j = 0; j < dSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(iPoints, dV1 + (dVp - dV1) * (j / 10.0));
                        iPoints++;
                    }
                    for (int j = 0; j < dSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }

                }

            }
            else if (m_strType == "C")
            {
                for (int j = 0; j < 10; j++)
                {
                    stbl.AddRow(iPoints, dVp - (dVp - dV1) * (j / 10.0));
                    iPoints++;
                }
                for (int j = 0; j < dSampleNumPerT; j++)
                {
                    stbl.AddRow(iPoints, dV1);
                    iPoints++;
                }
                for (int j = 0; j < 10; j++)
                {
                    stbl.AddRow(iPoints, dV1 + (dVp - dV1) * (j / 10.0));
                    iPoints++;
                }
            }
            else if (m_strType == "D")
            {
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(iPoints, dVp - (dVp - dV1) * (j / 10.0));
                        iPoints++;
                    }
                    for (int j = 0; j < dSampleNumPerT; j++)
                    {
                        stbl.AddRow(iPoints, dV1);
                        iPoints++;
                    }
                    for (int j = 0; j < 10; j++)
                    {
                        stbl.AddRow(iPoints, dV1 + (dVp - dV1) * (j / 10.0));
                        iPoints++;
                    }
                    for (int j = 0; j < dSampleNumPerT * i; j++)
                    {
                        stbl.AddRow(iPoints, dVp);
                        iPoints++;
                    }
                }
            }

            return stbl;
        }

        public SimpleTable GetWaveData()
        {
            double dPreTime = GetT() * 3;
            SimpleTable stbl_1 = GetWaveData_1();//一个周期的点大于0.001s是1/10周期点
            SimpleTable stbl_2 = GetWaveData_2();
            dSampleNumPerT = selectSamlpeNumPerT();
            SimpleTable stbl = new SimpleTable(2);
            int inum = 1;
            if(GetT() >= 0.0005)
                inum = 10;
            if (GetT() >= 0.005)
                inum = 100;
            for (int i = 0; i < stbl_1.RowCount; i = i + inum)
            {
                stbl.AddRow(stbl_1.GetValue(i, 0), stbl_1.GetValue(i, 1));
            }
            for (int i = 0; i < stbl_2.RowCount; i = i + inum)
            {
                stbl.AddRow(stbl_2.GetValue(i, 0), stbl_2.GetValue(i, 1));
            }
            for (int i = 0; i < stbl_1.RowCount; i = i + inum)
            {
                stbl.AddRow(stbl_1.GetValue(i, 0), stbl_1.GetValue(i, 1));
            }

            double dSampleT = GetT() * 1000 / dSampleNumPerT;  // ms
            for (int i = 0; i < stbl.RowCount; i ++)
            {
                stbl.SetValue(i, 0, dSampleT * i * inum);
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("U1");
            xe2.InnerText = nudU1.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("U2");
            xe2.InnerText = nudU2.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("t1");
            xe2.InnerText = nudDwellTimeBeforeTest.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tr");
            xe2.InnerText = nudDwellTimeAfterTest.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("tf");
            xe2.InnerText = nud_tf.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("FUNCTIONLEVEL");
            xe2.InnerText = cbxFunctionLevel.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);
                if (xe_1.Name == "U1")
                {
                    nudU1.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "U2")
                {
                    nudU2.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "t1")
                {
                    nudDwellTimeBeforeTest.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "tr")
                {
                    nudDwellTimeAfterTest.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "tf")
                {
                    nud_tf.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "FUNCTIONLEVEL")
                {
                    cbxFunctionLevel.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            InitParms();

            return dTotalTime + 1;
        }

        double dU1, dU2, d_t1, d_tr, d_tf, dV1, dVp;
        double dSampleRate, dSampleTime;
        int iTestCycles;
        double dOutputVpp;
        double dMaxV, dMinV;
        double dAmpFactor;
        double dT;
        double dPowerSupply;
        public void InitParms()
        {
            dU1 = Convert.ToDouble(nudU1.Value);
            dVp = dU1;
            dU2 = Convert.ToDouble(nudU2.Value);
            dV1 = dU2;
            d_t1 = Convert.ToDouble(nudDwellTimeBeforeTest.Value) * 60;

            d_tr = Convert.ToDouble(nudDwellTimeAfterTest.Value) / 1000;
            d_tf = Convert.ToDouble(nud_tf.Value) / 1000;
            iTestCycles = Convert.ToInt32(nudTestCycles.Value);

            dSampleRate = 2000000;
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
        double dTotalTime = 0;
        private void BuildWave()
        {
            alWaves = new ArrayList();
            alWaveNames = new ArrayList();
            alPlayWaveNames = new ArrayList();
            alPlayWaveRepeatTimes = new ArrayList();
            alPlayWaveMarkPoints = new ArrayList();

            InitParms();

            double dIntervalTime = GetT() * 100;
            double dSeperationTime = 20;  //s
            int iIntervalRepeatTimes = Convert.ToInt32(dSeperationTime / dIntervalTime);

            double dAttn = 1; // Convert.ToDouble(nudAttn.Value) / 100.0;
            ArrayList alData;
            ArrayList alDataDisperse;
            ArrayList alDataTDD = new ArrayList();
            ArrayList alDataTDU = new ArrayList();
            ArrayList alDataDown = new ArrayList();
            ArrayList alDataUp = new ArrayList();
            ArrayList alDataInterval = new ArrayList();
            int ITsampleNum = 0;
            dSampleNumPerT = selectSamlpeNumPerT();
            int intervalNum = Convert.ToInt32(1.0 / 1000.0 / dsampleT);//1ms
            dTotalTime = 0;
            ITsampleNum = Convert.ToInt32(GetT() / dsampleT) / 2;//已经选好TD/2了
            for (int j = 0; j < ITsampleNum; j++)
            {
                alDataTDD.Add(dV1);
            }
            for (int j = 0; j < ITsampleNum; j++)
            {
                alDataTDU.Add(dVp);
            }
            for (int j = 0; j < 10; j++)
            {
                alDataDown.Add(dVp - (dVp - dV1) * ((j + 1) / 10.0));
            }
            for (int j = 0; j < 10; j++)
            {
                alDataUp.Add(dV1 + (dVp - dV1) * ((j + 1) / 10.0));//up
            }
            for (int j = 0; j < intervalNum; j++)
            {
                alDataInterval.Add(dVp);
            }
            alWaves.Add(alDataInterval);
            alWaveNames.Add("intv_0");

            alWaves.Add(alDataTDD);
            alWaveNames.Add("tdd");
            alWaves.Add(alDataTDU);
            alWaveNames.Add("tdu");

            alWaves.Add(alDataDown);
            alWaveNames.Add("down");
            alWaves.Add(alDataUp);
            alWaveNames.Add("up");
            if (m_strType == "A" || m_strType == "D")
            {
                alData = new ArrayList();
                for (int i = 10; i >= 0; i--)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        alData.Add(dVp - (dVp - dV1) * ((j + 1) / 10.0));//down
                    }
                    for (int j = 0; j < ITsampleNum * 2; j++)
                    {
                        alData.Add(dV1);
                    }
                    for (int j = 0; j < 10; j++)
                    {
                        alData.Add(dV1 + (dVp - dV1) * ((j + 1) / 10.0));//up
                    }
                    for (int j = 0; j < ITsampleNum * 2 * i; j++)
                    {
                        alData.Add(dVp);
                    }
                }
                for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                {
                    for (int j = 10; j >= 0; j--)
                    {
                        dTotalTime += GetT();
                        dTotalTime += GetT() * j;
                    }
                    dTotalTime += Convert.ToDouble(nudDwellTimeAfterTest.Value + nudDwellTimeBeforeTest.Value);
                }

                switch (cbxT.Text)
                {
                    case "100µs":
                        alWaves.Add(alData);
                        alWaveNames.Add("u100");
                        for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                        {
                            alPlayWaveNames.Add("u100");
                            alPlayWaveRepeatTimes.Add(1);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("intv_0");
                            alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                            alPlayWaveMarkPoints.Add(10);
                        }


                        break;
                    case "300µs":
                        alWaves.Add(alData);
                        alWaveNames.Add("u300");
                        for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                        {
                            alPlayWaveNames.Add("u300");
                            alPlayWaveRepeatTimes.Add(1);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("intv_0");
                            alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                            alPlayWaveMarkPoints.Add(10);
                        }
                        break;
                    case "500µs":
                    case "2ms":
                    case "5ms":
                    case "10ms":
                    case "30ms":
                    case "50ms":
                        for (int i = 10; i > 0; i--)
                        {
                            alDataDisperse = new ArrayList();
                            for (int j = 0; j < (ITsampleNum / 20) * i; j++)
                            {
                                alDataDisperse.Add(dVp);
                            }
                            alWaves.Add(alDataDisperse);
                            alWaveNames.Add("m" + i.ToString());
                        }
                        for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                        {
                            for (int j = 10; j > 0; j--)
                            {
                                alPlayWaveNames.Add("down");
                                alPlayWaveRepeatTimes.Add(1);
                                alPlayWaveMarkPoints.Add(10);

                                alPlayWaveNames.Add("tdd");
                                alPlayWaveRepeatTimes.Add(2);
                                alPlayWaveMarkPoints.Add(10);

                                alPlayWaveNames.Add("up");
                                alPlayWaveRepeatTimes.Add(2);
                                alPlayWaveMarkPoints.Add(10);

                                alPlayWaveNames.Add("m" + j.ToString());
                                alPlayWaveRepeatTimes.Add(40);
                                alPlayWaveMarkPoints.Add(10);

                            }

                            alPlayWaveNames.Add("down");
                            alPlayWaveRepeatTimes.Add(1);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("tdd");
                            alPlayWaveRepeatTimes.Add(2);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("up");
                            alPlayWaveRepeatTimes.Add(1);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("intv_0");
                            alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                            alPlayWaveMarkPoints.Add(10);

                        }
                        break;
                    default:
                        break;
                }

            }
            if (m_strType == "B")
            {
                alData = new ArrayList();
                for (int i = 10; i > 0; i--)
                {
                    for (int j = 0; j < 20; j++)
                    {
                        alData.Add(dVp - (dVp - dV1) * ((j + 1) / 20.0));
                    }
                    for (int j = 0; j < Convert.ToInt32(ITsampleNum * 2) * i; j++)
                    {
                        alData.Add(dV1);
                    }
                    for (int j = 0; j < 20; j++)
                    {
                        alData.Add(dV1 + (dVp - dV1) * ((j + 1) / 20.0));
                    }
                    for (int j = 0; j < Convert.ToInt32(ITsampleNum * 2); j++)
                    {
                        alData.Add(dVp);
                    }

                }
                for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                {
                    for (int j = 10; j >= 0; j--)
                    {
                        dTotalTime += GetT();
                        dTotalTime += GetT() * i;
                    }
                    dTotalTime += Convert.ToDouble(nudDwellTimeAfterTest.Value + nudDwellTimeBeforeTest.Value);
                }
                switch (cbxT.Text)
                {
                    case "100µs":
                        alWaves.Add(alData);
                        alWaveNames.Add("b100u");
                        for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                        {
                            alPlayWaveNames.Add("b100u");
                            alPlayWaveRepeatTimes.Add(1);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("intv_0");
                            alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                            alPlayWaveMarkPoints.Add(10);
                        }
                        break;
                    case "300µs":
                        alWaves.Add(alData);
                        alWaveNames.Add("b300u");
                        for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                        {
                            alPlayWaveNames.Add("b300u");
                            alPlayWaveRepeatTimes.Add(1);
                            alPlayWaveMarkPoints.Add(10);

                            alPlayWaveNames.Add("intv_0");
                            alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                            alPlayWaveMarkPoints.Add(10);
                        }
                        break;
                    case "500µs":
                    case "2ms":
                    case "5ms":
                    case "10ms":
                    case "30ms":
                    case "50ms":
                        for (int i = 10; i > 0; i--)
                        {
                            alDataDisperse = new ArrayList();
                            for (int j = 0; j < (ITsampleNum / 20) * i; j++)
                            {
                                alDataDisperse.Add(dV1);
                            }
                            alWaves.Add(alDataDisperse);
                            alWaveNames.Add("b" + i.ToString());
                        }
                        for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                        {
                            for (int j = 10; j > 0; j--)
                            {
                                alPlayWaveNames.Add("down");
                                alPlayWaveRepeatTimes.Add(1);
                                alPlayWaveMarkPoints.Add(10);

                                alPlayWaveNames.Add("b" + j.ToString());
                                alPlayWaveRepeatTimes.Add(40);
                                alPlayWaveMarkPoints.Add(10);

                                alPlayWaveNames.Add("up");
                                alPlayWaveRepeatTimes.Add(1);
                                alPlayWaveMarkPoints.Add(10);

                                alPlayWaveNames.Add("tdu");
                                alPlayWaveRepeatTimes.Add(2);
                                alPlayWaveMarkPoints.Add(10);
                            }
                            alPlayWaveNames.Add("intv_0");
                            alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                            alPlayWaveMarkPoints.Add(10);
                        }
                        break;
                    default:
                        break;
                }
            }
            if (m_strType == "C")
            {
                alData = new ArrayList();
                for (int j = 0; j < 10; j++)
                {
                    alData.Add(dVp - (dVp - dV1) * ((j + 1) / 10.0));//down
                }
                for (int j = 0; j < Convert.ToInt32(ITsampleNum * 2); j++)
                {
                    alData.Add(dV1);
                }
                for (int j = 0; j < 10; j++)
                {
                    alData.Add(dV1 + (dVp - dV1) * ((j + 1) / 10.0));//up
                }
                alWaves.Add(alData);
                alWaveNames.Add("c");

                for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                {
                    dTotalTime += GetT();
                    dTotalTime += Convert.ToDouble(nudDwellTimeAfterTest.Value + nudDwellTimeBeforeTest.Value);
                }
                for (int i = 0; i < Convert.ToInt32(nudTestCycles.Value); i++)
                {
                    alPlayWaveNames.Add("c");
                    alPlayWaveRepeatTimes.Add(1);
                    alPlayWaveMarkPoints.Add(10);

                    alPlayWaveNames.Add("intv_0");
                    alPlayWaveRepeatTimes.Add(Convert.ToInt32(Convert.ToDouble(nudDwellTimeBeforeTest.Value + nudDwellTimeAfterTest.Value) / 0.001));
                    alPlayWaveMarkPoints.Add(10);
                }
            }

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
            //DrawWave();
        }

        private void nudTestCycles_ValueChanged(object sender, EventArgs e)
        {
            //DrawWave();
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
    }
}