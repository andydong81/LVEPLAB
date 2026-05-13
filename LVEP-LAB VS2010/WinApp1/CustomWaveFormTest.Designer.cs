namespace LFILAB
{
    partial class CustomWaveFormTest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomWaveFormTest));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancelTmpl = new System.Windows.Forms.Button();
            this.btnSaveTmpl = new System.Windows.Forms.Button();
            this.tbTemplateName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.panel2 = new System.Windows.Forms.Panel();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPowerOn = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnRemoveWaveForm = new System.Windows.Forms.Button();
            this.btnAddWaveForm = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tabControl1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 2);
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
            this.panel2.Controls.Add(this.progressBar1);
            this.panel2.Controls.Add(this.btnStop);
            this.panel2.Controls.Add(this.btnPowerOn);
            this.panel2.Controls.Add(this.btnStart);
            this.panel2.Controls.Add(this.btnRemoveWaveForm);
            this.panel2.Controls.Add(this.btnAddWaveForm);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // progressBar1
            // 
            resources.ApplyResources(this.progressBar1, "progressBar1");
            this.progressBar1.Name = "progressBar1";
            // 
            // btnStop
            // 
            resources.ApplyResources(this.btnStop, "btnStop");
            this.btnStop.Name = "btnStop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnPowerOn
            // 
            resources.ApplyResources(this.btnPowerOn, "btnPowerOn");
            this.btnPowerOn.Name = "btnPowerOn";
            this.btnPowerOn.UseVisualStyleBackColor = true;
            this.btnPowerOn.Click += new System.EventHandler(this.btnPowerOn_Click);
            // 
            // btnStart
            // 
            resources.ApplyResources(this.btnStart, "btnStart");
            this.btnStart.Name = "btnStart";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnRemoveWaveForm
            // 
            resources.ApplyResources(this.btnRemoveWaveForm, "btnRemoveWaveForm");
            this.btnRemoveWaveForm.Name = "btnRemoveWaveForm";
            this.btnRemoveWaveForm.UseVisualStyleBackColor = true;
            this.btnRemoveWaveForm.Click += new System.EventHandler(this.btnRemoveWaveForm_Click);
            // 
            // btnAddWaveForm
            // 
            resources.ApplyResources(this.btnAddWaveForm, "btnAddWaveForm");
            this.btnAddWaveForm.Name = "btnAddWaveForm";
            this.btnAddWaveForm.UseVisualStyleBackColor = true;
            this.btnAddWaveForm.Click += new System.EventHandler(this.button1_Click);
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
            // CustomWaveFormTest
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CustomWaveFormTest";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CustomWaveFormTest_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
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
        private System.Windows.Forms.Button btnPowerOn;
        private System.Windows.Forms.Timer timer1;
    }
}