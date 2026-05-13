using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Resources;
using System.Collections;
using System.IO;

namespace LFILAB
{
    public partial class LoginForm : Form
    {
        private int m_pwdStatus = 0; // 0 for login;  1 for changing pwd
        private string m_strUser = "";
        private int m_iUserID = 0;
        public static int m_iLevel = -1;
        private bool m_bChangePassword = false;
        private MainForm m_mf;

        string[] strManagePassword = new string[2] { "Manage Password", "管理密码"};
        string[] strUserName = new string[2] { "User Account", "用户账号"};
        string[] strChangePwd = new string[2] { "Change password", "修改密码"};
        string[] strLoginPwd = new string[2] { "Login password", "登录密码"};
        string[] strSetPwd = new string[2] {"Set password", "设置密码"};
        string[] strCurrentPwd = new string[2] {"Current password", "当前密码"};
        string[] strPwdNotMatch = new string[2] { "Password not match", "密码不匹配"};
        string[] strSystem = new string[2] { "System", "系统"};
        string[] strPwdApply = new string[2] { "Passwrod applied", "密码生效"};
        string[] strPwdShort = new string[2] { "Passwrod too short", "密码长度不足" };
        string[] strWrongPwd = new string[2] { "Wrong password", "密码错误"};


        public LoginForm(MainForm mf)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            m_mf = mf;
        }

        string m_strFileName;
        public LoginForm(string fileName , bool bChangePassword, MainForm mf)
        {
            InitializeComponent();
            m_strFileName = fileName;
            m_bChangePassword = bChangePassword;
            m_mf = mf;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            SimpleTable stbl = new SimpleTable(3);
            StreamReader sr = new StreamReader(m_strFileName);
            string text = sr.ReadLine();
            while (text != null)
            {
                string[] strs = text.Split(',');
                stbl.AddRow(strs);
                text = sr.ReadLine();
            }
            sr.Close();

            comboBoxAccount.Items.Clear();
            for (int i = 0; i < stbl.RowCount; i++)
            {
                comboBoxAccount.Items.Add(stbl.GetValue(i, 0).ToString());
            }
            if (m_bChangePassword)
            {

                btnOK.Visible = false;
                btnChangePwd_Click(null, null);
                if (MainForm.iLan == 1)
                    this.Text = "密码管理";
                else
                    this.Text = "Password Magagement";
                tbPwd.TabIndex = 2;
                tbNewPwd.TabIndex = 3;
                tbRePwd.TabIndex = 4;
                btnChangePwd.TabIndex = 5;
                btnCancel.TabIndex = 7;
            }
            else
            {
                if (stbl.RowCount > 0)
                {
                    comboBoxAccount.SelectedIndex = 0;
                }
                this.AcceptButton = btnOK;
                btnChangePwd.Visible = false;
                panelNewPwd.Visible = false;
                panelRePwd.Visible = false;
            }
            btnChangePwd.Text = strChangePwd[MainForm.iLan];
            lbPassword.Text = strLoginPwd[MainForm.iLan];
            label1.Text = strUserName[MainForm.iLan];
        }

        public string LoginUser
        {
            get
            {
                return m_strUser;
            }
        }

        public int LoginUserID
        {
            get
            {
                return m_iUserID;
            }
        }

        public int LoginUserLevel
        {
            get
            {
                return m_iLevel;
            }
        }

        private void btnChangePwd_Click(object sender, EventArgs e)
        {
            if (m_pwdStatus == 0)
            {
                btnChangePwd.Text = strSetPwd[MainForm.iLan];
                panelNewPwd.Visible = true;
                panelRePwd.Visible = true;
                lbPassword.Text = strCurrentPwd[MainForm.iLan];
                m_pwdStatus = 1;
            }
            else if (m_pwdStatus == 1)
            {
                int iID = 0;
                /*
                OleDbCommand cmd = new OleDbCommand("SELECT ID FROM ACCOUNTUSERS WHERE ACCOUNTNAME='"+comboBoxAccount.Text+"' AND ACCOUNTPASSWORD='"+tbPwd+"'", m_Conn);
                OleDbDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    // MsgBox Wrong Pwd
                    MessageBox.Show(rm.GetString("AccountNotExistString"), rm.GetString("SystemString"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    iID = reader.GetInt16(0);
                }
                reader.Close();
                 */
                StreamReader sr = new StreamReader(m_strFileName);
                string text = sr.ReadLine();
                SimpleTable stbl = new SimpleTable(3);
                while (text != null)
                {
                    string[] strs = text.Split(',');
                    stbl.AddRow(strs);
                    text = sr.ReadLine();
                }
                sr.Close();

                if (comboBoxAccount.SelectedIndex >= 0)
                {
                }
                if (!tbNewPwd.Text.Equals(tbRePwd.Text))
                {
                    MessageBox.Show(strPwdNotMatch[MainForm.iLan], strSystem[MainForm.iLan], MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (tbNewPwd.Text.Length >= 6)
                {
                    for (int i = 0; i < stbl.RowCount; i++)
                    {
                        string username = stbl.GetValue(i, 0).ToString();
                        if (username == comboBoxAccount.Text)
                        {
                            stbl.SetValue(i, 1, tbNewPwd.Text);
                        }
                    }

                    StreamWriter sw = new StreamWriter(m_strFileName);
                    for (int i = 0; i < stbl.RowCount; i++)
                    {
                        object[] objects = stbl.GetRow(i);
                        string[] strs = new string[objects.Length];
                        for (int j = 0; j < objects.Length; j++)
                        {
                            strs[j] = objects[j].ToString();
                        }
                        sw.WriteLine(String.Join(",", strs));
                    }
                    sw.Close();

                    m_pwdStatus = 0;
                    //panelNewPwd.Visible = false;
                    //panelRePwd.Visible = false;
                    //lbPassword.Text = rm.GetString("PasswordNullString");
                    MessageBox.Show( strPwdApply[MainForm.iLan], strSystem[MainForm.iLan], MessageBoxButtons.OK);
                    this.Dispose();
                }
                else
                {
                    MessageBox.Show( strPwdShort[MainForm.iLan], strSystem[MainForm.iLan], MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (m_pwdStatus == 1)
            {
                panelNewPwd.Visible = false;
                panelRePwd.Visible = false;
                lbPassword.Text = "Password :";
                m_pwdStatus = 0;
            }
            else if (m_pwdStatus == 0)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Dispose();
                m_mf.AppExit();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {           
            bool bMatch = false;
            int iLevel = -1;
            int iID = -1;

            StreamReader sr = new StreamReader(m_strFileName);
            ArrayList al = new ArrayList();
            string text = sr.ReadLine();
            while (text != null)
            {
                al.Add(text);
                text = sr.ReadLine();
            }
            sr.Close();

            for (int i = 0; i < al.Count; i++)
            {
                string[] strs = ((string)al[i]).Split(',');
                if (strs[0] == comboBoxAccount.Text)
                {
                    iLevel = Convert.ToInt32(strs[2]);
                    bMatch = true;
                    break;
                }
            }

            if (!bMatch)
            {
                string msg = "Account not exist";
                string msg1 = "System Alert";
                if (MainForm.iLan == 1)
                {
                    msg = "账户不存在";
                    msg1 = "系统提示";
                }
                MessageBox.Show(msg, msg1, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                bMatch = false;
                for (int i = 0; i < al.Count; i++)
                {
                    string[] strs = ((string)al[i]).Split(',');
                    if ((strs[0] == comboBoxAccount.Text) && (strs[1] == tbPwd.Text))
                    {
                        iLevel = Convert.ToInt32(strs[2]);
                        bMatch = true;
                        break;
                    }
                }

                if (!bMatch)
                {
                    MessageBox.Show(strWrongPwd[MainForm.iLan]);
                    return;
                }
                m_strUser = comboBoxAccount.Text;
                m_iUserID = iID;
                m_iLevel = iLevel;
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}