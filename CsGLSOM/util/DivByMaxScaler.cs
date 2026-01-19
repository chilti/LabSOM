using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOM.util
{
  [Serializable]
  public class DivByMaxScaler : Scaler
  {
    private double[][] X;

    /// <summary>
    /// Máximo de cada componente
    /// </summary>
    public double[] maxComp = null;
    public string name = "DivByMaxScaler";
    private static DivByMaxScaler instance = null;

    public static DivByMaxScaler Instance
    {
      get
      {
        if (instance == null)
          instance = new DivByMaxScaler();
        return instance;
      }
    }

    public override double[][] Scale(double[][] Xp)
    {
      double[][] normalizedTemp = cloneOneByOne(Xp);
      X = Xp;
      findMax();
      //Escalar en paralelo las componentes. 
      Parallel.For(0, X[0].Length, j =>
      {

        for (int i = 0; i < X.Length; i++)
        {
          normalizedTemp[i][j] = X[i][j] / maxComp[j];
        }

      });
      return normalizedTemp;
    }

    public double[][] Scale(double[][] Xp, double[] maxs)
    {
      double[][] normalizedTemp = cloneOneByOne(Xp);
      X = Xp;
      maxComp = maxs;
      //Escalar en paralelo las componentes. 
      Parallel.For(0, X[0].Length, j =>
      {

        for (int i = 0; i < X.Length; i++)
        {
          normalizedTemp[i][j] = X[i][j] / maxComp[j];
        }

      });
      return normalizedTemp;
    }

    public double[][] deScale(double[][] Xp)
    {
      double[][] denormalizedTemp = cloneOneByOne(Xp);
      //Escalar en paralelo las componentes. 
      Parallel.For(0, X[0].Length, j =>
      {
        for (int i = 0; i < X.Length; i++)
        {
          denormalizedTemp[i][j] = X[i][j] * maxComp[j];
        }
      });
      return denormalizedTemp;
    }

   
    public double[] deScale(double[] Xp)
    {
      double[] denormalizedTemp = cloneOneByOne(Xp);
      //Escalar en paralelo las componentes. 

      for (int i = 0; i < Xp.Length; i++)
      {
        denormalizedTemp[i] = Xp[i] * maxComp[i];
      }     
      return denormalizedTemp;
    }

    public override double[][] Inverse_scale(double[][] W, int noComponente)
    {
      double[][] normalizedTemp = cloneOneByOne(W);
      //Escalar en paralelo las componentes. 
      for (int j = 0; j < W[0].Length; j++)
      {
        for (int i = 0; i < W.Length; i++)
        {
          normalizedTemp[i][j] = W[i][j] * maxComp[noComponente];
        }
      }
      return normalizedTemp;
    }


    private void findMax()
    {

      maxComp = new double[X[0].Length];


      for (int j = 0; j < X[0].Length; j++)
      {

        maxComp[j] = double.MinValue;
      }
      //Buscar en paralelo el mínimo y el máximo de cada componente
      Parallel.For(0, X[0].Length, j =>
      {
        for (int i = 0; i < X.Length; i++)
        {
          if (X[i][j] > maxComp[j])
            maxComp[j] = X[i][j];
        }

      });

    }
  }
}
