using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace LFILAB
{
    public partial class ShowImageForm : Form
    {
        public ShowImageForm( string path )
        {
            InitializeComponent();

            if (File.Exists(path))
            {
                Image img = Image.FromFile(path);
                pictureBox1.BackgroundImage = img;
            }
        }
    }
}