namespace LFILAB
{
    partial class ReportCI220Tmpl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportCI220Tmpl));
            this.label1 = new System.Windows.Forms.Label();
            this.tbTmplName = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbSampleInfo = new System.Windows.Forms.TextBox();
            this.btnOpenSampleInfo = new System.Windows.Forms.Button();
            this.btnViewSampleInfo = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewButtonColumn1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnRemoveCali = new System.Windows.Forms.Button();
            this.btnAddCali = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnRemoveEquipment = new System.Windows.Forms.Button();
            this.btnAddEquipment = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbCtrlTestResult = new System.Windows.Forms.TabControl();
            this.btnReport = new System.Windows.Forms.Button();
            this.cbxTestStandard = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAddTestResult = new System.Windows.Forms.Button();
            this.btnRemoveTestResult = new System.Windows.Forms.Button();
            this.testCondition_US1 = new LFILAB.TestCondition_US();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // tbTmplName
            // 
            resources.ApplyResources(this.tbTmplName, "tbTmplName");
            this.tbTmplName.Name = "tbTmplName";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // tbSampleInfo
            // 
            resources.ApplyResources(this.tbSampleInfo, "tbSampleInfo");
            this.tbSampleInfo.Name = "tbSampleInfo";
            // 
            // btnOpenSampleInfo
            // 
            resources.ApplyResources(this.btnOpenSampleInfo, "btnOpenSampleInfo");
            this.btnOpenSampleInfo.Name = "btnOpenSampleInfo";
            this.btnOpenSampleInfo.UseVisualStyleBackColor = true;
            this.btnOpenSampleInfo.Click += new System.EventHandler(this.btnOpenSampleInfo_Click);
            // 
            // btnViewSampleInfo
            // 
            resources.ApplyResources(this.btnViewSampleInfo, "btnViewSampleInfo");
            this.btnViewSampleInfo.Name = "btnViewSampleInfo";
            this.btnViewSampleInfo.UseVisualStyleBackColor = true;
            this.btnViewSampleInfo.Click += new System.EventHandler(this.btnViewSampleInfo_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataGridView2);
            this.tabPage1.Controls.Add(this.btnDown);
            this.tabPage1.Controls.Add(this.btnUp);
            this.tabPage1.Controls.Add(this.btnRemoveCali);
            this.tabPage1.Controls.Add(this.btnAddCali);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewButtonColumn1});
            resources.ApplyResources(this.dataGridView2, "dataGridView2");
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersVisible = false;
            this.dataGridView2.RowTemplate.Height = 23;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewButtonColumn1
            // 
            resources.ApplyResources(this.dataGridViewButtonColumn1, "dataGridViewButtonColumn1");
            this.dataGridViewButtonColumn1.Name = "dataGridViewButtonColumn1";
            this.dataGridViewButtonColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewButtonColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // btnDown
            // 
            resources.ApplyResources(this.btnDown, "btnDown");
            this.btnDown.Name = "btnDown";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnUp
            // 
            resources.ApplyResources(this.btnUp, "btnUp");
            this.btnUp.Name = "btnUp";
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // btnRemoveCali
            // 
            resources.ApplyResources(this.btnRemoveCali, "btnRemoveCali");
            this.btnRemoveCali.Name = "btnRemoveCali";
            this.btnRemoveCali.UseVisualStyleBackColor = true;
            this.btnRemoveCali.Click += new System.EventHandler(this.btnRemoveCali_Click);
            // 
            // btnAddCali
            // 
            resources.ApplyResources(this.btnAddCali, "btnAddCali");
            this.btnAddCali.Name = "btnAddCali";
            this.btnAddCali.UseVisualStyleBackColor = true;
            this.btnAddCali.Click += new System.EventHandler(this.btnAddCali_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnRemoveEquipment);
            this.tabPage2.Controls.Add(this.btnAddEquipment);
            this.tabPage2.Controls.Add(this.dataGridView1);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnRemoveEquipment
            // 
            resources.ApplyResources(this.btnRemoveEquipment, "btnRemoveEquipment");
            this.btnRemoveEquipment.Name = "btnRemoveEquipment";
            this.btnRemoveEquipment.UseVisualStyleBackColor = true;
            this.btnRemoveEquipment.Click += new System.EventHandler(this.btnRemoveEquipment_Click);
            // 
            // btnAddEquipment
            // 
            resources.ApplyResources(this.btnAddEquipment, "btnAddEquipment");
            this.btnAddEquipment.Name = "btnAddEquipment";
            this.btnAddEquipment.UseVisualStyleBackColor = true;
            this.btnAddEquipment.Click += new System.EventHandler(this.btnAddEquipment_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // Column1
            // 
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            resources.ApplyResources(this.Column2, "Column2");
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            resources.ApplyResources(this.Column3, "Column3");
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            resources.ApplyResources(this.Column4, "Column4");
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            resources.ApplyResources(this.Column5, "Column5");
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            resources.ApplyResources(this.Column6, "Column6");
            this.Column6.Name = "Column6";
            // 
            // tbCtrlTestResult
            // 
            resources.ApplyResources(this.tbCtrlTestResult, "tbCtrlTestResult");
            this.tbCtrlTestResult.Name = "tbCtrlTestResult";
            this.tbCtrlTestResult.SelectedIndex = 0;
            // 
            // btnReport
            // 
            resources.ApplyResources(this.btnReport, "btnReport");
            this.btnReport.Name = "btnReport";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // cbxTestStandard
            // 
            this.cbxTestStandard.FormattingEnabled = true;
            this.cbxTestStandard.Items.AddRange(new object[] {
            resources.GetString("cbxTestStandard.Items"),
            resources.GetString("cbxTestStandard.Items1"),
            resources.GetString("cbxTestStandard.Items2"),
            resources.GetString("cbxTestStandard.Items3"),
            resources.GetString("cbxTestStandard.Items4"),
            resources.GetString("cbxTestStandard.Items5"),
            resources.GetString("cbxTestStandard.Items6"),
            resources.GetString("cbxTestStandard.Items7")});
            resources.ApplyResources(this.cbxTestStandard, "cbxTestStandard");
            this.cbxTestStandard.Name = "cbxTestStandard";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // btnAddTestResult
            // 
            resources.ApplyResources(this.btnAddTestResult, "btnAddTestResult");
            this.btnAddTestResult.Name = "btnAddTestResult";
            this.btnAddTestResult.UseVisualStyleBackColor = true;
            this.btnAddTestResult.Click += new System.EventHandler(this.btnAddTestResult_Click);
            // 
            // btnRemoveTestResult
            // 
            resources.ApplyResources(this.btnRemoveTestResult, "btnRemoveTestResult");
            this.btnRemoveTestResult.Name = "btnRemoveTestResult";
            this.btnRemoveTestResult.UseVisualStyleBackColor = true;
            this.btnRemoveTestResult.Click += new System.EventHandler(this.btnRemoveTestResult_Click);
            // 
            // testCondition_US1
            // 
            resources.ApplyResources(this.testCondition_US1, "testCondition_US1");
            this.testCondition_US1.Name = "testCondition_US1";
            // 
            // ReportCI220Tmpl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnRemoveTestResult);
            this.Controls.Add(this.btnAddTestResult);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbxTestStandard);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.tbCtrlTestResult);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.testCondition_US1);
            this.Controls.Add(this.btnViewSampleInfo);
            this.Controls.Add(this.btnOpenSampleInfo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbSampleInfo);
            this.Controls.Add(this.tbTmplName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "ReportCI220Tmpl";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Amplifier_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTmplName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbSampleInfo;
        private System.Windows.Forms.Button btnOpenSampleInfo;
        private System.Windows.Forms.Button btnViewSampleInfo;
        private TestCondition_US testCondition_US1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabControl tbCtrlTestResult;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnRemoveEquipment;
        private System.Windows.Forms.Button btnAddEquipment;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Button btnRemoveCali;
        private System.Windows.Forms.Button btnAddCali;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewButtonColumn dataGridViewButtonColumn1;
        private System.Windows.Forms.ComboBox cbxTestStandard;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAddTestResult;
        private System.Windows.Forms.Button btnRemoveTestResult;
    }
}