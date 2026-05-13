using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.WaveForms
{
    public partial class ReportDialog : Form
    {
        public ReportDialog()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        public void GetData(ref structReportHeader st)
        {
            st.strProductName = tbProductName.Text;
            st.strTestingLocation = tbTestingLocation.Text;
            st.strStartDate = tbStartDate.Text;
            st.strEndDate = tbEndDate.Text;
            st.strTempr1 = nudTempr1.Value.ToString();
            st.strTempr2 = nudTempr2.Value.ToString();
            st.strHumidity1 = nudHumidity1.Value.ToString();
            st.strHumidity2 = nudHumidity2.Value.ToString();
        }
    }
}