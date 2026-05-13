using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class WaveChart : UserControl
    {
        public Steema.TeeChart.Styles.FastLine lineCursor;

        public WaveChart()
        {
            InitializeComponent();
            tChart1.Axes.Bottom.Logarithmic = false;
            tChart1.Axes.Left.Logarithmic = false;

            tChart1.Axes.Left.MinimumOffset = 5;
            tChart1.Axes.Left.MaximumOffset = 5;
            tChart1.Axes.Bottom.MinimumOffset = 5;
            tChart1.Axes.Bottom.MaximumOffset = 5;

            fastLine1.Color = Color.Blue;
            fastLine1.Clear();

            fastLine2.Color = Color.Red; ;
            fastLine2.Clear();

            lineCursor = new Steema.TeeChart.Styles.FastLine();
            lineCursor.Color = Color.Yellow;
            tChart1.Series.Add(lineCursor);
            lineCursor.Visible = false;
        }

        public void SetXLog(bool b)
        {
            tChart1.Axes.Bottom.Logarithmic = b;
        }

        public void SetXAxisTitle(string title)
        {
            tChart1.Axes.Bottom.Title.Caption = title;
        }

        public void SetYAxisTitle(string title)
        {
            tChart1.Axes.Left.Title.Caption = title;
        }

        public void ClearLine()
        {
            fastLine1.Clear();
        }
        public void ClearLine_2()
        {
            fastLine2.Clear();
        }

        public void ShowLine(SimpleTable stbl)
        {
            if (stbl.RowCount < 2)
                return;

            double dYMax = -10000;
            double dYMin = 100000;
            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dX = Convert.ToDouble(stbl.GetValue(i, 0));
                double dY = Convert.ToDouble(stbl.GetValue(i, 1));
                fastLine1.Add(dX, dY);
                if (dYMax < dY)
                    dYMax = dY;
                if (dYMin > dY)
                    dYMin = dY;
            }
            
            tChart1.Axes.Bottom.Minimum = Convert.ToDouble(stbl.GetValue(0, 0));
            tChart1.Axes.Bottom.Maximum = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0));
            tChart1.Axes.Bottom.Automatic = false;

            if (tChart1.Axes.Left.Maximum < dYMax)
                tChart1.Axes.Left.Maximum = dYMax;
            if (tChart1.Axes.Left.Minimum > dYMin)
                tChart1.Axes.Left.Minimum = dYMin;

        }

        public void ShowLine_2(SimpleTable stbl)
        {
            if (stbl.RowCount < 2)
                return;

            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dX = Convert.ToDouble(stbl.GetValue(i, 0));
                double dY = Convert.ToDouble(stbl.GetValue(i, 1));
                fastLine2.Add(dX, dY);
            }
        }

        public void ClearXLables()
        {
            tChart1.Axes.Bottom.Labels.Items.Clear();
            tChart1.Axes.Bottom.Labels.Visible = false;
        }

        public void ShowCursor( double dX )
        {
            lineCursor.Visible = true;
            lineCursor.Add(dX, tChart1.Axes.Left.Minimum);
            lineCursor.Add(dX, tChart1.Axes.Left.Maximum);
        }

        public void HideCursor()
        {
            lineCursor.Visible = false;
        }

        public void AddNewPoint(double dX, double dY)
        {
            fastLine1.Add(dX, dY);
        }
    }
}
