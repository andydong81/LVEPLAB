namespace LFILAB.WaveForms
{
    partial class VinFastPulseHV1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VinFastPulseHV1));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOutput = new System.Windows.Forms.Button();
            this.btnTr = new System.Windows.Forms.Button();
            this.nudTd = new System.Windows.Forms.NumericUpDown();
            this.nudT = new System.Windows.Forms.NumericUpDown();
            this.nudTimes = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudUs = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUA = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs)).BeginInit();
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
            this.panel1.Controls.Add(this.btnOutput);
            this.panel1.Controls.Add(this.btnTr);
            this.panel1.Controls.Add(this.nudTd);
            this.panel1.Controls.Add(this.nudT);
            this.panel1.Controls.Add(this.nudTimes);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudUs);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUA);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // btnOutput
            // 
            resources.ApplyResources(this.btnOutput, "btnOutput");
            this.btnOutput.Name = "btnOutput";
            this.btnOutput.UseVisualStyleBackColor = true;
            this.btnOutput.Click += new System.EventHandler(this.btnOutput_Click);
            // 
            // btnTr
            // 
            resources.ApplyResources(this.btnTr, "btnTr");
            this.btnTr.Name = "btnTr";
            this.btnTr.UseVisualStyleBackColor = true;
            this.btnTr.Click += new System.EventHandler(this.btnTr_Click);
            // 
            // nudTd
            // 
            this.nudTd.DecimalPlaces = 2;
            resources.ApplyResources(this.nudTd, "nudTd");
            this.nudTd.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudTd.Name = "nudTd";
            this.nudTd.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudTd.ValueChanged += new System.EventHandler(this.nudTd_ValueChanged);
            // 
            // nudT
            // 
            this.nudT.DecimalPlaces = 2;
            resources.ApplyResources(this.nudT, "nudT");
            this.nudT.Name = "nudT";
            this.nudT.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudT.ValueChanged += new System.EventHandler(this.nudt2_ValueChanged);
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
            this.nudTimes.ValueChanged += new System.EventHandler(this.nudTimes_ValueChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // nudUs
            // 
            this.nudUs.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUs, "nudUs");
            this.nudUs.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUs.Name = "nudUs";
            this.nudUs.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudUs.ValueChanged += new System.EventHandler(this.nudUs_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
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
            // VinFastPulseHV1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "VinFastPulseHV1";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudUA;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTimes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudT;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.NumericUpDown nudUs;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudTd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTr;
        private System.Windows.Forms.Button btnOutput;
    }
}