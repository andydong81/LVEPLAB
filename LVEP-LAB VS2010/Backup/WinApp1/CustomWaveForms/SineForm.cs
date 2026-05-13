using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class SineForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public SineForm()
        {
            InitializeComponent();
            nudFreq.Value = 0.00010M; //10ms
            nudPeriods.Value = 8;
            InitChart();
            RefreshChart();
        }

        public SineForm(structSineWaveForm st)
        {
            InitializeComponent();

            InitChart();
            try
            {
                nudUMax.Value = Convert.ToDecimal(st.dUmax);
                nudUMin.Value = Convert.ToDecimal(st.dUmin);
                nudFreq.Value = Convert.ToDecimal(st.dFreq);
                cbxPhase.Text = st.strPhase;
                totalTime.SetTime( st.strTotalTime);
                rbPeriods.Checked = st.bPeriod;
                rbTotalTime.Checked = !st.bPeriod;
                nudPeriods.Value = Convert.ToDecimal(st.dPeriods);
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

        private void RefreshChart()
        {
            fastLine.Clear();
            int iPoints = 2001;
            double dFreq = Convert.ToDouble(nudFreq.Value) * 1000000;
            double dTotalTime = GetTotalTime();
            double dStep = dTotalTime / iPoints;
            double dPhase = GetPhase();
            double dVMax = Convert.ToDouble(nudUMax.Value);
            double dVMin = Convert.ToDouble(nudUMin.Value);
            double dTime = 0;

            fastLine.Clear();
            for (int i = 0; i < iPoints; i++)
            {
                double dV = (dVMax + dVMin) / 2 + (dVMax - dVMin) / 2 * Math.Sin(dPhase + 2 * Math.PI * dFreq * dTime / 1000.0);
                fastLine.Add(dTime, dV);
                dTime += dStep;
            }

            tChart1.Refresh();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshChart();
        }

        private double GetTotalTime()
        {
            if (rbTotalTime.Checked)
                return totalTime.GetTime();

            double dPeriod = 1.0 / (Convert.ToDouble(nudFreq.Value) * 1000000); // s
            dPeriod *= 1000;  // s -> ms
            return Convert.ToDouble(nudPeriods.Value) * dPeriod;
        }

        private double GetPhase()
        {
            if (cbxPhase.Text.StartsWith("0"))
                return 0;
            else if (cbxPhase.Text.StartsWith("90"))
                return 0.5 * Math.PI;
            else if (cbxPhase.Text.StartsWith("180"))
                return Math.PI;
            else if( cbxPhase.Text.StartsWith( "270" ))
                return 1.5 * Math.PI;
            else
                return 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public void ExportData(ref structSineWaveForm st)
        {
            st.bPeriod = rbPeriods.Checked;
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUmin = Convert.ToDouble(nudUMin.Value);
            st.dFreq = Convert.ToDouble(nudFreq.Value);
            st.strPhase = cbxPhase.Text;
            st.strTotalTime = totalTime.GetTimeString();
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
        }
    }
}