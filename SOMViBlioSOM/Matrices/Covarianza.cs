using System;

namespace SOMViBlioSOM.Matrices
{
  /// <summary>
  /// Summary description for Covarianza.
  /// </summary>
  public class Covarianza
  {
    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static Covarianza instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected Covarianza()
    {
    }

    #endregion

    #region propiedades

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static Covarianza Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new Covarianza();
        return instancia;
      }
    }

    #endregion

    #region métodos (públicos)

    /// <summary>
    /// Calcula la matriz de Covarianza asociada a los datos proporcionados.
    /// </summary>
    /// <param name="_datos_">Conjunto de vectores de números flotantes.</param>
    /// <param name="_esperado_">Vector de número flotante con los valores esperados.</param>
    /// <returns>Matriz con el cálculo resultante, null en caso de error.</returns>
    public Matriz Calcula(double[][] _datos_, double[] _esperado_)
    {
      int D, N;
      Matriz Xi, E, diferencia, covarianza;

      D = _datos_[0].Length;
      N = _datos_.Length;
      E = new Matriz(_esperado_);
      Xi = new Matriz(1, D);
      covarianza = new Matriz(D);

      try
      {
        for (int i = 0; i < N; i++)
        {
          for (int j = 0; j < D; j++)
            Xi[0, j] = _datos_[i][j];
          diferencia = Xi - E;
          covarianza += (diferencia.Transpuesta() * diferencia);
        }
        covarianza = covarianza.PorEscalar(1 / (N - 1));
      }
      catch (Exception)
      {
        return null;
      }

      return covarianza;
    }

    #endregion
  }
}
