namespace LFILAB
{
    partial class CustomWaveFormTest_2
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomWaveFormTest_2));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancelTmpl = new System.Windows.Forms.Button();
            this.btnSaveTmpl = new System.Windows.Forms.Button();
            this.tbTemplateName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tbTest = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbAdvanced = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbAddZero = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudPowerSupply = new System.Windows.Forms.NumericUpDown();
            this.nudAmpFactor = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.nudSampleRate = new System.Windows.Forms.NumericUpDown();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnAddWaveForm = new System.Windows.Forms.Button();
            this.btnRemoveWaveForm = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnWavePoints = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerSuperImposedSine = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerSupply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmpFactor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSampleRate)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tabControl1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 0, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnCancelTmpl);
            this.panel1.Controls.Add(this.btnSaveTmpl);
            this.panel1.Controls.Add(this.tbTemplateName);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // btnCancelTmpl
            // 
            resources.ApplyResources(this.btnCancelTmpl, "btnCancelTmpl");
            this.btnCancelTmpl.Name = "btnCancelTmpl";
            this.btnCancelTmpl.UseVisualStyleBackColor = true;
            this.btnCancelTmpl.Click += new System.EventHandler(this.btnCancelTmpl_Click);
            // 
            // btnSaveTmpl
            // 
            resources.ApplyResources(this.btnSaveTmpl, "btnSaveTmpl");
            this.btnSaveTmpl.Name = "btnSaveTmpl";
            this.btnSaveTmpl.UseVisualStyleBackColor = true;
            this.btnSaveTmpl.Click += new System.EventHandler(this.btnSaveTmpl_Click);
            // 
            // tbTemplateName
            // 
            resources.ApplyResources(this.tbTemplateName, "tbTemplateName");
            this.tbTemplateName.Name = "tbTemplateName";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // tabControl1
            // 
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tbTest);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.cbAdvanced);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbAddZero);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.nudPowerSupply);
            this.panel2.Controls.Add(this.nudAmpFactor);
            this.panel2.Controls.Add(this.nudTestCycles);
            this.panel2.Controls.Add(this.nudSampleRate);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // tbTest
            // 
            resources.ApplyResources(this.tbTest, "tbTest");
            this.tbTest.Name = "tbTest";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // cbAdvanced
            // 
            resources.ApplyResources(this.cbAdvanced, "cbAdvanced");
            this.cbAdvanced.Name = "cbAdvanced";
            this.cbAdvanced.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // cbAddZero
            // 
            resources.ApplyResources(this.cbAddZero, "cbAddZero");
            this.cbAddZero.Name = "cbAddZero";
            this.cbAddZero.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudPowerSupply
            // 
            this.nudPowerSupply.DecimalPlaces = 4;
            resources.ApplyResources(this.nudPowerSupply, "nudPowerSupply");
            this.nudPowerSupply.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPowerSupply.Name = "nudPowerSupply";
            this.nudPowerSupply.Value = new decimal(new int[] {
            135,
            0,
            0,
            65536});
            // 
            // nudAmpFactor
            // 
            this.nudAmpFactor.DecimalPlaces = 4;
            resources.ApplyResources(this.nudAmpFactor, "nudAmpFactor");
            this.nudAmpFactor.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudAmpFactor.Name = "nudAmpFactor";
            this.nudAmpFactor.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudTestCycles
            // 
            resources.ApplyResources(this.nudTestCycles, "nudTestCycles");
            this.nudTestCycles.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTestCycles.Name = "nudTestCycles";
            this.nudTestCycles.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudSampleRate
            // 
            this.nudSampleRate.DecimalPlaces = 3;
            resources.ApplyResources(this.nudSampleRate, "nudSampleRate");
            this.nudSampleRate.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudSampleRate.Name = "nudSampleRate";
            this.nudSampleRate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnRight);
            this.panel3.Controls.Add(this.btnLeft);
            this.panel3.Controls.Add(this.btnAddWaveForm);
            this.panel3.Controls.Add(this.btnRemoveWaveForm);
            this.panel3.Controls.Add(this.btnStart);
            this.panel3.Controls.Add(this.btnWavePoints);
            this.panel3.Controls.Add(this.btnStop);
            this.panel3.Controls.Add(this.progressBar1);
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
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
            // btnAddWaveForm
            // 
            resources.ApplyResources(this.btnAddWaveForm, "btnAddWaveForm");
            this.btnAddWaveForm.Name = "btnAddWaveForm";
            this.btnAddWaveForm.UseVisualStyleBackColor = true;
            this.btnAddWaveForm.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnRemoveWaveForm
            // 
            resources.ApplyResources(this.btnRemoveWaveForm, "btnRemoveWaveForm");
            this.btnRemoveWaveForm.Name = "btnRemoveWaveForm";
            this.btnRemoveWaveForm.UseVisualStyleBackColor = true;
            this.btnRemoveWaveForm.Click += new System.EventHandler(this.btnRemoveWaveForm_Click);
            // 
            // btnStart
            // 
            resources.ApplyResources(this.btnStart, "btnStart");
            this.btnStart.Name = "btnStart";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnWavePoints
            // 
            resources.ApplyResources(this.btnWavePoints, "btnWavePoints");
            this.btnWavePoints.Name = "btnWavePoints";
            this.btnWavePoints.UseVisualStyleBackColor = true;
            this.btnWavePoints.Click += new System.EventHandler(this.btnWavePoints_Click);
            // 
            // btnStop
            // 
            resources.ApplyResources(this.btnStop, "btnStop");
            this.btnStop.Name = "btnStop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // progressBar1
            // 
            resources.ApplyResources(this.progressBar1, "progressBar1");
            this.progressBar1.Name = "progressBar1";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerSuperImposedSine
            // 
            this.timerSuperImposedSine.Tick += new System.EventHandler(this.timerSuperImposedSine_Tick);
            // 
            // CustomWaveFormTest_2
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CustomWaveFormTest_2";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CustomWaveFormTest_FormClosing);
            this.Load += new System.EventHandler(this.CustomWaveFormTest_2_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPowerSupply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmpFactor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSampleRate)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCancelTmpl;
        private System.Windows.Forms.Button btnSaveTmpl;
        private System.Windows.Forms.TextBox tbTemplateName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRemoveWaveForm;
        private System.Windows.Forms.Button btnAddWaveForm;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudAmpFactor;
        private System.Windows.Forms.NumericUpDown nudTestCycles;
        private System.Windows.Forms.NumericUpDown nudSampleRate;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox cbAddZero;
        private System.Windows.Forms.NumericUpDown nudPowerSupply;
        private System.Windows.Forms.Button btnWavePoints;
        private System.Windows.Forms.CheckBox cbAdvanced;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Timer timerSuperImposedSine;
        private System.Windows.Forms.TextBox tbTest;
        private System.Windows.Forms.Label label6;
    }
}