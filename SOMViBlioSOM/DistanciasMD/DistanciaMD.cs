using System;
using System.Collections;
namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for DistanciaMD.
  /// </summary>
  /// 
  [Serializable]
  public abstract class DistanciaMD
  {
    #region métodos
    /// <summary>
    /// Nombre de la distancia
    /// </summary>
    private string nombre;
    /// <summary>
    /// Método que calcula la distancia
    /// </summary>
    /// <param name="_X_">Primer vector</param>
    /// <param name="_Y_">Segundo Vector</param>
    /// <returns>La distancia entre los vectores</returns>
		public abstract double Calcula(double[] _X_, double[] _Y_);
    /// <summary>
    /// Método que calcula la distancia
    /// </summary>
    /// <param name="_X_">Primer vector</param>
    /// <param name="_Y_">Segundo Vector</param>
    /// <param name="componentesDefinidas">Componentes que se consideran en el calculo de la distancia</param>
    /// <returns>La distancia entre los vectores</returns>
    public abstract double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas);

    public abstract DistanciaMD newInstance();

    public string NombreDistancia
    {
      get { return nombre; }
      set { nombre = value; }
    }

    #endregion
  }
}
