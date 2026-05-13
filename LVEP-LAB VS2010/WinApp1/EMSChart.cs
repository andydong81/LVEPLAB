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
    public partial class EMSChart : UserControl
    {
        double m_dStartFreq;
        double m_dStopFreq;
        bool m_bPosition = false;
        public delegate void AddSusceptivePoint(object sender, AddSusceptivePointEventArgs e);  //定义委托   
        public event AddSusceptivePoint OnAddSusceptivePoint;  //此委托类型类型的事件
        public delegate void RemoveSusceptivePoint(object sender, RemoveSusceptivePointEventArgs e);  //定义委托   
        public event RemoveSusceptivePoint OnRemoveSusceptivePoint;  //此委托类型类型的事件
        public bool bInMeasurement = false;
        ToolStripMenuItem showLegendToolStripMenuItem;
        ArrayList alLines = new ArrayList();
        ArrayList alLinesNames = new ArrayList();
        double dRemoveX, dRemoveY;

        public EMSChart()
        {
            InitializeComponent();
            tChart1.Legend.Visible = true;
            tChart1.Legend.Alignment = Steema.TeeChart.LegendAlignments.Right;
            //tChart1.Legend.ColumnWidthAuto = false;
            tChart1.Legend.Width = 300;
            tChart1.Legend.Symbol.Width = 20;
            //tChart1.Legend.LegendStyle = Steema.TeeChart.LegendStyles.Palette;
            tChart1.Legend.Left = 40;
            tChart1.Legend.Right = 100;
            lblFreqVal.Text = "";

            tChart1.Panel.MarginBottom = 1;
            tChart1.Panel.MarginTop = 10;

            /*showLegendToolStripMenuItem = new ToolStripMenuItem();
            showLegendToolStripMenuItem.CheckOnClick = true;
            showLegendToolStripMenuItem.Checked = false;
            showLegendToolStripMenuItem.CheckState = CheckState.Unchecked;
            showLegendToolStripMenuItem.Text = "Show Legend";
            showLegendToolStripMenuItem.Click += new System.EventHandler(showLegendToolStripMenuItem_Click);
            contextMenuStrip1.Items.Add(showLegendToolStripMenuItem);*/

            startMarkToolStripMenuItem.Enabled = false;
            endMarkToolStripMenuItem.Enabled = false;
            removeMarkToolStripMenuItem.Enabled = false;

            tChart1.Axes.Left.MaximumOffset = 16;
            tChart1.Axes.Left.MinimumOffset = 16;
            tChart1.SizeChanged += new EventHandler(tChart1_SizeChanged);
        }
        
        private void tChart1_SizeChanged(object sender, EventArgs e)
        {
            Steema.TeeChart.TChart chart = sender as Steema.TeeChart.TChart;
            CalculateXGrids(chart, chart.Axes.Bottom.Minimum, chart.Axes.Bottom.Maximum, chart.Axes.Bottom.Logarithmic);
        }

        public void SetMarkEnable()
        {
            startMarkToolStripMenuItem.Enabled = true;
            endMarkToolStripMenuItem.Enabled = true;
            removeMarkToolStripMenuItem.Enabled = true;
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
                dRemoveX = ser.XScreenToValue(e.X);
                dRemoveY = ser.YScreenToValue(e.Y);
                return;
            }

            lblFreqVal.Location = new Point( e.Location.X, e.Location.Y +25 );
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

            if( bLog )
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
                            if ( (j==1) || (j == 3) || (j == 6))
                                stbl.AddRow(dVal1, true);
                            else
                                stbl.AddRow(dVal1, false);
                        }
                    }
                }

                double dVal3 = Convert.ToDouble( stbl.GetValue( 0, 0 ) );
                if( !Math.Equals( dVal3, dMin ) )
                    stbl.InsertRow(0, dMin, true);
                dVal3 = Convert.ToDouble(stbl.GetValue(stbl.RowCount - 1, 0) );
                if( !Math.Equals( dVal3, dMax) )
                    stbl.AddRow( dMax, true );

                if (stbl.RowCount > 2)
                {
                    double dVal_1 = Convert.ToDouble(stbl.GetValue(0, 0));
                    double dVal_2 = Convert.ToDouble(stbl.GetValue(1, 0) );
                    if( (dVal_2 / dVal_1) < 1.5 )
                    {
                        stbl.RemoveAt( 0 );
                    }
                }
                if( stbl.RowCount > 2 )
                {
                    double dVal_1 = Convert.ToDouble(stbl.GetValue(stbl.RowCount-2, 0));
                    double dVal_2 = Convert.ToDouble(stbl.GetValue(stbl.RowCount-1, 0));
                    if ((dVal_2 / dVal_1) < 1.5)
                    {
                        stbl.RemoveAt(stbl.RowCount-1);
                    }
                }

                for (int i = 0; i < stbl.RowCount; i++)
                {
                    double dVal2 = Convert.ToDouble(stbl.GetValue(i, 0 ));
                    int iVal  = Convert.ToInt32( dVal2 * 1000.0);
                    dVal2 = Convert.ToDouble(iVal) / 1000.0;
                    leftAxis.Labels.Items.Add(dVal2);
                    int iIdx = leftAxis.Labels.Items.Count-1;
                    if (Convert.ToBoolean(stbl.GetValue(i, 1)))
                        leftAxis.Labels.Items[iIdx].Text = dVal2.ToString( );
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
            tChart.Axes.Bottom.Minimum = dMin;
            tChart.Axes.Bottom.Maximum = dMax;
            tChart.Axes.Bottom.Logarithmic = bLog;
            tChart.Axes.Bottom.MinorTickCount = 0;

            Steema.TeeChart.Axis btmAxis = tChart.Axes.Bottom;
            btmAxis.Labels.Items.Clear();
            double dLimit = 1.3;
            if (tChart.Width <= 600)
                dLimit = 1.5;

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
                    for (int i = 0; i < iPoints+1; i++)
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
            CalculateXGrids(tChart1, tChart1.Axes.Bottom.Minimum, tChart1.Axes.Bottom.Maximum, tChart1.Axes.Bottom.Logarithmic);
        }

        private void yLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double dMin = tChart1.Axes.Left.Minimum;
            double dMax = tChart1.Axes.Left.Maximum;
            if( yLogToolStripMenuItem.Checked )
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

        public void SetYAxis(double dRefLevel, double dRange, bool bDisplayFixed )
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

        public void ClearLines()
        {
            for (int i = 0; i < tChart1.Series.Count; i++)
                tChart1.Series[i].Dispose();
            tChart1.Series.Clear();

            Line = null;

            for (int i = 0; i < strLimitTitle.Length; i++)
                strLimitTitle[i] = "";

            alLines.Clear();
            alLinesNames.Clear();

            iLimitNum = 0;
        }

        Color[] cLimit = new Color[10];
        string[] strLimitTitle = new string[10];
        int iLimitNum = 0;
        public void AddLimitLine(DataGridView dgv, Color lineColor, string linename) // Need interpolation
        {
            if ((dgv == null) || (dgv.RowCount < 2))
                return;

            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            if (iLimitNum == 0)
            {
                fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine1.iType);
                //fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine1.iWidth;
                //fastLine.Color = stGraphAttr.stAttrLimitLine1.color;
                fastLine.LinePen.Width = 2;
                fastLine.Color = lineColor;
                cLimit[iLimitNum] = fastLine.Color;
            }
            else
            {
                fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine2.iType);
                //fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine2.iWidth;
                fastLine.Color = stGraphAttr.stAttrLimitLine2.color;
                fastLine.LinePen.Width = 2;
                fastLine.Color = lineColor;
                cLimit[iLimitNum] = fastLine.Color;
            }

            fastLine.Title = linename;
            tChart1.Series.Add(fastLine);
            strLimitTitle[iLimitNum] = linename;
            iLimitNum++;

            int iPoints = 5001;
            double dStep = (m_dStopFreq - m_dStartFreq) / (iPoints - 1);
            if (dStep > 0)
            {
                fastLine.Add(m_dStartFreq, Utils.CalculateY(m_dStartFreq, dgv));
                for (int i = 0; i < dgv.RowCount - 1; i++)
                {
                    double dFreq1 = Convert.ToDouble(dgv.Rows[i].Cells[0].Value);
                    double dFreq2 = Convert.ToDouble(dgv.Rows[i + 1].Cells[0].Value);
                    while (dFreq1 < dFreq2)
                    {
                        if ((dFreq1 >= m_dStartFreq) && (dFreq1 <= m_dStopFreq))
                            fastLine.Add(dFreq1, Utils.CalculateY(dFreq1, dgv));
                        dFreq1 += dStep;
                    }
                    if ((dFreq2 >= m_dStartFreq) && (dFreq2 <= m_dStopFreq))
                        fastLine.Add(dFreq2, Utils.CalculateY(dFreq2, dgv));
                }

                for (int i = 0; i < dgv.RowCount - 1; i++)
                {
                    double dFreq = Convert.ToDouble( dgv.Rows[i].Cells[0].Value );
                    double dLevel = Convert.ToDouble( dgv.Rows[i].Cells[1].Value );
                    fastLine.Add(dFreq, dLevel);
                }

                alLines.Add(fastLine);
                string limitname = "LIMIT1";
                if (iLimitNum == 2)
                    limitname = "LIMIT2";
                else if (iLimitNum == 3)
                    limitname = "LIMIT3";

                alLinesNames.Add( limitname ); 
                AdjustYAxis();

                tChart1.AfterDraw += tChart1_AfterDraw;
                tChart1.Refresh();
            }
        }

        public void AddLimitLine(SimpleTable stbl, Color lineColor, string linename) // no interpolation
        {
            if (stbl.RowCount < 2)
                return;

            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            fastLine.LinePen.Style = GetPenStyle( stGraphAttr.stAttrCaliLine.iType);
            fastLine.LinePen.Width = stGraphAttr.stAttrCaliLine.iWidth;
            fastLine.Color = stGraphAttr.stAttrCaliLine.color;
            fastLine.Title = linename;
            tChart1.Series.Add(fastLine);
            cLimit[iLimitNum] = fastLine.Color;
            strLimitTitle[iLimitNum] = linename;
            iLimitNum++;

            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dFreq = Convert.ToDouble(stbl.GetValue(i, 0));
                double dLevel = Convert.ToDouble( stbl.GetValue(i, 1));
                fastLine.Add(dFreq, dLevel);
            }
            alLines.Add(fastLine);
            alLinesNames.Add("CALILINE");
            AdjustYAxis();

            tChart1.AfterDraw += tChart1_AfterDraw;
            tChart1.Refresh();
        }

        Steema.TeeChart.Styles.FastLine Line = null;
        bool bAdjustYAxis = true;
        int iYRange = 40;
        private void AdjustYAxis()
        {
            tChart1.Axes.Left.Automatic = false;
            double dMax = -100000.0;
            double dMin = 1000000.0;
            bool bLineExist = false;
            for( int i = 0; i < tChart1.Series.Count; i ++ )
            {
                try
                {
                    Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)tChart1.Series[i];
                    for( int j = 0; j < fastLine.Count; j ++ )
                    {
                        double dY = fastLine.YValues[j];
                        if( dY < dMin )
                            dMin = dY;
                        if( dY > dMax )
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
                        if( dMin > 0.0 )
                            CalculateYGrids(tChart1, dMin, dMax, true);
                    }
                }
            }
        }

        public void AddNewPoint(double dX, double dY, string name)
        {
            if (Line == null)
            {
                Line = new Steema.TeeChart.Styles.FastLine();
                Line.Color = stGraphAttr.stAttrCurLine.color;
                Line.LinePen.Style = GetPenStyle(stGraphAttr.stAttrCurLine.iType);
                Line.LinePen.Width = stGraphAttr.stAttrCurLine.iWidth;
                Line.Title = name;
                tChart1.Series.Add(Line);
                alLines.Add(Line);
                alLinesNames.Add("CURLINE");
            }

            Line.Add(dX, dY);
            CalculateYGrids(tChart1, tChart1.Axes.Left.Minimum, tChart1.Axes.Left.Maximum, tChart1.Axes.Left.Logarithmic);
            AdjustYAxis();

            tChart1.Refresh();
        }

        public void UpdateCurrentPoint(double dX, double dY)
        {
            if (Line != null && Line.Count > 0)
            {
                Line.YValues[Line.Count - 1] = dY;
            }
            tChart1.Refresh();
        }

        public Steema.TeeChart.Styles.FastLine GetLine()
        {
            return Line;
        }

        double FindMin(Steema.TeeChart.Styles.FastLine fastLine)
        {
            double dMin = 10000.0;
            for( int i = 0; i < fastLine.Count; i ++ )
            {
                if( dMin > fastLine.YValues[i] )
                    dMin = fastLine.YValues[i];
            }
            return dMin;
        }
        
        double FindMax(Steema.TeeChart.Styles.FastLine fastLine)
        {
            double dMax = -10000.0;
            for (int i = 0; i < fastLine.Count; i++)
            {
                if (dMax < fastLine.YValues[i])
                    dMax = fastLine.YValues[i];
            }
            return dMax;
        }

        public void AddNewPoint_1(double dX, double dY, string name)
        {
            if (Line == null)
            {
                Line = new Steema.TeeChart.Styles.FastLine();
                Line.LinePen.Style = GetPenStyle(stGraphAttr.stAttrCurLine.iType);
                Line.LinePen.Width = stGraphAttr.stAttrCurLine.iWidth;
                Line.Color = stGraphAttr.stAttrCurLine.color;
                Line.Title = name;
                tChart1.Series.Add(Line);
                alLines.Add(Line);
                alLinesNames.Add("CURLINE");
            }

            Line.Add(dX, dY);
            AdjustYAxis();
        }

        public void SetCurLineColor(System.Drawing.Color color)
        {
            if (Line != null)
                Line.Color = color;
        }

        public void ClearLine( )
        {
            if( Line != null )
                Line.Clear();
            tChart1.Refresh();
        }

        public void ClearMarks()
        {
            if (Points1 != null)
                Points1.Clear();
            tChart1.Refresh();
        }

        Steema.TeeChart.Styles.Points Points1 = null;
        public ArrayList GetMarksFreqArr()
        {
            ArrayList al = new ArrayList();
            for( int i = 0; i < Points1.Count; i ++ )
                al.Add( Points1.XValues[i]);
            return al;
        }

        public ArrayList GetMarksLevelArr()
        {
            ArrayList al = new ArrayList();
            for( int i = 0; i < Points1.Count; i ++ )
                al.Add( Points1.YValues[i] );
            return al;
        }

        int iMarkStatus;
        bool bMarkEnable = false;
        private void startMarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!startMarkToolStripMenuItem.Enabled)
                return;

            if (cursorTool1.Active)
                return;

            bMarkEnable = true;
            iMarkStatus = 0;
            cursorTool1.Active = true;
            tChart1.MouseUp -= (MouseEventHandler)tChart1_MouseUp;
            tChart1.MouseDown -= (MouseEventHandler)tChart1_MouseDown;
            cursorTool1.FollowMouse = true;
            cursorTool1.Pen.Color = Color.Red;
            cursorTool1.Pen.Width = 1;
            cursorTool1.Pen.Transparency = 0;
        }

        private void endMarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!endMarkToolStripMenuItem.Enabled)
                return;

            if (!cursorTool1.Active)
                return;

            bMarkEnable = false;
            iMarkStatus = -1;
            cursorTool1.Active = false;
            tChart1.MouseUp += (MouseEventHandler)tChart1_MouseUp;
            tChart1.MouseDown += (MouseEventHandler)tChart1_MouseDown;
            tChart1.MouseMove -= tChart1_MouseMove;
        }

        double dStartX, dStopX;
        Steema.TeeChart.Styles.Points SusceptivePoints = null; 
        private void tChart1_MouseClick(object sender, MouseEventArgs e)
        {
            if (Line == null )
                return;

            if (!bMarkEnable)
                return;

            double dX = Line.XScreenToValue(e.X);
            if (iMarkStatus == 0)
            {
                dStartX = dX;
                iMarkStatus = 1;
                cursorTool1.FollowMouse = false;
                cursorTool1.Pen.Transparency = 80;
                cursorTool1.Pen.Color = Color.Blue;
                tChart1.MouseMove += tChart1_MouseMove;
            }
            else if (iMarkStatus == 1)
            {
                ArrayList al = new ArrayList();
                if (SusceptivePoints != null)
                {
                    for (int i = 0; i < SusceptivePoints.Count; i++)
                    {
                        string description = SusceptivePoints[i].Label;
                        bool bFound = false;
                        for (int j = 0; j < al.Count; j++)
                        {
                            if (description == (string)al[j])
                            {
                                bFound = true;
                                break;
                            }
                        }
                        if( !bFound )
                            al.Add(SusceptivePoints[i].Label);
                    }
                }

                dStopX = dX;
                if (dStartX < dStopX)
                    AddFrequency(dStartX, dStopX, strCurDescription);
                else
                    AddFrequency(dStopX, dStartX, strCurDescription);
                iMarkStatus = -1;
                bMarkEnable = false;
                cursorTool1.Active = false;
                tChart1.MouseUp += (MouseEventHandler)tChart1_MouseUp;
                tChart1.MouseDown += (MouseEventHandler)tChart1_MouseDown;
                tChart1.MouseMove -= tChart1_MouseMove;
                tChart1.Refresh();
            }
        }

        string strCurDescription = "";
        private void sdf_OnAddDescription(object sender, AddDescriptionEventArgs eventArgs)
        {
            strCurDescription = eventArgs.strDescription;
        }

        private void tChart1_MouseMove(object sender, MouseEventArgs e)
        {
            if (tChart1.Series.Count < 1)
                return;

            Steema.TeeChart.Styles.Series ser = tChart1.Series[0];
            double dMouseX = ser.XScreenToValue(e.X); 
            int iMouseX = ser.CalcXPosValue(dMouseX);
            int iStartX = ser.CalcXPosValue(dStartX);

            if( tChart1.Axes.Bottom.Logarithmic )
                cursorTool1.XValue = Math.Sqrt(dMouseX * dStartX);
            else
                cursorTool1.XValue = (dMouseX + dStartX)/2;
            cursorTool1.Pen.Width = Math.Abs(iMouseX - iStartX);
        }

        private void AddSusceptivePoint_1( double dFreq, double dLevel, string strDesc )
        {
            bool bFound = false;

            for( int i = 0; i < SusceptivePoints.Count; i ++ )
            {
                double d1 = SusceptivePoints.XValues[i];
                if( Math.Equals( d1, dFreq ) )
                {
                    bFound = true;
                    break;
                }
            }

            if( !bFound )
            {
                SusceptivePoints.Add( dFreq, dLevel, strDesc );
                if( OnAddSusceptivePoint != null )
                    OnAddSusceptivePoint(this, new AddSusceptivePointEventArgs(dFreq, dLevel, strDesc, false));
            }
        }

        private void AddFrequency(double dStart, double dStop, string strDesc )
        {
            if (SusceptivePoints == null)
            {
                SusceptivePoints = new Steema.TeeChart.Styles.Points();
                SusceptivePoints.Pointer.Color = Color.DeepPink;
                SusceptivePoints.Pointer.Style = Steema.TeeChart.Styles.PointerStyles.DownTriangle;
                tChart1.Series.Add(SusceptivePoints);
            }

            ArrayList alFrequencies = new ArrayList();
            ArrayList alLevels = new ArrayList();
            double dPreFreq = -1;
            double dMaxLevel = -1000.0;
            for( int i = 0; i < Line.Count; i ++ )
            {
                double dFreq = Line.XValues[i];
                if( dFreq != dPreFreq )
                {
                    alFrequencies.Add( dFreq );
                    if( dMaxLevel > -999.0 )
                        alLevels.Add( dMaxLevel );
                    dMaxLevel = -1000.0;
                }
                if( dMaxLevel < Line.YValues[i] )
                    dMaxLevel = Line.YValues[i];
            }
            alLevels.Add( dMaxLevel );

            for (int i = 0; i < alFrequencies.Count-1; i++)
            {
                double dFreq1 = (double)alFrequencies[i];
                double dFreq2 = (double)alFrequencies[i + 1];
                if ((dStart >= dFreq1) && (dStart <= dFreq2) && (dStop >= dFreq1) && (dStop <= dFreq2))
                {
                    AddSusceptivePoint_1(dFreq1, (double)alLevels[i], strDesc);
                    return;
                }
            }

            for (int i = 0; i < alFrequencies.Count; i++)
            {
                double dFreq = (double)alFrequencies[i];

                if ((dFreq >= dStart) && (dFreq <= dStop))
                {
                    AddSusceptivePoint_1(dFreq, (double)alLevels[i], strDesc);
                }
            }
        }

        public SimpleTable GetSusceptivePoints()
        {
            if (SusceptivePoints != null)
            {
                SimpleTable stbl = new SimpleTable(2);
                for (int i = 0; i < SusceptivePoints.Count; i++)
                {
                    stbl.AddRow(SusceptivePoints.XValues[i], SusceptivePoints.YValues[i]);
                }
                return stbl;
            }
            return null;
        }

        public void RestoreSuspectivePoints(double dX, double dY)
        {
            if (SusceptivePoints == null)
            {
                SusceptivePoints = new Steema.TeeChart.Styles.Points();
                SusceptivePoints.Color = Color.DeepPink;
                SusceptivePoints.Pointer.Style = Steema.TeeChart.Styles.PointerStyles.DownTriangle;
                tChart1.Series.Add( SusceptivePoints );
            }

            SusceptivePoints.Add(dX, dY);
        }

        public void tChart1_KeyDown( double dFreq, double dLevel, string description )
        {
            if (!bInMeasurement)
                return;

            AddFrequency_1( dFreq, dLevel, description );
        }

        private void AddFrequency_1( double dFreq, double dLevel, string description )
        {
            if (SusceptivePoints == null)
            {
                SusceptivePoints = new Steema.TeeChart.Styles.Points();
                SusceptivePoints.Pointer.Color = Color.DeepPink;
                SusceptivePoints.Pointer.Style = Steema.TeeChart.Styles.PointerStyles.DownTriangle;
                tChart1.Series.Add(SusceptivePoints);
            }

            SusceptivePoints.Add( dFreq, dLevel );
            SusceptivePoints[SusceptivePoints.Count - 1].Label = description;
            if (OnAddSusceptivePoint != null)
            {
                OnAddSusceptivePoint(this, new AddSusceptivePointEventArgs(dFreq, dLevel, description, true));
            }
        }

        public double GetLevel(double dFreq)
        {
            if (Line == null)
                return -1000.0;

            int idx = 0;
            for (int i = 0; i < Line.Count-1; i++)
            {
                double dFreq1 = Line.XValues[i];
                double dFreq2 = Line.XValues[i+1];
                if ((dFreq >= dFreq1) && (dFreq <= dFreq2))
                {
                    double d1 = Line.YValues[i];
                    double d2 = Line.YValues[i + 1];
                    double dSlope = (d2 - d1) / (dFreq2 - dFreq2);
                    return d1 + dSlope * (dFreq - dFreq1);
                }
            }
            return 1000.0;
        }

        private double GetMinVal()
        {
            double dMin = 1000.0;
            for (int i = 0; i < tChart1.Series.Count; i++)
            {
                double dTmp = GetMinVal(tChart1.Series[i]);
                if (dMin > dTmp)
                    dMin = dTmp;
            }
            return dMin;
        }

        private double GetMinVal(Steema.TeeChart.Styles.Series series)
        {
            double dMin = 1000.0;
            for (int i = 0; i < series.Count; i++)
            {
                double dTmp = series.YValues[i];
                if (dMin > dTmp)
                    dMin = dTmp;
            }
            return dMin;
        }

        private double GetMaxVal()
        {
            double dMax = -1000.0;
            for (int i = 0; i < tChart1.Series.Count; i++)
            {
                double dTmp = GetMinVal(tChart1.Series[i]);
                if (dMax < dTmp)
                    dMax = dTmp;
            }
            return dMax;
        }

        private double GetMaxVal(Steema.TeeChart.Styles.Series series)
        {
            double dMax = -1000.0;
            for (int i = 0; i < series.Count; i++)
            {
                double dTmp = series.YValues[i];
                if (dMax < dTmp)
                    dMax = dTmp;
            }
            return dMax;
        }

        public void tChart1_AfterDraw(object sender, Graphics3D g)
        {
            Steema.TeeChart.TChart chart = sender as Steema.TeeChart.TChart;
            ChartFont cf = new ChartFont();
            cf.Size = 8;
            g.TextAlign = StringAlignment.Near;

            int iY = 10;
            for (int i = 0; i < iLimitNum; i++)
            {
                cf.Color = cLimit[i];
                g.TextOut(cf, 50, iY, strLimitTitle[i]);
                iY += 10;
            }
        }

        Steema.TeeChart.TChart tChart2;
        public Steema.TeeChart.TChart ReproduceChart(int iWidth, int iHeight)
        {
            tChart2 = new Steema.TeeChart.TChart();

            tChart2.Size = new Size(iWidth, iHeight);
            tChart2.Legend.Visible = false;
            tChart2.Aspect.View3D = false;
            tChart2.BackColor = System.Drawing.Color.White;
            tChart2.Header.Visible = false;
            tChart2.Panel.Bevel.Outer = Steema.TeeChart.Drawing.BevelStyles.None;

            tChart2.Axes.Bottom.Grid.ZPosition = 0;
            // 
            // 
            // 
            tChart2.Axes.Bottom.Ticks.Length = 0;
            // 
            // 
            // 
            tChart2.Axes.Bottom.TicksInner.Length = tChart1.Axes.Bottom.TicksInner.Length;
            // 
            // 
            // 
            tChart2.Axes.Depth.Automatic = true;
            // 
            // 
            // 
            tChart2.Axes.Depth.Grid.ZPosition = 0;
            // 
            // 
            // 
            tChart2.Axes.DepthTop.Automatic = true;
            // 
            // 
            // 
            tChart2.Axes.DepthTop.Grid.ZPosition = 0;
            // 
            // 
            // 
            tChart2.Axes.Left.Automatic = true;
            // 
            // 
            // 
            tChart2.Axes.Left.Grid.ZPosition = 0;
            tChart2.Axes.Left.MaximumOffset = tChart1.Axes.Left.MaximumOffset;
            tChart2.Axes.Left.MinimumOffset = tChart1.Axes.Left.MinimumOffset;
            // 
            // 
            // 
            tChart2.Axes.Left.Ticks.Length = 0;
            // 
            // 
            // 
            tChart2.Axes.Left.TicksInner.Length = tChart1.Axes.Left.TicksInner.Length;
            tChart2.Axes.Left.TicksInner.Width = tChart1.Axes.Left.TicksInner.Width;
            // 
            // 
            // 
            tChart2.Axes.Right.Automatic = true;
            // 
            // 
            // 
            tChart2.Axes.Right.Grid.ZPosition = 0;
            // 
            // 
            // 
            tChart2.Axes.Top.Automatic = true;
            // 
            // 
            // 
            tChart2.Axes.Top.Grid.ZPosition = 0;
            tChart2.BackColor = System.Drawing.Color.Transparent;
            tChart2.BackgroundImage = null;

            tChart2.Axes.Left.Title.Caption = tChart1.Axes.Left.Title.Caption;
            tChart2.Axes.Left.Maximum = tChart1.Axes.Left.Maximum;
            tChart2.Axes.Left.Minimum = tChart1.Axes.Left.Minimum;
            tChart2.Axes.Left.Logarithmic = tChart1.Axes.Left.Logarithmic;
            tChart2.Axes.Left.Automatic = tChart1.Axes.Left.Automatic;

            tChart2.Panel.MarginBottom = tChart1.Panel.MarginBottom;
            tChart2.Panel.MarginLeft = tChart1.Panel.MarginLeft;
            tChart2.Panel.MarginRight = tChart1.Panel.MarginRight;
            tChart2.Panel.MarginTop = tChart1.Panel.MarginTop;
            tChart2.Panel.MarginUnits = tChart1.Panel.MarginUnits;

            tChart2.Axes.Left.Grid.Style = System.Drawing.Drawing2D.DashStyle.Dash;
            tChart2.Axes.Bottom.Grid.Style = System.Drawing.Drawing2D.DashStyle.Dash;
            tChart2.Axes.Left.Grid.Width = 0;
            tChart2.Axes.Bottom.Grid.Width = 0;

            tChart2.AfterDraw += tChart1_AfterDraw;

            tChart2.Axes.Bottom.Title.Caption = tChart1.Axes.Bottom.Title.Caption;
            tChart2.Axes.Bottom.Automatic = false;
            tChart2.Axes.Bottom.Logarithmic = tChart1.Axes.Bottom.Logarithmic;
            tChart2.Axes.Bottom.Minimum = m_dStartFreq;
            tChart2.Axes.Bottom.Maximum = m_dStopFreq;
            CalculateXGrids(tChart2, tChart2.Axes.Bottom.Minimum, tChart2.Axes.Bottom.Maximum, tChart2.Axes.Bottom.Logarithmic);

            AddPoints( Points1 );
            AddPoints( SusceptivePoints );
            AddLines();

            tChart2.Axes.Left.Maximum = tChart1.Axes.Left.Maximum;
            tChart2.Axes.Left.Minimum = tChart1.Axes.Left.Minimum;
            tChart2.Axes.Left.Automatic = tChart1.Axes.Left.Automatic;

            CalculateYGrids(tChart2, tChart2.Axes.Left.Minimum, tChart2.Axes.Left.Maximum, tChart2.Axes.Left.Logarithmic);

            tChart2.Refresh();
            return tChart2;
        }

        private void AddPoints(Steema.TeeChart.Styles.Points points1)
        {
            if (points1 != null && (points1.Count > 0))
            {
                Steema.TeeChart.Styles.Points newpoints = new Steema.TeeChart.Styles.Points();
                tChart2.Series.Add(newpoints);
                newpoints.Color = points1.Color;
                newpoints.Pointer.Style = points1.Pointer.Style;
                for (int i = 0; i < points1.Count; i++)
                {
                    newpoints.Add(points1.XValues[i], points1.YValues[i]);
                }
            }
        }

        private void AddLines( )
        {
            for (int i = 0; i < alLines.Count; i++)
            {
                Steema.TeeChart.Styles.FastLine fastline = (Steema.TeeChart.Styles.FastLine)alLines[i];
                if ((fastline != null) && (fastline.Count >= 2))
                {
                    Steema.TeeChart.Styles.FastLine newfastline = new Steema.TeeChart.Styles.FastLine();
                    tChart2.Series.Add(newfastline);
                    newfastline.Color = fastline.Color;
                    newfastline.LinePen.Width = fastline.LinePen.Width;
                    for (int j = 0; j < fastline.Count; j++)
                        newfastline.Add(fastline.XValues[j], fastline.YValues[j]);
                }
            }
        }

        public void RefreshSuspectivePoints(ArrayList alFreq, ArrayList alLevel)
        {
            if (SusceptivePoints != null)
            {
                SusceptivePoints.Clear();
                for (int i = 0; i < alFreq.Count; i++)
                {
                    SusceptivePoints.Add((double)alFreq[i], (double)alLevel[i]);
                }
            }
            tChart1.Refresh();
        }

        public void RefreshSuspectivePoint(double freq, double level)
        {
            if (SusceptivePoints != null)
            {
                for (int i = 0; i < SusceptivePoints.Count; i++)
                {
                    double freq1 = SusceptivePoints.XValues[i];
                    if (Math.Equals(freq, freq1))
                    {
                        SusceptivePoints.YValues[i] = level;
                        break;
                    }
                }
            }
            tChart1.Refresh();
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

        public void SetLegend(bool b)
        {
            tChart1.Legend.Visible = b;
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

        private void removeMarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double dX = tChart1.Axes.Bottom.Maximum - tChart1.Axes.Bottom.Minimum;
            double dY = tChart1.Axes.Left.Maximum - tChart1.Axes.Left.Minimum;

            double[] dX1 = new double[SusceptivePoints.Count];
            double[] dY1 = new double[SusceptivePoints.Count];
            for (int i = 0; i < SusceptivePoints.Count; i++)
            {
                dX1[i] = SusceptivePoints.XValues[i];
                dY1[i] = SusceptivePoints.YValues[i];
            }

            int iRemoveIdx = -1;
            for (int i = 0; i < SusceptivePoints.Count; i++)
            {
                if (((Math.Abs(dX1[i]- dRemoveX) / dX) < 0.03) && ((Math.Abs(dY1[i] - dRemoveY) / dY) < 0.03))
                {
                    iRemoveIdx = i;
                    OnRemoveSusceptivePoint(this, new RemoveSusceptivePointEventArgs(iRemoveIdx));
                    break;
                }
            }

            SusceptivePoints.Clear();
            for (int i = 0; i < dX1.Length; i++)
            {
                if (i != iRemoveIdx)
                {
                    SusceptivePoints.Add(dX1[i], dY1[i]);
                }
            }
        }

        public void ClearValues(int iStart, int iStop)
        {
            ArrayList alX = new ArrayList();
            ArrayList alY = new ArrayList();

            if (Line != null)
            {
                for (int i = 0; i < iStart; i++)
                {
                    alX.Add(Line.XValues[i]);
                    alY.Add(Line.YValues[i]);
                }

                Line.Clear();
                for (int i = 0; i < alX.Count; i++)
                {
                    Line.Add((double)alX[i], (double)alY[i]);
                }
                tChart1.Refresh();
            }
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
            SetRefLevelAndRange( e.bDisplayFixed, e.dRefLevel, e.dRange, true );
        }

        private void ChartRangeChanged(object sender, DisplayRangeChangedEventArgs e)
        {
            SetRefLevelAndRange( e.bDisplayFixed, e.dRefLevel, e.dRange, true );
        }

        private void ChartDisplayFixedChanged(object sender, DisplayRangeChangedEventArgs e)
        {
             SetRefLevelAndRange( e.bDisplayFixed, e.dRefLevel, e.dRange, true );
        }

        private void SetRefLevelAndRange(bool bDisplayFixed, double dRefLevel, double dRange, bool bRefresh)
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

            if( bRefresh )
                tChart1.Refresh();
        }

        structGraphAttr stGraphAttr;
        public void SetAttr(structGraphAttr st)
        {
            stGraphAttr = new structGraphAttr();
            stGraphAttr.stAttrCurLine = new structLineAttr();
            stGraphAttr.stAttrCurLine.iType = st.stAttrCurLine.iType;
            stGraphAttr.stAttrCurLine.iWidth = st.stAttrCurLine.iWidth;

            stGraphAttr.stAttrCurLine.color = st.stAttrCurLine.color;
            stGraphAttr.stAttrCaliLine = new structLineAttr();
            stGraphAttr.stAttrCaliLine.iType = st.stAttrCaliLine.iType;
            stGraphAttr.stAttrCaliLine.iWidth = st.stAttrCaliLine.iWidth;
            stGraphAttr.stAttrCaliLine.color = st.stAttrCaliLine.color;
            stGraphAttr.stAttrLimitLine1 = new structLineAttr();
            stGraphAttr.stAttrLimitLine1.iType = st.stAttrLimitLine1.iType;
            stGraphAttr.stAttrLimitLine1.iWidth = st.stAttrLimitLine1.iWidth;
            stGraphAttr.stAttrLimitLine1.color = st.stAttrLimitLine1.color;
            stGraphAttr.stAttrLimitLine2 = new structLineAttr();
            stGraphAttr.stAttrLimitLine2.iType = st.stAttrLimitLine2.iType;
            stGraphAttr.stAttrLimitLine2.iWidth = st.stAttrLimitLine2.iWidth;
            stGraphAttr.stAttrLimitLine2.color = st.stAttrLimitLine2.color;
            stGraphAttr.stAttrLimitLine3 = new structLineAttr();
            stGraphAttr.stAttrLimitLine3.iType = st.stAttrLimitLine3.iType;
            stGraphAttr.stAttrLimitLine3.iWidth = st.stAttrLimitLine3.iWidth;
            stGraphAttr.stAttrLimitLine3.color = st.stAttrLimitLine3.color;

            SetLineAttrs();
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

        private void SetLineAttrs()
        {
            for (int i = 0; i < Math.Min( alLines.Count, alLinesNames.Count); i++)
            {
                try
                {
                    Steema.TeeChart.Styles.FastLine fastLine = (Steema.TeeChart.Styles.FastLine)alLines[i];
                    string name = (string)alLinesNames[i];
                    if (name == "CURLINE")
                    {
                        fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrCurLine.iType);
                        fastLine.LinePen.Width = stGraphAttr.stAttrCurLine.iWidth;
                        fastLine.Color = stGraphAttr.stAttrCurLine.color;
                    }
                    else if (name == "CALILINE")
                    {
                        fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrCaliLine.iType);
                        fastLine.LinePen.Width = stGraphAttr.stAttrCaliLine.iWidth;
                        fastLine.Color = stGraphAttr.stAttrCaliLine.color;
                        cLimit[0] = fastLine.Color;
                    }
                    else if (name == "LIMIT1")
                    {
                        fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine1.iType);
                        fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine1.iWidth;
                        fastLine.Color = stGraphAttr.stAttrLimitLine1.color;
                        cLimit[0] = fastLine.Color;
                    }
                    else if (name == "LIMIT2")
                    {
                        fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine2.iType);
                        fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine2.iWidth;
                        fastLine.Color = stGraphAttr.stAttrLimitLine2.color;
                        cLimit[1] = fastLine.Color;
                    }
                    else if (name == "LIMIT3")
                    {
                        fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine3.iType);
                        fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine3.iWidth;
                        fastLine.Color = stGraphAttr.stAttrLimitLine3.color;
                        cLimit[2] = fastLine.Color;
                    }
                }
                catch
                {
                }
            }
        }

        public void RefreshChart()
        {
            AdjustYAxis();
            tChart1.Refresh();
        }

        //==============================================================================================================
        //                 Only for Helmholtz
        //=============================================================================================================


        public string GetChartTitles( int iIdx )
        {
            if ((strLimitTitle[iIdx] != null) && (strLimitTitle[iIdx] != ""))
                return strLimitTitle[iIdx] + "," + cLimit[iIdx].ToArgb().ToString();

            return "";
        }

        public SimpleTable GetLineData( int iIdx)
        {
            if (iIdx >= alLines.Count)
                return null;

            Steema.TeeChart.Styles.FastLine fl = (Steema.TeeChart.Styles.FastLine)alLines[iIdx];
            string title = (string)alLinesNames[iIdx];
            SimpleTable stbl = new SimpleTable(2);
            stbl.AddRow(fl.Title
                         + "," + fl.LinePen.Color.ToArgb().ToString()
                         + "," + fl.LinePen.Width.ToString()
                         + "," + fl.LinePen.Style.ToString(), "");

            /*if (title.StartsWith("LIMIT1"))
            {
                for( int i = 0; i < dgvLimits[0].RowCount; i ++ )
                    stbl.AddRow( dgvLimits[0].Rows[i].Cells[0].Value.ToString(), dgvLimits[0].Rows[i].Cells[1].Value.ToString());
            }
            else if (title.StartsWith("LIMIT2"))
            {
                for( int i = 0; i < dgvLimits[0].RowCount; i ++ )
                    stbl.AddRow( dgvLimits[1].Rows[i].Cells[0].Value.ToString(), dgvLimits[1].Rows[i].Cells[1].Value.ToString());
            }
            else*/
            {
                for (int i = 0; i < fl.Count; i++)
                    stbl.AddRow(fl.XValues[i], fl.YValues[i]);
            }
            return stbl;
        }

        public void ClearAll()
        {
            ClearLines();
        }

        public void AddChartTitles(string title, Color c)
        {
            strLimitTitle[iLimitNum] = title;
            cLimit[iLimitNum] = c;
            iLimitNum++;
        }

        Steema.TeeChart.Styles.FastLine currentFastLine;
        public void CreateLine( string lineTitle, Color lineColor, int lineWidth, int lineStyle )
        {
            currentFastLine = new Steema.TeeChart.Styles.FastLine();
            tChart1.Series.Add( currentFastLine );
            currentFastLine.Title = lineTitle;
            currentFastLine.LinePen.Color = lineColor;
            currentFastLine.LinePen.Width = lineWidth;
            currentFastLine.LinePen.Style = System.Drawing.Drawing2D.DashStyle.Solid;
        }

        public void AddPoint(double dX, double dY)
        {
            currentFastLine.Add(dX, dY);
        }

        public void SetAfterDraw()
        {
            tChart1.AfterDraw += tChart1_AfterDraw;
        }

        public void ModifyLine(double dFreq, double dLevel)
        {
            if (Line == null)
                return;

            for (int i = 0; i < Line.Count; i++)
            {
                double dFreq1 = Line.XValues[i];
                if (Utils.FrequencyEqual(dFreq, dFreq1))
                {
                    Line.YValues[i] = dLevel;
                    break;
                }
            }
        }

        public void ModifySuspectivePoint(double dFreq, double dLevel)
        {
            if (SusceptivePoints == null)
                return;

            for (int i = 0; i < SusceptivePoints.Count; i++)
            {
                double dFreq1 = SusceptivePoints[i].X;
                if (Utils.FrequencyEqual(dFreq, dFreq1))
                {
                    SusceptivePoints.YValues[i] = dLevel;
                    break;
                }
            }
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

        //Color[] cLimit = new Color[10];
        //string[] strLimitTitle = new string[10];
        //int iLimitNum = 0;
        public void AddLimitLine(DataGridView dgv, Color lineColor, string linename, bool bInterpolatioin) // Need interpolation
        {
            if ((dgv == null) || (dgv.RowCount < 2))
                return;

            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            if (iLimitNum == 0)
            {
                fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine1.iType);
                if (stGraphAttr.stAttrLimitLine1.iWidth == 0)
                    fastLine.LinePen.Width = 2;
                else
                    fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine1.iWidth;
                fastLine.Color = stGraphAttr.stAttrLimitLine1.color;
                if (fastLine.Color.Name.StartsWith("0"))
                {
                    cLimit[iLimitNum] = lineColor;
                    fastLine.Color = lineColor;
                }
                else
                    cLimit[iLimitNum] = fastLine.Color;
            }
            else
            {
                fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrLimitLine2.iType);
                if (stGraphAttr.stAttrLimitLine2.iWidth == 0)
                    fastLine.LinePen.Width = 2;
                else
                    fastLine.LinePen.Width = stGraphAttr.stAttrLimitLine2.iWidth;
                fastLine.Color = stGraphAttr.stAttrLimitLine2.color;
                if (fastLine.Color.Name.StartsWith("0"))
                {
                    cLimit[iLimitNum] = lineColor;
                    fastLine.Color = lineColor;
                }
                else
                    cLimit[iLimitNum] = fastLine.Color;
            }

            fastLine.Title = linename;
            tChart1.Series.Add(fastLine);
            strLimitTitle[iLimitNum] = linename;
            iLimitNum++;

            if (bInterpolatioin)
            {
                int iPoints = 5001;
                double dStep = (m_dStopFreq - m_dStartFreq) / (iPoints - 1);
                if (dStep > 0)
                {
                    fastLine.Add(m_dStartFreq, Utils.CalculateY(m_dStartFreq, dgv));
                    for (int i = 0; i < dgv.RowCount - 1; i++)
                    {
                        double dFreq1 = Convert.ToDouble(dgv.Rows[i].Cells[0].Value);
                        double dFreq2 = Convert.ToDouble(dgv.Rows[i + 1].Cells[0].Value);
                        dFreq1 = Math.Max(dFreq1, m_dStartFreq);
                        dFreq2 = Math.Min(dFreq2, m_dStopFreq);
                        while (dFreq1 < dFreq2)
                        {
                            if ((dFreq1 >= m_dStartFreq) && (dFreq1 <= m_dStopFreq))
                                fastLine.Add(dFreq1, Utils.CalculateY(dFreq1, dgv));
                            dFreq1 += dStep;
                        }
                        if ((dFreq2 >= m_dStartFreq) && (dFreq2 <= m_dStopFreq))
                            fastLine.Add(dFreq2, Utils.CalculateY(dFreq2, dgv));
                    }

                    for (int i = 0; i < dgv.RowCount - 1; i++)
                    {
                        double dFreq = Convert.ToDouble(dgv.Rows[i].Cells[0].Value);
                        double dLevel = Convert.ToDouble(dgv.Rows[i].Cells[1].Value);
                        fastLine.Add(dFreq, dLevel);
                    }
                }
            }
            else
            {
                for (int i = 0; i < dgv.RowCount; i++)
                {
                    fastLine.Add(Convert.ToDouble(dgv.Rows[i].Cells[0].Value),
                                  Convert.ToDouble(dgv.Rows[i].Cells[1].Value));
                }
            }

            alLines.Add(fastLine);
            string limitname = "LIMIT1";
            if (iLimitNum == 2)
                limitname = "LIMIT2";
            else if (iLimitNum == 3)
                limitname = "LIMIT3";

            alLinesNames.Add(limitname);
            AdjustYAxis();

            tChart1.AfterDraw += tChart1_AfterDraw;
            tChart1.Refresh();
        }

        public void ClearLimitLine()
        {
            try
            {
                for (int i = alLinesNames.Count - 1; i >= 0; i--)
                {
                    string name = (string)alLinesNames[i];
                    if (name.StartsWith("LIMIT"))
                    {
                        Steema.TeeChart.Styles.FastLine line = (Steema.TeeChart.Styles.FastLine)alLines[i];
                        line.Clear();
                        line.Dispose();
                        alLinesNames.RemoveAt(i);
                        alLines.RemoveAt(i);
                    }
                }
                iLimitNum = 0;
            }
            catch
            {
            }
        }

        //public void AddLimitLine(SimpleTable stbl, Color lineColor, string linename) // no interpolation
        //{
        //    if (stbl.RowCount < 2)
        //        return;

        //    Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
        //    fastLine.LinePen.Style = GetPenStyle(stGraphAttr.stAttrCaliLine.iType);
        //    fastLine.LinePen.Width = stGraphAttr.stAttrCaliLine.iWidth;
        //    fastLine.Color = stGraphAttr.stAttrCaliLine.color;
        //    fastLine.Title = linename;
        //    tChart1.Series.Add(fastLine);
        //    cLimit[iLimitNum] = fastLine.Color;
        //    strLimitTitle[iLimitNum] = linename;
        //    iLimitNum++;

        //    for (int i = 0; i < stbl.RowCount; i++)
        //    {
        //        double dFreq = Convert.ToDouble(stbl.GetValue(i, 0));
        //        double dLevel = Convert.ToDouble(stbl.GetValue(i, 1));
        //        fastLine.Add(dFreq, dLevel);
        //    }
        //    alLines.Add(fastLine);
        //    alLinesNames.Add("CALILINE");
        //    AdjustYAxis();

        //    tChart1.AfterDraw += tChart1_AfterDraw;
        //    tChart1.Refresh();
        //}

        public void AddLimitLine(SimpleTable stbl, Color lineColor,
                                                   System.Drawing.Drawing2D.DashStyle dashStyle,
                                                   int iWidth,
                                                   string linename) // no interpolation
        {
            if (stbl.RowCount < 2)
                return;

            Steema.TeeChart.Styles.FastLine fastLine = new Steema.TeeChart.Styles.FastLine();
            fastLine.LinePen.Style = dashStyle;
            fastLine.LinePen.Width = iWidth;
            fastLine.Color = lineColor;
            fastLine.Title = linename;
            tChart1.Series.Add(fastLine);
            cLimit[iLimitNum] = fastLine.Color;
            strLimitTitle[iLimitNum] = linename;
            iLimitNum++;

            for (int i = 0; i < stbl.RowCount; i++)
            {
                double dFreq = Convert.ToDouble(stbl.GetValue(i, 0));
                double dLevel = Convert.ToDouble(stbl.GetValue(i, 1));
                fastLine.Add(dFreq, dLevel);
            }
            alLines.Add(fastLine);
            alLinesNames.Add("CALILINE");
            AdjustYAxis();

            tChart1.AfterDraw += tChart1_AfterDraw;
            tChart1.Refresh();
        }

        public void AddNewPoint(double dX, double dY, string name, Color color)
        {
            if (Line == null)
            {
                Line = new Steema.TeeChart.Styles.FastLine();
                Line.Color = color;
                Line.LinePen.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                Line.LinePen.Width = 1;
                Line.Title = name;
                tChart1.Series.Add(Line);
                alLines.Add(Line);
                alLinesNames.Add("CURLINE");
            }

            Line.Add(dX, dY);
            CalculateYGrids(tChart1, tChart1.Axes.Left.Minimum, tChart1.Axes.Left.Maximum, tChart1.Axes.Left.Logarithmic);
            AdjustYAxis();

            tChart1.Refresh();
        }
    }
}
