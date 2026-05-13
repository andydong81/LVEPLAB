using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.IO;

namespace LFILAB
{
    public partial class StartupForm : Form
    {
        string m_userfile = "";
        public StartupForm( string file )
        {
            InitializeComponent();
            cbxLang.Items.Add("简体中文");
            cbxLang.Items.Add("English");
            string lang = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;
            if (lang == "zh-CN")
                cbxLang.Text = "简体中文";
            else
                cbxLang.Text = "English";
            m_userfile = file;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                tbPath.Text = fbd.SelectedPath;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                StreamWriter sw = new StreamWriter(m_userfile, false);
                sw.WriteLine(tbPath.Text);
                if (cbxLang.Text == "简体中文")
                    sw.WriteLine("zh-CN");
                else
                    sw.WriteLine("EN");
                sw.Close();
                this.DialogResult = DialogResult.OK;
            }
            catch
            {
                MessageBox.Show("You need administrator rights");
                System.Windows.Forms.Application.Exit();
                return;
            }
        }
    }
}