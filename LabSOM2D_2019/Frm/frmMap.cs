using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using SOM.gsl;

namespace LabSOM2D.Frm
{
	/// <summary>
	/// Summary description for frmUatrix.
	/// </summary>
	public class frmMap : System.Windows.Forms.Form
	{
    private SOM.gsl.GSLUserControlUM gslUserControl1;
    private System.Windows.Forms.SaveFileDialog sFileDImage;
    private ToolStrip toolStrip;
    private ToolStripButton toolStripButtonSavaImage;
    private ContextMenuStrip contextMenuStripDepth;
    private ToolStripMenuItem depthToolStripMenuItem;
    private ToolStripMenuItem swapBufferToolStripMenuItem;
    private IContainer components;

		public frmMap()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();
			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

    public frmMap(mapsType mType, double[][] x, SOM.NET.Net net)
    {
      //
      // Required for Windows Form Designer support
      //
      
      InitializeComponent();
      
      gslUserControl1.X = x;
      gslUserControl1.net = net;
      gslUserControl1.setMapType(mType);
      // TODO: Add any constructor code after InitializeComponent call
      //
    }

    public frmMap(mapsType mType, double[][] x, SOM.NET.Net net, int compType)
    {
      //
      // Required for Windows Form Designer support
      //

      InitializeComponent();
      gslUserControl1.net = net;
      gslUserControl1.X = x;
      gslUserControl1.setMapType(mType);
      gslUserControl1.setComponentMap(compType);

      // TODO: Add any constructor code after InitializeComponent call
      //
    }

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
      this.components = new System.ComponentModel.Container();
      this.gslUserControl1 = new SOM.gsl.GSLUserControlUM();
      this.contextMenuStripDepth = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.depthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.sFileDImage = new System.Windows.Forms.SaveFileDialog();
      this.toolStrip = new System.Windows.Forms.ToolStrip();
      this.toolStripButtonSavaImage = new System.Windows.Forms.ToolStripButton();
      this.swapBufferToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.contextMenuStripDepth.SuspendLayout();
      this.toolStrip.SuspendLayout();
      this.SuspendLayout();
      // 
      // gslUserControl1
      // 
      this.gslUserControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.gslUserControl1.ContextMenuStrip = this.contextMenuStripDepth;
      this.gslUserControl1.Location = new System.Drawing.Point(2, 27);
      this.gslUserControl1.Name = "gslUserControl1";
      this.gslUserControl1.Size = new System.Drawing.Size(740, 522);
      this.gslUserControl1.Surface = false;
      this.gslUserControl1.TabIndex = 0;
      // 
      // contextMenuStripDepth
      // 
      this.contextMenuStripDepth.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.depthToolStripMenuItem,
            this.swapBufferToolStripMenuItem});
      this.contextMenuStripDepth.Name = "contextMenuStripDepth";
      this.contextMenuStripDepth.Size = new System.Drawing.Size(153, 70);
      // 
      // depthToolStripMenuItem
      // 
      this.depthToolStripMenuItem.CheckOnClick = true;
      this.depthToolStripMenuItem.Name = "depthToolStripMenuItem";
      this.depthToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
      this.depthToolStripMenuItem.Text = "Depth";
      this.depthToolStripMenuItem.Click += new System.EventHandler(this.depthToolStripMenuItem_Click);
      // 
      // sFileDImage
      // 
      this.sFileDImage.DefaultExt = "bmp";
      this.sFileDImage.FileName = "map";
      // 
      // toolStrip
      // 
      this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonSavaImage});
      this.toolStrip.Location = new System.Drawing.Point(0, 0);
      this.toolStrip.Name = "toolStrip";
      this.toolStrip.Size = new System.Drawing.Size(742, 25);
      this.toolStrip.TabIndex = 1;
      this.toolStrip.Text = "toolStrip1";
      // 
      // toolStripButtonSavaImage
      // 
      this.toolStripButtonSavaImage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButtonSavaImage.Image = global::LabSOM2D.Properties.Resources.saveHS;
      this.toolStripButtonSavaImage.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonSavaImage.Name = "toolStripButtonSavaImage";
      this.toolStripButtonSavaImage.Size = new System.Drawing.Size(23, 22);
      this.toolStripButtonSavaImage.ToolTipText = "Save Image";
      this.toolStripButtonSavaImage.Click += new System.EventHandler(this.toolStripButtonSavaImage_Click);
      // 
      // swapBufferToolStripMenuItem
      // 
      this.swapBufferToolStripMenuItem.Checked = true;
      this.swapBufferToolStripMenuItem.CheckOnClick = true;
      this.swapBufferToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.swapBufferToolStripMenuItem.Name = "swapBufferToolStripMenuItem";
      this.swapBufferToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
      this.swapBufferToolStripMenuItem.Text = "Swap Buffer";
      
      // 
      // frmMap
      // 
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.ClientSize = new System.Drawing.Size(742, 551);
      this.Controls.Add(this.toolStrip);
      this.Controls.Add(this.gslUserControl1);
      this.Name = "frmMap";
      this.Text = "Map";
      this.contextMenuStripDepth.ResumeLayout(false);
      this.toolStrip.ResumeLayout(false);
      this.toolStrip.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

		}
		#endregion

		private void toolBar1_ButtonClick(object sender, System.Windows.Forms.ToolBarButtonClickEventArgs e)
		{
		
		}
    

    private void toolStripButtonSavaImage_Click(object sender, EventArgs e)
    {
      if (sFileDImage.ShowDialog().Equals(DialogResult.OK))
      {
        this.Cursor = Cursors.WaitCursor;
        gslUserControl1.saveImagUM1(sFileDImage.FileName);
        this.Cursor = Cursors.Default;
      }
    }

    private void depthToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControl1.Surface = depthToolStripMenuItem.Checked;
    }

   

		
	}
}
