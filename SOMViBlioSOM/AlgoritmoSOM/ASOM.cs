using System;
using System.Collections;
using SOMViBlioSOM.Matrices;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento
{
  /// <summary>
  /// Summary description for ASOM.
  /// </summary>
  public abstract class ASOM
  {
    #region variables

    /// <summary>
    /// Malla bidimensional con las variables asociadas a los datos entrenados.
    /// </summary>
    protected ArrayList[,] redEtiquetas;
    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    /// <summary>
    /// Listado de errores de cuantización generados durante el entrenamiento.
    /// </summary>
    protected double[] erroresCuantizacion;
    protected EvaluadoresSOM.ErrorCuantizacion cuantizacion;
    public event ChangedEventHandler Changed;
    /// <summary>
    /// Indica la iteración actual del entrenamiento.
    /// </summary>
    protected int iteracion;
    /// <summary>
    /// Arreglo con los identificadores de las neuronas asociada a cada variable.
    /// </summary>
    protected int[] etiquetasAux;
    /// <summary>
    /// Malla bidimensional con las neuronas correspondientes.
    /// </summary>
    protected RedSOM redSOM;
    /// <summary>
    /// Indica el proceso ejecutándose actualmente.
    /// </summary>
    protected string proceso;

    #endregion

    #region propiedades

    /// <value>ErroresCuantizacion acceso público de obtención para <c>this.erroresCuantizacion</c>.</value>
    /// <summary>
    /// <see cref="erroresCuantizacion"/>.
    /// </summary>
    public double[] ErroresCuantizacion
    {
      get
      {
        return this.erroresCuantizacion;
      }
    }

    /// <value>Proceso acceso público de obtención para <c>this.proceso</c>.</value>
    /// <summary>
    /// <see cref="proceso"/>.
    /// </summary>
    public string Proceso
    {
      get
      {
        return this.proceso;
      }
    }

    /// <value>RedEtiquetas acceso público de obtención para <c>this.redEtiquetas</c>.</value>
    /// <summary>
    /// <see cref="redEtiquetas"/>.
    /// </summary>
    public ArrayList[,] RedEtiquetas
    {
      get
      {
        return this.redEtiquetas;
      }
      set
      {
        this.redEtiquetas = value;
      }
    }

    /// <value>RedSOM acceso público de obtención para <c>this.redSOM</c>.</value>
    /// <summary>
    /// <see cref="redSOM"/>.
    /// </summary>
    public RedSOM RedSOM
    {
      get
      {
        return this.redSOM;
      }
    }

    #endregion

    #region métodos (eventos)

    protected virtual void OnChanged(System.EventArgs e)
    {
      this.Changed(this, e);
    }

    #endregion

    #region métodos (protegidos)

    /// <summary>
    /// Asigna las variables correspondientes a la neurona ganadora final.
    /// </summary>
    /// <param name="">Conjunto de variables a mapear.</param>
    protected void AsignaRedEtiquetas(string[] _etiquetas_)
    {
      int columna, renglon;

      for (int i = 0; i < this.redSOM.Renglones; i++)
        for (int j = 0; j < this.redSOM.Columnas; j++)
          this.redEtiquetas[i, j] = new ArrayList();

      for (int i = 0; i < this.etiquetasAux.Length; i++)
      {
        renglon = this.etiquetasAux[i] / this.redSOM.Columnas;
        columna = this.etiquetasAux[i] % this.redSOM.Columnas;
        this.redEtiquetas[renglon, columna].Add(_etiquetas_[i]);
      }
    }

    #endregion

    #region métodos (públicos)

    public abstract void AsignaParametros(int _renglones_, int _columnas_, int _tipoMalla_, int _metricaDistancia_, int _funcionVecindad_, int _iteraciones_);

    public abstract void AsignaParametros(int _renglones_, int _columnas_, int _tipoMalla_, int _metricaDistancia_, Matriz _m_, int _funcionVecindad_, int _iteraciones_);

    /// <see cref="RedSOM.AsignaVectoresReferencia(double[,][])"/>.
    public void AsignaVectoresReferencia(double[,][] _vectoresReferencia_)
    {
      this.redSOM.ActualizaVectoresReferencia(_vectoresReferencia_);
    }

    /// <see cref="RedSOM.CardinalidadesConjuntoVoronoi()"/>.
    public int[,] CardinalidadesConjuntoVoronio()
    {
      return this.redSOM.CardinalidadesConjuntosVoronoi();
    }

    /// <see cref="RedSOM.ConjuntosVoronoi(int[])"/>.
    public int[] ConjuntosVoronoi(int[] _indices_)
    {
      return this.redSOM.ConjuntosVoronoi(_indices_);
    }

    /// <see cref="RedSOM.CoordenadasNeuronas(int[])"/>.
    public Hashtable CoordenadasNeuronas(int[] _indices_)
    {
      return this.redSOM.CoordenadasNeuronas(_indices_);
    }

    public abstract void Entrena(int _tipoInicioRed_, double[][] _datos_, string[] _etiquetas_);

    public abstract void Entrena(double[,][] _inicioRed_, double[][] _datos_, string[] _etiquetas_);

    public abstract void Entrena(double[][] _datos_, string[] _etiquetas_);

    /// <see cref="RedSOM.ErrorCuantizacion()"/>.
    public double[,] ErrorCuantizacion()
    {
      return this.redSOM.ErrorCuantizacion();
    }

    /// <summary>
    /// Recupera las estadísticas (valores mínimo, media, máximo, desviación
    /// estándar y suma) de los componentes involucrados en el entrenamiento,
    /// así como de los errores de cuantización generados y las cardinalida-
    /// des de los conjunto de Voronoi en su configuración final.
    /// </summary>
    /// <returns>Conjunto de elementos estadísticos.</returns>
    public ArrayList Estadisticas()
    {
      ArrayList aux;

      aux = this.redSOM.EstadisticaComponentes();
      aux.Add(this.redSOM.EstadisticaErrorCuantizacion());
      aux.Add(this.redSOM.EstadisticaCardinalidadesConjuntosVoronoi());

      return aux;
    }

    /// <see cref="RedSOM.VectoresReferencia()"/>.
    public double[,][] VectoresReferencia()
    {
      return this.redSOM.VectoresReferencia();
    }

    /// <see cref="RedSOM.VectoresReferencia(int[])"/>.
    public double[][] VectoresReferencia(int[] _indices_)
    {
      return this.redSOM.VectoresReferencia(_indices_);
    }

    #endregion
  }
}
