using System;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento.Vecindades
{
  /// <summary>
  /// Summary description for Vecindad.
  /// </summary>
  public abstract class Vecindad
  {
    #region variables globales

    /// <summary>
    /// Tabla de valores de todas las posibles vecindades que se utilizan durante un entrenamiento.
    /// </summary>
    /*
		 * iteración A | iteración B | ... | iteración Z (referencias de columnas)
		 * valor	   | valor		 | ... | valor       -> distancia == 0 en el renglón 0
		 * valor	   | valor		 | ... | valor       -> distancia == 1 en el renglón 1
		 * valor	   | valor		 | ... | valor       -> distancia == 2 en el renglón 2
		 * .
		 * .
		 * .
		 * valor	   | valor		 | ... | valor       -> distancia == MAX en el último renglón
		 */
    protected double[,] vecindades;

    #endregion

    #region modificadores de acceso (propiedades)

    /// <value>Vecindades acceso público de obtención para <c>this.vecindades</c>.</value>
    /// <summary>
    /// <see cref="vecindades"/>.
    /// </summary>
    public double[,] Vecindades
    {
      get
      {
        return this.vecindades;
      }
    }

    /// <value>[,] acceso público de obtención para el valor [_i_, _j_] en <c>this.vecindades</c>.</value>
    public double this[int _i_, int _j_]
    {
      get
      {
        return this.vecindades[_i_, _j_];
      }
    }

    #endregion

    #region métodos

    public abstract void InicializaVecindades(int _dMax_, int _iteraciones_);

    public abstract void InicializaVecindades(int _dMax_, int _iteracionInicial_, int _iteracionFinal_);

    protected abstract double FactorAprendizaje(int _iteracion_, int _iteraciones_);

    /// <summary>
    /// Calcula la función vecindad.
    /// </summary>
    /// <param name="_distancia_">Distancia por analizar.</param>
    /// <param name="_radioVecindad_">Radio de vecindad por considerar.</param>
    protected double FuncionVecindad(int _distancia_, double _radioVecindad_)
    {
      double h;

      h = Math.Exp((-Math.Pow((double)_distancia_, 2)) / (2.0 * Math.Pow(_radioVecindad_, 2)));

      return double.IsNaN(h) ? 0.0f : h;
    }

    /// <summary>
    /// Calcula el radio de vecindad.
    /// </summary>
    /// <param name="_iteracion_">Número de iteración por analizar.</param>
    /// <param name="_iteraciones_">Número de iteraciones totales.</param>
    /// <param name="_radio_">Radio máximo a considerar.</param>
    protected double RadioVecindad(int _iteracion_, int _iteraciones_, double _radio_)
    {
      double result = (-_radio_ * ((_iteracion_ - 1.0) / (_iteraciones_ - 1.0))) + _radio_;
      //JL - No permitir que la sigma decresca a menos de 1. 26-06-08. Este puede ser un parametro
      //que establezca el usuariop
      return (result < 1) ? 1 : result;
    }

    #endregion
  }
}

