using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class UnitDialogForm : Form
    {
        public UnitDialogForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        public string GetUnit()
        {
            return cbxUnit.Text;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}