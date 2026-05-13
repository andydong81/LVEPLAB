using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class SuperImposedSineForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public SuperImposedSineForm()
        {
            InitializeComponent();
            totalTime.SetTime("120sec");
            InitChart();
            RefreshChart();
        }

        public SuperImposedSineForm(structSuperImposedSineForm st)
        {
            InitializeComponent();
            InitChart();

            try
            {
                nudVpp.Value = Convert.ToDecimal(st.dVpp);
                nudOffset.Value = Convert.ToDecimal(st.dOffst);
                totalTime.SetTime(st.dTotalTime);
                nudStartFreq.Value = Convert.ToDecimal(st.dStartFreq);
                nudStopFreq.Value = Convert.ToDecimal(st.dStopFreq);
                cbFreqLog.Checked = st.bFreqLog ? true : false;
                cbFreqWrap.Checked = st.bFreqWrap ? true : false;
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
            double[] dFreq = new double[3]{10, 20, 40};
            if (cbFreqWrap.Checked)
                dFreq = new double[] { 10, 20, 40, 40, 20, 10};
            double sampleRate = dFreq[2] * 40;
            int samples = Convert.ToInt32(sampleRate / dFreq[0]);
            double timeStep = 1.0 / sampleRate;
            double dV = Convert.ToDouble( nudVpp.Value ) / 2;
            double dOffset = Convert.ToDouble( nudOffset.Value );
            double time = 0;

            SimpleTable stbl = new SimpleTable(2);
            for( int i = 0; i < dFreq.Length; i ++ )
            {
                for (int j = 0; j < samples; j++)
                {
                    double dLevel = dV * Math.Sin(2.0 * Math.PI * dFreq[i] * time) + dOffset;
                    stbl.AddRow(time, dLevel);
                    time += timeStep;
                }
            }

            double dTotalTime = totalTime.GetTime();
            timeStep = dTotalTime / stbl.RowCount;
            for( int i = 0; i < stbl.RowCount; i ++ )
            {
                fastLine.Add( timeStep * i, Convert.ToDouble( stbl.GetValue( i, 1)));
            }
            tChart1.Refresh();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshChart();
        }

        public void ExportData(ref structSuperImposedSineForm st)
        {
            st.dVpp = Convert.ToDouble(nudVpp.Value);
            st.dOffst = Convert.ToDouble(nudOffset.Value);
            st.dTotalTime = totalTime.GetTime();
            st.dStartFreq = Convert.ToDouble(nudStartFreq.Value);
            st.dStopFreq = Convert.ToDouble(nudStopFreq.Value);
            st.bFreqLog = cbFreqLog.Checked;
            st.bFreqWrap = cbFreqWrap.Checked;
        }
    }
}