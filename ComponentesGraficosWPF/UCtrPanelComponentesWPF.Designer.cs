namespace ComponentesGraficosWPF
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
         this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.saveAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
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
         this.flowLayoutPanel.Location = new System.Drawing.Point(4, 4);
         this.flowLayoutPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
         this.flowLayoutPanel.Name = "flowLayoutPanel";
         this.flowLayoutPanel.Size = new System.Drawing.Size(588, 537);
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
            this.updateToolStripMenuItem,
            this.saveAllToolStripMenuItem});
         this.contextMenuStrip.Name = "contextMenuStrip";
         this.contextMenuStrip.Size = new System.Drawing.Size(211, 80);
         this.contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip_Opening);
         // 
         // updateToolStripMenuItem
         // 
         this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
         this.updateToolStripMenuItem.Size = new System.Drawing.Size(229, 24);
         this.updateToolStripMenuItem.Text = "Update";
         this.updateToolStripMenuItem.Click += new System.EventHandler(this.updateToolStripMenuItem_Click);
         // 
         // saveAllToolStripMenuItem
         // 
         this.saveAllToolStripMenuItem.Name = "saveAllToolStripMenuItem";
         this.saveAllToolStripMenuItem.Size = new System.Drawing.Size(229, 24);
         this.saveAllToolStripMenuItem.Text = "Save All";
         this.saveAllToolStripMenuItem.Click += new System.EventHandler(this.saveAllToolStripMenuItem_Click);
         // 
         // saveFileDialog1
         // 
         this.saveFileDialog1.DefaultExt = "png";
         this.saveFileDialog1.FileName = "Comp";
         // 
         // UCtrPanelComponentesWPF
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ContextMenuStrip = this.contextMenuStrip;
         this.Controls.Add(this.flowLayoutPanel);
         this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
         this.Name = "UCtrPanelComponentesWPF";
         this.Size = new System.Drawing.Size(596, 544);
         this.contextMenuStrip.ResumeLayout(false);
         this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveAllToolStripMenuItem;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
   }
}
