namespace LFILAB.WaveForms
{
    partial class CCMonentaryDrop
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCMonentaryDrop));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudUsmin = new System.Windows.Forms.NumericUpDown();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudFallingLevel = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudRisingTime = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudFallingTime = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxPowerSystem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRisingTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingTime)).BeginInit();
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
            this.panel1.Controls.Add(this.nudUsmin);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudFallingLevel);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudRisingTime);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudFallingTime);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cbxPowerSystem);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudInterval);
            this.panel1.Controls.Add(this.nudTestCycles);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // nudUsmin
            // 
            this.nudUsmin.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUsmin, "nudUsmin");
            this.nudUsmin.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUsmin.Name = "nudUsmin";
            this.nudUsmin.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // nudFallingLevel
            // 
            this.nudFallingLevel.DecimalPlaces = 1;
            resources.ApplyResources(this.nudFallingLevel, "nudFallingLevel");
            this.nudFallingLevel.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudFallingLevel.Name = "nudFallingLevel";
            this.nudFallingLevel.Value = new decimal(new int[] {
            45,
            0,
            0,
            65536});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudRisingTime
            // 
            this.nudRisingTime.DecimalPlaces = 2;
            resources.ApplyResources(this.nudRisingTime, "nudRisingTime");
            this.nudRisingTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudRisingTime.Name = "nudRisingTime";
            this.nudRisingTime.Value = new decimal(new int[] {
            101,
            0,
            0,
            65536});
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // nudFallingTime
            // 
            this.nudFallingTime.DecimalPlaces = 2;
            resources.ApplyResources(this.nudFallingTime, "nudFallingTime");
            this.nudFallingTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudFallingTime.Name = "nudFallingTime";
            this.nudFallingTime.Value = new decimal(new int[] {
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
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // CCMonentaryDrop
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCMonentaryDrop";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRisingTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallingTime)).EndInit();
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
        private System.Windows.Forms.NumericUpDown nudUsmin;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.NumericUpDown nudFallingLevel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudRisingTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudFallingTime;
        private System.Windows.Forms.Label label8;
    }
}