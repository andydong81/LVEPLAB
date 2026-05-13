using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using Steema.TeeChart.Drawing;

namespace LFILAB
{
    public partial class PerformanceChart : UserControl
    {
        double m_dStartFreq;
        double m_dStopFreq;
        bool m_bPosition = false;
        public bool bInMeasurement = false;
        ToolStripMenuItem showLegendToolStripMenuItem;
        ArrayList alLimitLines = new ArrayList();
        ArrayList alLimitLinesNames = new ArrayList();
        public MainForm m_mf;
        public TreeView m_tv;
        public bool bDisplayXasFreq;

        System.Drawing.Color[] linesColor = new System.Drawing.Color[]{
                                                    System.Drawing.Color.Blue,
                                                    System.Drawing.Color.Green,
                                                    System.Drawing.Color.Orange,
                                                    System.Drawing.Color.DeepPink,
                                                    System.Drawing.Color.Violet,
                                                    System.Drawing.Color.DarkGray,
                                                    System.Drawing.Color.DarkBlue,
                                                    System.Drawing.Color.DarkViolet };


        public PerformanceChart(MainForm mf, TreeView tv)
        {
            InitializeComponent();
            tChart1.Legend.Visible = true;
            tChart1.Legend.Alignment = Steema.TeeChart.LegendAlignments.Right;
            //tChart1.Legend.ColumnWidthAuto = false;
            //tChart1.Legend.Width = 300;
            tChart1.Legend.Symbol.Width = 20;
            tChart1.Legend.CustomPosition = true;
            tChart1.Legend.Left = 40;
            tChart1.Legend.Top = 20;
            tChart1.Legend.Transparent = true;
            //tChart1.Legend.Transparency = 100;
            tChart1.Legend.CheckBoxes = true;
            tChart1.Legend.Shadow.Visible = false;
            tChart1.Legend.LegendStyle = Steema.TeeChart.LegendStyles.Series;
            //tChart1.Legend.VertSpacing = 10;
            lblFreqVal.Text = "";

            tChart1.Panel.MarginBottom = 1;
            tChart1.Panel.MarginTop = 10;

            showLegendToolStripMenuItem = new ToolStripMenuItem();
            showLegendToolStripMenuItem.CheckOnClick = true;
            showLegendToolStripMenuItem.Checked = false;
            showLegendToolStripMenuItem.CheckState = CheckState.Unchecked;
            showLegendToolStripMenuItem.Text = "Show Legend";
            showLegendToolStripMenuItem.Click += new System.EventHandler(showLegendToolStripMenuItem_Click);
            contextMenuStrip1.Items.Add(showLegendToolStripMenuItem);

            tChart1.Axes.Left.MaximumOffset = 16;
            tChart1.Axes.Left.MinimumOffset = 16;
            tChart1.SizeChanged += new EventHandler(tChart1_SizeChanged);

            m_mf = mf;
            m_tv = tv;
        }

        public void ShowLegend(bool bShow)
        {
            if (bShow)
            {
                tChart1.Legend.Visible = true;
            }
            else
            {
                tChart1.Legend.Visible = false;
            }
        }

        private void tChart1_SizeChanged(object sender, EventArgs e)
        {
            Steema.TeeChart.TChart chart = sender as Steema.TeeChart.TChart;
            CalculateXGrids(chart, chart.Axes.Bottom.Minimum, chart.Axes.Bottom.Maximum, chart.Axes.Bottom.Logarithmic);
        }

        private void showLegendToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (showLegendToolStripMenuItem.Checked)
            {
                tChart1.Legend.Visible = true;
            }
            else
            {
                tChart1.Legend.Visible = false;
            }
        }

        private void tChart1_MouseDown(object sender, MouseEventArgs e)
        {
            if (tChart1.Series.Count < 1)
                return;

            Steema.TeeChart.Styles.Series ser = tChart1.Series[0];
            if (e.Button == MouseButtons.Right)
            {
                return;
            }

            lblFreqVal.Location = new Point(e.Location.X, e.Location.Y + 25);
            if (m_bPosition)
                lblFreqVal.Text = ser.XScreenToValue(e.X).ToString("####0.00") + " , " + ser.YScreenToValue(e.Y).ToString("####0.00");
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
                else if (dFreq < 1000)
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
                else if (dFreq < 1)
                {
                    strHz = (dFreq * 1000.0).ToString("###0k");
                }
                else if (dFreq < 1000)
                {
                    strHz = dFreq.ToString("###0M");
                }
                else
                {
                    strHz = (dFreq / 1000.0).ToString("###0.##G");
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

        private void CalculateYGrids(Steema.TeeChart.TChart chart, double dMin, double dMax, bool bLog)
        {
            chart.Axes.Bottom.AutomaticMaximum = false;
            chart.Axes.Bottom.AutomaticMinimum = false;
            chart.Axes.Left.Automatic = false;
            chart.Axes.Left.Minimum = dMin;
            chart.Axes.Left.Maximum = dMax;
            if ((dMin < 0) || (dMax < 0))
                chart.Axes.Left.Logarithmic = false;
            else
                chart.Axes.Left.Logarithmic = bLog;
            chart.Axes.Left.MinorTickCount = 0;
            Steema.TeeChart.Axis leftAxis = chart.Axes.Left;
            leftAxis.Labels.Items.Clear();

            if (bLog)
            {
                SimpleTable stbl = new SimpleTable(2);
                for (int i = -6; i < 6; i++)
                {
                    double dVal = Math.Pow(10, i);
                    for (int j = 1; j <= 9; j++)
                    {
                        double dVal1 = dVal * (double)j;
                        if ((dVal1 >= dMin) && (dVal1 <= dMax))
                        {
                            if ((j == 1) || (j == 3) || (j == 6))
                                stbl.AddRow(dVal1, true);
                            else
                                stbl.AddRow(dVal1, false);
                        }
                    }
                }

                double dVal3 = Convert.ToDouble(stbl.GetValue(0, 0));
                if (!Math.Equals(dVal3, dMin))
                    stbl.InsertRow(0, dMin, true);
                dVal3 = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0));
                if (!Math.Equals(dVal3, dMax))
                    stbl.AddRow(dMax, true);

                if (stbl.RowCount > 2)
                {
                    double dVal_1 = Convert.ToDouble(stbl.GetValue(0, 0));
                    double dVal_2 = Convert.ToDouble(stbl.GetValue(1, 0));
                    if ((dVal_2 / dVal_1) < 1.5)
                    {
                        stbl.RemoveAt(0);
                    }
                }
                if (stbl.RowCount > 2)
                {
                    double dVal_1 = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 2, 0));
                    double dVal_2 = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0));
                    if ((dVal_2 / dVal_1) < 1.5)
                    {
                        stbl.RemoveAt(stbl.RowCount - 1);
                    }
                }

                for (int i = 0; i < stbl.RowCount; i++)
                {
                    double dVal2 = Convert.ToDouble(stbl.GetValue(i, 0));
                    int iVal = Convert.ToInt32(dVal2 * 1000.0);
                    dVal2 = Convert.ToDouble(iVal) / 1000.0;
                    leftAxis.Labels.Items.Add(dVal2);
                    int iIdx = leftAxis.Labels.Items.Count - 1;
                    if (Convert.ToBoolean(stbl.GetValue(i, 1)))
                        leftAxis.Labels.Items[iIdx].Text = dVal2.ToString();
                    else
                    {
                        leftAxis.Labels.Items[iIdx].Text = " ";
                        //leftAxis.Labels.Items[iIdx].Font.Size = 1;
                        //leftAxis.Labels.Items[iIdx].Font.Color = Color.White;
                    }
                }
            }
            else
            {
                /*leftAxis.Labels.Items.Add(dMin, dMin.ToString( "###.00") );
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

                leftAxis.Labels.Items.Add(dMax, dMax.ToString("###.00"));*/
            }
            chart.Refresh();
        }

        private void CalculateXGrids(Steema.TeeChart.TChart tChart, double dMin, double dMax, bool bLog)
        {
            if (!bDisplayXasFreq)
                return;

            tChart.Axes.Bottom.Minimum = dMin;
            tChart.Axes.Bottom.Maximum = dMax;
            tChart.Axes.Bottom.Logarithmic = bLog;
            tChart.Axes.Bottom.MinorTickCount = 0;

            Steema.TeeChart.Axis btmAxis = tChart.Axes.Bottom;
            btmAxis.Labels.Items.Clear();
            double dLimit = 1.3;
            if (tChart.Width <= 600)
                dLimit = 1.5;

            try
            {
                if (bLog)
                {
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
                        if ((dLast / dLast1) < dLimit)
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
                            if ((dFirst1 / dFirst) < dLimit)
                            {
                                btmAxis.Labels.Items.RemoveAt(1);
                                alGrids.RemoveAt(1);
                                bRemove = true;
                            }
                        }
                    }
                    if (btmAxis.Labels.Items.Count <= 2)
                    {
                        btmAxis.Labels.Items.Clear();
                        double iPoints = 10;
                        double dStep = Math.Pow(dMax / dMin, 1 / iPoints) - 1;
                        for (int i = 0; i < iPoints + 1; i++)
                        {
                            double dVal = dMin * Math.Pow((1 + dStep), i);
                            string strText = GenerateHz(dVal, false, true, true);
                            btmAxis.Labels.Items.Add(dVal, strText);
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
                tChart.Refresh();
            }
            catch
            {
            }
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
                if (!Utils.AllowLog(tChart1.Axes.Bottom.Minimum, tChart1.Axes.Bottom.Maximum))
                {
                    xLogToolStripMenuItem.Checked = false;
                    return;
                }
            }
            tChart1.Axes.Bottom.Logarithmic = xLogToolStripMenuItem.Checked;
            CalculateXGrids(tChart1, tChart1.Axes.Bottom.Minimum, tChart1.Axes.Bottom.Maximum, tChart1.Axes.Bottom.Logarithmic);
        }

        private void yLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double dMin = tChart1.Axes.Left.Minimum;
            double dMax = tChart1.Axes.Left.Maximum;
            if (yLogToolStripMenuItem.Checked)
            {
                if (dMin > 0.0)
                {
                    tChart1.Axes.Left.Logarithmic = true;
                }
                else
                {
                    tChart1.Axes.Left.Logarithmic = false;
                    yLogToolStripMenuItem.Checked = false;
                }
            }
            else
            {
                tChart1.Axes.Left.Logarithmic = false;
                yLogToolStripMenuItem.Checked = false;
            }

            CalculateYGrids(tChart1, dMin, dMax, tChart1.Axes.Left.Logarithmic);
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
            CalculateXGrids(tChart1, dStart, dStop, bLog);
            xLogToolStripMenuItem.Checked = bLog;
        }

        public void SetValueRange(double dStart, double dStop, bool bLog)
        {
            tChart1.Axes.Left.AutomaticMaximum = false;
            tChart1.Axes.Left.AutomaticMinimum = false;
            tChart1.Axes.Left.Minimum = dStart;
            tChart1.Axes.Left.Maximum = dStop;
            if (!Utils.AllowLog(dStart, dStop))
                bLog = false;
            tChart1.Axes.Left.Logarithmic = bLog;
            CalculateYGrids(tChart1, dStart, dStop, bLog);
        }

        public void SetXCaption(string strCaption)
        {
            tChart1.Axes.Bottom.Title.Caption = strCaption;
        }

        public void SetYCaption(string strCaption)
        {
            tChart1.Axes.Left.Title.Caption = strCaption;
        }

        public void SetYCaptionRight(string strCaption)
        {
            tChart1.Axes.Right.Title.Caption = strCaption;
        }

        public void SelectRightAxes(int index)
        {
            tChart1.Series[index].CustomVertAxis = tChart1.Axes.Right;
            tChart1.Axes.Right.Visible = true; ;
        }

        public void SetXAxis(bool bLog)
        {
            tChart1.Axes.Bottom.Logarithmic = bLog;
        }

        public void SetYAxis(bool bLog)
        {
            if (tChart1.Axes.Left.Minimum <= 0.0)
                tChart1.Axes.Left.Logarithmic = false;
            else
                tChart1.Axes.Left.Logarithmic = bLog;
        }

        public void SetXAxis(double dMin, double dMax, bool bAutomatic)
        {
            tChart1.Axes.Bottom.Maximum = dMax;
            tChart1.Axes.Bottom.Minimum = dMin;
            tChart1.Axes.Bottom.Automatic = bAutomatic;
        }

        public void SetYAxis(double dRefLevel, double dRange, bool bDisplayFixed)
        {
            if (bDisplayFixed)
            {
                tChart1.Axes.Left.Maximum = dRefLevel;
                tChart1.Axes.Left.Minimum = dRefLevel - dRange;
                tChart1.Axes.Left.Automatic = false;
                bAdjustYAxis = false;
            }
            else
            {
                tChart1.Axes.Left.Maximum = 0.1;
                tChart1.Axes.Left.Minimum = 0.01;
                tChart1.Axes.Left.Automatic = false;
                bAdjustYAxis = true;
            }
        }

        private void updateChartToolStripMenuItem_Click(object sender, EventArgs e) // Update Chart
        {
            tChart1.Refresh();
        }

        public void AddLimitLine(string limit, Color lineColor)
        {
            bool bLimit = false;
            if (limit.Contains("/"))
            {
                string[] vals = limit.Split('/');
                try
                {
                    double upperLimit = Convert.ToDouble(vals[0]);
                    Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
                    tChart1.Series.Add(fastLine);
                    fastLine.Color = lineColor;
                    fastLine.LinePen.Width = 2;
                    fastLine.LinePen.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                    fastLine.Add(tChart1.Axes.Bottom.Minimum, upperLimit);
                    fastLine.Add(tChart1.Axes.Bottom.Maximum, upperLimit);
                    fastLine.ShowInLegend = false;

                    alLimitLines.Add(fastLine);
                    AdjustYAxis();
                    bLimit = true;
                }
                catch
                {
                }

                try
                {
                    double loweLimit = Convert.ToDouble(vals[1]);
                    Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
                    tChart1.Series.Add(fastLine);
                    fastLine.Color = lineColor;
                    fastLine.LinePen.Width = 2;
                    fastLine.LinePen.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                    fastLine.Add(tChart1.Axes.Bottom.Minimum, loweLimit);
                    fastLine.Add(tChart1.Axes.Bottom.Maximum, loweLimit);
                    fastLine.ShowInLegend = false;

                    alLimitLines.Add(fastLine);
                    AdjustYAxis();
                    bLimit = true;
                }
                catch
                {
                }
            }

            if (bLimit)
            {
                alLimitLinesNames.Add("PerfLimit" + (alLimitLinesNames.Count + 1).ToString());
            }
            tChart1.AfterDraw += tChart1_AfterDraw;
            tChart1.Refresh();
        }

        bool bAdjustYAxis = true;
        int iYRange = 40;
        private void AdjustYAxis()
        {
            tChart1.Axes.Left.Automatic = false;
            double dMax = -100000.0;
            double dMin = 1000000.0;
            bool bLineExist = false;
            for (int i = 0; i < tChart1.Series.Count; i++)
            {
                try
                {
                    Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[i];
                    for (int j = 0; j < fastLine.Count; j++)
                    {
                        double dY = fastLine.YValues[j];
                        if (dY < dMin)
                            dMin = dY;
                        if (dY > dMax)
                            dMax = dY;
                        bLineExist = true;
                    }
                }
                catch
                {
                }
            }

            if (bLineExist)
            {
                if (bAdjustYAxis)
                {
                    if (!tChart1.Axes.Left.Logarithmic)
                    {
                        double dRange = dMax - dMin;
                        if (dRange < iYRange)
                        {
                            double dMiddle = (dMax + dMin) / 2.0;
                            tChart1.Axes.Left.Minimum = dMiddle - iYRange / 2;
                            tChart1.Axes.Left.Maximum = dMiddle + iYRange / 2;
                        }
                        else
                        {
                            tChart1.Axes.Left.Minimum = dMin;
                            tChart1.Axes.Left.Maximum = dMax;
                        }
                    }
                    else
                    {
                        tChart1.Axes.Left.Minimum = dMin;
                        tChart1.Axes.Left.Maximum = dMax;
                        if (dMin > 0.0)
                            CalculateYGrids(tChart1, dMin, dMax, true);
                    }
                }
            }
        }

        public void tChart1_AfterDraw(object sender, Graphics3D g)
        {
            Steema.TeeChart.TChart chart = sender as Steema.TeeChart.TChart;
            ChartFont cf = new ChartFont();
            cf.Size = 8;
            g.TextAlign = StringAlignment.Near;
        }

        private void exportAsJPEGToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void exportAlBMPToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void exportAsMetaFileToolStripMenuItem_Click(object sender, EventArgs e)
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

        public bool GetXLog()
        {
            return tChart1.Axes.Bottom.Logarithmic;
        }

        public bool GetYLog()
        {
            return tChart1.Axes.Left.Logarithmic;
        }

        public string GetYCaption()
        {
            return tChart1.Axes.Left.Title.Caption;
        }

        private void setRangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetChartRangeDialog scrd = new SetChartRangeDialog(!bAdjustYAxis, tChart1.Axes.Left.Maximum, tChart1.Axes.Left.Maximum - tChart1.Axes.Left.Minimum);
            scrd.OnRefLevelChanged += new SetChartRangeDialog.RefLevelChanged(ChartRefLevelChanged);
            scrd.OnRangeChanged += new SetChartRangeDialog.RangeChanged(ChartRangeChanged);
            scrd.OnDisplayFixedChanged += new SetChartRangeDialog.DisplayFixedChanged(ChartDisplayFixedChanged);
            if (scrd.ShowDialog() == DialogResult.OK)
            {
                //TODO Save changes
            }
            SetRefLevelAndRange(scrd.IsDisplayFixed(), scrd.GetRefLevel(), scrd.GetRange(), true);
        }

        private void ChartRefLevelChanged(object sender, DisplayRangeChangedEventArgs e)
        {
            SetRefLevelAndRange(e.bDisplayFixed, e.dRefLevel, e.dRange, true);
        }

        private void ChartRangeChanged(object sender, DisplayRangeChangedEventArgs e)
        {
            SetRefLevelAndRange(e.bDisplayFixed, e.dRefLevel, e.dRange, true);
        }

        private void ChartDisplayFixedChanged(object sender, DisplayRangeChangedEventArgs e)
        {
            SetRefLevelAndRange(e.bDisplayFixed, e.dRefLevel, e.dRange, true);
        }

        public void SetRefLevelAndRange(bool bDisplayFixed, double dRefLevel, double dRange, bool bRefresh)
        {
            if (bDisplayFixed)
            {
                bAdjustYAxis = false;
                tChart1.Axes.Left.Maximum = dRefLevel;
                tChart1.Axes.Left.Minimum = dRefLevel - dRange;
            }
            else
            {
                bAdjustYAxis = true;
                AdjustYAxis();
            }

            if (bRefresh)
                tChart1.Refresh();
        }

        private System.Drawing.Drawing2D.DashStyle GetPenStyle(int iType)
        {
            if (iType == 0)
                return System.Drawing.Drawing2D.DashStyle.Solid;
            else if (iType == 1)
                return System.Drawing.Drawing2D.DashStyle.Dash;
            else if (iType == 2)
                return System.Drawing.Drawing2D.DashStyle.Dot;
            else
                return System.Drawing.Drawing2D.DashStyle.Solid;
        }

        public void RefreshChart()
        {
            AdjustYAxis();
            tChart1.Refresh();
        }

        public void InitLines(int num)
        {
            for (int i = 0; i < num; i++)
            {
                Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
                tChart1.Series.Add(fastLine);
                if (i < linesColor.Length)
                {
                    fastLine.Color = linesColor[i];
                }
                fastLine.Title = "PerfLine" + (i + 1).ToString();
                alFastLines.Add(fastLine);
                fastLine.ShowInLegend = true;
            }
        }

        public void SetLineTitle(int idx, string title)
        {
            if (title != null && title != "")
            {
                Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)alFastLines[idx];
                fastLine.Title = title;
            }
        }

        ArrayList alFastLines = new ArrayList();
        public void AddPoint( int idx, double dX, double dY )
        {
            if (idx >= alFastLines.Count)
            {
                return;
            }

            Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alFastLines[idx];
            line1.Add(dX, dY);
        }

        public ArrayList GetLines()
        {
            return alFastLines;
        }

        public void ClearLines()
        {
            for (int i = 0; i < alFastLines.Count; i++)
            {
                Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alFastLines[i];
                line1.Clear();
            }
        }

        public void SetAfterDraw()
        {
            tChart1.AfterDraw += tChart1_AfterDraw;
        }

        public void ClearValues(int iStart, int iStop)
        {
            for (int i = 0; i < alFastLines.Count; i++)
            {
                ArrayList alX = new ArrayList();
                ArrayList alY = new ArrayList();

                Steema.TeeChart.Styles.FastLine line1 = (Steema.TeeChart.Styles.FastLine)alFastLines[i];
                if (line1 != null)
                {
                    for (int j = 0; j < iStart; j++)
                    {
                        alX.Add(line1.XValues[j]);
                        alY.Add(line1.YValues[j]);
                    }

                    line1.Clear();
                    for (int j = 0; j < alX.Count; j++)
                    {
                        line1.Add((double)alX[j], (double)alY[j]);
                    }
                }
            }
            tChart1.Refresh();
        }

        private void exportDataToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "CSV|*.csv";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                //tChart1.Export.Image.JPEG.Width = 600;
                //tChart1.Export.Image.JPEG.Height = 280;
                //tChart1.Export.Image.JPEG.Save(saveFileDialog1.FileName);
                tChart1.Export.Data.Text.Save(saveFileDialog1.FileName);
            }
        }
    }
}
