using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class ExpPulseForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public ExpPulseForm()
        {
            InitializeComponent();
            riseTime.SetTime("10msec");
            pulseWidth.SetTime("100msec");
            nudPeriods.Value = 2;
            InitChart();

            RefreshChart();
        }

        public ExpPulseForm(structExpPulseWaveForm st)
        {
            InitializeComponent();
            InitChart();

            try
            {
                nudUMax.Value = Convert.ToDecimal(st.dUmax);
                nudUMin.Value = Convert.ToDecimal(st.dUmin);
                nudUstar.Value = Convert.ToDecimal(st.dUstar);
                riseTime.SetTime(st.dRiseTime);
                pulseWidth.SetTime(st.dPulseWidth);
                nudPeriods.Value = Convert.ToDecimal(st.dPeriods);
                nudFreq.Value = Convert.ToDecimal(1.0 / st.dSignalTime / 1000);
            }
            catch
            {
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

            structExpPulseWaveForm st = new structExpPulseWaveForm();
            ExportData(ref st);

            double dOffset = st.dUmin;
            double dSlope = (st.dUmax - st.dUmin ) * 0.8 / st.dRiseTime;
            double dTime = 0;
            int periods = Convert.ToInt32( st.dPeriods );

            for (int i = 0; i < periods; i++)
            {
                fastLine.Add(dTime, st.dUmin);
                if (st.dUstar < st.dUmax)
                {
                    dTime += (st.dUstar - st.dUmin) / dSlope;
                    fastLine.Add(dTime, st.dUstar);
                    dTime += (st.dUmax - st.dUstar) / dSlope;
                    fastLine.Add(dTime, st.dUstar);
                }
                else
                {
                    dTime += (st.dUmax - st.dUmin) / dSlope;
                    fastLine.Add(dTime, st.dUmax);
                }

                double expPulseWidth = st.dPulseWidth - (st.dUmax - st.dUmin) * 0.9 / dSlope;
                double alpha = (Math.Log((st.dUmax - st.dUmin) * 0.1, Math.E) - Math.Log(st.dUmax - st.dUmin)) / expPulseWidth;

                int points = Convert.ToInt32(st.dSignalTime / st.dPulseWidth * 50);
                double step = st.dSignalTime / points;
                for (int j = 0; j < points; j++)
                {
                    double ampl = (st.dUmax - st.dUmin) * Math.Exp(alpha * step * j) + st.dUmin;
                    fastLine.Add(dTime, Math.Min(ampl, st.dUstar));
                    dTime += step;
                }
            }

            tChart1.Axes.Left.Maximum = st.dUmax;
            tChart1.Axes.Left.Minimum = st.dUmin;
            tChart1.Axes.Left.Automatic = false;
            tChart1.Refresh();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshChart();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public void ExportData(ref structExpPulseWaveForm st)
        {
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUmin = Convert.ToDouble(nudUMin.Value);
            st.dUstar = Convert.ToDouble(nudUstar.Value);
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
            st.dRiseTime = riseTime.GetTime();  // ms
            st.dPulseWidth = pulseWidth.GetTime(); // ms
            st.dSignalTime = 1.0 / Convert.ToDouble(nudFreq.Value * 1000000) * 1000; // ms
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
        }
    }
}