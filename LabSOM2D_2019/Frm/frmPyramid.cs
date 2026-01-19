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
  public partial class frmPyramid: Form
  {
    private int points = 1000;
    private int length = 5;
    private int wide = 2;
   
   
    public double[][] data = null;

    public frmPyramid()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      int height = Convert.ToInt16(txtHeigth.Text);
      length = Convert.ToInt16(txtLength.Text);
      wide = Convert.ToInt16(txtWide.Text);
     
      dataGenerator dataGen = new dataGenerator();

      data = dataGen.createPiramide(points,height,length,wide,cbMix.Checked);
      
      this.Close();

    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void frmPointsUnifor_Load(object sender, EventArgs e)
    {
      cbDimensions.SelectedIndex = 1;
    }
  }
}