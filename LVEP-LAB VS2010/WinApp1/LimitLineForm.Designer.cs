namespace LFILAB
{
    partial class LimitLineForm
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
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tbPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnInsertSeperator = new System.Windows.Forms.Button();
            this.cbxUnit = new System.Windows.Forms.ComboBox();
            this.cbLimitLog = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbFreqLog = new System.Windows.Forms.CheckBox();
            this.lbFreq = new System.Windows.Forms.Label();
            this.nudLimit = new System.Windows.Forms.NumericUpDown();
            this.lbLevel = new System.Windows.Forms.Label();
            this.nudFreq = new System.Windows.Forms.NumericUpDown();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnUpate = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFreq)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnExit.Location = new System.Drawing.Point(508, 10);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 27);
            this.btnExit.TabIndex = 37;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSave.Location = new System.Drawing.Point(426, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(76, 27);
            this.btnSave.TabIndex = 36;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tbPath
            // 
            this.tbPath.Location = new System.Drawing.Point(143, 13);
            this.tbPath.Name = "tbPath";
            this.tbPath.ReadOnly = true;
            this.tbPath.Size = new System.Drawing.Size(277, 21);
            this.tbPath.TabIndex = 34;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(30, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 12);
            this.label2.TabIndex = 38;
            this.label2.Text = "Limit Line Path:";
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(33, 43);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(542, 457);
            this.panel2.TabIndex = 41;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnInsertSeperator);
            this.panel1.Controls.Add(this.cbxUnit);
            this.panel1.Controls.Add(this.cbLimitLog);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.cbFreqLog);
            this.panel1.Controls.Add(this.lbFreq);
            this.panel1.Controls.Add(this.nudLimit);
            this.panel1.Controls.Add(this.lbLevel);
            this.panel1.Controls.Add(this.nudFreq);
            this.panel1.Controls.Add(this.btnAddRow);
            this.panel1.Controls.Add(this.btnRemoveRow);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(581, 43);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(255, 457);
            this.panel1.TabIndex = 40;
            // 
            // btnInsertSeperator
            // 
            this.btnInsertSeperator.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnInsertSeperator.Location = new System.Drawing.Point(25, 414);
            this.btnInsertSeperator.Name = "btnInsertSeperator";
            this.btnInsertSeperator.Size = new System.Drawing.Size(196, 23);
            this.btnInsertSeperator.TabIndex = 14;
            this.btnInsertSeperator.Text = "Insert Seperator";
            this.btnInsertSeperator.UseVisualStyleBackColor = true;
            this.btnInsertSeperator.Click += new System.EventHandler(this.btnInsertSeperator_Click);
            // 
            // cbxUnit
            // 
            this.cbxUnit.FormattingEnabled = true;
            this.cbxUnit.Items.AddRange(new object[] {
            "dB",
            "dBµV",
            "dBµA",
            "dB/m",
            "dBµV/m",
            "dBµA/m",
            "dBm",
            "dBpW",
            "dBΩ",
            "dBµT",
            "µA",
            "A",
            "V",
            "mV",
            "µV",
            "Vpp",
            "W",
            "mW",
            "µW",
            "A/m",
            "V/m",
            "µT",
            "W/m/m",
            "Am",
            "Vm"});
            this.cbxUnit.Location = new System.Drawing.Point(101, 353);
            this.cbxUnit.Name = "cbxUnit";
            this.cbxUnit.Size = new System.Drawing.Size(121, 20);
            this.cbxUnit.TabIndex = 13;
            this.cbxUnit.TextChanged += new System.EventHandler(this.cbxUnit_TextChanged);
            // 
            // cbLimitLog
            // 
            this.cbLimitLog.AutoSize = true;
            this.cbLimitLog.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cbLimitLog.Location = new System.Drawing.Point(155, 12);
            this.cbLimitLog.Name = "cbLimitLog";
            this.cbLimitLog.Size = new System.Drawing.Size(78, 16);
            this.cbLimitLog.TabIndex = 12;
            this.cbLimitLog.Text = "Limit Log";
            this.cbLimitLog.UseVisualStyleBackColor = true;
            this.cbLimitLog.CheckedChanged += new System.EventHandler(this.cbLimitLog_CheckedChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Location = new System.Drawing.Point(3, 36);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 20;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(240, 254);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Frequency(MHz)";
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column1.Width = 150;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Limit";
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // cbFreqLog
            // 
            this.cbFreqLog.AutoSize = true;
            this.cbFreqLog.Checked = true;
            this.cbFreqLog.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbFreqLog.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cbFreqLog.Location = new System.Drawing.Point(5, 12);
            this.cbFreqLog.Name = "cbFreqLog";
            this.cbFreqLog.Size = new System.Drawing.Size(102, 16);
            this.cbFreqLog.TabIndex = 12;
            this.cbFreqLog.Text = "Frequency LOG";
            this.cbFreqLog.UseVisualStyleBackColor = true;
            this.cbFreqLog.CheckedChanged += new System.EventHandler(this.cbFreqLog_CheckedChanged);
            // 
            // lbFreq
            // 
            this.lbFreq.AutoSize = true;
            this.lbFreq.Font = new System.Drawing.Font("SimSun-ExtB", 9F);
            this.lbFreq.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbFreq.Location = new System.Drawing.Point(0, 311);
            this.lbFreq.Name = "lbFreq";
            this.lbFreq.Size = new System.Drawing.Size(95, 12);
            this.lbFreq.TabIndex = 1;
            this.lbFreq.Text = "Frequency(MHz):";
            // 
            // nudLimit
            // 
            this.nudLimit.DecimalPlaces = 4;
            this.nudLimit.Location = new System.Drawing.Point(101, 333);
            this.nudLimit.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudLimit.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudLimit.Name = "nudLimit";
            this.nudLimit.Size = new System.Drawing.Size(120, 21);
            this.nudLimit.TabIndex = 11;
            // 
            // lbLevel
            // 
            this.lbLevel.AutoSize = true;
            this.lbLevel.Font = new System.Drawing.Font("SimSun-ExtB", 9F);
            this.lbLevel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbLevel.Location = new System.Drawing.Point(3, 336);
            this.lbLevel.Name = "lbLevel";
            this.lbLevel.Size = new System.Drawing.Size(41, 12);
            this.lbLevel.TabIndex = 2;
            this.lbLevel.Text = "Limit:";
            // 
            // nudFreq
            // 
            this.nudFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudFreq.DecimalPlaces = 6;
            this.nudFreq.Location = new System.Drawing.Point(101, 309);
            this.nudFreq.Maximum = new decimal(new int[] {
            400000,
            0,
            0,
            0});
            this.nudFreq.Name = "nudFreq";
            this.nudFreq.Size = new System.Drawing.Size(120, 21);
            this.nudFreq.TabIndex = 11;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("SimSun-ExtB", 9F);
            this.btnAddRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnAddRow.Location = new System.Drawing.Point(25, 381);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(87, 27);
            this.btnAddRow.TabIndex = 5;
            this.btnAddRow.Text = "Add Row";
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // btnRemoveRow
            // 
            this.btnRemoveRow.Font = new System.Drawing.Font("SimSun-ExtB", 9F);
            this.btnRemoveRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnRemoveRow.Location = new System.Drawing.Point(134, 381);
            this.btnRemoveRow.Name = "btnRemoveRow";
            this.btnRemoveRow.Size = new System.Drawing.Size(87, 27);
            this.btnRemoveRow.TabIndex = 6;
            this.btnRemoveRow.Text = "Remove Row";
            this.btnRemoveRow.UseVisualStyleBackColor = true;
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("SimSun-ExtB", 9F);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(3, 362);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 12);
            this.label4.TabIndex = 9;
            this.label4.Text = "Limit Unit:";
            // 
            // btnUpate
            // 
            this.btnUpate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnUpate.Location = new System.Drawing.Point(33, 506);
            this.btnUpate.Name = "btnUpate";
            this.btnUpate.Size = new System.Drawing.Size(104, 29);
            this.btnUpate.TabIndex = 39;
            this.btnUpate.Text = "Update Chart";
            this.btnUpate.UseVisualStyleBackColor = true;
            this.btnUpate.Click += new System.EventHandler(this.btnUpate_Click);
            // 
            // btnImport
            // 
            this.btnImport.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnImport.Location = new System.Drawing.Point(143, 508);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(104, 27);
            this.btnImport.TabIndex = 35;
            this.btnImport.Text = "Import";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // LimitLineForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(858, 570);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbPath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnUpate);
            this.Controls.Add(this.btnImport);
            this.Name = "LimitLineForm";
            this.Text = "LimitLineForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LimitLineForm_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFreq)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox tbPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnInsertSeperator;
        private System.Windows.Forms.ComboBox cbxUnit;
        private System.Windows.Forms.CheckBox cbLimitLog;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.CheckBox cbFreqLog;
        private System.Windows.Forms.Label lbFreq;
        private System.Windows.Forms.NumericUpDown nudLimit;
        private System.Windows.Forms.Label lbLevel;
        private System.Windows.Forms.NumericUpDown nudFreq;
        private System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.Button btnRemoveRow;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnUpate;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}