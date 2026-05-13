using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.UserControls
{
    public partial class LevelRange : UserControl
    {
        public LevelRange()
        {
            InitializeComponent();
        }

        private void cbFixed_CheckedChanged(object sender, EventArgs e)
        {
            if (cbFixed.Checked)
            {
                nudRefLevel.Enabled = true;
                nudRange.Enabled = true;
            }
            else
            {
                nudRefLevel.Enabled = false;
                nudRange.Enabled = false;
            }
        }

        public void GetParms(out structRefLevel st)
        {
            st.bFixedRange = cbFixed.Checked;
            st.dRefLevel = Convert.ToDouble(nudRefLevel.Value);
            st.dRange = Convert.ToDouble(nudRange.Value);
        }

        public bool IsFixed()
        {
            return cbFixed.Checked;
        }

        public double GetRefLevel()
        {
            return Convert.ToDouble(nudRefLevel.Value);
        }

        public double GetRange()
        {
            return Convert.ToDouble(nudRange.Value);
        }

        public string GetInfo()
        {
            string[] strs = new string[3];
            strs[0] = cbFixed.Checked ? "true" : "false";
            strs[1] = nudRefLevel.Value.ToString();
            strs[2] = nudRange.Value.ToString();
            return String.Join(",", strs);
        }

        public void SetInfo(string str)
        {
            string[] strs = str.Split(',');
            if( strs[0] == "true" )
                cbFixed.Checked = true;
            else
                cbFixed.Checked = false;

            nudRefLevel.Value = Convert.ToDecimal( strs[1] );
            nudRange.Value = Convert.ToDecimal( strs[2]);
        }

        public void SetInfo(structRefLevel st)
        {
            SetInfo(st.dRefLevel, st.dRange, st.bFixedRange);
        }

        public void SetInfo(double dRefLevel, double dRange, bool dFixed)
        {
            try
            {
                nudRefLevel.Value = Convert.ToDecimal(dRefLevel);
                cbFixed.Checked = dFixed;
                nudRange.Value = Convert.ToDecimal(dRange);
            }
            catch
            {
            }
        }
    }
}
