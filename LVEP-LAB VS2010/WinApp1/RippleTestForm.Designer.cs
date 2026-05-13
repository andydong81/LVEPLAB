namespace LFILAB
{
    partial class RippleTestForm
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
            this.btnImport = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnExport = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblRippleLevel = new System.Windows.Forms.Label();
            this.tbR = new System.Windows.Forms.TextBox();
            this.tbCurrent = new System.Windows.Forms.TextBox();
            this.tbResonanceR = new System.Windows.Forms.TextBox();
            this.tbResonanceFreq = new System.Windows.Forms.TextBox();
            this.tbMon_I = new System.Windows.Forms.TextBox();
            this.tbRippleLevel = new System.Windows.Forms.TextBox();
            this.tbMon_V = new System.Windows.Forms.TextBox();
            this.tbCurrentLimit = new System.Windows.Forms.TextBox();
            this.tbTargetLevel = new System.Windows.Forms.TextBox();
            this.tbSGLevel = new System.Windows.Forms.TextBox();
            this.tbFreq = new System.Windows.Forms.TextBox();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblMon_I = new System.Windows.Forms.Label();
            this.lblMon_V = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCurrentLimit = new System.Windows.Forms.Label();
            this.lblTargetLevel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(1271, 730);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(82, 23);
            this.btnImport.TabIndex = 39;
            this.btnImport.Text = "Import Data";
            this.btnImport.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(1171, 239);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 28);
            this.label3.TabIndex = 32;
            this.label3.Text = "Resistance(Ω):";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(1175, 344);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 34);
            this.label4.TabIndex = 37;
            this.label4.Text = "Resonance Freq (MHz):";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1131, 702);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1137, 708);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Chart";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(1171, 730);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(89, 23);
            this.btnExport.TabIndex = 40;
            this.btnExport.Text = "Export Data";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(1175, 378);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 34);
            this.label5.TabIndex = 38;
            this.label5.Text = "Resonance Risistance (Ω):";
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(1334, 701);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(75, 23);
            this.btnReport.TabIndex = 36;
            this.btnReport.Text = "Report";
            this.btnReport.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(20, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1145, 734);
            this.tabControl1.TabIndex = 35;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1137, 708);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Table";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblCurrent
            // 
            this.lblCurrent.Location = new System.Drawing.Point(1171, 203);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(100, 28);
            this.lblCurrent.TabIndex = 33;
            this.lblCurrent.Text = "Ripple Current:";
            // 
            // lblRippleLevel
            // 
            this.lblRippleLevel.Location = new System.Drawing.Point(1171, 166);
            this.lblRippleLevel.Name = "lblRippleLevel";
            this.lblRippleLevel.Size = new System.Drawing.Size(100, 28);
            this.lblRippleLevel.TabIndex = 34;
            this.lblRippleLevel.Text = "Ripple Voltage";
            // 
            // tbR
            // 
            this.tbR.Location = new System.Drawing.Point(1277, 239);
            this.tbR.Name = "tbR";
            this.tbR.Size = new System.Drawing.Size(100, 21);
            this.tbR.TabIndex = 28;
            // 
            // tbCurrent
            // 
            this.tbCurrent.Location = new System.Drawing.Point(1277, 203);
            this.tbCurrent.Name = "tbCurrent";
            this.tbCurrent.Size = new System.Drawing.Size(100, 21);
            this.tbCurrent.TabIndex = 27;
            // 
            // tbResonanceR
            // 
            this.tbResonanceR.Location = new System.Drawing.Point(1281, 378);
            this.tbResonanceR.Name = "tbResonanceR";
            this.tbResonanceR.Size = new System.Drawing.Size(100, 21);
            this.tbResonanceR.TabIndex = 29;
            // 
            // tbResonanceFreq
            // 
            this.tbResonanceFreq.Location = new System.Drawing.Point(1279, 344);
            this.tbResonanceFreq.Name = "tbResonanceFreq";
            this.tbResonanceFreq.Size = new System.Drawing.Size(100, 21);
            this.tbResonanceFreq.TabIndex = 31;
            // 
            // tbMon_I
            // 
            this.tbMon_I.Location = new System.Drawing.Point(1281, 306);
            this.tbMon_I.Name = "tbMon_I";
            this.tbMon_I.Size = new System.Drawing.Size(100, 21);
            this.tbMon_I.TabIndex = 30;
            // 
            // tbRippleLevel
            // 
            this.tbRippleLevel.Location = new System.Drawing.Point(1277, 166);
            this.tbRippleLevel.Name = "tbRippleLevel";
            this.tbRippleLevel.Size = new System.Drawing.Size(100, 21);
            this.tbRippleLevel.TabIndex = 26;
            // 
            // tbMon_V
            // 
            this.tbMon_V.Location = new System.Drawing.Point(1281, 269);
            this.tbMon_V.Name = "tbMon_V";
            this.tbMon_V.Size = new System.Drawing.Size(100, 21);
            this.tbMon_V.TabIndex = 22;
            // 
            // tbCurrentLimit
            // 
            this.tbCurrentLimit.Location = new System.Drawing.Point(1277, 129);
            this.tbCurrentLimit.Name = "tbCurrentLimit";
            this.tbCurrentLimit.Size = new System.Drawing.Size(100, 21);
            this.tbCurrentLimit.TabIndex = 21;
            // 
            // tbTargetLevel
            // 
            this.tbTargetLevel.Location = new System.Drawing.Point(1277, 94);
            this.tbTargetLevel.Name = "tbTargetLevel";
            this.tbTargetLevel.Size = new System.Drawing.Size(100, 21);
            this.tbTargetLevel.TabIndex = 23;
            // 
            // tbSGLevel
            // 
            this.tbSGLevel.Location = new System.Drawing.Point(1277, 59);
            this.tbSGLevel.Name = "tbSGLevel";
            this.tbSGLevel.Size = new System.Drawing.Size(100, 21);
            this.tbSGLevel.TabIndex = 25;
            // 
            // tbFreq
            // 
            this.tbFreq.Location = new System.Drawing.Point(1277, 23);
            this.tbFreq.Name = "tbFreq";
            this.tbFreq.Size = new System.Drawing.Size(100, 21);
            this.tbFreq.TabIndex = 24;
            this.tbFreq.Text = "1";
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(1252, 701);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 19;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(1171, 701);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 20;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 12;
            this.listBox1.Location = new System.Drawing.Point(1167, 415);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(222, 280);
            this.listBox1.TabIndex = 18;
            // 
            // lblMon_I
            // 
            this.lblMon_I.AutoSize = true;
            this.lblMon_I.Location = new System.Drawing.Point(1175, 315);
            this.lblMon_I.Name = "lblMon_I";
            this.lblMon_I.Size = new System.Drawing.Size(101, 12);
            this.lblMon_I.TabIndex = 15;
            this.lblMon_I.Text = "MonI Read Level:";
            // 
            // lblMon_V
            // 
            this.lblMon_V.AutoSize = true;
            this.lblMon_V.Location = new System.Drawing.Point(1175, 278);
            this.lblMon_V.Name = "lblMon_V";
            this.lblMon_V.Size = new System.Drawing.Size(101, 12);
            this.lblMon_V.TabIndex = 16;
            this.lblMon_V.Text = "MonV Read Level:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1171, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 12);
            this.label2.TabIndex = 17;
            this.label2.Text = "SG Level (Vpp):";
            // 
            // lblCurrentLimit
            // 
            this.lblCurrentLimit.Location = new System.Drawing.Point(1171, 122);
            this.lblCurrentLimit.Name = "lblCurrentLimit";
            this.lblCurrentLimit.Size = new System.Drawing.Size(100, 28);
            this.lblCurrentLimit.TabIndex = 12;
            this.lblCurrentLimit.Text = "Current Limit";
            // 
            // lblTargetLevel
            // 
            this.lblTargetLevel.Location = new System.Drawing.Point(1171, 94);
            this.lblTargetLevel.Name = "lblTargetLevel";
            this.lblTargetLevel.Size = new System.Drawing.Size(100, 28);
            this.lblTargetLevel.TabIndex = 13;
            this.lblTargetLevel.Text = "Target Level";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(1171, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 28);
            this.label1.TabIndex = 14;
            this.label1.Text = "Current Frequency(MHz):";
            // 
            // RippleTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1433, 755);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.lblRippleLevel);
            this.Controls.Add(this.tbR);
            this.Controls.Add(this.tbCurrent);
            this.Controls.Add(this.tbResonanceR);
            this.Controls.Add(this.tbResonanceFreq);
            this.Controls.Add(this.tbMon_I);
            this.Controls.Add(this.tbRippleLevel);
            this.Controls.Add(this.tbMon_V);
            this.Controls.Add(this.tbCurrentLimit);
            this.Controls.Add(this.tbTargetLevel);
            this.Controls.Add(this.tbSGLevel);
            this.Controls.Add(this.tbFreq);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.lblMon_I);
            this.Controls.Add(this.lblMon_V);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblCurrentLimit);
            this.Controls.Add(this.lblTargetLevel);
            this.Controls.Add(this.label1);
            this.Name = "RippleTestForm";
            this.Text = "RippleTestForm";
            this.tabPage1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.Label lblRippleLevel;
        private System.Windows.Forms.TextBox tbR;
        private System.Windows.Forms.TextBox tbCurrent;
        private System.Windows.Forms.TextBox tbResonanceR;
        private System.Windows.Forms.TextBox tbResonanceFreq;
        private System.Windows.Forms.TextBox tbMon_I;
        private System.Windows.Forms.TextBox tbRippleLevel;
        private System.Windows.Forms.TextBox tbMon_V;
        private System.Windows.Forms.TextBox tbCurrentLimit;
        private System.Windows.Forms.TextBox tbTargetLevel;
        private System.Windows.Forms.TextBox tbSGLevel;
        private System.Windows.Forms.TextBox tbFreq;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblMon_I;
        private System.Windows.Forms.Label lblMon_V;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCurrentLimit;
        private System.Windows.Forms.Label lblTargetLevel;
        private System.Windows.Forms.Label label1;
    }
}