namespace LFILAB.WaveForms
{
    partial class RENAULT_HEQ_IC_07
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RENAULT_HEQ_IC_07));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbNegtive = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.nudUlow = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUhigh = new System.Windows.Forms.NumericUpDown();
            this.nudFr = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudTestTime = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSlope = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUlow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUhigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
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
            this.panel1.Controls.Add(this.cbxSlope);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cbNegtive);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudUlow);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUhigh);
            this.panel1.Controls.Add(this.nudFr);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudTestTime);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // cbNegtive
            // 
            resources.ApplyResources(this.cbNegtive, "cbNegtive");
            this.cbNegtive.Name = "cbNegtive";
            this.cbNegtive.UseVisualStyleBackColor = true;
            this.cbNegtive.CheckedChanged += new System.EventHandler(this.cbNegtive_CheckedChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudUlow
            // 
            this.nudUlow.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUlow, "nudUlow");
            this.nudUlow.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudUlow.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudUlow.Name = "nudUlow";
            this.nudUlow.Value = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.nudUlow.ValueChanged += new System.EventHandler(this.nudUlow_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudUhigh
            // 
            this.nudUhigh.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUhigh, "nudUhigh");
            this.nudUhigh.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudUhigh.Name = "nudUhigh";
            this.nudUhigh.Value = new decimal(new int[] {
            450,
            0,
            0,
            0});
            this.nudUhigh.ValueChanged += new System.EventHandler(this.nudUhigh_ValueChanged);
            // 
            // nudFr
            // 
            this.nudFr.DecimalPlaces = 3;
            resources.ApplyResources(this.nudFr, "nudFr");
            this.nudFr.Name = "nudFr";
            this.nudFr.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // nudTestTime
            // 
            resources.ApplyResources(this.nudTestTime, "nudTestTime");
            this.nudTestTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTestTime.Name = "nudTestTime";
            this.nudTestTime.Value = new decimal(new int[] {
            60,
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
            this.nudAttn.DecimalPlaces = 3;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // cbxSlope
            // 
            this.cbxSlope.FormattingEnabled = true;
            this.cbxSlope.Items.AddRange(new object[] {
            resources.GetString("cbxSlope.Items"),
            resources.GetString("cbxSlope.Items1"),
            resources.GetString("cbxSlope.Items2")});
            resources.ApplyResources(this.cbxSlope, "cbxSlope");
            this.cbxSlope.Name = "cbxSlope";
            // 
            // RENAULT_HEQ_IC_07
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "RENAULT_HEQ_IC_07";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUlow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUhigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTestTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox cbNegtive;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudUlow;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUhigh;
        private System.Windows.Forms.NumericUpDown nudFr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxSlope;
        private System.Windows.Forms.Label label4;
    }
}