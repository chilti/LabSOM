using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentesGraficosWPF
{
   public partial class frmWithPanel : Form
   {
      private Control originalParent;
      private Control control;
      public frmWithPanel()
      {
         InitializeComponent();
      }
      public void addControlToPanel(Control ctrl)
      {
         control = ctrl;
         originalParent = ctrl.Parent;
         ctrl.Size = new Size(panel1.Size.Width - 10, panel1.Size.Height - 10);
         panel1.Controls.Add(ctrl);
      }
      private void frmWithPanel_FormClosing(object sender, FormClosingEventArgs e)
      {
         control.Size = new Size(originalParent.Size.Width - 10, originalParent.Size.Height - 10);
         originalParent.Controls.Add(control);
      }
   }
}
