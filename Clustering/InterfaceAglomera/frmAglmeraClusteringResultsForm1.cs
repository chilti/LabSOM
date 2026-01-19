using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clustering.InterfaceAglomera
{
  public partial class frmAglmeraClusteringResultsForm1 : Form
  {

    public frmAglmeraClusteringResultsForm1()
    {
      InitializeComponent();
    }

    public void addLinea(string line)
    {
      richTextBoxSalida.AppendText(line + "\n");
    }

    private void buttonClose_Click(object sender, EventArgs e)
    {
      this.Close();
    }
  }
}
