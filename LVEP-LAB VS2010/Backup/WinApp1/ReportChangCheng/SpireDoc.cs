using System;
using System.Collections.Generic;
using System.Text;

using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.License;
using Spire.Pdf;
using Spire.Doc.Interface;

using System.Drawing.Drawing2D;
using System.Drawing;

using System.Windows.Forms;
using System.Collections;


namespace LFILAB
{
    public static class SpireDoc
    {
        public static void AddTitle( Section sec, string text, float fontSize )
        {
            Paragraph pa1 = sec.AddParagraph();
            TextRange txtR1 = pa1.AppendText(text);
            txtR1.CharacterFormat.FontSize = fontSize;
            txtR1.CharacterFormat.FontName = "Arial";
            pa1.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
            pa1.ApplyStyle(BuiltinStyle.Heading2);
        }

        public static void AddString(Section sec, string text)
        {
            Paragraph pa1 = sec.AddParagraph();
            TextRange txtR1 = pa1.AppendText(text);
            txtR1.CharacterFormat.FontSize = 10;
            txtR1.CharacterFormat.FontName = "Arial";
            pa1.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
        }

        public static void AddString(Section sec, string text, float fontSize)
        {
            Paragraph pa1 = sec.AddParagraph();
            TextRange txtR1 = pa1.AppendText(text);
            txtR1.CharacterFormat.FontSize = fontSize;
            txtR1.CharacterFormat.FontName = "Arial";
            pa1.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
        }

        public static void AddString(Section sec, string text, float fontSize, string fontName)
        {
            Paragraph pa1 = sec.AddParagraph();
            TextRange txtR1 = pa1.AppendText(text);
            txtR1.CharacterFormat.FontSize = fontSize;
            txtR1.CharacterFormat.FontName = fontName;
            pa1.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
        }

        public static void SetTableHightToAuto( Table tbl )
        {
            for (int i = 0; i < tbl.Rows.Count; i++)
            {
                tbl.Rows[i].HeightType = TableRowHeightType.Auto;
            }
        }
        public static void SetTableCellWidth(Table tbl, int col, float width, CellWidthType type)
        {
            for (int i = 0; i < tbl.Rows.Count; i++)
            {
                tbl.Rows[i].Cells[col].SetCellWidth(width, type);
            }
        }
        public static void SetCellContent(Table tbl, int row, int col, string text, float fontSize, string fontName, 
                                          Spire.Doc.Documents.HorizontalAlignment align)
        {
            tbl[row, col].CellFormat.VerticalAlignment = VerticalAlignment.Middle;
            Paragraph para = tbl[row, col].AddParagraph();
            para.Format.HorizontalAlignment = align;
            para.Format.AfterAutoSpacing = false;
            para.Format.AfterSpacing = 2;
            para.Format.BeforeAutoSpacing = false;
            para.Format.BeforeSpacing = 2;

            TextRange tr = para.AppendText(text);
            tr.CharacterFormat.FontSize = fontSize;
            tr.CharacterFormat.FontName = fontName;
        }

        public static void SetCellContent(Table tbl, int row, int col, Image img, float width )
        {
            Paragraph para = tbl[row, col].AddParagraph();
            para.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Center;

            DocPicture picture = para.AppendPicture(img);
            picture.HorizontalAlignment = ShapeHorizontalAlignment.Center;
            picture.Width = width;
            picture.Height = width * 0.75F;
        }

        public static void SetCellContent_Left(Table tbl, int row, int col, Image img, float width)
        {
            Paragraph para = tbl[row, col].AddParagraph();
            para.Format.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;

            DocPicture picture = para.AppendPicture(img);
            picture.HorizontalAlignment = ShapeHorizontalAlignment.Center;
            picture.Width = width;
            picture.Height = width * 0.75F;
        }

        public static float GetTableWidth(Table tbl)
        {
            float width = 0;
            for (int i = 0; i < tbl.Rows[0].Cells.Count; i++)
            {
                width += tbl.Rows[0].Cells[i].Width;
            }
            return width;
        }

        public static void FillCells(Table tbl)
        {
            for (int i = 0; i < tbl.Rows.Count; i++)
            {
                for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                {
                    if (tbl.Rows[i].Cells[j].Paragraphs.Count == 0)
                    {
                        Paragraph para = tbl[i, j].AddParagraph();
                        TextRange tr = para.AppendText("");
                    }
                }
            }
        }

        private static string GetCellContent(Table tbl, int row, int col)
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

        public static void MergeColumn(Table tbl, int startRowIdx, int col)
        {
            string lastStr = GetCellContent(tbl, startRowIdx, col);
            int startIdx = startRowIdx;
            int endIdx = startRowIdx;
            while (startIdx < tbl.Rows.Count)
            {
                for (int i = startIdx + 1; i < tbl.Rows.Count; i++)
                {
                    string str = GetCellContent(tbl, i, col);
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

        public static void SetShadow( Table tbl, int rowIdx )
        {
            for( int i = 0; i < tbl.Rows[0].Cells.Count; i ++ )
            {
                tbl.Rows[rowIdx].Cells[i].CellFormat.BackColor = System.Drawing.Color.LightGray;
            }
        }

        public static bool AddTestResult(Section sec, DataGridView dgv1, float fontSize, string fontName)
        {
            SimpleTable stbl = new SimpleTable(dgv1);
            for (int i = 0; i < stbl.ColumnCount; i++)
            {
                stbl.SetTag(i, dgv1.Columns[i].HeaderText);
            }
            for (int i = 0; i < dgv1.RowCount; i++)
            {
                for (int j = 0; j < dgv1.ColumnCount; j++)
                {
                    stbl.SetValue( i, j, dgv1.Rows[i].Cells[j].Value.ToString());
                }
            }

            Table tbl = sec.AddTable(true);
            if (stbl.ColumnCount == 10)
            {
                tbl.ResetCells(3 + stbl.RowCount, stbl.ColumnCount);
                float[] cellWidth = new float[] {16, 20, 8, 8, 8, 8, 8, 8, 8, 8};
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                    {
                        tbl.Rows[i].Cells[j].CellWidthType = CellWidthType.Percentage;
                        tbl.Rows[i].Cells[j].Width = cellWidth[j];
                    }
                }

                tbl.AutoFit(AutoFitBehaviorType.FixedColumnWidths);

                SetCellContent(tbl, 0, 0, "试验项目", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                SetCellContent(tbl, 0, 1, "试验参数", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 0, 2, "试验结果描述", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 0, 4, "监控参数状态Class", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);

                SetCellContent(tbl, 1, 2, "试验中", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 3, "试验后功能性能检测", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 4, "性能要求", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 7, "实际结果", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);

                SetCellContent(tbl, 2, 4, "a", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 5, "b", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 6, "c", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 7, "a", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 8, "b", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 9, "c", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);

                for (int i = 0; i < 3; i++)
                {
                    SetShadow( tbl, i );
                }
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                    {
                        if (tbl.Rows[i].Cells[j].Paragraphs.Count == 0)
                        {
                            SetCellContent(tbl, i, j, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                        }
                    }
                }

                tbl.ApplyVerticalMerge(0, 0, 2);
                tbl.ApplyVerticalMerge(1, 0, 2);

                tbl.ApplyHorizontalMerge(0, 2, 3);
                tbl.ApplyHorizontalMerge(0, 4, 9);

                tbl.ApplyVerticalMerge(2, 1, 2);
                tbl.ApplyVerticalMerge(3, 1, 2);

                tbl.ApplyHorizontalMerge(1, 4, 6);
                tbl.ApplyHorizontalMerge(1, 7, 9);
            }
            else if( stbl.ColumnCount == 11 )
            {
                tbl.ResetCells(3 + stbl.RowCount, stbl.ColumnCount);

                float[] cellWidth = new float[] { 18, 10, 10, 12, 14, 6, 6, 6, 6, 6, 6 };
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                    {
                        tbl.Rows[i].Cells[j].SetCellWidth( cellWidth[j], CellWidthType.Percentage);
                    }
                }

                tbl.AutoFit(AutoFitBehaviorType.FixedColumnWidths);

                SetCellContent(tbl, 0, 0, "试验项目", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                SetCellContent(tbl, 0, 1, "试验参数", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 0, 2, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 0, 3, "试验结果描述", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 0, 4, "试验结果描述", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 0, 5, "监控参数状态Class", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                for (int i = 6; i < stbl.ColumnCount; i++)
                {
                    SetCellContent(tbl, 0, i, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                }
                SetCellContent(tbl, 1, 1, stbl.GetTag(1).ToString(), fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 2, stbl.GetTag(2).ToString(), fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 3, "试验中", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 4, "试验后功能性能检测", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 5, "性能要求", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 6, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 1, 7, "实际结果", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                for( int i = 8; i < stbl.ColumnCount; i ++ )
                {
                    SetCellContent(tbl, 0, i, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                }

                for( int i = 0; i < 5; i ++ )
                {
                    SetCellContent(tbl, 0, i, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                }
                SetCellContent(tbl, 2, 5, "a", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 6, "b", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 7, "c", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 8, "a", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 9, "b", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent(tbl, 2, 10, "c", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);

                for (int i = 0; i < 3; i++)
                {
                    SetShadow(tbl, i);
                }
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                    {
                        if (tbl.Rows[i].Cells[j].Paragraphs.Count == 0)
                        {
                            SetCellContent(tbl, i, j, "", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                        }
                    }
                }

                tbl.ApplyVerticalMerge(0, 0, 2);

                tbl.ApplyHorizontalMerge(0, 1, 2);
                tbl.ApplyHorizontalMerge(0, 3, 4);
                tbl.ApplyHorizontalMerge(0, 5, 10);

                tbl.ApplyVerticalMerge(1, 1, 2);
                tbl.ApplyVerticalMerge(2, 1, 2);
                tbl.ApplyVerticalMerge(3, 1, 2);
                tbl.ApplyVerticalMerge(4, 1, 2);

                tbl.ApplyHorizontalMerge(1, 5, 7);
                tbl.ApplyHorizontalMerge(1, 8, 10);
            }

            for (int i = 0; i < 3; i++)
            {
                SetShadow(tbl, i);
            }

            for (int i = 0; i < stbl.RowCount; i++)
            {
                string text = stbl.GetValue(i, 0).ToString();
                for (int j = 0; j < stbl.ColumnCount; j++)
                {
                    Spire.Doc.Documents.HorizontalAlignment align = Spire.Doc.Documents.HorizontalAlignment.Center;
                    if (j == 0 || text.StartsWith("样件编号"))
                    {
                        align = Spire.Doc.Documents.HorizontalAlignment.Left;
                    }
                    SetCellContent(tbl, i + 3, j, stbl.GetValue(i,j).ToString(), fontSize, fontName, align);
                }
                if (text.StartsWith("样件编号"))
                {
                    tbl.ApplyHorizontalMerge(i + 3, 1, 9);
                    SetShadow(tbl, i + 3);
                }
            }

            bool bPass = true;
            FillCellWithWorkStatus( tbl, ref bPass );
            MergeColumn(tbl, 3, 0);
            return bPass;
        }

        private static void FillCellWithWorkStatus(Table tbl, ref bool bPass)
        {
            int col_1 = tbl.Rows[0].Cells.Count - 7;
            int col_2 = tbl.Rows[0].Cells.Count - 8;
            int col_3 = tbl.Rows[0].Cells.Count - 6;
            bPass = true;

            for (int i = 3; i < tbl.Rows.Count; i++)
            {
                string header = GetCellContent(tbl, i, 0);
                if( header.StartsWith( "样件"))
                    continue;

                if (GetCellContent(tbl, i, col_1) == "")
                    ReplaceCellContent(tbl, i, col_1, "正常工作");
                else
                {
                    if (!GetCellContent(tbl, i, col_1).StartsWith("正常"))
                        bPass = false;
                }

                if (GetCellContent(tbl, i, col_2) == "")
                    ReplaceCellContent(tbl, i, col_2, "正常工作");
                else
                {
                    if (!GetCellContent(tbl, i, col_2).StartsWith("正常"))
                        bPass = false;
                }
            }
        }

        private static void ReplaceCellContent(Table tbl, int row, int col, string status)
        {
            tbl.Rows[row].Cells[col].Paragraphs.Clear();
            SetCellContent(tbl, row, col, status, 10, "宋体", Spire.Doc.Documents.HorizontalAlignment.Center);
        }

        public static void AddPerformance(Section sec, DataGridView dgv, float fontSize, string fontName)
        {
            Table tbl = sec.AddTable(true);
            tbl.ResetCells(2 + dgv.RowCount, 8 );

            float[] cellWidth = new float[] { 8, 8, 16, 8, 8, 16, 20, 16 };
            for (int i = 0; i < tbl.Rows.Count; i++)
            {
                for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                {
                    tbl.Rows[i].Cells[j].CellWidthType = CellWidthType.Percentage;
                    tbl.Rows[i].Cells[j].Width = cellWidth[j];
                }
            }

            SetCellContent(tbl, 0, 0, "现象序号", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 0, 1, "参数", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 0, 5, "现象描述", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 0, 7, "证明文件", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);

            SetCellContent(tbl, 1, 1, "参数号", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 1, 2, "参数名称", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 1, 3, "要求", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 1, 4, "实际", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 1, 5, "试验中", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            SetCellContent(tbl, 1, 6, "试验干扰移除后", fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);

            SetShadow(tbl, 0);
            SetShadow(tbl, 1);

            for (int i = 0; i < dgv.RowCount; i++)
            {
                for (int j = 0; j < dgv.ColumnCount; j++)
                {
                    SetCellContent( tbl, i+2, j, dgv.Rows[i].Cells[j].Value.ToString(), fontSize, fontName,
                                    Spire.Doc.Documents.HorizontalAlignment.Center);
                }
            }	

            FillCells(tbl);
            tbl.ApplyVerticalMerge(0, 0, 1);
            tbl.ApplyHorizontalMerge(0, 1, 4);
            tbl.ApplyHorizontalMerge(0, 5, 6);
            tbl.ApplyVerticalMerge(7, 0, 1);
      }

        public static void AddPictures(Section sec, DataGridView dgv, float fontSize, string fontName)
        {
            if (dgv.RowCount > 0)
            {
                int totalRows = GetTotalRows(dgv.RowCount);
                Table tbl = sec.AddTable(true);
                tbl.ResetCells(totalRows, 2);
                float width = GetTableWidth(tbl);

                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    for (int j = 0; j < tbl.Rows[0].Cells.Count; j++)
                    {
                        tbl.Rows[i].Cells[j].CellWidthType = CellWidthType.Percentage;
                        tbl.Rows[i].Cells[j].Width = 50;
                    }
                }

                SetTableHightToAuto(tbl);
                for (int i = 0; i < dgv.RowCount; i++)
                {
                    string desc = dgv.Rows[i].Cells[0].Value.ToString();
                    string path = dgv.Rows[i].Cells[1].Value.ToString();
                    Image img = Image.FromFile(path);

                    SetCellContent(tbl, i / 2,  i % 2,   img, width / 2);
                    SetCellContent(tbl, i / 2 + 1, i % 2, desc, fontSize, fontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                }
            }                
        }

        private static int GetTotalRows(int iRowCount)
        {
            if (iRowCount % 2 == 1)
            {
                iRowCount++;
            }
            return iRowCount;
        }

        public static void AddTestParms(Section sec, string strFontName,
                                    string strTestParms, SimpleTable subStbl,  ArrayList alTestParms, SimpleTable stblTestParmsPics,
                                    string strSetup, Image setupPic1, string setupPic1Name, Image setupPic2, string setupPic2Name,
                                    string strCretiaria, ArrayList alCretiaria,
                                    string strPowerSupply, ArrayList alPowerSupply,
                                    string strTestSteps, SimpleTable stblTestSteps,
                                    bool bWaveFormPic, string strTestWave_1, SimpleTable stblTestWaves1, 
                                                       string strTestWave_2, SimpleTable stblTestWaves2,
                                    SimpleTable stblWaveFormText)  
        {
            Table tbl = sec.AddTable(true);
            int totalLines = 0;
            if (alTestParms.Count > 0 || stblTestParmsPics.RowCount > 0 || subStbl.RowCount > 0)
                totalLines++;
            if( setupPic1 != null || setupPic2 != null )
            {
                totalLines += 2;
            }
            if (alCretiaria.Count > 0)
                totalLines++;
            if( alPowerSupply.Count > 0 )
                totalLines ++;
            if( stblTestSteps.RowCount > 0 )
                totalLines ++;
            
            if (bWaveFormPic) // 波形示意图
            {
                if (stblTestWaves1.RowCount > 0)
                {
                    totalLines += (stblTestWaves1.RowCount % 2) == 0 ? stblTestWaves1.RowCount : (stblTestWaves1.RowCount + 1);
                }
                if (stblTestWaves2.RowCount > 0)
                {
                    totalLines += (stblTestWaves2.RowCount % 2) == 0 ? stblTestWaves2.RowCount : (stblTestWaves2.RowCount + 1);
                }
            }
            else 
            {
                totalLines += stblWaveFormText.RowCount;
            }


            tbl.ResetCells(totalLines, 3);
            float tableWidth = SpireDoc.GetTableWidth(tbl);
            SetTableHightToAuto(tbl);
            SetTableCellWidth(tbl, 0, 10, CellWidthType.Percentage);
            for (int i = 1; i < tbl.Rows[0].Cells.Count; i++)
            {
                SetTableCellWidth(tbl, i, 45, CellWidthType.Percentage);
            }

            int iRowIdx = 0;
            SetCellContent(tbl, iRowIdx, 0, strTestParms, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            if( subStbl.RowCount > 0 )
            {
                Table nestedTable = tbl[iRowIdx, 1].AddTable(true);
                nestedTable.ResetCells( subStbl.RowCount, subStbl.ColumnCount );
                for (int i = 0; i < nestedTable.Rows[0].Cells.Count; i++)
                {
                    SetTableCellWidth(nestedTable, i, tableWidth * 0.2F, CellWidthType.Point);
                }
                for( int i = 0; i < subStbl.RowCount; i ++ )
                {
                    for( int j = 0; j < subStbl.ColumnCount; j ++ )
                    {
                        SetCellContent( nestedTable, i, j, subStbl.GetValue(i,j).ToString(), 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                    }
                }
            }

            for (int i = 0; i < alTestParms.Count; i++)
            {
                SetCellContent(tbl, iRowIdx, 1, (string)alTestParms[i], 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
            }
            for (int i = 0; i < stblTestParmsPics.RowCount; i++)
            {
                string desc = stblTestParmsPics.GetValue(i, 0).ToString();
                if (desc != "")
                {
                    SetCellContent(tbl, iRowIdx, 1, desc, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                }
                Image img = (Image)( stblTestParmsPics.GetValue( i, 1) );
                if (img != null)
                {
                    SetCellContent_Left(tbl, iRowIdx, 1, img, tableWidth * 0.45F);
                }
            }

            if( strSetup != "" )
            {
                iRowIdx ++;
                SetCellContent( tbl, iRowIdx, 0, strSetup, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                SetCellContent( tbl, iRowIdx, 1, setupPic1, tableWidth * 0.45F );
                SetCellContent( tbl, iRowIdx, 2, setupPic2, tableWidth * 0.45F );
                iRowIdx ++;
                SetCellContent( tbl, iRowIdx, 0, strSetup, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                SetCellContent( tbl, iRowIdx, 1, setupPic1Name, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                SetCellContent( tbl, iRowIdx, 2, setupPic2Name, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Center);
            }

            if (alCretiaria.Count > 0)
            {
                iRowIdx++;
                SetCellContent(tbl, iRowIdx, 0, strCretiaria, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                for (int i = 0; i < alCretiaria.Count; i++)
                {
                    SetCellContent(tbl, iRowIdx, 1, (string)alCretiaria[i], 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                }
            }
            if (alPowerSupply.Count > 0)
            {
                iRowIdx++;
                SetCellContent(tbl, iRowIdx, 0, strPowerSupply, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                for (int i = 0; i < alPowerSupply.Count; i++)
                {
                    SetCellContent(tbl, iRowIdx, 1, (string)alPowerSupply[i], 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                }
            }

            if (stblTestSteps.RowCount > 0)
            {
                iRowIdx ++;
                SetCellContent(tbl, iRowIdx, 0, strTestSteps, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                for (int i = 0; i < stblTestSteps.RowCount; i++)
                {
                    string step = stblTestSteps.GetValue(i, 0).ToString() + ")";
                    string text = stblTestSteps.GetValue(i, 1).ToString();
                    SetCellContent(tbl, iRowIdx, 1, step + text, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                }
            }

            iRowIdx++;
            if (bWaveFormPic)
            {
                if (stblTestWaves1.RowCount > 0)
                {
                    SetCellContent(tbl, iRowIdx, 0, strTestWave_1, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                    for( int i = 0; i < stblTestWaves1.RowCount; i ++ )
                    {
                        string desc = stblTestWaves1.GetValue( i, 0 ).ToString();
                        Image img = Image.FromFile( stblTestWaves1.GetValue( i, 1).ToString());
                        SetCellContent(tbl, iRowIdx, i % 2 + 1, img, tableWidth * 0.4F);
                        SetCellContent(tbl, iRowIdx + 1, i % 2 + 1, desc, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                        if( i % 2 > 0 )
                        {
                            iRowIdx += 2;
                        }
                    }
                }
                if( stblTestWaves2.RowCount > 0 )
                {
                    SetCellContent(tbl, iRowIdx, 0, strTestWave_2, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                    for (int i = 0; i < stblTestWaves2.RowCount; i++)
                    {
                        string desc = stblTestWaves2.GetValue(i, 0).ToString();
                        Image img = Image.FromFile(stblTestWaves2.GetValue(i, 1).ToString());
                        SetCellContent(tbl, iRowIdx, i % 2 + 1, img, tableWidth * 0.4F);
                        SetCellContent(tbl, iRowIdx + 1, i % 2 + 1, desc, 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Center);
                        if (i % 2 > 0)
                        {
                            iRowIdx += 2;
                        }
                    }
                }
            }
            else
            {
                if (stblWaveFormText.RowCount > 0)
                {
                    for (int i = 0; i < stblWaveFormText.RowCount; i++)
                    {
                        SetCellContent(tbl, iRowIdx, 0, "试验波形", 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                        SetCellContent(tbl, iRowIdx, 0, stblWaveFormText.GetValue(i, 0).ToString(), 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                        SetCellContent(tbl, iRowIdx, 0, stblWaveFormText.GetValue(i, 1).ToString(), 10, strFontName, Spire.Doc.Documents.HorizontalAlignment.Left);
                    }
                }
            }

            FillCells(tbl);
            
            MergeColumn(tbl, 0, 0);
            iRowIdx = 0;
            if( alTestParms.Count > 0 || subStbl.RowCount > 0 || stblTestParmsPics.RowCount > 0 )
            {
                tbl.ApplyHorizontalMerge(iRowIdx, 1, 2);
                iRowIdx ++;
            }
            if (strSetup != "")
            {
                iRowIdx += 2;
            }
            if( alCretiaria.Count > 0 )
            {
                tbl.ApplyHorizontalMerge(iRowIdx, 1, 2);
                iRowIdx ++;
            }
            if( alPowerSupply.Count > 0 )
            {
                tbl.ApplyHorizontalMerge(iRowIdx, 1, 2);
                iRowIdx ++;
            }
            if( stblTestSteps.RowCount > 0 )
            {
                tbl.ApplyHorizontalMerge(iRowIdx, 1, 2 );
                iRowIdx ++;
            }
        }
    }
}
