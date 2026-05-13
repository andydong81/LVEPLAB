using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class ShutDownForm : Form
    {
        public ShutDownForm()
        {
            InitializeComponent();
        }

        MainForm m_mf;
        bool bManualFinal = false;
        public ShutDownForm(MainForm mf )
        {
            InitializeComponent();
            m_mf = mf;
        }

        public void SetManualFinal( bool b )
        {
            bManualFinal = b;
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Drivers.alDev.Count; i++)
            {
                structDevDrv stDevDrv = (structDevDrv)Drivers.alDev[i];
                if( stDevDrv.strDevTypeName == MainForm.strSignalGeneratorName )
                {
                    try
                    {
                        stDevDrv.sgIf.PowerOff();
                        stDevDrv.sgIf.PowerOff_Port2();
                        stDevDrv.sgIf.Initialize();
                    }
                    catch
                    {
                    }
                }
            }
            // m_mf.AddLogInfo();
            m_mf.AppExit();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            if (bManualFinal)
            {
                m_mf.LayoutMdi(MdiLayout.TileHorizontal);
            }
            this.Dispose();
        }
    }
}