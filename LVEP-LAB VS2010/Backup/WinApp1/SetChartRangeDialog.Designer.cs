namespace LFILAB
{
    partial class SetChartRangeDialog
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
            this.label1 = new System.Windows.Forms.Label();
            this.nudRefLevel = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudRange = new System.Windows.Forms.NumericUpDown();
            this.cbDisplayFixed = new System.Windows.Forms.CheckBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudRefLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reference Level:";
            // 
            // nudRefLevel
            // 
            this.nudRefLevel.Enabled = false;
            this.nudRefLevel.Location = new System.Drawing.Point(127, 36);
            this.nudRefLevel.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nudRefLevel.Minimum = new decimal(new int[] {
            9999,
            0,
            0,
            -2147483648});
            this.nudRefLevel.Name = "nudRefLevel";
            this.nudRefLevel.Size = new System.Drawing.Size(120, 21);
            this.nudRefLevel.TabIndex = 1;
            this.nudRefLevel.ValueChanged += new System.EventHandler(this.nudRefLevel_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Range:";
            // 
            // nudRange
            // 
            this.nudRange.Enabled = false;
            this.nudRange.Location = new System.Drawing.Point(127, 68);
            this.nudRange.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudRange.Name = "nudRange";
            this.nudRange.Size = new System.Drawing.Size(120, 21);
            this.nudRange.TabIndex = 3;
            this.nudRange.ValueChanged += new System.EventHandler(this.nudRange_ValueChanged);
            // 
            // cbDisplayFixed
            // 
            this.cbDisplayFixed.AutoSize = true;
            this.cbDisplayFixed.Location = new System.Drawing.Point(12, 12);
            this.cbDisplayFixed.Name = "cbDisplayFixed";
            this.cbDisplayFixed.Size = new System.Drawing.Size(138, 16);
            this.cbDisplayFixed.TabIndex = 4;
            this.cbDisplayFixed.Text = "Display Range Fixed";
            this.cbDisplayFixed.UseVisualStyleBackColor = true;
            this.cbDisplayFixed.CheckedChanged += new System.EventHandler(this.cbDisplayFixed_CheckedChanged);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(13, 116);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 5;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(94, 116);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // SetChartRangeDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 146);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.cbDisplayFixed);
            this.Controls.Add(this.nudRange);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nudRefLevel);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "SetChartRangeDialog";
            this.Text = "SetChartRangeDialog";
            ((System.ComponentModel.ISupportInitialize)(this.nudRefLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudRefLevel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudRange;
        private System.Windows.Forms.CheckBox cbDisplayFixed;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}