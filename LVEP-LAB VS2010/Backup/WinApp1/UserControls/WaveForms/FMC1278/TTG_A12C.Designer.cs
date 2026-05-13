namespace LFILAB.WaveForms
{
    partial class TTG_A12C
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnRI150Cali = new System.Windows.Forms.Button();
            this.nudRI150DwellTime = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSingleFreq = new System.Windows.Forms.ComboBox();
            this.cbRI150SingleFreq = new System.Windows.Forms.CheckBox();
            this.cbContinuouse = new System.Windows.Forms.CheckBox();
            this.cbxTestPulse = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxTestMode = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxTestID = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label5 = new System.Windows.Forms.Label();
            this.tbReport = new System.Windows.Forms.TextBox();
            this.btnOpenReport = new System.Windows.Forms.Button();
            this.btnViewReport = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRI150DwellTime)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 119F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1231, 351);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // waveChart1
            // 
            this.waveChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart1.Location = new System.Drawing.Point(3, 3);
            this.waveChart1.Name = "waveChart1";
            this.waveChart1.Size = new System.Drawing.Size(1225, 226);
            this.waveChart1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnViewReport);
            this.panel1.Controls.Add(this.btnOpenReport);
            this.panel1.Controls.Add(this.tbReport);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.btnRI150Cali);
            this.panel1.Controls.Add(this.nudRI150DwellTime);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cbxSingleFreq);
            this.panel1.Controls.Add(this.cbRI150SingleFreq);
            this.panel1.Controls.Add(this.cbContinuouse);
            this.panel1.Controls.Add(this.cbxTestPulse);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cbxTestMode);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbxTestID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 235);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1225, 113);
            this.panel1.TabIndex = 1;
            // 
            // btnRI150Cali
            // 
            this.btnRI150Cali.Location = new System.Drawing.Point(570, 52);
            this.btnRI150Cali.Name = "btnRI150Cali";
            this.btnRI150Cali.Size = new System.Drawing.Size(95, 23);
            this.btnRI150Cali.TabIndex = 7;
            this.btnRI150Cali.Text = "RI150 Cali";
            this.btnRI150Cali.UseVisualStyleBackColor = true;
            this.btnRI150Cali.Click += new System.EventHandler(this.btnRI150Cali_Click);
            // 
            // nudRI150DwellTime
            // 
            this.nudRI150DwellTime.DecimalPlaces = 1;
            this.nudRI150DwellTime.Location = new System.Drawing.Point(398, 53);
            this.nudRI150DwellTime.Name = "nudRI150DwellTime";
            this.nudRI150DwellTime.Size = new System.Drawing.Size(120, 21);
            this.nudRI150DwellTime.TabIndex = 6;
            this.nudRI150DwellTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(304, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 30);
            this.label4.TabIndex = 5;
            this.label4.Text = "RI150 Dwell Time(s):";
            // 
            // cbxSingleFreq
            // 
            this.cbxSingleFreq.FormattingEnabled = true;
            this.cbxSingleFreq.Location = new System.Drawing.Point(132, 54);
            this.cbxSingleFreq.Name = "cbxSingleFreq";
            this.cbxSingleFreq.Size = new System.Drawing.Size(106, 20);
            this.cbxSingleFreq.TabIndex = 4;
            // 
            // cbRI150SingleFreq
            // 
            this.cbRI150SingleFreq.Location = new System.Drawing.Point(29, 47);
            this.cbRI150SingleFreq.Name = "cbRI150SingleFreq";
            this.cbRI150SingleFreq.Size = new System.Drawing.Size(97, 35);
            this.cbRI150SingleFreq.TabIndex = 3;
            this.cbRI150SingleFreq.Text = "RI150 Single Freq(Hz):";
            this.cbRI150SingleFreq.UseVisualStyleBackColor = true;
            // 
            // cbContinuouse
            // 
            this.cbContinuouse.AutoSize = true;
            this.cbContinuouse.Location = new System.Drawing.Point(845, 18);
            this.cbContinuouse.Name = "cbContinuouse";
            this.cbContinuouse.Size = new System.Drawing.Size(84, 16);
            this.cbContinuouse.TabIndex = 2;
            this.cbContinuouse.Text = "Continuous";
            this.cbContinuouse.UseVisualStyleBackColor = true;
            // 
            // cbxTestPulse
            // 
            this.cbxTestPulse.FormattingEnabled = true;
            this.cbxTestPulse.Items.AddRange(new object[] {
            "A1",
            "A2-1",
            "A2-2",
            "C-1",
            "C-2"});
            this.cbxTestPulse.Location = new System.Drawing.Point(397, 16);
            this.cbxTestPulse.Name = "cbxTestPulse";
            this.cbxTestPulse.Size = new System.Drawing.Size(121, 20);
            this.cbxTestPulse.TabIndex = 1;
            this.cbxTestPulse.Text = "A1";
            this.cbxTestPulse.SelectedIndexChanged += new System.EventHandler(this.cbxTestPulse_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(304, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "Test Pulse:";
            // 
            // cbxTestMode
            // 
            this.cbxTestMode.FormattingEnabled = true;
            this.cbxTestMode.Items.AddRange(new object[] {
            "Mode1",
            "Mode2",
            "Mode3"});
            this.cbxTestMode.Location = new System.Drawing.Point(661, 16);
            this.cbxTestMode.Name = "cbxTestMode";
            this.cbxTestMode.Size = new System.Drawing.Size(121, 20);
            this.cbxTestMode.TabIndex = 1;
            this.cbxTestMode.Text = "Mode1";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(568, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "Transient Mode:";
            // 
            // cbxTestID
            // 
            this.cbxTestID.FormattingEnabled = true;
            this.cbxTestID.Items.AddRange(new object[] {
            "CI220",
            "RI130",
            "RI150"});
            this.cbxTestID.Location = new System.Drawing.Point(94, 15);
            this.cbxTestID.Name = "cbxTestID";
            this.cbxTestID.Size = new System.Drawing.Size(144, 20);
            this.cbxTestID.TabIndex = 1;
            this.cbxTestID.Text = "CI220";
            this.cbxTestID.SelectedIndexChanged += new System.EventHandler(this.cbxTestID_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Test ID:";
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
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(24, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 12);
            this.label5.TabIndex = 10;
            this.label5.Text = "Test Report Template:";
            // 
            // tbReport
            // 
            this.tbReport.Location = new System.Drawing.Point(182, 89);
            this.tbReport.Name = "tbReport";
            this.tbReport.Size = new System.Drawing.Size(600, 21);
            this.tbReport.TabIndex = 11;
            // 
            // btnOpenReport
            // 
            this.btnOpenReport.Location = new System.Drawing.Point(788, 87);
            this.btnOpenReport.Name = "btnOpenReport";
            this.btnOpenReport.Size = new System.Drawing.Size(58, 23);
            this.btnOpenReport.TabIndex = 12;
            this.btnOpenReport.Text = "...";
            this.btnOpenReport.UseVisualStyleBackColor = true;
            this.btnOpenReport.Click += new System.EventHandler(this.btnOpenReport_Click);
            // 
            // btnViewReport
            // 
            this.btnViewReport.Location = new System.Drawing.Point(852, 87);
            this.btnViewReport.Name = "btnViewReport";
            this.btnViewReport.Size = new System.Drawing.Size(58, 23);
            this.btnViewReport.TabIndex = 12;
            this.btnViewReport.Text = "View";
            this.btnViewReport.UseVisualStyleBackColor = true;
            this.btnViewReport.Click += new System.EventHandler(this.btnViewReport_Click);
            // 
            // TTG_A12C
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "TTG_A12C";
            this.Size = new System.Drawing.Size(1231, 351);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRI150DwellTime)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.CheckBox cbRI150SingleFreq;
        private System.Windows.Forms.CheckBox cbContinuouse;
        private System.Windows.Forms.ComboBox cbxTestPulse;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxTestMode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxTestID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxSingleFreq;
        private System.Windows.Forms.NumericUpDown nudRI150DwellTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnRI150Cali;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnViewReport;
        private System.Windows.Forms.Button btnOpenReport;
        private System.Windows.Forms.TextBox tbReport;
    }
}