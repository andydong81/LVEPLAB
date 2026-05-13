namespace LFILAB
{
    partial class CustomWave_UC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomWave_UC));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.nudIntervalTime = new System.Windows.Forms.NumericUpDown();
            this.nudFinishTime = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nudIntervalLevel = new System.Windows.Forms.NumericUpDown();
            this.nudFinishedLevel = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudPowerOnTime = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudPowerOnLevel = new System.Windows.Forms.NumericUpDown();
            this.nudPeriods = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.tbSG = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.nudPortNum = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.nudAttn = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudStepTime = new System.Windows.Forms.NumericUpDown();
            this.rbStepTime = new System.Windows.Forms.RadioButton();
            this.nudTotalPoints = new System.Windows.Forms.NumericUpDown();
            this.rbTotalPoints = new System.Windows.Forms.RadioButton();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cbxWaveForm = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnInsert = new System.Windows.Forms.Button();
            this.pnlWaveSegs = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntervalTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFinishTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntervalLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFinishedLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPortNum)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStepTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotalPoints)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.pnlChart, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // pnlChart
            // 
            resources.ApplyResources(this.pnlChart, "pnlChart");
            this.pnlChart.Name = "pnlChart";
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Controls.Add(this.nudIntervalTime);
            this.panel4.Controls.Add(this.nudFinishTime);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.nudIntervalLevel);
            this.panel4.Controls.Add(this.nudFinishedLevel);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.nudPowerOnTime);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.nudPowerOnLevel);
            this.panel4.Controls.Add(this.nudPeriods);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.tbSG);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.btnOpen);
            this.panel4.Controls.Add(this.btnView);
            this.panel4.Controls.Add(this.nudPortNum);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Name = "panel4";
            // 
            // nudIntervalTime
            // 
            resources.ApplyResources(this.nudIntervalTime, "nudIntervalTime");
            this.nudIntervalTime.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudIntervalTime.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudIntervalTime.Name = "nudIntervalTime";
            // 
            // nudFinishTime
            // 
            resources.ApplyResources(this.nudFinishTime, "nudFinishTime");
            this.nudFinishTime.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudFinishTime.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudFinishTime.Name = "nudFinishTime";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // nudIntervalLevel
            // 
            resources.ApplyResources(this.nudIntervalLevel, "nudIntervalLevel");
            this.nudIntervalLevel.DecimalPlaces = 2;
            this.nudIntervalLevel.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudIntervalLevel.Name = "nudIntervalLevel";
            // 
            // nudFinishedLevel
            // 
            resources.ApplyResources(this.nudFinishedLevel, "nudFinishedLevel");
            this.nudFinishedLevel.DecimalPlaces = 2;
            this.nudFinishedLevel.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudFinishedLevel.Name = "nudFinishedLevel";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // nudPowerOnTime
            // 
            resources.ApplyResources(this.nudPowerOnTime, "nudPowerOnTime");
            this.nudPowerOnTime.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudPowerOnTime.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudPowerOnTime.Name = "nudPowerOnTime";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudPowerOnLevel
            // 
            resources.ApplyResources(this.nudPowerOnLevel, "nudPowerOnLevel");
            this.nudPowerOnLevel.DecimalPlaces = 2;
            this.nudPowerOnLevel.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudPowerOnLevel.Name = "nudPowerOnLevel";
            // 
            // nudPeriods
            // 
            resources.ApplyResources(this.nudPeriods, "nudPeriods");
            this.nudPeriods.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPeriods.Name = "nudPeriods";
            this.nudPeriods.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // tbSG
            // 
            resources.ApplyResources(this.tbSG, "tbSG");
            this.tbSG.Name = "tbSG";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // btnOpen
            // 
            resources.ApplyResources(this.btnOpen, "btnOpen");
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnView
            // 
            resources.ApplyResources(this.btnView, "btnView");
            this.btnView.Name = "btnView";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // nudPortNum
            // 
            resources.ApplyResources(this.nudPortNum, "nudPortNum");
            this.nudPortNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPortNum.Name = "nudPortNum";
            this.nudPortNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlWaveSegs, 0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Controls.Add(this.nudAttn);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.nudStepTime);
            this.panel3.Controls.Add(this.rbStepTime);
            this.panel3.Controls.Add(this.nudTotalPoints);
            this.panel3.Controls.Add(this.rbTotalPoints);
            this.panel3.Controls.Add(this.btnAdd);
            this.panel3.Controls.Add(this.cbxWaveForm);
            this.panel3.Controls.Add(this.btnRefresh);
            this.panel3.Controls.Add(this.btnRight);
            this.panel3.Controls.Add(this.btnLeft);
            this.panel3.Controls.Add(this.btnDelete);
            this.panel3.Controls.Add(this.btnInsert);
            this.panel3.Name = "panel3";
            // 
            // nudAttn
            // 
            resources.ApplyResources(this.nudAttn, "nudAttn");
            this.nudAttn.DecimalPlaces = 4;
            this.nudAttn.Name = "nudAttn";
            this.nudAttn.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // nudStepTime
            // 
            resources.ApplyResources(this.nudStepTime, "nudStepTime");
            this.nudStepTime.DecimalPlaces = 6;
            this.nudStepTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudStepTime.Name = "nudStepTime";
            this.nudStepTime.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // rbStepTime
            // 
            resources.ApplyResources(this.rbStepTime, "rbStepTime");
            this.rbStepTime.Name = "rbStepTime";
            this.rbStepTime.UseVisualStyleBackColor = true;
            // 
            // nudTotalPoints
            // 
            resources.ApplyResources(this.nudTotalPoints, "nudTotalPoints");
            this.nudTotalPoints.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nudTotalPoints.Name = "nudTotalPoints";
            this.nudTotalPoints.Value = new decimal(new int[] {
            20001,
            0,
            0,
            0});
            // 
            // rbTotalPoints
            // 
            resources.ApplyResources(this.rbTotalPoints, "rbTotalPoints");
            this.rbTotalPoints.Checked = true;
            this.rbTotalPoints.Name = "rbTotalPoints";
            this.rbTotalPoints.TabStop = true;
            this.rbTotalPoints.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cbxWaveForm
            // 
            resources.ApplyResources(this.cbxWaveForm, "cbxWaveForm");
            this.cbxWaveForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxWaveForm.FormattingEnabled = true;
            this.cbxWaveForm.Name = "cbxWaveForm";
            // 
            // btnRefresh
            // 
            resources.ApplyResources(this.btnRefresh, "btnRefresh");
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnRight
            // 
            resources.ApplyResources(this.btnRight, "btnRight");
            this.btnRight.Name = "btnRight";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // btnLeft
            // 
            resources.ApplyResources(this.btnLeft, "btnLeft");
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnInsert
            // 
            resources.ApplyResources(this.btnInsert, "btnInsert");
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // pnlWaveSegs
            // 
            resources.ApplyResources(this.pnlWaveSegs, "pnlWaveSegs");
            this.pnlWaveSegs.BackColor = System.Drawing.Color.White;
            this.pnlWaveSegs.Name = "pnlWaveSegs";
            // 
            // CustomWave_UC
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CustomWave_UC";
            this.SizeChanged += new System.EventHandler(this.CustomWaveFormTest_SizeChanged);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntervalTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFinishTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntervalLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFinishedLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerOnLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeriods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPortNum)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAttn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStepTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotalPoints)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Panel pnlWaveSegs;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.TextBox tbSG;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxWaveForm;
        private System.Windows.Forms.NumericUpDown nudPeriods;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudStepTime;
        private System.Windows.Forms.RadioButton rbStepTime;
        private System.Windows.Forms.NumericUpDown nudTotalPoints;
        private System.Windows.Forms.RadioButton rbTotalPoints;
        private System.Windows.Forms.NumericUpDown nudAttn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudPortNum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudPowerOnLevel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudFinishedLevel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudPowerOnTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudFinishTime;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudIntervalTime;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudIntervalLevel;
        private System.Windows.Forms.Label label9;

    }
}