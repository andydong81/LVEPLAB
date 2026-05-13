using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class ShowImageDialog : Form
    {
        public ShowImageDialog( string strFileName)
        {
            InitializeComponent();

            Image img = Image.FromFile(strFileName);
            pictureBox1.Image = img;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }
    }
}
