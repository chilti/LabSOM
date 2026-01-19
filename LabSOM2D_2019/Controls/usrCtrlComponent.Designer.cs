namespace SOM.Controls
{
  partial class usrCtrlComponent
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
      this.lbComponentName = new System.Windows.Forms.Label();
      this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.highToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.flatNeuronsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.gslUserControlMapa = new SOM.gsl.GSLUserControlMapa();
      this.whiteBackGroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.contextMenuStrip.SuspendLayout();
      this.SuspendLayout();
      // 
      // lbComponentName
      // 
      this.lbComponentName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.lbComponentName.AutoSize = true;
      this.lbComponentName.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbComponentName.Location = new System.Drawing.Point(193, 8);
      this.lbComponentName.Name = "lbComponentName";
      this.lbComponentName.Size = new System.Drawing.Size(81, 14);
      this.lbComponentName.TabIndex = 1;
      this.lbComponentName.Text = "Component";
      // 
      // contextMenuStrip
      // 
      this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.highToolStripMenuItem,
            this.flatNeuronsToolStripMenuItem,
            this.whiteBackGroundToolStripMenuItem});
      this.contextMenuStrip.Name = "contextMenuStrip";
      this.contextMenuStrip.Size = new System.Drawing.Size(166, 70);
      // 
      // highToolStripMenuItem
      // 
      this.highToolStripMenuItem.CheckOnClick = true;
      this.highToolStripMenuItem.Name = "highToolStripMenuItem";
      this.highToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
      this.highToolStripMenuItem.Text = "High";
      this.highToolStripMenuItem.Click += new System.EventHandler(this.highToolStripMenuItem_Click);
      // 
      // flatNeuronsToolStripMenuItem
      // 
      this.flatNeuronsToolStripMenuItem.CheckOnClick = true;
      this.flatNeuronsToolStripMenuItem.Name = "flatNeuronsToolStripMenuItem";
      this.flatNeuronsToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
      this.flatNeuronsToolStripMenuItem.Text = "Flat Neurons";
      this.flatNeuronsToolStripMenuItem.Click += new System.EventHandler(this.flatNeuronsToolStripMenuItem_Click);
      // 
      // gslUserControlMapa
      // 
      this.gslUserControlMapa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.gslUserControlMapa.ContextMenuStrip = this.contextMenuStrip;
      this.gslUserControlMapa.FactorToNeuron = 1F;
      this.gslUserControlMapa.Location = new System.Drawing.Point(3, 27);
      this.gslUserControlMapa.Name = "gslUserControlMapa";
      this.gslUserControlMapa.NoComponent = 0;
      this.gslUserControlMapa.Size = new System.Drawing.Size(482, 409);
      this.gslUserControlMapa.Surface = false;
      this.gslUserControlMapa.TabIndex = 0;
      this.gslUserControlMapa.DoubleClick += new System.EventHandler(this.gslUserControlMapa_DoubleClick);
      // 
      // whiteBackGroundToolStripMenuItem
      // 
      this.whiteBackGroundToolStripMenuItem.CheckOnClick = true;
      this.whiteBackGroundToolStripMenuItem.Name = "whiteBackGroundToolStripMenuItem";
      this.whiteBackGroundToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
      this.whiteBackGroundToolStripMenuItem.Text = "White BackGround";
      this.whiteBackGroundToolStripMenuItem.Click += new System.EventHandler(this.whiteBackGroundToolStripMenuItem_Click);
      // 
      // usrCtrlComponent
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.lbComponentName);
      this.Controls.Add(this.gslUserControlMapa);
      this.Name = "usrCtrlComponent";
      this.Size = new System.Drawing.Size(488, 439);
      this.contextMenuStrip.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    public SOM.gsl.GSLUserControlMapa gslUserControlMapa;
    private System.Windows.Forms.Label lbComponentName;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem highToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem flatNeuronsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem whiteBackGroundToolStripMenuItem;
  }
}
