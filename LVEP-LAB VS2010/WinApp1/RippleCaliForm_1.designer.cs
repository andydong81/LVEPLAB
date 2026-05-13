namespace LFILAB
{
    partial class RippleCaliForm_1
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
            this.tbCurMeasuredVpp = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label13 = new System.Windows.Forms.Label();
            this.nudTargetVpp = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.tbCurFreq = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCancel = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbOsc_V = new System.Windows.Forms.TextBox();
            this.tbOsc_I = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbCurMeasuredIpp = new System.Windows.Forms.TextBox();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetVpp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(374, 95);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "Start Voltage(Vpp):";
            // 
            // nudStartV
            // 
            this.nudStartV.DecimalPlaces = 4;
            this.nudStartV.Location = new System.Drawing.Point(561, 94);
            this.nudStartV.Margin = new System.Windows.Forms.Padding(2);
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
            this.nudStartV.Size = new System.Drawing.Size(114, 21);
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
            this.label4.Location = new System.Drawing.Point(374, 244);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Current SG Vpp:";
            // 
            // tbCurrentSGVpp
            // 
            this.tbCurrentSGVpp.Location = new System.Drawing.Point(561, 244);
            this.tbCurrentSGVpp.Margin = new System.Windows.Forms.Padding(2);
            this.tbCurrentSGVpp.Name = "tbCurrentSGVpp";
            this.tbCurrentSGVpp.Size = new System.Drawing.Size(115, 21);
            this.tbCurrentSGVpp.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(374, 121);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 12);
            this.label5.TabIndex = 2;
            this.label5.Text = "Lower Torlarance(dB):";
            // 
            // nudLowerTorlarance
            // 
            this.nudLowerTorlarance.DecimalPlaces = 2;
            this.nudLowerTorlarance.Location = new System.Drawing.Point(561, 119);
            this.nudLowerTorlarance.Margin = new System.Windows.Forms.Padding(2);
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
            this.nudLowerTorlarance.Size = new System.Drawing.Size(114, 21);
            this.nudLowerTorlarance.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(374, 146);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 12);
            this.label6.TabIndex = 2;
            this.label6.Text = "Upper Torlarance(dB):";
            // 
            // nudUpperTorlarance
            // 
            this.nudUpperTorlarance.DecimalPlaces = 2;
            this.nudUpperTorlarance.Location = new System.Drawing.Point(561, 144);
            this.nudUpperTorlarance.Margin = new System.Windows.Forms.Padding(2);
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
            this.nudUpperTorlarance.Size = new System.Drawing.Size(114, 21);
            this.nudUpperTorlarance.TabIndex = 3;
            this.nudUpperTorlarance.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(374, 272);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 25);
            this.label7.TabIndex = 2;
            this.label7.Text = "Current Measured Vpp:";
            // 
            // tbCurMeasuredVpp
            // 
            this.tbCurMeasuredVpp.Location = new System.Drawing.Point(561, 269);
            this.tbCurMeasuredVpp.Margin = new System.Windows.Forms.Padding(2);
            this.tbCurMeasuredVpp.Name = "tbCurMeasuredVpp";
            this.tbCurMeasuredVpp.Size = new System.Drawing.Size(115, 21);
            this.tbCurMeasuredVpp.TabIndex = 4;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(13, 704);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(56, 23);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(527, 702);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(56, 23);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "OK";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(373, 205);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(89, 12);
            this.label13.TabIndex = 2;
            this.label13.Text = "Target Vpp(V):";
            // 
            // nudTargetVpp
            // 
            this.nudTargetVpp.DecimalPlaces = 4;
            this.nudTargetVpp.Location = new System.Drawing.Point(560, 204);
            this.nudTargetVpp.Margin = new System.Windows.Forms.Padding(2);
            this.nudTargetVpp.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTargetVpp.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudTargetVpp.Name = "nudTargetVpp";
            this.nudTargetVpp.Size = new System.Drawing.Size(114, 21);
            this.nudTargetVpp.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(373, 179);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "Current Frequency (MHz):";
            // 
            // tbCurFreq
            // 
            this.tbCurFreq.Location = new System.Drawing.Point(560, 179);
            this.tbCurFreq.Margin = new System.Windows.Forms.Padding(2);
            this.tbCurFreq.Name = "tbCurFreq";
            this.tbCurFreq.Size = new System.Drawing.Size(115, 21);
            this.tbCurFreq.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Location = new System.Drawing.Point(13, 95);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 27;
            this.dataGridView1.Size = new System.Drawing.Size(345, 263);
            this.dataGridView1.TabIndex = 6;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Frequency (MHz)";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Target (Vpp)";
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
            this.Column5,
            this.Column7});
            this.dataGridView2.Location = new System.Drawing.Point(11, 389);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 27;
            this.dataGridView2.Size = new System.Drawing.Size(664, 266);
            this.dataGridView2.TabIndex = 7;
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
            this.Column6.HeaderText = "Real Level (Vpp)";
            this.Column6.Name = "Column6";
            this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Target Level (Vpp)";
            this.Column5.Name = "Column5";
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column5.Width = 120;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Amp Power (W)";
            this.Column7.Name = "Column7";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(602, 702);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(56, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(11, 660);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(2);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(664, 18);
            this.progressBar1.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 12);
            this.label9.TabIndex = 9;
            this.label9.Text = "Monitor V:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 37);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 12);
            this.label10.TabIndex = 9;
            this.label10.Text = "Monitor I:";
            // 
            // tbOsc_V
            // 
            this.tbOsc_V.Location = new System.Drawing.Point(110, 6);
            this.tbOsc_V.Name = "tbOsc_V";
            this.tbOsc_V.Size = new System.Drawing.Size(395, 21);
            this.tbOsc_V.TabIndex = 10;
            // 
            // tbOsc_I
            // 
            this.tbOsc_I.Location = new System.Drawing.Point(110, 33);
            this.tbOsc_I.Name = "tbOsc_I";
            this.tbOsc_I.Size = new System.Drawing.Size(395, 21);
            this.tbOsc_I.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(374, 297);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Current Measured Ipp:";
            // 
            // tbCurMeasuredIpp
            // 
            this.tbCurMeasuredIpp.Location = new System.Drawing.Point(561, 294);
            this.tbCurMeasuredIpp.Margin = new System.Windows.Forms.Padding(2);
            this.tbCurMeasuredIpp.Name = "tbCurMeasuredIpp";
            this.tbCurMeasuredIpp.Size = new System.Drawing.Size(115, 21);
            this.tbCurMeasuredIpp.TabIndex = 4;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(82, 704);
            this.btnExport.Margin = new System.Windows.Forms.Padding(2);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(56, 23);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // RippleCaliForm_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 748);
            this.ControlBox = false;
            this.Controls.Add(this.tbOsc_I);
            this.Controls.Add(this.tbOsc_V);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.tbCurMeasuredIpp);
            this.Controls.Add(this.tbCurMeasuredVpp);
            this.Controls.Add(this.tbCurFreq);
            this.Controls.Add(this.tbCurrentSGVpp);
            this.Controls.Add(this.nudUpperTorlarance);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudLowerTorlarance);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nudStartV);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudTargetVpp);
            this.Controls.Add(this.label13);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "RippleCaliForm_1";
            this.ShowIcon = false;
            this.Text = "PulseCaliForm";
            this.Load += new System.EventHandler(this.RippleCaliForm_1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetVpp)).EndInit();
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
        private System.Windows.Forms.TextBox tbCurMeasuredVpp;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown nudTargetVpp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCurFreq;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbOsc_V;
        private System.Windows.Forms.TextBox tbOsc_I;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbCurMeasuredIpp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.Button btnExport;
    }
}