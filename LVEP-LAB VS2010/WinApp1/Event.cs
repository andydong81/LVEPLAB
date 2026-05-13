using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.rtf;

namespace LFILAB
{
    public class RefLevelChangeEventArgs : EventArgs
    {
        public bool bAutoRange;
        public double dRefLevel;
        public double dRange;
        public RefLevelChangeEventArgs( bool b1, double d1, double d2 )
        {
            bAutoRange = b1;
            dRefLevel = d1;
            dRange = d2;
        }
    }

    public class DCCaliFinishedEventArgs : EventArgs
    {
        public structDCCaliParms stDCCaliParms;
        public DCCaliFinishedEventArgs(structDCCaliParms st)
        {
            stDCCaliParms = st;
        }
    }

    public class PulseCaliFinishedEventArgs : EventArgs
    {
        public structPulseCaliParms stPulseCaliParms;
        public PulseCaliFinishedEventArgs(structPulseCaliParms st)
        {
            stPulseCaliParms = st;
        }
    }



    public class LineAttrChangeEventArgs : EventArgs
    {
        public int iType;
        public int iWidth;
        public System.Drawing.Color color;
        public LineAttrChangeEventArgs(int i1, int i2, System.Drawing.Color c)
        {
            iType = i1;
            iWidth = i2;
            color = c;
        }
    }

    public class DisplayRangeChangedEventArgs : EventArgs
    {
        public bool bDisplayFixed;
        public double dRefLevel;
        public double dRange;
        public DisplayRangeChangedEventArgs(bool b1, double d1, double d2)
        {
            bDisplayFixed = b1;
            dRefLevel = d1;
            dRange = d2;
        }
    }

    public class AddSusceptivePointEventArgs : EventArgs
    {
        public double dFreq;
        public double dLevel;
        public string strDescription;
        public bool bInMeasure;
        public AddSusceptivePointEventArgs(double d1, double d2, string str, bool b)
        {
            dFreq = d1;
            dLevel = d2;
            strDescription = str;
            bInMeasure = b;
        }
    }

    public class RemoveSusceptivePointEventArgs : EventArgs
    {
        public int iIdx;
        public RemoveSusceptivePointEventArgs(int i)
        {
            iIdx = i;
        }
    }

    public class FrequencyChangedEventArgs : EventArgs
    {
        public double dStartFreq;
        public double dStopFreq;
        public FrequencyChangedEventArgs(double d1, double d2)
        {
            dStartFreq = d1;
            dStopFreq = d2;
        }
    }

    public class AddDescriptionEventArgs : EventArgs
    {
        public string strDescription;
        public ArrayList alDescription;
        public AddDescriptionEventArgs(string strDesc, ArrayList alDesc)
        {
            strDescription = strDesc;
            alDescription = (ArrayList)alDesc.Clone();
        }
    }

    public class headerAndFooterEvent : PdfPageEventHelper, IPdfPageEvent
    {
        public static PdfTemplate tpl = null;
        public BaseFont bfSun;
        public static int pageCount = 0;

        private void SetFont()
        {
            string strPath = MainForm.m_WorkDir + "//";
            bfSun = BaseFont.createFont(strPath + "SimSun.TTC,1", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            //BaseFont bfHei = BaseFont.createFont(strPath + "SimHei.TTF", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
        }

        //重写 关闭一个页面时 
        public override void onEndPage(PdfWriter writer, Document document)
        {
            SetFont();

            //Font font = BaseFontAndSize(10);
            string text = "第" + (writer.PageNumber) + "页/共  页";

            PdfContentByte cb = writer.DirectContent;

            cb.beginText();
            cb.setFontAndSize(bfSun, 10);
            cb.setTextMatrix(280, 40);
            cb.showText(text);
            cb.endText();

            //模版 显示总共页数
            cb.addTemplate(tpl, (document.Right + 48 + document.LeftMargin) / 2, document.Bottom + 4);//调节模版显示的位置 
        }

        //重写 打开一个新页面时 
        public override void onStartPage(PdfWriter writer, Document document)
        {
            writer.PageCount = writer.PageNumber;
        }

        //关闭PDF文档时发生该事件 
        public override void onCloseDocument(PdfWriter writer, Document document)
        {
            tpl.beginText();
            tpl.setFontAndSize(bfSun, 10);//生成的模版的字体、颜色 
            tpl.showText((writer.PageNumber - 1).ToString());//模版显示的内容 
            tpl.endText();
            tpl.closePath();
        }

        //定义字体 
        public iTextSharp.text.Font BaseFontAndSize(int size)
        {
            iTextSharp.text.Font font = new iTextSharp.text.Font(bfSun, size);
            return font;
        }
    }
}
