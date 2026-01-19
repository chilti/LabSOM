using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using RDotNet;

namespace LabSOM2D.Util
{
  public class R_Radar
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static R_Radar instancia = null;

    private REngine R_engine = null;
    private Function dist_R_TSdist = null;

    #endregion

    #region constructores
    /// <summary>
    /// List of imports
    /// </summary>
    /// <param name="imports"></param>
    public R_Radar(string[] imports)
    {
      try
      {
        REngine.SetEnvironmentVariables();
        // There are several options to initialize the engine, but by default the following suffice:
        R_engine = REngine.GetInstance();
        R_engine.Initialize();
        foreach (string import in imports)
        {
          object te = R_engine.Evaluate(import);
        }
      }
      catch (Exception exd) { Console.WriteLine("Error while loading R engine \n \n" + exd.Message + "\n \n" + exd.StackTrace + "  "); }
    }
    #endregion

    public object GetSymbol_Function(string[] funtionsToGet)
    {
      object result = null;

      return result;
    }
  }
}
