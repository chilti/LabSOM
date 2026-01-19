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
  public partial class frmNClusters : Form
  {
    private int points = 100;
    private int noClusters = 5;
    private double maxR = 2;
    private double scale = 2.0;



    public double[][] data = null;

    public frmNClusters()
    {
      InitializeComponent();
    }

    private void btnAcept_Click(object sender, EventArgs e)
    {
      points = Convert.ToInt16(txtNoPoints.Text);
      noClusters = Convert.ToInt16(txtNoClusters.Text);
      maxR = Convert.ToDouble(txtMaxR.Text);
      scale = Convert.ToDouble(txtScale.Text);

      dataGenerator dataGen = new dataGenerator();

      data = dataGen.generaClustersNd(points, maxR, noClusters, scale, (int)numericUpDown1.Value);

      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void frmPointsUnifor_Load(object sender, EventArgs e)
    {
      //cbDimensions.SelectedIndex = 0;
    }
  }
}