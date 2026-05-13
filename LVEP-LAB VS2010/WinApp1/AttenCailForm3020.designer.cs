namespace LFILAB
{
    partial class AttenCailForm3020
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
            this.btnStart = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.nudSGAttn = new System.Windows.Forms.NumericUpDown();
            this.tbCoupleMode = new System.Windows.Forms.TextBox();
            this.nudProbeScale = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.tbCurMeasuredVpp = new System.Windows.Forms.TextBox();
            this.tbCurrentSGVpp = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudSGAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 211);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(56, 23);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(258, 211);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(56, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(412, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "SG Attenuation:";
            // 
            // nudSGAttn
            // 
            this.nudSGAttn.DecimalPlaces = 4;
            this.nudSGAttn.Enabled = false;
            this.nudSGAttn.Location = new System.Drawing.Point(414, 78);
            this.nudSGAttn.Margin = new System.Windows.Forms.Padding(2);
            this.nudSGAttn.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudSGAttn.Name = "nudSGAttn";
            this.nudSGAttn.Size = new System.Drawing.Size(166, 21);
            this.nudSGAttn.TabIndex = 1;
            this.nudSGAttn.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tbCoupleMode
            // 
            this.tbCoupleMode.Enabled = false;
            this.tbCoupleMode.Location = new System.Drawing.Point(197, 78);
            this.tbCoupleMode.Margin = new System.Windows.Forms.Padding(2);
            this.tbCoupleMode.Name = "tbCoupleMode";
            this.tbCoupleMode.Size = new System.Drawing.Size(115, 21);
            this.tbCoupleMode.TabIndex = 10;
            this.tbCoupleMode.Text = "DC";
            // 
            // nudProbeScale
            // 
            this.nudProbeScale.DecimalPlaces = 2;
            this.nudProbeScale.Location = new System.Drawing.Point(197, 53);
            this.nudProbeScale.Margin = new System.Windows.Forms.Padding(2);
            this.nudProbeScale.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudProbeScale.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.nudProbeScale.Name = "nudProbeScale";
            this.nudProbeScale.Size = new System.Drawing.Size(114, 21);
            this.nudProbeScale.TabIndex = 8;
            this.nudProbeScale.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(10, 81);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Couple Mode:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 55);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 12);
            this.label8.TabIndex = 6;
            this.label8.Text = "Probe Scale:";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(1, 253);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(579, 35);
            this.progressBar1.TabIndex = 15;
            // 
            // tbCurMeasuredVpp
            // 
            this.tbCurMeasuredVpp.Location = new System.Drawing.Point(196, 161);
            this.tbCurMeasuredVpp.Margin = new System.Windows.Forms.Padding(2);
            this.tbCurMeasuredVpp.Name = "tbCurMeasuredVpp";
            this.tbCurMeasuredVpp.Size = new System.Drawing.Size(115, 21);
            this.tbCurMeasuredVpp.TabIndex = 18;
            // 
            // tbCurrentSGVpp
            // 
            this.tbCurrentSGVpp.Location = new System.Drawing.Point(196, 129);
            this.tbCurrentSGVpp.Margin = new System.Windows.Forms.Padding(2);
            this.tbCurrentSGVpp.Name = "tbCurrentSGVpp";
            this.tbCurrentSGVpp.Size = new System.Drawing.Size(115, 21);
            this.tbCurrentSGVpp.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(9, 164);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 25);
            this.label7.TabIndex = 16;
            this.label7.Text = "Current Measured Vpp(V):";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 129);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 12);
            this.label9.TabIndex = 17;
            this.label9.Text = "Current SG Vpp(V):";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(129, 211);
            this.btnOK.Margin = new System.Windows.Forms.Padding(2);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(56, 23);
            this.btnOK.TabIndex = 20;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // AttenCailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 291);
            this.ControlBox = false;
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tbCurMeasuredVpp);
            this.Controls.Add(this.tbCurrentSGVpp);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.tbCoupleMode);
            this.Controls.Add(this.nudProbeScale);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.nudSGAttn);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AttenCailForm";
            this.ShowIcon = false;
            this.Text = "AttenCailForm";
            this.Load += new System.EventHandler(this.AttenCailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSGAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudSGAttn;
        private System.Windows.Forms.TextBox tbCoupleMode;
        private System.Windows.Forms.NumericUpDown nudProbeScale;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.TextBox tbCurMeasuredVpp;
        private System.Windows.Forms.TextBox tbCurrentSGVpp;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnOK;
    }
}