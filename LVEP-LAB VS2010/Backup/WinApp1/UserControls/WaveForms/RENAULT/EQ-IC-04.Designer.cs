namespace LFILAB.WaveForms
{
    partial class RENAULT_EQ_IC_04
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RENAULT_EQ_IC_04));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nudCycles = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTd = new System.Windows.Forms.NumericUpDown();
            this.nudT3 = new System.Windows.Forms.NumericUpDown();
            this.nudT2 = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudPowerOffTime = new System.Windows.Forms.NumericUpDown();
            this.nudPowerOnTime = new System.Windows.Forms.NumericUpDown();
            this.nudT1 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudUA = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOffTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudCycles);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudTd);
            this.panel1.Controls.Add(this.nudT3);
            this.panel1.Controls.Add(this.nudT2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudPowerOffTime);
            this.panel1.Controls.Add(this.nudPowerOnTime);
            this.panel1.Controls.Add(this.nudT1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudUA);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudCycles
            // 
            resources.ApplyResources(this.nudCycles, "nudCycles");
            this.nudCycles.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudCycles.Name = "nudCycles";
            this.nudCycles.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCycles.ValueChanged += new System.EventHandler(this.nudCycles_ValueChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudTd
            // 
            this.nudTd.DecimalPlaces = 3;
            resources.ApplyResources(this.nudTd, "nudTd");
            this.nudTd.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTd.Name = "nudTd";
            this.nudTd.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudTd.ValueChanged += new System.EventHandler(this.nudTd_ValueChanged);
            // 
            // nudT3
            // 
            this.nudT3.DecimalPlaces = 4;
            resources.ApplyResources(this.nudT3, "nudT3");
            this.nudT3.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudT3.Name = "nudT3";
            this.nudT3.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudT3.ValueChanged += new System.EventHandler(this.nudT3_ValueChanged);
            // 
            // nudT2
            // 
            this.nudT2.DecimalPlaces = 4;
            resources.ApplyResources(this.nudT2, "nudT2");
            this.nudT2.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudT2.Name = "nudT2";
            this.nudT2.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.nudT2.ValueChanged += new System.EventHandler(this.nudT2_ValueChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudPowerOffTime
            // 
            this.nudPowerOffTime.DecimalPlaces = 4;
            resources.ApplyResources(this.nudPowerOffTime, "nudPowerOffTime");
            this.nudPowerOffTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudPowerOffTime.Name = "nudPowerOffTime";
            this.nudPowerOffTime.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudPowerOffTime.ValueChanged += new System.EventHandler(this.nudPowerOffTime_ValueChanged);
            // 
            // nudPowerOnTime
            // 
            this.nudPowerOnTime.DecimalPlaces = 4;
            resources.ApplyResources(this.nudPowerOnTime, "nudPowerOnTime");
            this.nudPowerOnTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudPowerOnTime.Name = "nudPowerOnTime";
            this.nudPowerOnTime.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudPowerOnTime.ValueChanged += new System.EventHandler(this.nudPowerOnTime_ValueChanged);
            // 
            // nudT1
            // 
            this.nudT1.DecimalPlaces = 4;
            resources.ApplyResources(this.nudT1, "nudT1");
            this.nudT1.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudT1.Name = "nudT1";
            this.nudT1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudT1.ValueChanged += new System.EventHandler(this.nudT1_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudUA
            // 
            this.nudUA.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUA, "nudUA");
            this.nudUA.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUA.Name = "nudUA";
            this.nudUA.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudUA.ValueChanged += new System.EventHandler(this.nudUA_ValueChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // RENAULT_EQ_IC_04
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "RENAULT_EQ_IC_04";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOffTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudTd;
        private System.Windows.Forms.NumericUpDown nudT1;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudUA;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudCycles;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudT3;
        private System.Windows.Forms.NumericUpDown nudT2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudPowerOnTime;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudPowerOffTime;
    }
}