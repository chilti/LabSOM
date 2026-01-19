using System;
using System.Collections;
using System.Data;
using SOMViBlioSOM.Matrices;
using SOMViBlioSOM.DistanciaMD;

namespace SOMViBlioSOM.AlgoritmosClustering
{
  /// <summary>
  /// Summary description for Clustering.
  /// </summary>

  [Serializable]
  public abstract class Clustering
  {
    #region variables

    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    public event ChangedEventHandler Changed;
    /// <summary>
    /// Cojunto jerárquico de clusterings.
    /// </summary>
    /*
		 * {{{"C1}, {"C2"}, ..., {"Cn"}}, {{"Cx, "Cy"}, ..., {"Cn"}}, ..., {{"Cx", ..., "Cy"}, ..., {"Cx"}}}
		 */
    protected ArrayList clusterings;
    /// <summary>
    /// Tabla dinámica para recuperar los centroides y vecinos inmediatos de un determinado cluster (conjunto de celdas).
    /// </summary>
    /*
		 * cluster | centroide | vecinos -> "C1" | float[] | ("Cx", "Cy")
		 */
    protected DataTable centroides;
    /// <summary>
    /// Tabla que almacena cada uno de los centroides respecto a todos los clusters creados durante el análisis.
    /// </summary>
    /*
		 * cluster | centroide -> "Ca" | float[]
		 */
    protected DataTable centroidesTodos;
    /// <summary>
    /// Tabla dinámica para recuperar la distancia entre dos clusters a partir de sus centroides.
    /// </summary>
    /*
		 * clusterA | clusterB | distancia -> "Ca" | "Cb" | float
		 */
    protected DataTable distancias;
    // EZB 14/Abril/2008 Se cambió el nombre completo de la clase ya que se declaró su respectivo using.
    protected SOMViBlioSOM.DistanciaMD.DistanciaMD distanciaMD = null;
    /// <summary>
    /// Malla de vectores de números flotantes que se analizan.
    /// </summary>
    /*
		 * [x1, x2, ..., xn] | [x1, x2, ..., xn] | ... | [x1, x2, ..., xn]
		 * [x1, x2, ..., xn] | [x1, x2, ..., xn] | ... | [x1, x2, ..., xn]
		 * .
		 * .
		 * .
		 * [x1, x2, ..., xn] | [x1, x2, ..., xn] | ... | [x1, x2, ..., xn]
		 */
    protected double[,][] datosEntrada;
    /// <summary>
    /// Indica el número de columnas que conforman los datos de la malla de entrada.
    /// </summary>
    protected int columnas;
    /// <summary>
    /// Indica el número de renglones que conforman los datos de la malla de entrada.
    /// </summary>
    protected int renglones;
    /// <summary>
    /// Indica la iteración actual correspondiente a la obtención de los clusterings.
    /// </summary>
    protected int iteracion;
    /// <summary>
    /// Contiene el número de celdas en total contenidas en la malla.
    /// </summary>
    protected int k;

    #endregion

    #region propiedades

    /// <value>Clusterings acceso público de obtención para <c>this.clusterings</c>.</value>
    /// <summary>
    /// <see cref="clusterings"/>.
    /// </summary>
    public ArrayList Clusterings
    {
      get
      {
        return this.clusterings;
      }
      set
      {
        this.clusterings = value;
      }
    }

    /// <value>Columnas acceso público de obtención para <c>this.columnas</c>.</value>
    /// <summary>
    /// <see cref="columnas"/>.
    /// </summary>
    public int Columnas
    {
      get
      {
        return this.columnas;
      }
    }

    /// <value>Iteracion acceso público de obtención para <c>this.iteracion</c>.</value>
    /// <summary>
    /// <see cref="iteracion"/>.
    /// </summary>
    public int Iteracion
    {
      get
      {
        return this.iteracion;
      }
    }

    /// <value>K acceso público de obtención para <c>this.k</c>.</value>
    /// <summary>
    /// <see cref="k"/>.
    /// </summary>
    public int K
    {
      get
      {
        return this.k;
      }
    }

    /// <value>Renglones acceso público de obtención para <c>this.renglones</c>.</value>
    /// <summary>
    /// <see cref="renglones"/>.
    /// </summary>
    public int Renglones
    {
      get
      {
        return this.renglones;
      }
    }

    public SOMViBlioSOM.DistanciaMD.DistanciaMD Distancia
    {
      get { return distanciaMD; }
    }

    #endregion

    #region métodos (eventos)

    protected virtual void OnChanged(System.EventArgs e)
    {
      this.Changed(this, e);
    }

    #endregion
    // EZB 14/Abril/2008 se agregaron unos métodos protegidos de la región públicos
    #region métodos (protegidos)

    /// <summary>
    /// Actualiza los clusterings a partir los centroides actuales.
    /// </summary>
    protected void ActualizaClusterings()
    {
      ArrayList clustering;
      int longitud;

      longitud = this.centroides.Rows.Count;
      clustering = new ArrayList();

      for (int i = 0; i < longitud; i++)
        clustering.Add(this.centroides.Rows[i][0]);

      this.clusterings.Add(clustering);
    }

    /// <summary>
    /// Calcula el clustering inicial: {{"C1}, {"C2"}, ..., {"Ck"}}
    /// </summary>
    protected void InicializaClusterings()
    {
      ArrayList clustering;

      clustering = new ArrayList();

      for (int i = 1; i <= this.k; i++)
        clustering.Add("C" + i);

      this.clusterings.Add(clustering);
    }

    /// <summary>
    /// Instancia el tipo de métrica de distancia indicado.
    /// </summary>
    /// <param name="_opcionMetrica_">Indica el tipo de métrica de distancia multidimensional, (1 -> canberra, 2 -> euclidiana, 3 -> mahalanobis, 4 -> manhattan, 5 -> minkowski, 6 -> pearson, 7 -> separación angular).</param>
    /// <param name="_opcionMahalanobisIG_">Indica la opción elegida en el combox del componente MahalanobisIG</param>
    protected void InicializaMetricaDistancia(int _opcionMetrica_, Matriz _m_, int _opcionMahalanobisIG_)
    {
      switch (_opcionMetrica_)
      {
        case 1: // canberra
          distanciaMD = SOMViBlioSOM.DistanciaMD.Canberra.Instancia;
          break;
        case 2: // euclidiana
          distanciaMD = SOMViBlioSOM.DistanciaMD.Euclidiana.Instancia;
          break;
        case 3: // mahalanobis
          distanciaMD = new SOMViBlioSOM.DistanciaMD.Mahalanobis(_m_);
          break;
        case 4: // manhattan
          distanciaMD = SOMViBlioSOM.DistanciaMD.Manhattan.Instancia;
          break;
        case 5: // minkowski
          distanciaMD = SOMViBlioSOM.DistanciaMD.Minkowski.Instancia;
          break;
        case 6: // pearson
          distanciaMD = SOMViBlioSOM.DistanciaMD.Pearson.Instancia;
          break;
        case 7: // separación angular
          distanciaMD = SOMViBlioSOM.DistanciaMD.SeparacionAngular.Instancia;
          break;
        case 8://Discreta
          distanciaMD = Discreta.Instancia;
          break;
        case 9://Infinito
          distanciaMD = Infinito.Instancia;
          break;
        case 10://Combinada
          distanciaMD = DistanciaCombinada.Instancia;
          break;
        case 11:
          distanciaMD = LInfinito.Instancia;
          break;
        case 12:
          distanciaMD = JeffreysMatusita.Instancia;
          break;
        case 14:
          distanciaMD = TSdist_R.newInstance("FourierDistance");
          break;
        case 15:
          distanciaMD = DTW_TSdist.Instancia;
          break;
        case 16:
          distanciaMD = DTW_Cost_Function_ndtw.Instancia;
          break;
        case 18:
          distanciaMD = Ranking.Instancia;
          break;
      }
    }

    protected abstract void ActualizaCentroides(string _cluster1_, string _cluster2_);

    protected abstract void ActualizaDistancias(string _clusterA_, string _clusterB_);

    protected abstract void InicializaCentroides();

    protected abstract void InicializaDistancias();
    #endregion

    #region métodos (públicos)

    public abstract void Calcula();

    /// <summary>
    /// Obtiene un cluster indicando el número de las celdas de la malla de entrada pertenecientes al mismo.
    /// </summary>
    /// <param name="_noClusters_">Número de clusters que debe contener el clustering jerárquico por analizar.</param>
    /// <param name="_id_">Identificador de la celda que debe pertener al cluster por recuperar.</param>
    /// <returns>Arreglo de números enteros de los identificadores del cluster.</returns>
    public int[] Cluster(int _noClusters_, int _id_)
    {
      int indice, n;
      int[] aux;
      string[] cluster;

      indice = this.clusterings.Count - _noClusters_;
      n = ((ArrayList)this.clusterings[indice]).Count;

      for (int i = 0; i < n; i++)
      {
        cluster = ((string)((ArrayList)this.clusterings[indice])[i]).Split(new char[] { ',' });
        for (int j = 0; j < cluster.Length; j++)
          if (_id_ == Int32.Parse(cluster[j].Remove(0, 1)))
          {
            aux = new int[cluster.Length];
            for (int k = 0; k < cluster.Length; k++)
              aux[k] = Int32.Parse(cluster[k].Remove(0, 1));
            return aux;
          }
      }

      return null;
    }

    /// <summary>
    /// Obtiene un clustering indicando el número de cluster asignado a cada celda de la malla de entrada.
    /// </summary>
    /// <param name="_noClusters_">Número de clusters que debe contener el clustering jerárquico por recuperar.</param>
    /// <returns>Arreglo de números enteros de los identificadores del clustering.</returns>
    public int[] ClusteringA(int _noClusters_)
    {
      int indice, n;
      int[] aux;
      string[] cluster;

      aux = new int[this.k];
      indice = this.clusterings.Count - _noClusters_;

      n = ((ArrayList)this.clusterings[indice]).Count;

      for (int i = 0, clusterId = 1; i < n; i++, clusterId++)
      {
        cluster = ((string)((ArrayList)this.clusterings[indice])[i]).Split(new char[] { ',' });
        for (int j = 0; j < cluster.Length; j++)
        {
          aux[Int32.Parse(cluster[j].Remove(0, 1)) - 1] = clusterId;
        }
      }
      return aux;
    }

    /// <summary>
    /// Obtiene un clustering indicado el número de cluster asignado a cada celda de la malla de entrada.
    /// </summary>
    /// <param name="_noClusters_">Número de clusters que debe contener el clustering jerárquico por recuperar.</param>
    /// <returns>Arreglo bidimensional de números enteros de los identificadores del clustering.</returns>
    public int[,] ClusteringM(int _noClusters_)
    {
      int id, indice, n, x, y;
      int[,] aux;
      string[] cluster;

      aux = new int[this.renglones, this.columnas];
      indice = this.clusterings.Count - _noClusters_;
      n = ((ArrayList)this.clusterings[indice]).Count;

      for (int i = 0, clusterId = 1; i < n; i++, clusterId++)
      {
        cluster = ((string)((ArrayList)this.clusterings[indice])[i]).Split(new char[] { ',' });
        for (int j = 0; j < cluster.Length; j++)
        {
          id = Int32.Parse(cluster[j].Remove(0, 1)) - 1;
          y = id / this.columnas;
          x = id % this.columnas;
          aux[y, x] = clusterId;
        }
      }

      return aux;
    }

    #endregion


  }
}
