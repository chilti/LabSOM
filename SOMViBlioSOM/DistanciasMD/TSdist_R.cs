using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using RDotNet;


namespace SOMViBlioSOM.DistanciaMD
{
  [Serializable]
  public class TSdist_R : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static TSdist_R instancia = null;

    private REngine R_engine = null;
    private Function dist_R_TSdist = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected TSdist_R()
    {
      NombreDistancia = "LPDistance";
      try
      {
        REngine.SetEnvironmentVariables();
        // There are several options to initialize the engine, but by default the following suffice:
        R_engine = REngine.GetInstance();
        R_engine.Initialize();

        var te = R_engine.Evaluate("library(TSdist)");

        dist_R_TSdist = R_engine.GetSymbol("LPDistance").AsFunction();

      }
      catch (Exception exd) { Console.WriteLine("Error while loading R engine \n \n" + exd.Message + "\n \n" + exd.StackTrace); }
    }

    public TSdist_R(string distance)
    {
      NombreDistancia = distance;
      try
      {
        REngine.SetEnvironmentVariables();
        // There are several options to initialize the engine, but by default the following suffice:
        R_engine = REngine.GetInstance();
        R_engine.Initialize();

        var te = R_engine.Evaluate("library(TSdist)");

        dist_R_TSdist = R_engine.GetSymbol(distance).AsFunction();

      }
      catch (Exception exd) { Console.WriteLine("Error while loading R engine \n \n" + exd.Message + "\n \n" + exd.StackTrace); }
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static TSdist_R Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new TSdist_R();
        return instancia;
      }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      if (instancia == null)
        instancia = new TSdist_R();
      return instancia;
    }

    public static DistanciaMD newInstance(string distance)
    {
      if (instancia == null)
        instancia = new TSdist_R(distance);
      return instancia;
    }

    /// <summary>
    /// Calcula la distancia Euclidiana entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      double tmp;
      var serie1 = R_engine.CreateNumericVector(_X_);
      var serie2 = R_engine.CreateNumericVector(_Y_);
      NumericVector distance;

      distance = dist_R_TSdist.Invoke(new SymbolicExpression[] { serie1, serie2 }).AsNumeric();

      var distr = distance.ToArray();
      tmp = distr[0];
      return tmp;
    }

    /// <summary>
    /// Calcula la distancia Euclidiana entre dos vectores de números flotantes considerando solamente las compoente
    /// definidas
    /// </summary>
    /// <param name="_X_">1er Vetor</param>
    /// <param name="_Y_">2do Vector</param>
    /// <param name="componentes">Componentes sobre las que se calcula la distancia</param>
    /// <returns></returns>
    public override double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      double tmp = 0;
      var s1 = new double[componentesDefinidas.Count];
      var s2 = new double[componentesDefinidas.Count];

      if (_X_.Length == _Y_.Length)
      {
        //Copiar subserie
        for (int i = 0; i < componentesDefinidas.Count; i++)
        {
          s1[i] = _X_[(int)componentesDefinidas[i]];
          s2[i] = _Y_[(int)componentesDefinidas[i]];
        }
        var serie1 = R_engine.CreateNumericVector(s1);
        var serie2 = R_engine.CreateNumericVector(s2);
        var distance = dist_R_TSdist.Invoke(new SymbolicExpression[] { serie1, serie2 }).AsNumeric();
        var distr = distance.ToArray();
        tmp = distr[0];
      }
      else
        return -1;

      return tmp;
    }

    #endregion
  }
}
