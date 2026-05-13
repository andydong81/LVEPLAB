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
    public partial class AccountForm : Form
    {
        string m_strFileName;

        public AccountForm( string fileName )
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            m_strFileName = fileName;

            dataGridView1.Rows.Clear();
            StreamReader sr = new StreamReader(fileName);
            string text = sr.ReadLine();
            while (text != null)
            {
                string[] strs = text.Split(',');
                string username = strs[0];
                int level = Convert.ToInt32(strs[2]);
                dataGridView1.Rows.Add(username, GetLevelString(level));
                text = sr.ReadLine();
            }
            sr.Close();
        }

        private void btnAddUser_Click(object sender, EventArgs e) // Add
        {
            string pass1 = tbPassword.Text.ToString();
            string pass2 = tbVerifyPassword.Text.ToString();

            if( (pass1.Length < 6) || (pass2.Length < 6) )
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("密码长度至少为6个字符");
                else
                    MessageBox.Show( "Password length should be at lease 6 charactors!");
                return;
            }

            if (String.Compare(pass1, pass2) != 0)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("密码不匹配");
                else
                    MessageBox.Show("Password not match!");
                return;
            }

            if( tbUserName.Text .ToString().Length < 1 )
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("无效的用户");
                else
                    MessageBox.Show("Invalid user");
                return;
            }

            for( int i = 0; i < dataGridView1.Rows.Count; i ++ )
            {
                if( dataGridView1.Rows[i].Cells[0].Value.ToString().CompareTo( tbUserName.Text.ToString()) == 0 )
                {
                    if (MainForm.iLan == 1)
                        MessageBox.Show("用户已存在");
                    else
                        MessageBox.Show("User already exists");
                    return;
                }
            }

            string strName = tbUserName.Text.ToString();
            int iLevel = GetLevel(comboBox1.Text);
            if (iLevel <= MainForm.currentUserLevel)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("您没有添加用户的权限");
                else
                    MessageBox.Show("You dont have th right to add account");
                return;
            }

            string strPass = tbPassword.Text;
            StreamWriter sw = new StreamWriter(m_strFileName, true);
            sw.WriteLine(strName + "," + strPass + "," + iLevel.ToString());
            sw.Close();

            dataGridView1.Rows.Add( strName, (iLevel ==1) ? "NORMAL" : "ADMIN" );
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e) // Remove Users
        {
            string strUser = "";

            int iLevel = GetLevel(comboBox1.Text);
            if (iLevel <= MainForm.currentUserLevel)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("您没有删除用户的权限");
                else
                    MessageBox.Show( "You don't have th right to delete users");
                return;
            }

            for( int i = 0; i < dataGridView1.Rows.Count; i ++ )
            {
                if( dataGridView1.Rows[i].Selected )
                {
                    strUser = dataGridView1.Rows[i].Cells[0].Value.ToString();
                    dataGridView1.Rows.RemoveAt( i );
                    break;
                }
            }

            StreamReader sr = new StreamReader(m_strFileName);
            ArrayList al = new ArrayList();
            string text = sr.ReadLine();
            while (text != null)
            {
                al.Add(text);
                text = sr.ReadLine();
            }
            sr.Close();

            for (int j = al.Count - 1; j >= 0; j--)
            {
                text = (string)al[j];
                if (text.StartsWith(strUser + ","))
                {
                    al.RemoveAt(j);
                }
            }
            File.Delete(m_strFileName);
            StreamWriter sw = new StreamWriter(m_strFileName, false);
            for (int i = 0; i < al.Count; i++)
            {
                sw.WriteLine((string)al[i]);
            }
            sw.Close();
        }

        private int GetLevel(string text)
        {
            if (text == "ADMIN")
                return 0;
            else
                return 1;
        }

        private string GetLevelString(int level)
        {
            if (level == 1)
                return "NORMAL";
            else
                return "ADMIN";
        }
    }
}