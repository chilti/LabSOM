using System;
using SOMViBlioSOM.Matrices;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Mahalanobis.
  /// </summary>
  [Serializable]
  public class Mahalanobis : DistanciaMD
  {
    #region variables

    /// <summary>
    /// Matriz de apoyo necesario para el cálculo de la distancia Mahalanobis.
    /// </summary>
    private Matriz m;

    #endregion

    #region propiedades

    /// <value>M acceso público de obtención para <c>this.m</c>.</value>
    /// <summary>
    /// <see cref="m"/>.
    /// </summary>
    public Matriz M
    {
      get
      {
        return this.m;
      }
      set
      {
        this.m = value;
      }
    }

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>                                                
    public Mahalanobis(Matriz _m_)
    {
      this.m = _m_;
      NombreDistancia = "Mahalanobis";
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      return new Mahalanobis(M);
    }
    /// <summary>
    /// Calcula la distancia Mahalanobis entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Mahalanobis obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      Matriz x, y, aux;

      x = new Matriz(_X_);
      y = new Matriz(_Y_);
      aux = x - y;

      return ((aux * this.m) * aux.Transpuesta())[0, 0];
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


      return tmp;
    }


    #endregion

  }
}
