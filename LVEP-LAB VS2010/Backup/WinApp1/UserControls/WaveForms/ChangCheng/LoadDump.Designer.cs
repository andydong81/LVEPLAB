namespace LFILAB.WaveForms
{
    partial class CCLoadDump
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCLoadDump));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbNegative = new System.Windows.Forms.CheckBox();
            this.nudUsStar = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudTd = new System.Windows.Forms.NumericUpDown();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudTr = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudUS = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudUA = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxTestType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxPowerSystem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsStar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbNegative);
            this.panel1.Controls.Add(this.nudUsStar);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudTd);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudTr);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudUS);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.nudUA);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cbxTestType);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbxPowerSystem);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudInterval);
            this.panel1.Controls.Add(this.nudTestCycles);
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
            // nudUsStar
            // 
            this.nudUsStar.DecimalPlaces = 1;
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
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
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
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // nudTr
            // 
            this.nudTr.DecimalPlaces = 3;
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
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // nudUS
            // 
            this.nudUS.DecimalPlaces = 1;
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
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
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
            12,
            0,
            0,
            0});
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // cbxTestType
            // 
            this.cbxTestType.FormattingEnabled = true;
            this.cbxTestType.Items.AddRange(new object[] {
            resources.GetString("cbxTestType.Items"),
            resources.GetString("cbxTestType.Items1")});
            resources.ApplyResources(this.cbxTestType, "cbxTestType");
            this.cbxTestType.Name = "cbxTestType";
            this.cbxTestType.SelectedIndexChanged += new System.EventHandler(this.cbxTestType_SelectedIndexChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cbxPowerSystem
            // 
            this.cbxPowerSystem.FormattingEnabled = true;
            this.cbxPowerSystem.Items.AddRange(new object[] {
            resources.GetString("cbxPowerSystem.Items"),
            resources.GetString("cbxPowerSystem.Items1")});
            resources.ApplyResources(this.cbxPowerSystem, "cbxPowerSystem");
            this.cbxPowerSystem.Name = "cbxPowerSystem";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudInterval
            // 
            this.nudInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudInterval.DecimalPlaces = 1;
            resources.ApplyResources(this.nudInterval, "nudInterval");
            this.nudInterval.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudInterval.Name = "nudInterval";
            this.nudInterval.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudTestCycles
            // 
            this.nudTestCycles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.nudTestCycles, "nudTestCycles");
            this.nudTestCycles.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudTestCycles.Name = "nudTestCycles";
            this.nudTestCycles.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // CCLoadDump
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCLoadDump";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsStar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTestCycles;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudInterval;
        private System.Windows.Forms.ComboBox cbxPowerSystem;
        private System.Windows.Forms.ComboBox cbxTestType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUsStar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudTd;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.NumericUpDown nudTr;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudUS;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudUA;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox cbNegative;
    }
}