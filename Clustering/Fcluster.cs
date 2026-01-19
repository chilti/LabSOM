using System;
using System.Data;
using System.Collections;

namespace Clustering
{
  /// <summary>
  /// A class containing a group of data with similar characteristics (cluster)
  /// </summary>
  [Serializable]
  public class FCluster : System.Collections.CollectionBase
  {

    public ArrayList clusterBelongings;
    public double[] clusterCenter;
    private double[] lastClusterCenter;


    public FCluster(double[][] X, int noCluters, double m, int seed)
    {
      this.clusterBelongings = new ArrayList();
      this.clusterCenter = new double[X[0].Length];
      Random r = new Random(seed);
      //Iniciar el vector de pertenencias en valores iguales
      for (int i = 0; i < X.Length; i++)
      {
        clusterBelongings.Add(r.NextDouble());
      }
      calculaCentro(X, m);
    }

    /// <summary>
    /// Devuelve la distancia euclidiana (casi) al centro no le saca la raiz para hacer menos calculos.
    /// Como se usa para comparaciones, da igual si esta o no calculada la raiz cuadrada.
    /// </summary>
    /// <param name="dato">Elo punto</param>
    /// <returns>La distancia</returns>
    public double euclideanDistance(double[] dato)
    {
      double squareSum = 0;
      for (int i = 0; i < dato.Length; i++)
      {
        squareSum += Math.Pow((clusterCenter[i] - dato[i]), 2);
      }
      return Math.Sqrt(squareSum);
    }

    public void setB(int index, double valor)
    {
      clusterBelongings[index] = valor;
    }

    public void calculaCentro(double[][] datos, double m)
    {
      double[] numerador = new double[clusterCenter.Length];
      double denominador = 0;
      //Para todos los datos
      for (int i = 0; i < datos.Length; i++)
      {
        //Calcular el denominador en una variable aparte para usarlo en el calculo del numerador
        double temp = Math.Pow((double)clusterBelongings[i], m);
        denominador += temp;
        //Para cada componente del dato
        for (int j = 0; j < datos[i].Length; j++)
        {
          numerador[j] += temp * datos[i][j];
        }
      }
      lastClusterCenter = new double[clusterCenter.Length];
      //Dividir el numerador entre el denominador
      for (int i = 0; i < numerador.Length; i++)
      {
        numerador[i] = numerador[i] / denominador;
        lastClusterCenter[i] = clusterCenter[i];
      }
      clusterCenter = numerador;
    }

    /// <summary>
    /// Adds a single dimension array data to the cluster
    /// </summary>
    /// <param name="data">A 1-dimensional array containing data that will be added to the cluster. tHE VALUES in the array represents the data dimensions</param>
    public virtual void Add(double[] data)
    {
      this.List.Add(data);
    }

    /// <summary>
    /// Returns the one dimensional array data located at the index
    /// </summary>
    public virtual double[] this[int Index]
    {
      get
      {
        //return the Neuron at IList[Index]
        return (double[])this.List[Index];
      }
    }
  }
}
