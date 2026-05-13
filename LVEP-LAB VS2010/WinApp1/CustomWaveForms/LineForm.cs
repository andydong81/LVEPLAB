using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class LineForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public LineForm()
        {
            InitializeComponent();
            totalTime.SetTime("70msec");
            InitChart();
            RefreshChart();
        }

        public LineForm(structLineWaveForm st)
        {
            InitializeComponent();
            InitChart();

            try
            {
                nudStartV.Value = Convert.ToDecimal(st.dUStart);
                nudStopV.Value = Convert.ToDecimal(st.dUStop);
                totalTime.SetTime(st.strTotalTime);
                RefreshChart();
            }
            catch
            {
                tChart1.Refresh();
            }
            RefreshChart();
        }

        private void InitChart()
        {
            tChart1 = new Steema.TeeChart.TChart();
            tChart1.Dock = DockStyle.Fill;
            panel1.Controls.Add(tChart1);
            fastLine = new Steema.TeeChart.Styles.FastLine();
            tChart1.Series.Add(fastLine);
            fastLine.Color = Color.Blue;

            tChart1.Legend.Visible = false;
            tChart1.Aspect.View3D = false;
            tChart1.Aspect.ElevationFloat = 345;
            tChart1.Aspect.RotationFloat = 345;
            tChart1.BackColor = System.Drawing.Color.White;
            tChart1.Header.Visible = false;
            tChart1.Panel.Bevel.Outer = Steema.TeeChart.Drawing.BevelStyles.None;

            tChart1.Axes.Left.Title.Caption = "Voltage(V)";
            tChart1.Axes.Bottom.Title.Caption = "Time(ms)";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void RefreshChart()
        {
            fastLine.Clear();
            fastLine.Add(0, Convert.ToDouble(nudStartV.Value));
            fastLine.Add(totalTime.GetTime(), Convert.ToDouble(nudStopV.Value));
            tChart1.Refresh();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshChart();
        }

        public void ExportData(ref structLineWaveForm st)
        {
            st.dUStart = Convert.ToDouble(nudStartV.Value);
            st.dUStop = Convert.ToDouble(nudStopV.Value);
            st.strTotalTime = totalTime.GetTimeString();
        }
    }
}