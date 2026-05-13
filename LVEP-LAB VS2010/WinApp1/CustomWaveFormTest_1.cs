using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Xml;
using System.IO;
using DriverIf;
using LFILAB.Devices;

namespace LFILAB
{
    public partial class CustomWaveFormTest_1 : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        ArrayList alCustomWaves = new ArrayList();
        SimpleTable stblAdvanced = new SimpleTable(2);

        public CustomWaveFormTest_1(MainForm mf, TreeView tv)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.ShowIcon = false;

            this.MdiParent = mf;

            m_mf = mf;
            m_tv = tv;

            SetBtnStatus(true, true, true, false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!btnAddWaveForm.Enabled)
                return;

            CustomWave_UC_1 uc1 = new CustomWave_UC_1( m_mf, m_tv, this );
            tabControl1.TabPages.Add("CustomWave" + (tabControl1.TabPages.Count+1).ToString());
            tabControl1.TabPages[tabControl1.TabPages.Count - 1].Controls.Add(uc1);
            alCustomWaves.Add(uc1);
        }

        private void btnRemoveWaveForm_Click(object sender, EventArgs e)
        {
            if( !btnRemoveWaveForm.Enabled )
                return;

            int iIndex = tabControl1.SelectedIndex;
            if (iIndex>=0)
            {
                tabControl1.TabPages.RemoveAt(iIndex);
                alCustomWaves.RemoveAt(iIndex);
            }
            else
            {
                return;
            }
            
        }

        public void CreateXmlFile(string xmlFileName)
        {
            XmlDocument xmldoc = new XmlDocument();
            //加入XML的声明段落,<?xml version="1.0" encoding="gb2312"?>
            XmlDeclaration xmldecl;
            xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UNICODE", null);
            xmldoc.AppendChild(xmldecl);
            XmlNode root = xmldoc.CreateElement(m_strRoot);
            xmldoc.AppendChild(root);

            xmldoc.Save(xmlFileName);
        }

        public void AddCustomWaveFormTest(string tmplName)
        {
            if (Utils.IsFullPath(tmplName))
                AddCustomWaveFormTest(tmplName, false);
            else
                AddCustomWaveFormTest(tmplName, true);
        }

        public void AddCustomWaveFormTest(string tmplName, bool bAddNode)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplName))
                xmlFileName = tmplName;
            else
                xmlFileName = MainForm.strCustomWaveFormTestDir + "\\" + tmplName + MainForm.strCustomWaveFormTestSuffix;

            if (File.Exists(xmlFileName))
                File.Delete(xmlFileName);
            CreateXmlFile(xmlFileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode root = xmlDoc.SelectSingleNode(m_strRoot);
            XmlElement xe1 = xmlDoc.CreateElement(m_strNode);
            xe1.SetAttribute("genre", tmplName);//设置该节点genre属性 

            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC_1 uc1 = (CustomWave_UC_1)alCustomWaves[i];
                uc1.AddCustomWaveForm(xmlDoc, xe1, "WAVEFORM");
            }

            XmlElement xe2 = xmlDoc.CreateElement("SAMPLERATE");
            xe2.InnerText = nudSampleRate.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("OUTPUTVPP");
            xe2.InnerText = nudAmpFactor.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("TESTCYCLES");
            xe2.InnerText = nudTestCycles.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ADDZERO");
            xe2.InnerText = cbAddZero.Checked ? "true" : "false";
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("POWERSUPPLY");
            xe2.InnerText = nudPowerSupply.Value.ToString();
            xe1.AppendChild(xe2);
            xe2 = xmlDoc.CreateElement("ADVANCED");
            xe2.InnerText = cbAdvanced.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            for (int i = 0; i < stblAdvanced.RowCount; i++)
            {
                xe2 = xmlDoc.CreateElement("ADVANCEDDATA");
                //xe2.InnerText = String.Join(",", stblAdvanced.GetRow(i));
                string[] strs = new string[stblAdvanced.ColumnCount];
                for (int j = 0; j < strs.Length; j++)
                {
                    strs[j] = Convert.ToString( stblAdvanced.GetValue(i, j) );
                }
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
            xmlDoc.Save(xmlFileName);

            if (bAddNode)
            {
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
                int iImageIdx = MainForm.GetImageIndex(MainForm.strCustomWaveFormTestName);
                Utils.AddLeaf(tnRoot, tmplName, iImageIdx, iImageIdx);
            }
        }

        public void LoadCustomWaveFormTest()
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strCustomWaveFormTestDir, MainForm.strCustomWaveFormTestSuffix, MainForm.GetImageIndex(MainForm.strCustomWaveFormTestName));
        }

        string m_strRoot = "CUSTOMWAVEFORM";
        string m_strNode = "CUSTOMWAVEFORMINFO";
        public void LoadCustomWaveFormTest(string tmplname)
        {
            string xmlFileName = "";
            if (Utils.IsFullPath(tmplname))
            {
                if (!File.Exists(tmplname))
                    return;
                xmlFileName = tmplname;
            }
            else
                xmlFileName = MainForm.strCustomWaveFormTestDir + "\\" + tmplname + MainForm.strCustomWaveFormTestSuffix;

            if (!File.Exists(xmlFileName))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlFileName);
            XmlNode node = xmlDoc.SelectSingleNode(m_strRoot);
            if (node == null)
                return;

            alCustomWaves.Clear();
            XmlNodeList xnl = node.ChildNodes;
            XmlElement xe = (XmlElement)xnl.Item(0);
            XmlNodeList nls = xe.ChildNodes;//继续获取xe子节点的所有子节点 

            tabControl1.TabPages.Clear();
            stblAdvanced.Clear();
            cbAdvanced.Checked = false;
            for (int j = 0; j < nls.Count; j++)
            {
                XmlElement xe1 = (XmlElement)nls.Item(j);
                if (xe1.Name == "WAVEFORM")
                {
                    CustomWave_UC_1 uc1 = new CustomWave_UC_1(m_mf, m_tv, this);
                    tabControl1.TabPages.Add( "CustomWave" + (tabControl1.TabPages.Count+1).ToString());
                    tabControl1.TabPages[tabControl1.TabPages.Count - 1].Controls.Add(uc1);
                    alCustomWaves.Add(uc1);
                    uc1.LoadCustomWaveFormTest(xe1);
                    continue;
                }
                else if (xe1.Name == "SAMPLERATE")
                {
                    nudSampleRate.Value = Convert.ToDecimal(xe1.InnerText);
                }
                else if (xe1.Name == "OUTPUTVPP")
                {
                    nudAmpFactor.Value = Convert.ToDecimal(xe1.InnerText);
                }
                else if (xe1.Name == "TESTCYCLES")
                {
                    nudTestCycles.Value = Convert.ToDecimal(xe1.InnerText);
                }
                else if (xe1.Name == "ADDZERO")
                {
                    cbAddZero.Checked = (xe1.InnerText == "true") ? true : false;
                }
                else if (xe1.Name == "POWERSUPPLY")
                {
                    nudPowerSupply.Value = Convert.ToDecimal(xe1.InnerText);
                }
                else if (xe1.Name == "ADVANCED")
                {
                    cbAdvanced.Checked = (xe1.InnerText == "true") ? true : false;
                }
                else if (xe1.Name == "ADVANCEDDATA")
                {
                    string[] strs = xe1.InnerText.Split(',');
                    stblAdvanced.AddRow(strs);
                }
            }
        }

        public void DelCustomWaveForm(string tmplName)
        {
            string fileName = MainForm.strCustomWaveFormTestDir + "\\" + tmplName + MainForm.strCustomWaveFormTestSuffix;
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
                Utils.RemoveLeaf(tnRoot, tmplName);
            }
        }

        public void Edit(TreeNode tn)
        {
            if (tn == null)
                return;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();

            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strCustomWaveFormTestName);
            tbTemplateName.Text = Utils.GetTmplName(tnRoot, tn);
            LoadCustomWaveFormTest(tbTemplateName.Text);
            m_mf.LayoutMdi(MdiLayout.TileHorizontal);
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            m_mf.HideNavigateForm();
            this.Show();
            this.Activate();

            tbTemplateName.Text = "";
            tabControl1.TabPages.Clear();
            alCustomWaves.Clear();
            m_mf.LayoutMdi(MdiLayout.TileHorizontal);
        }

        bool bCanceled = false;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            for (int i = 0; i < iProgressNumm; i++)
            {
                System.Threading.Thread.Sleep(1000);
                backgroundWorker1.ReportProgress(i);
                if (bCanceled)
                {
                    return;
                }
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value++;
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!bCanceled)
            {
            }
            else
            {
            }

            bCanceled = false;
            SetBtnStatus(true, true, true, false);
        }

        private void btnSaveTmpl_Click(object sender, EventArgs e)
        {
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strCustomWaveFormTestDir, tbTemplateName.Text, MainForm.strCustomWaveFormTestSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                DelCustomWaveForm(saveForm1.m_strSavedTmplName);
                AddCustomWaveFormTest(saveForm1.m_strSavedTmplName);
                tbTemplateName.Text = saveForm1.m_strSavedTmplName;
            }
        }

        private void btnCancelTmpl_Click(object sender, EventArgs e)
        {
            this.Hide();
            m_mf.ShowNavitateForm();
        }

        private void CustomWaveFormTest_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            m_mf.ShowNavitateForm();
        }

        int iProgressNumm = 0;
        SgIf sgIf;
        int iInternalPort = 0;
        double dInternalR = 50;
        int iSegPoints = 65000;
        int iMaxPoints = 65535;

        ArrayList alData = new ArrayList();
        ArrayList alRepeat = new ArrayList();
        ArrayList alWaveNameList = new ArrayList();

        ArrayList alPlayWaveDataName = new ArrayList();
        ArrayList alPlayWaveRepeate = new ArrayList();
        ArrayList alPlayMarkPoints = new ArrayList();

        ArrayList alWaveData = new ArrayList();
        ArrayList alWaveName = new ArrayList();
        ArrayList alReapeate_1 = new ArrayList();

        double dTotalTime = 0;

        private void CreateData()
        {
            alData = new ArrayList();
            alRepeat = new ArrayList();
            alWaveNameList = new ArrayList();

            alWaveData = new ArrayList();
            alWaveName = new ArrayList();
            alReapeate_1 = new ArrayList();

            dTotalTime = 0;
            ArrayList alTmp = new ArrayList();
            int repeat = 0;
            for (int i = 0; i < alCustomWaves.Count; i++)//alCustomWaves自定义窗体数组
            {
                CustomWave_UC_1 uc1 = (CustomWave_UC_1)alCustomWaves[i];//定义自定义窗体
                ArrayList alDownloadData = uc1.GetWaveData();//从自定窗体中获取波形数据
                repeat = uc1.GetRepeat();//从自定义窗体函数中获取repeat数量
                dTotalTime += uc1.GetTestTime() * repeat;//获取总的时间
                if (repeat > 1)
                {
                    if (alTmp.Count > 0)
                    {
                        alData.Add(alTmp);
                        alRepeat.Add(1);
                        alTmp = new ArrayList();
                    }
                    alData.Add(alDownloadData);
                    alRepeat.Add(repeat);
                    alWaveNameList.Add("CustomWave" + (i + 1));
                }
                else
                {
                    for (int j = 0; j < alDownloadData.Count; j++)
                    {
                        alTmp.Add((double)alDownloadData[j]);
                    }
                    if (alWaveNameList.Count <= alData.Count)
                    {
                        alWaveNameList.Add("CustomWave" + (i + 1));
                    }
                    else
                    {
                        string val = (string)alWaveNameList[alWaveNameList.Count - 1];
                        alWaveNameList[alWaveNameList.Count - 1] = val + "," + "CustomWave" + (i + 1);
                    }
                }
            }

            if (alTmp.Count > 0)
            {
                alData.Add(alTmp);
                alRepeat.Add(1);
            }

            int segNo = 1;
            for (int i = 0; i < alData.Count; i++)
            {
                ArrayList al = (ArrayList)alData[i];
                if ((int)alRepeat[i] > 1)
                {
                    alWaveData.Add(al);
                    alWaveName.Add("s" + segNo);
                    alReapeate_1.Add((int)alRepeat[i]);
                }
                else
                {
                    int seg = al.Count / iSegPoints;
                    int remain = al.Count % iSegPoints;
                    ArrayList alNum = new ArrayList();
                    for (int j = 0; j < seg; j++)
                    {
                        alNum.Add(iSegPoints);
                    }
                    if (remain >= 10)
                    {
                        alNum.Add(remain);
                    }
                    else
                    {
                        alNum[alNum.Count - 1] = (int)alNum[alNum.Count - 1] + remain;
                    }

                    int index = 0;
                    for (int j = 0; j < alNum.Count; j++)
                    {
                        ArrayList al_1 = new ArrayList();
                        int num = (int)alNum[j];
                        for (int k = 0; k < num; k++)
                        {
                            al_1.Add((double)al[index]);
                            index++;
                        }
                        alWaveData.Add(al_1);
                        alWaveName.Add("s" + segNo + "_" + j);
                        alReapeate_1.Add(1);
                    }
                }
                segNo++;
            }

            alPlayWaveDataName = new ArrayList();
            alPlayWaveRepeate = new ArrayList();
            alPlayMarkPoints = new ArrayList();

            int iTestCycles = Convert.ToInt32(nudTestCycles.Value);
            dTotalTime *= iTestCycles;
            if (!cbAddZero.Checked)
                iTestCycles = 1;

            for (int i = 0; i < iTestCycles; i++)
            {
                for (int j = 0; j < alWaveData.Count; j++)
                {
                    alPlayWaveDataName.Add((string)alWaveName[j]);
                    alPlayWaveRepeate.Add((int)alReapeate_1[j]);
                    alPlayMarkPoints.Add(10);
                }
            }
        }

        private bool CheckData()
        {
            int iTotalPoints = 0;

            for (int i = 0; i < alWaveData.Count; i++)
            {
                ArrayList al = (ArrayList)alWaveData[i];
                if (al.Count > iMaxPoints)
                {
                    MessageBox.Show("Too many points in data segment! (" + al.Count + ")");
                    return false;
                }
                iTotalPoints += al.Count;
            }
            if (iTotalPoints > 1000000)
            {
                MessageBox.Show("Total points too large! (" + iTotalPoints + ")" );
                return false;
            }
            if (alPlayWaveDataName.Count > 256)
            {
                MessageBox.Show("Too may data segments! (" + alPlayWaveDataName.Count + ")");
            }

            return true;
        }

        bool bSuperImposedSine = false;
        structSuperImposedSineForm m_stSuperImposedSine;
        int iSuperImposedSineTestCycles = 0;
        int iSuperImposedSineTestCount = 0;
        int iSuperImposedSineTestSubStep = 0;
        structTestDevices stTestDevices;
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!btnStart.Enabled)
                return;

            bSuperImposedSine = false;
            for (int i = 0; i < alCustomWaves.Count; i++)
            {
                CustomWave_UC_1 uc1 = (CustomWave_UC_1)alCustomWaves[i];//定义自定义窗体
                if (uc1.IsSuperImposedSine())
                {
                    bSuperImposedSine = true;
                    break;
                }
            }

            if (bSuperImposedSine)
            {
                if (alCustomWaves.Count > 1)
                {
                    MessageBox.Show("SuperImposedSine conflicts with other wave forms!");
                    return;
                }
                else
                {
                }
            }
            else
            {
                if (!cbAdvanced.Checked)
                {
                    CreateData();
                    if (!CheckData())
                        return;
                }
                else
                {
                    ArrayList al = new ArrayList();
                    for (int i = 0; i < tabControl1.TabPages.Count; i++)
                    {
                        al.Add(tabControl1.TabPages[i].Text);
                    }
                    CustomWaveAdvancedForm cwaf = new CustomWaveAdvancedForm(al);
                    cwaf.AddData(stblAdvanced);
                    if (cwaf.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                    stblAdvanced = cwaf.GetData();

                    alWaveData = new ArrayList();
                    alWaveName = new ArrayList();
                    ArrayList alWaveTime = new ArrayList();

                    alPlayWaveDataName = new ArrayList();
                    alPlayWaveRepeate = new ArrayList();
                    alPlayMarkPoints = new ArrayList();

                    int totalPoints = 0;
                    for (int i = 0; i < alCustomWaves.Count; i++)
                    {
                        CustomWave_UC_1 uc1 = (CustomWave_UC_1)alCustomWaves[i];
                        ArrayList alDownloadData = uc1.GetWaveData();
                        if (alDownloadData.Count > iMaxPoints)
                        {
                            MessageBox.Show("Too many points in " + tabControl1.TabPages[i].Text);
                            return;
                        }
                        totalPoints += alDownloadData.Count;
                        alWaveData.Add(alDownloadData);
                        alWaveName.Add("sa" + (i + 1));
                        alWaveTime.Add(uc1.GetTestTime());
                    }
                    if (totalPoints > 1000000)
                    {
                        MessageBox.Show("Too many points!");
                        return;
                    }

                    dTotalTime = 0;
                    int iTestCycles = Convert.ToInt32(nudTestCycles.Value);
                    if (!cbAddZero.Checked)
                        iTestCycles = 1;

                    for (int m = 0; m < iTestCycles; m++)
                    {
                        for (int i = 0; i < stblAdvanced.RowCount; i++)
                        {
                            int waveIdx = -1;
                            for (int j = 0; j < tabControl1.TabPages.Count; j++)
                            {
                                if (tabControl1.TabPages[j].Text == (string)stblAdvanced.GetValue(i, 0))
                                {
                                    waveIdx = j;
                                    break;
                                }
                            }
                            if (waveIdx < 0)
                            {
                                MessageBox.Show("Invalid wave in row " + (i + 1));
                                return;
                            }
                            alPlayWaveDataName.Add((string)alWaveName[waveIdx]);
                            alPlayWaveRepeate.Add(Convert.ToInt32(stblAdvanced.GetValue(i, 1)));
                            alPlayMarkPoints.Add(10);
                            dTotalTime += ((double)alWaveTime[waveIdx] * Convert.ToDouble(stblAdvanced.GetValue(i, 1)));
                        }
                    }

                    if (!cbAddZero.Checked)
                    {
                        dTotalTime *= iTestCycles;
                    }
                }
            }

            //GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);//new globlecfgform 
            //gcf.LoadGlobalCfg();//get globlecfgform parameters
            //string sgTmpl = gcf.GetSGTmpl();//get singal temple name
            //SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();//get singalgeneratorform instantiation
            //sgf.LoadSignalGenerator(sgTmpl);//get singalgeneratorform parameters
            //structComm st = new structComm();//create a structcomm
            //sgf.GetCommParms(ref st);//parameters save in the structcomm
            //sgIf = Drivers.LoadSGDriver(st);//instantiate the singalgenerator driver from structcomm parameters
            WaveUtils.LoadTestDevices(m_mf, "_16750_2_Test", "", false, false, false, ref stTestDevices);
            WaveUtils.InitTestDevices(stTestDevices, new structOscCalParms(), -20, 20);
            //dInternalR = st.bHighZ ? 1E+6 : 50;
            sgIf = stTestDevices.sgIf;
            iInternalPort = 0;
            sgIf.Initialize();

            if (!sgIf.Online())
            {
                MessageBox.Show("Signal generator not online!");
                return;
            }

            if (bSuperImposedSine)
            {
                iSuperImposedSineTestCount = 0;
                CustomWave_UC_1 uc1 = (CustomWave_UC_1)alCustomWaves[0];
                iSuperImposedSineTestCycles = Convert.ToInt32(nudTestCycles.Value) * uc1.GetRepeat();
                iSuperImposedSineTestSubStep = 0;
                m_stSuperImposedSine = uc1.GetSuperImposedSineParms();
                sgIf.Initialize();
                double totalTime = m_stSuperImposedSine.dTotalTime / 1000;
                if (m_stSuperImposedSine.bFreqWrap)
                    totalTime /= 2;
                sgIf.SetFreqSweep(m_stSuperImposedSine.dStartFreq / 1E+6, m_stSuperImposedSine.dStopFreq / 1E+6, 
                                  totalTime, m_stSuperImposedSine.bFreqLog, "SINE", 0);
                double dAmpFactor = Convert.ToDouble(nudAmpFactor.Value);
                double dVpp = m_stSuperImposedSine.dVpp / dAmpFactor;
                double dOffset = m_stSuperImposedSine.dOffst / dAmpFactor;
                sgIf.SetOffset(dOffset);
                sgIf.SetACPower(dVpp, "VPP");

                timerSuperImposedSine.Interval = Convert.ToInt32(totalTime * 1000);
                dTotalTime = m_stSuperImposedSine.dTotalTime / 1000 * iSuperImposedSineTestCycles;
                iProgressNumm = Convert.ToInt32(dTotalTime);
                progressBar1.Maximum = iProgressNumm;
                progressBar1.Value = 0;
                SetBtnStatus(false, false, false, true);

                PowerOn();
                sgIf.StartFreqSweep();
                backgroundWorker1.RunWorkerAsync();
                timerSuperImposedSine.Start();
                return;
            }
            else
            {
                double dSampleRate = Convert.ToDouble(nudSampleRate.Value) * 1000;
                double dPowerSupply = Convert.ToDouble(nudPowerSupply.Value);
                Utils.CorrectWaveForm(dPowerSupply, ref alWaveData);
                if (cbAddZero.Checked)
                {
                    Utils.AddU0(dSampleRate, ref alWaveData, ref alWaveName, ref alPlayWaveDataName, ref alPlayWaveRepeate, ref alPlayMarkPoints);
                    dTotalTime += 2;
                }
                if (alPlayWaveDataName.Count > 256)
                {
                    MessageBox.Show("Too many segments!");
                    return;
                }

                double dFactor = Convert.ToDouble(nudAmpFactor.Value);
                double dMax = -10000000, dMin = 10000000;
                for (int i = 0; i < alWaveData.Count; i++)
                {
                    ArrayList al = (ArrayList)alWaveData[i];
                    for (int j = 0; j < al.Count; j++)
                    {
                        if (dMax < (double)al[j])
                            dMax = (double)al[j];

                        if( dMin > (double)al[j] )
                            dMin = (double)al[j];
                    }
                }
                double dVpp = (dMax - dMin) / dFactor;

                timer1.Interval = Convert.ToInt32(dTotalTime * 1000);

                if (iInternalPort == 0)
                {
                    sgIf.SetSequence("mySeq", dSampleRate, alWaveData, alWaveName, alPlayWaveDataName, alPlayWaveRepeate, alPlayMarkPoints);
                    sgIf.SetACPower(dVpp, "VPP");
                }
                /*else
                {
                    sgIf.SetSequence_Port2("mySeq", dSampleRate, alWaveData, alWaveName, alPlayWaveDataName, alPlayWaveRepeate, alPlayMarkPoints);
                    sgIf.SetACPower_Port2(dVpp, "VPP");
                }*/
            }

            iProgressNumm = Convert.ToInt32(dTotalTime);
            progressBar1.Maximum = iProgressNumm;
            progressBar1.Value = 0;
            SetBtnStatus(false, false, false, true);

            PowerOn();
            timer1.Start();
            backgroundWorker1.RunWorkerAsync();
        }

        private void timerSuperImposedSine_Tick(object sender, EventArgs e)
        {
            if (m_stSuperImposedSine.bFreqWrap)
            {
                if (iSuperImposedSineTestSubStep == 0)
                {
                    sgIf.SetFreqSweep(m_stSuperImposedSine.dStopFreq / 1E+6, m_stSuperImposedSine.dStartFreq / 1E+6,
                                       m_stSuperImposedSine.dTotalTime / 1000 / 2, m_stSuperImposedSine.bFreqLog, "SINE", 0);
                    iSuperImposedSineTestSubStep = 1;
                }
                else
                {
                    iSuperImposedSineTestCount++;
                    if (iSuperImposedSineTestCount >= iSuperImposedSineTestCycles)
                    {
                        timerSuperImposedSine.Stop();
                        if (backgroundWorker1.IsBusy)
                            bCanceled = true;
                        sgIf.PowerOff();
                        sgIf.StopFreqSweep();
                        MessageBox.Show("Test Done!");
                    }
                    else
                    {
                        sgIf.SetFreqSweep(m_stSuperImposedSine.dStartFreq / 1E+6, m_stSuperImposedSine.dStopFreq / 1E+6,
                                           m_stSuperImposedSine.dTotalTime / 1000 / 2, m_stSuperImposedSine.bFreqLog, "SINE", 0);
                        iSuperImposedSineTestSubStep = 0;
                    }
                }
            }
            else
            {
                iSuperImposedSineTestCount++;
                if (iSuperImposedSineTestCount >= iSuperImposedSineTestCycles)
                {
                    timerSuperImposedSine.Stop();
                    if (backgroundWorker1.IsBusy)
                        bCanceled = true;
                    sgIf.PowerOff();
                    sgIf.StopFreqSweep();
                    MessageBox.Show("Test Done!");
                }
            }
        }

        private void PowerOn()
        {
            if (iInternalPort == 0)
                sgIf.PowerOn();
            else
                sgIf.PowerOn_Port2();
        }

        private void PowerOff()
        {
            if (iInternalPort == 0)
                sgIf.PowerOff();
            else
                sgIf.PowerOff_Port2();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!btnStop.Enabled)
                return;

            PowerOff();
            sgIf.StopFreqSweep();
            timer1.Stop();
            timerSuperImposedSine.Stop();
            if (backgroundWorker1.IsBusy)
                bCanceled = true;

            SetBtnStatus(true, true, true, false);
        }

        private void SetBtnStatus(bool b1, bool b2, bool b3, bool b4)
        {
            btnAddWaveForm.Enabled = b1;
            btnRemoveWaveForm.Enabled = b2;
            btnStart.Enabled = b3;
            btnStop.Enabled = b4;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();

            PowerOff();
            MessageBox.Show("Done!");
            SetBtnStatus(true, true, true, false);
        }

        public double GetSampleRate()
        {
            return Convert.ToDouble(nudSampleRate.Value) * 1000;
        }

        private void btnViewWave_Click(object sender, EventArgs e)
        {

        }

        private void btnWavePoints_Click(object sender, EventArgs e)
        {
            CreateData();

            WavePointsForm wpf = new WavePointsForm(alData, alRepeat, alWaveNameList);
            wpf.ShowDialog();
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            int iIndex = tabControl1.SelectedIndex;
            if (iIndex == 0 || iIndex < 0)
                return;

            Control control_1 = tabControl1.TabPages[iIndex].Controls[0];
            Control control_2 = tabControl1.TabPages[iIndex - 1].Controls[0];

            tabControl1.TabPages[iIndex].Controls.Clear();
            tabControl1.TabPages[iIndex].Controls.Add(control_2);
            tabControl1.TabPages[iIndex-1].Controls.Clear();
            tabControl1.TabPages[iIndex -1].Controls.Add(control_1);
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            int iIndex = tabControl1.SelectedIndex;
            if ((iIndex >= tabControl1.TabPages.Count - 1)
                || iIndex < 0)
            {
                return;
            }

            Control control_1 = tabControl1.TabPages[iIndex].Controls[0];
            Control control_2 = tabControl1.TabPages[iIndex + 1].Controls[0];

            tabControl1.TabPages[iIndex].Controls.Clear();
            tabControl1.TabPages[iIndex].Controls.Add(control_2);
            tabControl1.TabPages[iIndex + 1].Controls.Clear();
            tabControl1.TabPages[iIndex + 1].Controls.Add(control_1);
        }

    }
}