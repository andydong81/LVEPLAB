using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public class ButtonEx : Button
    {
        public new event EventHandler DoubleClick;
        bool isClicked = false;
        DateTime clickTime;
        protected override void OnMouseClick(MouseEventArgs e)
        {
#if false
            if (e.Button == MouseButtons.Left)
            {
                clickTime = DateTime.Now;
                TimeSpan span = clickTime - lastClickTime;
                if (span.Milliseconds < (SystemInformation.DoubleClickTime / 2))
                {
                    DoubleClick(this, e);
                    lastClickTime = new DateTime(0);
                    return;
                }
                lastClickTime = clickTime;
            }
#else
            if (e.Button == MouseButtons.Left)
            {
                if (isClicked)
                {
                    TimeSpan span = DateTime.Now - clickTime;
                    if (span.Milliseconds < SystemInformation.DoubleClickTime)  //500 ms
                    {
                        DoubleClick(this, e);
                    }
                    else
                    {
                        base.OnMouseClick(e);
                    }
                    isClicked = false;
                }
                else
                {
                    isClicked = true;
                    clickTime = DateTime.Now;
                }
            }
            else
            {
                isClicked = false;
            }
#endif
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);

        }
    }
}
