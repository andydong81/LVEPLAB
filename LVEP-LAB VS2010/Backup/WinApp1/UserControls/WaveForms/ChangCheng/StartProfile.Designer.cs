namespace LFILAB.WaveForms
{
    partial class CCStartProfile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCStartProfile));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudSineVpp = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.nudT8 = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudT7 = new System.Windows.Forms.NumericUpDown();
            this.nudT6 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTr = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudTf = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nuda = new System.Windows.Forms.NumericUpDown();
            this.nudUs6 = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.nudUs = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.nudUB = new System.Windows.Forms.NumericUpDown();
            this.label17 = new System.Windows.Forms.Label();
            this.cbxPowerSystem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxTestLevel = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSineVpp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTf)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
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
            this.panel1.Controls.Add(this.cbxTestLevel);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.nudSineVpp);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.nudT8);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.nudT7);
            this.panel1.Controls.Add(this.nudT6);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudTr);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudTf);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.nuda);
            this.panel1.Controls.Add(this.nudUs6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.nudUs);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.nudUB);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.cbxPowerSystem);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudInterval);
            this.panel1.Controls.Add(this.nudTestCycles);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // nudSineVpp
            // 
            this.nudSineVpp.DecimalPlaces = 2;
            resources.ApplyResources(this.nudSineVpp, "nudSineVpp");
            this.nudSineVpp.Name = "nudSineVpp";
            this.nudSineVpp.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // nudT8
            // 
            this.nudT8.DecimalPlaces = 1;
            resources.ApplyResources(this.nudT8, "nudT8");
            this.nudT8.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudT8.Name = "nudT8";
            this.nudT8.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // nudT7
            // 
            this.nudT7.DecimalPlaces = 1;
            resources.ApplyResources(this.nudT7, "nudT7");
            this.nudT7.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudT7.Name = "nudT7";
            this.nudT7.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // nudT6
            // 
            this.nudT6.DecimalPlaces = 1;
            resources.ApplyResources(this.nudT6, "nudT6");
            this.nudT6.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudT6.Name = "nudT6";
            this.nudT6.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudTr
            // 
            this.nudTr.DecimalPlaces = 1;
            resources.ApplyResources(this.nudTr, "nudTr");
            this.nudTr.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTr.Name = "nudTr";
            this.nudTr.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // nudTf
            // 
            this.nudTf.DecimalPlaces = 1;
            resources.ApplyResources(this.nudTf, "nudTf");
            this.nudTf.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTf.Name = "nudTf";
            this.nudTf.Value = new decimal(new int[] {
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
            // nuda
            // 
            resources.ApplyResources(this.nuda, "nuda");
            this.nuda.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nuda.Name = "nuda";
            this.nuda.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // nudUs6
            // 
            this.nudUs6.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUs6, "nudUs6");
            this.nudUs6.Name = "nudUs6";
            this.nudUs6.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // nudUs
            // 
            this.nudUs.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUs, "nudUs");
            this.nudUs.Name = "nudUs";
            this.nudUs.Value = new decimal(new int[] {
            95,
            0,
            0,
            65536});
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.Name = "label16";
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
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // cbxPowerSystem
            // 
            this.cbxPowerSystem.FormattingEnabled = true;
            this.cbxPowerSystem.Items.AddRange(new object[] {
            resources.GetString("cbxPowerSystem.Items"),
            resources.GetString("cbxPowerSystem.Items1")});
            resources.ApplyResources(this.cbxPowerSystem, "cbxPowerSystem");
            this.cbxPowerSystem.Name = "cbxPowerSystem";
            this.cbxPowerSystem.SelectedIndexChanged += new System.EventHandler(this.cbxPowerSystem_SelectedIndexChanged);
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
            10,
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
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // cbxTestLevel
            // 
            this.cbxTestLevel.FormattingEnabled = true;
            this.cbxTestLevel.Items.AddRange(new object[] {
            resources.GetString("cbxTestLevel.Items"),
            resources.GetString("cbxTestLevel.Items1"),
            resources.GetString("cbxTestLevel.Items2"),
            resources.GetString("cbxTestLevel.Items3")});
            resources.ApplyResources(this.cbxTestLevel, "cbxTestLevel");
            this.cbxTestLevel.Name = "cbxTestLevel";
            this.cbxTestLevel.SelectedIndexChanged += new System.EventHandler(this.cbxTestLevel_SelectedIndexChanged);
            // 
            // CCStartProfile
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCStartProfile";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSineVpp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudT6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTf)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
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
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudInterval;
        private System.Windows.Forms.ComboBox cbxPowerSystem;
        private System.Windows.Forms.NumericUpDown nudSineVpp;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown nudT8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudT7;
        private System.Windows.Forms.NumericUpDown nudT6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTr;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudTf;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nuda;
        private System.Windows.Forms.NumericUpDown nudUs6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown nudUs;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown nudUB;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cbxTestLevel;
        private System.Windows.Forms.Label label10;
    }
}