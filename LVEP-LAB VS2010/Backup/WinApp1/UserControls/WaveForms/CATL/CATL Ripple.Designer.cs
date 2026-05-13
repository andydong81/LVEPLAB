namespace LFILAB.WaveForms
{
    partial class CATL_Ripple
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CATL_Ripple));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxRippleFreq = new System.Windows.Forms.ComboBox();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTestDuration = new System.Windows.Forms.NumericUpDown();
            this.nudRippleOffTime = new System.Windows.Forms.NumericUpDown();
            this.nudRippleOnTime = new System.Windows.Forms.NumericUpDown();
            this.nudTargetVpp = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRippleOffTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRippleOnTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetVpp)).BeginInit();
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
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cbxRippleFreq);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudTestDuration);
            this.panel1.Controls.Add(this.nudRippleOffTime);
            this.panel1.Controls.Add(this.nudRippleOnTime);
            this.panel1.Controls.Add(this.nudTargetVpp);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // cbxRippleFreq
            // 
            this.cbxRippleFreq.FormattingEnabled = true;
            this.cbxRippleFreq.Items.AddRange(new object[] {
            resources.GetString("cbxRippleFreq.Items"),
            resources.GetString("cbxRippleFreq.Items1"),
            resources.GetString("cbxRippleFreq.Items2"),
            resources.GetString("cbxRippleFreq.Items3"),
            resources.GetString("cbxRippleFreq.Items4"),
            resources.GetString("cbxRippleFreq.Items5"),
            resources.GetString("cbxRippleFreq.Items6"),
            resources.GetString("cbxRippleFreq.Items7")});
            resources.ApplyResources(this.cbxRippleFreq, "cbxRippleFreq");
            this.cbxRippleFreq.Name = "cbxRippleFreq";
            this.cbxRippleFreq.SelectedIndexChanged += new System.EventHandler(this.cbxRippleFreq_SelectedIndexChanged);
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 3;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudTestDuration
            // 
            resources.ApplyResources(this.nudTestDuration, "nudTestDuration");
            this.nudTestDuration.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTestDuration.Name = "nudTestDuration";
            this.nudTestDuration.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // nudRippleOffTime
            // 
            resources.ApplyResources(this.nudRippleOffTime, "nudRippleOffTime");
            this.nudRippleOffTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudRippleOffTime.Name = "nudRippleOffTime";
            this.nudRippleOffTime.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // nudRippleOnTime
            // 
            resources.ApplyResources(this.nudRippleOnTime, "nudRippleOnTime");
            this.nudRippleOnTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudRippleOnTime.Name = "nudRippleOnTime";
            this.nudRippleOnTime.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // nudTargetVpp
            // 
            resources.ApplyResources(this.nudTargetVpp, "nudTargetVpp");
            this.nudTargetVpp.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTargetVpp.Name = "nudTargetVpp";
            this.nudTargetVpp.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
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
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // CATL_Ripple
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CATL_Ripple";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRippleOffTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRippleOnTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetVpp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudTargetVpp;
        private System.Windows.Forms.Label label2;
        private WaveChart waveChart1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbxRippleFreq;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTestDuration;
        private System.Windows.Forms.NumericUpDown nudRippleOffTime;
        private System.Windows.Forms.NumericUpDown nudRippleOnTime;
        private System.Windows.Forms.Timer timer1;
    }
}