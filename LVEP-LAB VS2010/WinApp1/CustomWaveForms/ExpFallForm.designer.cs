namespace LFILAB.CustomWaveForms
{
    partial class ExpFallForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpFallForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudUMin = new System.Windows.Forms.NumericUpDown();
            this.nudUMax = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.nudPeriods = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbAlpha = new System.Windows.Forms.RadioButton();
            this.rbWidth = new System.Windows.Forms.RadioButton();
            this.nudCutoffPercentage = new System.Windows.Forms.NumericUpDown();
            this.nudAlpha = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudSignalTime = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.riseTime = new LFILAB.UserControls.Time();
            this.fallWidth = new LFILAB.UserControls.Time();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCutoffPercentage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSignalTime)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // nudUMin
            // 
            this.nudUMin.DecimalPlaces = 6;
            resources.ApplyResources(this.nudUMin, "nudUMin");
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
            this.nudUMax.DecimalPlaces = 6;
            resources.ApplyResources(this.nudUMax, "nudUMax");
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
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            // nudPeriods
            // 
            resources.ApplyResources(this.nudPeriods, "nudPeriods");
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
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.fallWidth);
            this.groupBox1.Controls.Add(this.rbAlpha);
            this.groupBox1.Controls.Add(this.rbWidth);
            this.groupBox1.Controls.Add(this.nudCutoffPercentage);
            this.groupBox1.Controls.Add(this.nudAlpha);
            this.groupBox1.Controls.Add(this.label4);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // rbAlpha
            // 
            resources.ApplyResources(this.rbAlpha, "rbAlpha");
            this.rbAlpha.Name = "rbAlpha";
            this.rbAlpha.UseVisualStyleBackColor = true;
            // 
            // rbWidth
            // 
            resources.ApplyResources(this.rbWidth, "rbWidth");
            this.rbWidth.Checked = true;
            this.rbWidth.Name = "rbWidth";
            this.rbWidth.TabStop = true;
            this.rbWidth.UseVisualStyleBackColor = true;
            // 
            // nudCutoffPercentage
            // 
            this.nudCutoffPercentage.DecimalPlaces = 6;
            resources.ApplyResources(this.nudCutoffPercentage, "nudCutoffPercentage");
            this.nudCutoffPercentage.Name = "nudCutoffPercentage";
            this.nudCutoffPercentage.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudAlpha
            // 
            this.nudAlpha.DecimalPlaces = 6;
            resources.ApplyResources(this.nudAlpha, "nudAlpha");
            this.nudAlpha.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudAlpha.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudAlpha.Name = "nudAlpha";
            this.nudAlpha.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147418112});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudSignalTime
            // 
            this.nudSignalTime.DecimalPlaces = 6;
            resources.ApplyResources(this.nudSignalTime, "nudSignalTime");
            this.nudSignalTime.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.nudSignalTime.Name = "nudSignalTime";
            this.nudSignalTime.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // riseTime
            // 
            resources.ApplyResources(this.riseTime, "riseTime");
            this.riseTime.Name = "riseTime";
            // 
            // fallWidth
            // 
            resources.ApplyResources(this.fallWidth, "fallWidth");
            this.fallWidth.Name = "fallWidth";
            // 
            // ExpFallForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label5);
            this.Controls.Add(this.riseTime);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.nudPeriods);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.nudSignalTime);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.nudUMin);
            this.Controls.Add(this.nudUMax);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "ExpFallForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCutoffPercentage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSignalTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nudUMin;
        private System.Windows.Forms.NumericUpDown nudUMax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.NumericUpDown nudPeriods;
        private LFILAB.UserControls.Time fallWidth;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbAlpha;
        private System.Windows.Forms.RadioButton rbWidth;
        private System.Windows.Forms.NumericUpDown nudAlpha;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudSignalTime;
        private System.Windows.Forms.NumericUpDown nudCutoffPercentage;
        private System.Windows.Forms.Label label4;
        private UserControls.Time riseTime;
        private System.Windows.Forms.Label label5;
    }
}