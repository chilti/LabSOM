using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace LabSOM2D.Controls
{
  public partial class crtlCuadractic : UserControl
  {
    public int points = 1000;
    public double size = 1.0;
    public int pointDimension = 2;

    public crtlCuadractic()
    {
      InitializeComponent();
    }

    private void btnGenerate_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      size = Convert.ToDouble(txtScale.Text);
      pointDimension = Convert.ToInt16(cbDimensions.SelectedItem);

    }
  }
}
