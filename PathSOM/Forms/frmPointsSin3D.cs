using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LabSOM2D.Util;

namespace LabSOM2D.Forms
{
  public partial class frmPointsSin3D : Form
  {
    public int points = 1000;
    public double size = 1.0;
    public double[][] data = null;

    public frmPointsSin3D()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      dataGenerator dataGen = new dataGenerator();
      data = dataGen.Sin3d(points);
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