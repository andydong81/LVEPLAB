namespace LFILAB.WaveForms
{
    partial class ISO7637_2_Pulse1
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
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbxPS = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.nudPowerOffTime = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.nudPowerOnTime = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudCycles = new System.Windows.Forms.NumericUpDown();
            this.nudT3 = new System.Windows.Forms.NumericUpDown();
            this.nudT2 = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.nudtd = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.nudT1 = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudtr = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUS = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUA = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOffTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudtd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudtr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).BeginInit();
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
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1141, 379);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbxPS);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.nudPowerOffTime);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.nudPowerOnTime);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.nudCycles);
            this.panel1.Controls.Add(this.nudT3);
            this.panel1.Controls.Add(this.nudT2);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.nudtd);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudT1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudtr);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudUS);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUA);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 282);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1135, 94);
            this.panel1.TabIndex = 1;
            // 
            // cbxPS
            // 
            this.cbxPS.FormattingEnabled = true;
            this.cbxPS.Items.AddRange(new object[] {
            "12V",
            "24V"});
            this.cbxPS.Location = new System.Drawing.Point(70, 63);
            this.cbxPS.Name = "cbxPS";
            this.cbxPS.Size = new System.Drawing.Size(121, 20);
            this.cbxPS.TabIndex = 20;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(10, 65);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(23, 12);
            this.label12.TabIndex = 19;
            this.label12.Text = "PS:";
            // 
            // nudPowerOffTime
            // 
            this.nudPowerOffTime.Location = new System.Drawing.Point(1009, 35);
            this.nudPowerOffTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPowerOffTime.Name = "nudPowerOffTime";
            this.nudPowerOffTime.Size = new System.Drawing.Size(120, 21);
            this.nudPowerOffTime.TabIndex = 18;
            this.nudPowerOffTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPowerOffTime.ValueChanged += new System.EventHandler(this.nudPowerOffTime_ValueChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(895, 39);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(113, 12);
            this.label10.TabIndex = 17;
            this.label10.Text = "Power Off Time(s):";
            // 
            // nudPowerOnTime
            // 
            this.nudPowerOnTime.Location = new System.Drawing.Point(1009, 9);
            this.nudPowerOnTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPowerOnTime.Name = "nudPowerOnTime";
            this.nudPowerOnTime.Size = new System.Drawing.Size(120, 21);
            this.nudPowerOnTime.TabIndex = 18;
            this.nudPowerOnTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPowerOnTime.ValueChanged += new System.EventHandler(this.nudPowerOnTime_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(895, 13);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(107, 12);
            this.label9.TabIndex = 17;
            this.label9.Text = "Power On Time(s):";
            // 
            // nudCycles
            // 
            this.nudCycles.Location = new System.Drawing.Point(756, 35);
            this.nudCycles.Name = "nudCycles";
            this.nudCycles.Size = new System.Drawing.Size(120, 21);
            this.nudCycles.TabIndex = 16;
            this.nudCycles.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCycles.ValueChanged += new System.EventHandler(this.nudCycles_ValueChanged);
            // 
            // nudT3
            // 
            this.nudT3.DecimalPlaces = 2;
            this.nudT3.Location = new System.Drawing.Point(509, 63);
            this.nudT3.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudT3.Name = "nudT3";
            this.nudT3.Size = new System.Drawing.Size(120, 21);
            this.nudT3.TabIndex = 15;
            this.nudT3.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudT3.ValueChanged += new System.EventHandler(this.nudtd_ValueChanged);
            // 
            // nudT2
            // 
            this.nudT2.DecimalPlaces = 2;
            this.nudT2.Location = new System.Drawing.Point(509, 36);
            this.nudT2.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudT2.Name = "nudT2";
            this.nudT2.Size = new System.Drawing.Size(120, 21);
            this.nudT2.TabIndex = 15;
            this.nudT2.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nudT2.ValueChanged += new System.EventHandler(this.nudtd_ValueChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(438, 67);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 12);
            this.label11.TabIndex = 14;
            this.label11.Text = "t3(us):";
            // 
            // nudtd
            // 
            this.nudtd.DecimalPlaces = 2;
            this.nudtd.Location = new System.Drawing.Point(303, 35);
            this.nudtd.Name = "nudtd";
            this.nudtd.Size = new System.Drawing.Size(120, 21);
            this.nudtd.TabIndex = 15;
            this.nudtd.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudtd.ValueChanged += new System.EventHandler(this.nudtd_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(438, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 12);
            this.label4.TabIndex = 14;
            this.label4.Text = "t2(ms):";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(232, 39);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 12);
            this.label7.TabIndex = 14;
            this.label7.Text = "td(ms):";
            // 
            // nudT1
            // 
            this.nudT1.DecimalPlaces = 2;
            this.nudT1.Location = new System.Drawing.Point(509, 10);
            this.nudT1.Name = "nudT1";
            this.nudT1.Size = new System.Drawing.Size(120, 21);
            this.nudT1.TabIndex = 15;
            this.nudT1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudT1.ValueChanged += new System.EventHandler(this.nudtr_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(438, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 14;
            this.label3.Text = "t1(s):";
            // 
            // nudtr
            // 
            this.nudtr.DecimalPlaces = 2;
            this.nudtr.Location = new System.Drawing.Point(303, 9);
            this.nudtr.Name = "nudtr";
            this.nudtr.Size = new System.Drawing.Size(120, 21);
            this.nudtr.TabIndex = 15;
            this.nudtr.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudtr.ValueChanged += new System.EventHandler(this.nudtr_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(232, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 12);
            this.label6.TabIndex = 14;
            this.label6.Text = "tr(us):";
            // 
            // nudUS
            // 
            this.nudUS.DecimalPlaces = 2;
            this.nudUS.Location = new System.Drawing.Point(70, 36);
            this.nudUS.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudUS.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudUS.Name = "nudUS";
            this.nudUS.Size = new System.Drawing.Size(120, 21);
            this.nudUS.TabIndex = 13;
            this.nudUS.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudUS.ValueChanged += new System.EventHandler(this.nudUS_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 12;
            this.label2.Text = "US(V):";
            // 
            // nudUA
            // 
            this.nudUA.DecimalPlaces = 2;
            this.nudUA.Location = new System.Drawing.Point(70, 9);
            this.nudUA.Name = "nudUA";
            this.nudUA.Size = new System.Drawing.Size(120, 21);
            this.nudUA.TabIndex = 13;
            this.nudUA.Value = new decimal(new int[] {
            135,
            0,
            0,
            65536});
            this.nudUA.ValueChanged += new System.EventHandler(this.nudUA_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 12;
            this.label1.Text = "UA(V):";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 2;
            this.nudAttn.Location = new System.Drawing.Point(756, 9);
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
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(646, 39);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 12);
            this.label8.TabIndex = 3;
            this.label8.Text = "Test Cycles:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(646, 13);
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
            // timer1
            // 
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 3000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // waveChart1
            // 
            this.waveChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart1.Location = new System.Drawing.Point(3, 3);
            this.waveChart1.Name = "waveChart1";
            this.waveChart1.Size = new System.Drawing.Size(1135, 273);
            this.waveChart1.TabIndex = 0;
            // 
            // ISO7637_2_Pulse1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ISO7637_2_Pulse1";
            this.Size = new System.Drawing.Size(1141, 379);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOffTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudtd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudtr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).EndInit();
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
        private System.Windows.Forms.NumericUpDown nudUS;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUA;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudCycles;
        private System.Windows.Forms.NumericUpDown nudtd;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudtr;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudPowerOffTime;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudPowerOnTime;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudT3;
        private System.Windows.Forms.NumericUpDown nudT2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudT1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxPS;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}