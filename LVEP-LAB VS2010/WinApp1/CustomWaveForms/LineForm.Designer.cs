namespace LFILAB.CustomWaveForms
{
    partial class LineForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LineForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.nudStartV = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.nudStopV = new System.Windows.Forms.NumericUpDown();
            this.totalTime = new LFILAB.UserControls.Time();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopV)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.AccessibleDescription = null;
            this.panel1.AccessibleName = null;
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackgroundImage = null;
            this.panel1.Font = null;
            this.panel1.Name = "panel1";
            // 
            // label1
            // 
            this.label1.AccessibleDescription = null;
            this.label1.AccessibleName = null;
            resources.ApplyResources(this.label1, "label1");
            this.label1.Font = null;
            this.label1.Name = "label1";
            // 
            // nudStartV
            // 
            this.nudStartV.AccessibleDescription = null;
            this.nudStartV.AccessibleName = null;
            resources.ApplyResources(this.nudStartV, "nudStartV");
            this.nudStartV.DecimalPlaces = 6;
            this.nudStartV.Font = null;
            this.nudStartV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStartV.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudStartV.Name = "nudStartV";
            this.nudStartV.Value = new decimal(new int[] {
            5,
            0,
            0,
            -2147483648});
            // 
            // label2
            // 
            this.label2.AccessibleDescription = null;
            this.label2.AccessibleName = null;
            resources.ApplyResources(this.label2, "label2");
            this.label2.Font = null;
            this.label2.Name = "label2";
            // 
            // label3
            // 
            this.label3.AccessibleDescription = null;
            this.label3.AccessibleName = null;
            resources.ApplyResources(this.label3, "label3");
            this.label3.Font = null;
            this.label3.Name = "label3";
            // 
            // btnOK
            // 
            this.btnOK.AccessibleDescription = null;
            this.btnOK.AccessibleName = null;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackgroundImage = null;
            this.btnOK.Font = null;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.AccessibleDescription = null;
            this.btnRefresh.AccessibleName = null;
            resources.ApplyResources(this.btnRefresh, "btnRefresh");
            this.btnRefresh.BackgroundImage = null;
            this.btnRefresh.Font = null;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.AccessibleDescription = null;
            this.btnCancel.AccessibleName = null;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackgroundImage = null;
            this.btnCancel.Font = null;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // nudStopV
            // 
            this.nudStopV.AccessibleDescription = null;
            this.nudStopV.AccessibleName = null;
            resources.ApplyResources(this.nudStopV, "nudStopV");
            this.nudStopV.DecimalPlaces = 6;
            this.nudStopV.Font = null;
            this.nudStopV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStopV.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudStopV.Name = "nudStopV";
            this.nudStopV.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // totalTime
            // 
            this.totalTime.AccessibleDescription = null;
            this.totalTime.AccessibleName = null;
            resources.ApplyResources(this.totalTime, "totalTime");
            this.totalTime.BackgroundImage = null;
            this.totalTime.Font = null;
            this.totalTime.Name = "totalTime";
            // 
            // LineForm
            // 
            this.AccessibleDescription = null;
            this.AccessibleName = null;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = null;
            this.Controls.Add(this.totalTime);
            this.Controls.Add(this.nudStopV);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nudStartV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Font = null;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = null;
            this.Name = "LineForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudStartV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudStartV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.NumericUpDown nudStopV;
        private LFILAB.UserControls.Time totalTime;
    }
}