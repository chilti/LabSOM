using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LabSOM2D.Controls;

namespace LabSOM2D.Forms
{
  public partial class FrmDataImporter : Form
  {
    public FrmDataImporter()
    {
      InitializeComponent();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void btnAccept_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;

      //dImporter
      this.Cursor = Cursors.Default;

      this.Close();
    }
  }
}
