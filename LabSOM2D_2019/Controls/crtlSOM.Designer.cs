namespace LabSOM2D.Controls
{
  partial class crtlSOM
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
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(crtlSOM));
         this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
         this.crtlSOM2D1 = new LabSOM2D.Controls.crtlSOMG();
         this.SuspendLayout();
         // 
         // crtlSOM2D1
         // 
         this.crtlSOM2D1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
         this.crtlSOM2D1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
         this.crtlSOM2D1.Data = null;
         this.crtlSOM2D1.LearnedClustering = null;
         this.crtlSOM2D1.Location = new System.Drawing.Point(10, 10);
         this.crtlSOM2D1.Mapas = null;
         this.crtlSOM2D1.Margin = new System.Windows.Forms.Padding(5);
         this.crtlSOM2D1.Name = "crtlSOM2D1";
         //this.crtlSOM2D1.SharedData = ((SOM.NET.SharedData)(resources.GetObject("crtlSOM2D1.SharedData")));
         this.crtlSOM2D1.ShowClusteringContours = false;
         this.crtlSOM2D1.Size = new System.Drawing.Size(1551, 1207);
         this.crtlSOM2D1.TabIndex = 0;
         this.crtlSOM2D1.Load += new System.EventHandler(this.crtlSOM2D1_Load);
         // 
         // crtlSOM
         // 
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
         this.AutoScroll = true;
         this.BackColor = System.Drawing.SystemColors.Control;
         this.Controls.Add(this.crtlSOM2D1);
         this.DoubleBuffered = true;
         this.Margin = new System.Windows.Forms.Padding(5);
         this.Name = "crtlSOM";
         this.Size = new System.Drawing.Size(1565, 1218);
         this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.ToolTip toolTip1;
    private LabSOM2D.Controls.crtlSOMG crtlSOM2D1;
  }
}
