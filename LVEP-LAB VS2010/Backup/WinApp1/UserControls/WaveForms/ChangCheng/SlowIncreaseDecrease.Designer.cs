namespace LFILAB.WaveForms
{
    partial class CCSlowIncreaseDecrease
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CCSlowIncreaseDecrease));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxPowerSystem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudBottomVoltage = new System.Windows.Forms.NumericUpDown();
            this.nudStartEndVoltage = new System.Windows.Forms.NumericUpDown();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.nudTestCycles = new System.Windows.Forms.NumericUpDown();
            this.waveChart1 = new LFILAB.WaveForms.WaveChart();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTimePer05V = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBottomVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartEndVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimePer05V)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.waveChart1, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbxPowerSystem);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nudTimePer05V);
            this.panel1.Controls.Add(this.nudBottomVoltage);
            this.panel1.Controls.Add(this.nudStartEndVoltage);
            this.panel1.Controls.Add(this.nudInterval);
            this.panel1.Controls.Add(this.nudTestCycles);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cbxPowerSystem
            // 
            this.cbxPowerSystem.FormattingEnabled = true;
            this.cbxPowerSystem.Items.AddRange(new object[] {
            resources.GetString("cbxPowerSystem.Items"),
            resources.GetString("cbxPowerSystem.Items1")});
            resources.ApplyResources(this.cbxPowerSystem, "cbxPowerSystem");
            this.cbxPowerSystem.Name = "cbxPowerSystem";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // nudBottomVoltage
            // 
            this.nudBottomVoltage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudBottomVoltage.DecimalPlaces = 1;
            resources.ApplyResources(this.nudBottomVoltage, "nudBottomVoltage");
            this.nudBottomVoltage.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudBottomVoltage.Name = "nudBottomVoltage";
            this.nudBottomVoltage.ValueChanged += new System.EventHandler(this.nudBottomVoltage_ValueChanged);
            // 
            // nudStartEndVoltage
            // 
            this.nudStartEndVoltage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStartEndVoltage.DecimalPlaces = 1;
            resources.ApplyResources(this.nudStartEndVoltage, "nudStartEndVoltage");
            this.nudStartEndVoltage.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudStartEndVoltage.Name = "nudStartEndVoltage";
            this.nudStartEndVoltage.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.nudStartEndVoltage.ValueChanged += new System.EventHandler(this.nudStartEndVoltage_ValueChanged);
            // 
            // nudInterval
            // 
            this.nudInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudInterval.DecimalPlaces = 1;
            resources.ApplyResources(this.nudInterval, "nudInterval");
            this.nudInterval.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudInterval.Name = "nudInterval";
            this.nudInterval.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudTestCycles
            // 
            this.nudTestCycles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.nudTestCycles, "nudTestCycles");
            this.nudTestCycles.Maximum = new decimal(new int[] {
            1000,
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
            // waveChart1
            // 
            resources.ApplyResources(this.waveChart1, "waveChart1");
            this.waveChart1.Name = "waveChart1";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // nudTimePer05V
            // 
            this.nudTimePer05V.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudTimePer05V.DecimalPlaces = 1;
            resources.ApplyResources(this.nudTimePer05V, "nudTimePer05V");
            this.nudTimePer05V.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudTimePer05V.Name = "nudTimePer05V";
            this.nudTimePer05V.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudTimePer05V.ValueChanged += new System.EventHandler(this.nudBottomVoltage_ValueChanged);
            // 
            // CCSlowIncreaseDecrease
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CCSlowIncreaseDecrease";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBottomVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartEndVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestCycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimePer05V)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private WaveChart waveChart1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTestCycles;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudInterval;
        private System.Windows.Forms.ComboBox cbxPowerSystem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudBottomVoltage;
        private System.Windows.Forms.NumericUpDown nudStartEndVoltage;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTimePer05V;
    }
}