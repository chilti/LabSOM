using System;
using System.Collections;
using System.Data;
using SOMViBlioSOM.Matrices;
using System.Diagnostics;

namespace SOMViBlioSOM.AlgoritmosClustering
{
  /// <summary>
  /// Summary description for SOMWardClustering.
  /// </summary>
  [Serializable]
  public class SOMWardClustering : Clustering
  {
    #region variables globales

    /// <summary>
    /// Malla de etiquetas correspondientes al cluster que se le asigna a cada celda.
    /// </summary>
    /*
		 * C1, C2, ..., Cn
		 */
    private string[,] etiquetas;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datosEntrada_">Malla de vectores de números flotantes.</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el cálculo (1 -> Canberra, 2 -> Euclidiana, 3 -> Mahalanobis, 4 -> Manhattan, 5 -> Minkowski, 6 -> Pearson ó 7 ->Separación Angular).</param>
    public SOMWardClustering(double[,][] _datosEntrada_, int _metricaDistancia_)
    {
      this.datosEntrada = _datosEntrada_;
      this.columnas = this.datosEntrada.GetLength(1);
      this.renglones = this.datosEntrada.GetLength(0);
      this.k = this.renglones * this.columnas;
      this.centroides = new DataTable("CENTROIDES");
      this.centroidesTodos = new DataTable("CENTROIDES (TODOS)");
      this.distancias = new DataTable("DISTANCIAS");
      this.etiquetas = new string[this.renglones, this.columnas];
      this.clusterings = new ArrayList();
      this.InicializaMetricaDistancia(_metricaDistancia_, null, -1);
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datosEntrada_">Malla de vectores de números flotantes.</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el cálculo (1 -> Canberra, 2 -> Euclidiana, 3 -> Mahalanobis, 4 -> Manhattan, 5 -> Minkowski, 6 -> Pearson ó 7 ->Separación Angular).</param>
    /// <param name="_m_">Matriz de apoyo para el cálculo de las distancias.</param>
    public SOMWardClustering(double[,][] _datosEntrada_, int _metricaDistancia_, Matriz _m_, int _opcionMahalanobisIG_)
    {
      this.datosEntrada = _datosEntrada_;
      this.columnas = this.datosEntrada.GetLength(1);
      this.renglones = this.datosEntrada.GetLength(0);
      this.k = this.renglones * this.columnas;
      this.centroides = new DataTable("CENTROIDES");
      this.centroidesTodos = new DataTable("CENTROIDES (TODOS)");
      this.distancias = new DataTable("DISTANCIAS");
      this.etiquetas = new string[this.renglones, this.columnas];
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
      Stopwatch swInit = new Stopwatch();
      Stopwatch swClustering = new Stopwatch();
      swInit.Start();
      DataRow renglon;

      this.iteracion = 0;

      this.InicializaEtiquetas();
      this.InicializaCentroides();
      this.InicializaClusterings();
      this.InicializaDistancias();
      swInit.Stop();

      swClustering.Start();
      do
      {
        this.iteracion++;
        this.OnChanged(System.EventArgs.Empty);
        renglon = this.distancias.DefaultView[0].Row;
        this.ActualizaCentroides((string)renglon[0], (string)renglon[1]);
        this.ActualizaClusterings();
        this.ActualizaDistancias((string)renglon[0], (string)renglon[1]);
      } while (this.centroides.Rows.Count > 1);
      swClustering.Stop();
      Console.WriteLine("" + swInit.ElapsedMilliseconds);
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
      ArrayList vecinos;
      DataRow clusterA, clusterB, cluster;
      double[] centroideA, centroideB, centroide;
      int longitud;
      string vecino;

      clusterA = this.centroides.Rows.Find(_cluster1_);
      clusterB = this.centroides.Rows.Find(_cluster2_);
      centroideA = (double[])clusterA[1];
      centroideB = (double[])clusterB[1];
      longitud = centroideA.Length; // = centroideB.Length;
      centroide = new double[longitud];

      for (int i = 0; i < longitud; i++)
        centroide[i] = (centroideA[i] + centroideB[i]) / 2;

      vecinos = (ArrayList)clusterA[2];
      longitud = ((ArrayList)clusterB[2]).Count;

      for (int i = 0; i < longitud; i++)
      {
        vecino = (string)((ArrayList)clusterB[2])[i];
        if (!vecinos.Contains(vecino))
          vecinos.Add(vecino);
      }

      cluster = this.centroides.NewRow();
      cluster[0] = (string)clusterA[0] + "," + (string)clusterB[0];
      cluster[1] = centroide;
      cluster[2] = vecinos;
      this.centroides.Rows.Add(cluster);
      cluster = this.centroidesTodos.NewRow();
      cluster[0] = (string)clusterA[0] + "," + (string)clusterB[0];
      cluster[1] = centroide;
      this.centroidesTodos.Rows.Add(cluster);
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
      ArrayList vecinos;
      DataRow renglon;
      DataRow[] renglones;
      double[] centroide;
      int longitud;
      string etiqueta, expresion, clusters1;
      string[] clusters2;

      etiqueta = _clusterA_ + "," + _clusterB_;
      centroide = (double[])this.centroides.Rows.Find(etiqueta)[1];
      expresion = "clusterA = '" + _clusterA_ + "' OR clusterA = '" + _clusterB_ + "' ";
      expresion += "OR clusterB = '" + _clusterA_ + "' OR clusterB = '" + _clusterB_ + "'";
      longitud = this.centroides.Rows.Count - 1;
      renglones = this.distancias.Select(expresion);

      foreach (DataRow r in renglones)
        this.distancias.Rows.Remove(r);

      try
      {
        vecinos = (ArrayList)this.centroides.Rows.Find(etiqueta)[2];
        vecinos.Remove(_clusterA_);
        vecinos.Remove(_clusterB_);
        for (int i = 0; i < longitud; i++)
        {
          clusters1 = (string)this.centroides.Rows[i][0];
          clusters2 = clusters1.Split(new char[] { ',' });
          for (int j = 0; j < clusters2.Length; j++)
          {
            if (vecinos.Contains(clusters2[j]))
            {
              renglon = this.distancias.NewRow();
              renglon[0] = etiqueta;
              renglon[1] = clusters1;
              // EZB 14/Abril/2008 Se cambió el nombre del método a Calcula
              renglon[2] = this.distanciaMD.Calcula(centroide, (double[])this.centroides.Rows[i][1]);
              this.distancias.Rows.Add(renglon);
              break;
            }
          }
        }
      }
      catch (InvalidCastException) { }

      this.distancias.DefaultView.Sort = "distancia ASC";
    }

    /// <summary>
    /// Calcula los centroides iniciales.
    /// </summary>
    protected override void InicializaCentroides()
    {
      ArrayList vecinos;
      DataColumn[] llave1, llave2;
      int id;

      id = 1;
      llave1 = new DataColumn[1];
      llave2 = new DataColumn[1];

      this.centroides.Columns.Add(new DataColumn("cluster", typeof(string)));
      llave1[0] = this.centroides.Columns[0];
      this.centroidesTodos.Columns.Add(new DataColumn("cluster", typeof(string)));
      llave2[0] = this.centroidesTodos.Columns[0];
      this.centroides.Columns.Add(new DataColumn("centroide", typeof(System.Double[])));
      this.centroidesTodos.Columns.Add(new DataColumn("centroide", typeof(System.Double[])));
      this.centroides.Columns.Add(new DataColumn("vecinos", typeof(ArrayList)));
      this.centroides.PrimaryKey = llave1;
      this.centroidesTodos.PrimaryKey = llave2;

      for (int r = 0; r < this.renglones; r++)
        for (int c = 0; c < this.columnas; c++)
        {
          vecinos = new ArrayList();
          try { vecinos.Add(this.etiquetas[r - 1, c]); } // arriba
          catch (Exception) { };
          try { vecinos.Add(this.etiquetas[r - 1, c + 1]); } // arriba, derecha
          catch (Exception) { };
          try { vecinos.Add(this.etiquetas[r, c + 1]); } // abajo, derecha
          catch (Exception) { };
          try { vecinos.Add(this.etiquetas[r + 1, c]); } // abajo
          catch (Exception) { };
          try { vecinos.Add(this.etiquetas[r, c - 1]); } // izquierda, abajo
          catch (Exception) { };
          try { vecinos.Add(this.etiquetas[r - 1, c - 1]); } // izquierda, arriba
          catch (Exception) { };
          this.centroides.Rows.Add(new object[] { "C" + id, this.datosEntrada[r, c], vecinos });
          this.centroidesTodos.Rows.Add(new object[] { "C" + id, this.datosEntrada[r, c] });
          id++;
        }
    }

    /// <summary>
    /// Calcula las distancias iniciales.
    /// </summary>
    protected override void InicializaDistancias()
    {
      DataColumn[] llaves;
      DataRow renglon;
      double d;
      double[] b;
      int longitud;
      string a, c;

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
          c = (string)this.centroides.Rows[j][0];
          if (((ArrayList)this.centroides.Rows[i][2]).Contains(c))
          {
            renglon = this.distancias.NewRow();
            renglon[0] = a;
            renglon[1] = c;
            // EZB 14/Abril/2008 Se cambió el nombre del método a Calcula
            d = this.distanciaMD.Calcula(b, (double[])this.centroides.Rows[j][1]);
            renglon[2] = d;
            this.distancias.Rows.Add(renglon);
          }
        }
      }

      this.distancias.DefaultView.Sort = "distancia ASC";
    }

    /// <summary>
    /// Asigna las etiquetas iniciales a cada celda.
    /// </summary>
    private void InicializaEtiquetas()
    {
      int id;
      id = 1;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.etiquetas[i, j] = "C" + id++;
    }

    #endregion
  }
}
