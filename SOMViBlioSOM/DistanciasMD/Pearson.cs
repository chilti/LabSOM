using System;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Pearson.
  /// </summary>
  [Serializable]
  public class Pearson : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static Pearson instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected Pearson()
    {
      NombreDistancia = "Pearson";
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static Pearson Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new Pearson();
        return instancia;
      }
    }

    #endregion

    #region métodos (privados)

    /// <summary>
    /// Calcula el promedio de los valores contenidos en un vector.        
    /// </summary>
    /// <param name="_X_">Vector de números flotantes.</param>        
    /// <returns>Flotante con el resultado del promedio.</returns>
    private static double Promedio(double[] _X_)
    {
      double tmp;
      int longitud;

      longitud = _X_.Length;
      tmp = 0;

      for (int i = 0; i < longitud; i++)
        tmp += _X_[i];

      return tmp / longitud;
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      return new Pearson();
    }

    /// <summary>
    /// Calcula la distancia Pearson entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Pearson obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      double tmp1, tmp2, tmp3, promedioX, promedioY;
      int longitud;

      longitud = _X_.Length;
      tmp1 = tmp2 = tmp3 = 0;
      promedioX = Promedio(_X_);
      promedioY = Promedio(_Y_);

      if (longitud == _Y_.Length)
      {
        ///
        for (int i = 0; i < longitud; i++)
        {
          double XminusPromX = _X_[i] - promedioX;
          double YminusPromY = _Y_[i] - promedioY;
          tmp1 += XminusPromX * YminusPromY;
          tmp2 += Math.Pow(XminusPromX, 2);
          tmp3 += Math.Pow(YminusPromY, 2);
        }
      }
      else
        return -1;

      return (1 - tmp1 / Math.Sqrt(tmp2 * tmp3)) / 2;
    }

    /// <summary>
    /// Calcula la distancia Pearson entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_"></param>
    /// <param name="_Y_"></param>
    /// <param name="componentesDefinidas">Componentes que se consideran en el calculo de la distancia</param>
    /// <returns></returns>
    public override double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      double tmp1, tmp2, tmp3, promedioX, promedioY;

      tmp1 = tmp2 = tmp3 = promedioX = promedioY = 0;

      if (_X_.Length == _Y_.Length)
      {    //Calcular proomedios
        for (int i = 0; i < componentesDefinidas.Count; i++)
        {
          promedioX += _X_[(int)componentesDefinidas[i]];
          promedioY += _Y_[(int)componentesDefinidas[i]];
        }
        promedioX = promedioX / componentesDefinidas.Count;
        promedioY = promedioY / componentesDefinidas.Count;

        for (int i = 0; i < componentesDefinidas.Count; i++)
        {
          double XminusPromX = _X_[(int)componentesDefinidas[i]] - promedioX;
          double YminusPromY = _Y_[(int)componentesDefinidas[i]] - promedioY;

          tmp1 += XminusPromX * YminusPromY;
          tmp2 += Math.Pow(XminusPromX, 2);
          tmp3 += Math.Pow(YminusPromY, 2);
        }
      }
      else
        return -1;

      return (1 - tmp1 / Math.Sqrt(tmp2 * tmp3)) / 2;
    }

    #endregion
  }
}

