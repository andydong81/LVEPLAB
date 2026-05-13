namespace LFILAB
{
    partial class PulseCaliForm_1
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
            this.nudTargetHighV = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudStartV = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.tbCurrentSGVpp = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nudLowerTorlarance = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUpperTorlarance = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.tbCurMeasuredHigh = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.nudProbeScale = new System.Windows.Forms.NumericUpDown();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.nudTargetLowV = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.nudPulseFreq = new System.Windows.Forms.NumericUpDown();
            this.nudPulseDutyCycle = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.nudTargetVpp = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.tbCurrentSGHigh = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbCurrentSGLow = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbCurMeasuredLow = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tbAttn = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetHighV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetLowV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPulseFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPulseDutyCycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetVpp)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Target High Voltage(V):";
            // 
            // nudTargetHighV
            // 
            this.nudTargetHighV.DecimalPlaces = 2;
            this.nudTargetHighV.Location = new System.Drawing.Point(263, 12);
            this.nudTargetHighV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTargetHighV.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudTargetHighV.Name = "nudTargetHighV";
            this.nudTargetHighV.Size = new System.Drawing.Size(152, 25);
            this.nudTargetHighV.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Start Voltage(V):";
            // 
            // nudStartV
            // 
            this.nudStartV.DecimalPlaces = 2;
            this.nudStartV.Location = new System.Drawing.Point(263, 119);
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
            this.label4.Location = new System.Drawing.Point(498, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Current SG Vpp(V):";
            // 
            // tbCurrentSGVpp
            // 
            this.tbCurrentSGVpp.Location = new System.Drawing.Point(747, 14);
            this.tbCurrentSGVpp.Name = "tbCurrentSGVpp";
            this.tbCurrentSGVpp.Size = new System.Drawing.Size(152, 25);
            this.tbCurrentSGVpp.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(167, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Lower Torlarance(V):";
            // 
            // nudLowerTorlarance
            // 
            this.nudLowerTorlarance.DecimalPlaces = 2;
            this.nudLowerTorlarance.Location = new System.Drawing.Point(263, 215);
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
            1,
            0,
            0,
            -2147483648});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 248);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(167, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "Upper Torlarance(V):";
            // 
            // nudUpperTorlarance
            // 
            this.nudUpperTorlarance.DecimalPlaces = 2;
            this.nudUpperTorlarance.Location = new System.Drawing.Point(263, 246);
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
            1,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(498, 121);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(231, 31);
            this.label7.TabIndex = 2;
            this.label7.Text = "Current Measured High(V):";
            // 
            // tbCurMeasuredHigh
            // 
            this.tbCurMeasuredHigh.Location = new System.Drawing.Point(747, 118);
            this.tbCurMeasuredHigh.Name = "tbCurMeasuredHigh";
            this.tbCurMeasuredHigh.Size = new System.Drawing.Size(152, 25);
            this.tbCurMeasuredHigh.TabIndex = 4;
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
            this.label8.Location = new System.Drawing.Point(14, 152);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Probe Scale:";
            // 
            // nudProbeScale
            // 
            this.nudProbeScale.DecimalPlaces = 2;
            this.nudProbeScale.Location = new System.Drawing.Point(263, 150);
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
            this.label1.Location = new System.Drawing.Point(14, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Target Low Voltage(V):";
            // 
            // nudTargetLowV
            // 
            this.nudTargetLowV.DecimalPlaces = 2;
            this.nudTargetLowV.Location = new System.Drawing.Point(263, 43);
            this.nudTargetLowV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTargetLowV.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudTargetLowV.Name = "nudTargetLowV";
            this.nudTargetLowV.Size = new System.Drawing.Size(152, 25);
            this.nudTargetLowV.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(19, 298);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(167, 15);
            this.label11.TabIndex = 6;
            this.label11.Text = "Pulse Frequency(Hz):";
            // 
            // nudPulseFreq
            // 
            this.nudPulseFreq.DecimalPlaces = 2;
            this.nudPulseFreq.Location = new System.Drawing.Point(263, 296);
            this.nudPulseFreq.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudPulseFreq.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudPulseFreq.Name = "nudPulseFreq";
            this.nudPulseFreq.Size = new System.Drawing.Size(152, 25);
            this.nudPulseFreq.TabIndex = 3;
            this.nudPulseFreq.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudPulseDutyCycle
            // 
            this.nudPulseDutyCycle.DecimalPlaces = 2;
            this.nudPulseDutyCycle.Location = new System.Drawing.Point(263, 327);
            this.nudPulseDutyCycle.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudPulseDutyCycle.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudPulseDutyCycle.Name = "nudPulseDutyCycle";
            this.nudPulseDutyCycle.Size = new System.Drawing.Size(152, 25);
            this.nudPulseDutyCycle.TabIndex = 3;
            this.nudPulseDutyCycle.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(19, 329);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(167, 15);
            this.label12.TabIndex = 6;
            this.label12.Text = "Pulse Duty Cycle(%):";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(14, 76);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(119, 15);
            this.label13.TabIndex = 2;
            this.label13.Text = "Target Vpp(V):";
            // 
            // nudTargetVpp
            // 
            this.nudTargetVpp.DecimalPlaces = 2;
            this.nudTargetVpp.Location = new System.Drawing.Point(263, 74);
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
            this.nudTargetVpp.Size = new System.Drawing.Size(152, 25);
            this.nudTargetVpp.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(498, 45);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(159, 15);
            this.label9.TabIndex = 2;
            this.label9.Text = "Current SG High(V):";
            // 
            // tbCurrentSGHigh
            // 
            this.tbCurrentSGHigh.Location = new System.Drawing.Point(747, 45);
            this.tbCurrentSGHigh.Name = "tbCurrentSGHigh";
            this.tbCurrentSGHigh.Size = new System.Drawing.Size(152, 25);
            this.tbCurrentSGHigh.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(498, 73);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(151, 15);
            this.label10.TabIndex = 2;
            this.label10.Text = "Current SG Low(V):";
            // 
            // tbCurrentSGLow
            // 
            this.tbCurrentSGLow.Location = new System.Drawing.Point(747, 73);
            this.tbCurrentSGLow.Name = "tbCurrentSGLow";
            this.tbCurrentSGLow.Size = new System.Drawing.Size(152, 25);
            this.tbCurrentSGLow.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(498, 152);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(231, 31);
            this.label14.TabIndex = 2;
            this.label14.Text = "Current Measured Low(V):";
            // 
            // tbCurMeasuredLow
            // 
            this.tbCurMeasuredLow.Location = new System.Drawing.Point(747, 149);
            this.tbCurMeasuredLow.Name = "tbCurMeasuredLow";
            this.tbCurMeasuredLow.Size = new System.Drawing.Size(152, 25);
            this.tbCurMeasuredLow.TabIndex = 4;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(498, 196);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(135, 15);
            this.label15.TabIndex = 2;
            this.label15.Text = "Current Attn(%):";
            // 
            // tbAttn
            // 
            this.tbAttn.Location = new System.Drawing.Point(747, 196);
            this.tbAttn.Name = "tbAttn";
            this.tbAttn.Size = new System.Drawing.Size(152, 25);
            this.tbAttn.TabIndex = 4;
            // 
            // PulseCaliForm_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(918, 467);
            this.ControlBox = false;
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.tbCurMeasuredLow);
            this.Controls.Add(this.tbCurMeasuredHigh);
            this.Controls.Add(this.tbAttn);
            this.Controls.Add(this.tbCurrentSGLow);
            this.Controls.Add(this.tbCurrentSGHigh);
            this.Controls.Add(this.tbCurrentSGVpp);
            this.Controls.Add(this.nudUpperTorlarance);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudLowerTorlarance);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudPulseDutyCycle);
            this.Controls.Add(this.nudPulseFreq);
            this.Controls.Add(this.nudProbeScale);
            this.Controls.Add(this.nudStartV);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudTargetVpp);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.nudTargetLowV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudTargetHighV);
            this.Controls.Add(this.label2);
            this.Name = "PulseCaliForm_1";
            this.ShowIcon = false;
            this.Text = "PulseCaliForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetHighV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowerTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpperTorlarance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetLowV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPulseFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPulseDutyCycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetVpp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudTargetHighV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudStartV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbCurrentSGVpp;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudLowerTorlarance;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudUpperTorlarance;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbCurMeasuredHigh;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudProbeScale;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudTargetLowV;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown nudPulseFreq;
        private System.Windows.Forms.NumericUpDown nudPulseDutyCycle;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown nudTargetVpp;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbCurrentSGHigh;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbCurrentSGLow;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox tbCurMeasuredLow;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox tbAttn;
    }
}