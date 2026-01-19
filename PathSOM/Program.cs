using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LabSOM2D
{
  static class Program
  {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(params string[] parametros)
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      try
      {
        if (parametros.Length > 0)
          Application.Run(new frmLabSOM2D(parametros[0]));
        else
          Application.Run(new frmLabSOM2D());
      }
      catch (Exception er)
      {
        MessageBox.Show("There was an exception. Run the application again \n\n\n" + er.Message + " \n\n\n" + er.StackTrace, "exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
        System.GC.Collect();
      }
    }

  }
}