#region créditos
/* 
 * Mary Carmen Trejo Avila.
 * Creado el 19 julio 2006.
 */
#endregion créditos

#region paquetes

using System;
//using System.Collections.Generic;
using System.Text;

#endregion paquetes

namespace SOM.NET.somMary
{
  /// <summary>
  /// Clase que contiene la implementación de distintas métricas matemáticas de distancias para vectores de elementos numéricos.
  /// </summary>
  public class Distancia
  {
    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public Distancia()
    {
    }

    #endregion constructores

    #region métodos / funciones

    public static double Euclideana(double[] X, double[] Y)
    {
      double tmp;
      int longitud;

      longitud = X.Length;
      tmp = 0;

      if (longitud == Y.Length)
        for (int i = 0; i < longitud; i++)
          tmp += Math.Pow(X[i] - Y[i], 2);
      else
        return -1;

      return Math.Sqrt(tmp);
    }

    public static double Canberra(double[] X, double[] Y)
    {
      double tmp;
      int longitud;

      longitud = X.Length;
      tmp = 0;

      if (longitud == Y.Length)
        for (int i = 0; i < longitud; i++)
          tmp += Math.Abs(X[i] - Y[i]) / (Math.Abs(X[i]) + Math.Abs(Y[i]));
      else
        return -1;

      return tmp;
    }

    public static double Manhattan(double[] X, double[] Y)
    {
      double tmp;
      int longitud;

      longitud = X.Length;
      tmp = 0;

      if (longitud == Y.Length)
        for (int i = 0; i < longitud; i++)
          tmp += Math.Abs(X[i] - Y[i]);
      else
        return -1;

      return tmp;
    }

    public static double Minkowski(double[] X, double[] Y, int r)
    {
      double tmp;
      int longitud;

      longitud = X.Length;
      tmp = 0;

      if (longitud == Y.Length)
        for (int i = 0; i < longitud; i++)
          tmp += Math.Pow(Math.Abs(X[i] - Y[i]), r);
      else
        return -1;

      return Math.Pow(tmp, 1 / r);
    }

    public static double Pearson(double[] X, double[] Y)
    {
      double tmp1, tmp2, tmp3, promedioX, promedioY;
      int longitud;

      longitud = X.Length;
      tmp1 = tmp2 = tmp3 = 0;
      promedioX = promedio(X);
      promedioY = promedio(Y);

      if (longitud == Y.Length)
      {
        for (int i = 0; i < longitud; i++)
          tmp1 += (X[i] - promedioX) * (Y[i] - promedioY);
        for (int i = 0; i < longitud; i++)
          tmp2 += Math.Pow(X[i] - promedioX, 2);
        for (int i = 0; i < longitud; i++)
          tmp3 += Math.Pow(Y[i] - promedioY, 2);
      }
      else
        return -1;

      return (1 - tmp1 / Math.Sqrt(tmp2 * tmp3)) / 2;
    }

    public static double SeparacionAngular(double[] X, double[] Y)
    {
      double tmp1, tmp2, tmp3;
      int longitud;

      longitud = X.Length;
      tmp1 = tmp2 = tmp3 = 0;

      if (longitud == Y.Length)
      {
        for (int i = 0; i < longitud; i++)
          tmp1 += X[i] * Y[i];
        for (int i = 0; i < longitud; i++)
          tmp2 += Math.Pow(X[i], 2);
        for (int i = 0; i < longitud; i++)
          tmp3 += Math.Pow(Y[i], 2);
      }
      else
        return -1;

      return (1 - tmp1 / (Math.Sqrt(tmp2 * tmp3))) / 2;
    }

    #endregion métodos / funciones

    #region métodos / funciones (privadas)

    private static double promedio(double[] X)
    {
      double tmp;
      int longitud;

      longitud = X.Length;
      tmp = 0;

      for (int i = 0; i < longitud; i++)
        tmp += X[i];

      return tmp / longitud;
    }

    #endregion métodos / funciones (privadas)
  }
}