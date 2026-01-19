using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabSOM2D.Forms
{
  public partial class frmParameterOneNumber : Form
  {
    public double difValue = 100;
    public frmParameterOneNumber()
    {
      InitializeComponent();
    }

    public frmParameterOneNumber(string lbDescription)
    {
      InitializeComponent();
      labelDescription.Text = lbDescription;
    }

    public frmParameterOneNumber(string lbDescription, double[][] X)
    {
      InitializeComponent();
      difValue = calculateMean(X);
      textBox1.Text = "" + difValue;
      labelDescription.Text = lbDescription;
    }

    private double calculateMean(double[][] X)
    {
      double result = 0;

      for (int i = 0; i < X.Length; i++)
      {
        for (int j = 0; j < X[i].Length; j++)
          result += X[i][j];
      }
      return result / (X.Length * X[0].Length);
    }

    private void ButtonAccept_Click(object sender, EventArgs e)
    {
      try
      {
        difValue = double.Parse(textBox1.Text);

        this.Close();
      }
      catch (Exception se) { MessageBox.Show("Enter a number" + se.Message); }


    }
  }
}
