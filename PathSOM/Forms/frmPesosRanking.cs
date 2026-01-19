using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SOMViBlioSOM.DistanciaMD;

namespace LabSOM2D.Forms
{
  public partial class frmPesosRanking : Form
  {
    private SOM.NET.Net net;

    private Ranking distancia;

    public frmPesosRanking()
    {
      InitializeComponent();
    }
    public frmPesosRanking(SOM.NET.Net net_)
    {
      InitializeComponent();
      net = net_;
      if (net.somParameters.Distance.NombreDistancia == "Ranking")
      {
        distancia = (Ranking)net.somParameters.Distance;
        dataGridView1.Rows.Add(net.ComponentNames.Length);

        if (distancia.weights != null)
        {
          for (int i = 0; i < distancia.weights.Length; i++)
          {


          }
        }
        else
        {

          for (int i = 0; i < net.ComponentNames.Length; i++)
          {

          }
        }
      }

    }

    private void button1_Click(object sender, EventArgs e)
    {
      //for (int i = 0; i < distancia.weights.Length; i++)
      //{
      //   distancia.weights[i] = double.Parse((string)listBox1.Items[i]);
      //}
    }
  }
}
