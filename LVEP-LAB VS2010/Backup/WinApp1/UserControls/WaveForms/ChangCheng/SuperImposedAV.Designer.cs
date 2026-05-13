namespace LFILAB.WaveForms
{
    partial class CCSuperImposedAV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCSuperImposedAV));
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
            this.label2 = new System.Windows.Forms.Label();
            this.nudU = new System.Windows.Forms.NumericUpDown();
            this.nudUpp = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nudStartFreq = new System.Windows.Forms.NumericUpDown();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.nudStopFreq = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudStep = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudDwellTime = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDwellTime)).BeginInit();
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
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbxPowerSystem);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudDwellTime);
            this.panel1.Controls.Add(this.nudUpp);
            this.panel1.Controls.Add(this.nudStep);
            this.panel1.Controls.Add(this.nudStopFreq);
            this.panel1.Controls.Add(this.nudStartFreq);
            this.panel1.Controls.Add(this.nudU);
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
            5,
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
            5,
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudU
            // 
            this.nudU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudU.DecimalPlaces = 1;
            resources.ApplyResources(this.nudU, "nudU");
            this.nudU.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudU.Name = "nudU";
            this.nudU.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudUpp
            // 
            this.nudUpp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudUpp.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUpp, "nudUpp");
            this.nudUpp.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudUpp.Name = "nudUpp";
            this.nudUpp.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudStartFreq
            // 
            this.nudStartFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStartFreq.DecimalPlaces = 2;
            resources.ApplyResources(this.nudStartFreq, "nudStartFreq");
            this.nudStartFreq.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudStartFreq.Name = "nudStartFreq";
            this.nudStartFreq.Value = new decimal(new int[] {
            15,
            0,
            0,
            131072});
            // 
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // nudStopFreq
            // 
            this.nudStopFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStopFreq.DecimalPlaces = 2;
            resources.ApplyResources(this.nudStopFreq, "nudStopFreq");
            this.nudStopFreq.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudStopFreq.Name = "nudStopFreq";
            this.nudStopFreq.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // nudStep
            // 
            this.nudStep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStep.DecimalPlaces = 2;
            resources.ApplyResources(this.nudStep, "nudStep");
            this.nudStep.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudStep.Name = "nudStep";
            this.nudStep.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // nudDwellTime
            // 
            this.nudDwellTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudDwellTime.DecimalPlaces = 1;
            resources.ApplyResources(this.nudDwellTime, "nudDwellTime");
            this.nudDwellTime.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudDwellTime.Name = "nudDwellTime";
            this.nudDwellTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // CCSuperImposedAV
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCSuperImposedAV";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDwellTime)).EndInit();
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
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUpp;
        private System.Windows.Forms.NumericUpDown nudStartFreq;
        private System.Windows.Forms.NumericUpDown nudU;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudDwellTime;
        private System.Windows.Forms.NumericUpDown nudStep;
        private System.Windows.Forms.NumericUpDown nudStopFreq;
    }
}