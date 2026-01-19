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
  public partial class frmPointsUnifor : Form
  {
    public int points = 1000;
    public double size = 1.0;
    public double[][] data = null;

    public frmPointsUnifor()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      size = Convert.ToDouble(txtScale.Text);
      dataGenerator dataGen = new dataGenerator();
      data = dataGen.generaPuntosCuadro(points, size, Convert.ToInt16(cbDimensions.SelectedItem));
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