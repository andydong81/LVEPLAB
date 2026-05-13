using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Text;
using System.IO;
using System.Resources;
using System.Windows.Forms;
using System.Xml;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Principal;

namespace LFILAB
{
    public partial class CoverForm : Form
    {
        private bool GetAdminRights()
        {
            return true;

#if false
            if (IsXP())
                return true;
            WindowsPrincipal pricipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
            bool hasAdministrativeRight = pricipal.IsInRole(WindowsBuiltInRole.Administrator);
            return hasAdministrativeRight;
#endif
        }

        private void RunElevated()
        {
            ProcessStartInfo processInfo = new ProcessStartInfo();
            processInfo.Verb = "runas";
            processInfo.FileName = Directory.GetCurrentDirectory() + "\\LFILAB.exe";
            try
            {
                Process.Start(processInfo);
            }
            catch (Win32Exception)
            {
                //Do nothing. Probably the user canceled the UAC window
            }
        }

#if false
        System.OperatingSystem osInfo;
        System.PlatformID platformID;
        int versionMajor;
        int versionMinor;
#endif

        public CoverForm()
        {
#if false
            //获取系统信息
            osInfo = System.Environment.OSVersion;
            //获取操作系统ID
            platformID = osInfo.Platform;
            //获取主版本号
            versionMajor = osInfo.Version.Major;
            //获取副版本号
            versionMinor = osInfo.Version.Minor;
#endif
            this.ShowInTaskbar = false;
            bool bWriteUserFile = false;
            string userfile = Directory.GetCurrentDirectory() + "\\UserDir.txt";
            if (!File.Exists(userfile))
                bWriteUserFile = true;
            else
            {
                StreamReader sr = new StreamReader(userfile);
                string temp = sr.ReadLine();
                sr.Close();
                if (temp == null)
                    bWriteUserFile = true;
            }

            if (bWriteUserFile)
            {
                if (!GetAdminRights())
                {
                    //MessageBox.Show("Administrator rights needed");
                    RunElevated();
                    System.Windows.Forms.Application.Exit();
                    this.Dispose();
                }
                else
                {
                    StartupForm sf = new StartupForm(userfile);
                    if (sf.ShowDialog() == DialogResult.OK)
                    {
                        InitializeComponent();
                    }
                }
            }
            else
            {
                InitializeComponent();
            }
        }

        private void CopyFolder(string from, string to)
        {
            if (!Directory.Exists(to))
                Directory.CreateDirectory(to);

            // 子文件夹
            foreach (string sub in Directory.GetDirectories(from))
                CopyFolder(sub + "\\", to + Path.GetFileName(sub) + "\\");

            // 文件
            foreach (string file in Directory.GetFiles(from))
                File.Copy(file, to + Path.GetFileName(file), true);
        }

        private void CoverForm_Load(object sender, EventArgs e)
        {
            /*if (!Directory.Exists(MainForm.m_DataDir + "\\DataBase") )
            {
                Directory.CreateDirectory(MainForm.m_DataDir + "\\DataBase");
            }
            if( !File.Exists(MainForm.m_DataDir + "\\DataBase\\EMILAB.mdb") )
            {
                File.Copy( MainForm.m_WorkDir + "\\DataBase\\EMILAB.mdb", MainForm.m_DataDir + "\\DataBase\\EMILAB.mdb" );
            }*/
            /*if (!Directory.Exists(MainForm.m_DataDir + "\\Data"))
            {
                Directory.CreateDirectory(MainForm.m_DataDir + "\\Data");
            }*/
            /*if (!File.Exists(MainForm.m_DataDir + "\\Data\\EMILAB.mdb"))
            {
                File.Copy(MainForm.m_WorkDir + "\\Data\\EMILAB.mdb", MainForm.m_DataDir + "\\Data\\EMILAB.mdb");
            }*/

            /*if (!Directory.Exists(MainForm.m_DataDir + "\\Limits"))
            {
                CopyFolder(MainForm.m_WorkDir + "\\Limits", MainForm.m_DataDir + "\\Limits" );
            }
            if( !Directory.Exists(MainForm.m_DataDir + "\\Transducer") )
            {
                CopyFolder(MainForm.m_WorkDir + "\\Transducer", MainForm.m_DataDir + "\\Transducer" );
            }
            if( !Directory.Exists(MainForm.m_DataDir + "\\PathLoss") )
            {
                CopyFolder(MainForm.m_WorkDir + "\\PathLoss", MainForm.m_DataDir + "\\PathLoss" );
            }*/
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            this.Hide();
            MainForm mainFrm = new MainForm();
            mainFrm.Show();
            return;
        }

#if false
        private bool IsXP()
        {
            if ((platformID == PlatformID.Win32NT) && (versionMajor == 5) && (versionMinor == 1))
                return true;

            return false;
        }
#endif
    }
}

/* Windows操作系统的版本号一览
操作系统	 PlatformID	 主版本号	 副版本号
 Windows95	 1	 4	 0
 Windows98	 1	 4	 10
 WindowsMe	 1	 4	 90
 WindowsNT3.5	 2	 3	 0
 WindowsNT4.0	 2	 4	 0
 Windows2000	 2	 5	 0
 WindowsXP	 2	 5	 1
 Windows2003	 2	 5	 2
 WindowsVista	 2	 6	 0
 Windows7	 2	 6	 1
 Windows8	 */