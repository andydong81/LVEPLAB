namespace LFILAB
{
    partial class ReportCI220TestResult_UC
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
            this.label1 = new System.Windows.Forms.Label();
            this.tbOperationMode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbSampleID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbTestInterfaces = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.WaveForm = new System.Windows.Forms.Label();
            this.tbWaveForm = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.tbRequiredStatus = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Operation Mode:";
            // 
            // tbOperationMode
            // 
            this.tbOperationMode.Location = new System.Drawing.Point(139, 8);
            this.tbOperationMode.Name = "tbOperationMode";
            this.tbOperationMode.Size = new System.Drawing.Size(249, 21);
            this.tbOperationMode.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "Sample ID:";
            // 
            // tbSampleID
            // 
            this.tbSampleID.Location = new System.Drawing.Point(139, 35);
            this.tbSampleID.Name = "tbSampleID";
            this.tbSampleID.Size = new System.Drawing.Size(249, 21);
            this.tbSampleID.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "Test Interfaces:";
            // 
            // tbTestInterfaces
            // 
            this.tbTestInterfaces.Location = new System.Drawing.Point(139, 62);
            this.tbTestInterfaces.Name = "tbTestInterfaces";
            this.tbTestInterfaces.Size = new System.Drawing.Size(249, 21);
            this.tbTestInterfaces.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Deviation List:";
            // 
            // WaveForm
            // 
            this.WaveForm.AutoSize = true;
            this.WaveForm.Location = new System.Drawing.Point(524, 11);
            this.WaveForm.Name = "WaveForm";
            this.WaveForm.Size = new System.Drawing.Size(59, 12);
            this.WaveForm.TabIndex = 0;
            this.WaveForm.Text = "Wave Form";
            // 
            // tbWaveForm
            // 
            this.tbWaveForm.Location = new System.Drawing.Point(649, 8);
            this.tbWaveForm.Name = "tbWaveForm";
            this.tbWaveForm.Size = new System.Drawing.Size(249, 21);
            this.tbWaveForm.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column5,
            this.Column3,
            this.Column4});
            this.dataGridView1.Location = new System.Drawing.Point(18, 125);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(880, 167);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Name";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Description";
            this.Column2.Name = "Column2";
            this.Column2.Width = 380;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Actural Status";
            this.Column5.Name = "Column5";
            this.Column5.Width = 80;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Picture Path";
            this.Column3.Name = "Column3";
            this.Column3.Width = 220;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "View Pic";
            this.Column4.Name = "Column4";
            this.Column4.Width = 80;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(743, 298);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(824, 298);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(75, 23);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(524, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "Required Status:";
            // 
            // tbRequiredStatus
            // 
            this.tbRequiredStatus.Location = new System.Drawing.Point(649, 35);
            this.tbRequiredStatus.Name = "tbRequiredStatus";
            this.tbRequiredStatus.Size = new System.Drawing.Size(249, 21);
            this.tbRequiredStatus.TabIndex = 1;
            // 
            // ReportCI220TestResult_UC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbTestInterfaces);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbSampleID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbRequiredStatus);
            this.Controls.Add(this.tbWaveForm);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbOperationMode);
            this.Controls.Add(this.WaveForm);
            this.Controls.Add(this.label1);
            this.Name = "ReportCI220TestResult_UC";
            this.Size = new System.Drawing.Size(920, 330);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbOperationMode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbSampleID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbTestInterfaces;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label WaveForm;
        private System.Windows.Forms.TextBox tbWaveForm;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbRequiredStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewButtonColumn Column4;
    }
}
