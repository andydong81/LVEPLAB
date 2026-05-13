using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Windows.Forms;

namespace LFILAB
{
    public class SimpleTable
    {
        public ArrayList alColTags;
        public ArrayList[] alValues;
        public int RowCount;
        public int ColumnCount;

        public SimpleTable(DataGridView dgv )
        {
            ColumnCount = dgv.ColumnCount;
            RowCount = dgv.RowCount;

            alColTags = new ArrayList();
            alValues = new ArrayList[ColumnCount];

            for (int i = 0; i < ColumnCount; i++)
            {
                if (dgv.Columns[i].Tag != null)
                    alColTags.Add(dgv.Columns[i].Tag.ToString());
                else
                    alColTags.Add("");

                alValues[i] = new ArrayList();
                for (int j = 0; j < RowCount; j++)
                {
                    if (dgv.Rows[j].Cells[i].Value != null)
                        alValues[i].Add(dgv.Rows[j].Cells[i].Value.ToString());
                    else
                        alValues[i].Add("");
                }
            }
        }

        public SimpleTable(int iCol)
        {
            alColTags = new ArrayList();
            alValues = new ArrayList[iCol];
            for (int i = 0; i < alValues.Length; i++)
            {
                alValues[i] = new ArrayList();
                alColTags.Add("");
            }
            RowCount = 0;
            ColumnCount = iCol;
        }

        public void SetTag(int iCol, string tag)
        {
            alColTags[iCol] = tag;
        }

        public string GetTag(int iCol)
        {
            return alColTags[iCol].ToString();
        }

        public void AddRow( params object[] args )
        {
            for (int i = 0; i < alValues.Length; i++)
                alValues[i].Add(null);
            int iCol = Math.Min(alValues.Length, args.Length);
            for (int i = 0; i < iCol; i++)
            {
                alValues[i][RowCount] = args[i];
            }
            RowCount++;
        }

        public void InsertRow(int index, params object[] args)
        {
            for (int i = 0; i < alValues.Length; i++)
                alValues[i].Insert(index, null);
            int iCol = Math.Min(alValues.Length, args.Length);
            for (int i = 0; i < iCol; i++)
            {
                alValues[i][index] = args[i];
            }
            RowCount++;
        }

        public object[] GetRow(int iRow)
        {
            if ( RowCount <= iRow)
                return null;

            object[] objs = new object[alValues.Length];
            for (int i = 0; i < alValues.Length; i++)
            {
                objs[i] = (object)alValues[i][iRow];
            }
            return objs;
        }

        public void RemoveAt(int iRow)
        {
            if (RowCount <= iRow)
                return;

            for (int i = 0; i < alValues.Length; i++)
            {
                alValues[i].RemoveAt(iRow);
            }
            RowCount--;
        }

        public object GetValue(int iRow, int iCol)
        {
            if( (iRow >= RowCount) || (iCol >= ColumnCount) )
                return null;

            return alValues[iCol][iRow];
        }

        public object GetValue(int iRow, string strCol)
        {
            if (iRow >= RowCount)
                return null;

            for (int i = 0; i < ColumnCount; i++)
            {
                string str = (string)alColTags[i];
                if (str.StartsWith( strCol))
                {
                    return alValues[i][iRow];
                }
            }

            return null;
        }

        public void SetValue(int iRow, int iCol, object value)
        {
            if ((iRow >= RowCount) || (iCol >= ColumnCount))
                return;

            alValues[iCol][iRow] = value;
        }

        public DataGridView GetDgv()
        {
            DataGridView dgv = new DataGridView();
            dgv.AllowUserToAddRows = false;
            dgv.ColumnCount = ColumnCount;

            for (int i = 0; i < RowCount; i++)
            {
                dgv.Rows.Add();
                for (int j = 0; j < ColumnCount; j++)
                    dgv.Rows[i].Cells[j].Value = alValues[j][i];
            }

            if (alColTags != null)
            {
                int iCols = Math.Min(alColTags.Count, ColumnCount);
                for (int i = 0; i < ColumnCount; i++)
                {
                    if (i < iCols)
                        dgv.Columns[i].Tag = (string)alColTags[i];
                    else
                        dgv.Columns[i].Tag = "";
                }
            }

            return dgv;
        }

        public void Clear()
        {
            for (int i = 0; i < alValues.Length; i++)
                alValues[i].Clear();

            RowCount = 0;
        }
    }
}
