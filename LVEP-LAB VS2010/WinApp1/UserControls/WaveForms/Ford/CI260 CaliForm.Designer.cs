namespace LFILAB.WaveForms
{
    partial class CI260_CaliForm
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
            this.cbxWaveForm = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudTargetLevel = new System.Windows.Forms.NumericUpDown();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label3 = new System.Windows.Forms.Label();
            this.tbActualV = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tbVerticalPostion = new System.Windows.Forms.TextBox();
            this.tbVerticalRange = new System.Windows.Forms.TextBox();
            this.tbTimebasePostion = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbVerticalScale = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbTimebaseScale = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbLevelChanel = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nudInitialAttn = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInitialAttn)).BeginInit();
            this.SuspendLayout();
            // 
            // cbxWaveForm
            // 
            this.cbxWaveForm.FormattingEnabled = true;
            this.cbxWaveForm.Items.AddRange(new object[] {
            "WaveA,100us",
            "WaveB,100us",
            "WaveC,100us",
            "WaveD,100us"});
            this.cbxWaveForm.Location = new System.Drawing.Point(190, 16);
            this.cbxWaveForm.Name = "cbxWaveForm";
            this.cbxWaveForm.Size = new System.Drawing.Size(244, 20);
            this.cbxWaveForm.TabIndex = 0;
            this.cbxWaveForm.Text = "WaveA,100us";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "Wave Form Selction:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Target Level(Vpp):";
            // 
            // nudTargetLevel
            // 
            this.nudTargetLevel.DecimalPlaces = 2;
            this.nudTargetLevel.Location = new System.Drawing.Point(190, 55);
            this.nudTargetLevel.Name = "nudTargetLevel";
            this.nudTargetLevel.Size = new System.Drawing.Size(244, 21);
            this.nudTargetLevel.TabIndex = 3;
            this.nudTargetLevel.Value = new decimal(new int[] {
            135,
            0,
            0,
            65536});
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "Actural Level(Vpp):";
            // 
            // tbActualV
            // 
            this.tbActualV.Location = new System.Drawing.Point(190, 96);
            this.tbActualV.Name = "tbActualV";
            this.tbActualV.Size = new System.Drawing.Size(244, 21);
            this.tbActualV.TabIndex = 4;
            this.tbActualV.Text = "N/A";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(17, 350);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Attn:";
            // 
            // nudAttn
            // 
            this.nudAttn.DecimalPlaces = 4;
            this.nudAttn.Location = new System.Drawing.Point(190, 142);
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Size = new System.Drawing.Size(244, 21);
            this.nudAttn.TabIndex = 3;
            this.nudAttn.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tbVerticalPostion);
            this.groupBox3.Controls.Add(this.tbVerticalRange);
            this.groupBox3.Controls.Add(this.tbTimebasePostion);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.tbVerticalScale);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.tbTimebaseScale);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Location = new System.Drawing.Point(511, 16);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(283, 147);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "初始屏幕设置";
            // 
            // tbVerticalPostion
            // 
            this.tbVerticalPostion.Location = new System.Drawing.Point(205, 115);
            this.tbVerticalPostion.Margin = new System.Windows.Forms.Padding(2);
            this.tbVerticalPostion.Name = "tbVerticalPostion";
            this.tbVerticalPostion.Size = new System.Drawing.Size(72, 21);
            this.tbVerticalPostion.TabIndex = 10;
            this.tbVerticalPostion.Text = "0";
            // 
            // tbVerticalRange
            // 
            this.tbVerticalRange.Location = new System.Drawing.Point(205, 90);
            this.tbVerticalRange.Margin = new System.Windows.Forms.Padding(2);
            this.tbVerticalRange.Name = "tbVerticalRange";
            this.tbVerticalRange.Size = new System.Drawing.Size(72, 21);
            this.tbVerticalRange.TabIndex = 9;
            this.tbVerticalRange.Text = "2";
            // 
            // tbTimebasePostion
            // 
            this.tbTimebasePostion.Location = new System.Drawing.Point(205, 41);
            this.tbTimebasePostion.Margin = new System.Windows.Forms.Padding(2);
            this.tbTimebasePostion.Name = "tbTimebasePostion";
            this.tbTimebasePostion.Size = new System.Drawing.Size(72, 21);
            this.tbTimebasePostion.TabIndex = 8;
            this.tbTimebasePostion.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 96);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(173, 12);
            this.label12.TabIndex = 7;
            this.label12.Text = "CHANnel<m>:RANGe <Range>(v):";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Location = new System.Drawing.Point(3, 72);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(199, 14);
            this.label11.TabIndex = 6;
            this.label11.Text = "CHANnel<m>:SCALe <Scale>(v/div):";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Location = new System.Drawing.Point(3, 120);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(157, 14);
            this.label10.TabIndex = 5;
            this.label10.Text = "CHANnel<m>:POSition(div):";
            // 
            // tbVerticalScale
            // 
            this.tbVerticalScale.Location = new System.Drawing.Point(205, 66);
            this.tbVerticalScale.Margin = new System.Windows.Forms.Padding(2);
            this.tbVerticalScale.Name = "tbVerticalScale";
            this.tbVerticalScale.Size = new System.Drawing.Size(72, 21);
            this.tbVerticalScale.TabIndex = 4;
            this.tbVerticalScale.Text = "1";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Location = new System.Drawing.Point(3, 48);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(139, 14);
            this.label9.TabIndex = 3;
            this.label9.Text = "TIMebase:POSition (s):";
            // 
            // tbTimebaseScale
            // 
            this.tbTimebaseScale.Location = new System.Drawing.Point(205, 16);
            this.tbTimebaseScale.Margin = new System.Windows.Forms.Padding(2);
            this.tbTimebaseScale.Name = "tbTimebaseScale";
            this.tbTimebaseScale.Size = new System.Drawing.Size(72, 21);
            this.tbTimebaseScale.TabIndex = 2;
            this.tbTimebaseScale.Text = "1";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Location = new System.Drawing.Point(3, 24);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(139, 14);
            this.label8.TabIndex = 0;
            this.label8.Text = "TIMebase:SCALe(s/div):";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 12);
            this.label5.TabIndex = 12;
            this.label5.Text = "Osc Port Number:";
            // 
            // cmbLevelChanel
            // 
            this.cmbLevelChanel.FormattingEnabled = true;
            this.cmbLevelChanel.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.cmbLevelChanel.Location = new System.Drawing.Point(190, 214);
            this.cmbLevelChanel.Name = "cmbLevelChanel";
            this.cmbLevelChanel.Size = new System.Drawing.Size(244, 20);
            this.cmbLevelChanel.TabIndex = 13;
            this.cmbLevelChanel.Text = "1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 12);
            this.label6.TabIndex = 2;
            this.label6.Text = "Initial Attn:";
            // 
            // nudInitialAttn
            // 
            this.nudInitialAttn.DecimalPlaces = 4;
            this.nudInitialAttn.Location = new System.Drawing.Point(190, 178);
            this.nudInitialAttn.Name = "nudInitialAttn";
            this.nudInitialAttn.Size = new System.Drawing.Size(244, 21);
            this.nudInitialAttn.TabIndex = 3;
            this.nudInitialAttn.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            // 
            // CI260_CaliForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 402);
            this.Controls.Add(this.cmbLevelChanel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.tbActualV);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudInitialAttn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudAttn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudTargetLevel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxWaveForm);
            this.Name = "CI260_CaliForm";
            this.ShowIcon = false;
            this.Text = "CI260_CaliFormcs";
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInitialAttn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxWaveForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudTargetLevel;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbActualV;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox tbVerticalPostion;
        private System.Windows.Forms.TextBox tbVerticalRange;
        private System.Windows.Forms.TextBox tbTimebasePostion;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbVerticalScale;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbTimebaseScale;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbLevelChanel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudInitialAttn;
    }
}