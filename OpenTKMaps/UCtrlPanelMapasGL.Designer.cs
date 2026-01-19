namespace OpenTKMaps
{
  partial class UCtrlPanelMapasGL
  {
    /// <summary> 
    /// Variable del diseñador requerida.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Limpiar los recursos que se estén utilizando.
    /// </summary>
    /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de componentes

    /// <summary> 
    /// Método necesario para admitir el Diseñador. No se puede modificar 
    /// el contenido del método con el editor de código.
    /// </summary>
    private void InitializeComponent()
    {
         this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
         this.SuspendLayout();
         // 
         // flowLayoutPanel
         // 
         this.flowLayoutPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
         this.flowLayoutPanel.AutoScroll = true;
         this.flowLayoutPanel.Location = new System.Drawing.Point(3, 3);
         this.flowLayoutPanel.Name = "flowLayoutPanel";
         this.flowLayoutPanel.Size = new System.Drawing.Size(510, 506);
         this.flowLayoutPanel.TabIndex = 0;
         this.flowLayoutPanel.Scroll += new System.Windows.Forms.ScrollEventHandler(this.flowLayoutPanel_Scroll);
         this.flowLayoutPanel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.flowLayoutPanel_MouseClick);
         this.flowLayoutPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.flowLayoutPanel_MouseDown);
         this.flowLayoutPanel.MouseHover += new System.EventHandler(this.flowLayoutPanel_MouseHover);
         // 
         // UCtrlPanelMapasGL
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.Controls.Add(this.flowLayoutPanel);
         this.Name = "UCtrlPanelMapasGL";
         this.Size = new System.Drawing.Size(516, 512);
         this.Scroll += new System.Windows.Forms.ScrollEventHandler(this.UCtrlPanelMapasGL_Scroll);
         this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
  }
}
