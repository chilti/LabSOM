using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SOM.NET;

namespace LabSOM2D.Forms
{
  public partial class frmChangeStep : Form
  {
    SharedData sharedData;
    public frmChangeStep()
    {
      InitializeComponent();
    }

    public frmChangeStep(SharedData sharedData)
    {
      InitializeComponent();
      this.sharedData = sharedData;
      textBox1.Text = "" + this.sharedData.net.iterAllSamples;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
      sharedData.net.iterAllSamples = long.Parse(textBox1.Text);
      this.Close();
    }

    private void textBox1_Validated(object sender, EventArgs e)
    {
      try
      {

      }
      catch (Exception exc)
      {
        MessageBox.Show("Enter numeric value", "Enter numeric value", MessageBoxButtons.OK, MessageBoxIcon.Information);
        textBox1.Text = "" + this.sharedData.net.iterAllSamples;
      }
    }
  }
}
