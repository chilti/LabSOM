using System;

namespace SOMViBlioSOM.Matrices
{
  /// <summary>
  /// Summary description for Matriz.
  /// </summary>
  public class Matriz
  {
    #region variables

    /// <summary>
    /// Vector bidimensional de números flotantes que representan una matriz numérica.
    /// </summary>
    private double[,] Datos;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_renglones_">Número de elementos a lo largo para la matriz.</param>
    /// <param name="_columnas_">Número de elementos a lo ancho para la matriz.</param>
    public Matriz(int _renglones_, int _columnas_)
    {
      this.Datos = new double[_renglones_, _columnas_];
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_longitud_">Número de elementos a lo largo y ancho para la matriz.</param>
    public Matriz(int _longitud_)
    {
      this.Datos = new double[_longitud_, _longitud_];
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datos_">Elementos numéricos que constituyen la matriz.</param>
    public Matriz(double[,] _datos_)
    {
      this.Datos = _datos_;
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datos_">Elementos numéricos que constituyen la matriz.</param>
    public Matriz(double[][] _datos_)
    {
      int columnas, renglones;

      columnas = _datos_[0].Length;
      renglones = _datos_.Length;
      this.Datos = new double[renglones, columnas];

      for (int i = 0; i < renglones; i++)
        for (int j = 0; j < columnas; j++)
          this.Datos[i, j] = _datos_[i][j];
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datos_">Elementos numéricos que constituyen la matriz de un renglón.</param>
    public Matriz(double[] _datos_)
    {
      int columnas;

      columnas = _datos_.Length;
      this.Datos = new double[1, columnas];

      for (int i = 0; i < columnas; i++)
        this.Datos[0, i] = _datos_[i];
    }

    #endregion

    #region propiedades

    /// <value>Columnas acceso público de obtención para el número de elementos a lo ancho que conforman la matriz.</value>
    public int Columnas
    {
      get
      {
        return this.Datos.GetLength(1);
      }
    }

    /// <value>EsCuadrada acceso público de obtención que indica si la matriz es cuadrada o no.</value>
    public bool EsCuadrada
    {
      get
      {
        return (this.Datos.GetLength(0) == this.Datos.GetLength(1));
      }
    }

    /// <value>EsSingular acceso público de obtención que indica si la matriz es singular o no.</value>
    public bool EsSingular
    {
      get
      {
        return ((int)this.Determinante() == 0);
      }
    }

    /// <value>Renglones acceso público de obtención para el número de elementos a lo largo que conforman la matriz.</value>
    public int Renglones
    {
      get
      {
        return this.Datos.GetLength(0);
      }
    }

    /// <value>[,] acceso público de obtención para el elemento en el renglón y columna señalados.</value>
    public double this[int _i_, int _j_]
    {
      get
      {
        return this.Datos[_i_, _j_];
      }
      set
      {
        this.Datos[_i_, _j_] = value;
      }
    }

    #endregion

    #region métodos (privados)

    private static void colsub(double[,] _a_, int _i_, int _j_, double _s_)
    {
      int c, r;

      c = _a_.GetLength(1);
      r = _a_.GetLength(0);

      for (int k = 0; k < r; k++)
        _a_[k, _i_] = _a_[k, _i_] - (_s_ * _a_[k, _j_]);
    }

    private static double det(double[,] _a_)
    {
      double resultado;
      double[,] aux;
      int i, r, c;

      resultado = 1;
      r = _a_.GetLength(0);
      c = _a_.GetLength(1);
      aux = new double[r, c];

      for (int p = 0; p < r; p++)
        for (int q = 0; q < c; q++)
          aux[p, q] = _a_[p, q];
      try
      {
        if (r != c)
          throw new System.Exception();
      }
      catch (Exception) { }
      try
      {
        if (r == 0)
          throw new System.Exception();
      }
      catch (Exception) { }
      if (r == 2)
        return ((_a_[0, 0] * _a_[1, 1]) - (_a_[0, 1] * _a_[1, 0]));
      if (_a_[0, 0] == 0)
      {
        i = 1;
        while (i < r)
        {
          if (_a_[i, 0] != 0)
          {
            Matriz.interrow(_a_, 0, i);
            resultado *= -1;
            break;
          }
          i++;
        }
      }
      if (_a_[0, 0] == 0)
        return 0;
      resultado *= _a_[0, 0];
      Matriz.rowdiv(_a_, 0, _a_[0, 0]);
      for (int p = 1, q = 0; p < r; p++, q = 0)
      {
        while (q < p)
        {
          Matriz.rowsub(_a_, p, q, _a_[p, q]);
          q++;
        }
        if (_a_[p, p] != 0)
        {
          resultado *= _a_[p, p];
          Matriz.rowdiv(_a_, p, _a_[p, p]);
        }
        if (_a_[p, p] == 0)
        {
          for (int j = p + 1; j < c; j++)
            if (_a_[p, j] != 0)
            {
              Matriz.colsub(_a_, p, j, -1);
              resultado *= _a_[p, p];
              Matriz.rowdiv(_a_, p, _a_[p, p]);
              break;
            }
        }
        if (_a_[p, p] == 0)
          return 0;
      }
      for (int p = 0; p < r; p++)
        for (int q = 0; q < c; q++)
          _a_[p, q] = aux[p, q];

      return resultado;
    }

    private static double[,] eyes(int _n_)
    {
      double[,] resultado;

      resultado = new double[_n_, _n_];

      for (int i = 0; i < _n_; i++)
        for (int j = 0; j < _n_; j++)
          resultado[i, j] = i == j ? 1 : 0;

      return resultado;
    }

    private static double[,] interrow(double[,] _a_, int _i_, int _j_)
    {
      double aux;
      int c;

      aux = 0.0;
      c = _a_.GetLength(1);

      for (int k = 0; k < c; k++)
      {
        aux = _a_[_i_, k];
        _a_[_i_, k] = _a_[_j_, k];
        _a_[_j_, k] = aux;
      }

      return _a_;
    }

    private static double[,] INV(double[,] _a_)
    {
      double d;
      double[,] resultado, aux;
      int c, i, q, r;

      d = 1;
      r = _a_.GetLength(0);
      c = _a_.GetLength(1);
      aux = new double[r, c];
      resultado = eyes(r);

      try
      {
        if (r != c)
          throw new System.Exception();
      }
      catch { }
      for (int p = 0; p < r; p++)
        for (q = 0; q < c; q++)
          aux[p, q] = _a_[p, q];
      if (_a_[0, 0] == 0)
      {
        i = 1;
        while (i < r)
        {
          if (_a_[i, 0] != 0)
          {
            Matriz.interrow(_a_, 0, i);
            Matriz.interrow(resultado, 0, i);
            d *= -1;
            break;
          }
          i++;
        }
      }
      d *= _a_[0, 0];
      Matriz.rowdiv(resultado, 0, _a_[0, 0]);
      Matriz.rowdiv(_a_, 0, _a_[0, 0]);
      for (int p = 1; p < r; p++)
      {
        q = 0;
        while (q < p)
        {
          Matriz.rowsub(resultado, p, q, _a_[p, q]);
          Matriz.rowsub(_a_, p, q, _a_[p, q]);
          q++;
        }
        if (_a_[p, p] != 0)
        {
          d *= _a_[p, p];
          Matriz.rowdiv(resultado, p, _a_[p, p]);
          Matriz.rowdiv(_a_, p, _a_[p, p]);
        }
        if (_a_[p, p] == 0)
        {
          for (int j = p + 1; j < c; j++)
            if (_a_[p, j] != 0)
            {
              for (int p1 = 0; p1 < r; p1++)
                for (q = 0; q < c; q++)
                  _a_[p1, q] = aux[p1, q];
              return inverse(aux);
            }
        }
      }
      for (int p = r - 1; p > 0; p--)
        for (q = p - 1; q >= 0; q--)
        {
          Matriz.rowsub(resultado, q, p, _a_[q, p]);
          Matriz.rowsub(_a_, q, p, _a_[q, p]);
        }
      for (int p = 0; p < r; p++)
        for (q = 0; q < c; q++)
          _a_[p, q] = resultado[p, q];

      return resultado;
    }

    private static double[,] inverse(double[,] _a_)
    {
      double d, ds;
      double[,] resultado, s;
      int c, r;

      r = _a_.GetLength(0);
      c = _a_.GetLength(1);
      d = det(_a_);
      resultado = new double[r, c];

      for (int i = 0; i < r; i++)
        for (int j = 0; j < c; j++)
          resultado[i, j] = 0;
      try
      {
        if (r != c)
          throw new System.Exception();
      }
      catch (Exception) { }
      try
      {
        if (d == 0)
          throw new System.Exception();
      }
      catch (Exception) { }
      for (int i = 0; i < r; i++)
        for (int j = 0; j < c; j++)
        {
          s = submat(_a_, i, j);
          ds = det(s);
          resultado[i, j] = Math.Pow(-1, i + j + 2) * ds / d;
        }
      resultado = transpose(resultado);

      return resultado;
    }

    private static void rowdiv(double[,] _a_, int _r_, double _s_)
    {
      int c;

      c = _a_.GetLength(1);

      for (int k = 0; k < c; k++)
        _a_[_r_, k] = _a_[_r_, k] / _s_;
    }

    private static void rowsub(double[,] _a_, int _i_, int _j_, double _s_)
    {
      int c;

      c = _a_.GetLength(1);

      for (int k = 0; k < c; k++)
        _a_[_i_, k] = _a_[_i_, k] - (_s_ * _a_[_j_, k]);
    }

    private static double[,] scalmul(double _escalar_, double[,] _A_)
    {
      double[,] resultado;
      int c, r;

      r = _A_.GetLength(0);
      c = _A_.GetLength(1);
      resultado = new double[r, c];

      for (int i = 0; i < r; i++)
        for (int j = 0; j < c; j++)
          resultado[i, j] = _escalar_ * _A_[i, j];

      return resultado;
    }

    private static double[,] submat(double[,] _a_, int _r_, int _c_)
    {
      int i, j, n;
      double[,] resultado;

      i = 0;
      n = _a_.GetLength(0);
      resultado = new double[n - 1, n - 1];

      for (int p = 0; p < n; p++)
      {
        j = 0;
        if (p != _r_)
        {
          for (int q = 0; q < n; q++)
            if (q != _c_)
            {
              resultado[i, j] = _a_[p, q];
              j++;
            }
          i++;
        }
      }

      return resultado;
    }

    private static double[,] transpose(double[,] _a_)
    {
      double[,] resultado;
      int c, r;

      r = _a_.GetLength(0);
      c = _a_.GetLength(1);
      resultado = new double[c, r];

      for (int i = 0; i < r; i++)
        for (int j = 0; j < c; j++)
          resultado[j, i] = _a_[i, j];

      return resultado;
    }

    #endregion

    #region métodos (públicos)

    /// <summary>
    /// Calcula la suma de dos matrices.
    /// </summary>
    /// <param name="_M1_">Primera matriz de operando.</param>
    /// <param name="_M2_">Segunda matriz de operando.</param>
    /// <returns>Matriz con la suma resultante.</returns>
    /// <exception>Si las dimensiones de ambas matrices no coinciden.</exception>
    public static Matriz operator +(Matriz _M1_, Matriz _M2_)
    {
      double[,] resultado;
      int c1, r1, c2, r2;

      c1 = _M1_.Datos.GetLength(1);
      r1 = _M1_.Datos.GetLength(0);
      c2 = _M2_.Datos.GetLength(1);
      r2 = _M2_.Datos.GetLength(0);

      if ((r1 != r2) || (c1 != c2))
        throw new System.Exception("Las dimensiones de las matrices no concuerdan.");

      resultado = new double[r1, c1];
      for (int i = 0; i < r1; i++)
        for (int j = 0; j < c1; j++)
          resultado[i, j] = _M1_.Datos[i, j] + _M2_.Datos[i, j];

      return new Matriz(resultado);
    }

    /// <summary>
    /// Calcula la resta de dos matrices.
    /// </summary>
    /// <param name="_M1_">Primera matriz de operando.</param>
    /// <param name="_M2_">Segunda matriz de operando.</param>
    /// <returns>Matriz con la resta resultante.</returns>
    /// <exception>Si las dimensiones de ambas matrices no coinciden.</exception>
    public static Matriz operator -(Matriz _M1_, Matriz _M2_)
    {
      double[,] resultado;
      int c1, r1, c2, r2;

      c1 = _M1_.Datos.GetLength(1);
      r1 = _M1_.Datos.GetLength(0);
      c2 = _M2_.Datos.GetLength(1);
      r2 = _M2_.Datos.GetLength(0);

      if ((r1 != r2) || (c1 != c2))
        throw new System.Exception("Las dimensiones de las matrices no concuerdan.");

      resultado = new double[r1, c1];
      for (int i = 0; i < r1; i++)
        for (int j = 0; j < c1; j++)
          resultado[i, j] = _M1_.Datos[i, j] - _M2_.Datos[i, j];

      return new Matriz(resultado);
    }

    /// <summary>
    /// Calcula la multiplicación de dos matrices.
    /// </summary>
    /// <param name="_M1_">Primera matriz de operando.</param>
    /// <param name="_M2_">Segunda matriz de operando.</param>
    /// <returns>Matriz con la multiplicación resultante.</returns>
    /// <exception>Si las dimensiones de ambas matrices no coinciden.</exception>
    public static Matriz operator *(Matriz _M1_, Matriz _M2_)
    {
      double[,] resultado;
      int c1, r1, c2, r2;

      c1 = _M1_.Datos.GetLength(1);
      r1 = _M1_.Datos.GetLength(0);
      c2 = _M2_.Datos.GetLength(1);
      r2 = _M2_.Datos.GetLength(0);

      if (c1 != r2)
        throw new System.Exception("Las dimensiones de las matrices no concuerdan.");

      resultado = new double[r1, c2];
      for (int i = 0; i < r1; i++)
        for (int j = 0; j < c2; j++)
          for (int k = 0; k < r2; k++)
            resultado[i, j] = resultado[i, j] + (_M1_.Datos[i, k] * _M2_.Datos[k, j]);

      return new Matriz(resultado);
    }

    /// <summary>
    /// Calcula la división de una matriz y su divisor.
    /// </summary>
    /// <param name="_i_">Operando divisor.</param>
    /// <param name="_M_">Matriz de operando.</param>
    /// <returns>Matriz con la división resultante.</returns>
    public static Matriz operator /(double _i_, Matriz _M_)
    {
      return new Matriz(scalmul(_i_, INV(_M_.Datos)));
    }

    /// <summary>
    /// Indica si dos matrices son iguales.
    /// </summary>
    /// <param name="_M1_">Primera matriz por comparar.</param>
    /// <param name="_M2_">Segunda matriz por comparar.</param>
    /// <returns>Verdadero si las matrices son idénticas, falso en otro caso.</returns>
    public static bool operator ==(Matriz _M1_, Matriz _M2_)
    {
      int c1, r1, c2, r2;

      c1 = _M1_.Datos.GetLength(1);
      r1 = _M1_.Datos.GetLength(0);
      c2 = _M2_.Datos.GetLength(1);
      r2 = _M2_.Datos.GetLength(0);

      if ((r1 != r2) || (c1 != c2))
        return false;
      else
        for (int i = 0; i < r1; i++)
          for (int j = 0; j < c1; j++)
            if (_M1_.Datos[i, j] != _M2_.Datos[i, j])
              return false;

      return true;
    }

    /// <summary>
    /// Indica si dos matrices son distintas.
    /// </summary>
    /// <param name="_M1_">Primera matriz por comparar.</param>
    /// <param name="_M2_">Segunda matriz por comparar.</param>
    /// <returns>Verdadero si las matrices son distintas, falso en otro caso.</returns>
    public static bool operator !=(Matriz _M1_, Matriz _M2_)
    {
      return !(_M1_ == _M2_);
    }

    /// <summary>
    /// Obtiene una matriz cuadrada inicializada en ceros.
    /// </summary>
    /// <param name="_longitud_">Número de elementos a lo largo y ancho.</param>
    /// <returns>Matriz resultante.</returns>
    public static Matriz Ceros(int _longitud_)
    {
      return new Matriz(new double[_longitud_, _longitud_]);
    }

    /// <summary>
    /// Obtiene una matriz no cuadrada inicializada en ceros.
    /// </summary>
    /// <param name="_renglones_">Número de elementos a lo largo.</param>
    /// <param name="_columnas_">Número de elementos a lo ancho.</param>
    /// <returns>Matriz resultante.</returns>
    public static Matriz Ceros(int _renglones_, int _columnas_)
    {
      return new Matriz(new double[_renglones_, _columnas_]);
    }

    /// <summary>
    /// Calcula el determinante de la matriz que invoca.
    /// </summary>
    /// <returns>Número flotante con el valor del determinante.</returns>
    /// <exception>Si la matriz no es cuadrada.</exception>
    public double Determinante()
    {
      if (this.EsCuadrada)
        return det(this.Datos);
      else
        throw new System.Exception("No se puede calcular el determinante de una matriz no cuadrada.");
    }

    /// <summary>
    /// Indica si un objeto es matriz e igual a la que invoca.
    /// </summary>
    /// <param name="_objeto_">Objeto por verificar y comparar.</param>
    /// <returns>Verdadero si el objeto es matriz e idéntico, falso en otro caso.</returns>
    public override bool Equals(object _objeto_)
    {
      if (!(_objeto_ is Matriz))
        return false;
      return this == (Matriz)_objeto_;
    }

    public override int GetHashCode()
    {
      return -1;
    }

    /// <summary>
    /// Calcula la inversa de la matriz que invoca.
    /// </summary>
    /// <returns>Matriz con la inversa resultante.</returns>
    /// <exception>Si la matriz no es cuadrada o singular.</exception>
    public Matriz Inversa()
    {
      if ((this.EsCuadrada) && (!this.EsSingular))
        return new Matriz(INV(this.Datos));
      else
        throw new System.Exception("No se puede calcular la inversa de una matriz no cuadrada o singular.");
    }

    /// <summary>
    /// Calcula la multiplicación por escalar de la matriz que invoca.
    /// </summary>
    /// <param name="_i_">Valor del escalar.</param>
    /// <returns>Matriz con la multiplicación resultante.</returns>
    public Matriz PorEscalar(double _i_)
    {
      return new Matriz(scalmul(_i_, this.Datos));
    }

    /// <summary>
    /// Calcula la transpuesta de la matriz que invoca.
    /// </summary>
    /// <returns>Matriz con la transpuesta resultante.</returns>
    public Matriz Transpuesta()
    {
      return new Matriz(transpose(this.Datos));
    }

    /// <summary>
    /// Calcula la traza de la matriz que invoca.
    /// </summary>
    /// <returns>Número flotante con el valor de la traza.</returns>
    /// <exception>Si la matriz no es cuadrada.</exception>
    public double Traza()
    {
      double traza;
      int renglones;

      traza = 0.0;
      renglones = this.Datos.GetLength(0);

      if (this.EsCuadrada)
        for (int i = 0; i < renglones; i++)
          traza += this.Datos[i, i];
      else
        throw new System.Exception("No se puede calcular la traza de una matriz no cuadrada.");

      return traza;
    }

    #endregion
  }
}
