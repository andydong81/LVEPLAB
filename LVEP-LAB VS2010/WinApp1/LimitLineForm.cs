using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    public partial class LimitLineForm : Form
    {
        string m_sUnit;
        TreeView m_tv;
        string m_Dir;
        MainForm m_mf;
        Chart chart;
        string strRootName = "System";
        public LimitLineForm(MainForm mf, TreeView tv)
        {
            InitializeComponent();
            chart = new Chart();
            this.panel2.Controls.Add(chart);
            chart.Dock = DockStyle.Fill;

            this.ShowInTaskbar = false;
            this.MdiParent = mf;
            mf.AddControl(this);

            m_mf = mf;
            m_tv = tv;
            m_Dir = MainForm.strLimitDir;

            TreeNode tnRoot = Utils.GetNode(m_tv, strRootName, MainForm.strLimitName);
            tnRoot.Nodes.Clear();
            Utils.BuildNodes(tnRoot, MainForm.strLimitDir, MainForm.strLimitSuffix, MainForm.GetImageIndex(MainForm.strLimitName));

            dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.SortCompare += new DataGridViewSortCompareEventHandler(
                          this.DataGridView1_SortCompare);
        }

        private void DataGridView1_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
        {
            if (e.Column.Index == 0)
            {
                double dResult = Convert.ToDouble(e.CellValue1) - Convert.ToDouble(e.CellValue2);
                if (dResult > 0)
                    e.SortResult = 1;
                else
                    e.SortResult = -1;
            }
            //否则，按字符串比较
            /*else
            {
                e.SortResult = System.string.Compare(Convert.ToString(e.CellValue1), Convert.ToString(e.CellValue2));
            }
           
            // 如果发现两行相同，则按学号排序  
            if (e.SortResult == 0 && e.Column.Name != "学号")
            {
                e.SortResult = Convert.ToInt32(DataGridView1.Rows[e.RowIndex1].Cells["学号"].Value.ToString()) -
                        Convert.ToInt32(DataGridView1.Rows[e.RowIndex2].Cells["学号"].Value.ToString());
            }*/
            e.Handled = true;
        }

        public void New(TreeNode tn)
        {
            if (tn == null)
                return;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            TreeNode tnRoot = Utils.GetNode(m_tv, strRootName, MainForm.strLimitName);
            tbPath.Text = Utils.GetTmplName(tnRoot, tn);
            dataGridView1.Rows.Clear();
            chart.ClearLines();
        }

        public void View(TreeNode tn)
        {
            Edit(tn);
            btnSave.Enabled = false;
        }

        public void View(string tmplName)
        {
            string strFileName;
            if (Utils.IsFullPath(tmplName))
                strFileName = tmplName;
            else
                strFileName = MainForm.strLimitDir + "\\" + tmplName + MainForm.strLimitSuffix;

            LoadLimitFile(strFileName);
            btnSave.Enabled = false;
            this.Show();
            this.Activate();
            m_mf.AddControl(this);
        }

        public void Edit(TreeNode tn)
        {
            if (tn == null)
            {
                MessageBox.Show("树节点无效");
                return;
            }

            TreeNode tnRoot = Utils.GetNode(m_tv, strRootName, MainForm.strLimitName);
            tbPath.Text = Utils.GetTmplName(tnRoot, tn);
            string fileName = MainForm.strLimitDir + "\\" + tbPath.Text + MainForm.strLimitSuffix;

            this.Show();
            this.Activate();
            m_mf.AddControl(this);

            LoadLimitFile(fileName);
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].Selected = false;
            }
            if (dataGridView1.Rows.Count > 0)
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Selected = true;

            UpdateChart();
        }

        public bool LoadLimitFile(string fileName)
        {
            if (!Utils.IsFullPath(fileName))
                fileName = MainForm.strLimitDir + "\\" + fileName + MainForm.strLimitSuffix;

            if (File.Exists(fileName))
            {
                StreamReader sr = new StreamReader(fileName);
                dataGridView1.Rows.Clear();

                string textContent = sr.ReadLine();
                string[] str = new string[10];
                char[] sep = new char[1] { ',' };
                if (textContent == null)
                {
                    if (MainForm.iLan == 1)
                        MessageBox.Show("限值文件无效");
                    else
                        MessageBox.Show("Invalid limit file");
                    return false;
                }
                str = textContent.Split(sep);
                //str[0] // Frequncy
                //str[1] // Limit Level,
                //str[2] // CE
                //str[3] // LOG
                //str[4] // Unit
                //str[5] // Start Frequency
                if (str.Length < 5)
                {
                    if (MainForm.iLan == 1)
                        MessageBox.Show("限值数据无效");
                    else
                        MessageBox.Show("Invalid limit data");
                    sr.Close();
                    return false;
                }
                str[2] = "CE";
                m_sUnit = str[4];
                if (str[3].Contains("LOG"))
                {
                    cbFreqLog.Checked = true;
                    cbLimitLog.Checked = false;
                }
                else if (str[3].Contains("LIN"))
                {
                    cbFreqLog.Checked = false;
                    cbLimitLog.Checked = false;
                }
                else
                {
                    if (str[0].Contains("LOG"))
                    {
                        cbFreqLog.Checked = true;
                    }
                    else
                    {
                        cbFreqLog.Checked = false;
                    }
                    if (str[1].Contains("LOG"))
                    {
                        cbLimitLog.Checked = true;
                    }
                    else
                    {
                        cbLimitLog.Checked = false;
                    }
                }

                chart.SetXCaption("Frequency(Hz)");
                chart.SetYCaption("Limit(" + str[4] + ")");

                cbxUnit.Text = str[4];

                dataGridView1.Rows.Clear();
                while (true)
                {
                    textContent = sr.ReadLine();
                    if (textContent == null)
                        break;
                    str = textContent.Split(sep);
                    dataGridView1.Rows.Add(str[0], str[1]);
                }
                sr.Close();
                double dMin = 0.0, dMax = 0.0;
                Utils.FindMaxAndMin(dataGridView1, 1, ref dMin, ref dMax);
                if (!Utils.AllowLog(dMin, dMax))
                    cbLimitLog.Checked = false;

                if (cbFreqLog.Checked)
                    dataGridView1.Columns[0].Tag = "LOG";
                else
                    dataGridView1.Columns[0].Tag = "LIN";
                if (cbLimitLog.Checked)
                    dataGridView1.Columns[1].Tag = "LOG";
                else
                    dataGridView1.Columns[1].Tag = "LIN";


                UpdateChart();
                return true;
            }
            else
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("限值文件不存在");
                else
                    MessageBox.Show("Limit file not exist");
                return false;
            }
        }

        public void UpdateChart()
        {
            if (dataGridView1.Rows.Count < 1)
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("限值无效");
                else
                    MessageBox.Show("Invalid limit");
                return;
            }

            if (cbFreqLog.Checked)
                dataGridView1.Columns[0].Tag = "LOG";
            else
                dataGridView1.Columns[0].Tag = "LIN";

            if (cbLimitLog.Checked)
                dataGridView1.Columns[1].Tag = "LOG";
            else
                dataGridView1.Columns[1].Tag = "LIN";

            double dFreqMin = Const.dUpperBound, dFreqMax = 0, dLevelMin = Const.dUpperBound, dLevelMax = 0;
            Utils.FindMaxAndMin(dataGridView1, 0, ref dFreqMin, ref dFreqMax);
            Utils.FindMaxAndMin(dataGridView1, 1, ref dLevelMin, ref dLevelMax);

            if (!Utils.AllowLog(dLevelMin, dLevelMax))
                cbLimitLog.Checked = false;
            if (!Utils.AllowLog(dFreqMin, dFreqMax))
                cbFreqLog.Checked = false;

            chart.ClearLines();
            chart.SetFrequencyRange(dFreqMin, dFreqMax, cbFreqLog.Checked);
            chart.SetValueRange(dLevelMin, dLevelMax, cbLimitLog.Checked);
            chart.SetYAxis(dLevelMin, dLevelMax, false);
            string strUnit = cbxUnit.Text.ToString();
            chart.SetYCaption("Limit(" + strUnit + ")");

            int iSegs = 0;
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Cells[0].Value.ToString().Contains("="))
                    iSegs++;
            }

            if (iSegs <= 1)
                chart.AddLine(dataGridView1, 1001, Color.Red);
            else
                chart.AddLine(dataGridView1, Color.Red);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            btnSave.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!btnSave.Enabled)
                return;

            string oldtmplname = tbPath.Text;
            SaveForm saveForm1 = new SaveForm(m_tv, MainForm.strLimitDir, tbPath.Text, MainForm.strLimitSuffix);
            if (saveForm1.ShowDialog() == DialogResult.OK)
            {
                tbPath.Text = saveForm1.m_strSavedTmplName;
                string fileName = saveForm1.m_strSavedFullFileName;
                if (File.Exists(fileName))
                    File.Delete(fileName);
                if (SaveLimitFile(fileName) == 0)
                {
                    TreeNode tnRoot = Utils.GetNode(m_tv, strRootName, MainForm.strLimitName);
                    int iImageIdx = MainForm.GetImageIndex(MainForm.strLimitName);
                    TreeNode tn = Utils.FindLeaf(MainForm.strLimitDir, tnRoot, tbPath.Text);
                    if (tn != null)
                    {
                        tn.Remove();
                    }
                    Utils.AddLeaf(tnRoot, tbPath.Text, iImageIdx, iImageIdx);
                }
            }
        }

        private int SaveLimitFile(string fileName)
        {
            StreamWriter sw = new StreamWriter(fileName);
            string str, str1;

            if( dataGridView1.Rows.Count < 1 )
            {
                if (MainForm.iLan == 1)
                    MessageBox.Show("限值数据无效");
                else
                    MessageBox.Show("Invalid limit data");
                return -1;
            }

            double dMin = 0.0, dMax = 0.0;
            Utils.FindMaxAndMin(dataGridView1, 1, ref dMin, ref dMax);
            if (!Utils.AllowLog(dMin, dMax))
                cbLimitLog.Checked = false;

            if (cbFreqLog.Checked)
                str = "Frequency(LOG),";
            else
                str = "Frequency(LIN),";
            if (cbLimitLog.Checked)
                str += "Limit Level(LOG),";
            else
                str += "Limit Level(LIN),";

            str1 = "CE";
            str += (str1 + ",");
            str += "NoUse,";
            str += cbxUnit.Text.ToString();
            str += (","+ dataGridView1.Rows[0].Cells[0].Value.ToString() );
            sw.WriteLine( str );

            for( int i = 0; i < dataGridView1.Rows.Count; i ++ )
            {
                sw.WriteLine( dataGridView1.Rows[i].Cells[0].Value.ToString() 
                                + ","
                                + dataGridView1.Rows[i].Cells[1].Value.ToString() );
            }
            sw.Close();
            return 0;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                LoadLimitFile(openFileDialog1.FileName);
                this.tbPath.Text = "";
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            string[] strVals = new string[2] { nudFreq.Value.ToString(), nudLimit.Value.ToString() };
            Utils.AddRow(dataGridView1, strVals);
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            Utils.RemoveRow(dataGridView1);
        }

        private void btnInsertSeperator_Click(object sender, EventArgs e)
        {
            string[] strVals = new string[2] { "===", "===" };
            Utils.AddRow(dataGridView1, strVals);
        }

        private void btnUpate_Click(object sender, EventArgs e)
        {
            UpdateChart();
        }

        private void LimitLineForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            btnSave.Enabled = true;
        }

        private void cbFreqLog_CheckedChanged(object sender, EventArgs e)
        {
            if (cbFreqLog.Checked)
                dataGridView1.Columns[0].Tag = "LOG";
            else
                dataGridView1.Columns[0].Tag = "LIN";
        }

        private void cbLimitLog_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLimitLog.Checked)
                dataGridView1.Columns[1].Tag = "LOG";
            else
                dataGridView1.Columns[1].Tag = "LIN";
        }

        private void cbxUnit_TextChanged(object sender, EventArgs e)
        {
            chart.SetYCaption("Limit(" + cbxUnit.Text + ")");
        }

        public DataGridView GetLimitDgv()
        {
            DataGridView dgv1 = new DataGridView();
            Utils.DgvCopy(ref dgv1, dataGridView1);
            return dgv1;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Utils.DgVCellClick((DataGridView)sender, e.RowIndex, e.ColumnIndex);
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control && e.KeyCode == Keys.V)
            {
                Utils.DgvPaste(dataGridView1, Clipboard.GetText());
            }
            else if (e.KeyCode == Keys.Enter)
            {
                DataGridViewCell cell = dataGridView1.CurrentCell;
                if (cell != null)
                {
                    int i = cell.RowIndex;
                    int j = cell.ColumnIndex;
                    if (i == (dataGridView1.RowCount - 1))
                    {
                        dataGridView1.Rows.Add();
                        dataGridView1.CurrentCell = dataGridView1.Rows[i + 1].Cells[0];
                    }
                    else
                    {
                        dataGridView1.Rows.Insert(i + 1, 1);
                        dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[0];
                    }
                }
            }
        }

        public string GetUnit()
        {
            return cbxUnit.Text;
        }

        public void Save(string dir, string name)
        {
            if (name == "")
                return;
            string mydir = dir + "\\System\\" + MainForm.strLimitName;
            Utils.CreateDir(mydir, name);
            string filename = mydir + "\\" + name + MainForm.strLimitSuffix;
            SaveLimitFile(filename);
        }

        public bool IsYLog()
        {
            return cbLimitLog.Checked;
        }

        public bool IsXLog()
        {
            return cbFreqLog.Checked;
        }

        //private void ImportExcel(string filename)
        //{
        //    string xlsFileName = filename;
        //    Microsoft.Office.Interop.Excel.Application appExcel = null;//实例Excel类
        //    appExcel = new Microsoft.Office.Interop.Excel.Application();
        //    appExcel.DisplayAlerts = false;//DisplayAlerts 属性设置成 False，就不会出现这种警告。
        //    Workbook _wb = appExcel.Workbooks.Open(xlsFileName,
        //                Type.Missing, Type.Missing, Type.Missing, Type.Missing,
        //                Type.Missing, Type.Missing, Type.Missing, Type.Missing,
        //                Type.Missing, Type.Missing, Type.Missing, Type.Missing,
        //                Type.Missing, Type.Missing);//打开Excel
        //    Worksheet _ws = null; //工作表
        //    int rows, columns;
        //    Range _range = null;  //Range用于操作单元格

        //    _ws = (Worksheet)_wb.Worksheets[1];//第N个工作表
        //    rows = _ws.UsedRange.Rows.Count;//获取使用到的单元格的行数
        //    columns = _ws.UsedRange.Columns.Count;//获取使用到的单元格的列数

        //    dataGridView1.Rows.Clear();
        //    for (int j = 2; j <= rows; j++)
        //    {
        //        _range = (Microsoft.Office.Interop.Excel.Range)_ws.Cells[j, 1];//获取指定的单元格
        //        string strFreq = _range.Text.ToString();
        //        _range = (Microsoft.Office.Interop.Excel.Range)_ws.Cells[j, 2];//获取指定的单元格
        //        string strVal = _range.Text.ToString();
        //        dataGridView1.Rows.Add(strFreq, strVal);
        //    }
        //    appExcel.Workbooks.Close();
        //}



    }
}
