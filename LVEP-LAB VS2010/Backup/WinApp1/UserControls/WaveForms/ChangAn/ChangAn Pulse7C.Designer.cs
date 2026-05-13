namespace LFILAB.WaveForms
{
    partial class ChangAnPulse7C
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangAnPulse7C));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbxTd = new System.Windows.Forms.ComboBox();
            this.nudTimes = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudSweepTimes = new System.Windows.Forms.Label();
            this.nudUA = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label2 = new System.Windows.Forms.Label();
            this.nudUMin = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).BeginInit();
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
            this.panel1.Controls.Add(this.cbxTd);
            this.panel1.Controls.Add(this.nudTimes);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nudSweepTimes);
            this.panel1.Controls.Add(this.nudUMin);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nudUA);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // cbxTd
            // 
            this.cbxTd.FormattingEnabled = true;
            this.cbxTd.Items.AddRange(new object[] {
            resources.GetString("cbxTd.Items"),
            resources.GetString("cbxTd.Items1"),
            resources.GetString("cbxTd.Items2"),
            resources.GetString("cbxTd.Items3"),
            resources.GetString("cbxTd.Items4"),
            resources.GetString("cbxTd.Items5"),
            resources.GetString("cbxTd.Items6"),
            resources.GetString("cbxTd.Items7"),
            resources.GetString("cbxTd.Items8"),
            resources.GetString("cbxTd.Items9"),
            resources.GetString("cbxTd.Items10"),
            resources.GetString("cbxTd.Items11"),
            resources.GetString("cbxTd.Items12"),
            resources.GetString("cbxTd.Items13"),
            resources.GetString("cbxTd.Items14"),
            resources.GetString("cbxTd.Items15"),
            resources.GetString("cbxTd.Items16"),
            resources.GetString("cbxTd.Items17"),
            resources.GetString("cbxTd.Items18"),
            resources.GetString("cbxTd.Items19"),
            resources.GetString("cbxTd.Items20"),
            resources.GetString("cbxTd.Items21"),
            resources.GetString("cbxTd.Items22"),
            resources.GetString("cbxTd.Items23"),
            resources.GetString("cbxTd.Items24"),
            resources.GetString("cbxTd.Items25"),
            resources.GetString("cbxTd.Items26"),
            resources.GetString("cbxTd.Items27"),
            resources.GetString("cbxTd.Items28"),
            resources.GetString("cbxTd.Items29"),
            resources.GetString("cbxTd.Items30"),
            resources.GetString("cbxTd.Items31"),
            resources.GetString("cbxTd.Items32"),
            resources.GetString("cbxTd.Items33"),
            resources.GetString("cbxTd.Items34"),
            resources.GetString("cbxTd.Items35"),
            resources.GetString("cbxTd.Items36"),
            resources.GetString("cbxTd.Items37"),
            resources.GetString("cbxTd.Items38"),
            resources.GetString("cbxTd.Items39"),
            resources.GetString("cbxTd.Items40"),
            resources.GetString("cbxTd.Items41"),
            resources.GetString("cbxTd.Items42"),
            resources.GetString("cbxTd.Items43"),
            resources.GetString("cbxTd.Items44"),
            resources.GetString("cbxTd.Items45"),
            resources.GetString("cbxTd.Items46"),
            resources.GetString("cbxTd.Items47"),
            resources.GetString("cbxTd.Items48"),
            resources.GetString("cbxTd.Items49")});
            resources.ApplyResources(this.cbxTd, "cbxTd");
            this.cbxTd.Name = "cbxTd";
            this.cbxTd.SelectedIndexChanged += new System.EventHandler(this.cbxTd_SelectedIndexChanged);
            // 
            // nudTimes
            // 
            resources.ApplyResources(this.nudTimes, "nudTimes");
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
            this.nudTimes.ValueChanged += new System.EventHandler(this.nudTimes_ValueChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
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
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudSweepTimes
            // 
            resources.ApplyResources(this.nudSweepTimes, "nudSweepTimes");
            this.nudSweepTimes.Name = "nudSweepTimes";
            // 
            // nudUA
            // 
            this.nudUA.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUA, "nudUA");
            this.nudUA.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUA.Name = "nudUA";
            this.nudUA.Value = new decimal(new int[] {
            13,
            0,
            0,
            0});
            this.nudUA.ValueChanged += new System.EventHandler(this.nudUsmin_ValueChanged);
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudUMin
            // 
            this.nudUMin.DecimalPlaces = 1;
            resources.ApplyResources(this.nudUMin, "nudUMin");
            this.nudUMin.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudUMin.Name = "nudUMin";
            this.nudUMin.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudUMin.ValueChanged += new System.EventHandler(this.nudUMin_ValueChanged);
            // 
            // ChangAnPulse7C
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ChangAnPulse7C";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label nudSweepTimes;
        private System.Windows.Forms.NumericUpDown nudUA;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTimes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxTd;
        private System.Windows.Forms.NumericUpDown nudUMin;
        private System.Windows.Forms.Label label2;
    }
}