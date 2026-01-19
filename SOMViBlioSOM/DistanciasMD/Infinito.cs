using System;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Euclidiana.
  /// </summary>
  [Serializable]
  public class Infinito : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static Infinito instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected Infinito()
    {
      NombreDistancia = "Infinito";
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static Infinito Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new Infinito();
        return instancia;
      }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      return new Infinito();
    }

    /// <summary>
    /// Calcula la distancia infinito entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      double tmp;
      int longitud;

      longitud = _X_.Length;
      tmp = 0;

      if (longitud == _Y_.Length)
        for (int i = 0; i < longitud; i++)
        {
          double val = Math.Abs(_X_[i] - _Y_[i]);
          tmp = val > tmp ? val : tmp;
        }
      else
        return -1;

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

      if (_X_.Length == _Y_.Length)
        for (int i = 0; i < componentesDefinidas.Count; i++)
        {
          double val = Math.Abs(_X_[(int)componentesDefinidas[i]] - _Y_[(int)componentesDefinidas[i]]);
          tmp = val > tmp ? val : tmp;
        }
      else
        return -1;

      return tmp;
    }

    #endregion
  }
}
