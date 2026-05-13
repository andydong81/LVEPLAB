namespace LFILAB.CustomWaveForms
{
    partial class PulseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PulseForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.totalTime = new LFILAB.UserControls.Time();
            this.nudPeriods = new System.Windows.Forms.NumericUpDown();
            this.rbTotalTime = new System.Windows.Forms.RadioButton();
            this.rbPeriods = new System.Windows.Forms.RadioButton();
            this.nudUMin = new System.Windows.Forms.NumericUpDown();
            this.nudUMax = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pulseTime = new LFILAB.UserControls.Time();
            this.endTime = new LFILAB.UserControls.Time();
            this.frontTime = new LFILAB.UserControls.Time();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).BeginInit();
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
            4,
            0,
            0,
            0});
            // 
            // rbTotalTime
            // 
            this.rbTotalTime.AccessibleDescription = null;
            this.rbTotalTime.AccessibleName = null;
            resources.ApplyResources(this.rbTotalTime, "rbTotalTime");
            this.rbTotalTime.BackgroundImage = null;
            this.rbTotalTime.Font = null;
            this.rbTotalTime.Name = "rbTotalTime";
            this.rbTotalTime.UseVisualStyleBackColor = true;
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
            5,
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
            5,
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
            // label6
            // 
            this.label6.AccessibleDescription = null;
            this.label6.AccessibleName = null;
            resources.ApplyResources(this.label6, "label6");
            this.label6.Font = null;
            this.label6.Name = "label6";
            // 
            // pulseTime
            // 
            this.pulseTime.AccessibleDescription = null;
            this.pulseTime.AccessibleName = null;
            resources.ApplyResources(this.pulseTime, "pulseTime");
            this.pulseTime.BackgroundImage = null;
            this.pulseTime.Font = null;
            this.pulseTime.Name = "pulseTime";
            // 
            // endTime
            // 
            this.endTime.AccessibleDescription = null;
            this.endTime.AccessibleName = null;
            resources.ApplyResources(this.endTime, "endTime");
            this.endTime.BackgroundImage = null;
            this.endTime.Font = null;
            this.endTime.Name = "endTime";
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
            // PulseForm
            // 
            this.AccessibleDescription = null;
            this.AccessibleName = null;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = null;
            this.Controls.Add(this.frontTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.nudUMin);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.endTime);
            this.Controls.Add(this.nudUMax);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.pulseTime);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel1);
            this.Font = null;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = null;
            this.Name = "PulseForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown nudPeriods;
        private System.Windows.Forms.RadioButton rbTotalTime;
        private System.Windows.Forms.RadioButton rbPeriods;
        private System.Windows.Forms.NumericUpDown nudUMin;
        private System.Windows.Forms.NumericUpDown nudUMax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private LFILAB.UserControls.Time pulseTime;
        private LFILAB.UserControls.Time totalTime;
        private LFILAB.UserControls.Time endTime;
        private LFILAB.UserControls.Time frontTime;
    }
}