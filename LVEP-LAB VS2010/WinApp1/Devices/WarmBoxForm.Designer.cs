namespace LFILAB.Devices
{
    partial class WarmBoxForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WarmBoxForm));
            this.general1 = new LFILAB.Devices.General();
            this.remoteCtrl1 = new LFILAB.Devices.RemoteCtrl();
            this.label1 = new System.Windows.Forms.Label();
            this.tbTmplName = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.nudStartTmpr = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudStopTmpr = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudRIseRate = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudFallRate = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartTmpr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopTmpr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRIseRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallRate)).BeginInit();
            this.SuspendLayout();
            // 
            // general1
            // 
            resources.ApplyResources(this.general1, "general1");
            this.general1.Name = "general1";
            // 
            // remoteCtrl1
            // 
            resources.ApplyResources(this.remoteCtrl1, "remoteCtrl1");
            this.remoteCtrl1.Name = "remoteCtrl1";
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
            // nudStartTmpr
            // 
            resources.ApplyResources(this.nudStartTmpr, "nudStartTmpr");
            this.nudStartTmpr.DecimalPlaces = 2;
            this.nudStartTmpr.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStartTmpr.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudStartTmpr.Name = "nudStartTmpr";
            this.nudStartTmpr.Value = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudStopTmpr
            // 
            resources.ApplyResources(this.nudStopTmpr, "nudStopTmpr");
            this.nudStopTmpr.DecimalPlaces = 2;
            this.nudStopTmpr.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStopTmpr.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudStopTmpr.Name = "nudStopTmpr";
            this.nudStopTmpr.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudRIseRate
            // 
            resources.ApplyResources(this.nudRIseRate, "nudRIseRate");
            this.nudRIseRate.DecimalPlaces = 2;
            this.nudRIseRate.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudRIseRate.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudRIseRate.Name = "nudRIseRate";
            this.nudRIseRate.Value = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudFallRate
            // 
            resources.ApplyResources(this.nudFallRate, "nudFallRate");
            this.nudFallRate.DecimalPlaces = 2;
            this.nudFallRate.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudFallRate.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudFallRate.Name = "nudFallRate";
            this.nudFallRate.Value = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            // 
            // WarmBoxForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nudStopTmpr);
            this.Controls.Add(this.nudFallRate);
            this.Controls.Add(this.nudRIseRate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudStartTmpr);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbTmplName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.remoteCtrl1);
            this.Controls.Add(this.general1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "WarmBoxForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SignalGeneratorForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.nudStartTmpr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopTmpr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRIseRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFallRate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private General general1;
        private RemoteCtrl remoteCtrl1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTmplName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudStartTmpr;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudStopTmpr;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudRIseRate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudFallRate;
    }
}