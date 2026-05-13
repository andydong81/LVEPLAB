using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class TriangleForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public TriangleForm()
        {
            InitializeComponent();
            nudFreq.Value = 0.00005M;      //20ms
            nudPeriods.Value = 4;
            InitChart();
            RefreshChart();
        }

        public TriangleForm(structTriangleWaveForm st)
        {
            InitializeComponent();

            InitChart();
            try
            {
                nudUMax.Value = Convert.ToDecimal(st.dUmax);
                nudUMin.Value = Convert.ToDecimal(st.dUmin);
                nudFreq.Value = Convert.ToDecimal(st.dFreq);
                cbxPhase.Text = st.strPhase;
                rbPeriods.Checked = st.bPeriod;
                nudPeriods.Value = Convert.ToDecimal(st.dPeriods);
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

        private void RefreshChart()
        {
            double dTotalTime = 0;
            double dT = 1.0 / (Convert.ToDouble(nudFreq.Value) * 1000000.0);
            dT *= 1000.0; //ms

            if (rbPeriods.Checked)
                dTotalTime = dT * Convert.ToDouble(nudPeriods.Value);
            else
                dTotalTime = totalTime.GetTime();
             
            fastLine.Clear();

            double dTime; //ms
            double dMax = Convert.ToDouble(nudUMax.Value);
            double dMin = Convert.ToDouble(nudUMin.Value);
            double dMiddle = (dMax + dMin) / 2.0;
            double dSlope = (dMax - dMin) / (dT / 2);
            if (cbxPhase.Text.StartsWith("0"))
            {
                dTime = 0.0;
                fastLine.Add(dTime, dMin);
                while( dTime < dTotalTime)
                {
                    dTime += (dT / 2);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMin + dSlope * (dTotalTime - dTime + dT / 2));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMax);

                    dTime += (dT / 2); ;
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMax - dSlope * (dTotalTime - dTime + dT / 2));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMin);
                }
            }
            else if (cbxPhase.Text.StartsWith("90"))
            {
                dTime = 0.0;
                fastLine.Add(dTime, dMiddle);
                while( dTime < dTotalTime )
                {
                    dTime += (dT / 4);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTime, dMiddle + dSlope * (dTotalTime-dTime + dT/4)  );
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMax);

                    dTime += (dT / 2);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMax - dSlope *(dTotalTime - dTime + dT / 2));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMin);

                    dTime += (dT / 4);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMin + dSlope * (dTotalTime - dTime + dT / 4));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMiddle);
                }
            }
            else if (cbxPhase.Text.StartsWith("180"))
            {
                dTime = 0.0;
                fastLine.Add(dTime, dMax);
                while( dTime < dTotalTime )
                {
                    dTime += (dT / 2);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMax - dSlope*(dTotalTime-dTime+dT/2));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMin);

                    dTime += (dT / 2); ;
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMin + dSlope*(dTotalTime-dTime+dT/2));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMax);
                }
            }
            else if (cbxPhase.Text.StartsWith("270"))
            {
                dTime = 0.0;
                fastLine.Add(dTime * 1000, dMiddle);
                while( dTime < dTotalTime)
                {
                    dTime += (dT / 4);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMiddle - dSlope *(dTotalTime-dTime + dT/4));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMin);

                    dTime += (dT / 2);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMin + dSlope*(dTotalTime-dTime+dT/2));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMax);

                    dTime += (dT / 4);
                    if( dTime >= dTotalTime )
                    {
                        fastLine.Add(dTotalTime, dMax - dSlope *(dTotalTime-dTime+dT/4));
                        break;
                    }
                    else
                        fastLine.Add(dTime, dMiddle);
                }
            }
            tChart1.Refresh();
        }

        public void ExportData(ref structTriangleWaveForm st)
        {
            st.bPeriod = rbPeriods.Checked;
            st.dUmax = Convert.ToDouble(nudUMax.Value);
            st.dUmin = Convert.ToDouble(nudUMin.Value);
            st.dFreq = Convert.ToDouble(nudFreq.Value);
            st.strPhase = cbxPhase.Text;
            st.dPeriods = Convert.ToDouble(nudPeriods.Value);
            st.strTotalTime = totalTime.GetTimeString();
        }
    }
}