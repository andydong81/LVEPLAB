namespace LFILAB.UserControls
{
    partial class LevelRange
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
            this.cbFixed = new System.Windows.Forms.CheckBox();
            this.lblRefLevel = new System.Windows.Forms.Label();
            this.nudRefLevel = new System.Windows.Forms.NumericUpDown();
            this.lblRange = new System.Windows.Forms.Label();
            this.nudRange = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudRefLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).BeginInit();
            this.SuspendLayout();
            // 
            // cbFixed
            // 
            this.cbFixed.AutoSize = true;
            this.cbFixed.Location = new System.Drawing.Point(4, 4);
            this.cbFixed.Name = "cbFixed";
            this.cbFixed.Size = new System.Drawing.Size(96, 16);
            this.cbFixed.TabIndex = 0;
            this.cbFixed.Text = "Fixed Range:";
            this.cbFixed.UseVisualStyleBackColor = true;
            this.cbFixed.CheckedChanged += new System.EventHandler(this.cbFixed_CheckedChanged);
            // 
            // lblRefLevel
            // 
            this.lblRefLevel.AutoSize = true;
            this.lblRefLevel.Location = new System.Drawing.Point(106, 4);
            this.lblRefLevel.Name = "lblRefLevel";
            this.lblRefLevel.Size = new System.Drawing.Size(59, 12);
            this.lblRefLevel.TabIndex = 1;
            this.lblRefLevel.Text = "RefLevel:";
            // 
            // nudRefLevel
            // 
            this.nudRefLevel.DecimalPlaces = 1;
            this.nudRefLevel.Enabled = false;
            this.nudRefLevel.Location = new System.Drawing.Point(171, 0);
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
            this.nudRefLevel.Size = new System.Drawing.Size(68, 21);
            this.nudRefLevel.TabIndex = 2;
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Location = new System.Drawing.Point(245, 4);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(41, 12);
            this.lblRange.TabIndex = 1;
            this.lblRange.Text = "Range:";
            // 
            // nudRange
            // 
            this.nudRange.Enabled = false;
            this.nudRange.Location = new System.Drawing.Point(292, 0);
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
            this.nudRange.Size = new System.Drawing.Size(68, 21);
            this.nudRange.TabIndex = 3;
            this.nudRange.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            // 
            // LevelRange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nudRange);
            this.Controls.Add(this.nudRefLevel);
            this.Controls.Add(this.lblRange);
            this.Controls.Add(this.lblRefLevel);
            this.Controls.Add(this.cbFixed);
            this.Name = "LevelRange";
            this.Size = new System.Drawing.Size(364, 23);
            ((System.ComponentModel.ISupportInitialize)(this.nudRefLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbFixed;
        private System.Windows.Forms.Label lblRefLevel;
        private System.Windows.Forms.NumericUpDown nudRefLevel;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.NumericUpDown nudRange;
    }
}
