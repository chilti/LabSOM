using System;
using System.Collections;

using System.Text;

namespace SOM.NET.Mapas
{
  public class MapaColores
  {
    /// <summary>
    /// SOM
    /// </summary>
    private Net net = null;
    private double[] valoresMaximosComp = null;
    private double[] valoresMinimosComp = null;


    public MapaColores()
    {

    }
    public MapaColores(Net net_)
    {
      net = net_;
    }
    public static MapaColores Instancia(Net net_)
    {
      return new MapaColores(net_);
    }

    /// <summary>
    /// Normaliza las componentes del vector de pesos y devuelve una lista de double[][]
    /// </summary>
    /// <returns></returns>
    public ArrayList getValoresColores()
    {
      ArrayList result = new ArrayList();
      buscaValoresMaximosYMinimosEnComp();

      for (int k = 0; k < net.ne; k++)
      {
        double[][] coloresK = new double[net.neurons.Length][];
        double dif = valoresMaximosComp[k] - valoresMinimosComp[k];
        for (int i = 0; i < net.neurons.Length; i++)
        {
          coloresK[i] = new double[net.neurons[i].Length];
          for (int j = 0; j < net.neurons[i].Length; j++)
          {
            coloresK[i][j] = (net.neurons[i][j].w[k] - valoresMinimosComp[k]) / dif;
          }
        }
        result.Add(coloresK);
      }

      return result;
    }

    private void buscaValoresMaximosYMinimosEnComp()
    {
      valoresMaximosComp = new double[net.ne];
      valoresMinimosComp = new double[net.ne];

      for (int k = 0; k < net.ne; k++)
      {
        valoresMaximosComp[k] = double.MinValue;
        valoresMinimosComp[k] = double.MaxValue;

        for (int i = 0; i < net.neurons.Length; i++)
        {
          for (int j = 0; j < net.neurons[i].Length; j++)
          {
            if (net.neurons[i][j].w[k] > valoresMaximosComp[k])
              valoresMaximosComp[k] = net.neurons[i][j].w[k];
            else if (net.neurons[i][j].w[k] < valoresMinimosComp[k])
              valoresMinimosComp[k] = net.neurons[i][j].w[k];
          }
        }
      }
    }


  }
}
