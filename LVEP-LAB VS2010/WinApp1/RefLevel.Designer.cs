namespace LFILAB
{
    partial class RefLevel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudRefLevel = new System.Windows.Forms.NumericUpDown();
            this.nudRange = new System.Windows.Forms.NumericUpDown();
            this.cbxAutoRange = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudRefLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(112, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "参考电平：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(112, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "范围：";
            // 
            // nudRefLevel
            // 
            this.nudRefLevel.Location = new System.Drawing.Point(187, 1);
            this.nudRefLevel.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudRefLevel.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudRefLevel.Name = "nudRefLevel";
            this.nudRefLevel.Size = new System.Drawing.Size(59, 21);
            this.nudRefLevel.TabIndex = 1;
            this.nudRefLevel.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudRefLevel.ValueChanged += new System.EventHandler(this.nudRefLevel_ValueChanged);
            // 
            // nudRange
            // 
            this.nudRange.Location = new System.Drawing.Point(187, 28);
            this.nudRange.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudRange.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRange.Name = "nudRange";
            this.nudRange.Size = new System.Drawing.Size(57, 21);
            this.nudRange.TabIndex = 1;
            this.nudRange.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            this.nudRange.ValueChanged += new System.EventHandler(this.nudRange_ValueChanged);
            // 
            // cbxAutoRange
            // 
            this.cbxAutoRange.AutoSize = true;
            this.cbxAutoRange.Checked = true;
            this.cbxAutoRange.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxAutoRange.Location = new System.Drawing.Point(3, 6);
            this.cbxAutoRange.Name = "cbxAutoRange";
            this.cbxAutoRange.Size = new System.Drawing.Size(72, 16);
            this.cbxAutoRange.TabIndex = 2;
            this.cbxAutoRange.Text = "自动范围";
            this.cbxAutoRange.UseVisualStyleBackColor = true;
            this.cbxAutoRange.CheckedChanged += new System.EventHandler(this.cbxAutoRange_CheckedChanged);
            // 
            // RefLevel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cbxAutoRange);
            this.Controls.Add(this.nudRange);
            this.Controls.Add(this.nudRefLevel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "RefLevel";
            this.Size = new System.Drawing.Size(248, 52);
            ((System.ComponentModel.ISupportInitialize)(this.nudRefLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudRefLevel;
        private System.Windows.Forms.NumericUpDown nudRange;
        private System.Windows.Forms.CheckBox cbxAutoRange;
    }
}
