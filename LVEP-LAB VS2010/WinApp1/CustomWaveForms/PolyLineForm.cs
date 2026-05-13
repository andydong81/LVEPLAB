using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LFILAB.CustomWaveForms
{
    public partial class PolyLineForm : Form
    {
        Steema.TeeChart.TChart tChart1;
        Steema.TeeChart.Styles.FastLine fastLine;

        public PolyLineForm()
        {
            InitializeComponent();
            dataGridView1.SortCompare += new DataGridViewSortCompareEventHandler(
                         this.DataGridView1_SortCompare);
            InitChart();
            RefreshChart();
        }

        public PolyLineForm( structPolyLineWaveForm st)
        {
            InitializeComponent();
            dataGridView1.SortCompare += new DataGridViewSortCompareEventHandler(
                         this.DataGridView1_SortCompare);
            InitChart();

            try
            {
                dataGridView1.Rows.Clear();
                for (int i = 0; i < st.stbl.RowCount; i++)
                    dataGridView1.Rows.Add(st.stbl.GetValue(i, 0), st.stbl.GetValue(i, 1));
                RefreshChart();
            }
            catch
            {
                tChart1.Refresh();
            }
            RefreshChart();
        }

        private void InitChart()
        {
            tChart1 = new Steema.TeeChart.TChart();
            tChart1.Dock = DockStyle.Fill;
            panel1.Controls.Add(tChart1);

            fastLine = new Steema.TeeChart.Styles.FastLine();
            tChart1.Series.Add(fastLine);
            fastLine.Color = Color.Blue;

            tChart1.Legend.Visible = false;
            tChart1.Aspect.View3D = false;
            tChart1.Aspect.ElevationFloat = 345;
            tChart1.Aspect.RotationFloat = 345;
            tChart1.BackColor = System.Drawing.Color.White;
            tChart1.Header.Visible = false;
            tChart1.Panel.Bevel.Outer = Steema.TeeChart.Drawing.BevelStyles.None;

            tChart1.Axes.Left.Title.Caption = "Voltage(V)";
            tChart1.Axes.Bottom.Title.Caption = "Time(ms)";
        }

        private void DataGridView1_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
        {
            if ((e.Column.Name == "Column1"))
            {
                double dResult = Convert.ToDouble(e.CellValue1) - Convert.ToDouble(e.CellValue2);
                if (dResult > 0)
                    e.SortResult = 1;
                else
                    e.SortResult = -1;
            }
            else
                e.SortResult = 0;
            e.Handled = true;
        }

        private void RefreshChart()
        {
            fastLine.Clear();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                fastLine.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value), 
                             Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value));
            }

            tChart1.Refresh();
        }

        private void btnInsertBefore_Click(object sender, EventArgs e)
        {
            double dTime = Time.GetTime();
            double dVoltage = Convert.ToDouble(nudVoltage.Value);
            if (dataGridView1.RowCount == 0)
            {
                dataGridView1.Rows.Add(dTime, dVoltage);
                dataGridView1.Rows[0].Selected = true;
                return;
            }
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.Insert(i, dTime, dVoltage);
                    dataGridView1.Rows[i].Selected = true;
                    break;
                }
            }
        }

        private void btnInsertAfter_Click(object sender, EventArgs e)
        {
            double dTime = Time.GetTime();
            double dVoltage = Convert.ToDouble(nudVoltage.Value);
            if (dataGridView1.RowCount == 0)
            {
                dataGridView1.Rows.Add(dTime, dVoltage);
                dataGridView1.Rows[0].Selected = true;
                return;
            }
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    if (i == (dataGridView1.RowCount - 1))
                    {
                        dataGridView1.Rows.Add(dTime, dVoltage);
                        dataGridView1.Rows[dataGridView1.RowCount-1].Selected = true;
                    }
                    else
                    {
                        dataGridView1.Rows.Insert(i + 1, dTime, dVoltage);
                        dataGridView1.Rows[i + 1].Selected = true;
                    }
                    break;
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    dataGridView1.Rows.RemoveAt(i);
                    break;
                }
            }
        }

        private void btnRefesh_Click(object sender, EventArgs e)
        {
            RefreshChart();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount == 0)
            {
                this.DialogResult = DialogResult.OK;
                return;
            }
            else
            {
                double dFirstTime = Convert.ToDouble(dataGridView1.Rows[0].Cells[0].Value);
                if (Math.Equals(dFirstTime, 0.0))
                    this.DialogResult = DialogResult.OK;
                else
                {
                    MessageBox.Show("First time should be 0.0");
                    return;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    if (i == 0)
                        break;

                    double dTime = Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value);
                    double dVolt = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);

                    dataGridView1.Rows[i].Cells[0].Value = dataGridView1.Rows[i - 1].Cells[0].Value;
                    dataGridView1.Rows[i].Cells[1].Value = dataGridView1.Rows[i - 1].Cells[1].Value;

                    dataGridView1.Rows[i - 1].Cells[0].Value = dTime;
                    dataGridView1.Rows[i - 1].Cells[1].Value = dVolt;

                    dataGridView1.Rows[i - 1].Selected = true;
                    break;
                }
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    if (i == (dataGridView1.RowCount-1))
                        break;

                    double dTime = Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value);
                    double dVolt = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value);

                    dataGridView1.Rows[i].Cells[0].Value = dataGridView1.Rows[i + 1].Cells[0].Value;
                    dataGridView1.Rows[i].Cells[1].Value = dataGridView1.Rows[i + 1].Cells[1].Value;

                    dataGridView1.Rows[i + 1].Cells[0].Value = dTime;
                    dataGridView1.Rows[i + 1].Cells[1].Value = dVolt;

                    dataGridView1.Rows[i + 1].Selected = true;
                    break;
                }
            }
        }

        private void SortDataGridView()
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int j = i + 1; j < dataGridView1.RowCount; j++)
                {
                    double dTime1 = Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value);
                    double dTime2 = Convert.ToDouble(dataGridView1.Rows[j].Cells[0].Value);
                    if (dTime1 > dTime2)
                    {
                        for (int m = 0; m < dataGridView1.ColumnCount; m++)
                        {
                            object oTmp = dataGridView1.Rows[i].Cells[m].Value;
                            dataGridView1.Rows[i].Cells[m].Value = dataGridView1.Rows[j].Cells[m].Value;
                            dataGridView1.Rows[j].Cells[m].Value = oTmp;
                        }
                    }
                }
            }
        }

        public void ExportData(ref structPolyLineWaveForm st)
        {
            st.stbl = new SimpleTable(2);
            SortDataGridView();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                st.stbl.AddRow( Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value), 
                             Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value) );
            }
        }
    }
}