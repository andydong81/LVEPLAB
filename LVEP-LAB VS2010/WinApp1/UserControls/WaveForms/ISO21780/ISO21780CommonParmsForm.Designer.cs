namespace LFILAB
{
    partial class ISO21780CommonParmsForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.nudUn = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUb = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudUbmin = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudUbmax = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudTmin = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTmax = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudTrt = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbTmpr = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbTime = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tbHumidity = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbCurrent = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tbVoltage = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tbFreq = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudUn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUbmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUbmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrt)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "UN(V):";
            // 
            // nudUn
            // 
            this.nudUn.DecimalPlaces = 2;
            this.nudUn.Location = new System.Drawing.Point(109, 7);
            this.nudUn.Name = "nudUn";
            this.nudUn.Size = new System.Drawing.Size(120, 21);
            this.nudUn.TabIndex = 1;
            this.nudUn.Value = new decimal(new int[] {
            135,
            0,
            0,
            65536});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "UB(V):";
            // 
            // nudUb
            // 
            this.nudUb.DecimalPlaces = 2;
            this.nudUb.Location = new System.Drawing.Point(109, 34);
            this.nudUb.Name = "nudUb";
            this.nudUb.Size = new System.Drawing.Size(120, 21);
            this.nudUb.TabIndex = 1;
            this.nudUb.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "UBmin(V):";
            // 
            // nudUbmin
            // 
            this.nudUbmin.DecimalPlaces = 2;
            this.nudUbmin.Location = new System.Drawing.Point(109, 61);
            this.nudUbmin.Name = "nudUbmin";
            this.nudUbmin.Size = new System.Drawing.Size(120, 21);
            this.nudUbmin.TabIndex = 1;
            this.nudUbmin.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 0;
            this.label4.Text = "UBmax(V):";
            // 
            // nudUbmax
            // 
            this.nudUbmax.DecimalPlaces = 2;
            this.nudUbmax.Location = new System.Drawing.Point(109, 88);
            this.nudUbmax.Name = "nudUbmax";
            this.nudUbmax.Size = new System.Drawing.Size(120, 21);
            this.nudUbmax.TabIndex = 1;
            this.nudUbmax.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(310, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tmin(°C):";
            // 
            // nudTmin
            // 
            this.nudTmin.DecimalPlaces = 2;
            this.nudTmin.Location = new System.Drawing.Point(407, 7);
            this.nudTmin.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudTmin.Name = "nudTmin";
            this.nudTmin.Size = new System.Drawing.Size(120, 21);
            this.nudTmin.TabIndex = 1;
            this.nudTmin.Value = new decimal(new int[] {
            40,
            0,
            0,
            -2147483648});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(310, 36);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "Tmax(°C):";
            // 
            // nudTmax
            // 
            this.nudTmax.DecimalPlaces = 2;
            this.nudTmax.Location = new System.Drawing.Point(407, 34);
            this.nudTmax.Name = "nudTmax";
            this.nudTmax.Size = new System.Drawing.Size(120, 21);
            this.nudTmax.TabIndex = 1;
            this.nudTmax.Value = new decimal(new int[] {
            85,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(310, 63);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 12);
            this.label7.TabIndex = 0;
            this.label7.Text = "Trt(°C):";
            // 
            // nudTrt
            // 
            this.nudTrt.DecimalPlaces = 2;
            this.nudTrt.Location = new System.Drawing.Point(407, 61);
            this.nudTrt.Name = "nudTrt";
            this.nudTrt.Size = new System.Drawing.Size(120, 21);
            this.nudTrt.TabIndex = 1;
            this.nudTrt.Value = new decimal(new int[] {
            23,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbTmpr);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.tbTime);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.tbHumidity);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.tbCurrent);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.tbVoltage);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.tbFreq);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Location = new System.Drawing.Point(583, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(497, 115);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Torlarance";
            // 
            // tbTmpr
            // 
            this.tbTmpr.Location = new System.Drawing.Point(108, 41);
            this.tbTmpr.Name = "tbTmpr";
            this.tbTmpr.Size = new System.Drawing.Size(100, 21);
            this.tbTmpr.TabIndex = 1;
            this.tbTmpr.Text = "±2°C";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 44);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 12);
            this.label9.TabIndex = 0;
            this.label9.Text = "Temperature：";
            // 
            // tbTime
            // 
            this.tbTime.Location = new System.Drawing.Point(346, 14);
            this.tbTime.Name = "tbTime";
            this.tbTime.Size = new System.Drawing.Size(100, 21);
            this.tbTime.TabIndex = 1;
            this.tbTime.Text = "0%～5%";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(253, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 12);
            this.label11.TabIndex = 0;
            this.label11.Text = "Time:";
            // 
            // tbHumidity
            // 
            this.tbHumidity.Location = new System.Drawing.Point(108, 68);
            this.tbHumidity.Name = "tbHumidity";
            this.tbHumidity.Size = new System.Drawing.Size(100, 21);
            this.tbHumidity.TabIndex = 1;
            this.tbHumidity.Text = "±5%";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(15, 71);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 12);
            this.label10.TabIndex = 0;
            this.label10.Text = "Humidity:";
            // 
            // tbCurrent
            // 
            this.tbCurrent.Location = new System.Drawing.Point(346, 68);
            this.tbCurrent.Name = "tbCurrent";
            this.tbCurrent.Size = new System.Drawing.Size(100, 21);
            this.tbCurrent.TabIndex = 1;
            this.tbCurrent.Text = "±2%";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(253, 71);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(47, 12);
            this.label13.TabIndex = 0;
            this.label13.Text = "Current";
            // 
            // tbVoltage
            // 
            this.tbVoltage.Location = new System.Drawing.Point(346, 41);
            this.tbVoltage.Name = "tbVoltage";
            this.tbVoltage.Size = new System.Drawing.Size(100, 21);
            this.tbVoltage.TabIndex = 1;
            this.tbVoltage.Text = "±2%";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(253, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 12);
            this.label12.TabIndex = 0;
            this.label12.Text = "Voltage";
            // 
            // tbFreq
            // 
            this.tbFreq.Location = new System.Drawing.Point(108, 14);
            this.tbFreq.Name = "tbFreq";
            this.tbFreq.Size = new System.Drawing.Size(100, 21);
            this.tbFreq.TabIndex = 1;
            this.tbFreq.Text = "±1%";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 12);
            this.label8.TabIndex = 0;
            this.label8.Text = "Frequency:";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(14, 115);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ISO16750CommonParmsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1118, 150);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.nudUbmax);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudUbmin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudUb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nudTrt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.nudTmax);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudTmin);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudUn);
            this.Controls.Add(this.label1);
            this.Name = "ISO21780CommonParmsForm";
            this.ShowIcon = false;
            this.Text = "ISO21780BasicForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudUn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUbmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUbmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrt)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudUn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudUbmin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudUbmax;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudTmin;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTmax;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudTrt;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbTmpr;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbTime;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbHumidity;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbCurrent;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbVoltage;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbFreq;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnSave;
    }
}