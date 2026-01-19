using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using RDotNet;

namespace Clustering.EvalIndices
{
  public class R_clusterCrit
  {
    private bool r_Loaded = false;
    private REngine R_engine = null;

    /// <summary>
    /// Creates the R Engine instance and loads clisterCrit package which has to be installed on R enviroment.
    /// </summary>
    public R_clusterCrit()
    {
      try
      {
        REngine.SetEnvironmentVariables();
        // There are several options to initialize the engine, but by default the following suffice:
        R_engine = REngine.GetInstance();
        R_engine.Initialize();
        var te = R_engine.Evaluate("library(clusterCrit)");
        r_Loaded = true;
      }
      catch (Exception ex)
      {
        Console.WriteLine("Error while loading R" + ex.Message);
      }
    }


    public bool RLoaded
    {
      get { return r_Loaded; }
    }
    /// <summary>
    /// Returns available internal clustering criteria int the clusterCrit R Library
    /// </summary>
    /// <returns></returns>
    public string[] getAvailableInternalCriteriaNames()
    {
      string[] result = null;
      try
      {
        Function tempFucntion = R_engine.GetSymbol("getCriteriaNames").AsFunction();
        var param = new SymbolicExpression[] { R_engine.CreateCharacter("TRUE") };
        CharacterVector availableIntCrit = tempFucntion.Invoke(param).AsCharacter();
        result = new string[availableIntCrit.Length];
        availableIntCrit.CopyTo(result, availableIntCrit.Length);
      }
      catch (Exception ex)
      {
        Console.WriteLine("Error while excecuting getCriteriaNames on R" + ex.Message);
      }
      return result;
    }

    /// <summary>
    /// Returns available external clustering criteria int the clusterCrit R Library
    /// </summary>
    /// <returns></returns>
    public string[] getAvailableExternalCriteriaNames()
    {
      string[] result = null;
      try
      {
        Function tempFucntion = R_engine.GetSymbol("getCriteriaNames").AsFunction();
        var param = new SymbolicExpression[] { R_engine.CreateCharacter("FALSE") };
        CharacterVector availableExtCrit = tempFucntion.Invoke(param).AsCharacter();
        result = new string[availableExtCrit.Length];
        availableExtCrit.CopyTo(result, availableExtCrit.Length);
      }
      catch (Exception ex)
      {
        Console.WriteLine("Error while excecuting getCriteriaNames on R" + ex.Message);
      }
      return result;
    }

    public double[] intCriteria()
    {
      double[] result = null;
      try
      {

      }
      catch (Exception ex)
      {
        Console.WriteLine("Error while excecuting intCriteria on R" + ex.Message);
      }

      return result;
    }
  }
}
