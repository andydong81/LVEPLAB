namespace LFILAB.WaveForms
{
    partial class CCVoltageDropReset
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCVoltageDropReset));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbxPowerSystem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.nudUsminHoldingTime = new System.Windows.Forms.NumericUpDown();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudFallHoldingTime = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudDropPercentage = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudUsmin = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsminHoldingTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallHoldingTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDropPercentage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmin)).BeginInit();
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
            this.panel1.Controls.Add(this.nudUsminHoldingTime);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudFallHoldingTime);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudDropPercentage);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudUsmin);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cbxPowerSystem);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudInterval);
            this.panel1.Controls.Add(this.nudTestCycles);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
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
            // nudUsminHoldingTime
            // 
            this.nudUsminHoldingTime.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUsminHoldingTime, "nudUsminHoldingTime");
            this.nudUsminHoldingTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUsminHoldingTime.Name = "nudUsminHoldingTime";
            this.nudUsminHoldingTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // nudFallHoldingTime
            // 
            this.nudFallHoldingTime.DecimalPlaces = 3;
            resources.ApplyResources(this.nudFallHoldingTime, "nudFallHoldingTime");
            this.nudFallHoldingTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudFallHoldingTime.Name = "nudFallHoldingTime";
            this.nudFallHoldingTime.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudDropPercentage
            // 
            resources.ApplyResources(this.nudDropPercentage, "nudDropPercentage");
            this.nudDropPercentage.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudDropPercentage.Name = "nudDropPercentage";
            this.nudDropPercentage.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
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
            24,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // CCVoltageDropReset
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCVoltageDropReset";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsminHoldingTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallHoldingTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDropPercentage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmin)).EndInit();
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
        private System.Windows.Forms.NumericUpDown nudUsminHoldingTime;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.NumericUpDown nudFallHoldingTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudDropPercentage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudUsmin;
        private System.Windows.Forms.Label label6;
    }
}