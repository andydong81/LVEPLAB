namespace LFILAB.WaveForms
{
    partial class GMW3172_BatteryVoltageDropout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GMW3172_BatteryVoltageDropout));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtnD = new System.Windows.Forms.RadioButton();
            this.rbtnC = new System.Windows.Forms.RadioButton();
            this.rbtnB = new System.Windows.Forms.RadioButton();
            this.rbtnA = new System.Windows.Forms.RadioButton();
            this.tbT3 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbT2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbT1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nudE3 = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudE2 = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudE1 = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUmin = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudE3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudE2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudE1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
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
            this.panel1.Controls.Add(this.rbtnD);
            this.panel1.Controls.Add(this.rbtnC);
            this.panel1.Controls.Add(this.rbtnB);
            this.panel1.Controls.Add(this.rbtnA);
            this.panel1.Controls.Add(this.tbT3);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.tbT2);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.tbT1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudE3);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudE2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nudE1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUmin);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // rbtnD
            // 
            resources.ApplyResources(this.rbtnD, "rbtnD");
            this.rbtnD.Name = "rbtnD";
            this.rbtnD.UseVisualStyleBackColor = true;
            this.rbtnD.CheckedChanged += new System.EventHandler(this.rbtnD_CheckedChanged);
            // 
            // rbtnC
            // 
            resources.ApplyResources(this.rbtnC, "rbtnC");
            this.rbtnC.Name = "rbtnC";
            this.rbtnC.UseVisualStyleBackColor = true;
            this.rbtnC.CheckedChanged += new System.EventHandler(this.rbtnC_CheckedChanged);
            // 
            // rbtnB
            // 
            resources.ApplyResources(this.rbtnB, "rbtnB");
            this.rbtnB.Name = "rbtnB";
            this.rbtnB.UseVisualStyleBackColor = true;
            this.rbtnB.CheckedChanged += new System.EventHandler(this.rbtnB_CheckedChanged);
            // 
            // rbtnA
            // 
            resources.ApplyResources(this.rbtnA, "rbtnA");
            this.rbtnA.Checked = true;
            this.rbtnA.Name = "rbtnA";
            this.rbtnA.TabStop = true;
            this.rbtnA.UseVisualStyleBackColor = true;
            this.rbtnA.CheckedChanged += new System.EventHandler(this.rbtnA_CheckedChanged);
            // 
            // tbT3
            // 
            resources.ApplyResources(this.tbT3, "tbT3");
            this.tbT3.Name = "tbT3";
            this.tbT3.ReadOnly = true;
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // tbT2
            // 
            resources.ApplyResources(this.tbT2, "tbT2");
            this.tbT2.Name = "tbT2";
            this.tbT2.ReadOnly = true;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // tbT1
            // 
            resources.ApplyResources(this.tbT1, "tbT1");
            this.tbT1.Name = "tbT1";
            this.tbT1.ReadOnly = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudE3
            // 
            resources.ApplyResources(this.nudE3, "nudE3");
            this.nudE3.Name = "nudE3";
            this.nudE3.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudE3.ValueChanged += new System.EventHandler(this.nudE3_ValueChanged);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudE2
            // 
            resources.ApplyResources(this.nudE2, "nudE2");
            this.nudE2.Name = "nudE2";
            this.nudE2.Value = new decimal(new int[] {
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
            // nudE1
            // 
            resources.ApplyResources(this.nudE1, "nudE1");
            this.nudE1.Name = "nudE1";
            this.nudE1.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudE1.ValueChanged += new System.EventHandler(this.nudE1_ValueChanged);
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
            100,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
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
            this.nudUmin.ValueChanged += new System.EventHandler(this.nudUmin_ValueChanged);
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
            // GMW3172_BatteryVoltageDropout
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "GMW3172_BatteryVoltageDropout";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudE3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudE2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudE1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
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
        private System.Windows.Forms.NumericUpDown nudE1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudE3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudE2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbT3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbT2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbT1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rbtnD;
        private System.Windows.Forms.RadioButton rbtnC;
        private System.Windows.Forms.RadioButton rbtnB;
        private System.Windows.Forms.RadioButton rbtnA;
    }
}