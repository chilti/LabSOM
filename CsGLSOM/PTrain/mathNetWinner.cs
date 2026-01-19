using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace SOM.PTrain  
{
  public class mathNetWinner : IWinner
  {
    public mathNetWinner()
    {

    }
    /// <summary>
    /// Calcula la distancia del dato a todos las neuronas
    /// </summary>
    /// <param name="W"></param>
    /// <param name="x"></param>
    /// <returns></returns>
     public double[][] calculateDistance(double[][] W, double[] x)
    {
      double[][] result = null;
      
     
      return result;
    }
  }
}
