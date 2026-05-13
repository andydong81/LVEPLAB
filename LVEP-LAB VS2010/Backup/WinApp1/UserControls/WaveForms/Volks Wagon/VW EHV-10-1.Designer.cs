namespace LFILAB.WaveForms
{
    partial class VW_EHV_10_Load_dump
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VW_EHV_10_Load_dump));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbNegative = new System.Windows.Forms.CheckBox();
            this.nudDelayInterval = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudTimes = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUsStar = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudTd = new System.Windows.Forms.NumericUpDown();
            this.nudPeriod = new System.Windows.Forms.NumericUpDown();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudTr = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudUS = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUA = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelayInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsStar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).BeginInit();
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
            this.panel1.Controls.Add(this.cbNegative);
            this.panel1.Controls.Add(this.nudDelayInterval);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.nudTimes);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudUsStar);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudTd);
            this.panel1.Controls.Add(this.nudPeriod);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudTr);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudUS);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUA);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // cbNegative
            // 
            resources.ApplyResources(this.cbNegative, "cbNegative");
            this.cbNegative.Name = "cbNegative";
            this.cbNegative.UseVisualStyleBackColor = true;
            this.cbNegative.CheckedChanged += new System.EventHandler(this.cbNegative_CheckedChanged);
            // 
            // nudDelayInterval
            // 
            this.nudDelayInterval.DecimalPlaces = 3;
            resources.ApplyResources(this.nudDelayInterval, "nudDelayInterval");
            this.nudDelayInterval.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudDelayInterval.Name = "nudDelayInterval";
            this.nudDelayInterval.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // nudTimes
            // 
            resources.ApplyResources(this.nudTimes, "nudTimes");
            this.nudTimes.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTimes.Name = "nudTimes";
            this.nudTimes.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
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
            // nudUsStar
            // 
            this.nudUsStar.DecimalPlaces = 2;
            resources.ApplyResources(this.nudUsStar, "nudUsStar");
            this.nudUsStar.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUsStar.Name = "nudUsStar";
            this.nudUsStar.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.nudUsStar.ValueChanged += new System.EventHandler(this.nudUsStar_ValueChanged);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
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
            300,
            0,
            0,
            0});
            this.nudTd.ValueChanged += new System.EventHandler(this.nudUsminHoldingTime_ValueChanged);
            // 
            // nudPeriod
            // 
            this.nudPeriod.DecimalPlaces = 4;
            resources.ApplyResources(this.nudPeriod, "nudPeriod");
            this.nudPeriod.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudPeriod.Name = "nudPeriod";
            this.nudPeriod.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudPeriod.ValueChanged += new System.EventHandler(this.nudStartingTime_ValueChanged);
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
            // nudTr
            // 
            this.nudTr.DecimalPlaces = 4;
            resources.ApplyResources(this.nudTr, "nudTr");
            this.nudTr.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTr.Name = "nudTr";
            this.nudTr.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudTr.ValueChanged += new System.EventHandler(this.nudFallHoldingTime_ValueChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudUS
            // 
            this.nudUS.DecimalPlaces = 2;
            resources.ApplyResources(this.nudUS, "nudUS");
            this.nudUS.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUS.Name = "nudUS";
            this.nudUS.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.nudUS.ValueChanged += new System.EventHandler(this.nudDropPercentage_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudUA
            // 
            this.nudUA.DecimalPlaces = 2;
            resources.ApplyResources(this.nudUA, "nudUA");
            this.nudUA.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUA.Name = "nudUA";
            this.nudUA.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudUA.ValueChanged += new System.EventHandler(this.nudUsmin_ValueChanged);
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
            // VW_EHV_10_Load_dump
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "VW_EHV_10_Load_dump";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelayInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsStar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudTd;
        private System.Windows.Forms.NumericUpDown nudPeriod;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudTr;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudUS;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUA;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudUsStar;
        private System.Windows.Forms.Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTimes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox cbNegative;
        private System.Windows.Forms.NumericUpDown nudDelayInterval;
        private System.Windows.Forms.Label label8;
    }
}