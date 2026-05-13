namespace LFILAB
{
    partial class PowerSupplyDialog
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
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxTestID = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxProbeSignalPort = new System.Windows.Forms.ComboBox();
            this.cbxProbeHL = new System.Windows.Forms.ComboBox();
            this.btnSet = new System.Windows.Forms.Button();
            this.cbxProbePort = new System.Windows.Forms.ComboBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnEUT = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnPowerOff_2 = new System.Windows.Forms.Button();
            this.btnPowerOn_2 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.nudV_2 = new System.Windows.Forms.NumericUpDown();
            this.btnSetDC_2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnPowerOff = new System.Windows.Forms.Button();
            this.btnPowerOn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.nudV = new System.Windows.Forms.NumericUpDown();
            this.btnSetDC = new System.Windows.Forms.Button();
            this.nudfactor = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCali = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudV_2)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudfactor)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Power Supply£¨V£©£º";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.DecimalPlaces = 2;
            this.numericUpDown1.Location = new System.Drawing.Point(183, 16);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 21);
            this.numericUpDown1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(13, 168);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Power On";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(94, 168);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Power Off";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "Test ID(E10/E13):";
            // 
            // cbxTestID
            // 
            this.cbxTestID.FormattingEnabled = true;
            this.cbxTestID.Items.AddRange(new object[] {
            "E10",
            "E13"});
            this.cbxTestID.Location = new System.Drawing.Point(183, 53);
            this.cbxTestID.Name = "cbxTestID";
            this.cbxTestID.Size = new System.Drawing.Size(120, 20);
            this.cbxTestID.TabIndex = 4;
            this.cbxTestID.Text = "E10";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 28);
            this.label3.TabIndex = 5;
            this.label3.Text = "E10/E13 Probe Set:";
            // 
            // cbxProbeSignalPort
            // 
            this.cbxProbeSignalPort.FormattingEnabled = true;
            this.cbxProbeSignalPort.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cbxProbeSignalPort.Location = new System.Drawing.Point(183, 98);
            this.cbxProbeSignalPort.Name = "cbxProbeSignalPort";
            this.cbxProbeSignalPort.Size = new System.Drawing.Size(52, 20);
            this.cbxProbeSignalPort.TabIndex = 6;
            this.cbxProbeSignalPort.Text = "1";
            // 
            // cbxProbeHL
            // 
            this.cbxProbeHL.FormattingEnabled = true;
            this.cbxProbeHL.Items.AddRange(new object[] {
            "H",
            "L"});
            this.cbxProbeHL.Location = new System.Drawing.Point(251, 98);
            this.cbxProbeHL.Name = "cbxProbeHL";
            this.cbxProbeHL.Size = new System.Drawing.Size(52, 20);
            this.cbxProbeHL.TabIndex = 6;
            this.cbxProbeHL.Text = "H";
            // 
            // btnSet
            // 
            this.btnSet.Location = new System.Drawing.Point(338, 96);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(75, 23);
            this.btnSet.TabIndex = 7;
            this.btnSet.Text = "Set";
            this.btnSet.UseVisualStyleBackColor = true;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // cbxProbePort
            // 
            this.cbxProbePort.FormattingEnabled = true;
            this.cbxProbePort.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15"});
            this.cbxProbePort.Location = new System.Drawing.Point(94, 98);
            this.cbxProbePort.Name = "cbxProbePort";
            this.cbxProbePort.Size = new System.Drawing.Size(57, 20);
            this.cbxProbePort.TabIndex = 8;
            this.cbxProbePort.Text = "0";
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(338, 125);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(75, 23);
            this.btnRead.TabIndex = 7;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(0, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(596, 254);
            this.tabControl1.TabIndex = 9;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnEUT);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.nudfactor);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.btnCali);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(588, 228);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Power Supply";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // btnEUT
            // 
            this.btnEUT.Location = new System.Drawing.Point(411, 11);
            this.btnEUT.Name = "btnEUT";
            this.btnEUT.Size = new System.Drawing.Size(116, 24);
            this.btnEUT.TabIndex = 30;
            this.btnEUT.Text = "EUT ON";
            this.btnEUT.UseVisualStyleBackColor = true;
            this.btnEUT.Click += new System.EventHandler(this.btnEUT_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnPowerOff_2);
            this.groupBox2.Controls.Add(this.btnPowerOn_2);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.nudV_2);
            this.groupBox2.Controls.Add(this.btnSetDC_2);
            this.groupBox2.Location = new System.Drawing.Point(8, 132);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(542, 87);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "¶Ë¿Ú2";
            // 
            // btnPowerOff_2
            // 
            this.btnPowerOff_2.Location = new System.Drawing.Point(114, 58);
            this.btnPowerOff_2.Name = "btnPowerOff_2";
            this.btnPowerOff_2.Size = new System.Drawing.Size(83, 23);
            this.btnPowerOff_2.TabIndex = 4;
            this.btnPowerOff_2.Text = "Power Off";
            this.btnPowerOff_2.UseVisualStyleBackColor = true;
            this.btnPowerOff_2.Click += new System.EventHandler(this.btnPowerOff_2_Click);
            // 
            // btnPowerOn_2
            // 
            this.btnPowerOn_2.Location = new System.Drawing.Point(20, 58);
            this.btnPowerOn_2.Name = "btnPowerOn_2";
            this.btnPowerOn_2.Size = new System.Drawing.Size(76, 23);
            this.btnPowerOn_2.TabIndex = 5;
            this.btnPowerOn_2.Text = "Power On";
            this.btnPowerOn_2.UseVisualStyleBackColor = true;
            this.btnPowerOn_2.Click += new System.EventHandler(this.btnPowerOn_2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(18, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 12);
            this.label7.TabIndex = 2;
            this.label7.Text = "Power Supply£¨V£©£º";
            // 
            // nudV_2
            // 
            this.nudV_2.DecimalPlaces = 4;
            this.nudV_2.Location = new System.Drawing.Point(143, 18);
            this.nudV_2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudV_2.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudV_2.Name = "nudV_2";
            this.nudV_2.Size = new System.Drawing.Size(120, 21);
            this.nudV_2.TabIndex = 3;
            // 
            // btnSetDC_2
            // 
            this.btnSetDC_2.Location = new System.Drawing.Point(285, 18);
            this.btnSetDC_2.Name = "btnSetDC_2";
            this.btnSetDC_2.Size = new System.Drawing.Size(75, 23);
            this.btnSetDC_2.TabIndex = 6;
            this.btnSetDC_2.Text = "Set";
            this.btnSetDC_2.UseVisualStyleBackColor = true;
            this.btnSetDC_2.Click += new System.EventHandler(this.btnSetDC_2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnPowerOff);
            this.groupBox1.Controls.Add(this.btnPowerOn);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.nudV);
            this.groupBox1.Controls.Add(this.btnSetDC);
            this.groupBox1.Location = new System.Drawing.Point(8, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(542, 87);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "¶Ë¿Ú1";
            // 
            // btnPowerOff
            // 
            this.btnPowerOff.Location = new System.Drawing.Point(114, 58);
            this.btnPowerOff.Name = "btnPowerOff";
            this.btnPowerOff.Size = new System.Drawing.Size(83, 23);
            this.btnPowerOff.TabIndex = 4;
            this.btnPowerOff.Text = "Power Off";
            this.btnPowerOff.UseVisualStyleBackColor = true;
            this.btnPowerOff.Click += new System.EventHandler(this.btnPowerOff_Click);
            // 
            // btnPowerOn
            // 
            this.btnPowerOn.Location = new System.Drawing.Point(20, 58);
            this.btnPowerOn.Name = "btnPowerOn";
            this.btnPowerOn.Size = new System.Drawing.Size(76, 23);
            this.btnPowerOn.TabIndex = 5;
            this.btnPowerOn.Text = "Power On";
            this.btnPowerOn.UseVisualStyleBackColor = true;
            this.btnPowerOn.Click += new System.EventHandler(this.btnPowerOn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Power Supply£¨V£©£º";
            // 
            // nudV
            // 
            this.nudV.DecimalPlaces = 4;
            this.nudV.Location = new System.Drawing.Point(143, 18);
            this.nudV.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudV.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudV.Name = "nudV";
            this.nudV.Size = new System.Drawing.Size(120, 21);
            this.nudV.TabIndex = 3;
            // 
            // btnSetDC
            // 
            this.btnSetDC.Location = new System.Drawing.Point(285, 18);
            this.btnSetDC.Name = "btnSetDC";
            this.btnSetDC.Size = new System.Drawing.Size(75, 23);
            this.btnSetDC.TabIndex = 6;
            this.btnSetDC.Text = "Set";
            this.btnSetDC.UseVisualStyleBackColor = true;
            this.btnSetDC.Click += new System.EventHandler(this.btnSetDC_Click);
            // 
            // nudfactor
            // 
            this.nudfactor.DecimalPlaces = 4;
            this.nudfactor.Location = new System.Drawing.Point(173, 15);
            this.nudfactor.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudfactor.Name = "nudfactor";
            this.nudfactor.Size = new System.Drawing.Size(120, 21);
            this.nudfactor.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 12);
            this.label5.TabIndex = 7;
            this.label5.Text = "Amplifier factor:";
            // 
            // btnCali
            // 
            this.btnCali.Location = new System.Drawing.Point(315, 13);
            this.btnCali.Name = "btnCali";
            this.btnCali.Size = new System.Drawing.Size(78, 23);
            this.btnCali.TabIndex = 6;
            this.btnCali.Text = "Calibration";
            this.btnCali.UseVisualStyleBackColor = true;
            this.btnCali.Click += new System.EventHandler(this.btnCali_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.numericUpDown1);
            this.tabPage2.Controls.Add(this.cbxProbePort);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.btnRead);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.btnSet);
            this.tabPage2.Controls.Add(this.button2);
            this.tabPage2.Controls.Add(this.cbxProbeHL);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.cbxProbeSignalPort);
            this.tabPage2.Controls.Add(this.cbxTestID);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(588, 228);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "PFS3016";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // PowerSupplyDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 265);
            this.Controls.Add(this.tabControl1);
            this.Name = "PowerSupplyDialog";
            this.ShowIcon = false;
            this.Text = "PowerSupplyDialog";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PowerSupplyDialog_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudV_2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudfactor)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxTestID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxProbeSignalPort;
        private System.Windows.Forms.ComboBox cbxProbeHL;
        private System.Windows.Forms.Button btnSet;
        private System.Windows.Forms.ComboBox cbxProbePort;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnSetDC;
        private System.Windows.Forms.Button btnPowerOn;
        private System.Windows.Forms.Button btnPowerOff;
        private System.Windows.Forms.NumericUpDown nudV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnCali;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnPowerOff_2;
        private System.Windows.Forms.Button btnPowerOn_2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudV_2;
        private System.Windows.Forms.Button btnSetDC_2;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.NumericUpDown nudfactor;
        private System.Windows.Forms.Button btnEUT;
    }
}