using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOM.util
{
  [Serializable]
  public class MinMaxScaler : Scaler
  {


    private double[][] X;

    /// <summary>
    /// Mínimo de cada componente
    /// </summary>
    private double[] minComp;
    /// <summary>
    /// Máximo de cada componente
    /// </summary>
    public double[] maxComp;
    private double[] sumComp;
    private double[] difMaxMin;
    public string name = "MinMaxScaler";
    private static MinMaxScaler instance = null;

    public static MinMaxScaler Instance
    {
      get
      {
        if (instance == null)
          instance = new MinMaxScaler();
        return instance;
      }
    }
    public double[][] getMinAndMaxValues()
    {
      double[][] result = new double[2][];
      result[0] = minComp;
      result[1] = maxComp;
      return result;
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
      findMinMax();


      //Escalar en paralelo las componentes. 
      Parallel.For(0, X[0].Length, j =>
      {
        if (minComp[j] != maxComp[j])
        {
          difMaxMin[j] = maxComp[j] - minComp[j];
          for (int i = 0; i < X.Length; i++)
          {
            normalizedTemp[i][j] = (X[i][j] - minComp[j]) / (difMaxMin[j]);
          }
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
        denormalizedTemp[i] = (Xp[i] * difMaxMin[i]) + minComp[i]; ;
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

      //Escalar en paralelo las componentes. 
      Parallel.For(0, W[0].Length, j =>
      {
        if (minComp[noComponente] != maxComp[noComponente])
        {
          difMaxMin[noComponente] = maxComp[noComponente] - minComp[noComponente];
          for (int i = 0; i < W.Length; i++)
          {
            normalizedTemp[i][j] = W[i][j] * (difMaxMin[noComponente]);
            normalizedTemp[i][j] = normalizedTemp[i][j] + minComp[noComponente];
          }
        }
      });
      return normalizedTemp;
    }

    private void findMinMax()
    {
      minComp = new double[X[0].Length];
      maxComp = new double[X[0].Length];
      difMaxMin = new double[X[0].Length];

      for (int j = 0; j < X[0].Length; j++)
      {
        minComp[j] = double.MaxValue;
        maxComp[j] = double.MinValue;
      }
      //Buscar en paralelo el mínimo y el máximo de cada componente
      Parallel.For(0, X[0].Length, j =>
      {
        for (int i = 0; i < X.Length; i++)
        {
          if (X[i][j] < minComp[j])
            minComp[j] = X[i][j];
          if (X[i][j] > maxComp[j])
            maxComp[j] = X[i][j];
        }

      });

    }
  }
}
