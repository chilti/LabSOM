using System;
using System.Data;
using System.Threading.Tasks;
using SOMViBlioSOM.DistanciaMD;

namespace Clustering
{
  /// <summary>
  /// A collection of Cluster objects or Clusters
  /// </summary>
  [Serializable]
  public class ClusterCollection : System.Collections.CollectionBase
  {
    private double evaluation;
    /// <summary>
    /// Adds a Cluster to the collection of Clusters
    /// </summary>
    /// <param name="cluster">A Cluster to be added to the collection of clusters</param>
    public virtual void Add(Cluster cluster)
    {
      this.List.Add(cluster);
    }

    public ClusterCollection(int noClusters, int dimension)
    {
      for (int i = 0; i < noClusters; i++)
      {
        Add(new Cluster(dimension, 10, 10, "Cluster " + (i + 1)));
      }
    }
    public ClusterCollection()
    {

    }

    /// <summary>
    /// Calcula la media de todos los clusters
    /// </summary>
    public void calculateClusterMeans()
    {
      int noClusters = this.Count;

      for (int i = 0; i < noClusters; i++)
      {
        this[i].calculateClusterMean();
      }
    }

    public double clusteringEvalAllData(DistanciaMD distancia)
    {
      double delta = double.MinValue;
      double d = double.MaxValue;
      double dTemp = 0;
      int noClusters = this.Count;

      for (int i = 0; i < noClusters; i++)
      {
        if (this[i].Count > 1)
        {
          if (this[i].Count >= 2)
          {
            double tem = this[i].Delta(distancia); ;
            if (tem > 0 && tem > delta)//Quedarse con el mayor para encontrar el maximo
              delta = tem;
          }

          for (int j = i + 1; j < this.Count; j++)
          {
            if (this[j].Count > 0)
            {
              dTemp = distClusters(distancia, this[i], this[j]);//Distancia entre el cluster i y el cluster j
              if (dTemp > 0 && dTemp < d)//Quedarse con el menor para encontrar el minimo
                d = dTemp;
            }

          }
        }

      }
      evaluation = (d / delta);
      return evaluation;
    }



    private double distClusters(DistanciaMD distancia, Cluster c1, Cluster c2)
    {
      double result = 0;

      for (int i = 0; i < c1.Count; i++)
      {
        for (int j = 0; j < c2.Count; j++)
        {
          result += distancia.Calcula(c1[i], c2[j]);
        }
      }

      return result / (c1.Count * c2.Count);
    }

    public double clusteringEvalBasedOnMean(DistanciaMD distancia)
    {
      double delta = double.MinValue;
      double d = double.MaxValue;
      double dTemp = 0;
      int noClusters = this.Count;

      for (int i = 0; i < noClusters; i++)
      {
        if (this[i].Count > 1)
        {
          if (this[i].Count >= 2)
          {
            double tem = this[i].Delta(distancia); ;
            if (tem > 0 && tem > delta)//Quedarse con el mayor para encontrar el maximo
              delta = tem;
          }

          for (int j = i + 1; j < this.Count; j++)
          {
            dTemp += distancia.Calcula(this[i].ClusterMean, this[j].ClusterMean);
          }

          dTemp = (2.0 / noClusters * (noClusters - 1.0)) * dTemp;
          if (dTemp > 0 && dTemp < d)//Quedarse con el menor para encontrar el minimo
            d = dTemp;
        }
      }

      evaluation = (d / delta);

      return evaluation;
    }
    /// <summary>
    /// Returns the Cluster at this index
    /// </summary>
    public virtual Cluster this[int Index]
    {
      get
      {
        //return the Neuron at IList[Index] 
        return (Cluster)this.List[Index];
      }
    }
  }
}
