using System;
using System.Collections.Generic;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.rtf;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace LFILAB
{
    public class RTFGenerator
    {
        BaseFont bfSun, bfHei;
        Document doc;
        RtfWriter writer;
        
        /*iTextSharp.text.Font fontDocTitle = new iTextSharp.text.Font(bfHei, 16, iTextSharp.text.Font.BOLD);
        iTextSharp.text.Font fontItemTitle = new iTextSharp.text.Font(bfSun, 10, iTextSharp.text.Font.BOLD);
        iTextSharp.text.Font fontTableHeader = new iTextSharp.text.Font(bfSun, 9.5F, iTextSharp.text.Font.NORMAL);
        iTextSharp.text.Font fontTableCell = new iTextSharp.text.Font(bfSun, 8F, iTextSharp.text.Font.NORMAL);
        iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(bfHei, 8, iTextSharp.text.Font.ITALIC, new iTextSharp.text.Color(System.Drawing.Color.LightGray));
        iTextSharp.text.Font fontFooter = new iTextSharp.text.Font(bfHei, 8, iTextSharp.text.Font.NORMAL, new iTextSharp.text.Color(System.Drawing.Color.LightGray));*/
        
        public iTextSharp.text.Font GetFont( string basefont, float size, string font )
        {
            BaseFont bf;
            int ft;

            switch( basefont )
            {
                case "Hei":
                    bf = bfHei;
                    break;
                case "Sun":
                    bf = bfSun;
                    break;
                default:
                    bf = bfSun;
                    break;
            }

            switch( font )
            {
                case "BOLD":
                    ft = iTextSharp.text.Font.BOLD;
                    break;
                case "NORMAL":
                    ft = iTextSharp.text.Font.NORMAL;
                    break;
                case "ITALIC":
                    ft = iTextSharp.text.Font.ITALIC;
                    break;
                default:
                    ft = iTextSharp.text.Font.NORMAL;
                    break;
            }

            return new iTextSharp.text.Font( bf, size, ft );
        }

        public iTextSharp.text.Font GetFont( string basefont, float size, string font, System.Drawing.Color color )
        {
            BaseFont bf;
            int ft;

            switch( basefont )
            {
                case "Hei":
                    bf = bfHei;
                    break;
                case "Sun":
                    bf = bfSun;
                    break;
                default:
                    bf = bfSun;
                    break;
            }

            switch( font )
            {
                case "BOLD":
                    ft = (int)iTextSharp.text.Font.BOLD;
                    break;
                case "NORMAL":
                    ft = (int)iTextSharp.text.Font.NORMAL;
                    break;
                case "ITALIC":
                    ft = (int)iTextSharp.text.Font.ITALIC;
                    break;
                default:
                    ft = (int)iTextSharp.text.Font.NORMAL;
                    break;
            }

            return new iTextSharp.text.Font(bf, size, ft, new iTextSharp.text.Color(color));
        }

        string strTmpFileName = MainForm.m_DataDir + "\\TmpReport.rtf";
        string strHeaderFileName_1 = MainForm.m_DataDir + "\\Header.rtf";
        string strFileName = "";
        bool bHeader, bFooter;
        Khendys.Controls.ExRichTextBox rtBox_Main;

        public RTFGenerator( bool bH, string headertext, 
                            bool bF, string footertext, string filename  )
        {
            bHeader = bH;
            bFooter = bF;
            rtBox_Main = new Khendys.Controls.ExRichTextBox();
            strFileName = filename;

            string strPath = MainForm.m_WorkDir + "//";
            bfSun = BaseFont.createFont(strPath + "SimSun.TTC,1", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            bfHei = BaseFont.createFont(strPath + "SimHei.TTF", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);

            doc = new Document();
            writer = RtfWriter.getInstance(doc, new FileStream(strHeaderFileName_1, FileMode.Create));
            doc.Open();

            if ( bFooter)
            {
                HeaderFooter footer = new HeaderFooter(new Phrase(footertext + " " + DateTime.Now.ToString() + "   "), true);
                //footer.Border = iTextSharp.text.Rectangle.TOP;
                footer.Alignment = Element.ALIGN_CENTER;
                doc.Footer = footer;
            }
            if (bHeader)
            {
                HeaderFooter header = new HeaderFooter(new Phrase(headertext), false);
                //header.Border = iTextSharp.text.Rectangle.NO_BORDER;
                doc.Header = header;
            }
            doc.Close();
        }

        public void AddReportTitle(string text, iTextSharp.text.Font font)
        {
            Paragraph title = new Paragraph(text, font);
            title.Alignment = 1;
            appendDoc(rtBox_Main, title, strTmpFileName);
        }

        public void AddText(string text, iTextSharp.text.Font font)
        {
            Paragraph title = new Paragraph(text, font);
            title.Alignment = 0;
            appendDoc(rtBox_Main, title, strTmpFileName);
        }

        public void AddChart(Steema.TeeChart.TChart tChart1, int iWidth, int iHeight)
        {
            MemoryStream stm = new MemoryStream();
            tChart1.Export.Image.JPEG.Width = iWidth;
            tChart1.Export.Image.JPEG.Height = iHeight;
            tChart1.Export.Image.JPEG.Save(stm);
            byte[] bytes = stm.GetBuffer();
            stm = new MemoryStream(bytes);
            System.Drawing.Image img = System.Drawing.Image.FromStream(stm);
            rtBox_Main.InsertImage(img);
            img.Dispose();
        }

        public void AddImage(System.Drawing.Image img)
        {
            rtBox_Main.InsertImage(img);
        }

        public void AddImage(System.Drawing.Image img, int width, int height)
        {
            Bitmap bmp = ResizeImage(img, width, height);
            rtBox_Main.InsertImage(bmp);
        }

        public static Bitmap ResizeImage(System.Drawing.Image image, int width, int height)
        {
            System.Drawing.Rectangle destRect = new System.Drawing.Rectangle(0, 0, width, height);
            Bitmap destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (Graphics graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (ImageAttributes wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        public void AddTable(DataGridView dgv, int iColCount, bool bShowColumnHeader, bool bShowBorder, iTextSharp.text.Font ftHeader, iTextSharp.text.Font ftCell, int iPercentage)
        {
            int iRowCount = dgv.Rows.Count;

            if (iColCount == 0)
                return;

            iTextSharp.text.Table myTable = new iTextSharp.text.Table(iColCount, iRowCount+1);
            myTable.BorderWidth = 0;
            myTable.Cellpadding = 5;
            myTable.TableFitsPage = true;
            myTable.Alignment = Element.ALIGN_CENTER;
            if (!bShowBorder)
                myTable.Border = iTextSharp.text.Rectangle.NO_BORDER;

            for (int i = 0; i < iColCount; i++)
            {
                Cell newCell = new Cell(new Phrase(dgv.Columns[i].HeaderText, ftHeader));
                newCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                newCell.HorizontalAlignment = Element.ALIGN_CENTER;
                newCell.BackgroundColor = new iTextSharp.text.Color(System.Drawing.Color.LightGray);
                if (!bShowBorder)
                    newCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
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
                    newCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    newCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    if (!bShowBorder)
                        newCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    myTable.addCell(newCell);
                }
            }

            int iTotalWidth = 0;
            for (int i = 0; i < dgv.ColumnCount; i++)
                iTotalWidth += dgv.Columns[i].Width;
            float[] f = new float[iColCount];
            for (int i = 0; i < iColCount; i++)
            {
                f[i] = dgv.Columns[i].Width * 100 / iTotalWidth;
            }
            myTable.Widths = f;
            myTable.WidthPercentage = iPercentage;
            //myTable.Offset = 10;

            appendDoc(rtBox_Main, myTable, strTmpFileName);
        }

        public void EndDoc()
        {
            rtBox_Main.SaveFile(strFileName);
            MergeRtfFiles(strFileName, strHeaderFileName_1, bFooter, bHeader);
            File.Delete(strHeaderFileName_1);
            File.Delete(strTmpFileName);
            if (File.Exists(strHeaderFileName_1))
                File.Delete(strHeaderFileName_1);
        }

        private void MergeRtfFiles(string reportFileName, string headerFileName, bool footer, bool header)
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
            reportString = File.ReadAllText(reportFileName);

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
            File.Delete(reportFileName);
            File.AppendAllText(reportFileName, mergeString);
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

        private void appendDoc(Khendys.Controls.ExRichTextBox rtBox, Paragraph para, string docFileName)
        {
            Document doc = new Document();
            RtfWriter writer = RtfWriter.getInstance(doc, new FileStream(docFileName, FileMode.Create));
            doc.Open();
            doc.Add(para);
            doc.Close();
            RichTextBoxAppend(rtBox, docFileName);
        }

        private void appendDoc(Khendys.Controls.ExRichTextBox rtBox, iTextSharp.text.Table tbInfo, string docFileName)
        {
            Document doc = new Document();
            RtfWriter writer = RtfWriter.getInstance(doc, new FileStream(docFileName, FileMode.Create));
            doc.Open();
            doc.Add(tbInfo);
            doc.Close();
            RichTextBoxAppend(rtBox, docFileName);
        }

        private void RichTextBoxAppend(Khendys.Controls.ExRichTextBox rtBox_Main, string tmpFileName)
        {
            Khendys.Controls.ExRichTextBox rtBox_Tmp = new Khendys.Controls.ExRichTextBox();
            rtBox_Tmp.LoadFile(tmpFileName);

            rtBox_Main.Select(rtBox_Main.Rtf.Length, 0);
            rtBox_Main.SelectedRtf = rtBox_Tmp.Rtf;
        }
    }
}
