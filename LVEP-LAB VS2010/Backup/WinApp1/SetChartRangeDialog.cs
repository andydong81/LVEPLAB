using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class SetChartRangeDialog : Form
    {
        public delegate void RefLevelChanged(object sender, DisplayRangeChangedEventArgs e);  //定义委托   
        public event RefLevelChanged OnRefLevelChanged;  //此委托类型类型的事件
        public delegate void RangeChanged(object sender, DisplayRangeChangedEventArgs e);  //定义委托   
        public event RangeChanged OnRangeChanged;  //此委托类型类型的事件
        public delegate void DisplayFixedChanged(object sender, DisplayRangeChangedEventArgs e);  //定义委托   
        public event DisplayFixedChanged OnDisplayFixedChanged;  //此委托类型类型的事件

        bool m_bDisplayFixed;
        double m_dRefLevel, m_dRange;

        public SetChartRangeDialog(bool bDisplayFixed, double dRefLevel, double dRange)
        {
            InitializeComponent();
            cbDisplayFixed.Checked = bDisplayFixed;
            nudRefLevel.Value = Convert.ToDecimal(dRefLevel);
            nudRange.Value = Convert.ToDecimal(dRange);
            m_bDisplayFixed = bDisplayFixed;
            m_dRefLevel = dRefLevel;
            m_dRange = dRange;
        }

        private void cbDisplayFixed_CheckedChanged(object sender, EventArgs e)
        {
            if (cbDisplayFixed.Checked)
            {
                nudRefLevel.Enabled = true;
                nudRange.Enabled = true;
            }
            else
            {
                nudRefLevel.Enabled = false;
                nudRange.Enabled = false;
            }
            if (OnDisplayFixedChanged != null)
            {
                OnDisplayFixedChanged( this, new DisplayRangeChangedEventArgs(cbDisplayFixed.Checked, Convert.ToDouble(nudRefLevel.Value), Convert.ToDouble(nudRange.Value)));
            }
        }

        private void nudRefLevel_ValueChanged(object sender, EventArgs e)
        {
            if (OnRefLevelChanged != null)
            {
                OnRefLevelChanged(this, new DisplayRangeChangedEventArgs(cbDisplayFixed.Checked, Convert.ToDouble(nudRefLevel.Value), Convert.ToDouble(nudRange.Value)));
            }
        }

        private void nudRange_ValueChanged(object sender, EventArgs e)
        {
            if (OnRangeChanged != null)
            {
                OnRangeChanged(this, new DisplayRangeChangedEventArgs(cbDisplayFixed.Checked, Convert.ToDouble(nudRefLevel.Value), Convert.ToDouble(nudRange.Value)));
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            m_bDisplayFixed = cbDisplayFixed.Checked;
            m_dRefLevel = Convert.ToDouble(nudRefLevel.Value);
            m_dRange = Convert.ToDouble(nudRange.Value);

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public bool IsDisplayFixed()
        {
            return m_bDisplayFixed;
        }

        public double GetRefLevel()
        {
            return m_dRefLevel;
        }

        public double GetRange()
        {
            return m_dRange;
        }
    }
}