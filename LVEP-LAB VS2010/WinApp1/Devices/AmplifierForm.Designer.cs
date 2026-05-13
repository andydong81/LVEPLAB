namespace LFILAB.Devices
{
    partial class AmplifierForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AmplifierForm));
            this.general1 = new LFILAB.Devices.General();
            this.label1 = new System.Windows.Forms.Label();
            this.tbTmplName = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnViewOutputVoltage = new System.Windows.Forms.Button();
            this.btnOpenMaxOutputVoltage = new System.Windows.Forms.Button();
            this.btnViewMaxOutputCurrent = new System.Windows.Forms.Button();
            this.btnOpenMaxOutputCurrent = new System.Windows.Forms.Button();
            this.tbMaxOutputVoltage = new System.Windows.Forms.TextBox();
            this.btnViewGainFactor = new System.Windows.Forms.Button();
            this.tbMaxOutputCurrent = new System.Windows.Forms.TextBox();
            this.btnOpenGainFactor = new System.Windows.Forms.Button();
            this.tbGainFactor = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.remoteCtrl1 = new LFILAB.Devices.RemoteCtrl();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // general1
            // 
            resources.ApplyResources(this.general1, "general1");
            this.general1.Name = "general1";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // tbTmplName
            // 
            resources.ApplyResources(this.tbTmplName, "tbTmplName");
            this.tbTmplName.Name = "tbTmplName";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnViewOutputVoltage);
            this.tabPage1.Controls.Add(this.btnOpenMaxOutputVoltage);
            this.tabPage1.Controls.Add(this.btnViewMaxOutputCurrent);
            this.tabPage1.Controls.Add(this.btnOpenMaxOutputCurrent);
            this.tabPage1.Controls.Add(this.tbMaxOutputVoltage);
            this.tabPage1.Controls.Add(this.btnViewGainFactor);
            this.tabPage1.Controls.Add(this.tbMaxOutputCurrent);
            this.tabPage1.Controls.Add(this.btnOpenGainFactor);
            this.tabPage1.Controls.Add(this.tbGainFactor);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.general1);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnViewOutputVoltage
            // 
            resources.ApplyResources(this.btnViewOutputVoltage, "btnViewOutputVoltage");
            this.btnViewOutputVoltage.Name = "btnViewOutputVoltage";
            this.btnViewOutputVoltage.UseVisualStyleBackColor = true;
            this.btnViewOutputVoltage.Click += new System.EventHandler(this.btnViewOutputVoltage_Click);
            // 
            // btnOpenMaxOutputVoltage
            // 
            resources.ApplyResources(this.btnOpenMaxOutputVoltage, "btnOpenMaxOutputVoltage");
            this.btnOpenMaxOutputVoltage.Name = "btnOpenMaxOutputVoltage";
            this.btnOpenMaxOutputVoltage.UseVisualStyleBackColor = true;
            this.btnOpenMaxOutputVoltage.Click += new System.EventHandler(this.btnOpenMaxOutputVoltage_Click);
            // 
            // btnViewMaxOutputCurrent
            // 
            resources.ApplyResources(this.btnViewMaxOutputCurrent, "btnViewMaxOutputCurrent");
            this.btnViewMaxOutputCurrent.Name = "btnViewMaxOutputCurrent";
            this.btnViewMaxOutputCurrent.UseVisualStyleBackColor = true;
            this.btnViewMaxOutputCurrent.Click += new System.EventHandler(this.btnViewMaxOutputCurrent_Click);
            // 
            // btnOpenMaxOutputCurrent
            // 
            resources.ApplyResources(this.btnOpenMaxOutputCurrent, "btnOpenMaxOutputCurrent");
            this.btnOpenMaxOutputCurrent.Name = "btnOpenMaxOutputCurrent";
            this.btnOpenMaxOutputCurrent.UseVisualStyleBackColor = true;
            this.btnOpenMaxOutputCurrent.Click += new System.EventHandler(this.btnOpenMaxOutputCurrent_Click);
            // 
            // tbMaxOutputVoltage
            // 
            resources.ApplyResources(this.tbMaxOutputVoltage, "tbMaxOutputVoltage");
            this.tbMaxOutputVoltage.Name = "tbMaxOutputVoltage";
            // 
            // btnViewGainFactor
            // 
            resources.ApplyResources(this.btnViewGainFactor, "btnViewGainFactor");
            this.btnViewGainFactor.Name = "btnViewGainFactor";
            this.btnViewGainFactor.UseVisualStyleBackColor = true;
            this.btnViewGainFactor.Click += new System.EventHandler(this.btnViewGainFactor_Click);
            // 
            // tbMaxOutputCurrent
            // 
            resources.ApplyResources(this.tbMaxOutputCurrent, "tbMaxOutputCurrent");
            this.tbMaxOutputCurrent.Name = "tbMaxOutputCurrent";
            // 
            // btnOpenGainFactor
            // 
            resources.ApplyResources(this.btnOpenGainFactor, "btnOpenGainFactor");
            this.btnOpenGainFactor.Name = "btnOpenGainFactor";
            this.btnOpenGainFactor.UseVisualStyleBackColor = true;
            this.btnOpenGainFactor.Click += new System.EventHandler(this.btnOpenGainFactor_Click);
            // 
            // tbGainFactor
            // 
            resources.ApplyResources(this.tbGainFactor, "tbGainFactor");
            this.tbGainFactor.Name = "tbGainFactor";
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.remoteCtrl1);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // remoteCtrl1
            // 
            resources.ApplyResources(this.remoteCtrl1, "remoteCtrl1");
            this.remoteCtrl1.Name = "remoteCtrl1";
            // 
            // AmplifierForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbTmplName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "AmplifierForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Amplifier_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private General general1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTmplName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private RemoteCtrl remoteCtrl1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbGainFactor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnViewOutputVoltage;
        private System.Windows.Forms.Button btnOpenMaxOutputVoltage;
        private System.Windows.Forms.Button btnViewMaxOutputCurrent;
        private System.Windows.Forms.Button btnOpenMaxOutputCurrent;
        private System.Windows.Forms.TextBox tbMaxOutputVoltage;
        private System.Windows.Forms.Button btnViewGainFactor;
        private System.Windows.Forms.TextBox tbMaxOutputCurrent;
        private System.Windows.Forms.Button btnOpenGainFactor;
    }
}