using System;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for SeparacionAngular.
  /// </summary>
  [Serializable]
  public class SeparacionAngular : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static SeparacionAngular instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected SeparacionAngular()
    {
      NombreDistancia = "SeparacionAngular";
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static SeparacionAngular Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new SeparacionAngular();
        return instancia;
      }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      return new SeparacionAngular();
    }

    /// <summary>
    /// Calcula la distancia Separación Angular entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Separación Angular obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      double tmp1, tmp2, tmp3;
      int longitud;

      longitud = _X_.Length;
      tmp1 = tmp2 = tmp3 = 0;

      if (longitud == _Y_.Length)
      {
        for (int i = 0; i < longitud; i++)
          tmp1 += _X_[i] * _Y_[i];
        for (int i = 0; i < longitud; i++)
          tmp2 += Math.Pow(_X_[i], 2);
        for (int i = 0; i < longitud; i++)
          tmp3 += Math.Pow(_Y_[i], 2);
      }
      else
        return -1;
      return (1 - tmp1 / (Math.Sqrt(tmp2 * tmp3))) / 2;

    }

    /// <summary>
    /// Calcula la separacion angular entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_"></param>
    /// <param name="_Y_"></param>
    /// <param name="componentesDefinidas">Componentes que se consideran en el calculo de la distancia</param>
    /// <returns></returns>
    public override double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      double tmp1, tmp2, tmp3;
      tmp1 = tmp2 = tmp3 = 0;

      if (_X_.Length == _Y_.Length)
      {
        for (int i = 0; i < componentesDefinidas.Count; i++)
        {
          tmp1 += _X_[(int)componentesDefinidas[i]] * _Y_[(int)componentesDefinidas[i]];
          tmp2 += Math.Pow(_X_[(int)componentesDefinidas[i]], 2);
          tmp3 += Math.Pow(_Y_[(int)componentesDefinidas[i]], 2);
        }
      }
      else
        return -1;
      return (1 - tmp1 / (Math.Sqrt(tmp2 * tmp3))) / 2;


    }

    #endregion
  }
}

