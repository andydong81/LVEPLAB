using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;


namespace LFILAB
{
    public partial class VersionForm : Form
    {
        private System.Drawing.Font ftHeader = new System.Drawing.Font("ËÎÌו", 40, FontStyle.Bold );
        private System.Drawing.Font ftSubHeader = new System.Drawing.Font("ËÎÌו", 10);
        private System.Drawing.Font ftText = new System.Drawing.Font("ËÎÌו", 10);

        private System.Drawing.SolidBrush textBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
        string m_strVer = "";
        public VersionForm( string strVer)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.Width = 480;
            this.Height = 290;
            m_strVer = strVer;
            this.Show();
        }

        private void PrintVersion( Graphics g )
        {
            int iTotalHeight = 10;

            g.DrawString("    LFT-LAB", ftHeader, textBrush, new PointF(0, 0));
            iTotalHeight += (int)ftHeader.GetHeight();
            g.DrawString("      Low Frequency and Trainsient Immunity-Test Lab Software " + m_strVer, ftSubHeader, textBrush, new PointF(0, iTotalHeight));
            
            iTotalHeight += ((int)ftSubHeader.GetHeight() + 20);
            g.DrawString( "Compliance Direction System INC.", ftText, textBrush, new PointF( 0, iTotalHeight) );
            iTotalHeight += ((int)ftText.GetHeight() + 5);
            g.DrawString( "Suite 14, 131 Woodridge Crescent, Ottawa, ON., K2B 7T2, CANADA", ftText, textBrush, new PointF( 0, iTotalHeight ) );
            iTotalHeight += ((int)ftText.GetHeight() + 5);
            g.DrawString( "Tel: +1(613)721-2847   Fax: +1(613)721-8135", ftText, textBrush, new PointF( 0, iTotalHeight ) );
            iTotalHeight += ((int)ftText.GetHeight() + 5); ;
            g.DrawString( "Beijing Office: Address : A2078, Dan Long Building, 3 Changwa Road", ftText, textBrush, new PointF( 0, iTotalHeight ) );
            iTotalHeight += ((int)ftText.GetHeight() + 5); ;
            g.DrawString( "Xisanhuan, Haidian District, Beijing, 100089, CHINA", ftText, textBrush, new PointF( 0, iTotalHeight ) );
            iTotalHeight += ((int)ftText.GetHeight() + 5); ;
            g.DrawString( "Tel : +86(10)68460592/3 Fax : +86(10)68451564", ftText, textBrush, new PointF( 0, iTotalHeight ) );
            iTotalHeight += ((int)ftText.GetHeight() + 5);
            DateTime dt = System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location);
            g.DrawString("Release time: " + dt.ToString(), ftText, textBrush, new PointF( 0, iTotalHeight ) );
            iTotalHeight += ((int)ftText.GetHeight() + 5);
        }

        private void VersionForm_Paint(object sender, PaintEventArgs e)
        {
            PrintVersion( e.Graphics );
        }
    }
}