using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOM.util
{
  [Serializable]
  public abstract class Scaler
  {



    public abstract double[][] Scale(double[][] X);
    /// <summary>
    /// Invierte el escalamiento. Este método es para regresar el escalamiento de los pesos de la red
    /// 
    /// </summary>
    /// <param name="X"></param>
    /// <param name="noComponente"></param>
    /// <returns></returns>
    public abstract double[][] Inverse_scale(double[][] W, int noComponente);

    public double[][] cloneOneByOne(double[][] temp)
    {
      double[][] result = new double[temp.Length][];
      for (int i = 0; i < result.Length; i++)
      {
        result[i] = new double[temp[i].Length];
        for (int j = 0; j < result[i].Length; j++)
        {
          result[i][j] = temp[i][j];
        }
      }
      return result;
    }

    public double[] cloneOneByOne(double[] temp)
    {
      double[] result = new double[temp.Length];
      for (int i = 0; i < result.Length; i++)
      {
        result[i] = temp[i];
      }
      return result;
    }


  }
}
