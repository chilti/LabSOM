using System;
using System.Data;

namespace Clustering
{
  /// <summary>
  /// A collection of Cluster objects or Clusters
  /// </summary>
  [Serializable]
  public class FClusterCollection : System.Collections.CollectionBase
  {
    /// <summary>
    /// Adds a Cluster to the collection of Clusters
    /// </summary>
    /// <param name="cluster">A Cluster to be added to the collection of clusters</param>
    public virtual void Add(FCluster cluster)
    {
      this.List.Add(cluster);
    }

    /// <summary>
    /// Returns the Cluster at this index
    /// </summary>
    public virtual FCluster this[int Index]
    {
      get
      {
        //return the FCluster at IList[Index] 
        return (FCluster)this.List[Index];
      }
    }
  }
}
