using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using LFILAB.Devices;
using System.Collections;
using System.IO;


namespace LFILAB.WaveForms
{
    public partial class RI150Cali : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        MonitorIf m_MonIf;
        SgIf m_SgIf;
        ArrayList alFreq;
        DataGridView dgvLimit;

        public RI150Cali( MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;

            alFreq = new ArrayList();
            for (double val = 0.001; val < 0.010; val += 0.0005)
            {
                alFreq.Add(val);
            }
            for (double val = 0.010; val <= 0.100; val += 0.001)
            {
                alFreq.Add(val);
            }

            dgvLimit = new DataGridView();
            dgvLimit.AllowUserToAddRows = false;
            dgvLimit.ColumnCount = 2;
            dgvLimit.Columns[0].Tag = "LOG";
            dgvLimit.Columns[1].Tag = "LIN";

            dgvLimit.Rows.Add( 0.001, 6 );
            dgvLimit.Rows.Add( 0.010, 6 );
            dgvLimit.Rows.Add( 0.100, 0.6);

            emsChart1.SetYCaption( "Ipp(A)" );
            emsChart1.SetXCaption( "Frequency(Hz)" );
            emsChart1.SetFrequencyRange(0.001, 0.100, true);
            emsChart1.AddLimitLine(dgvLimit, Color.Red, "Limit");
            emsChart1.SetLegend(false);
            emsChart1.tChart1.Axes.Left.Automatic = false;
            emsChart1.tChart1.Axes.Left.Minimum = 0;
            emsChart1.tChart1.Axes.Left.Maximum = 6;
            emsChart1.tChart1.Axes.Left.Automatic = false;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenForm openForm1 = new OpenForm(MainForm.strOcsilloscopeDir, tbOsilloscope.Text, MainForm.strOcsilloscopeSuffix);
            if (openForm1.ShowDialog() == DialogResult.OK)
            {
                tbOsilloscope.Text = openForm1.m_strTmplName;
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            TreeNode tnRoot = Utils.GetNode(m_tv, MainForm.strDeviceName, MainForm.strOcsilloscopeName);
            TreeNode tn = Utils.FindLeaf(MainForm.strOcsilloscopeDir, tnRoot, tbOsilloscope.Text);
            if (tn != null)
            {
                OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
                of.Edit(tn);
            }
        }

        int iCurFreqIdx = -1;
        double dCurFreq = 0;
        double dCoefficient = 0;
        double dVrm = 0;
        double dCurrent;
        int iInternalPort = -1;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            m_SgIf.Write("RI150CAL " + dCoefficient.ToString("#0.###") + "\r");
            System.Threading.Thread.Sleep(20);

            m_MonIf.SetFrequency(iInternalPort, dCurFreq);
            System.Threading.Thread.Sleep(300);
            dVrm = m_MonIf.GetLevel(iInternalPort);
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            double dLimit = Utils.CalculateY( dCurFreq, dgvLimit );
            tbOsilloscopReadVal.Text = dVrm.ToString("#0.###");
            double factor = Utils.CalculateY(dCurFreq, stblFactor);
            factor = Math.Pow(10, factor / 20);
            dCurrent = dVrm * factor * 2.828;
            tbCurrent.Text = dCurrent.ToString("#0.###");

            if (bStop)
                return;

            double diff = 20 * Math.Log10( dCurrent / dLimit );
            if ( (diff >= -0.15) && (diff <= 0.15))
            {
                m_SgIf.Write( "RI150FACC\r" );
                System.Threading.Thread.Sleep(20);
                m_SgIf.Write( "STOP150\r" );
                System.Threading.Thread.Sleep(20);

                emsChart1.AddNewPoint(dCurFreq, dCurrent, "Current");
                dataGridView1.Rows.Add((dCurFreq * 1000).ToString("#0.#"), dCoefficient.ToString("#0.###"));

                iCurFreqIdx ++;
                if( iCurFreqIdx >= alFreq.Count )
                {
                    m_SgIf.Write("SAVE\r");
                    MessageBox.Show( "Done!" );
                }
                else
                {
                    dCurFreq = (double)alFreq[iCurFreqIdx];
                    tbCurFreq.Text = dCurFreq.ToString();
                    m_SgIf.Write("RI150 SINGLE:" + (dCurFreq * 1000000).ToString() + "\r");
                    System.Threading.Thread.Sleep(20);
                    backgroundWorker1.RunWorkerAsync();
                }
            }
            else
            {
                dCoefficient = (dLimit / dCurrent);
                tbCoefficient.Text = dCoefficient.ToString( "#0.###" );
                backgroundWorker1.RunWorkerAsync();
            }
        }

        private bool LoadOscilloscope()
        {
            OcsilloscopeForm of = m_mf.GetOscilloscopeForm();
            of.LoadOcsilloscope( tbOsilloscope.Text );
            structComm stComm = new structComm();
            of.GetCommParms( ref stComm );
            m_MonIf = Drivers.LoadMonitorDriver( ref stComm );
            if( m_MonIf == null )
                return false;

            iInternalPort = stComm.iInternalPort;
            try
            {
                string result = m_MonIf.Online();
                if( result == "" )
                    return true;
            }
            catch
            {
            }

            return false;
        }

        private bool LoadSG()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            gcf.LoadGlobalCfg();
            string sgTmpl = gcf.GetSGTmpl();
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            sgf.LoadSignalGenerator(sgTmpl);
            structComm st = new structComm();
            sgf.GetCommParms(ref st);
            m_SgIf = Drivers.LoadSGDriver(st);

            return m_SgIf.Online();
        }

        SimpleTable stblFactor;
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!File.Exists(tbCurrentProbeFactor.Text))
            {
                MessageBox.Show("Please enter current probe factor!");
                return;
            }

            stblFactor = new SimpleTable(2);
            StreamReader sr = new StreamReader(tbCurrentProbeFactor.Text);
            string text = sr.ReadLine();
            while (text != null)
            {
                if( !text.StartsWith( "*"))
                    break;
                
                text = sr.ReadLine();
            }

            text = sr.ReadLine();
            while (text != null)
            {
                string[] strs = text.Split(',');
                stblFactor.AddRow(Convert.ToDouble(strs[0]), Convert.ToDouble(strs[1]));
                text = sr.ReadLine();
            }
            sr.Close();

            if (!LoadSG())
            {
                MessageBox.Show("TTG not online!");
                return;
            }

            if (!LoadOscilloscope())
            {
                MessageBox.Show("Oscilloscope not online!");
                return;
            }

            m_MonIf.Initialize();

            iCurFreqIdx = 0;
            dCurFreq = (double)alFreq[0];
            dCoefficient = 1.0;

            m_SgIf.Write("TestID RI150\r");
            tbCurFreq.Text = (dCurFreq * 1000).ToString();
            tbCoefficient.Text = dCoefficient.ToString();
            dataGridView1.Rows.Clear();
            bStop = false;

            m_SgIf.Write("RI150 SINGLE:" + (dCurFreq * 1000000).ToString() + "\r");
            System.Threading.Thread.Sleep(20);
            backgroundWorker1.RunWorkerAsync();
        }

        private void btnQueryACC_Click(object sender, EventArgs e)
        {
            if (!LoadSG())
                return;

            m_SgIf.Write("?RI150FACC\r");
            System.Threading.Thread.Sleep(20);
            string result = m_SgIf.Read("");
            MessageBox.Show(result);
            if (MessageBox.Show("Do you want to save to file?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    StreamWriter sw = new StreamWriter(saveFileDialog1.FileName, false, Encoding.Default);
                    string[] strs = result.Split('\n');
                    for (int i = 0; i < strs.Length; i++)
                    {
                        sw.WriteLine(strs[i]);
                    }
                    sw.Close();
                }
            }
        }

        bool bStop;
        private void btnStop_Click(object sender, EventArgs e)
        {
            bStop = true;
        }

        private void btnOpenCurrentProbeFactor_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                tbCurrentProbeFactor.Text = openFileDialog1.FileName;
            }
        }

    }
}