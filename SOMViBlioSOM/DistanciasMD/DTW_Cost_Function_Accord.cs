using System;
using System.Collections;
using NDtw;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Euclidiana.
  /// </summary>
  [Serializable]
  public class DTW_Cost_Function_ndtw : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static DTW_Cost_Function_ndtw instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected DTW_Cost_Function_ndtw()
    {
      NombreDistancia = "DTW_Cost_Function_ndtw";
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static DTW_Cost_Function_ndtw Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new DTW_Cost_Function_ndtw();
        return instancia;
      }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      if (instancia == null)
        instancia = new DTW_Cost_Function_ndtw();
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

      var dis = new Dtw(_X_, _Y_);
      tmp = dis.GetCost();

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
      double tmp = -1;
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
        var dis = new Dtw(s1, s2);
        tmp = dis.GetCost();
      }

      return tmp;
    }

    #endregion
  }
}
