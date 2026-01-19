using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LabSOM2D.Forms
{
  public partial class frmIBatchParams : Form
  {
    public frmIBatchParams()
    {
      InitializeComponent();
    }

    public bool buildGWinthD
    {
      get { return chBoxDesplazamiento.Checked; }
    }

    public bool updateWinthVoronois
    {
      get { return chBoxVoronois.Checked; }
    }

    public bool updateWithPowInD
    {
      get { return checkBoxupdateWithPowInD.Checked; }
    }

    public int iteratiosG
    {
      get { return (int)numericUpDownIterations.Value; }
    }
    private void btnAccept_Click(object sender, EventArgs e)
    {
      this.Close();
    }
  }
}
