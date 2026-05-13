using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMILAB
{
    public partial class ProgressForm : Form
    {
        bool bStop = false;

        public ProgressForm( )
        {
            InitializeComponent();
            label1.Text = "";
            timer1.Enabled = false;
            progressBar1.Value = 0;
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(progressBar1, 0, 1);
        }

        public void StartProgressBar( string str)
        {
            bStop = false;
            label1.Text = str;
            timer1.Enabled = true;
            progressBar1.Value = progressBar1.Step;
            this.Refresh();
            timer1.Start();
        }

        public void StopProgressBar()
        {
            bStop = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (bStop)
            {
                label1.Text = "Done";
                progressBar1.Value = 0;
                timer1.Stop();
                timer1.Enabled = false;
                bStop = false;
                return;
            }
            int iValue = progressBar1.Value;
            iValue += progressBar1.Step;
            if (iValue > progressBar1.Maximum)
                iValue = 1;
            progressBar1.Value = iValue;
            timer1.Start();
        }
    }
}