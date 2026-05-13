namespace LFILAB
{
    partial class EMSChart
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblFreqVal = new System.Windows.Forms.Label();
            this.tChart1 = new Steema.TeeChart.TChart();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startMarkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.endMarkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportChartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportAsJPEGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportAlBMPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportAsMetaFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeMarkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setRangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cursorTool1 = new Steema.TeeChart.Tools.CursorTool();
            this.panel1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblFreqVal);
            this.panel1.Controls.Add(this.tChart1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(379, 252);
            this.panel1.TabIndex = 0;
            // 
            // lblFreqVal
            // 
            this.lblFreqVal.AutoSize = true;
            this.lblFreqVal.Location = new System.Drawing.Point(149, 95);
            this.lblFreqVal.Name = "lblFreqVal";
            this.lblFreqVal.Size = new System.Drawing.Size(41, 12);
            this.lblFreqVal.TabIndex = 2;
            this.lblFreqVal.Text = "label1";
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
            this.tChart1.ContextMenuStrip = this.contextMenuStrip1;
            this.tChart1.Cursor = System.Windows.Forms.Cursors.Default;
            this.tChart1.Dock = System.Windows.Forms.DockStyle.Fill;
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
            // 
            // 
            // 
            this.tChart1.Printer.Resolution = 31;
            this.tChart1.Size = new System.Drawing.Size(379, 252);
            this.tChart1.TabIndex = 1;
            this.tChart1.Tools.Add(this.cursorTool1);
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
            this.tChart1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tChart1_MouseClick);
            this.tChart1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.tChart1_MouseUp);
            this.tChart1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tChart1_MouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xLogToolStripMenuItem,
            this.yLogToolStripMenuItem,
            this.startMarkToolStripMenuItem,
            this.endMarkToolStripMenuItem,
            this.exportChartToolStripMenuItem,
            this.removeMarkToolStripMenuItem,
            this.setRangeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(159, 180);
            // 
            // xLogToolStripMenuItem
            // 
            this.xLogToolStripMenuItem.Checked = true;
            this.xLogToolStripMenuItem.CheckOnClick = true;
            this.xLogToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.xLogToolStripMenuItem.Name = "xLogToolStripMenuItem";
            this.xLogToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.xLogToolStripMenuItem.Text = "X Log";
            this.xLogToolStripMenuItem.Click += new System.EventHandler(this.xLogToolStripMenuItem_Click);
            // 
            // yLogToolStripMenuItem
            // 
            this.yLogToolStripMenuItem.CheckOnClick = true;
            this.yLogToolStripMenuItem.Name = "yLogToolStripMenuItem";
            this.yLogToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.yLogToolStripMenuItem.Text = "Y Log";
            this.yLogToolStripMenuItem.Click += new System.EventHandler(this.yLogToolStripMenuItem_Click);
            // 
            // startMarkToolStripMenuItem
            // 
            this.startMarkToolStripMenuItem.Name = "startMarkToolStripMenuItem";
            this.startMarkToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.startMarkToolStripMenuItem.Text = "Start Mark";
            this.startMarkToolStripMenuItem.Click += new System.EventHandler(this.startMarkToolStripMenuItem_Click);
            // 
            // endMarkToolStripMenuItem
            // 
            this.endMarkToolStripMenuItem.Name = "endMarkToolStripMenuItem";
            this.endMarkToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.endMarkToolStripMenuItem.Text = "End Mark";
            this.endMarkToolStripMenuItem.Click += new System.EventHandler(this.endMarkToolStripMenuItem_Click);
            // 
            // exportChartToolStripMenuItem
            // 
            this.exportChartToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportAsJPEGToolStripMenuItem,
            this.exportAlBMPToolStripMenuItem,
            this.exportAsMetaFileToolStripMenuItem});
            this.exportChartToolStripMenuItem.Name = "exportChartToolStripMenuItem";
            this.exportChartToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.exportChartToolStripMenuItem.Text = "Export Chart";
            // 
            // exportAsJPEGToolStripMenuItem
            // 
            this.exportAsJPEGToolStripMenuItem.Name = "exportAsJPEGToolStripMenuItem";
            this.exportAsJPEGToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.exportAsJPEGToolStripMenuItem.Text = "Export as JPEG";
            this.exportAsJPEGToolStripMenuItem.Click += new System.EventHandler(this.exportAsJPEGToolStripMenuItem_Click);
            // 
            // exportAlBMPToolStripMenuItem
            // 
            this.exportAlBMPToolStripMenuItem.Name = "exportAlBMPToolStripMenuItem";
            this.exportAlBMPToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.exportAlBMPToolStripMenuItem.Text = "Export as BMP";
            this.exportAlBMPToolStripMenuItem.Click += new System.EventHandler(this.exportAlBMPToolStripMenuItem_Click);
            // 
            // exportAsMetaFileToolStripMenuItem
            // 
            this.exportAsMetaFileToolStripMenuItem.Name = "exportAsMetaFileToolStripMenuItem";
            this.exportAsMetaFileToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.exportAsMetaFileToolStripMenuItem.Text = "Export as METAFILE";
            this.exportAsMetaFileToolStripMenuItem.Click += new System.EventHandler(this.exportAsMetaFileToolStripMenuItem_Click);
            // 
            // removeMarkToolStripMenuItem
            // 
            this.removeMarkToolStripMenuItem.Name = "removeMarkToolStripMenuItem";
            this.removeMarkToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.removeMarkToolStripMenuItem.Text = "Remove Mark";
            this.removeMarkToolStripMenuItem.Click += new System.EventHandler(this.removeMarkToolStripMenuItem_Click);
            // 
            // setRangeToolStripMenuItem
            // 
            this.setRangeToolStripMenuItem.Name = "setRangeToolStripMenuItem";
            this.setRangeToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.setRangeToolStripMenuItem.Text = "Set Range";
            this.setRangeToolStripMenuItem.Click += new System.EventHandler(this.setRangeToolStripMenuItem_Click);
            // 
            // cursorTool1
            // 
            this.cursorTool1.Active = false;
            this.cursorTool1.FollowMouse = true;
            // 
            // 
            // 
            this.cursorTool1.Pen.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cursorTool1.Style = Steema.TeeChart.Tools.CursorToolStyles.Vertical;
            // 
            // EMSChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "EMSChart";
            this.Size = new System.Drawing.Size(379, 252);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xLogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yLogToolStripMenuItem;
        private System.Windows.Forms.Label lblFreqVal;
        public Steema.TeeChart.TChart tChart1;
        private Steema.TeeChart.Tools.CursorTool cursorTool1;
        private System.Windows.Forms.ToolStripMenuItem startMarkToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem endMarkToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportChartToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportAsJPEGToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportAlBMPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportAsMetaFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeMarkToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setRangeToolStripMenuItem;
    }
}
