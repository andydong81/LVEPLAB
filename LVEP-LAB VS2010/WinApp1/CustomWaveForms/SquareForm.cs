using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class SquareForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public SquareForm()
        {
            InitializeComponent();
            frontTime.SetTime("2sec");
            pulseTime.SetTime("10sec");
            //endTime.SetTime("50msec");
            riseTime.SetTime("1msec");
            fallTime.SetTime("1msec");
            endTime.SetTime("2sec");
            InitChart();
            RefreshChart();
        }

        public SquareForm(structSquareWaveForm st)
        {
            InitializeComponent();
            InitChart();

            try
            {
                nudUMax.Value = Convert.ToDecimal(st.dUmax);
                nudUMin.Value = Convert.ToDecimal(st.dUMin);
                pulseTime.SetTime(st.strPulseTime);
                frontTime.SetTime(st.strFrontTime);
                endTime.SetTime(st.strEndTime);
                riseTime.SetTime(st.strRiseTime);
                fallTime.SetTime(st.strFallTime);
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

            tChart1.Axes.Left.Automatic = false;
            double dMin = Convert.ToDouble(nudUMin.Value);
            double dMax = Convert.ToDouble(nudUMax.Value );
            double dV = Math.Abs( dMax - dMin ) / 2;
            if (dMax > dMin)
            {
                tChart1.Axes.Left.Minimum = dMin - dV * 0.1;
                tChart1.Axes.Left.Maximum = dMax + dV * 0.1;
            }
            else
            {
                tChart1.Axes.Left.Minimum = dMax - dV * 0.1;
                tChart1.Axes.Left.Maximum = dMin + dV * 0.1;
            }

            double dFrontTime = frontTime.GetTime();
            double dRiseTime = riseTime.GetTime();
            double dFallTime = fallTime.GetTime();
            double dPulseTime = pulseTime.GetTime();
            double dEndTime = endTime.GetTime();
            double dTotalTime = 0;
            //if( rbPeriods.Checked )
            //    dTotalTime = (dFrontTime+dPulseTime+dEndTime) * Convert.ToDouble(nudPeriods.Value);
            //else
            //    dTotalTime = totalTime.GetTime();
            double dUMin = Convert.ToDouble(nudUMin.Value);
            double dUMax = Convert.ToDouble(nudUMax.Value);

            double dTime = 0;
            fastLine.Add(0, dMin);
            fastLine.Add(dFrontTime, dMin);
            fastLine.Add(dFrontTime + dRiseTime, dMax);
            fastLine.Add(dFrontTime + dRiseTime + dPulseTime, dMax);
            fastLine.Add(dFrontTime + dRiseTime + dPulseTime + dFallTime, dMin);
            fastLine.Add(dFrontTime + dRiseTime + dPulseTime + dFallTime + dEndTime, dMin);
            //while (dTime < dTotalTime)
            //{
            //    dTime += dFrontTime;
            //    if (dTime >= dTotalTime)
            //    {
            //        fastLine.Add(dTotalTime, dMin);
            //        break;
            //    }
            //    else
            //    {
            //        fastLine.Add(dTime, dMin);
            //        fastLine.Add(dTime, dMax);
            //    }

            //    dTime += dPulseTime;
            //    if (dTime >= dTotalTime)
            //    {
            //        fastLine.Add(dTotalTime, dMax);
            //        break;
            //    }
            //    else
            //    {
            //        fastLine.Add(dTime, dMax);
            //        fastLine.Add(dTime, dMin);
            //    }

            //    dTime += dEndTime;
            //    if (dTime >= dTotalTime)
            //    {
            //        fastLine.Add(dTotalTime, dMin);
            //        break;
            //    }
            //    else
            //    {
            //        fastLine.Add(dTime, dMin);
            //    }
            //}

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

        public void ExportData(ref structSquareWaveForm st)
        {
            //st.bPeriod = rbPeriods.Checked;
            //st.dPeriods = Convert.ToDouble(nudPeriods.Value);
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUMin = Convert.ToDouble(nudUMin.Value);
            st.strFrontTime = frontTime.GetTimeString();
            st.strPulseTime = pulseTime.GetTimeString();
            st.strEndTime = endTime.GetTimeString();
            st.strRiseTime = riseTime.GetTimeString();
            st.strFallTime = fallTime.GetTimeString();
            
            //st.strTotalTime = totalTime.GetTimeString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        
        }
    }
}