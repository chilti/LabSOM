using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clustering.EvalIndices;

namespace Clustering
{
  static class probar
  {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(params string[] parametros)
    {
      try
      {
        R_clusterCrit test = new R_clusterCrit();
        string[] temp = test.getAvailableInternalCriteriaNames();
        foreach (string obj in temp)
          Console.WriteLine(obj);
        Console.WriteLine(test.ToString());

      }
      catch (Exception er)
      {
        Console.WriteLine("There was an exception. Run the application again \n\n\n" + er.Message + " \n\n\n" + er.StackTrace);
      }
    }
  }
}
