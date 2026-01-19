using System;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Euclidiana.
  /// </summary>
  [Serializable]
  public class Ranking : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static Ranking instancia = null;
    public double[] weights = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected Ranking()
    {
      NombreDistancia = "Ranking";
      weights = new double[] { 0.20, 0.025, 0.075, 0.34, 0.36 };

    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static Ranking Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new Ranking();
        return instancia;
      }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      if (instancia == null)
        instancia = new Ranking();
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
      double tmp2;
      int longitud;

      longitud = _X_.Length;
      tmp = 0;
      tmp2 = 0;

      if (longitud == _Y_.Length && weights != null)
        for (int i = 0; i < longitud; i++)
        {
          tmp += _X_[i] * weights[i];
          tmp2 += _Y_[i] * weights[i];
        }
      else
        return -1;
      return Math.Abs(tmp - tmp2);
    }

    /// <summary>
    /// No implementada
    /// </summary>
    /// <param name="_X_">1er Vetor</param>
    /// <param name="_Y_">2do Vector</param>
    /// <param name="componentes">Componentes sobre las que se calcula la distancia</param>
    /// <returns></returns>
    public override double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      double tmp = -1;

      //No implementada

      return Math.Sqrt(tmp);
    }

    public double norm(double[] _X_)
    {
      double result = 0;
      int longitud = _X_.Length;
      for (int i = 0; i < longitud; i++)
      {
        result += _X_[i] * weights[i];

      }
      return result;
    }

    #endregion
  }
}