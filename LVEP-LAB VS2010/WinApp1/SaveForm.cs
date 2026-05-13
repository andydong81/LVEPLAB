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
    public partial class SaveForm : Form
    {
        string m_strRootDir;
        string m_strCurDir;
        string m_strSuffix;
        public string m_strSavedFullFileName = "";
        public string m_strSavedTmplName = "";
        TreeNode tnRoot = null;
        bool bSave = false;

        public SaveForm(TreeView tv, string strRootDir, string strTmplName, string strSuffix, bool b)
        {
            bSave = true;

            InitParms(tv, strRootDir, strTmplName, strSuffix);
        }

        public SaveForm( TreeView tv, string strRootDir, string strTmplName, string strSuffix )
        {
            InitParms(tv, strRootDir, strTmplName, strSuffix);
        }

        private void InitParms(TreeView tv, string strRootDir, string strTmplName, string strSuffix)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;

            m_strRootDir = strRootDir;
            m_strCurDir = strRootDir + "\\" + Utils.GetDir(strTmplName);
            m_strSuffix = strSuffix;
            tbFileName.Text = Utils.GetLastSeg(strTmplName);

            string str = TrimStart(strRootDir, MainForm.m_DataDir + "\\");
            string[] strs = str.Split('\\');
            ArrayList al = new ArrayList();
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i] != "")
                    al.Add(strs[i]);
            }
            strs = new string[al.Count];
            for (int i = 0; i < al.Count; i++)
            {
                strs[i] = (string)al[i];
            }

            for (int i = 0; i < tv.Nodes.Count; i++)
            {
                if (tv.Nodes[i].Name == strs[0])
                {
                    tnRoot = tv.Nodes[i];
                    break;
                }
            }

            if (tnRoot == null)
                return;

            for (int i = 1; i < strs.Length; i++)
            {
                bool bFound = false;
                for (int j = 0; j < tnRoot.Nodes.Count; j++)
                {
                    if (tnRoot.Nodes[j].Name == strs[i])
                    {
                        bFound = true;
                        tnRoot = tnRoot.Nodes[j];
                        break;
                    }
                }
                if (!bFound)
                    return;
            }

            m_strCurDir = m_strCurDir.TrimEnd("\\".ToCharArray());
            BuildListView();
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                if (listView1.Items[i].StateImageIndex == 0)
                    continue;

                if (listView1.Items[i].Text == tbFileName.Text)
                    listView1.Items[i].Selected = true;
            }
        }

        private void Sort(ArrayList al)
        {
            for (int i = 0; i < al.Count; i++)
            {
                for (int j = i + 1; j < al.Count; j++)
                {
                    if (string.Compare((string)al[i], (string)al[j]) > 0)
                    {
                        string strTmp = (string)al[i];
                        al[i] = al[j];
                        al[j] = strTmp;
                    }
                }
            }
        }

        private string TrimEnd(string strSrc, string strEnd)
        {
            string str = "";
            for (int i = 0; i < strSrc.Length - strEnd.Length; i++)
            {
                str += strSrc[i].ToString();
            }
            return str;
        }

        private void BuildListView()
        {
            ArrayList al = new ArrayList();
            if (m_strCurDir == m_strRootDir)
                btnUp.Enabled = false;
            else
                btnUp.Enabled = true;

            lblPath.Text = m_strCurDir;
            DirectoryInfo rootDirInfo = new DirectoryInfo(m_strCurDir);
            FileInfo[] fileInfo = rootDirInfo.GetFiles();
            DirectoryInfo[] dirInfo = rootDirInfo.GetDirectories();
            listView1.Items.Clear();
            al.Clear();
            foreach (DirectoryInfo dir in dirInfo)
            {
                al.Add(dir.Name);
            }
            Sort(al);
            for (int i = 0; i < al.Count; i++)
            {
                listView1.Items.Add((string)al[i], 0);
                listView1.Items[i].StateImageIndex = 0;
            }

            al.Clear();
            foreach (FileInfo file in fileInfo)
            {
                if (file.Name.EndsWith(m_strSuffix))
                {
                    al.Add( TrimEnd( file.Name, m_strSuffix ) );
                }
            }
            Sort(al);
            for (int i = 0; i < al.Count; i++)
            {
                listView1.Items.Add((string)al[i], 1);
                listView1.Items[listView1.Items.Count - 1].StateImageIndex = 1;
            }
        }

        private void ViewFolder( ListViewItem lvi )
        {
            m_strCurDir = m_strCurDir.TrimEnd("\\".ToCharArray());
            int iIndex = lvi.StateImageIndex;
            if (iIndex == 0)  //Folder
            {
                m_strCurDir += "\\";
                m_strCurDir += lvi.Text;
                BuildListView();
            }
        }

        private void SaveFile( string fileName )
        {
            m_strCurDir = m_strCurDir.TrimEnd("\\".ToCharArray());
            m_strSavedFullFileName = m_strCurDir + "\\" + fileName + m_strSuffix;
            m_strSavedTmplName = TrimStart(m_strSavedFullFileName, m_strRootDir+"\\");
            m_strSavedTmplName = TrimEnd( m_strSavedTmplName, m_strSuffix);
        }

        private string TrimStart(string str, string strTrim)
        {
            int iTrimNum = strTrim.Length;
            string newStr = "";
            for (int i = iTrimNum; i < str.Length; i++)
            {
                newStr += str[i].ToString();
            }
            return newStr;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if ((LoginForm.m_iLevel > 0) && !bSave)
            {
                MessageBox.Show("You don't have enough rights");
                return;
            }

            if (tbFileName.Text == "")
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("请输入文件名");
                else
                    MessageBox.Show("Please Enter File Name");
                return;
            }
            SaveFile( tbFileName.Text );
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            if (!btnUp.Enabled)
                return;

            string[] strs = m_strCurDir.Split('\\');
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

        private void listView1_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.IsSelected)
            {
                if( e.Item.StateImageIndex != 0 )
                    tbFileName.Text = e.Item.Text;
            }
        }

        private void btnNewFolder_Click(object sender, EventArgs e)
        {
            ListViewItem lvi = new ListViewItem("");
            lvi.StateImageIndex = 0;
            listView1.Items.Insert(0, lvi);
            listView1.LabelEdit = true;
            lvi.BeginEdit();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if((listView1.SelectedItems.Count != 1) || (listView1.SelectedItems[0].StateImageIndex != 0))
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("请选择一个文件夹");
                else
                    MessageBox.Show("Please select one folder");
                return;
            }

            string strDir = m_strCurDir + "\\" + listView1.SelectedItems[0].Text;
            DirectoryInfo dirInfo = new DirectoryInfo(strDir);
            FileInfo[] fileInfo = dirInfo.GetFiles();
            DirectoryInfo[] dirInfo1 = dirInfo.GetDirectories();
            if ((fileInfo.Length > 0) || (dirInfo1.Length > 0))
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("目录" + strDir + "非空，无法删除");
                else
                    MessageBox.Show("Folder " + strDir + " cannot be removed because it is not empty");
                return;
            }

            Directory.Delete(strDir);
            DelTreeNode(strDir);
            BuildListView();
        }

        private void DelTreeNode(string str)
        {
            string[] strs = str.Split('\\');

            TreeNode tn = FindNode( strs);
            if (tn != null)
                tn.Remove();
        }

        private TreeNode FindNode(  string[] strs )
        {
            TreeNode tn = tnRoot;

            for (int i = 0; i < strs.Length; i++)
            {
                for (int j = 0; j < tn.Nodes.Count; j++)
                {
                    if (tn.Nodes[j].Name == strs[i])
                    {
                        tn = tn.Nodes[j];
                        break;
                    }
                }
            }
            return tn;
        }

        private void AddTreeNode(string strNodeText, bool bLeaf, int iImageIdx, int iSelectedImgeIdx)
        {
            string str = TrimStart(m_strCurDir, m_strRootDir);
            string[] strs = str.Split('\\');

            TreeNode tn = FindNode(strs);
            if (tn != null)
            {
                TreeNode tnNew = new TreeNode();
                tnNew.Name = tnNew.Text = strNodeText;
                if (bLeaf)
                    tnNew.Tag = "leaf";
                else
                    tnNew.Tag = "folder";

                tnNew.ImageIndex = iImageIdx;
                tnNew.SelectedImageIndex = iSelectedImgeIdx;
                tn.Nodes.Add(tnNew);
            }
        }

        private void listView1_AfterLabelEdit(object sender, LabelEditEventArgs e)
        {
            ListViewItem newlvi = listView1.Items[e.Item];
            listView1.LabelEdit = false;
            string newLabel = e.Label;
            bool bDuplicated = false;
            for (int i = 1; i < listView1.Items.Count; i++)
            {
                ListViewItem lvi = listView1.Items[i];
                if ((lvi.StateImageIndex == 0) && (lvi.Text == newLabel))
                {
                    bDuplicated = true;
                    break;
                }
            }
            if (bDuplicated)
            {
                newlvi.Remove();
                if (MainForm.iLan == 1)
                    MessageBox.Show("文件夹重名");
                else
                    MessageBox.Show("Duplicated Folder Name");
                return;
            }
            m_strCurDir = m_strCurDir.TrimEnd("\\".ToCharArray());
            Directory.CreateDirectory(m_strCurDir + "\\" + newLabel);
            AddTreeNode(newLabel, false, 0, 1);
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo info = listView1.HitTest(e.X, e.Y);
            if (info.Item != null)
            {
                ListViewItem lvi = info.Item;
                if (info.Item.StateImageIndex == 0)
                    ViewFolder(lvi);
            }
        }

        private void listView1_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
        {
            e.Item.ToolTipText = e.Item.Text;
        }

    }
}