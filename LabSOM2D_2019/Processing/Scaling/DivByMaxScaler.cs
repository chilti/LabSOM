using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOM.util
{
  public class DivByMaxScaler: Scaler
  {
    private double[][] X;

    /// <summary>
    /// Máximo de cada componente
    /// </summary>
    private double[] maxComp;
    public string name = "DivByMaxScaler";

    private static DivByMaxScaler instance = null;

    public static DivByMaxScaler Instance
    {
      get {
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
      

      for (int j = 0; j < X[0].Length; j++)      {
        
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
