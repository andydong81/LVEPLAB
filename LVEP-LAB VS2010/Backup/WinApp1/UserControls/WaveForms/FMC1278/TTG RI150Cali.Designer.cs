namespace LFILAB.WaveForms
{
    partial class RI150Cali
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
            this.label1 = new System.Windows.Forms.Label();
            this.tbOsilloscope = new System.Windows.Forms.TextBox();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbOsilloscopReadVal = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbCurrent = new System.Windows.Forms.TextBox();
            this.tbCoefficient = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label5 = new System.Windows.Forms.Label();
            this.tbCurFreq = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnQueryACC = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.emsChart1 = new LFILAB.EMSChart();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbCurrentProbeFactor = new System.Windows.Forms.TextBox();
            this.btnOpenCurrentProbeFactor = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Osilloscope:";
            // 
            // tbOsilloscope
            // 
            this.tbOsilloscope.Location = new System.Drawing.Point(132, 16);
            this.tbOsilloscope.Name = "tbOsilloscope";
            this.tbOsilloscope.Size = new System.Drawing.Size(468, 21);
            this.tbOsilloscope.TabIndex = 2;
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(617, 14);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(75, 23);
            this.btnOpen.TabIndex = 3;
            this.btnOpen.Text = "...";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnView
            // 
            this.btnView.Location = new System.Drawing.Point(698, 14);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 23);
            this.btnView.TabIndex = 3;
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 450);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 26);
            this.label2.TabIndex = 4;
            this.label2.Text = "Osilloscope Read Value(Vrms):";
            // 
            // tbOsilloscopReadVal
            // 
            this.tbOsilloscopReadVal.Location = new System.Drawing.Point(14, 479);
            this.tbOsilloscopReadVal.Name = "tbOsilloscopReadVal";
            this.tbOsilloscopReadVal.Size = new System.Drawing.Size(105, 21);
            this.tbOsilloscopReadVal.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(147, 450);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 12);
            this.label3.TabIndex = 6;
            this.label3.Text = "Current(Ipp):";
            // 
            // tbCurrent
            // 
            this.tbCurrent.Location = new System.Drawing.Point(149, 479);
            this.tbCurrent.Name = "tbCurrent";
            this.tbCurrent.Size = new System.Drawing.Size(105, 21);
            this.tbCurrent.TabIndex = 5;
            // 
            // tbCoefficient
            // 
            this.tbCoefficient.Location = new System.Drawing.Point(280, 479);
            this.tbCoefficient.Name = "tbCoefficient";
            this.tbCoefficient.Size = new System.Drawing.Size(105, 21);
            this.tbCoefficient.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(278, 450);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "Coefficient:";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(584, 479);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(665, 477);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 7;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(403, 450);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 26);
            this.label5.TabIndex = 4;
            this.label5.Text = "Current Freq(kHz):";
            // 
            // tbCurFreq
            // 
            this.tbCurFreq.Location = new System.Drawing.Point(405, 479);
            this.tbCurFreq.Name = "tbCurFreq";
            this.tbCurFreq.Size = new System.Drawing.Size(105, 21);
            this.tbCurFreq.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(12, 42);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 28);
            this.label6.TabIndex = 8;
            this.label6.Text = "Current Probe Factor:";
            // 
            // btnQueryACC
            // 
            this.btnQueryACC.Location = new System.Drawing.Point(746, 477);
            this.btnQueryACC.Name = "btnQueryACC";
            this.btnQueryACC.Size = new System.Drawing.Size(75, 23);
            this.btnQueryACC.TabIndex = 10;
            this.btnQueryACC.Text = "Query ACC";
            this.btnQueryACC.UseVisualStyleBackColor = true;
            this.btnQueryACC.Click += new System.EventHandler(this.btnQueryACC_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 76);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(807, 358);
            this.tabControl1.TabIndex = 11;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.emsChart1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(799, 332);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Chart";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // emsChart1
            // 
            this.emsChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emsChart1.Location = new System.Drawing.Point(3, 3);
            this.emsChart1.Name = "emsChart1";
            this.emsChart1.Size = new System.Drawing.Size(793, 326);
            this.emsChart1.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(799, 332);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Table";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(793, 326);
            this.dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Frequency(kHz)";
            this.Column1.Name = "Column1";
            this.Column1.Width = 200;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Coeffeciency";
            this.Column2.Name = "Column2";
            this.Column2.Width = 200;
            // 
            // tbCurrentProbeFactor
            // 
            this.tbCurrentProbeFactor.Location = new System.Drawing.Point(132, 49);
            this.tbCurrentProbeFactor.Name = "tbCurrentProbeFactor";
            this.tbCurrentProbeFactor.Size = new System.Drawing.Size(468, 21);
            this.tbCurrentProbeFactor.TabIndex = 12;
            // 
            // btnOpenCurrentProbeFactor
            // 
            this.btnOpenCurrentProbeFactor.Location = new System.Drawing.Point(617, 47);
            this.btnOpenCurrentProbeFactor.Name = "btnOpenCurrentProbeFactor";
            this.btnOpenCurrentProbeFactor.Size = new System.Drawing.Size(75, 23);
            this.btnOpenCurrentProbeFactor.TabIndex = 13;
            this.btnOpenCurrentProbeFactor.Text = "...";
            this.btnOpenCurrentProbeFactor.UseVisualStyleBackColor = true;
            this.btnOpenCurrentProbeFactor.Click += new System.EventHandler(this.btnOpenCurrentProbeFactor_Click);
            // 
            // RI150Cali
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 512);
            this.Controls.Add(this.btnOpenCurrentProbeFactor);
            this.Controls.Add(this.tbCurrentProbeFactor);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnQueryACC);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbCoefficient);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbCurrent);
            this.Controls.Add(this.tbCurFreq);
            this.Controls.Add(this.tbOsilloscopReadVal);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.tbOsilloscope);
            this.Controls.Add(this.label1);
            this.Name = "RI150Cali";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RI150 Calibration";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private EMSChart emsChart1;
        private System.Windows.Forms.TextBox tbOsilloscope;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbOsilloscopReadVal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbCurrent;
        private System.Windows.Forms.TextBox tbCoefficient;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbCurFreq;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnQueryACC;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.TextBox tbCurrentProbeFactor;
        private System.Windows.Forms.Button btnOpenCurrentProbeFactor;
    }
}