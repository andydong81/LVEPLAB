using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DriverIf;

namespace LFILAB.WaveForms
{
    public partial class VW_EHV_9 : UserControl
    {
        SgIf m_sgIf = null;
        string m_strTestLevel;

        public VW_EHV_9( string testLevel)
        {
            InitializeComponent();
            waveChart1.SetYAxisTitle("U(V)");
            waveChart1.SetXAxisTitle("Time(s)");
            this.Dock = DockStyle.Fill;
            m_strTestLevel = testLevel;

            dataGridView1.Rows.Clear();
            if (testLevel == Const.FMC1278.CI210.strLevel1) 
            {
                dataGridView1.Rows.Add( 10, 50, 10, 0.2, 0.2);
                dataGridView1.Rows.Add(50, 1000, 50, 0.2, 0.2 );
                dataGridView1.Rows.Add(1000,10000,500,0.2,2);
                dataGridView1.Rows.Add(10000,100000,5000,2,2 );
            }
            else if (testLevel == Const.FMC1278.CI210.streLevel2)
            {
                dataGridView1.Rows.Add( 10,50,10,2,2 );
                dataGridView1.Rows.Add( 50,1000,50,2,2 );
                dataGridView1.Rows.Add( 1000,10000,500,2,2 );
            }
            else if (testLevel == Const.VolksWagen.EHV_9.strTestCase1_450VDC)
            {
                dataGridView1.Rows.Add(10, 1000, 10, 12, 12);
                dataGridView1.Rows.Add(1000, 5000, 100, 12, 24);
                dataGridView1.Rows.Add(5000, 10000, 100, 24, 24);
                dataGridView1.Rows.Add(10000, 40000, 1000, 24, 24);
                dataGridView1.Rows.Add(40000, 50000, 1000, 24, 8);
                dataGridView1.Rows.Add(50000, 150000, 1000, 8, 8);
            }
            else if (testLevel == Const.VolksWagen.EHV_9.strTestCase1_900VDC)
            {
                dataGridView1.Rows.Add(10, 1000, 10, 12, 15);
                dataGridView1.Rows.Add(1000, 5000, 100, 12, 32);
                dataGridView1.Rows.Add(5000, 10000, 100, 24, 32);
                dataGridView1.Rows.Add(10000, 40000, 1000, 24, 32);
                dataGridView1.Rows.Add(40000, 50000, 1000, 24, 15);
                dataGridView1.Rows.Add(50000, 150000, 1000, 8, 15);
            }
            else
            {

            }
            
            //DrawWave();
        }

        public SimpleTable GetWaveData()
        {
            double[] dFreqs = new double[] { 100, 200, 300 };
            double[] dAmpls = new double[] { 12, 24, 8 };
            int iSamplePoints = 600;
            double dTimeStep = 0.5 / 1000;  //second

            SimpleTable stbl = new SimpleTable(2);
            double dT = 0;
            for( int i = 0; i < dFreqs.Length; i ++ )
            {
                for( int j = 0; j < iSamplePoints; j ++ )
                {
                    stbl.AddRow( dT / 1000, dAmpls[i] * Math.Sin( 2 * Math.PI * dFreqs[i] * dT ) 
                                 + Convert.ToDouble(nudDCOffset.Value));
                    dT += dTimeStep;
                }
            }

            return stbl;
        }

        public void DrawWave()
        {
            SimpleTable stbl = GetWaveData();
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

            xe2 = xmlDoc.CreateElement("TIMES");
            xe2.InnerText = nudTimes.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DWELLTIME");
            xe2.InnerText = nudDwellTime.Value.ToString();
            xe1.AppendChild(xe2);

            xe2 = xmlDoc.CreateElement("DCOFFSET");
            xe2.InnerText = nudDCOffset.Value.ToString();
            xe1.AppendChild(xe2);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                string[] strs = new string[dataGridView1.ColumnCount];
                for (int j = 0; j < dataGridView1.ColumnCount; j++)
                {
                    strs[j] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                }
                xe2 = xmlDoc.CreateElement("DATA");
                xe2.InnerText = String.Join(",", strs);
                xe1.AppendChild(xe2);
            }

            root.AppendChild(xe1);
        }

        public void LoadFromXml(XmlElement xe)
        {
            dataGridView1.Rows.Clear();

            XmlNodeList xnl = xe.ChildNodes;
            for (int i = 0; i < xnl.Count; i++)
            {
                XmlElement xe_1 = (XmlElement)xnl.Item(i);

                if (xe_1.Name == "ATTN")
                {
                    nudAttn.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "TIMES")
                {
                    nudTimes.Value = Convert.ToInt32(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DWELLTIME")
                {
                    nudDwellTime.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DCOFFSET")
                {
                    nudDCOffset.Value = Convert.ToDecimal(xe_1.InnerText);
                    continue;
                }

                if (xe_1.Name == "DATA")
                {
                    string[] strs = xe_1.InnerText.Split(',');
                    dataGridView1.Rows.Add(strs);
                    continue;
                }
            }
        }

        public double GetTotalTime()
        {
            iTestCycles = Convert.ToInt32(nudTimes.Value);
            dDwellTime = Convert.ToDouble(nudDwellTime.Value);
            double dTotalTime = 0;
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                double dStartFreq = Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value);
                double dStopFreq = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);
                double dStep = Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value);
                dTotalTime += ((dStopFreq - dStartFreq) / dStep + 1);
            }
            return dTotalTime * iTestCycles;
        }

        SimpleTable stblData = null;
        double dDwellTime = 2;
        int iTestCycles = 0;
        double dAttn = 0.3;
        WaveForm m_wf;
        public bool Start(SgIf sg, WaveForm wf )
        {
            m_sgIf = sg;
            m_wf = wf;

            stblData = new SimpleTable( dataGridView1 );
            dDwellTime = Convert.ToDouble( nudDwellTime.Value );
            iTestCycles = Convert.ToInt32( nudTimes.Value );
            dAttn = Convert.ToDouble(nudAttn.Value) / 100.0;

            backgroundWorker1.RunWorkerAsync();
            return true;
        }

        public void Stop()
        {
            m_sgIf.PowerOff();
            if (backgroundWorker1.IsBusy)
                backgroundWorker1.CancelAsync();
        }

        private void GetAmpls(double dStart, double dStop, ref double[] dResult)
        {
            if( Math.Equals( dStart, dStop ))
            {
                for( int i = 0; i < dResult.Length; i ++ )
                {
                    dResult[i] = dStart;
                }
                return;
            }

            double dX = 1.0 / Convert.ToDouble(dResult.Length - 1) * Math.Log10(dStop / dStart);
            dX = Math.Pow(10, dX);
            for (int i = 0; i < dResult.Length; i++)
            {
                dResult[i] = dStart * Math.Pow(dX, i);
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            m_sgIf.Initialize();
            m_sgIf.SetDCOffset( Convert.ToDouble(nudDCOffset.Value) * dAttn );
            bool bPowerOn = false;

            for (int i = 0; i < iTestCycles; i++)
            {
                for (int j = 0; j < stblData.RowCount; j++)
                {
                    double dStartFreq = Convert.ToDouble(stblData.GetValue(j, 0));
                    double dStopFreq = Convert.ToDouble(stblData.GetValue(j, 1));
                    double dStep = Convert.ToDouble(stblData.GetValue(j, 2));
                    double dStartAmpl = Convert.ToDouble(stblData.GetValue(j, 3));
                    double dStopAmpl = Convert.ToDouble(stblData.GetValue(j, 4));

                    int iNums = Convert.ToInt32( (dStopFreq - dStartFreq) / dStep ) + 1;
                    double[] dAmpls = new double[iNums];
                    GetAmpls(dStartAmpl, dStopAmpl, ref dAmpls);

                    for (int n = 0; n < iNums; n++)
                    {
                        m_sgIf.SetCarrierFrequency((dStartFreq + dStep * n) / 1000000.0);
                        m_sgIf.SetPower(dAttn * dAmpls[n], "VPP");
                        if (!bPowerOn)
                        {
                            m_sgIf.PowerOn();
                            bPowerOn = true;
                        }

                        System.Threading.Thread.Sleep(Convert.ToInt32(dDwellTime * 1000));
                        if (backgroundWorker1.CancellationPending)
                            return;

                        backgroundWorker1.ReportProgress(0);
                    }
                }
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_wf.Finished(e.Cancelled);
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            m_wf.UpdateProgress();
        }

        public double GetAttn()
        {
            return Convert.ToDouble(nudAttn.Value) / 100.0;
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void nudDCOffset_ValueChanged(object sender, EventArgs e)
        {
            DrawWave();
        }
    }
}