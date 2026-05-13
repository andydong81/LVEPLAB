namespace LFILAB.WaveForms
{
    partial class CATL_Square_voltage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CATL_Square_voltage));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudLogStep = new System.Windows.Forms.NumericUpDown();
            this.nudLINStep = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxSweepMode = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxWaveForm = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUsmax = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudSweepTimes = new System.Windows.Forms.NumericUpDown();
            this.nudUpp = new System.Windows.Forms.NumericUpDown();
            this.lblSweepTimes = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudSweepDuration = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudStopFreq = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudStartFreq = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLogStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLINStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSweepTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSweepDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartFreq)).BeginInit();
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
            this.panel1.Controls.Add(this.nudLogStep);
            this.panel1.Controls.Add(this.nudLINStep);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.cbxSweepMode);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cbxWaveForm);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudUsmax);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudUpp);
            this.panel1.Controls.Add(this.lblSweepTimes);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudSweepDuration);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudStopFreq);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudStartFreq);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // nudLogStep
            // 
            this.nudLogStep.DecimalPlaces = 3;
            resources.ApplyResources(this.nudLogStep, "nudLogStep");
            this.nudLogStep.Name = "nudLogStep";
            this.nudLogStep.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudLogStep.ValueChanged += new System.EventHandler(this.nudLogStep_ValueChanged);
            // 
            // nudLINStep
            // 
            this.nudLINStep.DecimalPlaces = 3;
            resources.ApplyResources(this.nudLINStep, "nudLINStep");
            this.nudLINStep.Name = "nudLINStep";
            this.nudLINStep.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudLINStep.ValueChanged += new System.EventHandler(this.nudLINStep_ValueChanged);
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // cbxSweepMode
            // 
            this.cbxSweepMode.FormattingEnabled = true;
            this.cbxSweepMode.Items.AddRange(new object[] {
            resources.GetString("cbxSweepMode.Items"),
            resources.GetString("cbxSweepMode.Items1")});
            resources.ApplyResources(this.cbxSweepMode, "cbxSweepMode");
            this.cbxSweepMode.Name = "cbxSweepMode";
            this.cbxSweepMode.SelectedIndexChanged += new System.EventHandler(this.cbxSweepMode_SelectedIndexChanged);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // cbxWaveForm
            // 
            this.cbxWaveForm.FormattingEnabled = true;
            this.cbxWaveForm.Items.AddRange(new object[] {
            resources.GetString("cbxWaveForm.Items"),
            resources.GetString("cbxWaveForm.Items1")});
            resources.ApplyResources(this.cbxWaveForm, "cbxWaveForm");
            this.cbxWaveForm.Name = "cbxWaveForm";
            this.cbxWaveForm.SelectedIndexChanged += new System.EventHandler(this.cbxWaveForm_SelectedIndexChanged);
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
            this.nudAttn.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            20,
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
            // nudUsmax
            // 
            this.nudUsmax.DecimalPlaces = 2;
            resources.ApplyResources(this.nudUsmax, "nudUsmax");
            this.nudUsmax.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUsmax.Name = "nudUsmax";
            this.nudUsmax.Value = new decimal(new int[] {
            9,
            0,
            0,
            0});
            this.nudUsmax.ValueChanged += new System.EventHandler(this.nudUsmax_ValueChanged);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudSweepTimes.Name = "nudSweepTimes";
            this.nudSweepTimes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudUpp
            // 
            this.nudUpp.DecimalPlaces = 2;
            resources.ApplyResources(this.nudUpp, "nudUpp");
            this.nudUpp.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUpp.Name = "nudUpp";
            this.nudUpp.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudUpp.ValueChanged += new System.EventHandler(this.nudSweepDuration_ValueChanged);
            // 
            // lblSweepTimes
            // 
            resources.ApplyResources(this.lblSweepTimes, "lblSweepTimes");
            this.lblSweepTimes.Name = "lblSweepTimes";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudSweepDuration
            // 
            this.nudSweepDuration.DecimalPlaces = 6;
            resources.ApplyResources(this.nudSweepDuration, "nudSweepDuration");
            this.nudSweepDuration.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudSweepDuration.Name = "nudSweepDuration";
            this.nudSweepDuration.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudSweepDuration.ValueChanged += new System.EventHandler(this.nudSweepDuration_ValueChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudStopFreq
            // 
            resources.ApplyResources(this.nudStopFreq, "nudStopFreq");
            this.nudStopFreq.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudStopFreq.Name = "nudStopFreq";
            this.nudStopFreq.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudStopFreq.ValueChanged += new System.EventHandler(this.nudStopFreq_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudStartFreq
            // 
            resources.ApplyResources(this.nudStartFreq, "nudStartFreq");
            this.nudStartFreq.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudStartFreq.Name = "nudStartFreq";
            this.nudStartFreq.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudStartFreq.ValueChanged += new System.EventHandler(this.nudStartFreq_ValueChanged);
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
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // CATL_Square_voltage
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CATL_Square_voltage";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLogStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLINStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUsmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSweepTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSweepDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartFreq)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudStartFreq;
        private System.Windows.Forms.NumericUpDown nudSweepDuration;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudStopFreq;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudSweepTimes;
        private System.Windows.Forms.Label lblSweepTimes;
        private WaveChart waveChart1;
        private System.Windows.Forms.NumericUpDown nudUsmax;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudUpp;
        private System.Windows.Forms.Label label4;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbxWaveForm;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxSweepMode;
        private System.Windows.Forms.NumericUpDown nudLogStep;
        private System.Windows.Forms.NumericUpDown nudLINStep;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
    }
}