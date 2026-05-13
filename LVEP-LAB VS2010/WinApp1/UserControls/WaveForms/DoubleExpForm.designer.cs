namespace LFILAB
{
    partial class DoubleExpForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.nudTr = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudTd = new System.Windows.Forms.NumericUpDown();
            this.btnUpdate_1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.nudAlphaStart = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.nudAlphaStep = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudXStart = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.nudXStep = new System.Windows.Forms.NumericUpDown();
            this.tChart1 = new Steema.TeeChart.TChart();
            this.label1 = new System.Windows.Forms.Label();
            this.tbAlpha = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbX = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlphaStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlphaStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudXStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudXStep)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 694);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tr(s):";
            // 
            // nudTr
            // 
            this.nudTr.DecimalPlaces = 8;
            this.nudTr.Location = new System.Drawing.Point(102, 692);
            this.nudTr.Name = "nudTr";
            this.nudTr.Size = new System.Drawing.Size(120, 25);
            this.nudTr.TabIndex = 4;
            this.nudTr.Value = new decimal(new int[] {
            5,
            0,
            0,
            393216});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 734);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "Td(s):";
            // 
            // nudTd
            // 
            this.nudTd.DecimalPlaces = 6;
            this.nudTd.Location = new System.Drawing.Point(102, 732);
            this.nudTd.Name = "nudTd";
            this.nudTd.Size = new System.Drawing.Size(120, 25);
            this.nudTd.TabIndex = 4;
            this.nudTd.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // btnUpdate_1
            // 
            this.btnUpdate_1.Location = new System.Drawing.Point(16, 787);
            this.btnUpdate_1.Name = "btnUpdate_1";
            this.btnUpdate_1.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate_1.TabIndex = 5;
            this.btnUpdate_1.Text = "Update";
            this.btnUpdate_1.UseVisualStyleBackColor = true;
            this.btnUpdate_1.Click += new System.EventHandler(this.btnUpdate_1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(319, 696);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 15);
            this.label5.TabIndex = 3;
            this.label5.Text = "Alpha Start:";
            // 
            // nudAlphaStart
            // 
            this.nudAlphaStart.DecimalPlaces = 6;
            this.nudAlphaStart.Location = new System.Drawing.Point(465, 692);
            this.nudAlphaStart.Maximum = new decimal(new int[] {
            50000000,
            0,
            0,
            0});
            this.nudAlphaStart.Name = "nudAlphaStart";
            this.nudAlphaStart.Size = new System.Drawing.Size(120, 25);
            this.nudAlphaStart.TabIndex = 4;
            this.nudAlphaStart.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(319, 728);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 15);
            this.label6.TabIndex = 3;
            this.label6.Text = "Alpha Step:";
            // 
            // nudAlphaStep
            // 
            this.nudAlphaStep.DecimalPlaces = 6;
            this.nudAlphaStep.Location = new System.Drawing.Point(465, 726);
            this.nudAlphaStep.Name = "nudAlphaStep";
            this.nudAlphaStep.Size = new System.Drawing.Size(120, 25);
            this.nudAlphaStep.TabIndex = 4;
            this.nudAlphaStep.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(319, 771);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 15);
            this.label7.TabIndex = 3;
            this.label7.Text = "X Start:";
            // 
            // nudXStart
            // 
            this.nudXStart.DecimalPlaces = 6;
            this.nudXStart.Location = new System.Drawing.Point(465, 769);
            this.nudXStart.Name = "nudXStart";
            this.nudXStart.Size = new System.Drawing.Size(120, 25);
            this.nudXStart.TabIndex = 4;
            this.nudXStart.Value = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(319, 800);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 15);
            this.label8.TabIndex = 3;
            this.label8.Text = "X Step:";
            // 
            // nudXStep
            // 
            this.nudXStep.DecimalPlaces = 6;
            this.nudXStep.Location = new System.Drawing.Point(465, 796);
            this.nudXStep.Name = "nudXStep";
            this.nudXStep.Size = new System.Drawing.Size(120, 25);
            this.nudXStep.TabIndex = 4;
            this.nudXStep.Value = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            // 
            // tChart1
            // 
            // 
            // 
            // 
            this.tChart1.Aspect.ElevationFloat = 345;
            this.tChart1.Aspect.RotationFloat = 345;
            this.tChart1.Aspect.View3D = false;
            // 
            // 
            // 
            // 
            // 
            // 
            this.tChart1.Axes.Bottom.Automatic = true;
            // 
            // 
            // 
            this.tChart1.Axes.Bottom.Grid.ZPosition = 0;
            // 
            // 
            // 
            this.tChart1.Axes.Bottom.Ticks.Length = 0;
            // 
            // 
            // 
            this.tChart1.Axes.Bottom.TicksInner.Length = 2;
            // 
            // 
            // 
            this.tChart1.Axes.Depth.Automatic = true;
            // 
            // 
            // 
            this.tChart1.Axes.Depth.Grid.ZPosition = 0;
            // 
            // 
            // 
            this.tChart1.Axes.DepthTop.Automatic = true;
            // 
            // 
            // 
            this.tChart1.Axes.DepthTop.Grid.ZPosition = 0;
            // 
            // 
            // 
            this.tChart1.Axes.Left.Automatic = true;
            // 
            // 
            // 
            this.tChart1.Axes.Left.Grid.ZPosition = 0;
            this.tChart1.Axes.Left.MaximumOffset = 10;
            this.tChart1.Axes.Left.MinimumOffset = 10;
            // 
            // 
            // 
            this.tChart1.Axes.Left.Ticks.Length = 0;
            // 
            // 
            // 
            this.tChart1.Axes.Left.TicksInner.Length = 4;
            this.tChart1.Axes.Left.TicksInner.Width = 2;
            // 
            // 
            // 
            this.tChart1.Axes.Right.Automatic = true;
            // 
            // 
            // 
            this.tChart1.Axes.Right.Grid.ZPosition = 0;
            // 
            // 
            // 
            this.tChart1.Axes.Top.Automatic = true;
            // 
            // 
            // 
            this.tChart1.Axes.Top.Grid.ZPosition = 0;
            this.tChart1.BackColor = System.Drawing.Color.Transparent;
            this.tChart1.Cursor = System.Windows.Forms.Cursors.Default;
            // 
            // 
            // 
            this.tChart1.Header.Lines = new string[] {
        "TeeChart"};
            this.tChart1.Header.Visible = false;
            // 
            // 
            // 
            this.tChart1.Legend.Alignment = Steema.TeeChart.LegendAlignments.Top;
            // 
            // 
            // 
            // 
            // 
            // 
            this.tChart1.Legend.Font.Brush.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.tChart1.Legend.Font.Name = "Consolas";
            this.tChart1.Legend.LegendStyle = Steema.TeeChart.LegendStyles.Series;
            // 
            // 
            // 
            this.tChart1.Legend.Shadow.Visible = true;
            // 
            // 
            // 
            this.tChart1.Legend.Symbol.DefaultPen = false;
            this.tChart1.Legend.Symbol.Width = 40;
            this.tChart1.Legend.Symbol.WidthUnits = Steema.TeeChart.LegendSymbolSize.Pixels;
            this.tChart1.Legend.TextStyle = Steema.TeeChart.LegendTextStyles.RightValue;
            // 
            // 
            // 
            // 
            // 
            // 
            this.tChart1.Legend.Title.Font.Bold = true;
            // 
            // 
            // 
            this.tChart1.Legend.Title.Pen.Visible = false;
            this.tChart1.Location = new System.Drawing.Point(0, 0);
            this.tChart1.Margin = new System.Windows.Forms.Padding(4);
            this.tChart1.Name = "tChart1";
            // 
            // 
            // 
            // 
            // 
            // 
            this.tChart1.Panel.Bevel.Outer = Steema.TeeChart.Drawing.BevelStyles.None;
            // 
            // 
            // 
            this.tChart1.Panel.Brush.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tChart1.Panel.MarginBottom = 1;
            this.tChart1.Panel.MarginLeft = 6;
            this.tChart1.Panel.MarginRight = 15;
            this.tChart1.Panel.MarginTop = 10;
            this.tChart1.Panel.MarginUnits = Steema.TeeChart.PanelMarginUnits.Pixels;
            // 
            // 
            // 
            this.tChart1.Panning.Allow = Steema.TeeChart.ScrollModes.Vertical;
            this.tChart1.Panning.MouseButton = System.Windows.Forms.MouseButtons.Left;
            this.tChart1.Size = new System.Drawing.Size(1491, 685);
            this.tChart1.TabIndex = 2;
            // 
            // 
            // 
            // 
            // 
            // 
            this.tChart1.Walls.Back.AutoHide = false;
            // 
            // 
            // 
            this.tChart1.Walls.Bottom.AutoHide = false;
            // 
            // 
            // 
            this.tChart1.Walls.Left.AutoHide = false;
            // 
            // 
            // 
            this.tChart1.Walls.Right.AutoHide = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(689, 694);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Alpha:";
            // 
            // tbAlpha
            // 
            this.tbAlpha.Location = new System.Drawing.Point(783, 691);
            this.tbAlpha.Name = "tbAlpha";
            this.tbAlpha.Size = new System.Drawing.Size(100, 25);
            this.tbAlpha.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(689, 721);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "X";
            // 
            // tbX
            // 
            this.tbX.Location = new System.Drawing.Point(783, 718);
            this.tbX.Name = "tbX";
            this.tbX.Size = new System.Drawing.Size(100, 25);
            this.tbX.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1496, 833);
            this.Controls.Add(this.tbX);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbAlpha);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUpdate_1);
            this.Controls.Add(this.nudTd);
            this.Controls.Add(this.nudXStep);
            this.Controls.Add(this.nudXStart);
            this.Controls.Add(this.nudAlphaStep);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nudTr);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudAlphaStart);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tChart1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudTr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlphaStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlphaStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudXStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudXStep)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTr;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudTd;
        private System.Windows.Forms.Button btnUpdate_1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudAlphaStart;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudAlphaStep;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudXStart;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudXStep;
        public Steema.TeeChart.TChart tChart1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbAlpha;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbX;
    }
}

