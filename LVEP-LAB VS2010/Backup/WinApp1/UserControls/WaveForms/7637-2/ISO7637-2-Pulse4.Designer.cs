namespace LFILAB.WaveForms
{
    partial class ISO7637_2_Pulse4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ISO7637_2_Pulse4));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudT9 = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudT8 = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudTend = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.nudTstart = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.nudT11 = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.nudT7 = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudT10 = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudUa = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudUs = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudUB = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudT9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTstart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nudT9);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.nudT8);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.nudTend);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.nudTstart);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.nudT11);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.nudT7);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudT10);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudUa);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudUs);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudUB);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudTestCycles);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // nudT9
            // 
            this.nudT9.DecimalPlaces = 1;
            resources.ApplyResources(this.nudT9, "nudT9");
            this.nudT9.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudT9.Name = "nudT9";
            this.nudT9.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudT9.ValueChanged += new System.EventHandler(this.nudT9_ValueChanged);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // nudT8
            // 
            resources.ApplyResources(this.nudT8, "nudT8");
            this.nudT8.Name = "nudT8";
            this.nudT8.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.nudT8.ValueChanged += new System.EventHandler(this.nudT8_ValueChanged);
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // nudTend
            // 
            resources.ApplyResources(this.nudTend, "nudTend");
            this.nudTend.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTend.Name = "nudTend";
            this.nudTend.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudTend.ValueChanged += new System.EventHandler(this.nudTend_ValueChanged);
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // nudTstart
            // 
            resources.ApplyResources(this.nudTstart, "nudTstart");
            this.nudTstart.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nudTstart.Name = "nudTstart";
            this.nudTstart.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudTstart.ValueChanged += new System.EventHandler(this.nudTstart_ValueChanged);
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // nudT11
            // 
            resources.ApplyResources(this.nudT11, "nudT11");
            this.nudT11.Name = "nudT11";
            this.nudT11.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudT11.ValueChanged += new System.EventHandler(this.nudT11_ValueChanged);
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // nudT7
            // 
            resources.ApplyResources(this.nudT7, "nudT7");
            this.nudT7.Name = "nudT7";
            this.nudT7.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudT7.ValueChanged += new System.EventHandler(this.nudT7_ValueChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // nudT10
            // 
            resources.ApplyResources(this.nudT10, "nudT10");
            this.nudT10.Name = "nudT10";
            this.nudT10.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudT10.ValueChanged += new System.EventHandler(this.nudT10_ValueChanged);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudUa
            // 
            this.nudUa.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUa, "nudUa");
            this.nudUa.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudUa.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudUa.Name = "nudUa";
            this.nudUa.Value = new decimal(new int[] {
            4,
            0,
            0,
            -2147483648});
            this.nudUa.ValueChanged += new System.EventHandler(this.nudUa_ValueChanged);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudUs
            // 
            this.nudUs.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUs, "nudUs");
            this.nudUs.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudUs.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudUs.Name = "nudUs";
            this.nudUs.Value = new decimal(new int[] {
            6,
            0,
            0,
            -2147483648});
            this.nudUs.ValueChanged += new System.EventHandler(this.nudUs_ValueChanged);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudUB
            // 
            this.nudUB.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUB, "nudUB");
            this.nudUB.Name = "nudUB";
            this.nudUB.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudUB.ValueChanged += new System.EventHandler(this.nudUB_ValueChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudTestCycles
            // 
            resources.ApplyResources(this.nudTestCycles, "nudTestCycles");
            this.nudTestCycles.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.nudTestCycles.Name = "nudTestCycles";
            this.nudTestCycles.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudTestCycles.ValueChanged += new System.EventHandler(this.nudTestCycles_ValueChanged);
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
            // ISO7637_2_Pulse4
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ISO7637_2_Pulse4";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudT9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTstart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudTestCycles;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUa;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudUs;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudUB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudT10;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudT7;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudT9;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudT8;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudT11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudTend;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown nudTstart;
        private System.Windows.Forms.Label label11;
    }
}