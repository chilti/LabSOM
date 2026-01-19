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
  public partial class frmCebolla : Form
  {
    public int points = 1000;
    public int layers = 2;
    public int factor = 2;
    public double[][] data = null;

    public frmCebolla()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      layers = (int)numericUpDownLayers.Value;
      factor = (int)numericUpDownFactor.Value;
      int r1 = Convert.ToInt16(txtRadio1.Text);
      int r2 = Convert.ToInt16(txtRadio2.Text);
      dataGenerator dataGen = new dataGenerator();

      if (numericUpDownLayers.Value == 2)
        data = dataGen.createCebolla(points, cbToMix.Checked, layers,r1, r2);
      else
        data = dataGen.createCebolla(points, cbToMix.Checked, layers,factor);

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

    private void numericUpDownLayers_ValueChanged(object sender, EventArgs e)
    {
      if (numericUpDownLayers.Value == 2)
      {
        txtRadio1.Enabled = true;
        txtRadio2.Enabled = true;
        numericUpDownFactor.Enabled = false;
      }
      else
      {
        txtRadio1.Enabled = false;
        txtRadio2.Enabled = false;
        numericUpDownFactor.Enabled = true;
      }
    }
  }
}