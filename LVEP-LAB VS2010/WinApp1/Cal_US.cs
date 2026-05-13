using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class Cal_US : UserControl
    {
        public Cal_US()
        {
            InitializeComponent();
        }

        public void SetVoltageRange(double dRange)
        {
            nudVoltageRange.Value = Convert.ToDecimal(dRange);
        }

        public void SetParms(structOscCalParms st)
        {
            cbxTriggerType.Text = st.strTriggerType;
            cbxTriggerMode.Text = st.strTriggerMode;
            cbxTriggerSource.Text = st.strTriggerSource;
            nudTriggerLevel.Value = Convert.ToDecimal(st.dTriggerLevel);
            nudTimeRange.Value = Convert.ToDecimal(st.dTimeRange);
            nudProbeScale.Value = Convert.ToDecimal(st.dProbeScale);
            cbxCoupleMode.Text = st.strCoupleMode;
        }

        public void GetParms(ref structOscCalParms st)
        {
            st.strTriggerType = cbxTriggerType.Text;
            st.strTriggerMode = cbxTriggerMode.Text;
            st.strTriggerSource = cbxTriggerSource.Text;
            st.dTriggerLevel = Convert.ToDouble(nudTriggerLevel.Value);
            st.dTimeRange = Convert.ToDouble(nudTimeRange.Value);
            st.dProbeScale = Convert.ToDouble(nudProbeScale.Value);
            st.dVoltageRange = Convert.ToDouble(nudVoltageRange.Value);
            st.strCoupleMode = cbxCoupleMode.Text;
        }
    }
}
