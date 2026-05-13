namespace LFILAB.WaveForms
{
    partial class VW_EHV_10_Rapid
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VW_EHV_10_Rapid));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudDelayInterval = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudExp = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudTimes = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTd = new System.Windows.Forms.NumericUpDown();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudTr = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudUS = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelayInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AccessibleDescription = null;
            this.tableLayoutPanel1.AccessibleName = null;
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.BackgroundImage = null;
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Font = null;
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // waveChart1
            // 
            this.waveChart1.AccessibleDescription = null;
            this.waveChart1.AccessibleName = null;
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.BackgroundImage = null;
            this.waveChart1.Font = null;
            this.waveChart1.Name = "waveChart1";
            // 
            // panel1
            // 
            this.panel1.AccessibleDescription = null;
            this.panel1.AccessibleName = null;
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackgroundImage = null;
            this.panel1.Controls.Add(this.nudDelayInterval);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudExp);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudTimes);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudTd);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudTr);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudUS);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Font = null;
            this.panel1.Name = "panel1";
            // 
            // nudDelayInterval
            // 
            this.nudDelayInterval.AccessibleDescription = null;
            this.nudDelayInterval.AccessibleName = null;
            resources.ApplyResources(this.nudDelayInterval, "nudDelayInterval");
            this.nudDelayInterval.Font = null;
            this.nudDelayInterval.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudDelayInterval.Name = "nudDelayInterval";
            this.nudDelayInterval.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AccessibleDescription = null;
            this.label4.AccessibleName = null;
            resources.ApplyResources(this.label4, "label4");
            this.label4.Font = null;
            this.label4.Name = "label4";
            // 
            // nudExp
            // 
            this.nudExp.AccessibleDescription = null;
            this.nudExp.AccessibleName = null;
            resources.ApplyResources(this.nudExp, "nudExp");
            this.nudExp.Font = null;
            this.nudExp.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudExp.Name = "nudExp";
            this.nudExp.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudExp.ValueChanged += new System.EventHandler(this.nudExp_ValueChanged);
            // 
            // label1
            // 
            this.label1.AccessibleDescription = null;
            this.label1.AccessibleName = null;
            resources.ApplyResources(this.label1, "label1");
            this.label1.Font = null;
            this.label1.Name = "label1";
            // 
            // nudTimes
            // 
            this.nudTimes.AccessibleDescription = null;
            this.nudTimes.AccessibleName = null;
            resources.ApplyResources(this.nudTimes, "nudTimes");
            this.nudTimes.Font = null;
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
            this.label7.AccessibleDescription = null;
            this.label7.AccessibleName = null;
            resources.ApplyResources(this.label7, "label7");
            this.label7.Font = null;
            this.label7.Name = "label7";
            // 
            // nudAttn
            // 
            this.nudAttn.AccessibleDescription = null;
            this.nudAttn.AccessibleName = null;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.DecimalPlaces = 1;
            this.nudAttn.Font = null;
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label6
            // 
            this.label6.AccessibleDescription = null;
            this.label6.AccessibleName = null;
            resources.ApplyResources(this.label6, "label6");
            this.label6.Font = null;
            this.label6.Name = "label6";
            // 
            // nudTd
            // 
            this.nudTd.AccessibleDescription = null;
            this.nudTd.AccessibleName = null;
            resources.ApplyResources(this.nudTd, "nudTd");
            this.nudTd.DecimalPlaces = 3;
            this.nudTd.Font = null;
            this.nudTd.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTd.Name = "nudTd";
            this.nudTd.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudTd.ValueChanged += new System.EventHandler(this.nudUsminHoldingTime_ValueChanged);
            // 
            // nudSweepTimes
            // 
            this.nudSweepTimes.AccessibleDescription = null;
            this.nudSweepTimes.AccessibleName = null;
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Font = null;
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // nudTr
            // 
            this.nudTr.AccessibleDescription = null;
            this.nudTr.AccessibleName = null;
            resources.ApplyResources(this.nudTr, "nudTr");
            this.nudTr.DecimalPlaces = 4;
            this.nudTr.Font = null;
            this.nudTr.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTr.Name = "nudTr";
            this.nudTr.Value = new decimal(new int[] {
            67,
            0,
            0,
            262144});
            this.nudTr.ValueChanged += new System.EventHandler(this.nudFallHoldingTime_ValueChanged);
            // 
            // label3
            // 
            this.label3.AccessibleDescription = null;
            this.label3.AccessibleName = null;
            resources.ApplyResources(this.label3, "label3");
            this.label3.Font = null;
            this.label3.Name = "label3";
            // 
            // nudUS
            // 
            this.nudUS.AccessibleDescription = null;
            this.nudUS.AccessibleName = null;
            resources.ApplyResources(this.nudUS, "nudUS");
            this.nudUS.DecimalPlaces = 2;
            this.nudUS.Font = null;
            this.nudUS.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUS.Name = "nudUS";
            this.nudUS.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudUS.ValueChanged += new System.EventHandler(this.nudDropPercentage_ValueChanged);
            // 
            // label2
            // 
            this.label2.AccessibleDescription = null;
            this.label2.AccessibleName = null;
            resources.ApplyResources(this.label2, "label2");
            this.label2.Font = null;
            this.label2.Name = "label2";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // VW_EHV_10_Rapid
            // 
            this.AccessibleDescription = null;
            this.AccessibleName = null;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = null;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = null;
            this.Name = "VW_EHV_10_Rapid";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDelayInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudTd;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.NumericUpDown nudTr;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudUS;
        private System.Windows.Forms.Label label2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTimes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudExp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudDelayInterval;
        private System.Windows.Forms.Label label4;
    }
}