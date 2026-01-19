using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.gsl;

namespace LabSOM2D.Ctrl
{

  public partial class crtlSOM : UserControl
  {

    private bool swapBufferVar = true;

    public crtlSOM()
    {
      InitializeComponent();      
    }

    public void selectTab(int tabIndexToSel)
    {
      tabControlSOM.SelectedIndex = tabIndexToSel;
    }

    public crtlSOM2D CtrlSOM2D
    {
      get { return crtlSOM2D1; }
      set { crtlSOM2D1 = value; }
    }

    
    public void setPoints(double[][] X)
    {
      crtlSOM2D1.setPoints(X);
    }

    public double[][] getPoints()
    {
      return crtlSOM2D1.Data;
    }

    public SOM.NET.Net getNet()
    {
      return crtlSOM2D1.getNet();
    }

    public void setNet(SOM.NET.Net somNet)
    {
      crtlSOM2D1.SOMNet = somNet;
    }

    private void putVQErros(ArrayList vqE)
    {
      listBoxVQ.Items.Clear();
      object[] temp=new object[vqE.Count];
      vqE.CopyTo(temp);
      listBoxVQ.Items.AddRange(temp);
    }

    private void tabControlSOM_SelectedIndexChanged(object sender, EventArgs e)
    {
      if ((tabControlSOM.SelectedTab).Tag.ToString().Equals("Errors") && crtlSOM2D1.getVQE() != null)
      {
        gslUserControlGraphVC.PointsToDraw = crtlSOM2D1.getVQE();
        putVQErros(crtlSOM2D1.getVQE());
        if (crtlSOM2D1.getNet() != null)
        {
          gslUserControlVEQ.X = crtlSOM2D1.Data;
          gslUserControlVEQ.net = crtlSOM2D1.getNet();
          gslUserControlVEQ.setMapType(mapsType.QE);
        }
      }
      else if ((tabControlSOM.SelectedTab).Tag.ToString().Equals("Maps"))
      {
        if (crtlSOM2D1.getNet() != null)
        {
          //dibujar UM
          gslUserControlUM.X = crtlSOM2D1.Data;
          gslUserControlUM.net = crtlSOM2D1.getNet();
          gslUserControlUM.setMapType(mapsType.UMATRIX);

          gslUserControlFrec.X = crtlSOM2D1.Data;
          gslUserControlFrec.net = crtlSOM2D1.getNet();
          gslUserControlFrec.setMapType(mapsType.FRECUENCIA);

          gslUserControlColors.X = crtlSOM2D1.Data;
          gslUserControlColors.net = crtlSOM2D1.getNet();
          gslUserControlColors.setMapType(mapsType.RGBCOLORS);


          gslUserControlComp1.X = crtlSOM2D1.Data;
          gslUserControlComp1.net = crtlSOM2D1.getNet();
          gslUserControlComp1.setMapType(mapsType.COMPONENTE);
          gslUserControlComp1.setComponentMap(0);

          gslUserControlComp2.X = crtlSOM2D1.Data;
          gslUserControlComp2.net = crtlSOM2D1.getNet();
          gslUserControlComp2.setMapType(mapsType.COMPONENTE);
          gslUserControlComp2.setComponentMap(1);

          if (crtlSOM2D1.getNet().ne == 3)
          {
            gslUserControlComp3.X = crtlSOM2D1.Data;
            gslUserControlComp3.net = crtlSOM2D1.getNet();
            gslUserControlComp3.setMapType(mapsType.COMPONENTE);
            gslUserControlComp3.setComponentMap(2);
          }
        }
      }
    }

    #region Context menus
    private void depthSurfaceToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControlUM.Surface = depthSurfaceToolStripMenuItemUM.Checked;      
    }

    private void toolStripMenuItem1_Click(object sender, EventArgs e)
    {
      gslUserControlFrec.Surface = depthSurfaceToolStripMenuItemFrec.Checked;
    }

    private void toolStripMenuItem2_Click(object sender, EventArgs e)
    {
      gslUserControlColors.Surface = depthSurfaceToolStripMenuItemColors.Checked;
    }

    private void depthSurfaceToolStripMenuItem_Click_1(object sender, EventArgs e)
    {
      gslUserControlVEQ.Surface = depthSurfaceToolStripMenuItem.Checked;
    }

    private void toolStripMenuItem5_Click(object sender, EventArgs e)
    {
      gslUserControlComp3.Surface = toolStripMenuItem5.Checked;
    }

    private void depthSurfaceToolStripMenuItemComp2_Click(object sender, EventArgs e)
    {
      gslUserControlComp2.Surface = depthSurfaceToolStripMenuItemComp2.Checked;
    }

    private void depthSurfaceToolStripMenuItemComp1_Click(object sender, EventArgs e)
    {
      gslUserControlComp1.Surface = depthSurfaceToolStripMenuItemComp1.Checked;
    }
    #endregion

    #region Dialogs
    private void gslUserControlUM_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.UMATRIX);   
    }

    private void gslUserControlFrec_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.FRECUENCIA);   
    }

    private void gslUserControlColors_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.RGBCOLORS);      
    }

    private void gslUserControlComp1_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.COMPONENTE, 0);
    }

    private void gslUserControlComp2_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.COMPONENTE, 1);
    }

    private void gslUserControlComp3_DoubleClick(object sender, EventArgs e)
    {
      showMap(mapsType.COMPONENTE, 2);      
    }

    private void showMap(mapsType mapType, int compType)
    {
      Frm.frmMap frmMap = new Frm.frmMap(mapType, crtlSOM2D1.Data, crtlSOM2D1.getNet(), compType);
     
      frmMap.Show();
    }

    private void showMap(mapsType mapType)
    {
      Frm.frmMap frmMap = new Frm.frmMap(mapType, crtlSOM2D1.Data, crtlSOM2D1.getNet());
     
      frmMap.Show();
    }

#endregion


    private void gslUserControlGraphVC_Load(object sender, EventArgs e)
    {

    }

    private void gslUserControlVEQ_Load(object sender, EventArgs e)
    {

    }

    private void gslUserControlUM_Load(object sender, EventArgs e)
    {

    }

    
  }
}
