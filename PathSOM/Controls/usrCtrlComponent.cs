using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.gsl;


namespace SOM.Controls
{
  public partial class usrCtrlComponent : UserControl
  {
    int NoComponent = 1;
    
    public usrCtrlComponent()
    {
      InitializeComponent();
    }

    public usrCtrlComponent(int compo)
    {
      InitializeComponent();
      NoComponent = compo;
    }

    public string ComponentName
    {
      get { return this.lbComponentName.Text; }
      set { this.lbComponentName.Text = value; }
    }  
    

    private void highToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gsl.GSLUserControlMapa.prof = highToolStripMenuItem.Checked;
    }

    private void flatNeuronsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gsl.GSLUserControlMapa.Flatmap = flatNeuronsToolStripMenuItem.Checked;
    }

    private void whiteBackGroundToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControlMapa.B_W = !whiteBackGroundToolStripMenuItem.Checked;
    }

    private void gslUserControlMapa_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.COMPONENTE, NoComponent);
    }

    private void showMap(mapsType mapType, int component)
    {
      Forms.frmMap frmMap = new Forms.frmMap(mapType, gslUserControlMapa.X, gslUserControlMapa.net, component);
      frmMap.Show();
    }

    public Bitmap getImageMap()
    {
      return gslUserControlMapa.getImage();
    }
    
  }
}
