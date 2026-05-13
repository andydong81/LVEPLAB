using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class RefLevel : UserControl
    {
        public delegate void RefLevelChanged(object sender, RefLevelChangeEventArgs e);  //定义委托   
        public event RefLevelChanged OnRefLevelChanged;  //此委托类型类型的事件

        public RefLevel()
        {
            InitializeComponent();

            label1.Enabled = false;
            label2.Enabled = false;
            nudRefLevel.Enabled = false;
            nudRange.Enabled = false;
        }

        public void SetRefLevel(structGraphRange st)
        {
            cbxAutoRange.Checked = st.bAutoRange;
            nudRefLevel.Value = Convert.ToDecimal(st.dRefLevel);
            nudRange.Value = Convert.ToDecimal(st.dRange);
        }

        private void cbxAutoRange_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxAutoRange.Checked)
            {
                label1.Enabled = false;
                label2.Enabled = false;
                nudRefLevel.Enabled = false;
                nudRange.Enabled = false;
            }
            else
            {
                label1.Enabled = true;
                label2.Enabled = true;
                nudRefLevel.Enabled = true;
                nudRange.Enabled = true;
            }

            if( OnRefLevelChanged != null )
                OnRefLevelChanged(this, new RefLevelChangeEventArgs(cbxAutoRange.Checked, Convert.ToDouble(nudRefLevel.Value), Convert.ToDouble(nudRange.Value)));
        }

        public bool IsAutoRange()
        {
            return cbxAutoRange.Checked;
        }

        public double GetRefLevel()
        {
            return Convert.ToDouble(nudRefLevel.Value);
        }

        public double GetRange()
        {
            return Convert.ToDouble(nudRange.Value);
        }

        private void nudRefLevel_ValueChanged(object sender, EventArgs e)
        {
            if (OnRefLevelChanged != null)
                OnRefLevelChanged(this, new RefLevelChangeEventArgs(cbxAutoRange.Checked, Convert.ToDouble(nudRefLevel.Value), Convert.ToDouble(nudRange.Value)));
        }

        private void nudRange_ValueChanged(object sender, EventArgs e)
        {
            if (OnRefLevelChanged != null)
                OnRefLevelChanged(this, new RefLevelChangeEventArgs(cbxAutoRange.Checked, Convert.ToDouble(nudRefLevel.Value), Convert.ToDouble(nudRange.Value)));
        }
    }
}
