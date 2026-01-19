using System;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Minkowski.
  /// </summary>
  [Serializable]
  public class Minkowski : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Indica el valor de peso con el cual se normaliza al momento de calcular la distancia.
    /// </summary>
    private int r = 1;
    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static Minkowski instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected Minkowski()
    {
      NombreDistancia = "Minkowski";
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static Minkowski Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new Minkowski();
        return instancia;
      }
    }

    /// <value>R acceso público de obtención para <c>r</c>.</value>
    /// <summary>
    /// <see cref="r"/>.
    /// </summary>
    public int R
    {
      get
      {
        return this.r;
      }
      set
      {
        this.r = value;
      }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      return new Minkowski();
    }

    /// <summary>
    /// Calcula la distancia Minkowski entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Minkowski obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      double tmp;
      int longitud;

      longitud = _X_.Length;
      tmp = 0;

      if (longitud == _Y_.Length)
        for (int i = 0; i < longitud; i++)
          tmp += Math.Pow(Math.Abs(_X_[i] - _Y_[i]), this.r);
      else
        return -1;

      return Math.Pow(tmp, 1 / this.r);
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
          tmp += Math.Pow(Math.Abs(_X_[(int)componentesDefinidas[i]] - _Y_[(int)componentesDefinidas[i]]), this.r);
      else
        return -1;

      return Math.Pow(tmp, 1 / this.r);
    }

    #endregion
  }
}
