namespace LFILAB.WaveForms
{
    partial class GMW3172_DiscreteThresholdVoltage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GMW3172_DiscreteThresholdVoltage));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUmax = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudUil_fall = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudUih_rise = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudUmin = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUil_fall)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUih_rise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUmin)).BeginInit();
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
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUmax);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudUil_fall);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudUih_rise);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudUmin);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudUmax
            // 
            this.nudUmax.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUmax, "nudUmax");
            this.nudUmax.Maximum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudUmax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUmax.Name = "nudUmax";
            this.nudUmax.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudUil_fall
            // 
            this.nudUil_fall.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUil_fall, "nudUil_fall");
            this.nudUil_fall.Maximum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudUil_fall.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUil_fall.Name = "nudUil_fall";
            this.nudUil_fall.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudUih_rise
            // 
            this.nudUih_rise.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUih_rise, "nudUih_rise");
            this.nudUih_rise.Maximum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudUih_rise.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUih_rise.Name = "nudUih_rise";
            this.nudUih_rise.Value = new decimal(new int[] {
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
            // nudUmin
            // 
            this.nudUmin.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUmin, "nudUmin");
            this.nudUmin.Maximum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudUmin.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUmin.Name = "nudUmin";
            this.nudUmin.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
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
            // GMW3172_DiscreteThresholdVoltage
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "GMW3172_DiscreteThresholdVoltage";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUil_fall)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUih_rise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUmin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUmin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudUmax;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudUil_fall;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudUih_rise;
        private System.Windows.Forms.Label label4;
    }
}