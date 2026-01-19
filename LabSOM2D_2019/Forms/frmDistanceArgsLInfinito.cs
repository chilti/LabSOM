using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SOMViBlioSOM.DistanciaMD;

namespace LabSOM2D.Forms
{
  public partial class frmDistanceArgsLInfinito : Form
  {
    DistanciaMD distancia = null;
    public frmDistanceArgsLInfinito()
    {
      InitializeComponent();
    }

    public frmDistanceArgsLInfinito(DistanciaMD distancia_)
    {
      InitializeComponent();
      distancia = distancia_;
      switch (((LInfinito)distancia).ArgDistT)
      {
        case (ArgsDistType.UNO):
          comboBox1.SelectedIndex = 0;
          break;
        case (ArgsDistType.MEAN):
          comboBox1.SelectedIndex = 1;
          break;
        case (ArgsDistType.SINGLE):
          comboBox1.SelectedIndex = 2;
          break;
        case (ArgsDistType.RELAXEDSINGLE):
          comboBox1.SelectedIndex = 3;
          break;
        case (ArgsDistType.COMPLETE):
          comboBox1.SelectedIndex = 4;
          break;
      }
    }

    private void BtnAccept_Click(object sender, EventArgs e)
    {
      switch (comboBox1.SelectedIndex)
      {
        case (0):
          ((LInfinito)distancia).ArgDistT = ArgsDistType.UNO;
          break;
        case (1):
          ((LInfinito)distancia).ArgDistT = ArgsDistType.MEAN;
          break;
        case (2):
          ((LInfinito)distancia).ArgDistT = ArgsDistType.SINGLE;
          break;
        case (3):
          ((LInfinito)distancia).ArgDistT = ArgsDistType.RELAXEDSINGLE;
          break;
        case (4):
          ((LInfinito)distancia).ArgDistT = ArgsDistType.COMPLETE;
          break;
      }
      this.Close();
    }
  }
}
