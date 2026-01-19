namespace SOM.Controls
{
  partial class usrCtrlMapWithSelectionOption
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
      this.lbHigh = new System.Windows.Forms.Label();
      this.cbHigh = new System.Windows.Forms.ComboBox();
      this.lbColor = new System.Windows.Forms.Label();
      this.cbColor = new System.Windows.Forms.ComboBox();
      this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.highToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.flatNeuronsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.whiteBackGroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.gslUserControlMapa1 = new SOM.gsl.GSLUserControlMapa();
      this.contextMenuStrip.SuspendLayout();
      this.SuspendLayout();
      // 
      // lbHigh
      // 
      this.lbHigh.AutoSize = true;
      this.lbHigh.Location = new System.Drawing.Point(181, 9);
      this.lbHigh.Name = "lbHigh";
      this.lbHigh.Size = new System.Drawing.Size(29, 13);
      this.lbHigh.TabIndex = 10;
      this.lbHigh.Text = "High";
      // 
      // cbHigh
      // 
      this.cbHigh.FormattingEnabled = true;
      this.cbHigh.Location = new System.Drawing.Point(218, 6);
      this.cbHigh.Name = "cbHigh";
      this.cbHigh.Size = new System.Drawing.Size(121, 21);
      this.cbHigh.TabIndex = 9;
      this.cbHigh.SelectedIndexChanged += new System.EventHandler(this.cbHigh_SelectedIndexChanged);
      // 
      // lbColor
      // 
      this.lbColor.AutoSize = true;
      this.lbColor.Location = new System.Drawing.Point(12, 9);
      this.lbColor.Name = "lbColor";
      this.lbColor.Size = new System.Drawing.Size(31, 13);
      this.lbColor.TabIndex = 8;
      this.lbColor.Text = "Color";
      // 
      // cbColor
      // 
      this.cbColor.FormattingEnabled = true;
      this.cbColor.Location = new System.Drawing.Point(49, 6);
      this.cbColor.Name = "cbColor";
      this.cbColor.Size = new System.Drawing.Size(121, 21);
      this.cbColor.TabIndex = 7;
      this.cbColor.SelectedIndexChanged += new System.EventHandler(this.cbColor_SelectedIndexChanged);
      // 
      // contextMenuStrip
      // 
      this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.highToolStripMenuItem,
            this.flatNeuronsToolStripMenuItem,
            this.whiteBackGroundToolStripMenuItem});
      this.contextMenuStrip.Name = "contextMenuStrip";
      this.contextMenuStrip.Size = new System.Drawing.Size(166, 92);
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
      // whiteBackGroundToolStripMenuItem
      // 
      this.whiteBackGroundToolStripMenuItem.CheckOnClick = true;
      this.whiteBackGroundToolStripMenuItem.Name = "whiteBackGroundToolStripMenuItem";
      this.whiteBackGroundToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
      this.whiteBackGroundToolStripMenuItem.Text = "White BackGround";
      this.whiteBackGroundToolStripMenuItem.Click += new System.EventHandler(this.whiteBackGroundToolStripMenuItem_Click);
      // 
      // gslUserControlMapa1
      // 
      this.gslUserControlMapa1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.gslUserControlMapa1.B_W = true;
      this.gslUserControlMapa1.ContextMenuStrip = this.contextMenuStrip;
      this.gslUserControlMapa1.FactorToNeuron = 1F;
      this.gslUserControlMapa1.Location = new System.Drawing.Point(9, 35);
      this.gslUserControlMapa1.Name = "gslUserControlMapa1";
      this.gslUserControlMapa1.NoComponent = 0;
      this.gslUserControlMapa1.Size = new System.Drawing.Size(544, 468);
      this.gslUserControlMapa1.Surface = false;
      this.gslUserControlMapa1.TabIndex = 6;
      this.gslUserControlMapa1.DoubleClick += new System.EventHandler(this.gslUserControlMapa1_DoubleClick);
      // 
      // usrCtrlMapWithSelectionOption
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.lbHigh);
      this.Controls.Add(this.cbHigh);
      this.Controls.Add(this.lbColor);
      this.Controls.Add(this.cbColor);
      this.Controls.Add(this.gslUserControlMapa1);
      this.Name = "usrCtrlMapWithSelectionOption";
      this.Size = new System.Drawing.Size(563, 515);
      this.contextMenuStrip.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lbHigh;
    private System.Windows.Forms.ComboBox cbHigh;
    private System.Windows.Forms.Label lbColor;
    private System.Windows.Forms.ComboBox cbColor;
    private SOM.gsl.GSLUserControlMapa gslUserControlMapa1;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem highToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem flatNeuronsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem whiteBackGroundToolStripMenuItem;
  }
}
