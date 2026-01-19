namespace LabSOM2D.Forms
{
  partial class frmSOM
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
        this.crtlSOM1 = new LabSOM2D.Controls.crtlSOM("");
      this.SuspendLayout();
      // 
      // crtlSOM1
      // 
      this.crtlSOM1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.crtlSOM1.BackColor = System.Drawing.SystemColors.Control;
      this.crtlSOM1.Location = new System.Drawing.Point(-1, 3);
      this.crtlSOM1.Name = "crtlSOM1";
      this.crtlSOM1.Size = new System.Drawing.Size(599, 499);
      this.crtlSOM1.TabIndex = 0;
      // 
      // frmSOM
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(595, 499);
      this.Controls.Add(this.crtlSOM1);
      this.Name = "frmSOM";
      this.Text = "SOM1";
      this.ResumeLayout(false);

    }

    #endregion

    private LabSOM2D.Controls.crtlSOM crtlSOM1;
  }
}