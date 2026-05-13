namespace LFILAB.WaveForms
{
    partial class GMW3172_CrankWaveforms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GMW3172_CrankWaveforms));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbWaveform3 = new System.Windows.Forms.RadioButton();
            this.rbWaveform2 = new System.Windows.Forms.RadioButton();
            this.rbWaveform1 = new System.Windows.Forms.RadioButton();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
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
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudTestCycles);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.rbWaveform3);
            this.panel1.Controls.Add(this.rbWaveform2);
            this.panel1.Controls.Add(this.rbWaveform1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // rbWaveform3
            // 
            resources.ApplyResources(this.rbWaveform3, "rbWaveform3");
            this.rbWaveform3.Name = "rbWaveform3";
            this.rbWaveform3.UseVisualStyleBackColor = true;
            this.rbWaveform3.CheckedChanged += new System.EventHandler(this.rbWaveform3_CheckedChanged);
            // 
            // rbWaveform2
            // 
            resources.ApplyResources(this.rbWaveform2, "rbWaveform2");
            this.rbWaveform2.Name = "rbWaveform2";
            this.rbWaveform2.UseVisualStyleBackColor = true;
            this.rbWaveform2.CheckedChanged += new System.EventHandler(this.rbWaveform2_CheckedChanged);
            // 
            // rbWaveform1
            // 
            resources.ApplyResources(this.rbWaveform1, "rbWaveform1");
            this.rbWaveform1.Checked = true;
            this.rbWaveform1.Name = "rbWaveform1";
            this.rbWaveform1.TabStop = true;
            this.rbWaveform1.UseVisualStyleBackColor = true;
            this.rbWaveform1.CheckedChanged += new System.EventHandler(this.rbWaveform1_CheckedChanged);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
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
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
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
            // 
            // GMW3172_CrankWaveforms
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "GMW3172_CrankWaveforms";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.RadioButton rbWaveform3;
        private System.Windows.Forms.RadioButton rbWaveform2;
        private System.Windows.Forms.RadioButton rbWaveform1;
        private System.Windows.Forms.NumericUpDown nudTestCycles;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label2;
    }
}