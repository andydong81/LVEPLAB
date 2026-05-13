using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace LFILAB
{
    class RowComparer : System.Collections.IComparer
    {
        private static int sortOrderModifier = 1;

        public RowComparer(SortOrder sortOrder)
        {
            if (sortOrder == SortOrder.Descending)
            {
                sortOrderModifier = -1;
            }
            else if (sortOrder == SortOrder.Ascending)
            {
                sortOrderModifier = 1;
            }
        }

        public int Compare(object x, object y)
        {
            DataGridViewRow DataGridViewRow1 = (DataGridViewRow)x;
            DataGridViewRow DataGridViewRow2 = (DataGridViewRow)y;

            double d1 = Convert.ToDouble(DataGridViewRow1.Cells[0].Value);
            double d2 = Convert.ToDouble(DataGridViewRow2.Cells[0].Value);

            if (d1 > d2)
                return 1;
            else
                return 0;
        }
    }
}
