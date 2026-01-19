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
  public partial class frmClustersOnTourus: Form
  {
    private int points = 100;
    private int noClusters = 5;
    private double maxR = 2;
    private double scale = 2.0;
    
   
   
    public double[][] data = null;

    public frmClustersOnTourus()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      noClusters = Convert.ToInt16(txtNoClusters.Text);
      
      scale=Convert.ToDouble(txtScale.Text);
      double a = Convert.ToDouble(txta.Text);
      double b = Convert.ToDouble(txtb.Text);
      dataGenerator dataGen = new dataGenerator();

      data = dataGen.generaClusterToroidalPoints3d(a,b,points,  noClusters, scale);
           
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void frmPointsUnifor_Load(object sender, EventArgs e)
    {
      cbDimensions.SelectedIndex = 0;
    }
  }
}