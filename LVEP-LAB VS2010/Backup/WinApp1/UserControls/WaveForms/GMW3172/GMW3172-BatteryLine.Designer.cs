namespace LFILAB.WaveForms
{
    partial class GMW3172_BatteryLine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GMW3172_BatteryLine));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudU = new System.Windows.Forms.NumericUpDown();
            this.nudTimes = new System.Windows.Forms.NumericUpDown();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudTpre = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudTpwm = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudPWMFreq = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudPWMDutyCycle = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudTidle = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudToff = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTpre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTpwm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMDutyCycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTidle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudToff)).BeginInit();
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
            this.panel1.Controls.Add(this.nudToff);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.nudTidle);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.nudPWMDutyCycle);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudPWMFreq);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudTpwm);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudTpre);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudU);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudTimes);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Font = null;
            this.panel1.Name = "panel1";
            // 
            // nudU
            // 
            this.nudU.AccessibleDescription = null;
            this.nudU.AccessibleName = null;
            resources.ApplyResources(this.nudU, "nudU");
            this.nudU.DecimalPlaces = 2;
            this.nudU.Font = null;
            this.nudU.Name = "nudU";
            this.nudU.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudU.ValueChanged += new System.EventHandler(this.nudU_ValueChanged);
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
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // label6
            // 
            this.label6.AccessibleDescription = null;
            this.label6.AccessibleName = null;
            resources.ApplyResources(this.label6, "label6");
            this.label6.Font = null;
            this.label6.Name = "label6";
            // 
            // label7
            // 
            this.label7.AccessibleDescription = null;
            this.label7.AccessibleName = null;
            resources.ApplyResources(this.label7, "label7");
            this.label7.Font = null;
            this.label7.Name = "label7";
            // 
            // label1
            // 
            this.label1.AccessibleDescription = null;
            this.label1.AccessibleName = null;
            resources.ApplyResources(this.label1, "label1");
            this.label1.Font = null;
            this.label1.Name = "label1";
            // 
            // label2
            // 
            this.label2.AccessibleDescription = null;
            this.label2.AccessibleName = null;
            resources.ApplyResources(this.label2, "label2");
            this.label2.Font = null;
            this.label2.Name = "label2";
            // 
            // nudTpre
            // 
            this.nudTpre.AccessibleDescription = null;
            this.nudTpre.AccessibleName = null;
            resources.ApplyResources(this.nudTpre, "nudTpre");
            this.nudTpre.DecimalPlaces = 3;
            this.nudTpre.Font = null;
            this.nudTpre.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudTpre.Name = "nudTpre";
            this.nudTpre.Value = new decimal(new int[] {
            25,
            0,
            0,
            196608});
            this.nudTpre.ValueChanged += new System.EventHandler(this.nudTpre_ValueChanged);
            // 
            // label3
            // 
            this.label3.AccessibleDescription = null;
            this.label3.AccessibleName = null;
            resources.ApplyResources(this.label3, "label3");
            this.label3.Font = null;
            this.label3.Name = "label3";
            // 
            // nudTpwm
            // 
            this.nudTpwm.AccessibleDescription = null;
            this.nudTpwm.AccessibleName = null;
            resources.ApplyResources(this.nudTpwm, "nudTpwm");
            this.nudTpwm.DecimalPlaces = 3;
            this.nudTpwm.Font = null;
            this.nudTpwm.Name = "nudTpwm";
            this.nudTpwm.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.nudTpwm.ValueChanged += new System.EventHandler(this.nudTpwm_ValueChanged);
            // 
            // label4
            // 
            this.label4.AccessibleDescription = null;
            this.label4.AccessibleName = null;
            resources.ApplyResources(this.label4, "label4");
            this.label4.Font = null;
            this.label4.Name = "label4";
            // 
            // nudPWMFreq
            // 
            this.nudPWMFreq.AccessibleDescription = null;
            this.nudPWMFreq.AccessibleName = null;
            resources.ApplyResources(this.nudPWMFreq, "nudPWMFreq");
            this.nudPWMFreq.DecimalPlaces = 2;
            this.nudPWMFreq.Font = null;
            this.nudPWMFreq.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPWMFreq.Name = "nudPWMFreq";
            this.nudPWMFreq.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudPWMFreq.ValueChanged += new System.EventHandler(this.nudPWMFreq_ValueChanged);
            // 
            // label5
            // 
            this.label5.AccessibleDescription = null;
            this.label5.AccessibleName = null;
            resources.ApplyResources(this.label5, "label5");
            this.label5.Font = null;
            this.label5.Name = "label5";
            // 
            // nudPWMDutyCycle
            // 
            this.nudPWMDutyCycle.AccessibleDescription = null;
            this.nudPWMDutyCycle.AccessibleName = null;
            resources.ApplyResources(this.nudPWMDutyCycle, "nudPWMDutyCycle");
            this.nudPWMDutyCycle.Font = null;
            this.nudPWMDutyCycle.Name = "nudPWMDutyCycle";
            this.nudPWMDutyCycle.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudPWMDutyCycle.ValueChanged += new System.EventHandler(this.nudPWMDutyCycle_ValueChanged);
            // 
            // label8
            // 
            this.label8.AccessibleDescription = null;
            this.label8.AccessibleName = null;
            resources.ApplyResources(this.label8, "label8");
            this.label8.Font = null;
            this.label8.Name = "label8";
            // 
            // nudTidle
            // 
            this.nudTidle.AccessibleDescription = null;
            this.nudTidle.AccessibleName = null;
            resources.ApplyResources(this.nudTidle, "nudTidle");
            this.nudTidle.DecimalPlaces = 2;
            this.nudTidle.Font = null;
            this.nudTidle.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudTidle.Name = "nudTidle";
            this.nudTidle.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudTidle.ValueChanged += new System.EventHandler(this.nudTidle_ValueChanged);
            // 
            // label9
            // 
            this.label9.AccessibleDescription = null;
            this.label9.AccessibleName = null;
            resources.ApplyResources(this.label9, "label9");
            this.label9.Font = null;
            this.label9.Name = "label9";
            // 
            // nudToff
            // 
            this.nudToff.AccessibleDescription = null;
            this.nudToff.AccessibleName = null;
            resources.ApplyResources(this.nudToff, "nudToff");
            this.nudToff.DecimalPlaces = 2;
            this.nudToff.Font = null;
            this.nudToff.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudToff.Name = "nudToff";
            this.nudToff.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudToff.ValueChanged += new System.EventHandler(this.nudToff_ValueChanged);
            // 
            // GMW3172_BatteryLine
            // 
            this.AccessibleDescription = null;
            this.AccessibleName = null;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = null;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = null;
            this.Name = "GMW3172_BatteryLine";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTpre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTpwm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPWMDutyCycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTidle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudToff)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.NumericUpDown nudTimes;
        private System.Windows.Forms.NumericUpDown nudU;
        private System.Windows.Forms.NumericUpDown nudToff;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudTidle;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudPWMDutyCycle;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudPWMFreq;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudTpwm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTpre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
    }
}