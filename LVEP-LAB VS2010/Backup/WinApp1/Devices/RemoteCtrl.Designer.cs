namespace LFILAB.Devices
{
    partial class RemoteCtrl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RemoteCtrl));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tbPid = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbVid = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.rbUSB = new System.Windows.Forms.RadioButton();
            this.gbDriver = new System.Windows.Forms.GroupBox();
            this.rbCustom = new System.Windows.Forms.RadioButton();
            this.tbCustomDriver = new System.Windows.Forms.TextBox();
            this.btnView = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.rbInner = new System.Windows.Forms.RadioButton();
            this.nudInternalPort = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxDriver = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnWrite = new System.Windows.Forms.Button();
            this.tbRead = new System.Windows.Forms.TextBox();
            this.tbWrite = new System.Windows.Forms.TextBox();
            this.nudDataBit = new System.Windows.Forms.NumericUpDown();
            this.label17 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cbxFlowCtrl = new System.Windows.Forms.ComboBox();
            this.cbxParity = new System.Windows.Forms.ComboBox();
            this.cbxBaudRate = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cbxStopBit = new System.Windows.Forms.ComboBox();
            this.cbxCOMPort = new System.Windows.Forms.ComboBox();
            this.tbLAN = new System.Windows.Forms.TextBox();
            this.nudGpibAddr = new System.Windows.Forms.NumericUpDown();
            this.cbxGpibBus = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.rbNone = new System.Windows.Forms.RadioButton();
            this.rbRS232 = new System.Windows.Forms.RadioButton();
            this.rbLAN = new System.Windows.Forms.RadioButton();
            this.rbGPIB = new System.Windows.Forms.RadioButton();
            this.groupBox2.SuspendLayout();
            this.gbDriver.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInternalPort)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDataBit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGpibAddr)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tbPid);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.tbVid);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.rbUSB);
            this.groupBox2.Controls.Add(this.gbDriver);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.nudDataBit);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.cbxFlowCtrl);
            this.groupBox2.Controls.Add(this.cbxParity);
            this.groupBox2.Controls.Add(this.cbxBaudRate);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.cbxStopBit);
            this.groupBox2.Controls.Add(this.cbxCOMPort);
            this.groupBox2.Controls.Add(this.tbLAN);
            this.groupBox2.Controls.Add(this.nudGpibAddr);
            this.groupBox2.Controls.Add(this.cbxGpibBus);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.rbNone);
            this.groupBox2.Controls.Add(this.rbRS232);
            this.groupBox2.Controls.Add(this.rbLAN);
            this.groupBox2.Controls.Add(this.rbGPIB);
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // tbPid
            // 
            resources.ApplyResources(this.tbPid, "tbPid");
            this.tbPid.Name = "tbPid";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // tbVid
            // 
            resources.ApplyResources(this.tbVid, "tbVid");
            this.tbVid.Name = "tbVid";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // rbUSB
            // 
            resources.ApplyResources(this.rbUSB, "rbUSB");
            this.rbUSB.Name = "rbUSB";
            this.rbUSB.TabStop = true;
            this.rbUSB.UseVisualStyleBackColor = true;
            // 
            // gbDriver
            // 
            this.gbDriver.Controls.Add(this.rbCustom);
            this.gbDriver.Controls.Add(this.tbCustomDriver);
            this.gbDriver.Controls.Add(this.btnView);
            this.gbDriver.Controls.Add(this.btnOpen);
            this.gbDriver.Controls.Add(this.rbInner);
            this.gbDriver.Controls.Add(this.nudInternalPort);
            this.gbDriver.Controls.Add(this.label1);
            this.gbDriver.Controls.Add(this.cbxDriver);
            resources.ApplyResources(this.gbDriver, "gbDriver");
            this.gbDriver.Name = "gbDriver";
            this.gbDriver.TabStop = false;
            // 
            // rbCustom
            // 
            resources.ApplyResources(this.rbCustom, "rbCustom");
            this.rbCustom.Name = "rbCustom";
            this.rbCustom.TabStop = true;
            this.rbCustom.UseVisualStyleBackColor = true;
            // 
            // tbCustomDriver
            // 
            resources.ApplyResources(this.tbCustomDriver, "tbCustomDriver");
            this.tbCustomDriver.Name = "tbCustomDriver";
            // 
            // btnView
            // 
            resources.ApplyResources(this.btnView, "btnView");
            this.btnView.Name = "btnView";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnOpen
            // 
            resources.ApplyResources(this.btnOpen, "btnOpen");
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // rbInner
            // 
            this.rbInner.Checked = true;
            resources.ApplyResources(this.rbInner, "rbInner");
            this.rbInner.Name = "rbInner";
            this.rbInner.TabStop = true;
            this.rbInner.UseVisualStyleBackColor = true;
            // 
            // nudInternalPort
            // 
            resources.ApplyResources(this.nudInternalPort, "nudInternalPort");
            this.nudInternalPort.Name = "nudInternalPort";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // cbxDriver
            // 
            this.cbxDriver.FormattingEnabled = true;
            resources.ApplyResources(this.cbxDriver, "cbxDriver");
            this.cbxDriver.Name = "cbxDriver";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnRead);
            this.groupBox3.Controls.Add(this.btnWrite);
            this.groupBox3.Controls.Add(this.tbRead);
            this.groupBox3.Controls.Add(this.tbWrite);
            resources.ApplyResources(this.groupBox3, "groupBox3");
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.TabStop = false;
            // 
            // btnRead
            // 
            resources.ApplyResources(this.btnRead, "btnRead");
            this.btnRead.Name = "btnRead";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnWrite
            // 
            resources.ApplyResources(this.btnWrite, "btnWrite");
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // tbRead
            // 
            resources.ApplyResources(this.tbRead, "tbRead");
            this.tbRead.Name = "tbRead";
            // 
            // tbWrite
            // 
            resources.ApplyResources(this.tbWrite, "tbWrite");
            this.tbWrite.Name = "tbWrite";
            // 
            // nudDataBit
            // 
            resources.ApplyResources(this.nudDataBit, "nudDataBit");
            this.nudDataBit.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.nudDataBit.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDataBit.Name = "nudDataBit";
            this.nudDataBit.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            // 
            // cbxFlowCtrl
            // 
            this.cbxFlowCtrl.FormattingEnabled = true;
            this.cbxFlowCtrl.Items.AddRange(new object[] {
            resources.GetString("cbxFlowCtrl.Items"),
            resources.GetString("cbxFlowCtrl.Items1"),
            resources.GetString("cbxFlowCtrl.Items2")});
            resources.ApplyResources(this.cbxFlowCtrl, "cbxFlowCtrl");
            this.cbxFlowCtrl.Name = "cbxFlowCtrl";
            // 
            // cbxParity
            // 
            this.cbxParity.FormattingEnabled = true;
            this.cbxParity.Items.AddRange(new object[] {
            resources.GetString("cbxParity.Items"),
            resources.GetString("cbxParity.Items1"),
            resources.GetString("cbxParity.Items2"),
            resources.GetString("cbxParity.Items3"),
            resources.GetString("cbxParity.Items4")});
            resources.ApplyResources(this.cbxParity, "cbxParity");
            this.cbxParity.Name = "cbxParity";
            // 
            // cbxBaudRate
            // 
            this.cbxBaudRate.FormattingEnabled = true;
            this.cbxBaudRate.Items.AddRange(new object[] {
            resources.GetString("cbxBaudRate.Items"),
            resources.GetString("cbxBaudRate.Items1"),
            resources.GetString("cbxBaudRate.Items2"),
            resources.GetString("cbxBaudRate.Items3")});
            resources.ApplyResources(this.cbxBaudRate, "cbxBaudRate");
            this.cbxBaudRate.Name = "cbxBaudRate";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.Name = "label16";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // cbxStopBit
            // 
            this.cbxStopBit.FormattingEnabled = true;
            this.cbxStopBit.Items.AddRange(new object[] {
            resources.GetString("cbxStopBit.Items"),
            resources.GetString("cbxStopBit.Items1"),
            resources.GetString("cbxStopBit.Items2")});
            resources.ApplyResources(this.cbxStopBit, "cbxStopBit");
            this.cbxStopBit.Name = "cbxStopBit";
            // 
            // cbxCOMPort
            // 
            this.cbxCOMPort.FormattingEnabled = true;
            this.cbxCOMPort.Items.AddRange(new object[] {
            resources.GetString("cbxCOMPort.Items"),
            resources.GetString("cbxCOMPort.Items1"),
            resources.GetString("cbxCOMPort.Items2"),
            resources.GetString("cbxCOMPort.Items3"),
            resources.GetString("cbxCOMPort.Items4"),
            resources.GetString("cbxCOMPort.Items5"),
            resources.GetString("cbxCOMPort.Items6"),
            resources.GetString("cbxCOMPort.Items7"),
            resources.GetString("cbxCOMPort.Items8"),
            resources.GetString("cbxCOMPort.Items9"),
            resources.GetString("cbxCOMPort.Items10"),
            resources.GetString("cbxCOMPort.Items11")});
            resources.ApplyResources(this.cbxCOMPort, "cbxCOMPort");
            this.cbxCOMPort.Name = "cbxCOMPort";
            // 
            // tbLAN
            // 
            resources.ApplyResources(this.tbLAN, "tbLAN");
            this.tbLAN.Name = "tbLAN";
            // 
            // nudGpibAddr
            // 
            resources.ApplyResources(this.nudGpibAddr, "nudGpibAddr");
            this.nudGpibAddr.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nudGpibAddr.Name = "nudGpibAddr";
            // 
            // cbxGpibBus
            // 
            this.cbxGpibBus.FormattingEnabled = true;
            this.cbxGpibBus.Items.AddRange(new object[] {
            resources.GetString("cbxGpibBus.Items"),
            resources.GetString("cbxGpibBus.Items1"),
            resources.GetString("cbxGpibBus.Items2"),
            resources.GetString("cbxGpibBus.Items3")});
            resources.ApplyResources(this.cbxGpibBus, "cbxGpibBus");
            this.cbxGpibBus.Name = "cbxGpibBus";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // rbNone
            // 
            resources.ApplyResources(this.rbNone, "rbNone");
            this.rbNone.Checked = true;
            this.rbNone.Name = "rbNone";
            this.rbNone.TabStop = true;
            this.rbNone.UseVisualStyleBackColor = true;
            // 
            // rbRS232
            // 
            resources.ApplyResources(this.rbRS232, "rbRS232");
            this.rbRS232.Name = "rbRS232";
            this.rbRS232.UseVisualStyleBackColor = true;
            // 
            // rbLAN
            // 
            resources.ApplyResources(this.rbLAN, "rbLAN");
            this.rbLAN.Name = "rbLAN";
            this.rbLAN.UseVisualStyleBackColor = true;
            // 
            // rbGPIB
            // 
            resources.ApplyResources(this.rbGPIB, "rbGPIB");
            this.rbGPIB.Name = "rbGPIB";
            this.rbGPIB.UseVisualStyleBackColor = true;
            // 
            // RemoteCtrl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox2);
            this.Name = "RemoteCtrl";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbDriver.ResumeLayout(false);
            this.gbDriver.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInternalPort)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDataBit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGpibAddr)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbxDriver;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.TextBox tbRead;
        private System.Windows.Forms.TextBox tbWrite;
        private System.Windows.Forms.NumericUpDown nudDataBit;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbxFlowCtrl;
        private System.Windows.Forms.ComboBox cbxParity;
        private System.Windows.Forms.ComboBox cbxBaudRate;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbxStopBit;
        private System.Windows.Forms.ComboBox cbxCOMPort;
        private System.Windows.Forms.TextBox tbLAN;
        private System.Windows.Forms.NumericUpDown nudGpibAddr;
        private System.Windows.Forms.ComboBox cbxGpibBus;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RadioButton rbNone;
        private System.Windows.Forms.RadioButton rbRS232;
        private System.Windows.Forms.RadioButton rbLAN;
        private System.Windows.Forms.RadioButton rbGPIB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudInternalPort;
        private System.Windows.Forms.GroupBox gbDriver;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.RadioButton rbInner;
        private System.Windows.Forms.TextBox tbCustomDriver;
        private System.Windows.Forms.RadioButton rbCustom;
        private System.Windows.Forms.TextBox tbPid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbVid;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbUSB;
    }
}
