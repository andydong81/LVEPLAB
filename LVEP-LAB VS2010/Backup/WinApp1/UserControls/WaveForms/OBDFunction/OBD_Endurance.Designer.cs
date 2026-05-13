namespace LFILAB.WaveForms
{
    partial class OBD_Endurance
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
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.cbxTest = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nudCycles = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.nudU1 = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.waveChart2 = new LFILAB.WaveForms.WaveChart();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.nudPowerOnTime = new System.Windows.Forms.NumericUpDown();
            this.nudTnorm = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudPWMVoltage = new System.Windows.Forms.NumericUpDown();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.nudCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudU1)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTnorm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMVoltage)).BeginInit();
            this.SuspendLayout();
            // 
            // waveChart1
            // 
            this.waveChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart1.Location = new System.Drawing.Point(3, 3);
            this.waveChart1.Name = "waveChart1";
            this.waveChart1.Size = new System.Drawing.Size(1307, 278);
            this.waveChart1.TabIndex = 0;
            // 
            // cbxTest
            // 
            this.cbxTest.FormattingEnabled = true;
            this.cbxTest.Location = new System.Drawing.Point(67, 44);
            this.cbxTest.Name = "cbxTest";
            this.cbxTest.Size = new System.Drawing.Size(286, 20);
            this.cbxTest.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 10;
            this.label1.Text = "Test:";
            // 
            // nudCycles
            // 
            this.nudCycles.Location = new System.Drawing.Point(699, 12);
            this.nudCycles.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.nudCycles.Name = "nudCycles";
            this.nudCycles.Size = new System.Drawing.Size(87, 21);
            this.nudCycles.TabIndex = 9;
            this.nudCycles.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(616, 16);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(77, 12);
            this.label16.TabIndex = 8;
            this.label16.Text = "Test Cycles:";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            this.nudAttn.Location = new System.Drawing.Point(504, 12);
            this.nudAttn.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Size = new System.Drawing.Size(87, 21);
            this.nudAttn.TabIndex = 5;
            this.nudAttn.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(406, 14);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 12);
            this.label13.TabIndex = 3;
            this.label13.Text = "Attn(%):";
            // 
            // nudU1
            // 
            this.nudU1.DecimalPlaces = 1;
            this.nudU1.Location = new System.Drawing.Point(67, 12);
            this.nudU1.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudU1.Name = "nudU1";
            this.nudU1.Size = new System.Drawing.Size(87, 21);
            this.nudU1.TabIndex = 1;
            this.nudU1.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudU1.ValueChanged += new System.EventHandler(this.nudU1_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 0;
            this.label7.Text = "U1(V):";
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
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.InsetDouble;
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.tabControl2, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel3, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1333, 401);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(6, 6);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1321, 310);
            this.tabControl2.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.waveChart1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1313, 284);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "WaveForm1";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.waveChart2);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1313, 284);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "WaveForm2";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // waveChart2
            // 
            this.waveChart2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart2.Location = new System.Drawing.Point(3, 3);
            this.waveChart2.Name = "waveChart2";
            this.waveChart2.Size = new System.Drawing.Size(1307, 278);
            this.waveChart2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.cbxTest);
            this.panel3.Controls.Add(this.nudU1);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.nudPowerOnTime);
            this.panel3.Controls.Add(this.nudTnorm);
            this.panel3.Controls.Add(this.nudCycles);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label16);
            this.panel3.Controls.Add(this.nudPWMVoltage);
            this.panel3.Controls.Add(this.nudAttn);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(6, 325);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1321, 70);
            this.panel3.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(406, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 12);
            this.label3.TabIndex = 12;
            this.label3.Text = "PWM Voltage(V):";
            // 
            // nudPowerOnTime
            // 
            this.nudPowerOnTime.Location = new System.Drawing.Point(929, 12);
            this.nudPowerOnTime.Name = "nudPowerOnTime";
            this.nudPowerOnTime.Size = new System.Drawing.Size(87, 21);
            this.nudPowerOnTime.TabIndex = 9;
            this.nudPowerOnTime.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // nudTnorm
            // 
            this.nudTnorm.Location = new System.Drawing.Point(266, 14);
            this.nudTnorm.Name = "nudTnorm";
            this.nudTnorm.Size = new System.Drawing.Size(87, 21);
            this.nudTnorm.TabIndex = 9;
            this.nudTnorm.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(183, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 8;
            this.label4.Text = "Tnorm(s):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(834, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 12);
            this.label2.TabIndex = 8;
            this.label2.Text = "Power On Time:";
            // 
            // nudPWMVoltage
            // 
            this.nudPWMVoltage.DecimalPlaces = 1;
            this.nudPWMVoltage.Location = new System.Drawing.Point(504, 42);
            this.nudPWMVoltage.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPWMVoltage.Name = "nudPWMVoltage";
            this.nudPWMVoltage.Size = new System.Drawing.Size(87, 21);
            this.nudPWMVoltage.TabIndex = 1;
            this.nudPWMVoltage.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudPWMVoltage.ValueChanged += new System.EventHandler(this.nudU2_ValueChanged);
            // 
            // timer2
            // 
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // OBD_Endurance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel3);
            this.Name = "OBD_Endurance";
            this.Size = new System.Drawing.Size(1333, 401);
            ((System.ComponentModel.ISupportInitialize)(this.nudCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudU1)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTnorm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMVoltage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private WaveChart waveChart1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudU1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudCycles;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ComboBox cbxTest;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private WaveChart waveChart2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.NumericUpDown nudPowerOnTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudPWMVoltage;
        private System.Windows.Forms.NumericUpDown nudTnorm;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Timer timer2;
    }
}