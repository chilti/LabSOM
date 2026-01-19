using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LabSOM2D.Controls;

namespace LabSOM2D.Forms
{
  public partial class frmMapPopUp : Form
  {

    public frmMapPopUp()
    {
      InitializeComponent();
    }

    public LabSOM2D.Controls.UCtrPanelMapasWPF Mapa
    {
      get { return uCtrPanelMapasWPF1; }
    }


  }
}
