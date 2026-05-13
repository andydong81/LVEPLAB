using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace LFILAB
{
    public partial class Chart : UserControl
    {
        double m_dStartFreq;
        double m_dStopFreq;
        bool m_bPosition = false;

        public Chart()
        {
            InitializeComponent();
            tChart1.Legend.Visible = false;
            lblFreqVal.Text = "";
        }

        private void tChart1_MouseDown(object sender, MouseEventArgs e)
        {
            if (tChart1.Series.Count < 1)
                return;

            if (e.Button == MouseButtons.Right)
                return;

            Steema.TeeChart.Styles.Series ser = tChart1.Series[0];

            lblFreqVal.Location = new Point( e.Location.X, e.Location.Y +25 );
            if (m_bPosition)
                lblFreqVal.Text = ser.XScreenToValue(e.X).ToString("####.00") + " , " + ser.YScreenToValue(e.Y).ToString("####.00");
            else
                lblFreqVal.Text = GenerateHz(ser.XScreenToValue(e.X), true, false, true) + " , " + ser.YScreenToValue(e.Y).ToString("#,##0.00;-#,##0.00;0");
            lblFreqVal.Visible = true;
            lblFreqVal.Refresh();
        }

        private void tChart1_MouseUp(object sender, MouseEventArgs e)
        {
            lblFreqVal.Visible = false;
        }

        private string GenerateHz(double dFreq, bool bSpecial, bool bOnAxis, bool bStartStop)
        {
            string strHz = "";
            if (bSpecial)
            {
                if (dFreq < 0.001)
                {
                    strHz = (dFreq * 1000000.0).ToString("###0");
                }
                else if (dFreq < 1)
                {
                    strHz = (dFreq * 1000.0).ToString("###0.0k");
                }
                else if (dFreq < 1000.0)
                {
                    strHz = dFreq.ToString("###0.0M");
                }
                else
                {
                    strHz = (dFreq / 1000.0).ToString("###0.0G");
                }
            }
            else
            {
                if (dFreq < 0.001)
                {
                    strHz = (dFreq * 1000000.0).ToString("###0");
                }
                else if (dFreq < 1.0)
                {
                    strHz = (dFreq * 1000.0).ToString("###0k");
                }
                else if (dFreq < 1000.0)
                {
                    strHz = dFreq.ToString("###0M");
                }
                else
                {
                    strHz = (dFreq / 1000.0).ToString("###0G");
                }
            }
            if (!bStartStop && !strHz.StartsWith("1") && !strHz.StartsWith("3") && !strHz.StartsWith("6"))
            //if (strHz.StartsWith("7") || strHz.StartsWith("9") ||
            //    strHz.StartsWith("200k") || strHz.StartsWith("500k"))
            {
                //  if (!strHz.StartsWith("9.0k"))
                strHz = " ";
            }
            if (strHz == "30")
                strHz = " ";
            return strHz;
        }

        private void CalculateXGrids(double dMin, double dMax, bool bLog)
        {
            tChart1.Axes.Bottom.Minimum = dMin;
            tChart1.Axes.Bottom.Maximum = dMax;
            tChart1.Axes.Bottom.Logarithmic = bLog;
            tChart1.Axes.Bottom.MinorTickCount = 0;
            Steema.TeeChart.Axis btmAxis = tChart1.Axes.Bottom;
            btmAxis.Labels.Items.Clear();

            if (bLog)
            {
                btmAxis.Labels.Items.Clear();
                ArrayList alGrids = GenerateAllPossibleGridFreqs(dMin, dMax);
                for (int i = 0; i < alGrids.Count; i++)
                {
                    bool bSpecial = false;
                    if (i == 0 || i == (alGrids.Count - 1))
                        bSpecial = true;

                    btmAxis.Labels.Items.Add((double)alGrids[i], GenerateHz((double)alGrids[i], bSpecial, true, bSpecial));
                }

                if (btmAxis.Labels.Items.Count >= 3)
                {
                    double dLast = (double)alGrids[alGrids.Count - 1];
                    double dLast1 = (double)alGrids[alGrids.Count - 2];
                    if ((dLast / dLast1) < 1.3)
                    {
                        int iCount = btmAxis.Labels.Items.Count;
                        btmAxis.Labels.Items.RemoveAt(iCount - 2);
                    }
                }
                if (btmAxis.Labels.Items.Count >= 3)
                {
                    bool bRemove = true;
                    while (bRemove)
                    {
                        bRemove = false;
                        double dFirst = (double)alGrids[0];
                        double dFirst1 = (double)alGrids[1];
                        if ((dFirst1 / dFirst) < 1.3)
                        {
                            btmAxis.Labels.Items.RemoveAt(1);
                            alGrids.RemoveAt(1);
                            bRemove = true;
                        }
                    }
                }
            }
            else
            {
                btmAxis.Labels.Items.Add(dMin, GenerateHz(dMin, true, false, true));
                double dCenter = dMin + (dMax - dMin) / 2;
                double dDiv = (dMax - dMin) / 10;
                for (int i = 0; i < 4; i++)
                {
                    double dY = dMin + (i + 1) * dDiv;
                    btmAxis.Labels.Items.Add(dY, GenerateHz(dY, true, false, true));
                }
                btmAxis.Labels.Items.Add(dCenter, GenerateHz(dCenter, true, false, true));
                for (int i = 0; i < 4; i++)
                {
                    double dY = dCenter + (i + 1) * dDiv;
                    btmAxis.Labels.Items.Add(dY, GenerateHz(dY, true, false, true));
                }

                btmAxis.Labels.Items.Add(dMax, GenerateHz(dMax, true, false, true));
            }
            tChart1.Refresh();
        }

        private ArrayList GenerateAllPossibleGridFreqs(double dMin, double dMax)
        {
            int iStartExp = -6;
            int iStopExp = 4;
            ArrayList alFreq = new ArrayList();
            for (int i = iStartExp; i <= iStopExp; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    //if (j != 7 && j != 9)
                    {
                        double dFreq = (double)j * Math.Pow(10.0, i);
                        if (dFreq > dMin && dFreq < dMax)
                        {
                            alFreq.Add(dFreq);
                        }
                        else if (dFreq >= dMax)
                            break;
                        //if (i == -1 || i == 3) // x00k || x00M
                        //    j++;
                    }

                }
            }
            alFreq.Insert(0, dMin);
            alFreq.Add(dMax);
            return alFreq;
        }

        private void xLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (xLogToolStripMenuItem.Checked)
            {
                if ( !Utils.AllowLog( tChart1.Axes.Bottom.Minimum, tChart1.Axes.Bottom.Maximum ) )
                {
                    xLogToolStripMenuItem.Checked = false;
                    return;
                }
            }
            tChart1.Axes.Bottom.Logarithmic = xLogToolStripMenuItem.Checked;
            CalculateXGrids(tChart1.Axes.Bottom.Minimum, tChart1.Axes.Bottom.Maximum, tChart1.Axes.Bottom.Logarithmic);
        }

        private void yLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double dMin = tChart1.Axes.Left.Minimum;
            double dMax = tChart1.Axes.Left.Maximum;
            if (Utils.AllowLog(dMin, dMax))
            {
                tChart1.Axes.Left.Logarithmic = yLogToolStripMenuItem.Checked;
            }
            else
            {
                yLogToolStripMenuItem.Checked = false;
                tChart1.Axes.Left.Logarithmic = false;
            }
            CalculateYGrids(dMin, dMax, tChart1.Axes.Left.Logarithmic);
        }

        public void SetFrequencyRange(double dStart, double dStop, bool bLog)
        {
            m_dStartFreq = dStart;
            m_dStopFreq = dStop;
            tChart1.Axes.Bottom.AutomaticMaximum = false;
            tChart1.Axes.Bottom.AutomaticMinimum = false;
            tChart1.Axes.Bottom.Minimum = dStart;
            tChart1.Axes.Bottom.Maximum = dStop;
            tChart1.Axes.Bottom.Logarithmic = bLog;
            CalculateXGrids(dStart, dStop, bLog);
        }

        public void SetValueRange( double dStart, double dStop, bool bLog )
        {
            tChart1.Axes.Left.AutomaticMaximum = false;
            tChart1.Axes.Left.AutomaticMinimum = false;
            tChart1.Axes.Left.Minimum = dStart;
            tChart1.Axes.Left.Maximum = dStop;
            if (!Utils.AllowLog(dStart, dStop))
                bLog = false;
            tChart1.Axes.Left.Logarithmic = bLog;
            CalculateYGrids(dStart, dStop, bLog);
        }

        public void SetPositionRange(double dStart, double dStop)
        {
            m_bPosition = true;
            tChart1.Axes.Bottom.AutomaticMaximum = false;
            tChart1.Axes.Bottom.AutomaticMinimum = false;
            tChart1.Axes.Bottom.Maximum = dStop;
            tChart1.Axes.Bottom.Minimum = dStart;
            tChart1.Axes.Bottom.Logarithmic = false;
            CalculatePositionGrids( 10 );
        }

        public void SetXCaption(string strCaption)
        {
            tChart1.Axes.Bottom.Title.Caption = strCaption;
        }

        public void SetYCaption(string strCaption)
        {
            tChart1.Axes.Left.Title.Caption = strCaption;
        }

        public void SetXAxis(bool bLog)
        {
            tChart1.Axes.Bottom.Logarithmic = bLog;
        }

        public void SetYAxis(bool bLog)
        {
            tChart1.Axes.Left.Logarithmic = bLog;
        }

        public void SetXAxis(double dMin, double dMax, bool bAutomatic)
        {
            tChart1.Axes.Bottom.Maximum = dMax;
            tChart1.Axes.Bottom.Minimum = dMin;
            tChart1.Axes.Bottom.Automatic = bAutomatic;
        }

        public void SetYAxis(double dMin, double dMax, bool bAutomatic)
        {
            tChart1.Axes.Left.Maximum = dMax;
            tChart1.Axes.Left.Minimum = dMin;
            tChart1.Axes.Left.Automatic = bAutomatic;
        }

        private void updateChartToolStripMenuItem_Click(object sender, EventArgs e) // Update Chart
        {
            tChart1.Refresh();
        }

        public void ClearLines()
        {
            for (int i = 0; i < tChart1.Series.Count; i++)
                tChart1.Series[i].Dispose();
            tChart1.Series.Clear();
        }

        public int GetSeriesNum()
        {
            return tChart1.Series.Count;
        }

        public void AddLine(DataGridView dgv, Color lineColor)
        {
            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            fastLine.LinePen.Width = 2;
            fastLine.Color = lineColor;
            tChart1.Series.Add(fastLine);

            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                if (dgv.Rows[i].Cells[0].Value.ToString().Contains("="))
                {
                    fastLine = new Steema.TeeChart.Styles.FastLine();
                    fastLine.LinePen.Width = 2;
                    tChart1.Series.Add(fastLine);
                    fastLine.Color = lineColor;
                    continue;
                }
                fastLine.Add(Convert.ToDouble(dgv.Rows[i].Cells[0].Value), Convert.ToDouble(dgv.Rows[i].Cells[1].Value));
            }
            tChart1.Refresh();
        }

        public void AddLine(DataGridView dgv, int iPoints, Color lineColor)
        {
            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            fastLine.LinePen.Width = 2;
            fastLine.ColorEach = true;
            tChart1.Series.Add(fastLine);
            bool bXLog = true, bYLog = false;

            string str = dgv.Columns[0].Tag.ToString();
            if (str.Contains("LIN"))
                bXLog = false;
            else
                bXLog = true;
            str = dgv.Columns[1].Tag.ToString();
            if (str.Contains("LOG"))
                bYLog = true;
            else
                bYLog = false;

            DataGridView newDgv = new DataGridView();
            newDgv.ColumnCount = 2;
            newDgv.AllowUserToAddRows = false;
            Utils.Interpolation(dgv, ref newDgv, bXLog, bYLog, iPoints);

            /*ArrayList alX = new ArrayList();
            ArrayList alY = new ArrayList();
            for (int i = 0; i < newDgv.Rows.Count; i++)
            {
                if (newDgv.Rows[i].Cells[0].Value.ToString().Contains("="))
                {
                    alX.Add(0.0);
                    alY.Add(Const.dLowerBound);
                }
                else
                {
                    alX.Add(Convert.ToDouble(newDgv.Rows[i].Cells[0].Value));
                    alY.Add(Convert.ToDouble(newDgv.Rows[i].Cells[1].Value));
                }
            }
            for (int i = 0; i < alX.Count; i++)
            {
                fastLine.Add((double)alX[i], (double)alY[i], lineColor);
            }
            tChart1.Refresh();
            return;*/

            bool bNextTransparent = false;
            for (int i = 0; i < newDgv.Rows.Count; i++)
            {
                double dX, dY;
                
                if (newDgv.Rows[i].Cells[0].Value.ToString().Contains("="))
                {
                    if (i == (newDgv.Rows.Count - 1))
                        continue;

                    dX = Convert.ToDouble(newDgv.Rows[i - 1].Cells[0].Value);
                    fastLine.Add(dX, Const.dLowerBound, Color.Transparent);
                    if (i < (newDgv.Rows.Count - 1))
                    {
                        dX = Convert.ToDouble(newDgv.Rows[i + 1].Cells[0].Value);
                        fastLine.Add(dX, Const.dLowerBound, Color.Transparent);
                        bNextTransparent = true;
                    }
                }
                else
                {
                    dX = Convert.ToDouble(newDgv.Rows[i].Cells[0].Value);
                    dY = Convert.ToDouble(newDgv.Rows[i].Cells[1].Value);
                    if (bNextTransparent)
                        fastLine.Add(dX, dY, Color.Transparent );
                    else
                        fastLine.Add( dX, dY, lineColor);
                    bNextTransparent = false;
                }
            }

            tChart1.Refresh();
        }

        public void AddLine(ArrayList alFreq, ArrayList alLevel, Color lineColor)
        {
            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            fastLine.LinePen.Width = 2;
            fastLine.ColorEach = true;
            tChart1.Series.Add(fastLine);

            for (int i = 0; i < alFreq.Count; i++)
                fastLine.Add((double)alFreq[i], (double)alLevel[i], lineColor);
            tChart1.Refresh();
        }

        public double GetYMin()
        {
            return tChart1.Axes.Left.Minimum;
        }

        private void CalculateYGrids(double dMin, double dMax, bool bLog)
        {
            tChart1.Axes.Left.Minimum = dMin;
            tChart1.Axes.Left.Maximum = dMax;
            tChart1.Axes.Left.Logarithmic = bLog;
            tChart1.Axes.Left.MinorTickCount = 0;
            Steema.TeeChart.Axis leftAxis = tChart1.Axes.Left;
            leftAxis.Labels.Items.Clear();

            leftAxis.Labels.Items.Add(dMin, dMin.ToString( "###.00") );
            double dCenter = dMin + (dMax - dMin) / 2;
            double dDiv = (dMax - dMin) / 10;
            for (int i = 0; i < 4; i++)
            {
                double dY = dMin + (i + 1) * dDiv;
                leftAxis.Labels.Items.Add(dY, dY.ToString("###.00"));
            }
            leftAxis.Labels.Items.Add(dCenter, dCenter.ToString("###.00"));
            for (int i = 0; i < 4; i++)
            {
                double dY = dCenter + (i + 1) * dDiv;
                leftAxis.Labels.Items.Add(dY, dY.ToString("###.00"));
            }

            leftAxis.Labels.Items.Add(dMax, dMax.ToString("###.00"));
            tChart1.Refresh();
        }

        private void CalculatePositionGrids(int iTickNum)
        {
            tChart1.Axes.Bottom.MinorTickCount = 0;
            Steema.TeeChart.Axis btmAxis = tChart1.Axes.Bottom;
            double dMin = btmAxis.Minimum;
            double dMax = btmAxis.Maximum;
            btmAxis.Labels.Items.Clear();
            double dStep = (dMax - dMin) / iTickNum;
            for (int i = 0; i < iTickNum + 1; i++)
            {
                btmAxis.Labels.Items.Add(dMin + dStep * i);
            }
        }

        public void AddNewPoint(double dX, double dY)
        {
            Steema.TeeChart.Styles.FastLine fastLine;

            if (tChart1.Series.Count < 1)
            {
                fastLine = new Steema.TeeChart.Styles.FastLine();
                fastLine.Color = Color.Blue;
                tChart1.Series.Add(fastLine);
            }
            else
                fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[0];

            fastLine.Add(dX, dY);
            tChart1.Refresh();
        }

        public void AddNewPoint(int iIndex, double dX, double dY, Color color )
        {
            Steema.TeeChart.Styles.FastLine fastLine;

            if (tChart1.Series.Count <= iIndex)
            {
                fastLine = new Steema.TeeChart.Styles.FastLine();
                fastLine.Color = color;
                tChart1.Series.Add(fastLine);
            }
            else
                fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iIndex];

            fastLine.Add(dX, dY);
            tChart1.Refresh();
        }

        public void AddNewSeg(int iIndex, ArrayList alFreq, ArrayList alLevel, Color color)
        {
            Steema.TeeChart.Styles.FastLine fastLine;

            if (tChart1.Series.Count <= iIndex)
            {
                fastLine = new Steema.TeeChart.Styles.FastLine();
                fastLine.Color = color;
                tChart1.Series.Add(fastLine);
            }
            else
                fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iIndex];

            for (int i = 0; i < alFreq.Count; i++)
            {
                fastLine.Add((double)alFreq[i], (double)alLevel[i]);
            }
            tChart1.Refresh();
        }

        public void AddLine(int iIndex, SimpleTable stbl, Color color)
        {
            Steema.TeeChart.Styles.FastLine fastLine;
            if (tChart1.Series.Count > iIndex)
            {
                fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iIndex];
                fastLine.Clear();
                fastLine.Color = color;
            }
            else
            {
                fastLine = new Steema.TeeChart.Styles.FastLine();
                fastLine.Color = color;
                tChart1.Series.Add(fastLine);
            }
            for (int i = 0; i < stbl.RowCount; i++)
                fastLine.Add(Convert.ToDouble(stbl.GetValue(i, 0)), Convert.ToDouble(stbl.GetValue(i, 1)));
        }

        public void ClearLine(int iIndex)
        {
            if (tChart1.Series.Count <= iIndex)
                return;

            Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iIndex];
            fastLine.Clear();
        }

        public void ClearLinesValue()
        {
            for (int i = 0; i < tChart1.Series.Count; i ++ )
            {
                Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[i];
                fastLine.Clear();
            }
        }

        public bool LineEmpty(int iIndex)
        {
            if (tChart1.Series.Count <= iIndex)
                return true;

            Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iIndex];
            if (fastLine.Count <= 0)
                return true;

            return false;
        }

        public void ExportImageJPEG(MemoryStream stm)
        {
            tChart1.Export.Image.JPEG.Save(stm);
        }

        public double GetMinY()
        {
            return tChart1.Axes.Left.Maximum;
        }

        public double GetMaxY()
        {
            return tChart1.Axes.Left.Minimum;
        }

        public int GetXPointsNum(int iIndex)
        {
            if (iIndex >= tChart1.Series.Count)
                return 0;

            Steema.TeeChart.Styles.FastLine line = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iIndex];
            return line.XValues.Count;
        }

        public void MaxHoldLine(int iLineIndex, int iLastIndex, ArrayList alFreq, ArrayList alMaxHold )
        {
            if (iLineIndex >= tChart1.Series.Count)
                return;

            Steema.TeeChart.Styles.FastLine line = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iLineIndex];
            if (line.XValues.Count <= iLastIndex)
            {
                for( int i = 0; i < alMaxHold.Count; i ++ )
                {
                    line.Add( (double)alFreq[iLastIndex+i], (double)alMaxHold[i] );
                }
            }
            else
            {
                for (int i = 0; i < alMaxHold.Count; i++)
                {
                    double dY = (double)alMaxHold[i];
                    double dY1 = line.YValues[iLastIndex+i];
                    if (dY > dY1)
                        line.YValues[iLastIndex + i] = dY;
                }
            }
            tChart1.Refresh();
        }

        public void AddLine(int iLineIndex, int iLastIndex, ArrayList alFreq, ArrayList alTrace )
        {
            if (iLineIndex >= tChart1.Series.Count)
                return;

            Steema.TeeChart.Styles.FastLine line = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iLineIndex];
            for (int i = 0; i < alTrace.Count; i++)
                line.Add((double)alFreq[iLastIndex + i], (double)alTrace[i]);

            tChart1.Refresh();
        }

        public void CreateLine(Color color)
        {
            Steema.TeeChart.Styles.FastLine line = new Steema.TeeChart.Styles.FastLine();
            tChart1.Series.Add(line);
            line.ColorEach = false;
            line.Color = color;
        }

        Steema.TeeChart.Styles.Points points1;
        public void CreatePoints(Color color)
        {
            points1 = new Steema.TeeChart.Styles.Points();
            points1.Color = color;
            points1.Pointer.Style = Steema.TeeChart.Styles.PointerStyles.Diamond;
            tChart1.Series.Add(points1);
        }

        public void AddPoint(double dX, double dY)
        {
            points1.Add(dX, dY);
        }

        public void ClearPoints()
        {
            points1.Clear();
        }

        public void GetXValues(int iLineIdx, ArrayList al)
        {
            if (tChart1.Series.Count <= iLineIdx)
                return;

            Steema.TeeChart.Styles.FastLine line = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iLineIdx];
            for (int i = 0; i < line.XValues.Count; i++)
            {
                al.Add(line.XValues[i]);
            }
        }

        public void GetYValues( int iLineIdx, ArrayList al)
        {
            if (tChart1.Series.Count <= iLineIdx)
                return;

            Steema.TeeChart.Styles.FastLine line = (Steema.TeeChart.Styles.FastLine)tChart1.Series[iLineIdx];
            for (int i = 0; i < line.YValues.Count; i++)
            {
                al.Add(line.YValues[i]);
            }
        }

        private void jPGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "JPEG|*.jpg";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                tChart1.Export.Image.JPEG.Width = 600;
                tChart1.Export.Image.JPEG.Height = 280;
                tChart1.Export.Image.JPEG.Save(saveFileDialog1.FileName);
            }
        }

        private void bMPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "BMP|*.bmp";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                tChart1.Export.Image.Bitmap.Width = 600;
                tChart1.Export.Image.Bitmap.Height = 280;
                tChart1.Export.Image.Bitmap.Save(saveFileDialog1.FileName);
            }
        }

        private void mETAFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "WMF|*.wmf";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                System.Drawing.Drawing2D.DashStyle style = tChart1.Axes.Bottom.Grid.Style;
                tChart1.Axes.Bottom.Grid.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                tChart1.Export.Image.Metafile.Width = 600;
                tChart1.Export.Image.Metafile.Height = 280;
                tChart1.Export.Image.Metafile.Save(saveFileDialog1.FileName);
                tChart1.Axes.Bottom.Grid.Style = style;
            }
        }
    }
}
