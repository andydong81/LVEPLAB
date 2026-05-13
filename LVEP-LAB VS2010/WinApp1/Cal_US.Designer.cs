namespace LFILAB
{
    partial class Cal_US
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cbxCoupleMode = new System.Windows.Forms.ComboBox();
            this.nudProbeScale = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudVoltageRange = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nudTimeRange = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbxTriggerType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTriggerLevel = new System.Windows.Forms.NumericUpDown();
            this.cbxTriggerSource = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxTriggerMode = new System.Windows.Forms.ComboBox();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVoltageRange)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimeRange)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTriggerLevel)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cbxCoupleMode);
            this.groupBox3.Controls.Add(this.nudProbeScale);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.nudVoltageRange);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Location = new System.Drawing.Point(699, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(326, 125);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Vertical Settings";
            // 
            // cbxCoupleMode
            // 
            this.cbxCoupleMode.FormattingEnabled = true;
            this.cbxCoupleMode.Items.AddRange(new object[] {
            "DC 1MΩ",
            "DC 50Ω",
            "AC 1MΩ"});
            this.cbxCoupleMode.Location = new System.Drawing.Point(140, 75);
            this.cbxCoupleMode.Name = "cbxCoupleMode";
            this.cbxCoupleMode.Size = new System.Drawing.Size(121, 20);
            this.cbxCoupleMode.TabIndex = 4;
            this.cbxCoupleMode.Text = "DC 1MΩ";
            // 
            // nudProbeScale
            // 
            this.nudProbeScale.DecimalPlaces = 1;
            this.nudProbeScale.Location = new System.Drawing.Point(140, 45);
            this.nudProbeScale.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudProbeScale.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudProbeScale.Name = "nudProbeScale";
            this.nudProbeScale.Size = new System.Drawing.Size(120, 21);
            this.nudProbeScale.TabIndex = 2;
            this.nudProbeScale.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(18, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 12);
            this.label7.TabIndex = 3;
            this.label7.Text = "Probe Scale:";
            // 
            // nudVoltageRange
            // 
            this.nudVoltageRange.DecimalPlaces = 6;
            this.nudVoltageRange.Location = new System.Drawing.Point(140, 19);
            this.nudVoltageRange.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudVoltageRange.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudVoltageRange.Name = "nudVoltageRange";
            this.nudVoltageRange.Size = new System.Drawing.Size(120, 21);
            this.nudVoltageRange.TabIndex = 2;
            this.nudVoltageRange.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(18, 78);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 12);
            this.label8.TabIndex = 3;
            this.label8.Text = "Couple Modde:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "Voltage Range(V):";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nudTimeRange);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(348, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(326, 125);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Horizontal Settings";
            // 
            // nudTimeRange
            // 
            this.nudTimeRange.DecimalPlaces = 6;
            this.nudTimeRange.Location = new System.Drawing.Point(140, 19);
            this.nudTimeRange.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudTimeRange.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudTimeRange.Name = "nudTimeRange";
            this.nudTimeRange.Size = new System.Drawing.Size(120, 21);
            this.nudTimeRange.TabIndex = 2;
            this.nudTimeRange.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "Time Range(s):";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbxTriggerType);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.nudTriggerLevel);
            this.groupBox1.Controls.Add(this.cbxTriggerSource);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cbxTriggerMode);
            this.groupBox1.Location = new System.Drawing.Point(3, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(326, 125);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Trigger Settings";
            // 
            // cbxTriggerType
            // 
            this.cbxTriggerType.FormattingEnabled = true;
            this.cbxTriggerType.Items.AddRange(new object[] {
            "Roll",
            "Auto",
            "Norm"});
            this.cbxTriggerType.Location = new System.Drawing.Point(132, 20);
            this.cbxTriggerType.Name = "cbxTriggerType";
            this.cbxTriggerType.Size = new System.Drawing.Size(121, 20);
            this.cbxTriggerType.TabIndex = 4;
            this.cbxTriggerType.Text = "Roll";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 101);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 12);
            this.label6.TabIndex = 3;
            this.label6.Text = "Trigger Level(V):";
            // 
            // nudTriggerLevel
            // 
            this.nudTriggerLevel.DecimalPlaces = 3;
            this.nudTriggerLevel.Location = new System.Drawing.Point(132, 98);
            this.nudTriggerLevel.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudTriggerLevel.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.nudTriggerLevel.Name = "nudTriggerLevel";
            this.nudTriggerLevel.Size = new System.Drawing.Size(120, 21);
            this.nudTriggerLevel.TabIndex = 2;
            this.nudTriggerLevel.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cbxTriggerSource
            // 
            this.cbxTriggerSource.FormattingEnabled = true;
            this.cbxTriggerSource.Items.AddRange(new object[] {
            "CH1",
            "CH2",
            "CH3",
            "CH4"});
            this.cbxTriggerSource.Location = new System.Drawing.Point(132, 72);
            this.cbxTriggerSource.Name = "cbxTriggerSource";
            this.cbxTriggerSource.Size = new System.Drawing.Size(121, 20);
            this.cbxTriggerSource.TabIndex = 4;
            this.cbxTriggerSource.Text = "CH1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 12);
            this.label3.TabIndex = 3;
            this.label3.Text = "Trigger Type:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 12);
            this.label5.TabIndex = 3;
            this.label5.Text = "Trigger Source:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "Trigger Mode:";
            // 
            // cbxTriggerMode
            // 
            this.cbxTriggerMode.FormattingEnabled = true;
            this.cbxTriggerMode.Items.AddRange(new object[] {
            "Rise",
            "Fall"});
            this.cbxTriggerMode.Location = new System.Drawing.Point(132, 46);
            this.cbxTriggerMode.Name = "cbxTriggerMode";
            this.cbxTriggerMode.Size = new System.Drawing.Size(121, 20);
            this.cbxTriggerMode.TabIndex = 4;
            this.cbxTriggerMode.Text = "Rise";
            // 
            // Cal_US
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Cal_US";
            this.Size = new System.Drawing.Size(1035, 157);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProbeScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVoltageRange)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimeRange)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTriggerLevel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cbxCoupleMode;
        private System.Windows.Forms.NumericUpDown nudProbeScale;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudVoltageRange;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown nudTimeRange;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbxTriggerType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTriggerLevel;
        private System.Windows.Forms.ComboBox cbxTriggerSource;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxTriggerMode;
    }
}
