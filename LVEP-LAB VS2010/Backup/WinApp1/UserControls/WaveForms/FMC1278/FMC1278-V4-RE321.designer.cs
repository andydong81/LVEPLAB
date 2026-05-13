namespace LFILAB.WaveForms
{
    partial class FMC1278_V4_RE321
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
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.nudPWMFreq = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTestTime = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudRiseFallTime = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudUb = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudDutyCycle = new System.Windows.Forms.NumericUpDown();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRiseFallTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDutyCycle)).BeginInit();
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
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1100, 396);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // waveChart1
            // 
            this.waveChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart1.Location = new System.Drawing.Point(3, 3);
            this.waveChart1.Name = "waveChart1";
            this.waveChart1.Size = new System.Drawing.Size(1094, 296);
            this.waveChart1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudPWMFreq);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudTestTime);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudRiseFallTime);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudUb);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudDutyCycle);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 305);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1094, 88);
            this.panel1.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(661, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 21;
            this.label3.Text = "Duty Cycle(%):";
            // 
            // nudPWMFreq
            // 
            this.nudPWMFreq.Location = new System.Drawing.Point(476, 46);
            this.nudPWMFreq.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPWMFreq.Name = "nudPWMFreq";
            this.nudPWMFreq.Size = new System.Drawing.Size(120, 21);
            this.nudPWMFreq.TabIndex = 20;
            this.nudPWMFreq.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPWMFreq.ValueChanged += new System.EventHandler(this.nudPWMFreq_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(364, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 12);
            this.label6.TabIndex = 19;
            this.label6.Text = "PWM Freq(Hz):";
            // 
            // nudTestTime
            // 
            this.nudTestTime.Location = new System.Drawing.Point(777, 44);
            this.nudTestTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTestTime.Name = "nudTestTime";
            this.nudTestTime.Size = new System.Drawing.Size(120, 21);
            this.nudTestTime.TabIndex = 20;
            this.nudTestTime.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudTestTime.ValueChanged += new System.EventHandler(this.nudTestTime_ValueChanged_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(665, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 12);
            this.label4.TabIndex = 19;
            this.label4.Text = "Test Time(s):";
            // 
            // nudRiseFallTime
            // 
            this.nudRiseFallTime.DecimalPlaces = 2;
            this.nudRiseFallTime.Location = new System.Drawing.Point(135, 44);
            this.nudRiseFallTime.Name = "nudRiseFallTime";
            this.nudRiseFallTime.Size = new System.Drawing.Size(120, 21);
            this.nudRiseFallTime.TabIndex = 20;
            this.nudRiseFallTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRiseFallTime.ValueChanged += new System.EventHandler(this.nudRiseFallTime_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 12);
            this.label1.TabIndex = 19;
            this.label1.Text = "Rise/Fall Time(ms):";
            // 
            // nudUb
            // 
            this.nudUb.DecimalPlaces = 1;
            this.nudUb.Location = new System.Drawing.Point(135, 8);
            this.nudUb.Name = "nudUb";
            this.nudUb.Size = new System.Drawing.Size(120, 21);
            this.nudUb.TabIndex = 18;
            this.nudUb.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudUb.ValueChanged += new System.EventHandler(this.nudUb_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 17;
            this.label2.Text = "Ub(V):";
            // 
            // nudDutyCycle
            // 
            this.nudDutyCycle.DecimalPlaces = 1;
            this.nudDutyCycle.Location = new System.Drawing.Point(777, 3);
            this.nudDutyCycle.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudDutyCycle.Name = "nudDutyCycle";
            this.nudDutyCycle.Size = new System.Drawing.Size(120, 21);
            this.nudDutyCycle.TabIndex = 11;
            this.nudDutyCycle.Value = new decimal(new int[] {
            34,
            0,
            0,
            0});
            this.nudDutyCycle.ValueChanged += new System.EventHandler(this.nudDutyCycle_ValueChanged);
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            this.nudAttn.Location = new System.Drawing.Point(476, 3);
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
            this.label5.Location = new System.Drawing.Point(360, 9);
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
            // FMC1278_V4_RE321
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FMC1278_V4_RE321";
            this.Size = new System.Drawing.Size(1100, 396);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRiseFallTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDutyCycle)).EndInit();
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
        private System.Windows.Forms.NumericUpDown nudUb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTestTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudRiseFallTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudDutyCycle;
        private System.Windows.Forms.NumericUpDown nudPWMFreq;
        private System.Windows.Forms.Label label6;
    }
}