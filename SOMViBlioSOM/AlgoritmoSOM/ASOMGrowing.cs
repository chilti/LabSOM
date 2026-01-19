using System;
using System.Collections;
using SOMViBlioSOM.Matrices;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento
{
  /// <summary>
  /// Summary description for SOMBatch.
  /// </summary>
  public class ASOMGrowing : ASOM
  {
    #region variables

    /// <summary>
    /// Número de veces que se construye una nueva red con su propio entrenamiento.
    /// </summary>
    private int niveles;
    /// <summary>
    /// Número de veces que se le presentan los datos a cada nueva red en un tiempo determinado.
    /// </summary>
    private int iteracionesXnivel;
    /// <summary>
    /// Número de veces que se presentan los datos en total.
    /// </summary>
    private int iteracionesTotales;
    /// <summary>
    /// Número de neuronas a lo horizontal de una determinada red.
    /// </summary>
    private int p;
    /// <summary>
    /// Número de neuronas a lo vertical de una determinada red.
    /// </summary>
    private int q;
    private int tipoMalla;
    private int funcionVecindad;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public ASOMGrowing()
    {
      this.proceso = null;
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_tipoMalla_">Tipo de red de neuronas por crear (Rectangular o Hexagonal).</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el entrenamiento (Canberra, Euclidiana, Mahalanobis, Manhattan, Minkowski, Pearson o Separación Angular).</param>
    /// <param name="_funcionVecindad_">Función de vecindad por aplicar durante el entrenamiento (Lineal o Sigmoidal).</param>
    /// <param name="_iteraciones_">Número de veces que se presenta cada dato durante el entrenamiento.</param>
    public ASOMGrowing(int _tipoMalla_, int _metricaDistancia_, int _funcionVecindad_, int _iteraciones_)
    {
      this.niveles = 4;
      this.iteracionesTotales = _iteraciones_;
      this.iteracionesXnivel = _iteraciones_ % this.niveles > 0 ? (_iteraciones_ / this.niveles) + 1 : _iteraciones_ / this.niveles;
      this.p = 6;
      this.q = 7;
      this.tipoMalla = _tipoMalla_;
      this.funcionVecindad = _funcionVecindad_;
      this.redSOM = new RedSOM(this.p, this.q, this.tipoMalla, _metricaDistancia_, this.funcionVecindad, this.iteracionesXnivel);
      this.redEtiquetas = new ArrayList[48, 49];
      this.etiquetasAux = null;
      this.erroresCuantizacion = new double[_iteraciones_];
      cuantizacion = EvaluadoresSOM.ErrorCuantizacion.Instancia;
      cuantizacion.DistanciaMD = this.redSOM.DistanciaMD;
      this.proceso = null;
    }

    #endregion

    #region métodos (públicos)

    /// <summary>
    /// Le asigna valores a los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_renglones_">Número de neuronas a lo alto de la malla.</param>
    /// <param name="_columnas_">Número de neuronas a lo ancho de la malla.</param>
    /// <param name="_tipoMalla_">Tipo de red de neuronas por crear (Rectangular o Hexagonal).</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el entrenamiento (Canberra, Euclidiana, Mahalanobis, Manhattan, Minkowski, Pearson o Separación Angular).</param>
    /// <param name="_funcionVecindad_">Función de vecindad por aplicar durante el entrenamiento (Lineal o Sigmoidal).</param>
    /// <param name="_iteraciones_">Número de veces que se presenta cada dato durante el entrenamiento.</param>
    public override void AsignaParametros(int _renglones_, int _columnas_, int _tipoMalla_, int _metricaDistancia_, int _funcionVecindad_, int _iteraciones_)
    {
      this.niveles = 4;
      this.iteracionesTotales = _iteraciones_;
      this.iteracionesXnivel = _iteraciones_ % this.niveles > 0 ? (_iteraciones_ / this.niveles) + 1 : _iteraciones_ / this.niveles;
      this.p = 6;
      this.q = 7;
      this.tipoMalla = _tipoMalla_;
      this.funcionVecindad = _funcionVecindad_;
      this.redSOM = new RedSOM(this.p, this.q, this.tipoMalla, _metricaDistancia_, this.funcionVecindad, this.iteracionesXnivel);
      this.redEtiquetas = new ArrayList[48, 49];
      this.etiquetasAux = null;
      this.erroresCuantizacion = new double[_iteraciones_];
      cuantizacion = EvaluadoresSOM.ErrorCuantizacion.Instancia;
      cuantizacion.DistanciaMD = this.redSOM.DistanciaMD;
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_renglones_">Número de neuronas a lo alto de la malla.</param>
    /// <param name="_columnas_">Número de neuronas a lo ancho de la malla.</param>
    /// <param name="_tipoMalla_">Tipo de red de neuronas por crear (Rectangular o Hexagonal).</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el entrenamiento (Canberra, Euclidiana, Mahalanobis, Manhattan, Minkowski, Pearson o Separación Angular).</param>
    /// <param name="_m_">Matriz de apoyo para la métrica de distancia (Mahalanobis).</param>
    /// <param name="_funcionVecindad_">Función de vecindad por aplicar durante el entrenamiento (Lineal o Sigmoidal).</param>
    /// <param name="_iteraciones_">Número de veces que se presenta cada dato durante el entrenamiento.</param>
    public override void AsignaParametros(int _renglones_, int _columnas_, int _tipoMalla_, int _metricaDistancia_, Matriz _m_, int _funcionVecindad_, int _iteraciones_)
    {
      this.niveles = 4;
      this.iteracionesTotales = _iteraciones_;
      this.iteracionesXnivel = _iteraciones_ % this.niveles > 0 ? (_iteraciones_ / this.niveles) + 1 : _iteraciones_ / this.niveles;
      this.p = 6;
      this.q = 7;
      this.tipoMalla = _tipoMalla_;
      this.funcionVecindad = _funcionVecindad_;
      this.redSOM = new RedSOM(this.p, this.q, this.tipoMalla, _metricaDistancia_, _m_, this.funcionVecindad, this.iteracionesXnivel);
      this.redEtiquetas = new ArrayList[48, 49];
      this.etiquetasAux = null;
      this.erroresCuantizacion = new double[_iteraciones_];
      cuantizacion = EvaluadoresSOM.ErrorCuantizacion.Instancia;
      cuantizacion.DistanciaMD = this.redSOM.DistanciaMD;
    }

    /// <summary>
    /// Realiza el entrenamiento de la red neuronal a partir de la última
    /// configuración (parámetros) establecida y los datos proporcionados.
    /// </summary>
    /// <param name="_tipoInicioRed_">Tipo del estado inicial de los vectores de referencia de la malla (aleatorio, ceros).</param>
    /// <param name="_datos_">Conjunto de datos que se mostrarán en cada iteración.</param>
    /// <param name="_etiquetas_">Conjunto de etiquetas asociadas a cada dato de entrada.</param>
    public override void Entrena(int _tipoInicioRed_, double[][] _datos_, string[] _etiquetas_)
    {
      double error;
      double[,] errores;
      int bmu, longitud;

      longitud = _datos_.Length;
      this.iteracion = 0;
      this.etiquetasAux = new int[_etiquetas_.Length];
      this.redSOM.InicializaRed(_tipoInicioRed_, _datos_[0].Length);

      for (int i = 0; i < this.niveles; i++)
      {
        this.iteracionesXnivel = (this.iteracionesTotales % this.niveles) - i > 0 ? (this.iteracionesTotales / this.niveles) + 1 : this.iteracionesTotales / this.niveles;
        for (int j = 0; j < this.iteracionesXnivel; j++)
        {
          this.iteracion++;
          this.proceso = "Iteración " + this.iteracion + " ...";
          this.OnChanged(System.EventArgs.Empty);
          this.redSOM.ReiniciaConjuntosVoronoi();
          for (int k = 0; k < longitud; k++)
          {
            this.proceso = "Iteración " + this.iteracion + " (" + (k + 1) + ")";
            this.OnChanged(System.EventArgs.Empty);
            bmu = this.redSOM.DeterminaBMU(_datos_[k]);
            this.etiquetasAux[k] = bmu;
            this.redSOM.AgregaConjuntoVoronoi(bmu, k, _datos_[k]);
          }
          //Calcular el centroide del conjunto de voronoi jl - 26-06-08
          this.redSOM.CalculaCentroidesDeConjuntosVoronoi(_datos_);
          this.redSOM.ActualizaVectoresReferencia(j);
          this.cuantizacion.Calcula(this.redSOM.Red, _datos_, out errores, out error);
          this.redSOM.AgregaErroresCuantizacion(errores);
          this.erroresCuantizacion[this.iteracion - 1] = error;
        }
        this.iteracionesXnivel = (this.iteracionesTotales % this.niveles) - (i + 1) > 0 ? (this.iteracionesTotales / this.niveles) + 1 : this.iteracionesTotales / this.niveles;
        if (this.p * 2 != 96)
        {
          this.redSOM.RedimensionaRed(this.p *= 2, this.q = this.p + 1, this.tipoMalla, this.funcionVecindad, this.iteracion, this.iteracion + this.iteracionesXnivel);
        }

      }

      this.AsignaRedEtiquetas(_etiquetas_);
    }

    /// <summary>
    /// Realiza el entrenamiento de la red neuronal a partir de la última
    /// configuración (parámetros) establecida y los datos proporcionados.
    /// </summary>
    /// <param name="_inicioRed_">Conjunto de valores para el estado inicial de los vectores de referencia de la malla.</param>
    /// <param name="_datos_">Conjunto de datos que se mostrarán en cada iteración.</param>
    /// <param name="_etiquetas_">Conjunto de etiquetas asociadas a cada dato de entrada.</param>
    public override void Entrena(double[,][] _inicioRed_, double[][] _datos_, string[] _etiquetas_)
    {
      double error;
      double[,] errores;
      int bmu, longitud;

      longitud = _datos_.Length;
      this.etiquetasAux = new int[_etiquetas_.Length];
      this.redSOM.InicializaRed(_inicioRed_);

      for (int i = 0; i < this.niveles; i++)
      {
        this.iteracionesXnivel = (this.iteracionesTotales % this.niveles) - i > 0 ? (this.iteracionesTotales / this.niveles) + 1 : this.iteracionesTotales / this.niveles;
        for (int j = 0; j < this.iteracionesXnivel; j++)
        {
          this.iteracion = (i + 1) * (j + 1);
          this.proceso = "Iteración " + this.iteracion + " ...";
          this.OnChanged(System.EventArgs.Empty);
          this.redSOM.ReiniciaConjuntosVoronoi();
          for (int k = 0; k < longitud; k++)
          {
            this.proceso = "Iteración " + this.iteracion + " (" + (k + 1) + ")";
            this.OnChanged(System.EventArgs.Empty);
            bmu = this.redSOM.DeterminaBMU(_datos_[k]);
            this.etiquetasAux[k] = bmu;
            this.redSOM.AgregaConjuntoVoronoi(bmu, k, _datos_[k]);
          }
          //Calcular el centroide del conjunto de voronoi jl - 26-06-08
          this.redSOM.CalculaCentroidesDeConjuntosVoronoi(_datos_);
          this.redSOM.ActualizaVectoresReferencia(j);
          this.cuantizacion.Calcula(this.redSOM.Red, _datos_, out errores, out error);
          this.redSOM.AgregaErroresCuantizacion(errores);
          this.erroresCuantizacion[j] = error;
        }
        if (this.p * 2 != 96)
          this.redSOM.RedimensionaRed(this.p *= 2, this.q = this.p + 1, this.tipoMalla, this.funcionVecindad, this.iteracion, this.iteracion + this.iteracionesXnivel);
      }

      this.AsignaRedEtiquetas(_etiquetas_);
    }

    /// <summary>
    /// Realiza el entrenamiento de la red neuronal a partir de la última
    /// configuración (parámetros y vectores de referencia de la malla) es-
    /// tablecidos y los datos (numéricos y alfanuméricos) proporcionados.
    /// </summary>
    /// <param name="_datos_">Conjunto de datos que se mostrarán en cada iteración.</param>
    /// <param name="_etiquetas_">Conjunto de etiquetas asociadas a cada dato de entrada.</param>
    public override void Entrena(double[][] _datos_, string[] _etiquetas_)
    {
      double error;
      double[,] errores;
      int bmu, longitud;

      longitud = _datos_.Length;
      this.etiquetasAux = new int[_etiquetas_.Length];

      for (int i = 0; i < this.niveles; i++)
      {
        this.iteracionesXnivel = (this.iteracionesTotales % this.niveles) - i > 0 ? (this.iteracionesTotales / this.niveles) + 1 : this.iteracionesTotales / this.niveles;
        for (int j = 0; j < this.iteracionesXnivel; j++)
        {
          this.iteracion = (i + 1) * (j + 1);
          this.proceso = "Iteración " + this.iteracion + " ...";
          this.OnChanged(System.EventArgs.Empty);
          this.redSOM.ReiniciaConjuntosVoronoi();
          for (int k = 0; k < longitud; k++)
          {
            this.proceso = "Iteración " + this.iteracion + " (" + (k + 1) + ")";
            this.OnChanged(System.EventArgs.Empty);
            bmu = this.redSOM.DeterminaBMU(_datos_[k]);
            this.etiquetasAux[k] = bmu;
            this.redSOM.AgregaConjuntoVoronoi(bmu, k, _datos_[k]);
          }
          //Calcular el centroide del conjunto de voronoi jl - 26-06-08
          this.redSOM.CalculaCentroidesDeConjuntosVoronoi(_datos_);
          this.redSOM.ActualizaVectoresReferencia(j);
          this.cuantizacion.Calcula(this.redSOM.Red, _datos_, out errores, out error);
          this.redSOM.AgregaErroresCuantizacion(errores);
          this.erroresCuantizacion[j] = error;
        }
        if (this.p * 2 != 96)
          this.redSOM.RedimensionaRed(this.p *= 2, this.q = this.p + 1, this.tipoMalla, this.funcionVecindad, this.iteracion, this.iteracion + this.iteracionesXnivel);
      }

      this.AsignaRedEtiquetas(_etiquetas_);
    }

    #endregion
  }
}

