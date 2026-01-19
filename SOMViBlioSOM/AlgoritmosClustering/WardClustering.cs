using System;
using System.Collections;
using System.Data;
using SOMViBlioSOM.Matrices;

namespace SOMViBlioSOM.AlgoritmosClustering
{
  /// <summary>
  /// Summary description for WardClustering.
  /// </summary>
  [Serializable]
  public class WardClustering : Clustering
  {
    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datosEntrada_">Malla de vectores de números flotantes.</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el cálculo (1 -> Canberra, 2 -> Euclidiana, 3 -> Mahalanobis, 4 -> Manhattan, 5 -> Minkowski, 6 -> Pearson ó 7 ->Separación Angular).</param>
    public WardClustering(double[,][] _datosEntrada_, int _metricaDistancia_)
    {
      this.datosEntrada = _datosEntrada_;
      this.columnas = datosEntrada.GetLength(1);
      this.renglones = datosEntrada.GetLength(0);
      this.k = this.renglones * this.columnas;
      this.centroides = new DataTable("CENTROIDES");
      this.centroidesTodos = new DataTable("CENTROIDES (TODOS)");
      this.distancias = new DataTable("DISTANCIAS");
      this.clusterings = new ArrayList();
      this.InicializaMetricaDistancia(_metricaDistancia_, null, -1);
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datosEntrada_">Malla de vectores de números flotantes.</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el cálculo (1 -> Canberra, 2 -> Euclidiana, 3 -> Mahalanobis, 4 -> Manhattan, 5 -> Minkowski, 6 -> Pearson ó 7 ->Separación Angular).</param>
    /// <param name="_m_">Matriz de apoyo para el cálculo de las distancias.</param>
    public WardClustering(double[,][] _datosEntrada_, int _metricaDistancia_, Matriz _m_, int _opcionMahalanobisIG_)
    {
      this.datosEntrada = _datosEntrada_;
      this.columnas = datosEntrada.GetLength(1);
      this.renglones = datosEntrada.GetLength(0);
      this.k = this.renglones * this.columnas;
      this.centroides = new DataTable("CENTROIDES");
      this.centroidesTodos = new DataTable("CENTROIDES (TODOS)");
      this.distancias = new DataTable("DISTANCIAS");
      this.clusterings = new ArrayList();
      this.InicializaMetricaDistancia(_metricaDistancia_, _m_, _opcionMahalanobisIG_);
    }

    #endregion

    #region métodos

    /// <summary>
    /// Calcula toda la gama de clusterings jerárquicos correspondientes a los datos de entrada.
    /// </summary>
    public override void Calcula()
    {
      DataRow renglon;

      this.iteracion = 0;

      this.InicializaCentroides();
      this.InicializaClusterings();
      this.InicializaDistancias();
      do
      {
        this.iteracion++;
        this.OnChanged(System.EventArgs.Empty);
        renglon = this.distancias.DefaultView[0].Row;
        this.ActualizaCentroides((string)renglon[0], (string)renglon[1]);
        this.ActualizaClusterings();
        this.ActualizaDistancias((string)renglon[0], (string)renglon[1]);

      } while (this.centroides.Rows.Count > 1);
    }

    #endregion

    #region métodos (privados)

    /// <summary>
    /// Actualiza los centroides a partir de la unión de dos clusters.
    /// </summary>
    /// <param name="_cluster1_">Primer cluster que constituye el nuevo cluster.</param>
    /// <param name="_cluster2_">Segundo cluster que constituye el nuevo cluster.</param>
    protected override void ActualizaCentroides(string _cluster1_, string _cluster2_)
    {
      DataRow clusterA, clusterB, cluster;
      double[] centroideA, centroideB, centroide;
      int longitud;

      clusterA = this.centroides.Rows.Find(_cluster1_);
      clusterB = this.centroides.Rows.Find(_cluster2_);
      centroideA = (double[])clusterA[1];
      centroideB = (double[])clusterB[1];
      longitud = centroideA.Length; // = centroideB.Length;
      centroide = new double[longitud];

      for (int i = 0; i < longitud; i++)
        centroide[i] = (centroideA[i] + centroideB[i]) / 2;

      cluster = this.centroides.NewRow();
      cluster[0] = (string)clusterA[0] + "," + (string)clusterB[0];
      cluster[1] = centroide;
      this.centroides.Rows.Add(cluster);
      this.centroides.Rows.Remove(clusterA);
      this.centroides.Rows.Remove(clusterB);
    }

    /// <summary>
    /// Actualiza las distancias a partir de la unión de dos clusters.
    /// </summary>
    /// <param name="_clusterA_">Primer cluster que constituye el nuevo cluster.</param>
    /// <param name="_clusterB_">Segundo cluster que constituye el nuevo cluster.</param>
    protected override void ActualizaDistancias(string _clusterA_, string _clusterB_)
    {
      DataRow renglon;
      DataRow[] renglones;
      double[] centroide;
      int longitud;
      string etiqueta, expresion;

      etiqueta = _clusterA_ + "," + _clusterB_;
      centroide = (double[])this.centroides.Rows.Find(etiqueta)[1];
      expresion = "clusterA = '" + _clusterA_ + "' OR clusterA = '" + _clusterB_ + "' ";
      expresion += "OR clusterB = '" + _clusterA_ + "' OR clusterB = '" + _clusterB_ + "'";
      longitud = this.centroides.Rows.Count - 1;
      renglones = this.distancias.Select(expresion);

      foreach (DataRow r in renglones)
        this.distancias.Rows.Remove(r);

      for (int i = 0; i < longitud; i++)
      {
        renglon = this.distancias.NewRow();
        renglon[0] = etiqueta;
        renglon[1] = this.centroides.Rows[i][0];
        // EZB 14/Abril/2008 Se cambió el nombre del método a Calcula
        renglon[2] = distanciaMD.Calcula(centroide, (double[])this.centroides.Rows[i][1]);
        this.distancias.Rows.Add(renglon);
      }

      this.distancias.DefaultView.Sort = "distancia ASC";
    }

    /// <summary>
    /// Calcula los centroides iniciales.
    /// </summary>
    protected override void InicializaCentroides()
    {
      DataColumn[] llave;
      int id;

      id = 1;
      llave = new DataColumn[1];

      this.centroides.Columns.Add(new DataColumn("cluster", typeof(string)));
      llave[0] = this.centroides.Columns[0];
      this.centroides.Columns.Add(new DataColumn("centroide", typeof(System.Double[])));
      this.centroides.PrimaryKey = llave;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.centroides.Rows.Add(new object[] { "C" + id++, this.datosEntrada[i, j] });
    }

    /// <summary>
    /// Calcula las distancias iniciales.
    /// </summary>
    protected override void InicializaDistancias()
    {
      DataColumn[] llaves;
      DataRow renglon;
      double c;
      double[] b;
      int longitud;
      string a;

      llaves = new DataColumn[2];
      this.distancias.Columns.Add(new DataColumn("clusterA", typeof(string)));
      llaves[0] = this.distancias.Columns[0];
      this.distancias.Columns.Add(new DataColumn("clusterB", typeof(string)));
      llaves[1] = this.distancias.Columns[1];
      this.distancias.Columns.Add(new DataColumn("distancia", typeof(System.Double)));
      this.distancias.PrimaryKey = llaves;
      longitud = this.centroides.Rows.Count;

      for (int i = 0; i < longitud; i++)
      {
        a = (string)this.centroides.Rows[i][0];
        b = (double[])this.centroides.Rows[i][1];
        for (int j = i + 1; j < this.K; j++)
        {
          renglon = this.distancias.NewRow();
          renglon[0] = a;
          renglon[1] = this.centroides.Rows[j][0];
          c = distanciaMD.Calcula(b, (double[])this.centroides.Rows[j][1]);
          renglon[2] = c;
          this.distancias.Rows.Add(renglon);
        }
      }

      this.distancias.DefaultView.Sort = "distancia ASC";
    }

    #endregion
  }
}

