namespace LFILAB
{
    partial class RippleCurrentCaliForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.nudStartV = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.tbCurrentSGVpp = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nudLowerTorlarance = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUpperTorlarance = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.tbCurMeasuredIpp = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.nudProbeScale = new System.Windows.Forms.NumericUpDown();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label13 = new System.Windows.Forms.Label();
            this.nudTargetIpp = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.tbCurFreq = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.btnCancel = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label2 = new System.Windows.Forms.Label();
            this.tbCoupleMode = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbCurReadVpp = new System.Windows.Forms.TextBox();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetIpp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(500, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Start Voltage(Vpp):";
            // 
            // nudStartV
            // 
            this.nudStartV.DecimalPlaces = 2;
            this.nudStartV.Location = new System.Drawing.Point(749, 12);
            this.nudStartV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStartV.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudStartV.Name = "nudStartV";
            this.nudStartV.Size = new System.Drawing.Size(152, 25);
            this.nudStartV.TabIndex = 3;
            this.nudStartV.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(500, 268);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Current SG Vpp(V):";
            // 
            // tbCurrentSGVpp
            // 
            this.tbCurrentSGVpp.Location = new System.Drawing.Point(749, 268);
            this.tbCurrentSGVpp.Name = "tbCurrentSGVpp";
            this.tbCurrentSGVpp.Size = new System.Drawing.Size(152, 25);
            this.tbCurrentSGVpp.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(500, 130);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(175, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Lower Torlarance(dB):";
            // 
            // nudLowerTorlarance
            // 
            this.nudLowerTorlarance.DecimalPlaces = 2;
            this.nudLowerTorlarance.Location = new System.Drawing.Point(749, 128);
            this.nudLowerTorlarance.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudLowerTorlarance.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudLowerTorlarance.Name = "nudLowerTorlarance";
            this.nudLowerTorlarance.Size = new System.Drawing.Size(152, 25);
            this.nudLowerTorlarance.TabIndex = 3;
            this.nudLowerTorlarance.Value = new decimal(new int[] {
            2,
            0,
            0,
            -2147418112});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(500, 161);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "Upper Torlarance(dB):";
            // 
            // nudUpperTorlarance
            // 
            this.nudUpperTorlarance.DecimalPlaces = 2;
            this.nudUpperTorlarance.Location = new System.Drawing.Point(749, 159);
            this.nudUpperTorlarance.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudUpperTorlarance.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudUpperTorlarance.Name = "nudUpperTorlarance";
            this.nudUpperTorlarance.Size = new System.Drawing.Size(152, 25);
            this.nudUpperTorlarance.TabIndex = 3;
            this.nudUpperTorlarance.Value = new decimal(new int[] {
            2,
            0,
            0,
            65536});
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(500, 333);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(231, 31);
            this.label7.TabIndex = 2;
            this.label7.Text = "Current Measured Ipp(A):";
            // 
            // tbCurMeasuredIpp
            // 
            this.tbCurMeasuredIpp.Location = new System.Drawing.Point(749, 330);
            this.tbCurMeasuredIpp.Name = "tbCurMeasuredIpp";
            this.tbCurMeasuredIpp.Size = new System.Drawing.Size(152, 25);
            this.tbCurMeasuredIpp.TabIndex = 4;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(19, 775);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 29);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(704, 772);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 29);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "OK";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(500, 45);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Probe Scale:";
            // 
            // nudProbeScale
            // 
            this.nudProbeScale.DecimalPlaces = 2;
            this.nudProbeScale.Location = new System.Drawing.Point(749, 43);
            this.nudProbeScale.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudProbeScale.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudProbeScale.Name = "nudProbeScale";
            this.nudProbeScale.Size = new System.Drawing.Size(152, 25);
            this.nudProbeScale.TabIndex = 3;
            this.nudProbeScale.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(500, 239);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(119, 15);
            this.label13.TabIndex = 2;
            this.label13.Text = "Target Ipp(V):";
            // 
            // nudTargetIpp
            // 
            this.nudTargetIpp.DecimalPlaces = 2;
            this.nudTargetIpp.Location = new System.Drawing.Point(749, 237);
            this.nudTargetIpp.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTargetIpp.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudTargetIpp.Name = "nudTargetIpp";
            this.nudTargetIpp.Size = new System.Drawing.Size(152, 25);
            this.nudTargetIpp.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(500, 199);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Current Frequency (MHz):";
            // 
            // tbCurFreq
            // 
            this.tbCurFreq.Location = new System.Drawing.Point(749, 199);
            this.tbCurFreq.Name = "tbCurFreq";
            this.tbCurFreq.Size = new System.Drawing.Size(152, 25);
            this.tbCurFreq.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Location = new System.Drawing.Point(16, 14);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 27;
            this.dataGridView1.Size = new System.Drawing.Size(460, 329);
            this.dataGridView1.TabIndex = 6;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Frequency (MHz)";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Target (Ipp)";
            this.Column2.Name = "Column2";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column4,
            this.Column6,
            this.Column7,
            this.Column5});
            this.dataGridView2.Location = new System.Drawing.Point(16, 381);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 27;
            this.dataGridView2.Size = new System.Drawing.Size(885, 333);
            this.dataGridView2.TabIndex = 7;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(804, 772);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 29);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(16, 720);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(885, 23);
            this.progressBar1.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(500, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 31);
            this.label2.TabIndex = 2;
            this.label2.Text = "Couple Mode:";
            // 
            // tbCoupleMode
            // 
            this.tbCoupleMode.Location = new System.Drawing.Point(749, 74);
            this.tbCoupleMode.Name = "tbCoupleMode";
            this.tbCoupleMode.Size = new System.Drawing.Size(152, 25);
            this.tbCoupleMode.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(500, 302);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(231, 31);
            this.label9.TabIndex = 2;
            this.label9.Text = "Current Read Vpp(V):";
            // 
            // tbCurReadVpp
            // 
            this.tbCurReadVpp.Location = new System.Drawing.Point(749, 299);
            this.tbCurReadVpp.Name = "tbCurReadVpp";
            this.tbCurReadVpp.Size = new System.Drawing.Size(152, 25);
            this.tbCurReadVpp.TabIndex = 4;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Frequency (MHz)";
            this.Column3.Name = "Column3";
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "SG Level (Vpp)";
            this.Column4.Name = "Column4";
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Read Level (Vpp)";
            this.Column6.Name = "Column6";
            this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Measured Level (Ipp)";
            this.Column7.Name = "Column7";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Target Level (Ipp)";
            this.Column5.Name = "Column5";
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column5.Width = 120;
            // 
            // RippleCurrentCaliForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 813);
            this.ControlBox = false;
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.tbCoupleMode);
            this.Controls.Add(this.tbCurReadVpp);
            this.Controls.Add(this.tbCurMeasuredIpp);
            this.Controls.Add(this.tbCurFreq);
            this.Controls.Add(this.tbCurrentSGVpp);
            this.Controls.Add(this.nudUpperTorlarance);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudLowerTorlarance);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudProbeScale);
            this.Controls.Add(this.nudStartV);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudTargetIpp);
            this.Controls.Add(this.label13);
            this.Name = "RippleCurrentCaliForm";
            this.ShowIcon = false;
            this.Text = "Ripple Current Cali Form";
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetIpp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudStartV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbCurrentSGVpp;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudLowerTorlarance;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudUpperTorlarance;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbCurMeasuredIpp;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudProbeScale;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown nudTargetIpp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCurFreq;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbCoupleMode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbCurReadVpp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}