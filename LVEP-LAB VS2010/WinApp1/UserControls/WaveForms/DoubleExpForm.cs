using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace LFILAB
{
    public partial class DoubleExpForm : Form
    {
        double dAlpha;
        double dX;
        double dK;
        Steema.TeeChart.Styles.FastLine fastLine1;

        public DoubleExpForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            
            fastLine1 = new Steema.TeeChart.Styles.FastLine();
            tChart1.Series.Add(fastLine1);

            this.Show();
        }

        private void GetWaveData( double dTr, double dTd )
        {
            double dAlphaStart = Convert.ToDouble(nudAlphaStart.Value);
            double dAlphaStep = Convert.ToDouble(nudAlphaStep.Value);
            double dXStart = Convert.ToDouble(nudXStart.Value);
            double dXStep = Convert.ToDouble(nudXStep.Value);

            double dAlpha1 = dAlphaStart;
            double dX1 = dXStart;
            double dFmax = 0.0;
            double dErr = 1000;
            for (int i = 0; i < 1000; i++)
            {
                dAlpha1 = dAlphaStart;
                for (int j = 0; j < 1000; j++)
                {
                    double dFmax1 = Math.Pow(dX1, dX1 / (1.0 - dX1)) - Math.Pow(dX1, 1.0 / (1.0 - dX1));
                    double dK1 = 1.0 / dFmax1;
                    double dYr = dK1 * (Math.Exp(-dAlpha1 * dTr) - Math.Exp(-dAlpha1 / dX1 * dTr));
                    double dYr_1 = dK1 *(Math.Exp(-dAlpha1 * dTr * 0.99) - Math.Exp(-dAlpha1 / dX1 * dTr * 0.99));
                    if (dYr_1 >= dYr)
                        continue;

                    double dYd = dK1 * (Math.Exp(-dAlpha1 * dTd) - Math.Exp(-dAlpha1 / dX1 * dTd));

                    double dErr1 = Math.Abs(dYr - dFmax1 * 0.9) + Math.Abs(dYd - dFmax1 * 0.1);
                    if (dErr1 < dErr)
                    {
                        dAlpha = dAlpha1;
                        dX = dX1;
                        dFmax = dFmax1;
                        dErr = dErr1;
                        dK = dK1;
                    }

                    dAlpha1 += dAlphaStep;
                }
                dX1 += dXStep;
            }
        }

        private void DrawLine( double dTr, double dTd)
        {
            GetWaveData(dTr, dTd);
            double dBeta = dAlpha / dX;
            double dT = dTd / 100000;
            double dFmax1 = 0;

            fastLine1.Clear();

            for (int i = 0; i < 100000; i++)
            {
                double dY = dK * (Math.Exp( -dAlpha * dT * i) - Math.Exp( -dBeta * dT * i));
                fastLine1.Add(dT * i, dY);
                if (dFmax1 < dY)
                {
                    dFmax1 = dY;
                }
            }

            double dT1 = 0, dT2 = 0;
            bool bT1Done = false;
            for (int i = 0; i < fastLine1.Count; i++)
            {
                double dY = fastLine1.YValues[i];
                if( dY >= dFmax1 * 0.1 )
                {
                    if( !bT1Done )
                    {
                       dT1 = fastLine1.XValues[i];
                       bT1Done = true;
                    }
                }
                if( dY >= dFmax1 * 0.9 )
                {
                    dT2 = fastLine1.XValues[i];
                    break;
                }
            }

            tbAlpha.Text = dAlpha.ToString();
            tbX.Text = dX.ToString();
            MessageBox.Show("Tr=" + (dT2 - dT1).ToString());
        }

        private void btnUpdate_1_Click(object sender, EventArgs e)
        {
            DrawLine(Convert.ToDouble(nudTr.Value), Convert.ToDouble(nudTd.Value));
        }
    }
}