namespace LFILAB.CustomWaveForms
{
    partial class SuperImposedSineForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SuperImposedSineForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.nudVpp = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.nudOffset = new System.Windows.Forms.NumericUpDown();
            this.totalTime = new LFILAB.UserControls.Time();
            this.nudStartFreq = new System.Windows.Forms.NumericUpDown();
            this.nudStopFreq = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbFreqLog = new System.Windows.Forms.CheckBox();
            this.cbFreqWrap = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudVpp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopFreq)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // nudVpp
            // 
            this.nudVpp.DecimalPlaces = 6;
            resources.ApplyResources(this.nudVpp, "nudVpp");
            this.nudVpp.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudVpp.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudVpp.Name = "nudVpp";
            this.nudVpp.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnRefresh
            // 
            resources.ApplyResources(this.btnRefresh, "btnRefresh");
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // nudOffset
            // 
            this.nudOffset.DecimalPlaces = 6;
            resources.ApplyResources(this.nudOffset, "nudOffset");
            this.nudOffset.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudOffset.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudOffset.Name = "nudOffset";
            this.nudOffset.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // totalTime
            // 
            resources.ApplyResources(this.totalTime, "totalTime");
            this.totalTime.Name = "totalTime";
            // 
            // nudStartFreq
            // 
            this.nudStartFreq.DecimalPlaces = 6;
            resources.ApplyResources(this.nudStartFreq, "nudStartFreq");
            this.nudStartFreq.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStartFreq.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudStartFreq.Name = "nudStartFreq";
            this.nudStartFreq.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // nudStopFreq
            // 
            this.nudStopFreq.DecimalPlaces = 6;
            resources.ApplyResources(this.nudStopFreq, "nudStopFreq");
            this.nudStopFreq.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudStopFreq.Name = "nudStopFreq";
            this.nudStopFreq.Value = new decimal(new int[] {
            150000,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // cbFreqLog
            // 
            resources.ApplyResources(this.cbFreqLog, "cbFreqLog");
            this.cbFreqLog.Name = "cbFreqLog";
            this.cbFreqLog.UseVisualStyleBackColor = true;
            // 
            // cbFreqWrap
            // 
            resources.ApplyResources(this.cbFreqWrap, "cbFreqWrap");
            this.cbFreqWrap.Name = "cbFreqWrap";
            this.cbFreqWrap.UseVisualStyleBackColor = true;
            // 
            // SuperImposedSineForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cbFreqWrap);
            this.Controls.Add(this.cbFreqLog);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.totalTime);
            this.Controls.Add(this.nudOffset);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nudStopFreq);
            this.Controls.Add(this.nudStartFreq);
            this.Controls.Add(this.nudVpp);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "SuperImposedSineForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudVpp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStopFreq)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudVpp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.NumericUpDown nudOffset;
        private LFILAB.UserControls.Time totalTime;
        private System.Windows.Forms.NumericUpDown nudStartFreq;
        private System.Windows.Forms.NumericUpDown nudStopFreq;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox cbFreqLog;
        private System.Windows.Forms.CheckBox cbFreqWrap;
    }
}