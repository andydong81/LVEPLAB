using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;

namespace LFILAB
{
    public partial class OpenDeviceForm : Form
    {
        string m_strRootDir;
        string m_strCurDir;
        string m_strSuffix;
        ArrayList m_alSubDirName;
        public string m_strSelectedFile = "";
        public string m_strTmplName = "";
        public string m_strName = "";

        public OpenDeviceForm(string strRootDir, string strTmplName, string strSuffix, ArrayList alSubDirNames )
        {
            InitializeComponent();
            this.ShowInTaskbar = false;

            m_strRootDir = strRootDir;
            m_strSuffix = strSuffix;

            m_alSubDirName = (ArrayList)alSubDirNames.Clone();

            string[] strs = strTmplName.Split( '\\' );
            int iIndex = 0;
            bool bFound = false;
            for( int i = strs.Length-1; i >= 0 ; i -- )
            {
                m_strCurDir = strRootDir;
                for( int j = 0; j <= i; j ++ )
                {
                    m_strCurDir += "\\";
                    m_strCurDir += strs[j];
                }
                if (Directory.Exists(m_strCurDir))
                {
                    iIndex = i;
                    bFound = true;
                    break;
                }
            }

            if( !bFound )
                m_strCurDir = strRootDir;

            string strFileName = strs[iIndex];

            m_strCurDir = m_strCurDir.TrimEnd("\\".ToCharArray());
            BuildListView();
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                if (listView1.Items[i].StateImageIndex == 0)
                    continue;

                if (listView1.Items[i].Text == strFileName)
                {
                    listView1.Items[i].Selected = true;
                    break;
                }
            }
        }

        private void Sort(ArrayList al)
        {
            for( int i = 0; i < al.Count; i ++ )
            {
                for( int j = i+1; j < al.Count; j ++ )
                {
                    if( string.Compare( (string)al[i], (string)al[j] ) > 0 )
                    {
                        string strTmp = (string)al[i];
                        al[i] = al[j];
                        al[j] = strTmp;
                    }
                }
            }
        }

        private bool ValidDirName(string str)
        {
            bool bValid = false;
            for (int i = 0; i < m_alSubDirName.Count; i++)
            {
                if (((string)m_alSubDirName[i]).ToUpper() == str.ToUpper() )
                {
                    bValid = true;
                    break;
                }
            }
            return bValid;
        }

        private void BuildListView()
        {
            ArrayList al = new ArrayList();
            if( m_strCurDir == m_strRootDir )
                btnUp.Enabled = false;
            else
                btnUp.Enabled = true;

            lblPath.Text = m_strCurDir;
            DirectoryInfo rootDirInfo = new DirectoryInfo(m_strCurDir);
            DirectoryInfo[] dirInfo = rootDirInfo.GetDirectories();
            listView1.Items.Clear();
            al.Clear();
            foreach( DirectoryInfo dir in dirInfo )
            {
                al.Add( dir.Name );
            }
            if (m_strCurDir == m_strRootDir)
            {
                for (int i = al.Count - 1; i >= 0; i--)
                {
                    if( !ValidDirName(al[i].ToString() ) )
                        al.RemoveAt( i );
                }
            }
            Sort( al );
            for (int i = 0; i < al.Count; i++)
            {
                listView1.Items.Add((string)al[i], 0);
                listView1.Items[i].StateImageIndex = 0;
            }

            al.Clear();
            FileInfo[] fileInfo = rootDirInfo.GetFiles();
            foreach (FileInfo file in fileInfo)
            {
                if (file.Name.EndsWith(m_strSuffix))
                {
                    al.Add( TrimEnd( file.Name, m_strSuffix) );
                }
            }
            Sort( al );
            for (int i = 0; i < al.Count; i++)
            {
                listView1.Items.Add((string)al[i], 1);
                listView1.Items[listView1.Items.Count - 1].StateImageIndex = 1;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count != 1)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("ÇëÑ¡ÔñÒ»Ïî");
                else
                    MessageBox.Show("Please Select One Item");
                return;
            }

            SelectAction(lviSelected);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            if (!btnUp.Enabled)
                return;

            string[] strs = m_strCurDir.Split( '\\' );
            m_strCurDir = "";
            for (int i = 0; i < strs.Length - 1; i++)
            {
                if (m_strCurDir != "")
                    m_strCurDir += "\\";
                m_strCurDir += strs[i];
            }

            if (m_strCurDir == m_strRootDir)
                btnUp.Enabled = false;
            else
                btnUp.Enabled = true;

            BuildListView();
        }

        private void SelectAction(ListViewItem lvi)
        {
            int iIndex = lvi.StateImageIndex;
            switch (iIndex)
            {
                case 0:
                    m_strCurDir = m_strCurDir + "\\" + lvi.Text;
                    BuildListView();
                    break;

                case 1:
                    m_strSelectedFile = m_strCurDir + "\\" + lvi.Text + m_strSuffix;
                    m_strTmplName = TrimStart(m_strSelectedFile, m_strRootDir);
                    m_strTmplName = m_strTmplName.TrimStart("\\".ToCharArray());
                    m_strTmplName = TrimEnd(m_strTmplName, m_strSuffix);
                    this.DialogResult = DialogResult.OK;
                    break;

                default:
                    break;
            }
        }

        private string TrimEnd(string strSrc, string strTrim)
        {
            string strNew = "";

            for (int i = 0; i < strSrc.Length - strTrim.Length; i++)
                strNew += strSrc[i].ToString();

            return strNew;
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo info = listView1.HitTest(e.X, e.Y);
            if (info.Item != null)
            {
                SelectAction(info.Item);
            }
        }

        private string TrimStart(string str, string strStart)
        {
            int iTrims = strStart.Length;
            string newStr = "";

            for (int i = iTrims; i < str.Length; i++)
                newStr += str[i].ToString();

            return newStr;
        }

        ListViewItem lviSelected = null;
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 1)
                lviSelected = listView1.SelectedItems[0];
        }

        private void listView1_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
        {
            e.Item.ToolTipText = e.Item.Text;
        }
    }
}