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
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Power Supply£¨V£©£º";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.DecimalPlaces = 2;
            this.numericUpDown1.Location = new System.Drawing.Point(181, 24);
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
            this.button1.Location = new System.Drawing.Point(11, 176);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Power On";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(92, 176);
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
            this.label2.Location = new System.Drawing.Point(14, 70);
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
            this.cbxTestID.Location = new System.Drawing.Point(181, 61);
            this.cbxTestID.Name = "cbxTestID";
            this.cbxTestID.Size = new System.Drawing.Size(120, 20);
            this.cbxTestID.TabIndex = 4;
            this.cbxTestID.Text = "E10";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(18, 109);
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
            this.cbxProbeSignalPort.Location = new System.Drawing.Point(181, 106);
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
            this.cbxProbeHL.Location = new System.Drawing.Point(249, 106);
            this.cbxProbeHL.Name = "cbxProbeHL";
            this.cbxProbeHL.Size = new System.Drawing.Size(52, 20);
            this.cbxProbeHL.TabIndex = 6;
            this.cbxProbeHL.Text = "H";
            // 
            // btnSet
            // 
            this.btnSet.Location = new System.Drawing.Point(336, 104);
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
            this.cbxProbePort.Location = new System.Drawing.Point(92, 106);
            this.cbxProbePort.Name = "cbxProbePort";
            this.cbxProbePort.Size = new System.Drawing.Size(57, 20);
            this.cbxProbePort.TabIndex = 8;
            this.cbxProbePort.Text = "0";
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(336, 133);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(75, 23);
            this.btnRead.TabIndex = 7;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // PowerSupplyDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(423, 232);
            this.Controls.Add(this.cbxProbePort);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.btnSet);
            this.Controls.Add(this.cbxProbeHL);
            this.Controls.Add(this.cbxProbeSignalPort);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbxTestID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label1);
            this.Name = "PowerSupplyDialog";
            this.ShowIcon = false;
            this.Text = "PowerSupplyDialog";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
    }
}