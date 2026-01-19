using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ComponentesGraficosWPF.Labels
{
  public partial class FrmLabelSetPropertiesEdition : Form
  {
    private MapedLabels mapedLabels;

    public FrmLabelSetPropertiesEdition()
    {
      InitializeComponent();

    }

    public FrmLabelSetPropertiesEdition(MapedLabels mapedL)
    {
      InitializeComponent();
      mapedLabels = mapedL;
      for (int i = 0; i < mapedLabels.Count; i++)
      {
        listBoxLabelSets.Items.Add(mapedLabels[i].LabelSetName);
      }
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void listBoxLabelSets_DoubleClick(object sender, EventArgs e)
    {
      FrmFontSelection frmT = new FrmFontSelection(mapedLabels[listBoxLabelSets.SelectedIndex]);
      frmT.ShowDialog();
    }

    private void listBoxLabelSets_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Delete)
      {

      }
    }

    private void listBoxLabelSets_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode == Keys.Delete)
      {
        mapedLabels.RemoveAt(listBoxLabelSets.SelectedIndex);
        listBoxLabelSets.Items.RemoveAt(listBoxLabelSets.SelectedIndex);
      }
    }
  }
}
