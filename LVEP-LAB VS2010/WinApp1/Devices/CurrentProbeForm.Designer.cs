namespace LFILAB.Devices
{
    partial class CurrentProbeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CurrentProbeForm));
            this.label1 = new System.Windows.Forms.Label();
            this.tbTmplName = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.btnViewCorrectionTbl = new System.Windows.Forms.Button();
            this.btnOpenCorrectionTbl = new System.Windows.Forms.Button();
            this.tbCorrectionTbl = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudScale = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxCouple = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.general1 = new LFILAB.Devices.General();
            this.nudRange = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).BeginInit();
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
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.nudRange);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.btnViewCorrectionTbl);
            this.tabPage1.Controls.Add(this.btnOpenCorrectionTbl);
            this.tabPage1.Controls.Add(this.tbCorrectionTbl);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.nudScale);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.cbxCouple);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.general1);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // btnViewCorrectionTbl
            // 
            resources.ApplyResources(this.btnViewCorrectionTbl, "btnViewCorrectionTbl");
            this.btnViewCorrectionTbl.Name = "btnViewCorrectionTbl";
            this.btnViewCorrectionTbl.UseVisualStyleBackColor = true;
            this.btnViewCorrectionTbl.Click += new System.EventHandler(this.btnViewCorrectionTbl_Click);
            // 
            // btnOpenCorrectionTbl
            // 
            resources.ApplyResources(this.btnOpenCorrectionTbl, "btnOpenCorrectionTbl");
            this.btnOpenCorrectionTbl.Name = "btnOpenCorrectionTbl";
            this.btnOpenCorrectionTbl.UseVisualStyleBackColor = true;
            this.btnOpenCorrectionTbl.Click += new System.EventHandler(this.btnOpenCorrectionTbl_Click);
            // 
            // tbCorrectionTbl
            // 
            resources.ApplyResources(this.tbCorrectionTbl, "tbCorrectionTbl");
            this.tbCorrectionTbl.Name = "tbCorrectionTbl";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudScale
            // 
            this.nudScale.DecimalPlaces = 3;
            resources.ApplyResources(this.nudScale, "nudScale");
            this.nudScale.Name = "nudScale";
            this.nudScale.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // cbxCouple
            // 
            this.cbxCouple.FormattingEnabled = true;
            this.cbxCouple.Items.AddRange(new object[] {
            resources.GetString("cbxCouple.Items"),
            resources.GetString("cbxCouple.Items1")});
            resources.ApplyResources(this.cbxCouple, "cbxCouple");
            this.cbxCouple.Name = "cbxCouple";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // general1
            // 
            resources.ApplyResources(this.general1, "general1");
            this.general1.Name = "general1";
            // 
            // nudRange
            // 
            this.nudRange.DecimalPlaces = 3;
            resources.ApplyResources(this.nudRange, "nudRange");
            this.nudRange.Name = "nudRange";
            this.nudRange.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // CurrentProbeForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbTmplName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "CurrentProbeForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Amplifier_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private General general1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTmplName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxCouple;
        private System.Windows.Forms.Button btnViewCorrectionTbl;
        private System.Windows.Forms.Button btnOpenCorrectionTbl;
        private System.Windows.Forms.TextBox tbCorrectionTbl;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudScale;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudRange;
        private System.Windows.Forms.Label label6;
    }
}