using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace SOM.NET.MultiSOM
{
  /// <summary>
  /// This class implements the generalization process described by Xavier Polanco. It takes 
  /// a trained SOM and makes the generalization proccess that consist in getting an average
  /// map
  /// 
  /// </summary>
  public class MultiSOM
  {
    /// <summary>
    /// The generalizaded maps
    /// </summary>
    public ArrayList maps = null;

    private Net lastLevelMap = null;

    private int levels = 5;

    /// <summary>
    /// Initializes a new instance of the <see cref="MultiSOM"/> class.
    /// </summary>
    /// <param name="levels_">The levels_.</param>
    /// <param name="trainedMap">The trained map.</param>
    public MultiSOM(int levels_, Net trainedMap)
    {
      lastLevelMap = trainedMap;
      maps = new ArrayList();
      maps.Add(lastLevelMap);
      levels = levels_;
      generalization();
    }

    /// <summary>
    /// Generalizations of map levels.
    /// </summary>
    private void generalization()
    {
      for (int h = 0; h < levels; h++)
      {
        Net tempMap = new Net(lastLevelMap.ne, lastLevelMap.height - 1, lastLevelMap.width - 1, false);
        for (int i = 0; i < lastLevelMap.neurons.Length - 1; i++)
          for (int j = 0; j < lastLevelMap.neurons.Length - 1; j++)
            generaliceNeurons(i, j, tempMap.neurons[i][j]);
        tempMap.ComponentNames = lastLevelMap.ComponentNames;
        lastLevelMap = tempMap;
        maps.Add(lastLevelMap);
      }
    }

    /// <summary>
    /// It takes the current map and generalice the neurons [i,j] [i+1,j] [i,j+1] [i+1,j+1]
    /// in another neuron
    /// </summary>
    /// <param name="i">The i.</param>
    /// <param name="j">The j.</param>
    /// <param name="generalizedNeuron">The generalized neuron.</param>
    private void generaliceNeurons(int i, int j, Neuron generalizedNeuron)
    {
      for (int k = 0; k < lastLevelMap.ne; k++)
      {
        generalizedNeuron.w[k] += lastLevelMap.neurons[i][j].w[k];
        generalizedNeuron.w[k] += lastLevelMap.neurons[i + 1][j].w[k];
        generalizedNeuron.w[k] += lastLevelMap.neurons[i][j + 1].w[k];
        generalizedNeuron.w[k] += lastLevelMap.neurons[i + 1][j + 1].w[k];
      }

      for (int k = 0; k < lastLevelMap.ne; k++)
      {
        generalizedNeuron.w[k] = generalizedNeuron.w[k] / 4.0;
      }
    }


  }
}
