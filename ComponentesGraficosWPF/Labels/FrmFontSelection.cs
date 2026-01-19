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
  public partial class FrmFontSelection : Form
  {
    LabelSet lss = null;
    public FrmFontSelection()
    {
      InitializeComponent();
    }

    public FrmFontSelection(LabelSet ls)
    {
      InitializeComponent();
      lss = ls;
      lbSample.Font = lss.LabelSetFont;
      lbSample.ForeColor = lss.LabelSetColorFont;
      txtLabelSetName.Text = lss.LabelSetName;
      chbDraw.Checked = lss.DrawLabelSet;
      numericUpDownMaxNoLabelsToDraw.Value = lss.MaximunNumberLabelsToDraw;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
      lss.LabelSetName = txtLabelSetName.Text;
      lss.DrawLabelSet = chbDraw.Checked;
      lss.MaximunNumberLabelsToDraw = (int)numericUpDownMaxNoLabelsToDraw.Value;
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void btnChangeFont_Click(object sender, EventArgs e)
    {
      fontDialog1.Font = lss.LabelSetFont;
      fontDialog1.Color = lss.LabelSetColorFont;

      if (DialogResult.OK.Equals(fontDialog1.ShowDialog(this)))
      {
        lss.LabelSetFont = fontDialog1.Font;
        lss.LabelSetColorFont = fontDialog1.Color;
        lbSample.Font = lss.LabelSetFont;
        lbSample.ForeColor = lss.LabelSetColorFont;
      }

    }

    private void chbDraw_CheckedChanged(object sender, EventArgs e)
    {
      lss.DrawLabelSet = chbDraw.Checked;
    }

  }
}
