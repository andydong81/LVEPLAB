namespace LFILAB.CustomWaveForms
{
    partial class TransientPulseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TransientPulseForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudFreq = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudUMin = new System.Windows.Forms.NumericUpDown();
            this.nudUMax = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nudPeriods = new System.Windows.Forms.NumericUpDown();
            this.rbPeriods = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.totalTime = new LFILAB.UserControls.Time();
            this.rbTotalTime = new System.Windows.Forms.RadioButton();
            this.frontTime = new LFILAB.UserControls.Time();
            this.transientTime = new LFILAB.UserControls.Time();
            ((System.ComponentModel.ISupportInitialize)(this.nudFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).BeginInit();
            this.groupBox1.SuspendLayout();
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
            // nudFreq
            // 
            this.nudFreq.AccessibleDescription = null;
            this.nudFreq.AccessibleName = null;
            resources.ApplyResources(this.nudFreq, "nudFreq");
            this.nudFreq.DecimalPlaces = 8;
            this.nudFreq.Font = null;
            this.nudFreq.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudFreq.Name = "nudFreq";
            this.nudFreq.Value = new decimal(new int[] {
            30000,
            0,
            0,
            524288});
            // 
            // label3
            // 
            this.label3.AccessibleDescription = null;
            this.label3.AccessibleName = null;
            resources.ApplyResources(this.label3, "label3");
            this.label3.Font = null;
            this.label3.Name = "label3";
            // 
            // nudUMin
            // 
            this.nudUMin.AccessibleDescription = null;
            this.nudUMin.AccessibleName = null;
            resources.ApplyResources(this.nudUMin, "nudUMin");
            this.nudUMin.DecimalPlaces = 6;
            this.nudUMin.Font = null;
            this.nudUMin.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudUMin.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudUMin.Name = "nudUMin";
            this.nudUMin.Value = new decimal(new int[] {
            4,
            0,
            0,
            -2147483648});
            // 
            // nudUMax
            // 
            this.nudUMax.AccessibleDescription = null;
            this.nudUMax.AccessibleName = null;
            resources.ApplyResources(this.nudUMax, "nudUMax");
            this.nudUMax.DecimalPlaces = 6;
            this.nudUMax.Font = null;
            this.nudUMax.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudUMax.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudUMax.Name = "nudUMax";
            this.nudUMax.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AccessibleDescription = null;
            this.label2.AccessibleName = null;
            resources.ApplyResources(this.label2, "label2");
            this.label2.Font = null;
            this.label2.Name = "label2";
            // 
            // label1
            // 
            this.label1.AccessibleDescription = null;
            this.label1.AccessibleName = null;
            resources.ApplyResources(this.label1, "label1");
            this.label1.Font = null;
            this.label1.Name = "label1";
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
            // label4
            // 
            this.label4.AccessibleDescription = null;
            this.label4.AccessibleName = null;
            resources.ApplyResources(this.label4, "label4");
            this.label4.Font = null;
            this.label4.Name = "label4";
            // 
            // label5
            // 
            this.label5.AccessibleDescription = null;
            this.label5.AccessibleName = null;
            resources.ApplyResources(this.label5, "label5");
            this.label5.Font = null;
            this.label5.Name = "label5";
            // 
            // nudPeriods
            // 
            this.nudPeriods.AccessibleDescription = null;
            this.nudPeriods.AccessibleName = null;
            resources.ApplyResources(this.nudPeriods, "nudPeriods");
            this.nudPeriods.DecimalPlaces = 2;
            this.nudPeriods.Font = null;
            this.nudPeriods.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudPeriods.Name = "nudPeriods";
            this.nudPeriods.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // rbPeriods
            // 
            this.rbPeriods.AccessibleDescription = null;
            this.rbPeriods.AccessibleName = null;
            resources.ApplyResources(this.rbPeriods, "rbPeriods");
            this.rbPeriods.BackgroundImage = null;
            this.rbPeriods.Checked = true;
            this.rbPeriods.Font = null;
            this.rbPeriods.Name = "rbPeriods";
            this.rbPeriods.TabStop = true;
            this.rbPeriods.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleDescription = null;
            this.groupBox1.AccessibleName = null;
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.BackgroundImage = null;
            this.groupBox1.Controls.Add(this.totalTime);
            this.groupBox1.Controls.Add(this.nudPeriods);
            this.groupBox1.Controls.Add(this.rbTotalTime);
            this.groupBox1.Controls.Add(this.rbPeriods);
            this.groupBox1.Font = null;
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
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
            // rbTotalTime
            // 
            this.rbTotalTime.AccessibleDescription = null;
            this.rbTotalTime.AccessibleName = null;
            resources.ApplyResources(this.rbTotalTime, "rbTotalTime");
            this.rbTotalTime.BackgroundImage = null;
            this.rbTotalTime.Checked = true;
            this.rbTotalTime.Font = null;
            this.rbTotalTime.Name = "rbTotalTime";
            this.rbTotalTime.TabStop = true;
            this.rbTotalTime.UseVisualStyleBackColor = true;
            // 
            // frontTime
            // 
            this.frontTime.AccessibleDescription = null;
            this.frontTime.AccessibleName = null;
            resources.ApplyResources(this.frontTime, "frontTime");
            this.frontTime.BackgroundImage = null;
            this.frontTime.Font = null;
            this.frontTime.Name = "frontTime";
            // 
            // transientTime
            // 
            this.transientTime.AccessibleDescription = null;
            this.transientTime.AccessibleName = null;
            resources.ApplyResources(this.transientTime, "transientTime");
            this.transientTime.BackgroundImage = null;
            this.transientTime.Font = null;
            this.transientTime.Name = "transientTime";
            // 
            // TransientPulseForm
            // 
            this.AccessibleDescription = null;
            this.AccessibleName = null;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = null;
            this.Controls.Add(this.transientTime);
            this.Controls.Add(this.frontTime);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.nudFreq);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudUMin);
            this.Controls.Add(this.nudUMax);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Font = null;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = null;
            this.Name = "TransientPulseForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudFreq;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudUMin;
        private System.Windows.Forms.NumericUpDown nudUMax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudPeriods;
        private System.Windows.Forms.RadioButton rbPeriods;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbTotalTime;
        private LFILAB.UserControls.Time totalTime;
        private LFILAB.UserControls.Time frontTime;
        private LFILAB.UserControls.Time transientTime;
    }
}