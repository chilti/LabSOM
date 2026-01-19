using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using SOM.gsl;

namespace SOM.Forms
{
	/// <summary>
	/// Summary description for frmUatrix.
	/// </summary>
	public class frmMap : System.Windows.Forms.Form
  {
    private System.Windows.Forms.SaveFileDialog sFileDImage;
    private ToolStrip toolStrip;
    private ToolStripButton toolStripButtonSavaImage;
    private ContextMenuStrip contextMenuStripDepth;
    private ToolStripMenuItem depthToolStripMenuItem;
    private ToolStripMenuItem whiteBackGroundToolStripMenuItem;
    private GSLUserControlMapa gslUserControl1;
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

    public frmMap(mapsType mType, highType hType, double[][] x, SOM.NET.Net net)
    {
      //
      // Required for Windows Form Designer support
      //
      
      InitializeComponent();
      
      gslUserControl1.X = x;
      gslUserControl1.net = net;
      gslUserControl1.setColorMatrix(mType);
      gslUserControl1.setHighMatriz(hType);
      // TODO: Add any constructor code after InitializeComponent call
      //
    }

    public frmMap(mapsType mType, double[][] x, SOM.NET.Net net, int noComp)
    {
      //
      // Required for Windows Form Designer support
      //

      InitializeComponent();
      gslUserControl1.net = net;
      gslUserControl1.X = x;
      gslUserControl1.NoComponent = noComp;
      gslUserControl1.setColorMatrix(mType);
      gslUserControl1.setHighMatriz(highType.COMPONENTE);
     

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
      this.contextMenuStripDepth = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.depthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.whiteBackGroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.sFileDImage = new System.Windows.Forms.SaveFileDialog();
      this.toolStrip = new System.Windows.Forms.ToolStrip();
      this.toolStripButtonSavaImage = new System.Windows.Forms.ToolStripButton();
      this.gslUserControl1 = new SOM.gsl.GSLUserControlMapa();
      this.contextMenuStripDepth.SuspendLayout();
      this.toolStrip.SuspendLayout();
      this.SuspendLayout();
      // 
      // contextMenuStripDepth
      // 
      this.contextMenuStripDepth.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.depthToolStripMenuItem,
            this.whiteBackGroundToolStripMenuItem});
      this.contextMenuStripDepth.Name = "contextMenuStripDepth";
      this.contextMenuStripDepth.Size = new System.Drawing.Size(166, 48);
      // 
      // depthToolStripMenuItem
      // 
      this.depthToolStripMenuItem.CheckOnClick = true;
      this.depthToolStripMenuItem.Name = "depthToolStripMenuItem";
      this.depthToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
      this.depthToolStripMenuItem.Text = "Depth";
      this.depthToolStripMenuItem.Click += new System.EventHandler(this.depthToolStripMenuItem_Click);
      // 
      // whiteBackGroundToolStripMenuItem
      // 
      this.whiteBackGroundToolStripMenuItem.CheckOnClick = true;
      this.whiteBackGroundToolStripMenuItem.Name = "whiteBackGroundToolStripMenuItem";
      this.whiteBackGroundToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
      this.whiteBackGroundToolStripMenuItem.Text = "White BackGround";
      this.whiteBackGroundToolStripMenuItem.Click += new System.EventHandler(this.whiteBackGroundToolStripMenuItem_Click);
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
      this.toolStrip.Size = new System.Drawing.Size(575, 25);
      this.toolStrip.TabIndex = 1;
      this.toolStrip.Text = "toolStrip1";
      // 
      // toolStripButtonSavaImage
      // 
      this.toolStripButtonSavaImage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripButtonSavaImage.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonSavaImage.Name = "toolStripButtonSavaImage";
      this.toolStripButtonSavaImage.Size = new System.Drawing.Size(68, 22);
      this.toolStripButtonSavaImage.Text = "Save Image";
      this.toolStripButtonSavaImage.ToolTipText = "Save Image";
      this.toolStripButtonSavaImage.Click += new System.EventHandler(this.toolStripButtonSavaImage_Click);
      // 
      // gslUserControl1
      // 
      this.gslUserControl1.B_W = true;
      this.gslUserControl1.FactorToNeuron = 1F;
      this.gslUserControl1.Location = new System.Drawing.Point(0, 28);
      this.gslUserControl1.Name = "gslUserControl1";
      this.gslUserControl1.NoComponent = 0;
      this.gslUserControl1.Size = new System.Drawing.Size(575, 414);
      this.gslUserControl1.Surface = false;
      this.gslUserControl1.TabIndex = 2;
      // 
      // frmMap
      // 
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.ClientSize = new System.Drawing.Size(575, 442);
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

    private void whiteBackGroundToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControl1.B_W = whiteBackGroundToolStripMenuItem.Checked;
    }

    
		
	}
}
