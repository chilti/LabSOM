using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace SOM.PTrain
{
  /// <summary>
  /// Define los metodos apra calcular la neurona ganadora
  /// </summary>
  public interface IWinner
  {
    double[][] calculateDistance(double[][] W, double[] x);
  }
}
