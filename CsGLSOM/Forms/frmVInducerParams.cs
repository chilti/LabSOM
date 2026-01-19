using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SOM.Forms
{
  public partial class frmVInducerParams : Form
  {
    public frmVInducerParams()
    {
      InitializeComponent();
    }

    public bool BuildGWinthD
    {
      get { return chBoxDesplazamiento.Checked; }
    }

    public bool IterateG
    {
      get { return chBoxIterateG.Checked; }
    }
   

    public int iteratiosG
    {
      get { return (int)numericUpDownIterations.Value; }
    }

    public double Alfa
    {
      get { return double.Parse(txtAlfa.Text); }
    }

    private void btnAccept_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void chBoxDesplazamiento_CheckedChanged(object sender, EventArgs e)
    {
      txtAlfa.Enabled = chBoxDesplazamiento.Checked;
    }
  }
}
