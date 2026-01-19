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
  public partial class frmPointsTorus: Form
  {
    public int points = 1000;   
    public double a = 5;
    public double b = 2;
   
   
    public double[][] data = null;

    public frmPointsTorus()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);     
      a = Convert.ToDouble(txta.Text);
      b = Convert.ToDouble(txtb.Text);
     
      dataGenerator dataGen = new dataGenerator();
      if (cbDimensions.SelectedIndex == 0)
        data = dataGen.toroidalPoints2d(a, b, points);
      else if (cb2t.Checked)
        data = dataGen.toroidalPoints3d2(a, b, points);
      else
        data = dataGen.toroidalPoints3d(a, b, points);
      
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