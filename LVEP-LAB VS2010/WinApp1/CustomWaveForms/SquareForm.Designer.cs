namespace LFILAB.CustomWaveForms
{
    partial class SquareForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SquareForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.nudUMin = new System.Windows.Forms.NumericUpDown();
            this.nudUMax = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.fallTime = new LFILAB.UserControls.Time();
            this.riseTime = new LFILAB.UserControls.Time();
            this.frontTime = new LFILAB.UserControls.Time();
            this.endTime = new LFILAB.UserControls.Time();
            this.pulseTime = new LFILAB.UserControls.Time();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUMax)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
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
            // nudUMin
            // 
            resources.ApplyResources(this.nudUMin, "nudUMin");
            this.nudUMin.DecimalPlaces = 6;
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
            // 
            // nudUMax
            // 
            resources.ApplyResources(this.nudUMax, "nudUMax");
            this.nudUMax.DecimalPlaces = 6;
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
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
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
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // fallTime
            // 
            resources.ApplyResources(this.fallTime, "fallTime");
            this.fallTime.Name = "fallTime";
            // 
            // riseTime
            // 
            resources.ApplyResources(this.riseTime, "riseTime");
            this.riseTime.Name = "riseTime";
            // 
            // frontTime
            // 
            resources.ApplyResources(this.frontTime, "frontTime");
            this.frontTime.Name = "frontTime";
            // 
            // endTime
            // 
            resources.ApplyResources(this.endTime, "endTime");
            this.endTime.Name = "endTime";
            // 
            // pulseTime
            // 
            resources.ApplyResources(this.pulseTime, "pulseTime");
            this.pulseTime.Name = "pulseTime";
            // 
            // SquareForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nudUMin);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.fallTime);
            this.Controls.Add(this.riseTime);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.frontTime);
            this.Controls.Add(this.label1);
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "SquareForm";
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
        private System.Windows.Forms.NumericUpDown nudUMin;
        private System.Windows.Forms.NumericUpDown nudUMax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private LFILAB.UserControls.Time pulseTime;
        private LFILAB.UserControls.Time endTime;
        private LFILAB.UserControls.Time frontTime;
        private UserControls.Time fallTime;
        private System.Windows.Forms.Label label7;
        private UserControls.Time riseTime;
        private System.Windows.Forms.Label label3;
    }
}