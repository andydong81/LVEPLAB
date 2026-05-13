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
using LFILAB;
using System.IO;

namespace LFILAB.WaveForms
{
    public partial class TTG_A12C : UserControl
    {
        SgIf m_sgIf = null;
        string m_strTestLevel = "";
        MainForm m_mf;
        TreeView m_tv;

        public TTG_A12C(string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            m_strTestLevel = testLevel;

            for (int i = 1000; i <= 10000; i += 500)
            {
                cbxSingleFreq.Items.Add(i.ToString());
            }
            for (int i = 15000; i <= 100000; i += 5000)
            {
                cbxSingleFreq.Items.Add(i.ToString());
            }
            cbxSingleFreq.Text = "1000";

            if (testLevel == Const.FMC1278.TTG_A12C.strCI220)
                cbxTestID.Text = "CI220";
            else if (testLevel == Const.FMC1278.TTG_A12C.strRI130)
                cbxTestID.Text = "RI130";
            else if (testLevel == Const.FMC1278.TTG_A12C.strRI150)
                cbxTestID.Text = "RI150";
        }

        public void SetMainForm(MainForm mf, TreeView tv)
        {
            m_mf = mf;
            m_tv = tv;
        }

        public SimpleTable GetWaveData()
        {
            if (cbxTestID.Text == "CI220")
            {
                double dVP = 5;
                double dVN = 0;
                double dDutyCycle = 0.1;
                double dFreq = 2;

                int iTotalPoints = 20000;
                double dSampleInterval = 1.0 / dFreq / iTotalPoints;
                double dT = 0;
                SimpleTable stbl = new SimpleTable(2);
                int iNum = Convert.ToInt32(iTotalPoints * dDutyCycle);
                for (int i = 0; i < iNum; i++)
                {
                    stbl.AddRow(dT, dVP);
                    dT += dSampleInterval;
                }
                iNum = iTotalPoints - iNum;
                for (int i = 0; i < iNum; i++)
                {
                    stbl.AddRow(dT, dVN);
                    dT += dSampleInterval;
                }
                return stbl;
            }
            else if (cbxTestID.Text == "RI130")
            {
                SimpleTable stbl = new SimpleTable(2);
                stbl.AddRow(1, 7);
                stbl.AddRow(5, 1);
                stbl.AddRow(1, 5);
                stbl.AddRow(2, 1);
                stbl.AddRow(7, 1);
                stbl.AddRow(1, 3);
                stbl.AddRow(7, 1);
                stbl.AddRow(1, 7);
                stbl.AddRow(3, 1);
                stbl.AddRow(1, 5);
                stbl.AddRow(1, 1);
                stbl.AddRow(1, 0);
                double dVP = 5;
                double dVN = 0;
                double dT = 50;

                SimpleTable stblData = new SimpleTable(2);
                double dTime = 0;
                double dSampleInterval = 0.0001;
                int iNum = Convert.ToInt32(100 / 1000.0 / dSampleInterval);
                for (int i = 0; i < iNum; i++)
                {
                    stblData.AddRow(dTime, dVN);
                    dTime += dSampleInterval;
                }

                for (int i = 0; i < stbl.RowCount; i++)
                {
                    int iHigh = Convert.ToInt32(stbl.GetValue(i, 0));
                    int iLow = Convert.ToInt32(stbl.GetValue(i, 1));
                    int iNumHigh = Convert.ToInt32(dT / 1000.0 / dSampleInterval * iHigh);
                    int iNumLow = Convert.ToInt32(dT / 1000.0 / dSampleInterval * iLow);
                    for (int j = 0; j < iNumHigh; j++)
                    {
                        stblData.AddRow(dTime, dVP);
                        dTime += dSampleInterval;
                    }
                    for (int j = 0; j < iNumLow; j++)
                    {
                        stblData.AddRow(dTime, dVN);
                        dTime += dSampleInterval;
                    }
                }

                iNum = Convert.ToInt32(1000 / 1000.0 / dSampleInterval);
                for (int i = 0; i < iNum; i++)
                {
                    stblData.AddRow(dTime, dVN);
                    dTime += dSampleInterval;
                }

                return stblData;
            }
            else if (cbxTestID.Text == "RI150")
            {
                waveChart1.SetYAxisTitle("Ipp(A)");
                waveChart1.SetXAxisTitle("Frequency(Hz)");
                SimpleTable stblData = new SimpleTable(2);
                stblData.AddRow(1000, 6);
                stblData.AddRow(10000, 6);
                stblData.AddRow(100000, 0.6);

                return stblData;
            }
            else
                return new SimpleTable(2);
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
            waveChart1.ClearLine();
            waveChart1.ShowLine(stbl);
            waveChart1.Refresh();
        }

        public void AddToXml(XmlDocument xmlDoc, XmlElement root, string nodename)
        {
            XmlElement xe1 = xmlDoc.CreateElement(nodename);
            xe1.SetAttribute("genre", nodename);//设置该节点genre属性 
            XmlElement xe2;

            xe2 = xmlDoc.CreateElement("TESTID");
            xe2.InnerText = cbxTestID.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTMODE");
            xe2.InnerText = cbxTestMode.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTPULSE");
            xe2.InnerText = cbxTestPulse.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("CONTINUOUS");
            xe2.InnerText = cbContinuouse.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("SINGLEFRQENABLE");
            xe2.InnerText = cbRI150SingleFreq.Checked ? "true" : "false";
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("FREQ");
            xe2.InnerText = cbxSingleFreq.Text;
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("RI150DWELLTIME");
            xe2.InnerText = nudRI150DwellTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("TESTREPORT");
            xe2.InnerText = tbReport.Text;
            xe1.AppendChild(xe2);

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "TESTID")
                {
                    cbxTestID.Text = xe_1.InnerText;
                    continue;
                }

                if (xe_1.Name == "TESTMODE")
                {
                    cbxTestMode.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "TESTPULSE")
                {
                    cbxTestPulse.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "CONTINUOUS")
                {
                    cbContinuouse.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "SINGLEFRQENABLE")
                {
                    cbRI150SingleFreq.Checked = (xe_1.InnerText == "true") ? true : false;
                    continue;
                }
                if (xe_1.Name == "FREQ")
                {
                    cbxSingleFreq.Text = xe_1.InnerText;
                    continue;
                }
                if (xe_1.Name == "RI150DWELLTIME")
                {
                    nudRI150DwellTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }
                if (xe_1.Name == "TESTREPORT")
                {
                    tbReport.Text = xe_1.InnerText;
                    continue;
                }
            }
        }

        private double GetTestTime( string pulse, string mode )
        {
            if (pulse == "A1" && mode == "Mode1")
                return 120;
            else if (pulse == "A1" && mode == "Mode2")
                return 20;
            else if (pulse == "A2-1" && mode == "Mode1")
                return 120;
            else if (pulse == "A2-1" && mode == "Mode2")
                return 20;
            else if (pulse == "A2-1" && mode == "Mode3")
                return 20;
            else if (pulse == "A2-2" && mode == "Mode1")
                return 120;
            else if (pulse == "A2-2" && mode == "Mode2")
                return 20;
            else if (pulse == "A2-2" && mode == "Mode3")
                return 20;
            else if (pulse == "C1" && mode == "Mode2")
                return 20;
            else if (pulse == "C1" && mode == "Mode3")
                return 20;
            else if (pulse == "C2" && mode == "Mode2")
                return 20;
            else if (pulse == "C2" && mode == "Mode3")
                return 20;
            else
                return 0;

        }

        double dTotalTime = 0;
        public double GetTotalTime()
        {
            return dTotalTime;
        }

        WaveForm m_wf;
        SimpleTable stblTestSequence;
        bool bContinuous = false;
        string strTestID = "";
        int iTestSeq = -1;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            if (tbReport.Text != "")
            {
                string waveForm = "";
                if (cbxTestID.Text == "CI220")
                    waveForm = cbxTestPulse.Text + "|" + cbxTestMode.Text;
                else if (cbxTestID.Text == "RI130")
                    waveForm = cbxTestPulse.Text + "|" + cbxTestMode.Text;
                else
                {
                    if (cbRI150SingleFreq.Checked)
                    {
                        double freq = Convert.ToDouble(cbxSingleFreq.Text) / 1000;
                        waveForm = freq.ToString() + "kHz";
                    }
                    else
                        waveForm = "1kHz~100kHz";
                }

                StartTest st = new StartTest(m_mf, tbReport.Text, waveForm, m_wf);
                if (!st.Start())
                {
                    return false;
                }
            }

            /*if (tbReport.Text != "")
            {
                ReportCI220Tmpl rt = m_mf.GetReportCI220Tmpl();
                rt.LoadTestReport(tbReport.Text);
                SampleInfoTmpl sf = m_mf.GetSampleInfoTmpl();
                sf.LoadSampleInfo(rt.GetSampleInfoTmplName());
                rt.strProductName = sf.GetProductName();
                SampleSelection ss = new SampleSelection(sf.GetSampleInfo());
                if (ss.ShowDialog() == DialogResult.OK)
                {
                    string waveForm = "";
                    if (cbxTestID.Text == "CI220")
                        waveForm = cbxTestPulse.Text + "|" + cbxTestMode.Text;
                    else if (cbxTestID.Text == "RI130")
                        waveForm = cbxTestPulse.Text + "|" + cbxTestMode.Text;
                    else
                    {
                        if (cbRI150SingleFreq.Checked)
                        {
                            double freq = Convert.ToDouble(cbxSingleFreq.Text) / 1000;
                            waveForm = freq.ToString() + "kHz";
                        }
                        else
                            waveForm = "1kHz~100kHz";
                    }
                    m_wf.LoadTestReportTmpl(tbReport.Text);
                    if (m_wf.TestExists(waveForm, ss.GetSampleInfo()))
                    {
                        if (MessageBox.Show("Test has been done, Oeverwirte exist test?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                        {
                            return false;
                        }
                        else
                        {
                            m_wf.SelectUC(waveForm, ss.GetSampleInfo());
                            m_wf.SaveReportTmpl();
                        }
                    }
                    else
                    {
                        m_wf.CreateTestResultUC(ss.GetSampleInfo());
                        m_wf.SetWaveForm(waveForm);
                        m_wf.SaveReportTmpl();
                    }
                }
            }*/

            stblTestSequence = new SimpleTable(3);
            strTestID = cbxTestID.Text;
            if (cbxTestID.Text == "CI220")
            {
                stblTestSequence.AddRow(cbxTestPulse.Text, cbxTestMode.Text, GetTestTime(cbxTestPulse.Text, cbxTestMode.Text));
                bContinuous = cbContinuouse.Checked;

                dTotalTime = 0;
                for (int i = 0; i < stblTestSequence.RowCount; i++)
                {
                    dTotalTime += Convert.ToDouble(stblTestSequence.GetValue(i, 2));
                }
                iTestSeq = 0;
                m_sgIf.Write("TestID CI220\r");
                System.Threading.Thread.Sleep(10);
                SetCI220Parms(0);
                StartCI220();
                System.Threading.Thread.Sleep(10);

            }
            else if (cbxTestID.Text == "RI130")
            {
                stblTestSequence.AddRow(cbxTestPulse.Text, cbxTestMode.Text, GetTestTime(cbxTestPulse.Text, cbxTestMode.Text));
                bContinuous = cbContinuouse.Checked;

                dTotalTime = 0;
                for (int i = 0; i < stblTestSequence.RowCount; i++)
                {
                    dTotalTime += Convert.ToDouble(stblTestSequence.GetValue(i, 2));
                }
                iTestSeq = 0;
                m_sgIf.Write("TestID RI130\r");
                System.Threading.Thread.Sleep(10);
                SetRI130Parms(0);
                StartRI130();
            }
            else if (cbxTestID.Text == "RI150")
            {
                m_sgIf.Write("TestID RI150\r");
                System.Threading.Thread.Sleep(10);
                m_sgIf.Write("RI150SCND " + nudRI150DwellTime.Value.ToString() + "\r");
                System.Threading.Thread.Sleep(10);
                if (cbRI150SingleFreq.Checked)
                {
                    dTotalTime = Convert.ToDouble( nudRI150DwellTime.Value );
                    m_sgIf.Write("RI150 SINGLE:" + cbxSingleFreq.Text + "\r");
                    System.Threading.Thread.Sleep(10);
                    m_sgIf.Write("Start\r");
                    System.Threading.Thread.Sleep(10);
                }
                else
                {
                    dTotalTime = 0;
                    for (double val = 0.001; val < 0.010; val += 0.0005)
                    {
                        dTotalTime += Convert.ToDouble(nudRI150DwellTime.Value);
                    }
                    for (double val = 0.010; val <= 0.100; val += 0.001)
                    {
                        dTotalTime += Convert.ToDouble(nudRI150DwellTime.Value);
                    }

                    m_sgIf.Write("RI150 SWEEP\r");
                    System.Threading.Thread.Sleep(10);
                    m_sgIf.Write("Start\r");
                    System.Threading.Thread.Sleep(10);
                }
            }

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        private string GetMode(string mode)
        {
            if (mode == "Mode1")
                return "1";
            else if (mode == "Mode2")
                return "2";
            else if( mode == "Mode3" )
                return "3";
            else
                return "0";
        }

        public void Stop()
        {
            m_sgIf.Write("Stop\r");
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int iTime = 0;
            while( true )
            {
                System.Threading.Thread.Sleep(100);
                iTime += 100;
                if( iTime % 1000 == 0 )
                    backgroundWorker1.ReportProgress(iTime/10);

                if (backgroundWorker1.CancellationPending)
                    return;

                m_sgIf.Write("STATE?\r");
                System.Threading.Thread.Sleep(10);
                string result = m_sgIf.Read("");
                if (result.Contains("Stop"))
                {
                    if (strTestID == "RI150")
                        return;

                    if (bContinuous)
                        continue;

                    iTestSeq++;
                    if (iTestSeq >= stblTestSequence.RowCount)
                        return;

                    else if (strTestID == "CI220")
                    {
                        if (MessageBox.Show("Continue CI220? (Next step is " + GetCI220Hint(iTestSeq) + "?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            SetCI220Parms(iTestSeq);
                            StartCI220();
                        }
                        else
                            return;
                    }
                    else if (strTestID == "RI130")
                    {
                        if (MessageBox.Show("Continue RI130? (Next step is " + GetRI130Hint(iTestSeq) + "?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            SetRI130Parms(iTestSeq);
                            StartRI130();
                        }
                        else
                            return;
                    }
                }
            }
        }

        private string GetCI220Hint(int seq)
        {
            string pulse = Convert.ToString(stblTestSequence.GetValue(seq, 0));
            string mode = Convert.ToString(stblTestSequence.GetValue(seq, 1));

            return pulse + "," + mode;
        }

        private string GetRI130Hint(int seq)
        {
            string pulse = Convert.ToString(stblTestSequence.GetValue(seq, 0));
            string mode = Convert.ToString(stblTestSequence.GetValue(seq, 1));

            return pulse + "," + mode;
        }

        private void SetCI220Parms(int seq)
        {
            string pulse = Convert.ToString(stblTestSequence.GetValue(seq, 0));
            string mode = Convert.ToString(stblTestSequence.GetValue(seq, 1));

            mode = GetMode(mode);

            m_sgIf.Write("Pulse " + pulse+ "\r");
            System.Threading.Thread.Sleep(10);
            m_sgIf.Write("Mode " + mode + "\r");
            System.Threading.Thread.Sleep(10);
        }

        private void StartCI220()
        {
            if( bContinuous )
                m_sgIf.Write("Continue\r");
            else
                m_sgIf.Write("Start\r");
        }

        private void SetRI130Parms( int seq )
        {
            string pulse = Convert.ToString(stblTestSequence.GetValue(seq, 0));
            string mode = Convert.ToString(stblTestSequence.GetValue(seq, 1));

            mode = GetMode(mode);

            m_sgIf.Write("Pulse " + pulse + "\r");
            System.Threading.Thread.Sleep(10);
            m_sgIf.Write("Mode " + mode + "\r");
            System.Threading.Thread.Sleep(10);
        }

        private void StartRI130()
        {
            if (bContinuous)
                m_sgIf.Write("Continue\r");
            else
                m_sgIf.Write("Start\r");
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_wf.Finished(e.Cancelled);
            MessageBox.Show("Done!");
        }
        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }

        private void cbxTestID_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawWave();
        }

        private void btnRI150Cali_Click(object sender, EventArgs e)
        {
            RI150Cali ri150 = new RI150Cali(m_mf, m_tv);
            ri150.Show();
        }

        private void cbxTestPulse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTestPulse.Text == "A1")
            {
                cbxTestMode.Items.Clear();
                cbxTestMode.Items.Add("Mode1");
                cbxTestMode.Items.Add("Mode2");
            }
            else if ((cbxTestPulse.Text == "A2-1") || (cbxTestPulse.Text == "A2-2" ))
            {
                cbxTestMode.Items.Clear();
                cbxTestMode.Items.Add("Mode1");
                cbxTestMode.Items.Add("Mode2");
                cbxTestMode.Items.Add("Mode3");
            }
            else if ((cbxTestPulse.Text == "C-1") || (cbxTestPulse.Text == "C-2"))
            {
                cbxTestMode.Items.Clear();
                cbxTestMode.Items.Add("Mode2");
                cbxTestMode.Items.Add("Mode3");
            }
            cbxTestMode.SelectedIndex = 0;
        }

        private void btnOpenReport_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strFMC1278ReportDir, tbReport.Text, MainForm.strFMC1278ReportSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbReport.Text = openForm1.m_strTmplName;
            }
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            ReportCI220Tmpl rt = m_mf.GetReportCI220Tmpl();
            rt.LoadTestReport(tbReport.Text);
            rt.Show();
        }
    }
}