using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOM.util
{
  [Serializable]
  public class StandardizeScaler : Scaler
  {


    private double[][] X;

    public string name = "StandardizeScaler";
    private static StandardizeScaler instance = null;


    private double[] desviacionEstandar;
    public double[] media = null;

    public static StandardizeScaler Instance
    {
      get
      {
        if (instance == null)
          instance = new StandardizeScaler();
        return instance;
      }
    }

    /// <summary>
    /// Scale by deviding by diference betwen max and min
    /// </summary>
    /// <param name="Xp"></param>
    /// <returns></returns>
    public override double[][] Scale(double[][] Xp)
    {
      double[][] normalizedTemp = cloneOneByOne(Xp);
      X = Xp;

      media = new double[X[0].Length];
      desviacionEstandar = new double[X[0].Length];

      calculateMediaStandarDe(false);

      Parallel.For(0, X[0].Length, j =>
      {
        for (int i = 0; i < X.Length; i++)
        {
          normalizedTemp[i][j] = (X[i][j] - media[j]) / desviacionEstandar[j];
        }
      });

      return normalizedTemp;
    }

    public double[] deScale(double[] Xp)
    {
      double[] denormalizedTemp = cloneOneByOne(Xp);
      //Escalar en paralelo las componentes. 
      for (int i = 0; i < Xp.Length; i++)
      {
        denormalizedTemp[i] = (Xp[i] * desviacionEstandar[i]) + media[i]; ;
      }
      return denormalizedTemp;
    }

    /// <summary>
    /// Revert Scaling
    /// </summary>
    /// <param name="W"></param>
    /// <param name="noComponente"></param>
    /// <returns></returns>
    public override double[][] Inverse_scale(double[][] W, int noComponente)
    {
      double[][] normalizedTemp = cloneOneByOne(W);

      Parallel.For(0, W[0].Length, j =>
      {
        for (int i = 0; i < W.Length; i++)
        {
          normalizedTemp[i][j] = W[i][j] * desviacionEstandar[noComponente];
          normalizedTemp[i][j] = normalizedTemp[i][j] + media[noComponente];
        }
      });

      return normalizedTemp;
    }


    private void calculateMediaStandarDe(bool bessel)
    {
      Parallel.For(0, X[0].Length, j =>
      {
        media[j] = 0;
        for (int i = 0; i < X.Length; i++)
        {
          media[j] += X[i][j];
        }
        media[j] /= X.Length;

        desviacionEstandar[j] = 0;
        for (int i = 0; i < X.Length; i++)
        {
          desviacionEstandar[j] += Math.Pow(X[i][j] - media[j], 2);
        }
        if (bessel)
          desviacionEstandar[j] = Math.Sqrt(desviacionEstandar[j] / (X.Length - 1));
        else
          desviacionEstandar[j] = Math.Sqrt(desviacionEstandar[j] / X.Length);

      });

      double medila = media[0];
    }


  }
}
