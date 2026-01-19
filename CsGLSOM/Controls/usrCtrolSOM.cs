using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace SOM.Controls
{
  public partial class usrCtrolSOM : UserControl
  {
    public usrCtrolSOM()
    {
      InitializeComponent();
    }

    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
      if ((tabControl.SelectedTab).Text.ToString().Equals("Maps"))
      {
        if (crtlSOM2D1.getNet() != null)
        {
          usrCtrlMaps.setElemntsAndDraw(crtlSOM2D1.Data, crtlSOM2D1.SOMNet);
        }
      }

    }
  }
}
