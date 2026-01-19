using System;
using System.Data;
using SOMViBlioSOM.DistanciaMD;
using System.Threading.Tasks;

namespace Clustering
{
  /// <summary>
  /// A class containing a group of data with similar characteristics (cluster)
  /// </summary>
  [Serializable]
  public class Cluster : System.Collections.CollectionBase
  {

    public double[] _vector = null;
    /// <summary>
    /// Cada vez que se agrega un dato, se suman sus componentes a este vector. Sirve poara calcular facilmente el centroide
    /// </summary>
    private double[] _clusterSum = null;
    private double[] _clusterMean = null;

    private string clusterName = "No Name";

    /// <summary>
    /// Inicializar el cluster con datos aleatorios, dando el tamaño de la dimensión, el tamaño máximo del valor y un seed para
    /// la aleatoridad.
    /// </summary>
    /// <param name="dimension">Dimensión del cluster</param>
    /// <param name="max">Valor máximo a alcanzar para cada elemento</param>
    /// <param name="seed">semilla inicial de aleatoriedad</param>
    public Cluster(int dimension, double max, int seed)
    {
      this._clusterSum = new double[dimension];
      this._clusterMean = new double[dimension];
      this._vector = new double[dimension];
      Random r = new Random(seed);

      //Iniciar el vector del cluster aleatoriamente
      for (int i = 0; i < dimension; i++)
        _clusterMean[i] = _vector[i] = (float)r.NextDouble() * max - (float)max / 2;
    }

    /// <summary>
    /// Inicializar el cluster con datos aleatorios, dando el tamaño de la dimensión, el tamaño máximo del valor y un seed para
    /// la aleatoridad.
    /// </summary>
    /// <param name="dimension">Dimensión del cluster</param>
    /// <param name="max">Valor máximo a alcanzar para cada elemento</param>
    /// <param name="seed">semilla inicial de aleatoriedad</param>
    public Cluster(int dimension, double max, int seed, string name)
    {
      this._clusterSum = new double[dimension];
      this._clusterMean = new double[dimension];
      this._vector = new double[dimension];
      this.clusterName = name;
      Random r = new Random(seed);

      //Iniciar el vector del cluster aleatoriamente
      for (int i = 0; i < dimension; i++)
        _clusterMean[i] = _vector[i] = (float)r.NextDouble() * max - (float)max / 2;
    }

    public Cluster()
    {

    }

    /// <summary>
    /// Devuelve la distancia euclidiana (casi) no le saca la raiz para hacer menos calculos.
    /// Como se usa para comparaciones, da igual si esta o no calculada la raiz cuadrada.
    /// </summary>
    /// <param name="dato">Elo punto</param>
    /// <returns>La distancia</returns>
    public double euclideanDistance(double[] dato)
    {
      double squareSum = 0;
      //Verificar qué el vector dado tiene la misma longitud, si no es así, se regresa un valor con -0
      if (dato.Length != _vector.Length)
        return -0.0;
      for (int i = 0; i < dato.Length; i++)
        squareSum += Math.Pow((_vector[i] - dato[i]), 2);
      return Math.Sqrt(squareSum);
    }


    /// <summary>
    /// The sum of all the data in the cluster
    /// </summary>
    public double[] ClusterSum
    {
      get
      {
        return this._clusterSum;
      }
    }

    /// <summary>
    /// Cluster name
    /// </summary>
    public string ClusterName
    {
      get { return clusterName; }
      set { clusterName = value; }
    }

    /// <summary>
    /// returns the last cluster mean
    /// </summary>
    public double[] lastClusterMean
    {
      get
      {
        return this._clusterMean;
      }
    }

    public string lastClusterMeanText
    {
      get
      {
        double[] temp = ClusterMean;
        string result = "";
        for (int i = 0; i < _clusterMean.Length; i++)
        {
          if (i == (_clusterMean.Length - 1))
            result += _clusterMean[i];
          else
            result += _clusterMean[i] + " | ";
        }
        return result;
      }
    }



    /// <summary>
    /// The mean of all the data in the cluster
    /// </summary>
    public double[] ClusterMean
    {
      get
      {
        if (this.List.Count > 0)
        {
          for (int count = 0; count < this[0].Length; count++)
          {
            this._clusterMean[count] = (this._clusterSum[count] / this.List.Count);
          }
          this._vector = (double[])this._clusterMean.Clone();
        }
        else
        {
          for (int i = 0; i < _clusterMean.Length; i++)
            _clusterMean[i] = 0;
        }
        return this._clusterMean;
      }
    }

    public void calculateClusterMean()
    {
      if (this.List.Count > 0)
      {
        for (int count = 0; count < this[0].Length; count++)
        {
          this._clusterMean[count] = (this._clusterSum[count] / this.List.Count);
        }
        this._vector = (double[])this._clusterMean.Clone();
      }
      else
      {
        for (int i = 0; i < _clusterMean.Length; i++)
          _clusterMean[i] = 0;
      }
    }


    /// <summary>
    /// Calcula la distancia promedio entre todos los datos del cluster
    /// </summary>
    /// <param name="distancia"></param>
    /// <returns></returns>
    public double Delta(DistanciaMD distancia)
    {
      int tamano = this.Count;
      double delta = 0;

      for (int i = 0; i < tamano; i++)
      {
        for (int j = i + 1; j < tamano; j++)
        {
          delta += distancia.Calcula(this[i], this[j]);
        }
      }


      return (2.0 / tamano * (tamano - 1.0)) * delta;
    }

    /// <summary>
    /// Adds a single dimension array data to the cluster
    /// </summary>
    /// <param name="data">A 1-dimensional array containing data that will be added to the cluster. tHE VALUES in the array represents the data dimensions</param>
    public virtual void Add(double[] data)
    {
      this.List.Add(data);


      for (int count = 0; count < data.Length; count++)
      {
        this._clusterSum[count] = this._clusterSum[count] + data[count];
      }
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
