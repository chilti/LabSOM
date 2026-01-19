using System;
using System.Collections;
using System.Data;
using SOMViBlioSOM.Matrices;

namespace SOMViBlioSOM.AlgoritmosClustering
{
  /// <summary>
  /// Summary description for ClusteringAUX.
  /// </summary>
  [Serializable]
  public class ClusteringAUX
  {
    #region variables

    /// <summary>
    /// Vínculo entre la clase intermedia y la algorítmica.
    /// </summary>
    private Clustering clustering;
    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    public event ChangedEventHandler Changed;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_tipoClustering_">Tipo de algoritmo de clustering por instanciar, (1 -> Ward, 2 -> SOM Ward)</param>
    /// <param name="_datosEntrada_">Malla de vectores de números flotantes.</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el cálculo (1 -> Canberra, 2 -> Euclidiana, 3 -> Mahalanobis, 4 -> Manhattan, 5 -> Minkowski, 6 -> Pearson ó 7 ->Separación Angular).</param>
    public ClusteringAUX(int _tipoClustering_, double[,][] _datosEntrada_, int _metricaDistancia_)
    {
      switch (_tipoClustering_)
      {
        case 1: // ward
          this.clustering = new WardClustering(_datosEntrada_, _metricaDistancia_);
          break;
        case 2: // som ward
          this.clustering = new SOMWardClustering(_datosEntrada_, _metricaDistancia_);
          break;
      }
      this.clustering.Changed += new Clustering.ChangedEventHandler(this.clustering_Changed);
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_tipoClustering_">Tipo de algoritmo de clustering por instanciar, (1 -> Ward, 2 -> SOM Ward)</param>
    /// <param name="_datosEntrada_">Malla de vectores de números flotantes.</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el cálculo (1 -> Canberra, 2 -> Euclidiana, 3 -> Mahalanobis, 4 -> Manhattan, 5 -> Minkowski, 6 -> Pearson ó 7 ->Separación Angular).</param>
    /// <param name="_m_">Matriz de apoyo para el cálculo de las distancias.</param>
    public ClusteringAUX(int _tipoClustering_, double[,][] _datosEntrada_, int _metricaDistancia_, Matriz _m_, int _opcionMahalanobisIG_)
    {
      switch (_tipoClustering_)
      {
        case 1: // ward
          this.clustering = new WardClustering(_datosEntrada_, _metricaDistancia_, _m_, _opcionMahalanobisIG_);
          break;
        case 2: // som ward
          this.clustering = new SOMWardClustering(_datosEntrada_, _metricaDistancia_, _m_, _opcionMahalanobisIG_);
          break;
      }
      this.clustering.Changed += new Clustering.ChangedEventHandler(this.clustering_Changed);
    }

    #endregion

    #region métodos (eventos)

    private void clustering_Changed(object sender, System.EventArgs e)
    {
      if (this.Changed != null)
        this.Changed(this, e);
    }

    #endregion

    #region métodos (públicos)

    /// <see cref=="Clustering.Calcula()"/>
    public void Calcula()
    {
      this.clustering.Calcula();
    }

    /// <see cref=="Clustering.Cluster(int, int)"/>
    public int[] Cluster(int _noClusters_, int _id_)
    {
      return this.clustering.Cluster(_noClusters_, _id_);
    }

    /// <see cref=="Clustering.ClusteringA(int)"/>
    public int[] ClusteringA(int _noClusters_)
    {
      return this.clustering.ClusteringA(_noClusters_);
    }

    /// <see cref=="Clustering.ClusteringM(int)"/>
    public int[,] ClusteringM(int _noClusters_)
    {
      return this.clustering.ClusteringM(_noClusters_);
    }

    /// <see cref=="Clustering.Clusterings"/>
    public ArrayList Clusterings()
    {
      return this.clustering.Clusterings;
    }

    /// <see cref=="Clustering.Clusterings"/>
    public void Clusterings(ArrayList _clusterings_)
    {
      this.clustering.Clusterings = _clusterings_;
    }

    /// <see cref=="Clustering.Columnas"/>
    public int Columnas()
    {
      return this.clustering.Columnas;
    }

    /// <see cref=="Clustering.Iteracion"/>
    public int Iteracion()
    {
      return this.clustering.Iteracion;
    }

    /// <see cref=="Clustering.Renglones"/>
    public int Renglones()
    {
      return this.clustering.Renglones;
    }

    public SOMViBlioSOM.DistanciaMD.DistanciaMD devuelveDistancia()
    {
      return clustering.Distancia;
    }

    #endregion

  }
}
