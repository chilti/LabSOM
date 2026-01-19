using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace SOM.NET
{
  /// <summary>
  /// This class implements some measures for evaluate de SOM
  /// </summary>
  [Serializable]
  public class SOMEvaluator
  {

    /// <summary>
    /// Initializes a new instance of the <see cref="SOMEvaluator"/> class.
    /// </summary>
    public SOMEvaluator()
    {

    }

    /// <summary>
    /// Gets the quatization error.
    /// </summary>
    /// <param name="net">The net.</param>
    /// <param name="X">The X.</param>
    /// <returns></returns>
    public double getQuatizationError(Net net, double[][] X)
    {
      /*The quantization error of a node is the mean value over the
      squared distances to all data vectors for which this node is the
      best matching node. The quantization error of the map is the sum
      of all quantization errors of its nodes.
       * 
       * The activation of a neuron is acitually the distance betwwn the data vector and
       * the reference vector, so we just need to squar this activation a make the mean
      */
      double quantizationError = 0;
      for (int i = 0; i < net.height; i++)
      {
        for (int j = 0; j < net.width; j++)
        {
          quantizationError += getMeanSquaredError(net.neurons[i][j]);
        }
      }
      return quantizationError;
    }

    /// <summary>
    /// Calculates the individuals errors.
    /// </summary>
    /// <param name="net">The net.</param>
    public void calculateIndividualsErrors(Net net)
    {
      double max = 0;
      for (int i = 0; i < net.height; i++)
      {
        for (int j = 0; j < net.width; j++)
        {
          net.neurons[i][j].qError = getMeanSquaredError(net.neurons[i][j]);
          if (net.neurons[i][j].qError > max)
            max = net.neurons[i][j].qError;
        }
      }
      net.maxQE = max;
    }

    /// <summary>
    /// Gets the mean squared error.
    /// </summary>
    /// <param name="neuron">The neuron.</param>
    /// <returns></returns>
    private double getMeanSquaredError(Neuron neuron)
    {
      int features = neuron.voronoiActivations.Count;
      if (features == 0)
      {
        return 0;
      }
      else
      {
        double squaredError = 0;
        for (int i = 0; i < features; i++)
        {
          double act = (double)neuron.voronoiActivations[i];
          squaredError += Math.Pow(act, 2);
        }
        return (squaredError / (double)features);
      }
    }


  }



}
