namespace LFILAB.WaveForms
{
    partial class FMC1278_V2_CI220_MODE2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudEndTime = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudStartTime = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.cbxPulse = new System.Windows.Forms.ComboBox();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.nudNegtiveVolage = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudT = new System.Windows.Forms.NumericUpDown();
            this.nudPositiveVoltage = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEndTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNegtiveVolage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositiveVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1386, 351);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nudEndTime);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.nudStartTime);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cbxPulse);
            this.panel1.Controls.Add(this.nudTestCycles);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudNegtiveVolage);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudT);
            this.panel1.Controls.Add(this.nudPositiveVoltage);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 259);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1380, 89);
            this.panel1.TabIndex = 1;
            // 
            // nudEndTime
            // 
            this.nudEndTime.Location = new System.Drawing.Point(726, 35);
            this.nudEndTime.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudEndTime.Name = "nudEndTime";
            this.nudEndTime.Size = new System.Drawing.Size(120, 21);
            this.nudEndTime.TabIndex = 23;
            this.nudEndTime.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudEndTime.ValueChanged += new System.EventHandler(this.nudEndTime_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(578, 40);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(101, 12);
            this.label8.TabIndex = 22;
            this.label8.Text = "Ending Time(ms):";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudStartTime
            // 
            this.nudStartTime.Location = new System.Drawing.Point(726, 11);
            this.nudStartTime.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudStartTime.Name = "nudStartTime";
            this.nudStartTime.Size = new System.Drawing.Size(120, 21);
            this.nudStartTime.TabIndex = 23;
            this.nudStartTime.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudStartTime.ValueChanged += new System.EventHandler(this.nudStartTime_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(578, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 12);
            this.label6.TabIndex = 22;
            this.label6.Text = "Starting Time(ms):";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxPulse
            // 
            this.cbxPulse.FormattingEnabled = true;
            this.cbxPulse.Location = new System.Drawing.Point(1026, 1);
            this.cbxPulse.Name = "cbxPulse";
            this.cbxPulse.Size = new System.Drawing.Size(282, 20);
            this.cbxPulse.TabIndex = 21;
            this.cbxPulse.SelectedIndexChanged += new System.EventHandler(this.cbxPulse_SelectedIndexChanged);
            // 
            // nudTestCycles
            // 
            this.nudTestCycles.DecimalPlaces = 2;
            this.nudTestCycles.Location = new System.Drawing.Point(420, 33);
            this.nudTestCycles.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTestCycles.Name = "nudTestCycles";
            this.nudTestCycles.Size = new System.Drawing.Size(120, 21);
            this.nudTestCycles.TabIndex = 20;
            this.nudTestCycles.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(310, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 19;
            this.label4.Text = "Test Cycles:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(864, 4);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 12);
            this.label7.TabIndex = 18;
            this.label7.Text = "Switch Configuration:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dataGridView1.Location = new System.Drawing.Point(864, 23);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(444, 60);
            this.dataGridView1.TabIndex = 17;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "SW1";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "SW2";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "SW3";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "SW4";
            this.Column4.Name = "Column4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 14;
            this.label3.Text = "T(ms):";
            // 
            // nudNegtiveVolage
            // 
            this.nudNegtiveVolage.DecimalPlaces = 2;
            this.nudNegtiveVolage.Location = new System.Drawing.Point(154, 35);
            this.nudNegtiveVolage.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudNegtiveVolage.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudNegtiveVolage.Name = "nudNegtiveVolage";
            this.nudNegtiveVolage.Size = new System.Drawing.Size(120, 21);
            this.nudNegtiveVolage.TabIndex = 13;
            this.nudNegtiveVolage.ValueChanged += new System.EventHandler(this.nudNegtiveVolage_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 12);
            this.label2.TabIndex = 12;
            this.label2.Text = "Negtive Voltage(V):";
            // 
            // nudT
            // 
            this.nudT.DecimalPlaces = 2;
            this.nudT.Location = new System.Drawing.Point(154, 62);
            this.nudT.Name = "nudT";
            this.nudT.Size = new System.Drawing.Size(120, 21);
            this.nudT.TabIndex = 13;
            this.nudT.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudT.ValueChanged += new System.EventHandler(this.nudFreq_ValueChanged);
            // 
            // nudPositiveVoltage
            // 
            this.nudPositiveVoltage.DecimalPlaces = 2;
            this.nudPositiveVoltage.Location = new System.Drawing.Point(154, 7);
            this.nudPositiveVoltage.Name = "nudPositiveVoltage";
            this.nudPositiveVoltage.Size = new System.Drawing.Size(120, 21);
            this.nudPositiveVoltage.TabIndex = 13;
            this.nudPositiveVoltage.Value = new decimal(new int[] {
            25,
            0,
            0,
            65536});
            this.nudPositiveVoltage.ValueChanged += new System.EventHandler(this.nudPositiveVoltage_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 12);
            this.label1.TabIndex = 12;
            this.label1.Text = "Positive Voltage(V):";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            this.nudAttn.Location = new System.Drawing.Point(420, 9);
            this.nudAttn.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Size = new System.Drawing.Size(120, 21);
            this.nudAttn.TabIndex = 11;
            this.nudAttn.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(310, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 12);
            this.label5.TabIndex = 3;
            this.label5.Text = "Attenuation(%):";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // waveChart1
            // 
            this.waveChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart1.Location = new System.Drawing.Point(3, 3);
            this.waveChart1.Name = "waveChart1";
            this.waveChart1.Size = new System.Drawing.Size(1380, 250);
            this.waveChart1.TabIndex = 0;
            // 
            // FMC1278_V2_CI220_MODE2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FMC1278_V2_CI220_MODE2";
            this.Size = new System.Drawing.Size(1386, 351);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEndTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNegtiveVolage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositiveVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudNegtiveVolage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudPositiveVoltage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudT;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.NumericUpDown nudTestCycles;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxPulse;
        private System.Windows.Forms.NumericUpDown nudStartTime;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudEndTime;
        private System.Windows.Forms.Label label8;
    }
}