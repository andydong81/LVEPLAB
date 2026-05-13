using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Windows.Forms;

namespace LFILAB
{
    public static class DeviationList
    {
        public static ArrayList alDeviations = new ArrayList();
        public static ArrayList GetDeviationList()
        {
            return alDeviations;
        }

        public static void AddDeviation(string name, string desc, string actualstatus, string picpath)
        {
            structDeviation st = new structDeviation();
            st.name = name;
            st.desc = desc;
            st.actualstatus = actualstatus;
            st.picpath = picpath;
        }

        public static void UpdateDeviation(DataGridView dgv)
        {
            alDeviations.Clear();
            for (int i = 0; i < dgv.RowCount; i++)
            {
                structDeviation st = new structDeviation();
                st.name = dgv.Rows[i].Cells[1].Value.ToString();
                st.desc = dgv.Rows[i].Cells[2].Value.ToString();
                st.actualstatus = dgv.Rows[i].Cells[3].Value.ToString();
                st.picpath = dgv.Rows[i].Cells[4].Value.ToString();

                alDeviations.Add(st);
            }
        }
    }
}
