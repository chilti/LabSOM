namespace SOM.Controls
{
  partial class usrCtrolSOM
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
      this.tabControl = new System.Windows.Forms.TabControl();
      this.tabPageSOM = new System.Windows.Forms.TabPage();
      this.crtlSOM2D1 = new SOM.Controls.crtlSOM2D();
      this.tabPageMaps = new System.Windows.Forms.TabPage();
      this.usrCtrlMaps = new SOM.Controls.usrCtrlMaps();
      this.tabControl.SuspendLayout();
      this.tabPageSOM.SuspendLayout();
      this.tabPageMaps.SuspendLayout();
      this.SuspendLayout();
      // 
      // tabControl
      // 
      this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.tabControl.Controls.Add(this.tabPageSOM);
      this.tabControl.Controls.Add(this.tabPageMaps);
      this.tabControl.Location = new System.Drawing.Point(0, 3);
      this.tabControl.Name = "tabControl";
      this.tabControl.SelectedIndex = 0;
      this.tabControl.Size = new System.Drawing.Size(612, 450);
      this.tabControl.TabIndex = 0;
      this.tabControl.Tag = "";
      this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
      // 
      // tabPageSOM
      // 
      this.tabPageSOM.Controls.Add(this.crtlSOM2D1);
      this.tabPageSOM.Location = new System.Drawing.Point(4, 22);
      this.tabPageSOM.Name = "tabPageSOM";
      this.tabPageSOM.Padding = new System.Windows.Forms.Padding(3);
      this.tabPageSOM.Size = new System.Drawing.Size(604, 424);
      this.tabPageSOM.TabIndex = 0;
      this.tabPageSOM.Tag = "SOM";
      this.tabPageSOM.Text = "SOM";
      this.tabPageSOM.UseVisualStyleBackColor = true;
      // 
      // crtlSOM2D1
      // 
      this.crtlSOM2D1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.crtlSOM2D1.Data = null;
      this.crtlSOM2D1.Location = new System.Drawing.Point(3, 0);
      this.crtlSOM2D1.Name = "crtlSOM2D1";
      this.crtlSOM2D1.Size = new System.Drawing.Size(598, 418);
      this.crtlSOM2D1.SOMNet = null;
      this.crtlSOM2D1.TabIndex = 0;
      // 
      // tabPageMaps
      // 
      this.tabPageMaps.Controls.Add(this.usrCtrlMaps);
      this.tabPageMaps.Location = new System.Drawing.Point(4, 22);
      this.tabPageMaps.Name = "tabPageMaps";
      this.tabPageMaps.Padding = new System.Windows.Forms.Padding(3);
      this.tabPageMaps.Size = new System.Drawing.Size(604, 424);
      this.tabPageMaps.TabIndex = 1;
      this.tabPageMaps.Text = "Maps";
      this.tabPageMaps.UseVisualStyleBackColor = true;
      // 
      // usrCtrlMaps
      // 
      this.usrCtrlMaps.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.usrCtrlMaps.Location = new System.Drawing.Point(3, 3);
      this.usrCtrlMaps.Name = "usrCtrlMaps";
      this.usrCtrlMaps.Size = new System.Drawing.Size(598, 421);
      this.usrCtrlMaps.TabIndex = 0;
      this.usrCtrlMaps.Tag = "Maps";
      // 
      // usrCtrolSOM
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.tabControl);
      this.Name = "usrCtrolSOM";
      this.Size = new System.Drawing.Size(615, 456);
      this.tabControl.ResumeLayout(false);
      this.tabPageSOM.ResumeLayout(false);
      this.tabPageMaps.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TabControl tabControl;
    private System.Windows.Forms.TabPage tabPageSOM;
    private System.Windows.Forms.TabPage tabPageMaps;
    private crtlSOM2D crtlSOM2D1;
    private usrCtrlMaps usrCtrlMaps;
  }
}
