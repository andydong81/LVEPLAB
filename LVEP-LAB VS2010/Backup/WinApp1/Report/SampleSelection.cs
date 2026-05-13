using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace LFILAB
{
    public partial class SampleSelection : Form
    {
        SimpleTable stblSampleInfo;

        public SampleSelection(SimpleTable stbl)
        {
            InitializeComponent();

            stblSampleInfo = stbl;

            for( int i = 0; i < stblSampleInfo.RowCount; i ++ )
            {
                string operationMode = Convert.ToString( stblSampleInfo.GetValue(i, 0));
                if( !IncludedIn( operationMode, cbxOperationMode ))
                {
                    cbxOperationMode.Items.Add(operationMode);
                }
            }
            cbxOperationMode.SelectedIndex = 0;
        }

        private bool IncludedIn(string mode, ComboBox cbx)
        {
            for (int i = 0; i < cbx.Items.Count; i++)
            {
                if (cbx.Items[i].ToString() == mode)
                    return true;
            }

            return false;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            bool bSelected = false;
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (Convert.ToBoolean( dataGridView1.Rows[i].Cells[0].Value ))
                {
                    bSelected = true;
                    break;
                }
            }
            if (!bSelected)
            {
                MessageBox.Show("Please select interface");
                return;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateInterfaces();
        }

        public structSampleInfo GetSampleInfo()
        {
            structSampleInfo st = new structSampleInfo();
            st.strOperationMode = cbxOperationMode.Text;
            st.strSampleID = cbxSampleID.Text;
            ArrayList al = new ArrayList();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (Convert.ToBoolean(dataGridView1.Rows[i].Cells[0].Value))
                {
                    al.Add(dataGridView1.Rows[i].Cells[1].Value.ToString());
                }
            }
            string[] strs = new string[al.Count];
            for (int i = 0; i < strs.Length; i++)
            {
                strs[i] = (string)al[i];
            }
            st.strTestInterfaces = String.Join("|", strs);
            st.strRequiredStatus = cbxRequiredStatus.Text;
            return st;
        }

        private void cbxOperationMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mode = cbxOperationMode.Text;
            cbxSampleID.Items.Clear();

            for (int i = 0; i < stblSampleInfo.RowCount; i++)
            {
                if (stblSampleInfo.GetValue(i, 0).ToString() == mode)
                {
                    string id = stblSampleInfo.GetValue(i, 1).ToString();
                    if (!IncludedIn(id, cbxSampleID))
                    {
                        cbxSampleID.Items.Add(id);
                    }
                }
            }

            cbxSampleID.SelectedIndex = 0;
        }

        private void cbxSampleID_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateInterfaces();
        }

        private void UpdateInterfaces()
        {
            dataGridView1.Rows.Clear();

            for (int i = 0; i < stblSampleInfo.RowCount; i++)
            {
                string mode = stblSampleInfo.GetValue(i, 0).ToString();
                string id = stblSampleInfo.GetValue(i, 1).ToString();
                string intf = stblSampleInfo.GetValue(i, 2).ToString();

                if (mode == cbxOperationMode.Text
                    && id == cbxSampleID.Text)
                {
                    dataGridView1.Rows.Add(false, intf);
                }
            }
        }

    }
}