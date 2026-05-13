namespace LFILAB.CustomWaveForms
{
    partial class ExpPulseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpPulseForm));
            this.panel1 = new System.Windows.Forms.Panel();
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
            this.label6 = new System.Windows.Forms.Label();
            this.nudUstar = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudFreq = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.pulseWidth = new LFILAB.UserControls.Time();
            this.riseTime = new LFILAB.UserControls.Time();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUstar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFreq)).BeginInit();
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
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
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
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudUstar
            // 
            this.nudUstar.DecimalPlaces = 6;
            resources.ApplyResources(this.nudUstar, "nudUstar");
            this.nudUstar.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudUstar.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudUstar.Name = "nudUstar";
            this.nudUstar.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudFreq
            // 
            this.nudFreq.DecimalPlaces = 8;
            resources.ApplyResources(this.nudFreq, "nudFreq");
            this.nudFreq.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudFreq.Name = "nudFreq";
            this.nudFreq.Value = new decimal(new int[] {
            1,
            0,
            0,
            393216});
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // pulseWidth
            // 
            resources.ApplyResources(this.pulseWidth, "pulseWidth");
            this.pulseWidth.Name = "pulseWidth";
            // 
            // riseTime
            // 
            resources.ApplyResources(this.riseTime, "riseTime");
            this.riseTime.Name = "riseTime";
            // 
            // ExpPulseForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nudPeriods);
            this.Controls.Add(this.pulseWidth);
            this.Controls.Add(this.riseTime);
            this.Controls.Add(this.nudFreq);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudUstar);
            this.Controls.Add(this.nudUMin);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudUMax);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "ExpPulseForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUstar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFreq)).EndInit();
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
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudPeriods;
        private LFILAB.UserControls.Time riseTime;
        private LFILAB.UserControls.Time pulseWidth;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudUstar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudFreq;
        private System.Windows.Forms.Label label7;
    }
}