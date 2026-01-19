namespace LabSOM2D.Controls
{
  partial class UCtrPanelComponentesWPF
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
            this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.yellowToRedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grayToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minGrayToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minGrayToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
            this.maxGrayToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maxGrayToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
            this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openInANewWindowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.denormalizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sameChromaticBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setChromaticBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBoxSetChromaticBar = new System.Windows.Forms.ToolStripTextBox();
            this.weightsRangeAndAverageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataRangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.multiplyBy100ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showChormaticBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.strokeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drawLabelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newLabelsForLabelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.invertColorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.contextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel
            // 
            this.flowLayoutPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel.AutoScroll = true;
            this.flowLayoutPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.flowLayoutPanel.ForeColor = System.Drawing.Color.LightGray;
            this.flowLayoutPanel.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanel.Name = "flowLayoutPanel";
            this.flowLayoutPanel.Size = new System.Drawing.Size(441, 436);
            this.flowLayoutPanel.TabIndex = 0;
            this.flowLayoutPanel.Scroll += new System.Windows.Forms.ScrollEventHandler(this.flowLayoutPanel_Scroll);
            this.flowLayoutPanel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.flowLayoutPanel_MouseClick);
            this.flowLayoutPanel.MouseEnter += new System.EventHandler(this.flowLayoutPanel_MouseEnter);
            this.flowLayoutPanel.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.flowLayoutPanel_MouseWheel);
            this.flowLayoutPanel.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.flowLayoutPanel_PreviewKeyDown);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yellowToRedToolStripMenuItem,
            this.grayToolStripMenuItem,
            this.updateToolStripMenuItem,
            this.saveAllToolStripMenuItem,
            this.openInANewWindowToolStripMenuItem,
            this.denormalizeToolStripMenuItem,
            this.sameChromaticBarToolStripMenuItem,
            this.setChromaticBarToolStripMenuItem,
            this.showChormaticBarToolStripMenuItem,
            this.strokeToolStripMenuItem,
            this.drawLabelsToolStripMenuItem,
            this.newLabelsForLabelsToolStripMenuItem,
            this.invertColorsToolStripMenuItem});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.Size = new System.Drawing.Size(242, 290);
            // 
            // yellowToRedToolStripMenuItem
            // 
            this.yellowToRedToolStripMenuItem.CheckOnClick = true;
            this.yellowToRedToolStripMenuItem.Name = "yellowToRedToolStripMenuItem";
            this.yellowToRedToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.yellowToRedToolStripMenuItem.Text = "Yellow to Red";
            this.yellowToRedToolStripMenuItem.Click += new System.EventHandler(this.yellowToRedToolStripMenuItem_Click);
            // 
            // grayToolStripMenuItem
            // 
            this.grayToolStripMenuItem.CheckOnClick = true;
            this.grayToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.minGrayToolStripMenuItem,
            this.maxGrayToolStripMenuItem});
            this.grayToolStripMenuItem.Name = "grayToolStripMenuItem";
            this.grayToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.grayToolStripMenuItem.Text = "Gray map";
            this.grayToolStripMenuItem.Click += new System.EventHandler(this.grayToolStripMenuItem_Click);
            // 
            // minGrayToolStripMenuItem
            // 
            this.minGrayToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.minGrayToolStripTextBox});
            this.minGrayToolStripMenuItem.Name = "minGrayToolStripMenuItem";
            this.minGrayToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.minGrayToolStripMenuItem.Text = "Min Gray";
            // 
            // minGrayToolStripTextBox
            // 
            this.minGrayToolStripTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.minGrayToolStripTextBox.Name = "minGrayToolStripTextBox";
            this.minGrayToolStripTextBox.Size = new System.Drawing.Size(100, 23);
            this.minGrayToolStripTextBox.Text = "64";
            this.minGrayToolStripTextBox.ToolTipText = ">= 0";
            this.minGrayToolStripTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.minGrayToolStripTextBox_Validating);
            this.minGrayToolStripTextBox.Validated += new System.EventHandler(this.minGrayToolStripTextBox_Validated);
            // 
            // maxGrayToolStripMenuItem
            // 
            this.maxGrayToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maxGrayToolStripTextBox});
            this.maxGrayToolStripMenuItem.Name = "maxGrayToolStripMenuItem";
            this.maxGrayToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.maxGrayToolStripMenuItem.Text = "Max Gray";
            // 
            // maxGrayToolStripTextBox
            // 
            this.maxGrayToolStripTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.maxGrayToolStripTextBox.Name = "maxGrayToolStripTextBox";
            this.maxGrayToolStripTextBox.Size = new System.Drawing.Size(100, 23);
            this.maxGrayToolStripTextBox.Text = "192";
            this.maxGrayToolStripTextBox.ToolTipText = "<=254";
            this.maxGrayToolStripTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.maxGrayToolStripTextBox_Validating);
            this.maxGrayToolStripTextBox.Validated += new System.EventHandler(this.maxGrayToolStripTextBox_Validated);
            // 
            // updateToolStripMenuItem
            // 
            this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            this.updateToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.updateToolStripMenuItem.Text = "Update";
            this.updateToolStripMenuItem.Click += new System.EventHandler(this.updateToolStripMenuItem_Click);
            // 
            // saveAllToolStripMenuItem
            // 
            this.saveAllToolStripMenuItem.Name = "saveAllToolStripMenuItem";
            this.saveAllToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.saveAllToolStripMenuItem.Text = "Save All";
            this.saveAllToolStripMenuItem.Click += new System.EventHandler(this.saveAllToolStripMenuItem_Click);
            // 
            // openInANewWindowToolStripMenuItem
            // 
            this.openInANewWindowToolStripMenuItem.Name = "openInANewWindowToolStripMenuItem";
            this.openInANewWindowToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.openInANewWindowToolStripMenuItem.Text = "Open in a new window";
            this.openInANewWindowToolStripMenuItem.Click += new System.EventHandler(this.openInANewWindowToolStripMenuItem_Click);
            // 
            // denormalizeToolStripMenuItem
            // 
            this.denormalizeToolStripMenuItem.CheckOnClick = true;
            this.denormalizeToolStripMenuItem.Name = "denormalizeToolStripMenuItem";
            this.denormalizeToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.denormalizeToolStripMenuItem.Text = "Denormalize";
            this.denormalizeToolStripMenuItem.Click += new System.EventHandler(this.denormalizeToolStripMenuItem_Click);
            // 
            // sameChromaticBarToolStripMenuItem
            // 
            this.sameChromaticBarToolStripMenuItem.CheckOnClick = true;
            this.sameChromaticBarToolStripMenuItem.Name = "sameChromaticBarToolStripMenuItem";
            this.sameChromaticBarToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.sameChromaticBarToolStripMenuItem.Text = "Automatic Same Chromatic bar";
            this.sameChromaticBarToolStripMenuItem.Click += new System.EventHandler(this.SameChromaticBarToolStripMenuItem_Click);
            // 
            // setChromaticBarToolStripMenuItem
            // 
            this.setChromaticBarToolStripMenuItem.CheckOnClick = true;
            this.setChromaticBarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxSetChromaticBar,
            this.weightsRangeAndAverageToolStripMenuItem,
            this.dataRangeToolStripMenuItem,
            this.multiplyBy100ToolStripMenuItem});
            this.setChromaticBarToolStripMenuItem.Name = "setChromaticBarToolStripMenuItem";
            this.setChromaticBarToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.setChromaticBarToolStripMenuItem.Text = "Set chromatic bar";
            this.setChromaticBarToolStripMenuItem.Click += new System.EventHandler(this.SetChromaticBarToolStripMenuItem_Click);
            // 
            // toolStripTextBoxSetChromaticBar
            // 
            this.toolStripTextBoxSetChromaticBar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBoxSetChromaticBar.Name = "toolStripTextBoxSetChromaticBar";
            this.toolStripTextBoxSetChromaticBar.Size = new System.Drawing.Size(100, 23);
            // 
            // weightsRangeAndAverageToolStripMenuItem
            // 
            this.weightsRangeAndAverageToolStripMenuItem.CheckOnClick = true;
            this.weightsRangeAndAverageToolStripMenuItem.Name = "weightsRangeAndAverageToolStripMenuItem";
            this.weightsRangeAndAverageToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
            this.weightsRangeAndAverageToolStripMenuItem.Text = "Weights Range and Average";
            this.weightsRangeAndAverageToolStripMenuItem.Click += new System.EventHandler(this.weightsRangeAndAverageToolStripMenuItem_Click);
            // 
            // dataRangeToolStripMenuItem
            // 
            this.dataRangeToolStripMenuItem.CheckOnClick = true;
            this.dataRangeToolStripMenuItem.Name = "dataRangeToolStripMenuItem";
            this.dataRangeToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
            this.dataRangeToolStripMenuItem.Text = "Data Range";
            this.dataRangeToolStripMenuItem.Click += new System.EventHandler(this.dataRangeToolStripMenuItem_Click);
            // 
            // multiplyBy100ToolStripMenuItem
            // 
            this.multiplyBy100ToolStripMenuItem.CheckOnClick = true;
            this.multiplyBy100ToolStripMenuItem.Name = "multiplyBy100ToolStripMenuItem";
            this.multiplyBy100ToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
            this.multiplyBy100ToolStripMenuItem.Text = "Multiply by 100";
            this.multiplyBy100ToolStripMenuItem.ToolTipText = "Only affect chromatic labels";
            this.multiplyBy100ToolStripMenuItem.Click += new System.EventHandler(this.multiplyBy100ToolStripMenuItem_Click);
            // 
            // showChormaticBarToolStripMenuItem
            // 
            this.showChormaticBarToolStripMenuItem.Checked = true;
            this.showChormaticBarToolStripMenuItem.CheckOnClick = true;
            this.showChormaticBarToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showChormaticBarToolStripMenuItem.Name = "showChormaticBarToolStripMenuItem";
            this.showChormaticBarToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.showChormaticBarToolStripMenuItem.Text = "Show Chormatic Bar";
            this.showChormaticBarToolStripMenuItem.Click += new System.EventHandler(this.ShowChormaticBarToolStripMenuItem_Click);
            // 
            // strokeToolStripMenuItem
            // 
            this.strokeToolStripMenuItem.CheckOnClick = true;
            this.strokeToolStripMenuItem.Name = "strokeToolStripMenuItem";
            this.strokeToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.strokeToolStripMenuItem.Text = "Stroke";
            this.strokeToolStripMenuItem.Click += new System.EventHandler(this.strokeToolStripMenuItem_Click);
            // 
            // drawLabelsToolStripMenuItem
            // 
            this.drawLabelsToolStripMenuItem.CheckOnClick = true;
            this.drawLabelsToolStripMenuItem.Name = "drawLabelsToolStripMenuItem";
            this.drawLabelsToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.drawLabelsToolStripMenuItem.Text = "Draw labels";
            this.drawLabelsToolStripMenuItem.Click += new System.EventHandler(this.drawLabelsToolStripMenuItem_Click);
            // 
            // newLabelsForLabelsToolStripMenuItem
            // 
            this.newLabelsForLabelsToolStripMenuItem.Name = "newLabelsForLabelsToolStripMenuItem";
            this.newLabelsForLabelsToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.newLabelsForLabelsToolStripMenuItem.Text = "New line in labels";
            this.newLabelsForLabelsToolStripMenuItem.Click += new System.EventHandler(this.newLabelsForLabelsToolStripMenuItem_Click);
            // 
            // invertColorsToolStripMenuItem
            // 
            this.invertColorsToolStripMenuItem.Name = "invertColorsToolStripMenuItem";
            this.invertColorsToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.invertColorsToolStripMenuItem.Text = "Invert colors";
            this.invertColorsToolStripMenuItem.Click += new System.EventHandler(this.invertColorsToolStripMenuItem_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "png";
            this.saveFileDialog1.FileName = "ComponentName";
            // 
            // UCtrPanelComponentesWPF
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.ContextMenuStrip = this.contextMenuStrip;
            this.Controls.Add(this.flowLayoutPanel);
            this.ForeColor = System.Drawing.Color.LightGray;
            this.Name = "UCtrPanelComponentesWPF";
            this.Size = new System.Drawing.Size(447, 442);
            this.contextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveAllToolStripMenuItem;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.ToolStripMenuItem grayToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem minGrayToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox minGrayToolStripTextBox;
    private System.Windows.Forms.ToolStripMenuItem maxGrayToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox maxGrayToolStripTextBox;
    private System.Windows.Forms.ToolStripMenuItem yellowToRedToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem openInANewWindowToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem denormalizeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem sameChromaticBarToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem setChromaticBarToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxSetChromaticBar;
    private System.Windows.Forms.ToolStripMenuItem showChormaticBarToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem weightsRangeAndAverageToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem dataRangeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem multiplyBy100ToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem strokeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem drawLabelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem newLabelsForLabelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem invertColorsToolStripMenuItem;
  }
}
