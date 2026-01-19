using System;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento.Vecindades
{
  /// <summary>
  /// Summary description for VecindadSigmoidal.
  /// </summary>
  public class VecindadSigmoidal : Vecindad
  {
    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public VecindadSigmoidal()
    {
    }

    #endregion

    #region métodos

    /// <summary>
    /// Inicializa los valores de las vecindades aplicando una función lineal.
    /// </summary>
    /// <param name="_dMax_">Distancia máxima que se considera para el cálculo de la tabla.</param>
    /// <param name="_iteraciones_">Número de iteraciones que se consideran para el cálculo de la tabla.</param>
    public override void InicializaVecindades(int _dMax_, int _iteraciones_)
    {
      this.vecindades = new double[_dMax_ + 1, _iteraciones_];

      for (int i = 0; i <= _dMax_; i++)
        for (int j = 1; j <= _iteraciones_; j++)
          this.vecindades[i, j - 1] = this.FuncionVecindad(i, this.RadioVecindad(j, _iteraciones_, _dMax_ / 2)) * this.FactorAprendizaje(j, _iteraciones_);
    }

    /// <summary>
    /// Inicializa los valores de las vecindades aplicando una función lineal.
    /// </summary>
    /// <param name="_dMax_">Distancia máxima que se considera para el cálculo de la tabla.</param>
    /// /// <param name="_iteracionInicial_">Número de iteración a partir de la cual se realiza el cálculo.</param>
    /// /// <param name="_iteracionFinal_">Número de iteración hasta la cual se realiza el cálculo.</param>
    public override void InicializaVecindades(int _dMax_, int _iteracionInicial_, int _iteracionFinal_)
    {
      int iteraciones;

      iteraciones = _iteracionFinal_ - _iteracionInicial_;

      this.vecindades = new double[_dMax_ + 1, iteraciones];

      for (int i = 0; i <= _dMax_; i++)
        for (int j = 0; j < iteraciones; j++)
          this.vecindades[i, j] = this.FuncionVecindad(i, this.RadioVecindad(j + _iteracionInicial_, _iteracionFinal_, _dMax_ / 2)) * this.FactorAprendizaje(j + _iteracionInicial_, _iteracionFinal_);
    }

    /// <summary>
    /// Calcula el factor de aprendizaje de manera sigmoidal.
    /// </summary>
    /// <param name="_iteracion_">Número de iteración por analizar.</param>
    /// <param name="_iteraciones_">Número de iteraciones totales.</param>
    protected override double FactorAprendizaje(int _iteracion_, int _iteraciones_)
    {
      double factor;

      //factor = 0.95 * (1.0 - (double)(1.0 / (1.0 + Math.Exp(((-1.0) * _iteracion_) + (_iteraciones_ * (0.875))))));
      // JL - 26-06-08 Cambie el factor de aprendizaje, el anterior es el comentado
      factor = 0.95 * (Math.Exp(-_iteracion_ / (0.2 * _iteraciones_)));

      return double.IsNaN(factor) ? 0.0f : factor;
    }

    #endregion
  }
}
