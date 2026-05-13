namespace LFILAB
{
    partial class DCCaliForm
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
            this.label2 = new System.Windows.Forms.Label();
            this.nudTargetV = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudStartV = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.tbCurrentSGV = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nudLowerTorlarance = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUpperTorlarance = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.tbCurMeasuredV = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.nudProbeScale = new System.Windows.Forms.NumericUpDown();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.tbAttn = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Target Voltage(V):";
            // 
            // nudTargetV
            // 
            this.nudTargetV.DecimalPlaces = 2;
            this.nudTargetV.Location = new System.Drawing.Point(263, 12);
            this.nudTargetV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTargetV.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudTargetV.Name = "nudTargetV";
            this.nudTargetV.Size = new System.Drawing.Size(152, 25);
            this.nudTargetV.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Start Voltage(V):";
            // 
            // nudStartV
            // 
            this.nudStartV.DecimalPlaces = 2;
            this.nudStartV.Location = new System.Drawing.Point(263, 43);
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
            65536});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 230);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(183, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Current SG Voltage(V):";
            // 
            // tbCurrentSGV
            // 
            this.tbCurrentSGV.Location = new System.Drawing.Point(263, 230);
            this.tbCurrentSGV.Name = "tbCurrentSGV";
            this.tbCurrentSGV.Size = new System.Drawing.Size(152, 25);
            this.tbCurrentSGV.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(175, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Lower Torlarance(dB):";
            // 
            // nudLowerTorlarance
            // 
            this.nudLowerTorlarance.DecimalPlaces = 2;
            this.nudLowerTorlarance.Location = new System.Drawing.Point(263, 151);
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
            3,
            0,
            0,
            -2147352576});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 184);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "Upper Torlarance(dB):";
            // 
            // nudUpperTorlarance
            // 
            this.nudUpperTorlarance.DecimalPlaces = 2;
            this.nudUpperTorlarance.Location = new System.Drawing.Point(263, 182);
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
            3,
            0,
            0,
            131072});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 261);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(231, 15);
            this.label7.TabIndex = 2;
            this.label7.Text = "Current Measured Voltage(V):";
            // 
            // tbCurMeasuredV
            // 
            this.tbCurMeasuredV.Location = new System.Drawing.Point(263, 261);
            this.tbCurMeasuredV.Name = "tbCurMeasuredV";
            this.tbCurMeasuredV.Size = new System.Drawing.Size(152, 25);
            this.tbCurMeasuredV.TabIndex = 4;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(19, 429);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 29);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(527, 426);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 29);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 76);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Probe Scale:";
            // 
            // nudProbeScale
            // 
            this.nudProbeScale.DecimalPlaces = 2;
            this.nudProbeScale.Location = new System.Drawing.Point(263, 74);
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 292);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Current Attn(%):";
            // 
            // tbAttn
            // 
            this.tbAttn.Location = new System.Drawing.Point(263, 292);
            this.tbAttn.Name = "tbAttn";
            this.tbAttn.Size = new System.Drawing.Size(152, 25);
            this.tbAttn.TabIndex = 4;
            // 
            // DCCaliForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(614, 467);
            this.ControlBox = false;
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.tbAttn);
            this.Controls.Add(this.tbCurMeasuredV);
            this.Controls.Add(this.tbCurrentSGV);
            this.Controls.Add(this.nudUpperTorlarance);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudLowerTorlarance);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudProbeScale);
            this.Controls.Add(this.nudStartV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudTargetV);
            this.Controls.Add(this.label2);
            this.Name = "DCCaliForm";
            this.ShowIcon = false;
            this.Text = "DCCaliForm";
            this.Load += new System.EventHandler(this.DCCaliForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudTargetV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudStartV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbCurrentSGV;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudLowerTorlarance;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudUpperTorlarance;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbCurMeasuredV;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudProbeScale;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbAttn;
    }
}