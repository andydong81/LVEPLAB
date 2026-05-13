namespace LFILAB
{
    partial class GlobalCfgForm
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
            this.tbSG = new System.Windows.Forms.TextBox();
            this.btnOpenSG = new System.Windows.Forms.Button();
            this.btnViewSG = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbOscilloscope = new System.Windows.Forms.TextBox();
            this.btnOpenOscilloscope = new System.Windows.Forms.Button();
            this.btnViewOscilloscope = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tbPowerSG = new System.Windows.Forms.TextBox();
            this.btnOpenPowerSG = new System.Windows.Forms.Button();
            this.btnViewPowerSG = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.nudInternalPort = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudInternalPort)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Signal Generator:";
            // 
            // tbSG
            // 
            this.tbSG.Location = new System.Drawing.Point(158, 10);
            this.tbSG.Name = "tbSG";
            this.tbSG.Size = new System.Drawing.Size(369, 21);
            this.tbSG.TabIndex = 1;
            // 
            // btnOpenSG
            // 
            this.btnOpenSG.Location = new System.Drawing.Point(533, 8);
            this.btnOpenSG.Name = "btnOpenSG";
            this.btnOpenSG.Size = new System.Drawing.Size(75, 23);
            this.btnOpenSG.TabIndex = 2;
            this.btnOpenSG.Text = "...";
            this.btnOpenSG.UseVisualStyleBackColor = true;
            this.btnOpenSG.Click += new System.EventHandler(this.btnOpenSG_Click);
            // 
            // btnViewSG
            // 
            this.btnViewSG.Location = new System.Drawing.Point(614, 8);
            this.btnViewSG.Name = "btnViewSG";
            this.btnViewSG.Size = new System.Drawing.Size(75, 23);
            this.btnViewSG.TabIndex = 2;
            this.btnViewSG.Text = "View";
            this.btnViewSG.UseVisualStyleBackColor = true;
            this.btnViewSG.Click += new System.EventHandler(this.btnViewSG_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "Ocilloscope:";
            // 
            // tbOscilloscope
            // 
            this.tbOscilloscope.Location = new System.Drawing.Point(158, 39);
            this.tbOscilloscope.Name = "tbOscilloscope";
            this.tbOscilloscope.Size = new System.Drawing.Size(369, 21);
            this.tbOscilloscope.TabIndex = 1;
            // 
            // btnOpenOscilloscope
            // 
            this.btnOpenOscilloscope.Location = new System.Drawing.Point(533, 37);
            this.btnOpenOscilloscope.Name = "btnOpenOscilloscope";
            this.btnOpenOscilloscope.Size = new System.Drawing.Size(75, 23);
            this.btnOpenOscilloscope.TabIndex = 2;
            this.btnOpenOscilloscope.Text = "...";
            this.btnOpenOscilloscope.UseVisualStyleBackColor = true;
            this.btnOpenOscilloscope.Click += new System.EventHandler(this.btnOpenOscilloscope_Click);
            // 
            // btnViewOscilloscope
            // 
            this.btnViewOscilloscope.Location = new System.Drawing.Point(614, 37);
            this.btnViewOscilloscope.Name = "btnViewOscilloscope";
            this.btnViewOscilloscope.Size = new System.Drawing.Size(75, 23);
            this.btnViewOscilloscope.TabIndex = 2;
            this.btnViewOscilloscope.Text = "View";
            this.btnViewOscilloscope.UseVisualStyleBackColor = true;
            this.btnViewOscilloscope.Click += new System.EventHandler(this.btnViewOscilloscope_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(3, 134);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(84, 134);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "Power SG:";
            // 
            // tbPowerSG
            // 
            this.tbPowerSG.Location = new System.Drawing.Point(158, 68);
            this.tbPowerSG.Name = "tbPowerSG";
            this.tbPowerSG.Size = new System.Drawing.Size(369, 21);
            this.tbPowerSG.TabIndex = 1;
            // 
            // btnOpenPowerSG
            // 
            this.btnOpenPowerSG.Location = new System.Drawing.Point(533, 66);
            this.btnOpenPowerSG.Name = "btnOpenPowerSG";
            this.btnOpenPowerSG.Size = new System.Drawing.Size(75, 23);
            this.btnOpenPowerSG.TabIndex = 2;
            this.btnOpenPowerSG.Text = "...";
            this.btnOpenPowerSG.UseVisualStyleBackColor = true;
            this.btnOpenPowerSG.Click += new System.EventHandler(this.btnOpenPowerSG_Click);
            // 
            // btnViewPowerSG
            // 
            this.btnViewPowerSG.Location = new System.Drawing.Point(614, 66);
            this.btnViewPowerSG.Name = "btnViewPowerSG";
            this.btnViewPowerSG.Size = new System.Drawing.Size(75, 23);
            this.btnViewPowerSG.TabIndex = 2;
            this.btnViewPowerSG.Text = "View";
            this.btnViewPowerSG.UseVisualStyleBackColor = true;
            this.btnViewPowerSG.Click += new System.EventHandler(this.btnViewPowerSG_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(158, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 12);
            this.label4.TabIndex = 4;
            this.label4.Text = "Internal Port:";
            // 
            // nudInternalPort
            // 
            this.nudInternalPort.Location = new System.Drawing.Point(271, 94);
            this.nudInternalPort.Name = "nudInternalPort";
            this.nudInternalPort.Size = new System.Drawing.Size(120, 21);
            this.nudInternalPort.TabIndex = 5;
            // 
            // GlobalCfgForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(701, 169);
            this.ControlBox = false;
            this.Controls.Add(this.nudInternalPort);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnViewOscilloscope);
            this.Controls.Add(this.btnOpenOscilloscope);
            this.Controls.Add(this.btnViewPowerSG);
            this.Controls.Add(this.btnViewSG);
            this.Controls.Add(this.btnOpenPowerSG);
            this.Controls.Add(this.tbOscilloscope);
            this.Controls.Add(this.btnOpenSG);
            this.Controls.Add(this.tbPowerSG);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbSG);
            this.Controls.Add(this.label1);
            this.Name = "GlobalCfgForm";
            this.ShowIcon = false;
            this.Text = "GlobalCfgForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudInternalPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbSG;
        private System.Windows.Forms.Button btnOpenSG;
        private System.Windows.Forms.Button btnViewSG;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbOscilloscope;
        private System.Windows.Forms.Button btnOpenOscilloscope;
        private System.Windows.Forms.Button btnViewOscilloscope;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbPowerSG;
        private System.Windows.Forms.Button btnOpenPowerSG;
        private System.Windows.Forms.Button btnViewPowerSG;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudInternalPort;
    }
}