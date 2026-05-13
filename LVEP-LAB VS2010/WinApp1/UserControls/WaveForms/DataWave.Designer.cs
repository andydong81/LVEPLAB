namespace LFILAB.WaveForms
{
    partial class DataWave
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbInterpolation = new System.Windows.Forms.CheckBox();
            this.lblVoltage = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.nudVoltage = new System.Windows.Forms.NumericUpDown();
            this.nudSamplePoints = new System.Windows.Forms.NumericUpDown();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.nudTime = new System.Windows.Forms.NumericUpDown();
            this.btnRemoveData = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnInsertData = new System.Windows.Forms.Button();
            this.btnExportToFile = new System.Windows.Forms.Button();
            this.btnLoadFromFile = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudTestTime = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSamplePoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1270, 291);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbInterpolation);
            this.panel1.Controls.Add(this.lblVoltage);
            this.panel1.Controls.Add(this.lblTime);
            this.panel1.Controls.Add(this.nudVoltage);
            this.panel1.Controls.Add(this.nudSamplePoints);
            this.panel1.Controls.Add(this.btnRefresh);
            this.panel1.Controls.Add(this.nudTime);
            this.panel1.Controls.Add(this.btnRemoveData);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.btnInsertData);
            this.panel1.Controls.Add(this.btnExportToFile);
            this.panel1.Controls.Add(this.btnLoadFromFile);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nudAttn);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nudTestTime);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 194);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1264, 94);
            this.panel1.TabIndex = 0;
            // 
            // cbInterpolation
            // 
            this.cbInterpolation.AutoSize = true;
            this.cbInterpolation.Enabled = false;
            this.cbInterpolation.Location = new System.Drawing.Point(5, 70);
            this.cbInterpolation.Name = "cbInterpolation";
            this.cbInterpolation.Size = new System.Drawing.Size(102, 16);
            this.cbInterpolation.TabIndex = 31;
            this.cbInterpolation.Text = "Interpolation";
            this.cbInterpolation.UseVisualStyleBackColor = true;
            // 
            // lblVoltage
            // 
            this.lblVoltage.AutoSize = true;
            this.lblVoltage.Location = new System.Drawing.Point(951, 20);
            this.lblVoltage.Name = "lblVoltage";
            this.lblVoltage.Size = new System.Drawing.Size(71, 12);
            this.lblVoltage.TabIndex = 30;
            this.lblVoltage.Text = "Voltage(V):";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(812, 20);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(59, 12);
            this.lblTime.TabIndex = 30;
            this.lblTime.Text = "Time(ms):";
            // 
            // nudVoltage
            // 
            this.nudVoltage.DecimalPlaces = 2;
            this.nudVoltage.Location = new System.Drawing.Point(954, 35);
            this.nudVoltage.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudVoltage.Name = "nudVoltage";
            this.nudVoltage.Size = new System.Drawing.Size(120, 21);
            this.nudVoltage.TabIndex = 29;
            // 
            // nudSamplePoints
            // 
            this.nudSamplePoints.Enabled = false;
            this.nudSamplePoints.Location = new System.Drawing.Point(196, 69);
            this.nudSamplePoints.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nudSamplePoints.Name = "nudSamplePoints";
            this.nudSamplePoints.Size = new System.Drawing.Size(120, 21);
            this.nudSamplePoints.TabIndex = 28;
            this.nudSamplePoints.Value = new decimal(new int[] {
            3001,
            0,
            0,
            0});
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1094, 64);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(107, 23);
            this.btnRefresh.TabIndex = 26;
            this.btnRefresh.Text = "Refresh Chart";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // nudTime
            // 
            this.nudTime.DecimalPlaces = 2;
            this.nudTime.Location = new System.Drawing.Point(814, 35);
            this.nudTime.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudTime.Name = "nudTime";
            this.nudTime.Size = new System.Drawing.Size(120, 21);
            this.nudTime.TabIndex = 25;
            // 
            // btnRemoveData
            // 
            this.btnRemoveData.Location = new System.Drawing.Point(953, 66);
            this.btnRemoveData.Name = "btnRemoveData";
            this.btnRemoveData.Size = new System.Drawing.Size(121, 23);
            this.btnRemoveData.TabIndex = 24;
            this.btnRemoveData.Text = "Remove Data";
            this.btnRemoveData.UseVisualStyleBackColor = true;
            this.btnRemoveData.Click += new System.EventHandler(this.btnRemoveData_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column3,
            this.Column2});
            this.dataGridView1.Location = new System.Drawing.Point(464, 7);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(311, 84);
            this.dataGridView1.TabIndex = 23;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "No.";
            this.Column1.Name = "Column1";
            this.Column1.Width = 80;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Time(ms)";
            this.Column3.Name = "Column3";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Voltage(V)";
            this.Column2.Name = "Column2";
            // 
            // btnInsertData
            // 
            this.btnInsertData.Location = new System.Drawing.Point(814, 68);
            this.btnInsertData.Name = "btnInsertData";
            this.btnInsertData.Size = new System.Drawing.Size(121, 23);
            this.btnInsertData.TabIndex = 22;
            this.btnInsertData.Text = "Insert Data";
            this.btnInsertData.UseVisualStyleBackColor = true;
            this.btnInsertData.Click += new System.EventHandler(this.btnInsertData_Click);
            // 
            // btnExportToFile
            // 
            this.btnExportToFile.Location = new System.Drawing.Point(1094, 35);
            this.btnExportToFile.Name = "btnExportToFile";
            this.btnExportToFile.Size = new System.Drawing.Size(107, 23);
            this.btnExportToFile.TabIndex = 21;
            this.btnExportToFile.Text = "Export To File";
            this.btnExportToFile.UseVisualStyleBackColor = true;
            this.btnExportToFile.Click += new System.EventHandler(this.btnExportToFile_Click);
            // 
            // btnLoadFromFile
            // 
            this.btnLoadFromFile.Location = new System.Drawing.Point(1094, 9);
            this.btnLoadFromFile.Name = "btnLoadFromFile";
            this.btnLoadFromFile.Size = new System.Drawing.Size(107, 23);
            this.btnLoadFromFile.TabIndex = 21;
            this.btnLoadFromFile.Text = "Load From File";
            this.btnLoadFromFile.UseVisualStyleBackColor = true;
            this.btnLoadFromFile.Click += new System.EventHandler(this.btnLoadFromFile_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(402, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 19;
            this.label1.Text = "Data:";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 1;
            this.nudAttn.Location = new System.Drawing.Point(196, 38);
            this.nudAttn.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Size = new System.Drawing.Size(120, 21);
            this.nudAttn.TabIndex = 15;
            this.nudAttn.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudAttn.ValueChanged += new System.EventHandler(this.nudAttn_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 12);
            this.label5.TabIndex = 13;
            this.label5.Text = "Attenuation(%):";
            // 
            // nudTestTime
            // 
            this.nudTestTime.DecimalPlaces = 1;
            this.nudTestTime.Location = new System.Drawing.Point(196, 7);
            this.nudTestTime.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTestTime.Name = "nudTestTime";
            this.nudTestTime.Size = new System.Drawing.Size(120, 21);
            this.nudTestTime.TabIndex = 16;
            this.nudTestTime.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudTestTime.ValueChanged += new System.EventHandler(this.nudTestTime_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 12);
            this.label4.TabIndex = 14;
            this.label4.Text = "Total Test Time(s):";
            // 
            // waveChart1
            // 
            this.waveChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveChart1.Location = new System.Drawing.Point(3, 3);
            this.waveChart1.Name = "waveChart1";
            this.waveChart1.Size = new System.Drawing.Size(1264, 185);
            this.waveChart1.TabIndex = 1;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // DataWave
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1270, 291);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "DataWave";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSamplePoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudTestTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLoadFromFile;
        private System.Windows.Forms.Button btnInsertData;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.NumericUpDown nudTime;
        private System.Windows.Forms.Button btnRemoveData;
        private System.Windows.Forms.Button btnExportToFile;
        private WaveChart waveChart1;
        private System.Windows.Forms.Button btnRefresh;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.NumericUpDown nudSamplePoints;
        private System.Windows.Forms.Label lblVoltage;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.NumericUpDown nudVoltage;
        private System.Windows.Forms.CheckBox cbInterpolation;
    }
}
