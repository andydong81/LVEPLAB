using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class ExpFallForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public ExpFallForm()
        {
            InitializeComponent();
            fallWidth.SetTime("100msec");
            nudPeriods.Value = 2;
            InitChart();

            RefreshChart();
        }

        public ExpFallForm(structExpFallWaveForm st)
        {
            InitializeComponent();
            InitChart();

            try
            {
                nudUMax.Value = Convert.ToDecimal(st.dUmax);
                nudUMin.Value = Convert.ToDecimal(st.dUmin);
                if (st.bFallWidth)
                {
                    rbWidth.Checked = true;
                    fallWidth.SetTime(st.dFallWidth);
                }
                else
                {
                    rbAlpha.Checked = true;
                    nudAlpha.Value = Convert.ToDecimal(st.dAlpha);
                }
                nudPeriods.Value = Convert.ToDecimal(st.iPeriods);
                nudSignalTime.Value = Convert.ToDecimal(st.dSignalTime);
                nudCutoffPercentage.Value = Convert.ToDecimal(st.dCutoffPercentage);
                riseTime.SetTime(st.dRiseTime);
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

            structExpFallWaveForm st = new structExpFallWaveForm();
            ExportData(ref st);

            double dAmpl = st.dUmax - st.dUmin;
            double dOffset = st.dUmin;
            double dFallTime = st.dFallWidth;
            double dRiseTime = st.dRiseTime;
            double dCutoff = st.dCutoffPercentage / 100;
            double dTime = 0;
            int periods = st.iPeriods;

            double alpha = 0;
            if (rbAlpha.Checked)
                alpha = Convert.ToDouble(nudAlpha.Value);
            else
                alpha = Math.Log(dCutoff, Math.E) / dFallTime;

            int points = 500;
            double step = ( st.dSignalTime - st.dRiseTime ) / points;
            for (int i = 0; i < periods; i++)
            {
                fastLine.Add(dTime, st.dUmin);
                dTime += dRiseTime;
                fastLine.Add(dTime, st.dUmax );

                for (int j = 0; j < points; j++)
                {
                    double dV = dAmpl * Math.Exp(alpha * step * j) + dOffset;
                    fastLine.Add(dTime, dV);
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

        public void ExportData(ref structExpFallWaveForm st)
        {
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUmin = Convert.ToDouble(nudUMin.Value);
            st.iPeriods = Convert.ToInt32(nudPeriods.Value);
            st.bFallWidth = rbWidth.Checked;
            st.dFallWidth = fallWidth.GetTime();
            st.dRiseTime = riseTime.GetTime();
            st.dAlpha = Convert.ToDouble(nudAlpha.Value);
            st.dSignalTime = Convert.ToDouble(nudSignalTime.Value);
            st.dCutoffPercentage = Convert.ToDouble(nudCutoffPercentage.Value);
        }

    }
}