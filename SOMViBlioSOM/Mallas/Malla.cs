using System;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento.Mallas
{
  /// <summary>
  /// Summary description for Malla.
  /// </summary>
  public abstract class Malla
  {
    #region variables globales

    /// <summary>
    /// Matriz simétrica con valores de las distancias entre todas las neuronas de la malla.
    /// </summary>
    /*
		*  d(neurona1, neurona1) = 0 | d(neurona1, neurona2)     | ... | d(neurona1, neuronaK)
		*  d(neurona2, neurona1)     | d(neurona2, neurona2) = 0 | ... | d(neurona2, neuronaK)
		*  .
		*  .
		*  .
		*  d(neuronaK, neurona1)     | d(neuronaK, neurona2)     | ... | d(neuronaK, neuronaK) = 0
		*/
    protected int[,] distancias;

    #endregion

    #region modificadores de acceso (propiedades)

    /// <value>Distancias acceso público de obtención para <c>this.distancias</c>.</value>
    /// <summary>
    /// <see cref="distancias"/>.
    /// </summary>
    public int[,] Distancias
    {
      get
      {
        return this.distancias;
      }
    }

    /// <value>[,] acceso público de obtención para el valor [_i_, _j_] en <c>this.distancias</c>.</value>
    public int this[int _i_, int _j_]
    {
      get
      {
        return this.distancias[_i_, _j_];
      }
    }

    #endregion

    #region métodos

    public abstract void InicializaDistancias(int _renglones_, int _columnas_);

    /// <summary>
    /// Recupera el valor más grande contenido en la tabla de distancias.
    /// </summary>
    /// <returns>Entero con la distancia máxima.</returns>
    public int DistanciaMax()
    {
      int aux, K;

      K = this.distancias.GetLength(0);
      aux = this.distancias[0, K - 1];

      for (int i = 0; i < K; i++)
        for (int j = i; j < K; j++)
          if (aux < this.distancias[i, j])
            aux = this.distancias[i, j];

      return aux;
    }

    #endregion
  }
}
