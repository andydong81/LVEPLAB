using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace LFILAB
{
    public partial class WavePointsForm : Form
    {
        public WavePointsForm( SimpleTable stbl)
        {
            InitializeComponent();

            for (int i = 0; i < stbl.RowCount; i++)
            {
                dataGridView1.Rows.Add(stbl.GetRow(i));
            }
        }

        public WavePointsForm(ArrayList alData, ArrayList alRepeat, ArrayList alWaveList)
        {
            InitializeComponent();

            for (int i = 0; i < alData.Count; i++)
            {
                ArrayList al = (ArrayList)alData[i];
                dataGridView1.Rows.Add(i + 1, al.Count, (alRepeat[i]).ToString(), (string)alWaveList[i]);
            }
        }
    }
}
