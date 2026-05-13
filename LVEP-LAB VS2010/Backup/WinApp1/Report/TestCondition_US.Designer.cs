namespace LFILAB
{
    partial class TestCondition_US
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
            this.tbTestLocation = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbStartTime = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbEndTime = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbTmpr = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbHumidity = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Testing Location: ";
            // 
            // tbTestLocation
            // 
            this.tbTestLocation.Location = new System.Drawing.Point(172, 12);
            this.tbTestLocation.Name = "tbTestLocation";
            this.tbTestLocation.Size = new System.Drawing.Size(430, 21);
            this.tbTestLocation.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Testing Start Date:";
            // 
            // tbStartTime
            // 
            this.tbStartTime.Location = new System.Drawing.Point(172, 46);
            this.tbStartTime.Name = "tbStartTime";
            this.tbStartTime.Size = new System.Drawing.Size(117, 21);
            this.tbStartTime.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(330, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "Testing End Date:";
            // 
            // tbEndTime
            // 
            this.tbEndTime.Location = new System.Drawing.Point(485, 46);
            this.tbEndTime.Name = "tbEndTime";
            this.tbEndTime.Size = new System.Drawing.Size(117, 21);
            this.tbEndTime.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Temperature: ";
            // 
            // tbTmpr
            // 
            this.tbTmpr.Location = new System.Drawing.Point(172, 73);
            this.tbTmpr.Name = "tbTmpr";
            this.tbTmpr.Size = new System.Drawing.Size(117, 21);
            this.tbTmpr.TabIndex = 3;
            this.tbTmpr.Text = "21¡æ~24¡æ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(330, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 12);
            this.label5.TabIndex = 2;
            this.label5.Text = "Humidity:";
            // 
            // tbHumidity
            // 
            this.tbHumidity.Location = new System.Drawing.Point(485, 73);
            this.tbHumidity.Name = "tbHumidity";
            this.tbHumidity.Size = new System.Drawing.Size(117, 21);
            this.tbHumidity.TabIndex = 3;
            this.tbHumidity.Text = "44%~47%";
            // 
            // TestCondition_US
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbHumidity);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbEndTime);
            this.Controls.Add(this.tbTmpr);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbStartTime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbTestLocation);
            this.Controls.Add(this.label1);
            this.Name = "TestCondition_US";
            this.Size = new System.Drawing.Size(626, 104);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTestLocation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbStartTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbEndTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbTmpr;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbHumidity;
    }
}
