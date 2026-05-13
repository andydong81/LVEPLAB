using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class TransientPulseForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public TransientPulseForm()
        {
            InitializeComponent();
            frontTime.SetTime("20msec");
            transientTime.SetTime("100msec");
            nudPeriods.Value = 2;
            InitChart();

            RefreshChart();
        }

        public TransientPulseForm(structTransientPulseWaveForm st)
        {
            InitializeComponent();
            InitChart();

            try
            {
                nudUMax.Value = Convert.ToDecimal(st.dUmax);
                nudUMin.Value = Convert.ToDecimal(st.dUMin);
                nudFreq.Value = Convert.ToDecimal(st.dFreq);
                rbPeriods.Checked = st.bPeriods;
                rbTotalTime.Checked = !st.bPeriods;
                nudPeriods.Value = Convert.ToDecimal(st.dPeriods);
                frontTime.SetTime(st.strFrontTime);
                transientTime.SetTime(st.strTransientTime);
                totalTime.SetTime(st.strTotalTime);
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

            double dMax = Convert.ToDouble( nudUMax.Value);
            double dMin = Convert.ToDouble( nudUMin.Value);
            double dDCOffSet = Math.Abs( dMax + dMin ) / 2;
            double dFreq = Convert.ToDouble( nudFreq.Value ) * 1000000.0;
            double dFrontTime = frontTime.GetTime();
            double dTransientTime = transientTime.GetTime();
            double dTotalTime = 0;
            if (rbPeriods.Checked)
                dTotalTime = (dFrontTime + dTransientTime) * Convert.ToDouble(nudPeriods.Value);
            else
                dTotalTime = totalTime.GetTime();

            double dTime = 0;
            fastLine.Add(0, dDCOffSet);
            while( dTime < dTotalTime )
            {
                dTime += dFrontTime;
                if (dTime >= dTotalTime)
                {
                    fastLine.Add(dTotalTime, dDCOffSet);
                    break;
                }
                else
                    fastLine.Add( dTime, dDCOffSet );

                int iPoints = 1001;
                double dStep = dTransientTime / (iPoints-1);
                double dTime_1 = 0;
                for( int j = 0; j < iPoints; j ++ )
                {
                    double dT = dTime_1 / 1000.0;
                    double dV = Math.Exp(-Math.PI * dFreq * dT / 10) * Math.Sin(2 * Math.PI * dFreq * dT);
                    fastLine.Add(dTime, dV * Math.Abs(dMax-dMin)/2.0 + dDCOffSet);
                    dTime += dStep;
                    dTime_1 += dStep;
                    if (dTime >= dTotalTime)
                        break;
                }
            }

            tChart1.Axes.Left.Maximum = dMax + (dMax - dMin) / 10;
            tChart1.Axes.Left.Minimum = dMin - (dMax - dMin) / 10;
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

        public void ExportData(ref structTransientPulseWaveForm st)
        {
            st.bPeriods = rbPeriods.Checked;
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUMin = Convert.ToDouble(nudUMin.Value);
            st.dFreq = Convert.ToDouble(nudFreq.Value);
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
            st.strFrontTime = frontTime.GetTimeString();
            st.strTransientTime = transientTime.GetTimeString();
            st.strTotalTime = totalTime.GetTimeString();
        }
    }
}