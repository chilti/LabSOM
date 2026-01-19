using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SOM.Util;


namespace LabSOM2D.Frm
{
  public partial class frmData : Form
  {

    /// <summary>
    /// instance of the class that
    /// </summary>
    private dataGenerator dataGen = null;
    private double[][] data = null;
    private uint listPoints = 0;

    public int points = 1000;
    public double size = 1.0;
    public int pointDimension = 2;
    public double a = 5;
    public double b = 2;
    public bool twoTorus = false; 



    public frmData()
    {
      dataGen = new dataGenerator();
      InitializeComponent();
    }

    public double[][] Data
    {
      get { return data; }
      set { data = value; } 
    }

    private void frmData_Load(object sender, EventArgs e)
    {
      cbLista.SelectedIndex = 0;
      cbDimensions.SelectedIndex = 0;
    }

    private void cbLista_SelectedIndexChanged(object sender, EventArgs e)
    {
      switch (cbLista.SelectedIndex)
      { 
        case 0:
          activateControlsUniform();
          break;
        default:
          activateControlsUniform();
          break;

      }
    }

    private void activateControlsUniform()
    {
      txtNoPoints.Enabled = true; ;
      txtScale.Enabled = true;
      cbDimensions.Enabled = true;
      txta.Enabled = false;
      txtb.Enabled = false;
      cb2t.Enabled = false;
    }

    private void generateCuadratic()
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      size = Convert.ToDouble(txtScale.Text);
      pointDimension = Convert.ToInt16(cbDimensions.SelectedItem);
      data = dataGen.generaPuntosCuadro(points, size, pointDimension);
     previewData();
    }

    private void previewData()
    {
      //borrarLista();
      //uint list = gslUserControlPreview.Initlista();
      //for (int i = 0; i < data.Length; i++)
      //{       
      //  CVector ve = new CVector(data[i]);
      //  gslUserControlPreview.drawPoint(ve);
      //}        
      //gslUserControlPreview.endLista(list);
      //gslUserControlPreview.Refresh();
      //listPoints = list;
      //gslUserControl.glDraw();
    }

    private void btnGen_Click(object sender, EventArgs e)
    {
      generateCuadratic();
    }

    private void borrarLista()
    {
      //if (listPoints != 0)
      //  gslUserControlPreview.delLista(listPoints);
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      //gslUserControlPreview = new SOM.gsl.GSLUserControl();
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

  }
}