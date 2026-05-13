namespace LFILAB.WaveForms
{
    partial class Momentary_drop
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
            this.nudTimes = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudUsmin = new System.Windows.Forms.NumericUpDown();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudTestTime = new System.Windows.Forms.NumericUpDown();
            this.nudFallingLevel = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudRisingTime = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudFallingTime = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRisingTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingTime)).BeginInit();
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
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1039, 329);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nudTimes);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudUsmin);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudTestTime);
            this.panel1.Controls.Add(this.nudFallingLevel);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudRisingTime);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudFallingTime);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 232);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1033, 94);
            this.panel1.TabIndex = 1;
            // 
            // nudTimes
            // 
            this.nudTimes.Location = new System.Drawing.Point(883, 8);
            this.nudTimes.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTimes.Name = "nudTimes";
            this.nudTimes.Size = new System.Drawing.Size(120, 21);
            this.nudTimes.TabIndex = 14;
            this.nudTimes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(715, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 12);
            this.label6.TabIndex = 13;
            this.label6.Text = "Test Cycles:";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            this.nudAttn.Location = new System.Drawing.Point(564, 66);
            this.nudAttn.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Size = new System.Drawing.Size(120, 21);
            this.nudAttn.TabIndex = 11;
            this.nudAttn.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(371, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 12);
            this.label5.TabIndex = 3;
            this.label5.Text = "Attenuation(%):";
            // 
            // nudUsmin
            // 
            this.nudUsmin.DecimalPlaces = 1;
            this.nudUsmin.Location = new System.Drawing.Point(564, 37);
            this.nudUsmin.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUsmin.Name = "nudUsmin";
            this.nudUsmin.Size = new System.Drawing.Size(120, 21);
            this.nudUsmin.TabIndex = 11;
            this.nudUsmin.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudUsmin.ValueChanged += new System.EventHandler(this.nudUsmin_ValueChanged);
            // 
            // nudSweepTimes
            // 
            this.nudSweepTimes.AutoSize = true;
            this.nudSweepTimes.Location = new System.Drawing.Point(371, 39);
            this.nudSweepTimes.Name = "nudSweepTimes";
            this.nudSweepTimes.Size = new System.Drawing.Size(59, 12);
            this.nudSweepTimes.TabIndex = 3;
            this.nudSweepTimes.Text = "Usmin(V):";
            // 
            // nudTestTime
            // 
            this.nudTestTime.DecimalPlaces = 1;
            this.nudTestTime.Location = new System.Drawing.Point(202, 64);
            this.nudTestTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTestTime.Name = "nudTestTime";
            this.nudTestTime.Size = new System.Drawing.Size(120, 21);
            this.nudTestTime.TabIndex = 12;
            this.nudTestTime.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudTestTime.ValueChanged += new System.EventHandler(this.nudTestTime_ValueChanged);
            // 
            // nudFallingLevel
            // 
            this.nudFallingLevel.DecimalPlaces = 1;
            this.nudFallingLevel.Location = new System.Drawing.Point(202, 37);
            this.nudFallingLevel.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudFallingLevel.Name = "nudFallingLevel";
            this.nudFallingLevel.Size = new System.Drawing.Size(120, 21);
            this.nudFallingLevel.TabIndex = 12;
            this.nudFallingLevel.Value = new decimal(new int[] {
            45,
            0,
            0,
            65536});
            this.nudFallingLevel.ValueChanged += new System.EventHandler(this.nudFallingLevel_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 12);
            this.label4.TabIndex = 5;
            this.label4.Text = "Total Test Time(s):";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "Voltage Falling Level(V):";
            // 
            // nudRisingTime
            // 
            this.nudRisingTime.DecimalPlaces = 2;
            this.nudRisingTime.Location = new System.Drawing.Point(564, 10);
            this.nudRisingTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudRisingTime.Name = "nudRisingTime";
            this.nudRisingTime.Size = new System.Drawing.Size(120, 21);
            this.nudRisingTime.TabIndex = 10;
            this.nudRisingTime.Value = new decimal(new int[] {
            101,
            0,
            0,
            65536});
            this.nudRisingTime.ValueChanged += new System.EventHandler(this.nudRisingTime_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(371, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 12);
            this.label2.TabIndex = 4;
            this.label2.Text = "Voltage Rising Time(s):";
            // 
            // nudFallingTime
            // 
            this.nudFallingTime.DecimalPlaces = 2;
            this.nudFallingTime.Location = new System.Drawing.Point(202, 8);
            this.nudFallingTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudFallingTime.Name = "nudFallingTime";
            this.nudFallingTime.Size = new System.Drawing.Size(120, 21);
            this.nudFallingTime.TabIndex = 9;
            this.nudFallingTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudFallingTime.ValueChanged += new System.EventHandler(this.nudFallingTime_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "Voltage Falling Time(s):";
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
            this.waveChart1.Size = new System.Drawing.Size(1033, 223);
            this.waveChart1.TabIndex = 0;
            // 
            // Momentary_drop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Momentary_drop";
            this.Size = new System.Drawing.Size(1039, 329);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRisingTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingTime)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudFallingLevel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudRisingTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudFallingTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudUsmin;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudTestTime;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudTimes;
        private System.Windows.Forms.Label label6;
    }
}