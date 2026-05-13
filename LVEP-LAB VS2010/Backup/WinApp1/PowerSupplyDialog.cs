using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DriverIf;
using LFILAB.Devices;

namespace LFILAB
{
    public partial class PowerSupplyDialog : Form
    {
        MainForm m_mf;
        TreeView m_tv;
        SgIf sgIf;

        public PowerSupplyDialog(MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_mf = mf;
            m_tv = tv;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSG();
                sgIf.SetDC();
                sgIf.SetDCOffset(Convert.ToDouble(numericUpDown1.Value));
                sgIf.SetTestID(cbxTestID.Text);
                sgIf.PowerOn();
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSG();
                sgIf.PowerOff();
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }

        private void LoadSG()
        {
            GlobalCfgForm gcf = new GlobalCfgForm(m_mf, m_tv);
            gcf.LoadGlobalCfg();
            string sgTmpl = gcf.GetSGTmpl();
            SignalGeneratorForm sgf = m_mf.GetSignalGeneratorForm();
            sgf.LoadSignalGenerator(sgTmpl);
            structComm st = new structComm();
            sgf.GetCommParms(ref st);
            sgIf = Drivers.LoadSGDriver(st);
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSG();
                sgIf.Write("SetPrb " + cbxProbePort.Text + " " + cbxProbeSignalPort.Text + " " + cbxProbeHL.Text + "\r");
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSG();
                sgIf.Write("?PrbCtrl\r");
                System.Threading.Thread.Sleep(10);
                string result = sgIf.Read("");
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("SG not online!");
            }
        }
    }
}