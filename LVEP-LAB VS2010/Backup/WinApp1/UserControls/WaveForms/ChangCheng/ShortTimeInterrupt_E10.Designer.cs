namespace LFILAB.WaveForms
{
    partial class CCShortTimeInterrupt_E10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCShortTimeInterrupt_E10));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxTestSeverity = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudDUTStableTime = new System.Windows.Forms.NumericUpDown();
            this.nudT2 = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxTestCase = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDUTStableTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT2)).BeginInit();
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
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbxTestCase);
            this.panel1.Controls.Add(this.cbxTestSeverity);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudDUTStableTime);
            this.panel1.Controls.Add(this.nudT2);
            this.panel1.Controls.Add(this.nudTestCycles);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cbxTestSeverity
            // 
            this.cbxTestSeverity.FormattingEnabled = true;
            this.cbxTestSeverity.Items.AddRange(new object[] {
            resources.GetString("cbxTestSeverity.Items"),
            resources.GetString("cbxTestSeverity.Items1"),
            resources.GetString("cbxTestSeverity.Items2")});
            resources.ApplyResources(this.cbxTestSeverity, "cbxTestSeverity");
            this.cbxTestSeverity.Name = "cbxTestSeverity";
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
            // nudDUTStableTime
            // 
            this.nudDUTStableTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudDUTStableTime.DecimalPlaces = 1;
            resources.ApplyResources(this.nudDUTStableTime, "nudDUTStableTime");
            this.nudDUTStableTime.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudDUTStableTime.Name = "nudDUTStableTime";
            this.nudDUTStableTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudT2
            // 
            this.nudT2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudT2.DecimalPlaces = 1;
            resources.ApplyResources(this.nudT2, "nudT2");
            this.nudT2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudT2.Name = "nudT2";
            this.nudT2.Value = new decimal(new int[] {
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
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // cbxTestCase
            // 
            this.cbxTestCase.FormattingEnabled = true;
            this.cbxTestCase.Items.AddRange(new object[] {
            resources.GetString("cbxTestCase.Items"),
            resources.GetString("cbxTestCase.Items1")});
            resources.ApplyResources(this.cbxTestCase, "cbxTestCase");
            this.cbxTestCase.Name = "cbxTestCase";
            // 
            // CCShortTimeInterrupt_E10
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCShortTimeInterrupt_E10";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDUTStableTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT2)).EndInit();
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
        private System.Windows.Forms.ComboBox cbxTestSeverity;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudT2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudDUTStableTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbxTestCase;
    }
}