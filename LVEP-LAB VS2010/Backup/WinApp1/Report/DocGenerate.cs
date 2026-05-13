using System;
using System.Collections.Generic;
using System.Text;

using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;

using Spire.License;
using Spire.Pdf;

using Spire.Doc.Interface;

using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Drawing;

namespace LFILAB
{
    public class DocGenerate
    {
        Document doc;
        Section sec;
        string m_strFileName = "";
        string m_strLocation, m_strStartTime, m_strEndTime, m_strTmpr, m_strHumidity;
        string m_strStandardName, m_strProductName, m_strOperationMode;
        string[] m_strTestResultTitles;

        public DocGenerate( string fileName,
                            string standard,
                            string productname,
                            string location, string startTime, string endTime, string tmpr, string humidity,
                            string titles)
        {
            doc = new Document();
            sec = doc.AddSection();
            sec.PageSetup.Margins.Top = 70;
            sec.PageSetup.Margins.Left = 40f;
            sec.PageSetup.Margins.Bottom = 60f;
            sec.PageSetup.Margins.Right = 40f;

            m_strFileName = fileName;
            m_strStandardName = standard;
            m_strProductName = productname;
            m_strLocation = location;
            m_strStartTime = startTime;
            m_strEndTime = endTime;
            m_strTmpr = tmpr;
            m_strHumidity = humidity;

            m_strTestResultTitles = titles.Split( '|' );
        }

        public void SetOperationMode( string mode )
        {
            m_strOperationMode = mode;
        }

        public void Save()
        {
            doc.SaveToFile(m_strFileName, Spire.Doc.FileFormat.Docx);
        }

        public void AddString(string text)
        {
            Paragraph pa1 = sec.AddParagraph();
            TextRange txtR1 = pa1.AppendText(text);
            txtR1.CharacterFormat.FontSize = 10;
            txtR1.CharacterFormat.FontName = "Arial";
            pa1.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
        }

        public void AddTestResult( ArrayList alSampleIDs, ArrayList al )
        {
            int totalColumns = 4 + m_strTestResultTitles.Length;
            int totalLines = 5 + 2 + alSampleIDs.Count;

            int intfColIdx = 0;
            int deviationColIdx = m_strTestResultTitles.Length + 1;
            int actualStatusIdx = deviationColIdx + 1;
            int requiredStatusIdx = actualStatusIdx + 1;

            for (int i = 0; i < al.Count; i++)
            {
                structTestResult st = (structTestResult)al[i];
                string[] interfaces = st.strTestInterface.Split('|');
                totalLines += interfaces.Length;
            }

            Table table1 = sec.AddTable(true);
            table1.ResetCells(totalLines, totalColumns);
            table1.TableFormat.HorizontalAlignment = RowAlignment.Center; 
            float[] cellsWidth = new float[requiredStatusIdx + 1];
            float tableWidth = 0;
            for( int i = 0; i < totalColumns; i ++ )
            {
                tableWidth += table1.Rows[0].Cells[i].Width;
            }
            float half = tableWidth / 2;
            if( m_strTestResultTitles.Length == 1 )
            {
                cellsWidth[0] = half * 0.5F;
                cellsWidth[1] = half * 0.5F;
                cellsWidth[2] = half * 0.5F;
                cellsWidth[3] = half * 0.25F;
                cellsWidth[4] = half * 0.25F;
            }
            else if( m_strTestResultTitles.Length == 2 )
            {
                cellsWidth[0] = half * 0.333F;
                cellsWidth[1] = half * 0.333F;
                cellsWidth[2] = half * 0.333F;
                cellsWidth[3] = half * 0.5F;
                cellsWidth[4] = half * 0.25F;
                cellsWidth[5] = half * 0.25F;
            }
            else
            {
            }

            for (int i = 0; i < table1.Rows.Count; i++)
            {
                table1.Rows[i].HeightType = Spire.Doc.Documents.TableRowHeightType.Exactly;
                table1.Rows[i].Height = 16;
                for( int j = 0; j < table1.Rows[0].Cells.Count; j ++ )
                {
                    table1.Rows[i].Cells[j].SetCellWidth(cellsWidth[j], CellWidthType.Point);
                    SetTableContent(table1, i, j, "");
                }
            }

            SetTableContent(table1, 0, 0, m_strStandardName + " Test Data");
            table1.ApplyHorizontalMerge(0, 0, cellsWidth.Length - 1);
            Align(table1, 0, Spire.Doc.Documents.HorizontalAlignment.Center);
            Shading(table1, 0);

            SetTableContent(table1, 1, 0, "Product Name: " + m_strProductName);
            table1.ApplyHorizontalMerge(1, 0, cellsWidth.Length - 1);
            Align(table1, 1, Spire.Doc.Documents.HorizontalAlignment.Left);

            SetTableContent( table1, 2, 0, "Mode of Operation: " + m_strOperationMode );
            table1.ApplyHorizontalMerge( 2, 0, deviationColIdx - 1 );
            SetTableContent( table1, 2, deviationColIdx, "Testing Location: " + m_strLocation );
            table1.ApplyHorizontalMerge(2, deviationColIdx, cellsWidth.Length -1 );
            Align(table1, 2, Spire.Doc.Documents.HorizontalAlignment.Left);

            SetTableContent( table1, 3, 0, "Temperature: " + m_strTmpr );
            table1.ApplyHorizontalMerge( 3, 0, deviationColIdx - 1 );
            SetTableContent( table1, 3, deviationColIdx, "Testing Start Date:" + m_strStartTime );
            table1.ApplyHorizontalMerge(3, deviationColIdx, cellsWidth.Length -1 );
            Align(table1, 3, Spire.Doc.Documents.HorizontalAlignment.Left);

            SetTableContent( table1, 4, 0, "Humidity: " + m_strHumidity );
            table1.ApplyHorizontalMerge( 4, 0, deviationColIdx - 1);
            SetTableContent( table1, 4, deviationColIdx, "Testing End Date:" + m_strEndTime );
            table1.ApplyHorizontalMerge(4, deviationColIdx, cellsWidth.Length -1 );
            Align(table1, 4, Spire.Doc.Documents.HorizontalAlignment.Left);

            SetTableContent( table1, 5, 0, "Sample ID:" + (string)alSampleIDs[0] );
            table1.ApplyHorizontalMerge(5, 0, cellsWidth.Length - 1);
            Align(table1, 5, Spire.Doc.Documents.HorizontalAlignment.Left);
            Shading(table1, 5);

            SetTableContent(table1, 6, 0, "Test Interface");
            table1.ApplyVerticalMerge(0, 6, 7);
            for( int i = 1; i <= m_strTestResultTitles.Length; i ++ )
            {
                SetTableContent(table1, 6, i, m_strTestResultTitles[i-1]);
                table1.ApplyVerticalMerge(i, 6, 7);
            }
            SetTableContent(table1, 6, deviationColIdx, "Test Result Description");
            SetTableContent(table1, 7, deviationColIdx, "Observed Effects");
            SetTableContent(table1, 7, actualStatusIdx, "Actual Status");
            SetTableContent(table1, 7, requiredStatusIdx, "Required Status");
            SetRowHeight(table1, 7, 30F);
            Shading(table1, 6);
            Shading(table1, 7);
            table1.ApplyHorizontalMerge(6, deviationColIdx, cellsWidth.Length - 1);

            int iRowIdx = 8;
            string lastSampleID = (string)alSampleIDs[0];
            for (int i = 0; i < al.Count; i++)
            {            
                structTestResult st = (structTestResult)al[i];
                string[] interfaces = st.strTestInterface.Split( '|' );
                string[] strs_1 = st.strWaverForm.Split( '|' );
                string[] waveforms = new string[m_strTestResultTitles.Length];
                for( int j = 0; j < waveforms.Length; j ++ )
                {
                    waveforms[j] = "/";
                }
                for( int j = 0; j < strs_1.Length; j ++ )
                {
                    waveforms[j] = strs_1[j];
                }

                string sampleID = st.strSampleID;
                if (sampleID != lastSampleID)
                {
                    lastSampleID = sampleID;
                    SetTableContent(table1, iRowIdx, 0, "Sample ID:" + (string)alSampleIDs[0]);
                    table1.ApplyHorizontalMerge(iRowIdx, 0, cellsWidth.Length - 1);
                    Align(table1, iRowIdx, Spire.Doc.Documents.HorizontalAlignment.Left);
                    Shading(table1, iRowIdx);
                    iRowIdx++;
                }

                for (int j = 0; j < interfaces.Length; j++)
                {
                    SetTableContent(table1, iRowIdx, 0, interfaces[j]);
                    for (int m = 1; m <= waveforms.Length; m++)
                    {
                        SetTableContent(table1, iRowIdx, m, waveforms[m-1]);
                    }
                    if (st.alDeviation.Count > 0)
                    {
                        structDeviation st_1 = (structDeviation)st.alDeviation[0];
                        SetTableContent(table1, iRowIdx, deviationColIdx, st_1.name);
                        SetTableContent(table1, iRowIdx, actualStatusIdx, st_1.actualstatus);
                        SetTableContent(table1, iRowIdx, requiredStatusIdx, st.strRequiredStatus);
                    }
                    else
                    {
                        SetTableContent(table1, iRowIdx, deviationColIdx, "No Deviation");
                        SetTableContent(table1, iRowIdx, actualStatusIdx, st.strRequiredStatus);
                        SetTableContent(table1, iRowIdx, requiredStatusIdx, st.strRequiredStatus);
                    }
                    iRowIdx++;
                }
            }

            iRowIdx = 8;
            if (m_strTestResultTitles.Length > 1)
            {
                for (int col = 1; col < m_strTestResultTitles.Length; col++)
                {
                    MergeColumn(table1, iRowIdx, col);
                }
            }

            int startIdx = iRowIdx;
            int endIdx = iRowIdx;
            string lastStr = GetTableContent( table1, iRowIdx, deviationColIdx-1);
            while (startIdx < table1.Rows.Count)
            {
                for (int i = startIdx + 1; i < table1.Rows.Count; i ++ )
                {
                    string str = GetTableContent(table1, i, deviationColIdx - 1);
                    if (str == lastStr)
                    {
                        endIdx++;
                    }
                    else
                    {
                        lastStr = str;
                        break;
                    }
                }
                for (int col = deviationColIdx - 1; col < table1.Rows[0].Cells.Count; col ++)
                {
                    table1.ApplyVerticalMerge(col, startIdx, endIdx);
                }
                startIdx = endIdx + 1;
                endIdx = startIdx;
            }

            /*=================================== Deviation List ==================================*/
            AddString("");
            AddString("");
            AddString("Deviation List");
            totalColumns = 2;
            totalLines = 0;
            for (int i = 0; i < al.Count; i++)
            {
                structTestResult st = (structTestResult)al[i];
                if (st.alDeviation.Count > 0)
                    totalLines++;
            }

            Table table2 = sec.AddTable(true);
            table2.ResetCells(totalLines, totalColumns);
            table2.TableFormat.HorizontalAlignment = RowAlignment.Center;
            tableWidth = 0;
            for (int i = 0; i < totalColumns; i++)
            {
                tableWidth += table2.Rows[0].Cells[i].Width;
            }
            for (int i = 0; i < table2.Rows.Count; i++)
            {
                table2.Rows[i].Cells[0].SetCellWidth(80, CellWidthType.Point);
                table2.Rows[i].Cells[1].SetCellWidth(tableWidth - 80, CellWidthType.Point);
            }

            iRowIdx = 0;
            SimpleTable stbl_1 = new SimpleTable(3);
            for (int i = 0; i < al.Count; i++)
            {
                structTestResult st = (structTestResult)al[i];
                if (st.alDeviation.Count > 0)
                {
                    structDeviation st_1 = (structDeviation)st.alDeviation[0];
                    bool bFound = false;
                    for (int j = 0; j < stbl_1.RowCount; j++)
                    {
                        if (stbl_1.GetValue(j, 0).ToString() == st_1.name)
                        {
                            bFound = true;
                            break;
                        }
                    }
                    if (!bFound)
                    {
                        stbl_1.AddRow(st_1.name, st_1.desc, st_1.picpath);
                    }
                }
            }
            for (int i = 0; i < stbl_1.RowCount; i++)
            {
                string name = stbl_1.GetValue( i, 0).ToString();
                string desc = stbl_1.GetValue( i, 1).ToString();
                string picpath = stbl_1.GetValue(i, 2).ToString();

                SetTableContent(table2, i, 0, name);
                SetTableContent(table2, i, 1, desc);
                Align( table2, i, Spire.Doc.Documents.HorizontalAlignment.Left );
                table2.Rows[iRowIdx].HeightType = TableRowHeightType.Auto;
                if (File.Exists(picpath))
                {
                    Image img = Image.FromFile(picpath);
                    Paragraph para = table2[i, 1].AddParagraph();
                    para.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
                    DocPicture picture = para.AppendPicture(img);
                    picture.HorizontalAlignment = ShapeHorizontalAlignment.Left;
                    picture.Height = 180;
                    picture.Width = 240;
                }
                else
                {
                }
            }
        }
        private void SetRowHeight(Table tbl, int row, float height)
        {
            tbl.Rows[row].Height = height;
        }

        private void MergeColumn(Table tbl, int startRowIdx, int col)
        {
            string lastStr = GetTableContent(tbl, startRowIdx, col);
            int startIdx = startRowIdx;
            int endIdx = startRowIdx;
            while (startIdx < tbl.Rows.Count)
            {
                for (int i = startIdx + 1; i < tbl.Rows.Count; i++)
                {
                    string str = GetTableContent(tbl, i, col);
                    if (str == lastStr)
                    {
                        endIdx++;
                    }
                    else
                    {
                        lastStr = str;
                        break;
                    }
                }

                tbl.ApplyVerticalMerge(col, startIdx, endIdx);
                startIdx = endIdx + 1;
                endIdx = startIdx;
            }
        }

        private void Shading(Table tbl, int row)
        {
            for (int i = 0; i < tbl.Rows[0].Cells.Count; i++)
            {
                Paragraph para = tbl[row, i].AddParagraph();
                tbl[row, i].CellFormat.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private void Align(Table tbl, int row, Spire.Doc.Documents.HorizontalAlignment align)
        {
            for (int i = 0; i < tbl.Rows[0].Cells.Count; i++)
            {
                tbl.Rows[row].Cells[i].Paragraphs[0].Format.HorizontalAlignment = align;
            }
        }

        private void SetTableContent(Table tbl, int row, int col, string text)
        {
            if (tbl[row, col].Paragraphs != null && tbl[row, col].Paragraphs.Count > 0)
                tbl[row, col].Paragraphs.Clear();

            tbl[row, col].CellFormat.VerticalAlignment = VerticalAlignment.Middle;
            Paragraph para = tbl[row, col].AddParagraph();
            para.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Center;

            TextRange tr = para.AppendText(text);
            tr.CharacterFormat.FontSize = 10;
            tr.CharacterFormat.FontName = "Arial";
        }

        private string GetTableContent(Table tbl, int row, int col)
        {
            Paragraph para = tbl[row, col].Paragraphs[0];
            DocumentObject docObject = para.ChildObjects[0];
            if (docObject.DocumentObjectType == DocumentObjectType.TextRange)
            {
                TextRange tx = docObject as TextRange;
                return tx.Text;
            }
            return "";
        }


        public void AddEquipment(DataGridView dgv)
        {
            int totalCols = dgv.ColumnCount;
            int totalRows = dgv.RowCount + 1;

            Table tbl_Equip = sec.AddTable( true );
            tbl_Equip.ResetCells( totalRows, totalCols );
            float tableWidth = 0;
            for (int i = 0; i < totalCols; i++)
            {
                tableWidth += tbl_Equip.Rows[0].Cells[i].Width;
            }
            for (int i = 0; i < tbl_Equip.Rows.Count; i++)
            {
                tbl_Equip.Rows[i].Cells[0].SetCellWidth(18, CellWidthType.Percentage);
                tbl_Equip.Rows[i].Cells[1].SetCellWidth(12, CellWidthType.Percentage);
                tbl_Equip.Rows[i].Cells[2].SetCellWidth(20, CellWidthType.Percentage);
                tbl_Equip.Rows[i].Cells[3].SetCellWidth(18, CellWidthType.Percentage);
                tbl_Equip.Rows[i].Cells[4].SetCellWidth(20, CellWidthType.Percentage);
                tbl_Equip.Rows[i].Cells[5].SetCellWidth(12, CellWidthType.Percentage);
            }

            SetTableContent( tbl_Equip, 0, 0, "Equipment name" );
            SetTableContent( tbl_Equip, 0, 1, "Model" );
            SetTableContent( tbl_Equip, 0, 2, "Description" );
            SetTableContent( tbl_Equip, 0, 3, "Manufacturer" );
            SetTableContent( tbl_Equip, 0, 4, "Asset code" );
            SetTableContent( tbl_Equip, 0, 5, "Cal. status" );

            tbl_Equip.Rows[0].HeightType = TableRowHeightType.Exactly;
            tbl_Equip.Rows[0].Height = 20;
            for (int i = 1; i < tbl_Equip.Rows.Count; i++)
            {
                tbl_Equip.Rows[i].HeightType = TableRowHeightType.AtLeast;
                tbl_Equip.Rows[0].Height = 16;
            }

            for( int i = 0; i < dgv.RowCount; i ++ )
            {
                for( int j = 0; j < totalCols; j ++ )
                {
                    SetTableContent( tbl_Equip, i + 1, j, dgv.Rows[i].Cells[j].Value.ToString());
                }
            }
        }

        public void AddCaliData(SimpleTable stbl)
        {
            int totalCols = 2;
            int totalRows = 0;
            if (stbl.RowCount % 2 == 0)
                totalRows = stbl.RowCount;
            else
                totalRows = stbl.RowCount + 1;

            Table table_Cali = sec.AddTable(true);
            table_Cali.ResetCells(totalRows, totalCols);
            table_Cali.TableFormat.HorizontalAlignment = RowAlignment.Center;
            float tableWidth = 0;
            for (int i = 0; i < totalCols; i++)
            {
                tableWidth += table_Cali.Rows[0].Cells[i].Width;
            }
            for (int i = 0; i < table_Cali.Rows.Count; i++)
            {
                table_Cali.Rows[i].Cells[0].SetCellWidth(tableWidth / 2, CellWidthType.Point);
                table_Cali.Rows[i].Cells[1].SetCellWidth(tableWidth / 2, CellWidthType.Point);
                table_Cali.Rows[i].HeightType = TableRowHeightType.Auto;
            }

            int iRowIdx = 0, iColIdx = 0;
            for (int i = 0; i < stbl.RowCount; i++)
            {
                string name = Convert.ToString(stbl.GetValue( i, 0));
                SetTableContent( table_Cali, iRowIdx + 1, iColIdx, name );
                try
                {
                    string picpath = stbl.GetValue(i, 1).ToString();
                    Image img = Image.FromFile(picpath);
                    Paragraph para = table_Cali[iRowIdx, iColIdx].AddParagraph();
                    para.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Center;
                    DocPicture picture = para.AppendPicture(img);
                    picture.HorizontalAlignment = ShapeHorizontalAlignment.Center;
                    picture.Width = tableWidth * 0.5F; ;
                    picture.Height = tableWidth * 0.5F * 0.75F;
                }
                catch( Exception ex )
                {
                    MessageBox.Show(ex.Message);
                }

                if (iColIdx == 0)
                {
                    iColIdx = 1;
                }
                else if (iColIdx == 1)
                {
                    iRowIdx += 2;
                    iColIdx = 0;
                }
            }
        }
    }
}
