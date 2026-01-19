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
  public partial class frmGrid : Form
  {
    public int points = 1000;
    public double size = 10;
    public double[][] data = null;

    public frmGrid()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {      
      size = Convert.ToDouble(txtSize.Text);
      dataGenerator dataGen = new dataGenerator();
      if(cbDimensions.SelectedIndex==0)
        data = dataGen.generateGridPoints(size);
      else
        data = dataGen.generate3DGridPoints(size);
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