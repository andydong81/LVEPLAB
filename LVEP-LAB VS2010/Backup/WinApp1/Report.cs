using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Resources;
using System.Globalization;
using System.Drawing.Drawing2D;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.rtf;
using System.Drawing.Imaging;


namespace LFILAB
{
    public class Report
    {
        string strPath;
        BaseFont bfSun;
        BaseFont bfHei;
        iTextSharp.text.Font fontHeader1;
        iTextSharp.text.Font fontHeader2;
        iTextSharp.text.Font fontTableHeader;
        iTextSharp.text.Font fontText;

        Khendys.Controls.ExRichTextBox rtBox_Main = new Khendys.Controls.ExRichTextBox();
        string tmpFileName = MainForm.m_DataDir + "\\tmpReport.rtf"; 
        Document doc;
        RtfWriter writer;

        string rtfFileName = "", pdfFileName = "";
        structReportParms stReport;
        bool bShowDoc = false;

        string strHeaderFileName = MainForm.m_DataDir + "\\Header.rtf";
        string strHeaderFileName_1 = MainForm.m_DataDir + "\\Header_1.rtf";
        string strTmpReportFileName = MainForm.m_DataDir + "\\TmpReport.rtf";
        string strTmpChartFileName = MainForm.m_DataDir + "\\TmpChart_";
        string strTmpLegendFileName = MainForm.m_DataDir + "\\Legend.wmf";

        
        public Report( string fileName, structReportParms st, bool bShow )
        {
            if (File.Exists(fileName))
            {
                while (true)
                {
                    try
                    {
                        File.Delete(fileName);
                    }
                    catch
                    {
                        if (fileName.EndsWith("rtf"))
                            MessageBox.Show("Please close WORD");
                        else
                            MessageBox.Show("Please close PDF");
                        continue;
                    }
                    break;
                }
            }

            string path = Path.GetDirectoryName(fileName);
            rtfFileName = path + "\\" + Path.GetFileNameWithoutExtension( fileName ) + ".rtf";
            pdfFileName = path + "\\" + Path.GetFileNameWithoutExtension( fileName ) + ".pdf";

            stReport = st;
            bShowDoc = bShow;

            strPath = MainForm.m_WorkDir + "//";
            bfSun = BaseFont.createFont(MainForm.m_WorkDir + "//SimSun.TTC,1", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            bfHei = BaseFont.createFont(MainForm.m_WorkDir + "//SimHei.TTF", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            fontHeader1 = new iTextSharp.text.Font(bfHei, 20, iTextSharp.text.Font.BOLD);
            fontHeader2 = new iTextSharp.text.Font(bfHei, 11, iTextSharp.text.Font.BOLD);
            fontTableHeader = new iTextSharp.text.Font(bfSun, 10, iTextSharp.text.Font.BOLD);
            fontText = new iTextSharp.text.Font(bfSun, 9.5F, iTextSharp.text.Font.NORMAL);

            doc = new Document();
            writer = RtfWriter.getInstance(doc, new FileStream( strHeaderFileName_1, FileMode.Create));
            doc.Open();

            if (stReport.bFooter)
            {
                HeaderFooter footer = new HeaderFooter(new Phrase(stReport.strFooter + " " + DateTime.Now.ToString() + "   "), true);
                //footer.Border = iTextSharp.text.Rectangle.TOP;
                footer.Alignment = Element.ALIGN_CENTER;
                doc.Footer = footer;
            }
            if (stReport.bHeader)
            {
                if (stReport.bHeaderText)
                {
                    HeaderFooter header = new HeaderFooter(new Phrase(stReport.strHeaderText), false);
                    //header.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    doc.Header = header;
                }
                else
                {
                    //iTextSharp.text.Image imghead = iTextSharp.text.Image.getInstance(picHeader.BackgroundImage, null, false);
                    if (stReport.strPicPath != null)
                    {
                        try
                        {
                            iTextSharp.text.Image jpeg = iTextSharp.text.Image.getInstance(stReport.strPicPath);
                            Chunk ck = new Chunk(jpeg, 0, -5);
                            Phrase phrase = new Phrase(ck);
                            HeaderFooter header = new HeaderFooter(phrase, false);
                            doc.Header = header;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.StackTrace);
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }
            doc.Close();
        }

        public iTextSharp.text.Font GetFont( int iBaseFont, int iSize, int iStyle, bool bShadow )
        {
            BaseFont bf;
            int style;

            switch( iBaseFont )
            {
                case 1:
                    bf = bfSun;
                    break;
                case 2:
                    bf = bfHei;
                    break;
                default:
                    bf = bfSun;
                    break;
            }

            switch( iStyle )
            {
                case 1:
                    style = iTextSharp.text.Font.NORMAL;
                    break;
                case 2:
                    style = iTextSharp.text.Font.BOLD;
                    break;
                case 3:
                    style = iTextSharp.text.Font.ITALIC;
                    break;
                default:
                    style = iTextSharp.text.Font.NORMAL;
                    break;
            }

            if( bShadow )
                return new iTextSharp.text.Font(bf, iSize, style, new iTextSharp.text.Color(System.Drawing.Color.LightGray));
            else
                return new iTextSharp.text.Font(bf, iSize, style);
        }

        private void RichTextBoxAppend(Khendys.Controls.ExRichTextBox rtBox_Main, string tmpFileName)
        {
            Khendys.Controls.ExRichTextBox rtBox_Tmp = new Khendys.Controls.ExRichTextBox();
            rtBox_Tmp.LoadFile(tmpFileName);

            rtBox_Main.Select(rtBox_Main.Rtf.Length, 0);
            rtBox_Main.SelectedRtf = rtBox_Tmp.Rtf;
        }

        public void AppendTitle(string title)
        {
            Paragraph para = new Paragraph(title, fontHeader1);
            para.Alignment = 1;

            Document doc = new Document();
            RtfWriter writer = RtfWriter.getInstance(doc, new FileStream(tmpFileName, FileMode.Create));
            doc.Open();
            doc.Add(para);
            doc.Close();
            RichTextBoxAppend(rtBox_Main, tmpFileName);
        }

        public void AppendEmpty(iTextSharp.text.Font font)
        {
            AppendText("", font);
        }

        public void AppendText( string text, iTextSharp.text.Font font )
        {
            Paragraph para = new Paragraph(text, font);
            para.Alignment = 0;

            Document doc = new Document();
            RtfWriter writer = RtfWriter.getInstance(doc, new FileStream(tmpFileName, FileMode.Create));
            doc.Open();
            doc.Add(para);
            doc.Close();
            RichTextBoxAppend(rtBox_Main, tmpFileName);
        }

        public void AppendTbl( DataGridView dgv, iTextSharp.text.Font ftHeader, iTextSharp.text.Font ftCell, bool bFitPage, bool bShowBorder)
        {
            int iRowCount = dgv.Rows.Count;
            int iColCount = dgv.ColumnCount;

            if (iColCount == 0)
                return;

            iTextSharp.text.Table myTable = new iTextSharp.text.Table(iColCount, iRowCount+1);
            myTable.BorderWidth = 0;
            if (!bShowBorder)
                myTable.Border = iTextSharp.text.Rectangle.NO_BORDER;
            myTable.Cellpadding = 5;
            myTable.TableFitsPage = bFitPage;
            myTable.Alignment = Element.ALIGN_CENTER;

            for (int colNum = 0; colNum < iColCount; colNum++)
            {
                string strCell = dgv.Columns[colNum].HeaderText;
                Cell newCell = new Cell(new Phrase(strCell, ftHeader));
                if (!bShowBorder)
                    newCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                newCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                newCell.HorizontalAlignment = Element.ALIGN_CENTER;
                newCell.BackgroundColor = new iTextSharp.text.Color(System.Drawing.Color.LightGray);
                myTable.addCell(newCell);
            }

            for (int rowNum = 0; rowNum < iRowCount; rowNum++)
            {
                for (int columNum = 0; columNum < iColCount; columNum++)
                {
                    string strCell;
                    if (dgv.Rows[rowNum].Cells[columNum].Value == null)
                        strCell = "";
                    else
                        strCell = dgv.Rows[rowNum].Cells[columNum].Value.ToString();
                    Cell newCell = new Cell(new Phrase(strCell, ftCell));
                    if (!bShowBorder)
                        newCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    newCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    newCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    myTable.addCell(newCell);
                }
            }

            if (bFitPage)
            {            
                myTable.WidthPercentage = 80;
                float[] f = new float[iColCount];
                int iTotalWidth = 0;
                for (int i = 0; i < f.Length; i++)
                    iTotalWidth += dgv.Columns[i].Width;
                for (int i = 0; i < f.Length; i++)
                    f[i] = (float)dgv.Columns[i].Width / (float)iTotalWidth;
                myTable.Widths = f;
            }
            else
            {
                myTable.WidthPercentage = 40;
            }

            Document doc = new Document();
            RtfWriter writer = RtfWriter.getInstance(doc, new FileStream(tmpFileName, FileMode.Create));
            doc.Open();
            doc.Add(myTable);
            doc.Close();
            RichTextBoxAppend(rtBox_Main, tmpFileName);
        }

        public byte[] AppendChart( Steema.TeeChart.TChart tchart1 )
        {
            string tmpChartFileName = strTmpChartFileName + "0.Wmf";
            tchart1.Export.Image.Metafile.Width = 550;
            tchart1.Export.Image.Metafile.Height = 200;

            if (File.Exists(tmpChartFileName))
                File.Delete(tmpChartFileName);
            tchart1.Export.Image.Metafile.Save(tmpChartFileName);
            System.Drawing.Image img = System.Drawing.Image.FromFile(tmpChartFileName);
            rtBox_Main.InsertImage(img);
            img.Dispose();

            FileStream fs = new FileStream(tmpChartFileName, FileMode.Open);
            byte[] bytes = new byte[fs.Length];
            fs.Read(bytes, 0, bytes.Length);
            fs.Close();
            File.Delete(tmpChartFileName);

            return bytes;
        }

        public void EndReport( )
        {
            string strDir = Path.GetDirectoryName(rtfFileName);
            if (!File.Exists(strDir))
                Directory.CreateDirectory(strDir);

            try
            {
                rtBox_Main.SaveFile(rtfFileName);

                MergeRtfFiles(rtfFileName, strHeaderFileName_1, stReport.bFooter, stReport.bHeader);
                File.Delete(strHeaderFileName_1);
                File.Delete(tmpFileName);
                if (File.Exists(strHeaderFileName))
                    File.Delete(strHeaderFileName);
            }
            catch
            {
            }
        }

        private void MergeRtfFiles(string bodyFileName, string headerFileName, bool footer, bool header)
        {
            string headerString;
            char[] headerArr;
            char[] rawHeaderArr;
            char[] reportArr;
            string rawHeaderString;
            string reportString;
            string mergeString;
            int i, index, length, count;
            bool found;

            headerString = File.ReadAllText(headerFileName);
            reportString = File.ReadAllText(bodyFileName);

            if (footer)
            {
                index = FindSubStringIndex(headerString, "{\\footer");
                if (index == -1)
                {
                    if (MainForm.iLan == 1)
                        MessageBox.Show("页脚无效");
                    else
                        MessageBox.Show("Invalid footer");
                    return;
                }
            }
            else if (header)
            {
                index = FindSubStringIndex(headerString, "{\\header");
                if (index == -1)
                {
                    if (MainForm.iLan == 1)
                        MessageBox.Show("页眉无效");
                    else
                        MessageBox.Show("Invalid header");
                    return;
                }
            }
            else
                return;

            length = headerString.Length;
            count = length - index - 1;

            headerArr = headerString.ToCharArray();
            rawHeaderArr = new char[length + 10];
            headerString.CopyTo(index, rawHeaderArr, 0, count);
            rawHeaderString = new string(rawHeaderArr, 0, count);

            reportArr = reportString.ToCharArray();
            found = false;
            for (i = reportString.Length - 1; i > 0; i--)
            {
                if ((reportArr[i] == 'r')
                    && (reportArr[i - 1] == 'a')
                    && (reportArr[i - 2] == 'p'))
                {
                    index = i;
                    found = true;
                    break;
                }
            }

            if (found)
                index = i + 1;
            else
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("报告无效");
                else
                    MessageBox.Show("Invalid report");
                return;
            }

            mergeString = reportString.Insert(index, rawHeaderString);
            File.Delete(bodyFileName);
            File.AppendAllText(bodyFileName, mergeString);
        }

        public bool WordToPDF(string sourcePath, string targetPath) // Word Version Must be Later than 2007
        {
            bool result = false;
            Microsoft.Office.Interop.Word.WdExportFormat exportFormat = Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF;
            object paramMissing = Type.Missing;
            Microsoft.Office.Interop.Word.ApplicationClass wordApplication = new Microsoft.Office.Interop.Word.ApplicationClass();
            Microsoft.Office.Interop.Word.Document wordDocument = null;

            try
            {
                object paramSourceDocPath = sourcePath;
                string paramExportFilePath = targetPath;
                Microsoft.Office.Interop.Word.WdExportFormat paramExportFormat = exportFormat;
                bool paramOpenAfterExport = false;
                Microsoft.Office.Interop.Word.WdExportOptimizeFor paramExportOptimizeFor = Microsoft.Office.Interop.Word.WdExportOptimizeFor.wdExportOptimizeForPrint;
                Microsoft.Office.Interop.Word.WdExportRange paramExportRange = Microsoft.Office.Interop.Word.WdExportRange.wdExportAllDocument;

                int paramStartPage = 0;
                int paramEndPage = 0;

                Microsoft.Office.Interop.Word.WdExportItem paramExportItem = Microsoft.Office.Interop.Word.WdExportItem.wdExportDocumentContent;
                bool paramIncludeDocProps = true;
                bool paramKeepIRM = true;

                Microsoft.Office.Interop.Word.WdExportCreateBookmarks paramCreateBookmarks = Microsoft.Office.Interop.Word.WdExportCreateBookmarks.wdExportCreateWordBookmarks;
                bool paramDocStructureTags = true;
                bool paramBitmapMissingFonts = true;
                bool paramUseISO19005_1 = false;

                wordDocument = wordApplication.Documents.Open(ref paramSourceDocPath, ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing,
                                                                                         ref paramMissing);

                if (wordDocument != null)
                {
                    wordDocument.ExportAsFixedFormat(paramExportFilePath,
                            paramExportFormat, paramOpenAfterExport,
                            paramExportOptimizeFor, paramExportRange, paramStartPage,
                            paramEndPage, paramExportItem, paramIncludeDocProps,
                            paramKeepIRM, paramCreateBookmarks, paramDocStructureTags,
                            paramBitmapMissingFonts, paramUseISO19005_1, ref paramMissing);
                    result = true;

                    if (wordDocument != null)
                    {
                        wordDocument.Close(ref paramMissing, ref paramMissing, ref paramMissing);
                        wordDocument = null;
                    }

                    if (wordApplication != null)
                    {
                        wordApplication.Quit(ref paramMissing, ref paramMissing, ref paramMissing);
                        wordApplication = null;
                    }

                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();

            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
                result = false;
                if (wordDocument != null)
                {
                    wordDocument.Close(ref paramMissing, ref paramMissing, ref paramMissing);
                    wordDocument = null;
                }
                if (wordApplication != null)
                {
                    wordApplication.Quit(ref paramMissing, ref paramMissing, ref paramMissing);
                    wordApplication = null;
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            return result;
        }
        private int FindSubStringIndex(string rawStr, string keyStr)
        {
            int i, j;
            char[] rawVal, keyVal;
            bool found;

            if (rawStr.Length < keyStr.Length)
                return -1;

            rawVal = rawStr.ToCharArray();
            keyVal = keyStr.ToCharArray();
            for (i = 0; i < (rawStr.Length - keyStr.Length); i++)
            {
                found = true;
                for (j = 0; j < keyStr.Length; j++)
                {
                    if (rawVal[i + j] != keyVal[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                {
                    return i;
                }
            }
            return -1;
        }

        public string GetRtfFileName()
        {
            return rtfFileName;
        }
        public string GetPdfFileName()
        {
            return pdfFileName;
        }
    }
}
