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
    /// <summary>
    /// This component allow us to draw a map with in which one can select the color and 
    /// high idependently
    /// </summary>
  public partial class usrCtrlMapWithSelectionOption : UserControl
  {
      /// <summary>
      /// Initializes a new instance of the <see cref="usrCtrlMapWithSelectionOption"/> class.
      /// </summary>
    public usrCtrlMapWithSelectionOption()
    {
      InitializeComponent();

      cbColor.Items.Add(mapsType.FRECUENCIA);
      cbColor.Items.Add(mapsType.QE);
      cbColor.Items.Add(mapsType.RGBCOLORS);
      cbColor.Items.Add(mapsType.UMATRIX);     

      cbColor.SelectedItem = mapsType.UMATRIX;

      cbHigh.Items.Add(highType.FRECUENCIA);
      cbHigh.Items.Add(highType.QE);
      cbHigh.Items.Add(highType.UMATRIX);    

      cbHigh.SelectedItem = highType.UMATRIX;
    }


    /// <summary>
    /// Sets the values.
    /// </summary>
    /// <param name="net">The net.</param>
    /// <param name="X">The X.</param>
    public void setValues(SOM.NET.Net net, double[][] X)
    {
      gslUserControlMapa1.X = X;
      gslUserControlMapa1.net = net;
      //
      gslUserControlMapa1.setColorMatrix(mapsType.UMATRIX);
     // gslUserControlMapa1.Refresh();
      gslUserControlMapa1.setHighMatriz(highType.UMATRIX);
      gslUserControlMapa1.FactorToNeuron = 1;
      gslUserControlMapa1.Refresh();
    }

    /// <summary>
    /// Gets the map image.
    /// </summary>
    /// <returns></returns>
    public Bitmap getMapImage()
    {
      return gslUserControlMapa1.getImage();
    }

    /// <summary>
    /// Handles the SelectedIndexChanged event of the cbColor control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void cbColor_SelectedIndexChanged(object sender, EventArgs e)
    {
      mapsType mapTy = (mapsType)cbColor.SelectedItem;
      gslUserControlMapa1.setColorMatrix(mapTy);
      gslUserControlMapa1.Refresh();
    }

    /// <summary>
    /// Handles the SelectedIndexChanged event of the cbHigh control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void cbHigh_SelectedIndexChanged(object sender, EventArgs e)
    {
      highType ht = (highType)cbHigh.SelectedItem;
      gslUserControlMapa1.setHighMatriz((highType)cbHigh.SelectedItem);
      gslUserControlMapa1.FactorToNeuron = 1;
      gslUserControlMapa1.Refresh();
    }

    /// <summary>
    /// Handles the Click event of the highToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void highToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gsl.GSLUserControlMapa.prof = highToolStripMenuItem.Checked;
    }

    /// <summary>
    /// Handles the Click event of the flatNeuronsToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void flatNeuronsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gsl.GSLUserControlMapa.Flatmap = flatNeuronsToolStripMenuItem.Checked;
    }

    /// <summary>
    /// Handles the Click event of the whiteBackGroundToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void whiteBackGroundToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControlMapa1.B_W = !whiteBackGroundToolStripMenuItem.Checked;
    }

    /// <summary>
    /// Shows the map.
    /// </summary>
    /// <param name="mapType">Type of the map.</param>
    /// <param name="hType">Type of the h.</param>
    private void showMap(mapsType mapType, highType hType)
    {
      Forms.frmMap frmMap = new Forms.frmMap(mapType, hType, gslUserControlMapa1.X, gslUserControlMapa1.net ); 
      frmMap.Show();
    }

    /// <summary>
    /// Handles the DoubleClick event of the gslUserControlMapa1 control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void gslUserControlMapa1_DoubleClick(object sender, EventArgs e)
    {
      showMap((mapsType)cbColor.SelectedItem, (highType)cbHigh.SelectedItem);
    }

  }
}
