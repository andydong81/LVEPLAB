namespace LFILAB
{
    partial class PulseVppDialogForm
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
            this.nudHighV = new System.Windows.Forms.NumericUpDown();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.nudProbeAttn = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nudLowV = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudPulseFrequency = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudDutyCycle = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudHighV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPulseFrequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDutyCycle)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "High Voltage(V) : ";
            // 
            // nudHighV
            // 
            this.nudHighV.DecimalPlaces = 2;
            this.nudHighV.Location = new System.Drawing.Point(221, 22);
            this.nudHighV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudHighV.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudHighV.Name = "nudHighV";
            this.nudHighV.Size = new System.Drawing.Size(222, 25);
            this.nudHighV.TabIndex = 1;
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(16, 278);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 29);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(108, 278);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 29);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Probe Attenuation:";
            // 
            // nudProbeAttn
            // 
            this.nudProbeAttn.DecimalPlaces = 2;
            this.nudProbeAttn.Location = new System.Drawing.Point(221, 108);
            this.nudProbeAttn.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudProbeAttn.Name = "nudProbeAttn";
            this.nudProbeAttn.Size = new System.Drawing.Size(222, 25);
            this.nudProbeAttn.TabIndex = 1;
            this.nudProbeAttn.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Low Voltage(V) : ";
            // 
            // nudLowV
            // 
            this.nudLowV.DecimalPlaces = 2;
            this.nudLowV.Location = new System.Drawing.Point(221, 63);
            this.nudLowV.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudLowV.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudLowV.Name = "nudLowV";
            this.nudLowV.Size = new System.Drawing.Size(222, 25);
            this.nudLowV.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Pulse Frequency(Hz):";
            // 
            // nudPulseFrequency
            // 
            this.nudPulseFrequency.DecimalPlaces = 2;
            this.nudPulseFrequency.Location = new System.Drawing.Point(221, 151);
            this.nudPulseFrequency.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudPulseFrequency.Name = "nudPulseFrequency";
            this.nudPulseFrequency.Size = new System.Drawing.Size(222, 25);
            this.nudPulseFrequency.TabIndex = 1;
            this.nudPulseFrequency.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 194);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(167, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Pulse Duty Cycle(%):";
            // 
            // nudDutyCycle
            // 
            this.nudDutyCycle.DecimalPlaces = 2;
            this.nudDutyCycle.Location = new System.Drawing.Point(221, 192);
            this.nudDutyCycle.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudDutyCycle.Name = "nudDutyCycle";
            this.nudDutyCycle.Size = new System.Drawing.Size(222, 25);
            this.nudDutyCycle.TabIndex = 1;
            this.nudDutyCycle.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // PulseVppDialogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(553, 313);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.nudDutyCycle);
            this.Controls.Add(this.nudPulseFrequency);
            this.Controls.Add(this.nudProbeAttn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudLowV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudHighV);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "PulseVppDialogForm";
            this.ShowIcon = false;
            this.Text = "VppDialogForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudHighV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLowV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPulseFrequency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDutyCycle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudHighV;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudProbeAttn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudLowV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudPulseFrequency;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudDutyCycle;
    }
}