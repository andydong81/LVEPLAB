using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace LFILAB.CustomWaveForms
{
    public partial class DoubleExpPulseForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public DoubleExpPulseForm()
        {
            InitializeComponent();
            riseTime.SetTime("10msec");
            pulseWidth.SetTime("100msec");
            signalTime.SetTime("1sec");

            nudPeriods.Value = 2;
            InitChart();

            RefreshChart();
        }

        public DoubleExpPulseForm(structDoubleExpPulseWaveForm st)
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
                signalTime.SetTime(st.dSignalTime);
                nudPeriods.Value = Convert.ToDecimal(st.dPeriods);
                nudAlphaStart.Value = Convert.ToDecimal(st.dAlphaStart);
                nudXStart.Value = Convert.ToDecimal(st.dXStart);
                nudAlphaStep.Value = Convert.ToDecimal(st.dAlphaStep);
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

        public static ArrayList GetWaveData(structDoubleExpPulseWaveForm st, double sampleRate, bool bShowMsg)
        {
            double dAlpha = 0;
            double dAlphaStart = st.dAlphaStart;
            double dAlphaStep = st.dAlphaStep;
            double dXStart = st.dXStart;
            double dXStep = 0.0002;

            double dAlpha1 = dAlphaStart;
            double dX = 0.0;
            double dX1 = dXStart;
            double dFmax = 0.0;
            double dTr = st.dRiseTime / 1000;
            double dTd = st.dPulseWidth / 1000;

            double dErr = 1000;
            for (int i = 0; i < 1000; i++)
            {
                dAlpha1 = dAlphaStart;
                for (int j = 0; j < 1000; j++)
                {
                    double dFmax1 = Math.Pow(dX1, dX1 / (1.0 - dX1)) - Math.Pow(dX1, 1.0 / (1.0 - dX1));
                    double dYr = Math.Exp(-dAlpha1 * dTr) - Math.Exp(-dAlpha1 / dX1 * dTr);
                    double dYd = Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX1 * dTd);

                    double dErr1 = Math.Abs(dYr - dFmax1 * 0.9) + Math.Abs(dYd - dFmax1 * 0.1);
                    if (dErr1 < dErr)
                    {
                        dAlpha = dAlpha1;
                        dX = dX1;
                        dFmax = dFmax1;
                        dErr = dErr1;
                    }

                    dAlpha1 += dAlphaStep;
                }
                dX1 += dXStep;
            }

            if (dFmax == 0.0)
            {
                MessageBox.Show("Invalid parms for double exponential pulse!");
                return null;
            }


            double dBeta = dAlpha / dX;
            double dUs = st.dUmax;
            double dUA = st.dUmin;
            double dUsStar = st.dUstar;
            double dK = (dUs - dUA) / dFmax;

            double step = 1.0 / sampleRate;
            int periods = Convert.ToInt32(st.dPeriods);
            double dSignalTime = st.dSignalTime / 1000;
            ArrayList al = new ArrayList();
            double dMax = -100000;
            double dMin = 100000;
            for (int i = 0; i < periods; i++)
            {
                double dT = 0;
                while (true)
                {
                    double dY = dK * (Math.Exp(-dAlpha * dT) - Math.Exp(-dBeta * dT));
                    dY += dUA;
                    if (dY > dUsStar)
                        dY = dUsStar;
                    al.Add(dY);
                    dT += step;
                    if (dT > dSignalTime)
                        break;

                    if (dY > dMax)
                    {
                        dMax = dY;
                    }
                    if (dY < dMin)
                    {
                        dMin = dY;
                    }
                }
            }

            if (bShowMsg)
            {
                double dVpp = dMax - dMin;
                ArrayList al_0_1 = new ArrayList();
                ArrayList al_0_9 = new ArrayList();
                for (int i = 0; i < al.Count - 1; i++)
                {
                    double x1 = step * i;
                    double x2 = step * (i + 1);
                    double y1 = (double)al[i] - dMin;
                    double y2 = (double)al[i + 1] - dMin;
                    if ((y1 <= dVpp * 0.1) && (y2 >= dVpp * 0.1))
                    {
                        al_0_1.Add(Utils.GetLevel(dVpp * 0.1, y1, y2, x1, x2, false, false));
                    }
                    if ((y1 >= dVpp * 0.1) && (y2 <= dVpp * 0.1))
                    {
                        al_0_1.Add(Utils.GetLevel(dVpp * 0.1, y1, y2, x1, x2, false, false));
                    }
                    if ((y1 <= dVpp * 0.9) && (y2 >= dVpp * 0.9))
                    {
                        al_0_9.Add(Utils.GetLevel(dVpp * 0.9, y1, y2, x1, x2, false, false));
                    }
                }

                double riseTime = 0;
                double pulseWidth = 0;
                if (al_0_1.Count > 0 && al_0_9.Count > 0)
                {
                    riseTime = (double)al_0_9[0] - (double)al_0_1[0];
                }
                if (al_0_1.Count >= 2)
                {
                    pulseWidth = (double)al_0_1[1] - (double)al_0_1[0];
                }

                LFILAB.UserControls.Time time1 = new LFILAB.UserControls.Time();
                time1.SetTime(riseTime * 1000);
                LFILAB.UserControls.Time time2 = new LFILAB.UserControls.Time();
                time2.SetTime(pulseWidth * 1000);

                MessageBox.Show("riseTime=" + time1.GetTimeString() + "\npulseWidth=" + time2.GetTimeString());
            }

            return al;
        }

        private void RefreshChart()
        {
            fastLine.Clear();

            structDoubleExpPulseWaveForm st = new structDoubleExpPulseWaveForm();
            ExportData(ref st);

            double sampleRate = 1.0 / (st.dRiseTime / 1000) * 10;
            ArrayList al = GetWaveData(st, sampleRate, true);
            if (al == null)
                return;

            double step = 1.0 / sampleRate * 1000;  // s->ms

            for (int i = 0; i < al.Count; i++)
            {
                fastLine.Add(step * i, (double)al[i]);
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

        public void ExportData(ref structDoubleExpPulseWaveForm st)
        {
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUmin = Convert.ToDouble(nudUMin.Value);
            st.dUstar = Convert.ToDouble(nudUstar.Value);
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
            st.dRiseTime = riseTime.GetTime();  // ms
            st.dPulseWidth = pulseWidth.GetTime(); // ms
            st.dSignalTime = signalTime.GetTime(); // ms
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
            st.dAlphaStart = Convert.ToDouble(nudAlphaStart.Value);
            st.dXStart = Convert.ToDouble(nudXStart.Value);
            st.dAlphaStep = Convert.ToDouble(nudAlphaStep.Value);
        }
    }
}